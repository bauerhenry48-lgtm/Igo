using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Runtime.InteropServices;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public class GameEngineInterface
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        private const string LIBRARY_NAME = "IgoEngine";
#elif UNITY_SWITCH
        private const string LIBRARY_NAME = "__Internal";//"IgoDXEngine";
#endif


        public static IntPtr m_nEngine;
        public static bool isFirstEngine = true;
        public static void DoConstructEngine(byte[] strEnginePath)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoConstructEngine");
#endif
#if UNITY_EDITOR || UNITY_STANDALONE
            m_nEngine = ConstructEngine(strEnginePath, strEnginePath.Length);
#elif UNITY_SWITCH
			m_nEngine = ConstructEngine(strEnginePath, strEnginePath.Length);
#endif
            isFirstEngine = false;
        }

        public static void DoDeleteEngine()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoDeleteEngine");
#endif
            DeleteEngine(m_nEngine);
            isFirstEngine = true;
        }

        public static void DoSS_GetPlayInfo(ref PLAY_SETTING pInfo)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetPlayInfo");
#endif
            int[] data = new int[19];
            SS_GetPlayInfo(m_nEngine, data);
            pInfo.importData(data);
        }

        public static void DoSS_SetPlayInfo(PLAY_SETTING pSetInfo, int bNewGame)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetPlayInfo");
#endif
            SS_SetPlayInfo(m_nEngine, pSetInfo.exportData(), bNewGame);

        }

        public static int DoSS_GetStatus()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetStatus");
#endif
            return SS_GetStatus(m_nEngine);
        }

        public static void DoSS_SetStatus(int nStatus)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetStatus");
#endif
            SS_SetStatus(m_nEngine, nStatus);
        }

        public static int DoSS_GetTurn()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetTurn");
#endif
            return SS_GetTurn(m_nEngine);
        }

        public static void DoSS_NextTurn()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_NextTurn");
#endif
            SS_NextTurn(m_nEngine);
        }

        public static void DoSS_SetTurn(int nTurn)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetTurn");
#endif
            SS_SetTurn(m_nEngine, nTurn);
        }

        public static int DoSS_GetComColor()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetComColor");
#endif
            return SS_GetComColor(m_nEngine);
        }

        public static int DoSS_GetCurrentNum()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetCurrentNum");
#endif
            return SS_GetCurrentNum(m_nEngine);
        }

        public static int DoSS_GetKifuSize()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetKifuSize");
#endif
            return SS_GetKifuSize(m_nEngine);
        }

        public static void DoSS_GetKifuMove(int nStoneNum, ref MOVE pMove)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetKifuMove");
#endif
            int[] data = new int[12];
            SS_GetKifuMove(m_nEngine, nStoneNum, data);
            pMove.importData(data);
        }

        public static void DoSS_SetKifuMove(int i, ref MOVE pMove)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetKifuMove");
#endif
            SS_SetKifuMove(m_nEngine, i, pMove.exportData());
        }

        public static int DoSS_InitMoveKifu(int nInitMode)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_InitMoveKifu");
#endif
            return SS_InitMoveKifu(m_nEngine, nInitMode);
        }

        public static int DoSS_GetMove(int nMode, ref MOVE pMove)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetMove");
#endif
            int[] data = pMove.exportData();
            int ret = SS_GetMove(m_nEngine, nMode, data);
            pMove.importData(data);
            return ret;
        }

        public static void DoSS_GetBoard(byte[] byDBoard)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetBoard");
#endif
            SS_GetBoard(m_nEngine, byDBoard);
        }

        public static void DoSS_SetBoard(byte[] byDBoard)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetBoard");
#endif
            SS_SetBoard(m_nEngine, byDBoard);
        }

        public static void DoSS_GetIniBoard(byte[] byIniBoard)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetIniBoard");
#endif
            SS_GetIniBoard(m_nEngine, byIniBoard);
        }

        public static void DoSS_SetIniBoard(byte[] byIniDBoard)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetIniBoard");
#endif
            SS_SetIniBoard(m_nEngine, byIniDBoard);
        }

        public static int DoSS_IsEmptyBoard()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_IsEmptyBoard");
#endif
            return (int)SS_IsEmptyBoard(m_nEngine);
        }

        public static int DoSS_Replay(int nNumber)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_Replay");
#endif
            return SS_Replay(m_nEngine, nNumber);
        }

        public static int DoSS_Replay_Add(int nAddNumber)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_Replay_Add");
