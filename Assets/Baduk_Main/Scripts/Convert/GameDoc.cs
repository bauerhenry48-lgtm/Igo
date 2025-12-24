using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;
    //#define TRUE			1
    //#define FALSE			0

    //    typedef int BOOL;
    //    typedef unsigned char BYTE;
    //    typedef unsigned short WORD;
    //    typedef unsigned int DWORD;
    //    typedef const char* LPCTSTR;
    //    typedef unsigned int UINT;
    //    typedef char* LPSTR;
    //    typedef char* LPTSTR;
    //    typedef long LONG;
    //    typedef void* LPVOID;

    //    typedef unsigned int WPARAM;
    //    typedef unsigned int LPARAM;

    public class GameDoc
    {
        public static int MAX_HINT_COUNT_MAX = 100000;
        public static int MAX_KIFU_COUNT = 400;//max move num 300
        public static int MAX_SAVE_KIFU_SIZE = (400 + 10);//max move num 300
        public static int MAX_USERNAME_LENGTH = 22;

        private KIFU_DATA m_pKifuData;

        private AUTO_SAVE_DATA m_sysData;
        private GAME_STOP_DATA m_stopData;

        private char[] m_szkifuDataTitle = new char[0x400];
        private char[] m_szkifuContentInfo = new char[0x400];    // for Kifu Comment String

        private int m_nAutoSaveSlotID;

        public GameDoc()
        {
            Init();
        }
        public void Init()
        {
            m_sysData = new AUTO_SAVE_DATA();
            m_stopData = new GAME_STOP_DATA();
            System.Array.Clear(m_szkifuContentInfo, 0, m_szkifuContentInfo.Length);
            System.Array.Clear(m_szkifuDataTitle, 0, m_szkifuDataTitle.Length);
            m_pKifuData = m_stopData.m_kifuData;

            //System.Array.Clear(m_sysData.m_chPlayerName, 0, m_sysData.m_chPlayerName.Length);
            //m_sysData.m_bPauseRating = Constants.FALSE;
            //m_sysData.m_bPauseChallenge = Constants.FALSE;
            //m_sysData.m_bPausePair = Constants.FALSE;
            m_nAutoSaveSlotID = -1;
        }
        //public BOOL LoadChKifu(string fname)
        //{
        //    if (!LoadROMKifu(fname))
        //        return Constants.FALSE;

        //    m_stopData.m_gameMode = GAME_MODE.MODE_CPU_NEW;
        //    m_stopData.m_rule.ruleSetInfo_Data.nCpuLevel = 11; // default level.

        //    return Constants.TRUE;
        //}
        //public BOOL LoadROMKifu(string fname)
        //{
        //    m_pKifuData = m_stopData.m_kifuData;//주소대응

        //    int nReadBytes = 0;
        //    BYTE* pBuf = (BYTE*)CFile::GetBuffer(&nReadBytes, fname, (BYTE*)m_pKifuData, sizeof(KIFU_DATA));
        //    //ASSERT((void*)pBuf == (void*)m_pKifuData);

        //    // set game, global infos as default.
        //    m_stopData.m_gameMode = GAME_MODE.MODE_CPU_NEW;
        //    m_stopData.m_rule.ruleSetInfo_Data.nCpuLevel = 11;
        //    m_stopData.m_rule.ruleSetInfo_Data.nHandicap = 0;
        //    m_stopData.m_rule.ruleSetInfo_Data.nKomi = 13;
        //    m_stopData.m_rule.ruleSetInfo_Data.nBoardSize = 2;
        //    m_stopData.m_rule.ruleSetInfo_Data.nFirstMove = 0;

        //    return Constants.TRUE;
        //}

        //public BOOL operator >>(CMBridge* pInterface)
        public BOOL exportGameInterface()
        {
            GameEngineInterface.DoSS_SetPlayInfo(m_pKifuData.m_setInfo, 1/*Constants.TRUE*/);
            GameEngineInterface.DoSS_SetIniBoard(m_pKifuData.m_byIniBoard);

            // Add Kifu Information
            int nKifuMoveCount = m_pKifuData.m_moves[0].nStoneNum;
            for (int i = 1; i < MBridge.MAX_KIBO_COUNT; i++)
            {
                if (i <= nKifuMoveCount)
                    GameEngineInterface.DoSS_SetKifuMove(i, ref m_pKifuData.m_moves[i]);
            }
            m_pKifuData.m_moves[0].nStoneNum = (short)nKifuMoveCount;
            m_pKifuData.m_moves[0].nStoneColor = 0;
            m_pKifuData.m_moves[0].x = 0;
            m_pKifuData.m_moves[0].y = 0;
 			// m_pKifuData.m_moves[0].nTime = 0; // LUS 20180414
			m_pKifuData.m_moves[0].nNextNumber = 0; // LUS 20180414

            GameEngineInterface.DoSS_SetKifuMove(0, ref m_pKifuData.m_moves[0]);

            return Constants.TRUE;
        }
        public void ExportGlobalInfos(ref CRuleSetInfo pRuleSetInfo, ref CUserInfo pUserInfo)
        {
            GAME_MODE gameMode = GAME_MODE.MODE_CPU_CONT;
            // decide this is either cpu-game or 2p-game.
            if (m_pKifuData.m_setInfo.nBlackPlayer == MBridge.SS_MAN && m_pKifuData.m_setInfo.nWhitePlayer == MBridge.SS_MAN)
                gameMode = GAME_MODE.MODE_2P_CONT;
            else if (m_pKifuData.m_setInfo.nBlackPlayer >= MBridge.SS_COM || m_pKifuData.m_setInfo.nWhitePlayer >= MBridge.SS_COM)
                gameMode = GAME_MODE.MODE_CPU_CONT;

            // user infos
            if (pUserInfo != null)
            {
                pUserInfo.SetGameMode(gameMode);
                pUserInfo.SetFirstTurn(m_pKifuData.m_nFirstTurn);
                pUserInfo.SetNigiriResult(m_pKifuData.m_nNigiriResult);
            }

            pRuleSetInfo = Globals.g_RuleSetInfo;// lus lus

            // ruleset infos.
            if (pRuleSetInfo != null)
            {
                pRuleSetInfo.SetBlackPlayer(m_pKifuData.m_nFirstPlayer);
                pRuleSetInfo.SetCpuLevel(m_pKifuData.m_setInfo.nComLevel);
                pRuleSetInfo.SetTeai(m_pKifuData.m_setInfo.nHandicap);
                pRuleSetInfo.SetKomi(m_pKifuData.m_setInfo.nGomi / 5);
                int nBoardIndex = Globals.g_playRule.BoardSize2Index(m_pKifuData.m_setInfo.nBoardSize);
                pRuleSetInfo.SetBoardSize(nBoardIndex);
                pRuleSetInfo.SetFirstMove(m_pKifuData.m_setInfo.nCornerNumFirstMove);
            }
        }

        //public GameDoc operator <<(CMBridge* pInterface)
        public void importGameInterface()
        {
            GameEngineInterface.DoSS_GetPlayInfo(ref m_pKifuData.m_setInfo);
            GameEngineInterface.DoSS_GetIniBoard(m_pKifuData.m_byIniBoard);
            int nKifuMoveCount = GameEngineInterface.DoSS_GetKifuSize();
            for (int i = 0; i < MBridge.MAX_KIBO_COUNT; i++)
            {
                if (i > nKifuMoveCount)
                {
                    m_pKifuData.m_moves[i] = new MOVE();
                    continue;
                }
                GameEngineInterface.DoSS_GetKifuMove(i, ref m_pKifuData.m_moves[i]);
            }
            //return this;
        }

        public void ImportGlobalInfos(CRuleSetInfo ruleSetInfo, CUserInfo userInfo)
        {
            m_pKifuData.m_nFirstTurn = userInfo.GetFirstTurn();
            m_pKifuData.m_nNigiriResult = userInfo.GetNigiriResult();
            m_pKifuData.m_nFirstPlayer = ruleSetInfo.GetFirstPlayer();
        }

        public BOOL LoadKifu(int slot)
        {
            m_pKifuData.Load(OYC.AutuSave.Swtich_SaveData.GetSlot(slot, true).ReadBytes());
            if (OYC.AutuSave.Swtich_SaveData.GetSlot(slot, true).isOperateSuccess == true)
                m_pKifuData.Load(OYC.AutuSave.Swtich_SaveData.GetSlot(slot, true).ReadBytes());
            else
                return false;
            ExportGlobalInfos(ref Globals.g_playRule, ref Globals.g_UserInfo);

            return true;
        }
        public BOOL SaveKifu(int slot)
        {
            bool m_IsErrorSaved = false;
            OYC.AutuSave.Swtich_SaveData.GetSlot(100 + slot, true).Delete();
            OYC.AutuSave.Swtich_SaveData.GetSlot(100 + slot, true).Write(m_pKifuData.GetBytes(), ref m_IsErrorSaved);

            KIFU_INFO kifu_info = new KIFU_INFO();
            System.DateTime saveTime = System.DateTime.Now;
            kifu_info.kifu_date = saveTime.ToString("yyyy/MM/dd");
            kifu_info.kifu_time = saveTime.ToString("HH:mm");
            kifu_info.kifu_kifuSize = GameEngineInterface.DoSS_GetKifuSize().ToString() + "手";
            string[] szHandi = { "互先", "定先" };
            PLAY_SETTING info = new PLAY_SETTING();
            GameEngineInterface.DoSS_GetPlayInfo(ref info);
            if (info.nHandicap < 2)
                kifu_info.kifu_handcap = szHandi[info.nHandicap];
            else
                kifu_info.kifu_handcap = string.Format("{0}子", info.nHandicap);
            string[] cszComLevel =
            {
                "銀星 入門",
                "銀星 ９級",
                "銀星 ８級",
                "銀星 ７級",
                "銀星 ６級",
                "銀星 ５級",
                "銀星 ４級",
                "銀星 ３級",
                "銀星 ２級",
                "銀星 １級",
                "銀星 初段",
                "銀星 二段",
            };
            int m_nBlackPlayer = Globals.g_playRule.GetBlackPlayer(m_pKifuData.m_nNigiriResult);
            //if (m_byColor == Common.SS_BLACK)
            //{
            if (Globals.IsCpuGame())
            {
                if (info.nBlackPlayer == MBridge.SS_MAN)
                    kifu_info.kifu_p = "プレイヤー";
                else
                    kifu_info.kifu_p = cszComLevel[Globals.g_playRule.GetCpuLevel()];
            }
            else
            {
                if (m_nBlackPlayer == 0)
                    kifu_info.kifu_p = "プレイヤー1";
                else
                    kifu_info.kifu_p = "プレイヤー２";
            }
            kifu_info.kifu_p = "先手:" + kifu_info.kifu_p;
            //}
            //else if (m_byColor == Common.SS_WHITE)
            //{
            if (Globals.IsCpuGame())
            {
                if (info.nWhitePlayer == MBridge.SS_MAN)
                    kifu_info.kifu_p2 = "プレイヤー";
                else
                    kifu_info.kifu_p2 = cszComLevel[Globals.g_playRule.GetCpuLevel()];
            }
            else
            {
                if (m_nBlackPlayer == 0)
                    kifu_info.kifu_p2 = "プレイヤー２";
                else
                    kifu_info.kifu_p2 = "プレイヤー1";
            }
            kifu_info.kifu_p2 = "後手:" + kifu_info.kifu_p2;
            //}
            OYC.AutuSave.Swtich_SaveData.GetSlot(300 + slot, true).Delete();
            OYC.AutuSave.Swtich_SaveData.GetSlot(300 + slot, true).Write(kifu_info.GetBytes(), ref m_IsErrorSaved);

            return true;
        }

        //public BOOL DeleteKifu()
        //{
        //    BOOL bRet = Constants.FALSE;
        //    IgoSaveData pUtil = CIgoSaveData::GetInstancePtr();
        //    bRet = pUtil.DeleteKifu();

        //    return bRet;
        //}
        //public void SetKifuDataTitle(char[] szTilte)
        //{
        //    char szKifu[256] = "0手";
        //    if (m_pKifuData.m_moves[0].nStoneNum > 0)
        //    {
        //        BOOL bEnd = Constants.FALSE;

        //        int nKifuSize = g_pSS_Interface.SS_GetKifuSize();
        //        if (nKifuSize >= 2)
        //        {
        //            MOVE move1, move2;
        //            g_pSS_Interface->SS_GetKifuMove(nKifuSize - 1, move1);
        //            g_pSS_Interface->SS_GetKifuMove(nKifuSize, move2);

        //            if ((move1.x == -1) && (move2.x == -1))
        //            {
        //                nKifuSize -= 2;
        //                bEnd = Constants.TRUE;
        //            }
        //        }

        //        if (nKifuSize > 0)
        //        {
        //            MOVE moveLast = m_pKifuData.m_moves[nKifuSize];
        //            g_pSS_Interface->SS_GetMoveString(szKifu, moveLast);
        //        }

        //        if (bEnd)
        //            strcat(szKifu, "（終局）");
        //    }

        //    sprintf(szTilte, "棋譜データ %s", szKifu);

        //    return;
        //}
        //public void SetContentInfo(char[] szContents)
        //{
        //    char[] szManTurn = { "プレイヤー１", "プレイヤー２", "プレイヤー" };
        //    char[] szComTurn = { "コンピュータ（入門）", "コンピュータ（9級）", "コンピュータ（8級）", "コンピュータ（7級）", "コンピュータ（6級）", "コンピュータ（5級）", "コンピュータ（4級）", "コンピュータ（3級）", "コンピュータ（2級）", "コンピュータ（1級）", "コンピュータ（初段）", "コンピュータ（二段）" };
        //    char[] szBlack, szWhite;
        //    if ((m_pKifuData.m_setInfo.nBlackPlayer == MBridge.SS_MAN) && (m_pKifuData.m_setInfo.nWhitePlayer == MBridge.SS_MAN))
        //    {
        //        if (m_pKifuData.m_nFirstPlayer == 2)
        //            szBlack = szManTurn[m_pKifuData.m_nNigiriResult];
        //        else
        //        {
        //            if (m_pKifuData.m_setInfo.nHandicap > 0)
        //                szBlack = szManTurn[1 - m_pKifuData.m_nFirstPlayer];
        //            else
        //                szBlack = szManTurn[m_pKifuData.m_nFirstPlayer];
        //        }

        //        if (m_pKifuData.m_nFirstPlayer == 2)
        //            szWhite = szManTurn[1 - m_pKifuData.m_nNigiriResult];
        //        else
        //        {
        //            if (m_pKifuData.m_setInfo.nHandicap > 0)
        //                szWhite = szManTurn[m_pKifuData.m_nFirstPlayer];
        //            else
        //                szWhite = szManTurn[1 - m_pKifuData.m_nFirstPlayer];
        //        }
        //    }
        //    else
        //    {
        //        int nLevel = (m_pKifuData.m_setInfo.nMasterEngine & 0xff) - 1;
        //        if (m_pKifuData.m_setInfo.nBlackPlayer == MBridge.SS_MAN)
        //        {
        //            szBlack = szManTurn[2];
        //            szWhite = szComTurn[nLevel];
        //        }
        //        else
        //        {
        //            szBlack = szComTurn[nLevel];
        //            szWhite = szManTurn[2];
        //        }
        //    }

        //    char szHandi[30];
        //    if (m_pKifuData.m_setInfo.nHandicap == 0)
        //        strcpy(szHandi, "互先");
        //    else if (m_pKifuData.m_setInfo.nHandicap == 1)
        //        strcpy(szHandi, "定先");
        //    else
        //        sprintf(szHandi, "%d子", m_pKifuData.m_setInfo.nHandicap);

        //    char szKomi[30];
        //    if ((m_pKifuData.m_setInfo.nHandicap > 0) || (m_pKifuData.m_setInfo.nGomi == 0))
        //        strcpy(szKomi, "なし");
        //    else if (m_pKifuData.m_setInfo.nGomi % 10 == 0)
        //        sprintf(szKomi, "%d目", m_pKifuData.m_setInfo.nGomi / 10);
        //    else
        //        sprintf(szKomi, "%d目半", m_pKifuData.m_setInfo.nGomi / 10);

        //    char szBoard[30];
        //    sprintf(szBoard, "%d路盤", m_pKifuData.m_setInfo.nBoardSize);

        //    char szKifu[256] = "0手";
        //    if (m_pKifuData.m_moves[0].nStoneNum > 0)
        //    {
        //        BOOL bEnd = Constants.FALSE;

        //        int nKifuSize = g_pSS_Interface->SS_GetKifuSize();
        //        if (nKifuSize >= 2)
        //        {
        //            MOVE move1, move2;
        //            g_pSS_Interface->SS_GetKifuMove(nKifuSize - 1, &move1);
        //            g_pSS_Interface->SS_GetKifuMove(nKifuSize, &move2);

        //            if ((move1.x == -1) && (move2.x == -1))
        //            {
        //                nKifuSize -= 2;
        //                bEnd = Constants.TRUE;
        //            }
        //        }

        //        if (nKifuSize > 0)
        //        {
        //            MOVE moveLast = m_pKifuData.m_moves[nKifuSize];
        //            g_pSS_Interface->SS_GetMoveString(szKifu, moveLast);
        //        }

        //        if (bEnd)
        //            strcat(szKifu, "（終局）");
        //    }

        //    sprintf(szContents, "黒番：%s\n白番：%s\n手合割：%s　コミ：%s\n碁盤：%s\n作成者：%s", szBlack, szWhite, szHandi, szKomi, szBoard, g_ReplayGameDoc.GetUserName());
        //    // sprintf(szContents, "黒番：%s\n白番：%s\n手合割：%s　コミ：%s\n碁盤：%s\n最終手：%s", szBlack, szWhite, szHandi, szKomi, szBoard, szKifu);
        //}

        //public BOOL ExportPauseData(TYPE_PAUSE_DATA type)
        //{
        //    switch (type)
        //    {
        //        case TYPE_PAUSE_DATA.ID_PAUSE_RATING:
        //            m_sysData.m_bPauseRating = Constants.TRUE;
        //            m_sysData.m_kifuRating = m_stopData;
        //            break;
        //        case TYPE_PAUSE_DATA.ID_PAUSE_CHALLENGE:
        //            m_sysData.m_bPauseChallenge = Constants.TRUE;
        //            m_sysData.m_kifuChallenge = m_stopData;
        //            break;
        //        case TYPE_PAUSE_DATA.ID_PAUSE_PAIR:
        //            m_sysData.m_bPausePair = Constants.TRUE;
        //            m_sysData.m_kifuPair = m_stopData;
        //            break;

        //    }
        //    return Constants.TRUE;
        //}
        //public BOOL ImportPauseData(TYPE_PAUSE_DATA type)
        //{
        //    switch (type)
        //    {
        //        case TYPE_PAUSE_DATA.ID_PAUSE_RATING:
        //            if (!m_sysData.m_bPauseRating)
        //                return Constants.FALSE;
        //            m_sysData.m_bPauseRating = Constants.FALSE;
        //            m_stopData = m_sysData.m_kifuRating;
        //            break;
        //        case TYPE_PAUSE_DATA.ID_PAUSE_CHALLENGE:
        //            if (!m_sysData.m_bPauseChallenge)
        //                return Constants.FALSE;
        //            m_sysData.m_bPauseChallenge = Constants.FALSE;
        //            m_stopData = m_sysData.m_kifuChallenge;
        //            break;
        //        case TYPE_PAUSE_DATA.ID_PAUSE_PAIR:
        //            if (!m_sysData.m_bPausePair)
        //                return Constants.FALSE;
        //            m_sysData.m_bPausePair = Constants.FALSE;
        //            m_stopData = m_sysData.m_kifuPair;
        //            break;
        //    }
        //    return Constants.TRUE;
        //}


        //public BOOL IsPauseData(TYPE_PAUSE_DATA type)
        //{
        //    switch (type)
        //    {
        //        case TYPE_PAUSE_DATA.ID_PAUSE_RATING:
        //            if (!m_sysData.m_bPauseRating)
        //                return Constants.FALSE;
        //            break;
        //        case TYPE_PAUSE_DATA.ID_PAUSE_CHALLENGE:
        //            if (!m_sysData.m_bPauseChallenge)
        //                return Constants.FALSE;
        //            break;
        //        case TYPE_PAUSE_DATA.ID_PAUSE_PAIR:
        //            if (!m_sysData.m_bPausePair)
        //                return Constants.FALSE;
        //            break;
        //    }
        //    return Constants.TRUE;
        //}
        public BOOL IsExistUserData()
        {
            //int nWriteBytes = sizeof(AUTO_SAVE_DATA);
            //AUTO_SAVE_DATA* pData = (AUTO_SAVE_DATA*)malloc64(sizeof(AUTO_SAVE_DATA));

            ////ASSERT(pData);

            //for (int i = 0; i < IgoSaveData.USERDATA_ID_COUNT; i++)
            //{
            //    int nAutoSaveSlotID = IgoSaveData.USERDATA_ID_START + i;

            //    if (pData)
            //    {
            //        if (CIgoSaveData::GetInstancePtr()->AutoLoadUserData((BYTE*)pData, nWriteBytes, nAutoSaveSlotID))
            //        {
            //            if (strlen(pData->m_chPlayerName) > 0)
            //            {
            //                free64(pData);
            //                return Constants.TRUE;
            //            }

            //        }
            //    }
            //}

            //free64(pData);
            //return Constants.FALSE;

            m_sysData.Load(OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).ReadBytes());
            if (OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).isOperateSuccess == true)
            {
                return Constants.TRUE;
            }
            else
            {
                return Constants.FALSE;
            }

        }
        public BOOL IsExistKifuData(int slot)
        {
            KIFU_INFO data = new KIFU_INFO();
            data.Load(OYC.AutuSave.Swtich_SaveData.GetSlot(slot, true).ReadBytes());
            if (OYC.AutuSave.Swtich_SaveData.GetSlot(slot, true).isOperateSuccess == true)
            {

                return Constants.TRUE;
            }
            else
            {

                return Constants.FALSE;
            }

        }
        public BOOL CheckSysData()//--check
        {

            //int nWriteBytes = sizeof(AUTO_SAVE_DATA);
            //BOOL bRet = Constants.FALSE;
            //AUTO_SAVE_DATA* pData = (AUTO_SAVE_DATA*)malloc64(sizeof(AUTO_SAVE_DATA));

            //ASSERT(pData);
            //if (m_nAutoSaveSlotID < 0)
            //    return 0;
            //if (pData)
            //{
            //    bRet = CIgoSaveData::GetInstancePtr()->AutoLoadUserData((BYTE*)pData, nWriteBytes, m_nAutoSaveSlotID);
            //}
            //else
            //{
            //    LOG_OUT("Malloc Error : new AUTO_SAVE_DATA\n");
            //}
            //free64(pData);

            //if (!bRet)
            //    return -1;
            //else if ((strlen(m_sysData.m_chPlayerName) <= 0) && (strcmp(m_sysData.m_chPlayerName, pData->m_chPlayerName) != 0))
            //    return 0;

            //return 1;


            //csc add
            //m_sysData.Load(OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).ReadBytes(true));
            if (OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).isOperateSuccess == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public BOOL LoadUserData()
        {
            //if (LoadSysData(&m_nAutoSaveSlotID))
            //{
            //    //LOG_OUT("LoadUserData : Sys(%s) ID(%d)\n", m_sysData.m_chPlayerName, m_nAutoSaveSlotID);

            //    Globals.g_OptionInfo.SetOptionSetInfo(m_sysData.m_option);
            //    Globals.g_RuleSetInfo = m_sysData.m_InfoRule;
            //    Globals.g_playRule = m_sysData.m_InfoRule;
            //    return Constants.TRUE;
            //}
            //return Constants.FALSE;


            if (LoadSysData())
            {
                Globals.g_OptionInfo.SetOptionSetInfo(ref m_sysData.m_option);
                Globals.g_RuleSetInfo = m_sysData.m_InfoRule.getCloneObject();
                Globals.g_playRule = m_sysData.m_InfoRule.getCloneObject();
                return Constants.TRUE;
            }
            return Constants.FALSE;

        }
        public BOOL SaveUserData()
        {
            //if (strlen(m_sysData.m_chPlayerName) <= 0)
            //{
            //    LOG_OUT("SaveUserData : Sys(%s) ID(%d)\n\n", m_sysData.m_chPlayerName, m_nAutoSaveSlotID);
            //    return Constants.FALSE;
            //}
            //m_sysData.m_option = Globals.g_OptionInfo.GetOptionSetInfo();
            //m_sysData.m_InfoRule = Globals.g_playRule;

            //return SaveSysData(&m_nAutoSaveSlotID);


            m_sysData.m_option = Globals.g_OptionInfo.GetOptionSetInfo();
            m_sysData.m_InfoRule = Globals.g_playRule.getCloneObject();

            return SaveSysData();
        }
        //public BOOL DeleteUserData()
        //{
        //    return DeleteSysData();
        //}
        public BOOL AutoLoadUserData()
        {
            //if (m_nAutoSaveSlotID < 0)
            //{
            //    LOG_OUT("AutoLoadUserData : Sys(%s) ID(%d)\n\n", m_sysData.m_chPlayerName, m_nAutoSaveSlotID);
            //    return Constants.FALSE;
            //}
            if (AutoLoadSysData(/*m_nAutoSaveSlotID*/))
            {
                //LOG_OUT("LoadUserData : Sys(%s) ID(%d)\n", m_sysData.m_chPlayerName, m_nAutoSaveSlotID);

                Globals.g_OptionInfo.SetOptionSetInfo(ref m_sysData.m_option);
                Globals.g_RuleSetInfo = m_sysData.m_InfoRule.getCloneObject();
                Globals.g_RuleSetInfo.AdjustValue();
                return Constants.TRUE;
            }
            return Constants.FALSE;
        }
        public BOOL AutoSaveUserData()//--check
        {
            //if ((strlen(m_sysData.m_chPlayerName) <= 0) || (m_nAutoSaveSlotID < 0))
            //{
            //    LOG_OUT("AutoSaveUserData : Sys(%s) ID(%d)\n\n", m_sysData.m_chPlayerName, m_nAutoSaveSlotID);
            //    return Constants.FALSE;
            //}
            m_sysData.m_option = Globals.g_OptionInfo.GetOptionSetInfo();
            m_sysData.m_InfoRule = Globals.g_RuleSetInfo.getCloneObject();
            return AutoSaveSysData(/*m_nAutoSaveSlotID*/);
        }
        public void InitAutoSaveData()
        {
            //m_sysData.m_bPauseRating = Constants.FALSE;
            //m_sysData.m_bPauseChallenge = Constants.FALSE;
            //m_sysData.m_bPausePair = Constants.FALSE;
            m_sysData.m_InfoRule.Init();
            m_sysData.m_option.st_option = Globals.OPTION_INIT.getCloneObject();
            m_sysData.m_option.updateObjectToArray();

            Globals.g_OptionInfo.SetOptionSetInfo(ref m_sysData.m_option);
            Globals.g_playRule = m_sysData.m_InfoRule.getCloneObject();//
            Globals.g_RuleSetInfo = m_sysData.m_InfoRule.getCloneObject();

        }
        //public ref char GetUserName() { return m_sysData.m_chPlayerName; }
        //public void SetUserName(ref char pszuserName)
        //{
        //    strcpy(m_sysData.m_chPlayerName, pszuserName);
        //}

        public int GetAutoSaveSlotID() { return m_nAutoSaveSlotID; }

        public void SetAutoSaveSlotID(int nSlotID) { m_nAutoSaveSlotID = nSlotID; }

        private BOOL SaveSysData(/*ref int pnAutoSaveID*/)
        {
            //int nWriteBytes = sizeof(AUTO_SAVE_DATA);

            //BOOL bRet = Constants.FALSE;
            //bRet = CIgoSaveData::GetInstancePtr()->SaveUserData((BYTE*)&m_sysData, nWriteBytes, m_sysData.m_chPlayerName, pnAutoSaveID);
            //return bRet;


            //if (OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).readCheckFlag == true)
            //{
                bool m_IsErrorSaved = false;
                OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).Delete();
                OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).Write(m_sysData.GetBytes(), ref m_IsErrorSaved);
                return Constants.TRUE;
            //}
            //else
            //    return Constants.FALSE;

        }
        private BOOL LoadSysData(/*ref int pnAutoSaveID*/)
        {
            //int nWriteBytes = sizeof(AUTO_SAVE_DATA);

            //BOOL bRet = Constants.FALSE;
            //bRet = CIgoSaveData::GetInstancePtr()->LoadUserData((BYTE*)&m_sysData, nWriteBytes, pnAutoSaveID);
            //return bRet;

            if (OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).isOperateSuccess == true)
            {
                m_sysData.Load(OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).ReadBytes());
                return Constants.TRUE;
            }
            else
                return Constants.FALSE;
        }
        //private BOOL DeleteSysData()
        //{
        //    BOOL bRet = Constants.FALSE;
        //    bRet = CIgoSaveData::GetInstancePtr()->DeleteUserData();
        //    return bRet;
        //}

        private BOOL AutoSaveSysData(/*int nAutoSaveID*/)//--check
        {
            //int nWriteBytes = sizeof(AUTO_SAVE_DATA);
            //BOOL bRet = Constants.FALSE;
            //bRet = CIgoSaveData::GetInstancePtr()->AutoSaveUserData((BYTE*)&m_sysData, nWriteBytes, m_sysData.m_chPlayerName, m_nAutoSaveSlotID);
            //return bRet;


            //---csc change
            //if (OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).readCheckFlag == true)
            //{
                bool m_IsErrorSaved = false;

                OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).Delete();
                OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).Write(m_sysData.GetBytes(), ref m_IsErrorSaved);
                return Constants.TRUE;
            //}
            //else
            //    return Constants.FALSE;
        }
        private BOOL AutoLoadSysData(/*int nAutoSaveID*/)
        {
            //int nWriteBytes = sizeof(AUTO_SAVE_DATA);

            //BOOL bRet = Constants.FALSE;
            //bRet = CIgoSaveData::GetInstancePtr()->AutoLoadUserData((BYTE*)&m_sysData, nWriteBytes, m_nAutoSaveSlotID);
            //return bRet;


            if (OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).isOperateSuccess == true)
            {
                m_sysData.Load(OYC.AutuSave.Swtich_SaveData.GetSlot(8, true).ReadBytes());
                return Constants.TRUE;
            }
            else
                return Constants.FALSE;
        }
        private DWORD GetCheckSum()
        {
            return 0;
        }
    }
    [System.Serializable]
    public class KIFU_DATA : ByteSerialize
    {
        // main save data.
        public PLAY_SETTING m_setInfo;

        public byte[] m_byIniBoard = new byte[361];
        public MOVE[] m_moves = new MOVE[MBridge.MAX_KIBO_COUNT];

        // Global Setting relation data.
        public int m_nFirstTurn;               // for boardedit mode : SS_BLACK, SS_WHITE, SS_NONE
        public int m_nNigiriResult;            // for nigiri setting game.
        public int m_nFirstPlayer;             // rule setting's first player. = g_RuleSetInfo.GetFirstPlayer();
        public KIFU_DATA()
        {
            m_setInfo = new PLAY_SETTING();
            m_byIniBoard = new byte[361];
            for (int i = 0; i < m_byIniBoard.Length; i++)
                m_byIniBoard[i] = 0;
            for (int i = 0; i < m_moves.Length; i++)
                m_moves[i] = new MOVE();
            // Global Setting relation data.
            m_nFirstTurn = 0;
            m_nNigiriResult = 0;
            m_nFirstPlayer = 0;
        }
        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            m_setInfo.Load(binReader);
            for (int i = 0; i < m_byIniBoard.Length; i++)
                Read(binReader, ref m_byIniBoard[i]);
            for (int i = 0; i < m_moves.Length; i++)
                m_moves[i].Load(binReader);

            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);

            m_setInfo.Save(binWriter);
            for (int i = 0; i < m_byIniBoard.Length; i++)
                Write(binWriter, m_byIniBoard[i]);
            for (int i = 0; i < m_moves.Length; i++)
                m_moves[i].Save(binWriter);

            return base.Save(binWriter);
        }
    };
    public class GAME_STOP_DATA : ByteSerialize
    {
        public RuleSetInfo m_rule;             // for Global settings.
        public GAME_MODE m_gameMode;           // for Global settings.
        public KIFU_DATA m_kifuData;           // for SS_INTERFACE.
        public GAME_STOP_DATA()
        {
            m_rule = new RuleSetInfo();
            m_gameMode = GAME_MODE.GAME_MODE_NONE;
            m_kifuData = new KIFU_DATA();
        }
        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            Read(binReader, ref m_rule.m_nSettingVals);
            Read(binReader, ref m_gameMode);
            m_kifuData.Load(binReader);

            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            Write(binWriter, m_rule.m_nSettingVals);
            Write(binWriter, m_gameMode);
            m_kifuData.Save(binWriter);
            return base.Save(binWriter);
        }
    };
    public class AUTO_SAVE_DATA : ByteSerialize
    {
        public string m_chPlayerName = new string(new char[GameDoc.MAX_USERNAME_LENGTH]);
        public CRuleSetInfo m_InfoRule = new CRuleSetInfo();                // for Global settings.
        public OptionSetInfo m_option = new OptionSetInfo();

        //public BOOL m_bPauseRating;
        //public GAME_STOP_DATA m_kifuRating = new GAME_STOP_DATA();
        //public BOOL m_bPauseChallenge;
        //public GAME_STOP_DATA m_kifuChallenge = new GAME_STOP_DATA();
        //public BOOL m_bPausePair;
        //public GAME_STOP_DATA m_kifuPair = new GAME_STOP_DATA();
        public AUTO_SAVE_DATA()
        {
            Reset();
        }
        public override void Reset()
        {
            m_chPlayerName = new string(new char[GameDoc.MAX_USERNAME_LENGTH - 1]);
            m_InfoRule = new CRuleSetInfo();                // for Global settings.
            m_option = new OptionSetInfo();

            //m_bPauseRating = false;
            //m_kifuRating = new GAME_STOP_DATA();
            //m_bPauseChallenge = false;
            //m_kifuChallenge = new GAME_STOP_DATA();
            //m_bPausePair = false;
            //m_kifuPair = new GAME_STOP_DATA();
        }
        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);

            Read(binReader, ref m_chPlayerName, GameDoc.MAX_USERNAME_LENGTH);
            m_InfoRule.Load(binReader);
            m_option.Load(binReader);


            //Read(binReader, ref m_bPauseRating);
            //m_kifuRating.Load(binReader);
            //Read(binReader, ref m_bPauseChallenge);
            //m_kifuChallenge.Load(binReader);
            //Read(binReader, ref m_bPausePair);
            //m_kifuPair.Load(binReader);
            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            Write(binWriter, m_chPlayerName, GameDoc.MAX_USERNAME_LENGTH);
            m_InfoRule.Save(binWriter);
            m_option.Save(binWriter);


            //Write(binWriter, m_bPauseRating);
            //m_kifuRating.Save(binWriter);
            //Write(binWriter, m_bPauseChallenge);
            //m_kifuChallenge.Save(binWriter);
            //Write(binWriter, m_bPausePair);
            //m_kifuPair.Save(binWriter);
            return base.Save(binWriter);
        }
    };
    public enum TYPE_PAUSE_DATA
    {
        ID_PAUSE_RATING = 0, ID_PAUSE_CHALLENGE, ID_PAUSE_PAIR
    };

    [System.Serializable]
    public class KIFU_INFO : ByteSerialize
    {
        public string kifu_date = "";
        public string kifu_time = "";
        public string kifu_kifuSize = "";
        public string kifu_handcap = "";
        public string kifu_p = "";
        public string kifu_p2 = "";
        public string checksum = "";

        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            Read(binReader, ref kifu_date, 20);
            Read(binReader, ref kifu_time, 20);
            Read(binReader, ref kifu_kifuSize, 20);
            Read(binReader, ref kifu_handcap, 20);
            Read(binReader, ref kifu_p, 20);
            Read(binReader, ref kifu_p2, 20);
            Read(binReader, ref checksum, 50);
            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            Write(binWriter, kifu_date, 20);
            Write(binWriter, kifu_time, 20);
            Write(binWriter, kifu_kifuSize, 20);
            Write(binWriter, kifu_handcap, 20);
            Write(binWriter, kifu_p, 20);
            Write(binWriter, kifu_p2, 20);
            Write(binWriter, checksum, 50);
            return base.Save(binWriter);
        }
    };
}
/**********************cpp******************************/

/////////////////////////////////User Data///////////////////////////////////////////