#endif
            return SS_Replay_Add(m_nEngine, nAddNumber);
        }

        public static int DoSS_GetBoardSize()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetBoardSize");
#endif
            return SS_GetBoardSize(m_nEngine);
        }

        public static int DoSS_GetPassCount()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetPassCount");
#endif
            return SS_GetPassCount(m_nEngine);
        }

        public static int DoSS_GetCurrentPlayer()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetCurrentPlayer");
#endif
            return SS_GetCurrentPlayer(m_nEngine);
        }

        public static int DoSS_GetDeadCount(int nNum)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetDeadCount");
#endif
            return SS_GetDeadCount(m_nEngine, nNum);
        }

        public static int DoSS_GetDeadToNum(int nNum, int nColor)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetDeadToNum");
#endif
            return SS_GetDeadToNum(m_nEngine, nNum, nColor);
        }

        public static int DoSS_GetTimeToNum(int nNum, int nColor)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetTimeToNum");
#endif
            return SS_GetTimeToNum(m_nEngine, nNum, nColor);
        }


        public static void DoSS_GetAhead(ref int pnColor, ref int pnScore)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetAhead");
#endif
            SS_GetAhead(m_nEngine, ref pnColor, ref pnScore);
        }

        public static void DoSS_SetAhead(int nColor, int nScore)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetAhead");
#endif
            SS_SetAhead(m_nEngine, nColor, nScore);
        }

        public static void DoSS_StopThink()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_StopThink");
#endif
            SS_StopThink(m_nEngine);
        }

        public static int DoSS_StartThink()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_StartThink");
#endif
            return SS_StartThink(m_nEngine);
        }

        public static int DoSS_IsThinking()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_IsThinking");
#endif
            return SS_IsThinking(m_nEngine);
        }

        public static void DoSS_SetThinkFlag(int nFlag)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetThinkFlag");
#endif
            SS_SetThinkFlag(m_nEngine, nFlag);
        }

        public static int DoSS_PutStone(MOVE pMove, int bOtherSelecting = 0)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_PutStone");
#endif
            return SS_PutStone(m_nEngine, pMove.exportData(), bOtherSelecting);
        }

        public static void DoSS_SetTimerFlag(int bFlag)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetTimerFlag");
#endif

        }

        public static void DoSetModifiedFlag(int bFlag)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSetModifiedFlag");
#endif

        }

        public static int DoSS_IsInConfirm()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_IsInConfirm");
#endif
            return SS_IsInConfirm(m_nEngine);
        }

        public static int DoSS_EndConfirm()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_EndConfirm");
#endif

            return SS_EndConfirm(m_nEngine);
        }


        public static void DoSS_GetPJMoves(ref int pnPCount, int[] pnPMoves, ref int pnJCount, int[] pnJMoves)
        {
            SS_GetPJMoves(m_nEngine, ref pnPCount, pnPMoves, ref pnJCount, pnJMoves);
        }

        public static int DoSS_StartConfirm()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_StartConfirm");
#endif
            return SS_StartConfirm(m_nEngine);
        }


        public static int DoSS_GetCandidates(int[] pMoves)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetCandidates");
#endif
            return SS_GetCandidates(m_nEngine, pMoves);
        }

        public static void DoSS_GetMoveString(  /*unsigned char*/ byte[] szKifu, int[] pMoves)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetMoveString");
#endif
            SS_GetMoveString(m_nEngine, szKifu, pMoves);
        }

        public static void DoSS_SetViewAreaBoard(byte[] byArea)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_SetViewAreaBoard");
#endif

            SS_SetViewAreaBoard(m_nEngine, byArea);
        }

        public static int DoSS_GetGameResult(float[] pfBScore, float[] pfWScore, float[] pfScore)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetGameResult");
#endif
            int nRet = SS_GetGameResult(m_nEngine, pfBScore, pfWScore, pfScore);
            return nRet;
        }

        public static void DoSS_GetGameResultString(byte[] pBlackString, byte[] pWhiteString, byte[] pKomiString1, byte[] pKomiString2, byte[] pKomiString3, byte[] pResultString)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetGameResultString");
#endif
            SS_GetGameResultString(m_nEngine, pBlackString, pWhiteString, pKomiString1, pKomiString2, pKomiString3, pResultString);
        }

        public static void DoSS_GetGameResultForAnimation(ref int pnResultStatus, ref int pnBigStatus)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetGameResultForAnimation");
#endif
            SS_GetGameResultForAnimation(m_nEngine, ref pnResultStatus, ref pnBigStatus);
        }


        public static void DoSS_GetTerritory(byte[] byDBoard, int nMode, int bMustGroupSimulFlag)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetTerritory");
#endif
            SS_GetTerritory(m_nEngine, byDBoard, nMode, bMustGroupSimulFlag);
        }

        // Edit
        public static void DoSS_OnEditBoard()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_OnEditBoard");
#endif
            SS_OnEditBoard(m_nEngine);
        }

        public static void DoSS_ExitEditBoard(int nExitMode)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_ExitEditBoard");
#endif
            SS_ExitEditBoard(m_nEngine, nExitMode);
        }

        public static int DoSS_PlaceKEdit(int x, int y, int nEdit)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_PlaceKEdit");
#endif
            return SS_PlaceKEdit(m_nEngine, x, y, nEdit);
        }

        public static void DoSS_StartKifuEdit()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_StartKifuEdit");
#endif
            SS_StartKifuEdit(m_nEngine);
        }

        public static void DoSS_GetMarkBoard(BYTE[] byBoard)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetMarkBoard");
#endif
            SS_GetMarkBoard(m_nEngine, byBoard);
        }

        public static void DoSS_EndKifuEdit(int nAccept)
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_EndKifuEdit");
#endif
            SS_EndKifuEdit(m_nEngine, nAccept);
            return;
        }

        public static int DoSS_GetThinkedMove()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_GetThinkedMove");
#endif
            return SS_GetThinkedMove(m_nEngine);
        }


        public static void DoSS_KifuModify()
        {
#if DEBUG
            UnityEngine.Debug.Log("DoSS_KifuModify");
#endif
            SS_KifuModify(m_nEngine);
        }

        //------------------------------------------
#if UNITY_EDITOR || UNITY_STANDALONE
        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr ConstructEngine(byte[] strEnginePath, int nLength);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void DeleteEngine(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetPlayInfo(IntPtr ppe, int[] pInfo);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetPlayInfo(IntPtr ppe, int[] pSetInfo, int bNewGame);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetStatus(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetStatus(IntPtr ppe, int nStatus);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetTurn(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_NextTurn(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetTurn(IntPtr ppe, int nTurn);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetComColor(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetCurrentNum(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetKifuSize(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetKifuMove(IntPtr ppe, int nStoneNum, int[] pMove);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetKifuMove(IntPtr ppe, int i, int[] pMove);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_InitMoveKifu(IntPtr ppe, int nInitMode);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetMove(IntPtr ppe, int nMode, int[] pMove);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetBoard(IntPtr ppe, byte[] byDBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetBoard(IntPtr ppe, byte[] byDBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetIniBoard(IntPtr ppe, byte[] byIniBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetIniBoard(IntPtr ppe, byte[] byIniDBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_IsEmptyBoard(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_Replay(IntPtr ppe, int nNumber);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_Replay_Add(IntPtr ppe, int nAddNumber);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetBoardSize(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetPassCount(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetCurrentPlayer(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetDeadCount(IntPtr ppe, int nNum);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetDeadToNum(IntPtr ppe, int nNum, int nColor);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetTimeToNum(IntPtr ppe, int nNum, int nColor);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetAhead(IntPtr ppe, ref int pnColor, ref int pnScore);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetAhead(IntPtr ppe, int nColor, int nScore);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_StopThink(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_StartThink(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_IsThinking(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetThinkFlag(IntPtr ppe, int nFlag);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_PutStone(IntPtr ppe, int[] pMove, int bOtherSelecting);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetTimerFlag(IntPtr ppe, int bFlag);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SetModifiedFlag(IntPtr ppe, int bFlag);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_IsInConfirm(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_EndConfirm(IntPtr ppe);


        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetPJMoves(IntPtr ppe, ref int pnPCount, int[] pnPMoves, ref int pnJCount, int[] pnJMoves);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_StartConfirm(IntPtr ppe);


        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetCandidates(IntPtr ppe, int[] pMoves);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetMoveString(IntPtr ppe, /*unsigned char*/byte[] szKifu, int[] pMoves);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetViewAreaBoard(IntPtr ppe, byte[] byArea);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetGameResult(IntPtr ppe, float[] pfBScore, float[] pfWScore, float[] pfScore);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetGameResultString(IntPtr ppe, byte[] pBlackString, byte[] pWhiteString, byte[] pKomiString1, byte[] pKomiString2, byte[] pKomiString3, byte[] pResultString);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetGameResultForAnimation(IntPtr ppe, ref int pnResultStatus, ref int pnBigStatus);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetTerritory(IntPtr ppe, byte[] byDBoard, int nMode, int bMustGroupSimulFlag);



        //// Edit
        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_OnEditBoard(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_ExitEditBoard(IntPtr ppe, int nExitMode);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_PlaceKEdit(IntPtr ppe, int x, int y, int nEdit);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_StartKifuEdit(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetMarkBoard(IntPtr ppe, BYTE[] byBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_EndKifuEdit(IntPtr ppe, int nAccept);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetThinkedMove(IntPtr ppe);
        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_KifuModify(IntPtr ppe);

#elif UNITY_SWITCH
        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr ConstructEngine(byte[] strEnginePath, int nlength);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void DeleteEngine(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetPlayInfo(IntPtr ppe, int[] pInfo);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetPlayInfo(IntPtr ppe, int[] pSetInfo, int bNewGame);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetStatus(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetStatus(IntPtr ppe, int nStatus);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetTurn(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_NextTurn(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetTurn(IntPtr ppe, int nTurn);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetComColor(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetCurrentNum(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetKifuSize(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetKifuMove(IntPtr ppe, int nStoneNum, int[] pMove);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetKifuMove(IntPtr ppe, int i, int[] pMove);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_InitMoveKifu(IntPtr ppe, int nInitMode);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetMove(IntPtr ppe, int nMode, int[] pMove);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetBoard(IntPtr ppe, byte[] byDBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetBoard(IntPtr ppe, byte[] byDBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetIniBoard(IntPtr ppe, byte[] byIniBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetIniBoard(IntPtr ppe, byte[] byIniDBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_IsEmptyBoard(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_Replay(IntPtr ppe, int nNumber);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_Replay_Add(IntPtr ppe, int nAddNumber);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetBoardSize(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetPassCount(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetCurrentPlayer(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetDeadCount(IntPtr ppe, int nNum);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetDeadToNum(IntPtr ppe, int nNum, int nColor);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetTimeToNum(IntPtr ppe, int nNum, int nColor);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetAhead(IntPtr ppe, ref int pnColor, ref int pnScore);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetAhead(IntPtr ppe, int nColor, int nScore);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_StopThink(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_StartThink(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_IsThinking(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetThinkFlag(IntPtr ppe, int nFlag);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_PutStone(IntPtr ppe, int[] pMove, int bOtherSelecting);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetTimerFlag(IntPtr ppe, int bFlag);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SetModifiedFlag(IntPtr ppe, int bFlag);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_IsInConfirm(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_EndConfirm(IntPtr ppe);


        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetPJMoves(IntPtr ppe, ref int pnPCount, int[] pnPMoves, ref int pnJCount, int[] pnJMoves);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_StartConfirm(IntPtr ppe);


        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetCandidates(IntPtr ppe, int[] pMoves);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetMoveString(IntPtr ppe, /*unsigned char*/byte[] szKifu, int[] pMoves);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_SetViewAreaBoard(IntPtr ppe, byte[] byArea);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetGameResult(IntPtr ppe, float[] pfBScore, float[] pfWScore, float[] pfScore);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetGameResultString(IntPtr ppe, byte[] pBlackString, byte[] pWhiteString, byte[] pKomiString1, byte[] pKomiString2, byte[] pKomiString3, byte[] pResultString);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetGameResultForAnimation(IntPtr ppe, ref int pnResultStatus, ref int pnBigStatus);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetTerritory(IntPtr ppe, byte[] byDBoard, int nMode, int bMustGroupSimulFlag);



        //// Edit
        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_OnEditBoard(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_ExitEditBoard(IntPtr ppe, int nExitMode);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_PlaceKEdit(IntPtr ppe, int x, int y, int nEdit);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_StartKifuEdit(IntPtr ppe);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_GetMarkBoard(IntPtr ppe, BYTE[] byBoard);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SS_EndKifuEdit(IntPtr ppe, int nAccept);

        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SS_GetThinkedMove(IntPtr ppe);
        [DllImport(LIBRARY_NAME, CallingConvention = CallingConvention.Cdecl)]
		private static extern void SS_KifuModify(IntPtr ppe);
#endif
    }
}