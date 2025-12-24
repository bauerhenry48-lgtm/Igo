using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using System.Runtime.InteropServices;
//http://answers.unity3d.com/questions/34606/how-do-i-pass-arrays-from-c-to-c-in-unity-if-at-al.html
//How do I Pass Arrays from C++ to C# in Unity, if at all Possible?
//http://answers.unity3d.com/questions/1249732/how-to-use-shared-memory-in-unity.html
//How to use shared memory in Unity ?
//https://stackoverflow.com/questions/665573/multidimensional-arrays-in-a-struct-in-c-sharp
//Multidimensional Arrays in a struct in C#

namespace IgoGame
{
    using BOOL = System.Boolean;
    static class Constants
    {
        public const BOOL TRUE = true;
        public const BOOL FALSE = false;
    }

    /***************************************************************************************
                    GAME_MODE definition.
    ****************************************************************************************/
    public enum GAME_MODE
    {
        GAME_MODE_NONE = 0,
        GAME_MODE_CPU = 0x0010,
        GAME_MODE_2P = 0x0020,

        GAME_MODE_NEW = 0x0001,
        GAME_MODE_CONT = 0x0002,

        MODE_CPU_NEW = GAME_MODE_CPU | GAME_MODE_NEW,           // VS対局
        MODE_2P_NEW = GAME_MODE_2P | GAME_MODE_NEW,             // 2P新規対局
        MODE_CPU_CONT = GAME_MODE_CPU | GAME_MODE_CONT,         // VS再開対局
        MODE_2P_CONT = GAME_MODE_2P | GAME_MODE_CONT,           // 2P再開対局

        MODE_KIFU_INPUT = 0x0100,                               // 初めが棋譜入力モード
        MODE_KIFU_REPLAY = 0x0400,                              // 初めが棋譜再現モード
        MODE_BOARD_EDIT = 0x0200,
    };
    public enum Applet_MODE
    {
        One_Mode = 1,
        Two_Mode = 2,
    };
    public class Globals
    {
        public static Applet_MODE applet_Mode = Applet_MODE.Two_Mode;

        //UI part
        public static bool g_KeyEnable = false;
        public static int g_kifuSaveSlot = -1;

        public static string[] cszKifuNum = new string[19] { " 1", " 2", " 3", " 4", " 5", " 6", " 7", " 8", " 9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19" };
        public static string[] cszKifuNum1 = new string[19]  {"　一","　二","　三","　四","　五","　六","　七","　八","　九",
                "　十","十一","十二","十三","十四","十五","十六","十七","十八","十九"};

        //extern time_t64			g_dwPlayTime;
        //    time_t64 g_dwPlayTime = 0;
        //    const char* __szLevel[] = {
        //    "入門", "9級","8級","7級","6級","5級","4級","3級","2級","1級","初段","二段",
        //};

        public readonly static int[] OP_VALUE_MAX = new int[(int)OptionSetInfo_Values.OP_MAX]
                                                {
                                                    5, 2, 4, 2, 2,
                                                    11, 3, 2, 2, 3
                                                    //,2
                                                };
        public readonly static StOptionSetInfo OPTION_INIT = new StOptionSetInfo(
                                                        0, 0, 0, 1, 0,
                                                        1, 2, 1, 0, 0
                                                        //,1
                                                    );
      
        public readonly static int[] OPP_TAB_ITEM_NUM = new int[(int)OPP_TAB_MODE.OPP_TAB_MAX] { 3, 3, 3, 1};
        public readonly static int[][] OPP_OPID_ARRAY = new int[(int)OPP_TAB_MODE.OPP_TAB_MAX][/*4*/]
        {
            new int[]{
                        (int)OptionSetInfo_Values.OP_BGM,
                        (int)OptionSetInfo_Values.OP_SOUND_EFFECT,
                        (int)OptionSetInfo_Values.OP_BGTYPE
                    },
            new int[]{
                        (int)OptionSetInfo_Values.OP_ATARI,
                        (int)OptionSetInfo_Values.OP_JOSEKI,
                        (int) OptionSetInfo_Values.OP_STONE_MARK,
                    },
            new int[]{
                        (int) OptionSetInfo_Values.OP_KIFU_SPEED,
                        (int) OptionSetInfo_Values.OP_REAL_TERR,
                        (int) OptionSetInfo_Values.OP_SE
                        //(int) OptionSetInfo_Values.OP_2TOUCH/*, OP_BACKTOUCH*/ 
                     },
            new int[]{
                        (int) OptionSetInfo_Values.OP_EXTEND
                    }
        };



        public readonly static int[] RULE_ITEM_NUM = new int[(int)RULE_MODE.RULESET_MAX] { 6, 4, 3/*, 2*/ };
        public readonly static int[] RULE_TAB_NUM = new int[(int)RULE_MODE.RULESET_MAX] { 2, 2, 1/*, 1*/ };
        public readonly static int[][] RULE_TAB_ITEM_NUM = new int[(int)RULE_MODE.RULESET_MAX][/*3*/]
                                                    {
                                                        new int[]{3, 3},
                                                        new int[]{3, 1},
                                                        new int[]{3},
                                                        /*new int[]{2}*/
                                                    };
        public readonly static int[][,] RULE_OPID_ARRAY = new int[(int)RULE_MODE.RULESET_MAX][,/*2][4*/]
                                {
                                    new int[,] {
                                        {
                                            (int)RuleSetInfo_Values.RULE_SETTING_LEVEL,
                                            (int)RuleSetInfo_Values.RULE_SETTING_PLAYER,
                                            (int)RuleSetInfo_Values.RULE_SETTING_HANDI,
                                            
                                        },
                                        {
                                            (int)RuleSetInfo_Values.RULE_SETTING_GOMI,
                                            (int)RuleSetInfo_Values.RULE_SETTING_BOARD,
                                            (int)RuleSetInfo_Values.RULE_SETTING_FIRST,
                                            
                                        }
                                    },
                                    new int[,] {
                                        {
                                            (int)RuleSetInfo_Values.RULE_SETTING_PLAYER,
                                            (int)RuleSetInfo_Values.RULE_SETTING_HANDI,
                                            (int)RuleSetInfo_Values.RULE_SETTING_GOMI
                                        },
                                        {
                                            (int)RuleSetInfo_Values.RULE_SETTING_BOARD,
                                            (int)RuleSetInfo_Values.RULE_SETTING_BOARD,
                                            (int)RuleSetInfo_Values.RULE_SETTING_BOARD,
                                        }
                                    },
                                    new int[,] {
                                        {
                                            (int)RuleSetInfo_Values.RULE_SETTING_HANDI,
                                            (int)RuleSetInfo_Values.RULE_SETTING_GOMI,
                                            (int)RuleSetInfo_Values.RULE_SETTING_BOARD
                                        },
                                    },
                                    //new int[,] {
                                    //    {
                                    //        (int)RuleSetInfo_Values.RULE_SETTING_LEVEL,
                                    //        (int)RuleSetInfo_Values.RULE_SETTING_PAIR_FIRST
                                    //    },
                                    //}
                                };
        public readonly static int[] RULE_MAX = new int[(int)RuleSetInfo_Values.RULE_SETTING_COUNT] { 12, 3, 10, 20, 3, 3, /*2, 3*/ };

        public static COptionSetInfo g_OptionInfo = new COptionSetInfo();
        public static CRuleSetInfo g_RuleSetInfo = new CRuleSetInfo();
        public static CUserInfo g_UserInfo = new CUserInfo();
        public static CRuleSetInfo g_playRule = new CRuleSetInfo();
        public static GameDoc g_ReplayGameDoc = new GameDoc();


        public static bool IS_CPU_GAME(GAME_MODE a)
        {
            return (int)(a & GAME_MODE.GAME_MODE_CPU) != 0;
        }
        public static bool IS_2P_GAME(GAME_MODE a)
        {
            return (int)(a & GAME_MODE.GAME_MODE_2P) != 0;
        }
        public static bool IS_NEW_GAME(GAME_MODE a)
        {
            return (int)(a & GAME_MODE.GAME_MODE_NEW) != 0;
        }
        public static bool IS_CONT_GAME(GAME_MODE a)
        {
            return (int)(a & GAME_MODE.GAME_MODE_CONT) != 0;
        }
        //public static bool IS_PAIR_GAME(GAME_MODE a)
        //{
        //    return (int)((a & GAME_MODE.GAME_MODE_PAIR) == GAME_MODE.GAME_MODE_PAIR)
        //}
        public static BOOL IsCpuGame()
        {
            return (IS_CPU_GAME(g_UserInfo.GetGameMode()) ? Constants.TRUE : Constants.FALSE);
        }
        public static BOOL Is2PGame()
        {
            return (IS_2P_GAME(g_UserInfo.GetGameMode()) ? Constants.TRUE : Constants.FALSE);
        }
        public static BOOL IsNewGame()
        {
            return (IS_NEW_GAME(g_UserInfo.GetGameMode()) ? Constants.TRUE : Constants.FALSE);
        }
        public static BOOL IsContinueGame()
        {
            return (IS_CONT_GAME(g_UserInfo.GetGameMode()) ? Constants.TRUE : Constants.FALSE);
        }
        //public static IsPairGame()
        //{
        //    return (IS_PAIR_GAME(g_UserInfo.GetGameMode()) ? Constants.TRUE : Constants.FALSE);
        //}

        public static BOOL AutoSaveProc()//--check
        {
            //	return;
            BOOL nCheck = g_ReplayGameDoc.CheckSysData();
            if (!nCheck)
            {
                //PRINTF("Auto Save : File Check Failed!");
                return Constants.FALSE;
            }
            if (!g_ReplayGameDoc.AutoSaveUserData())
            {
                //PRINTF("Auto Save : File Save Failed!");
                return Constants.FALSE;
            }
            //PRINTF("Auto Save : File Save Success!");
            return Constants.TRUE;
        }

        public static uint GetTickCount()
        {
            // return (uint)Environment.TickCount;
            return (uint)Time.realtimeSinceStartup;
        }


    }
    /***************************************************************************************
                    class COptionSetInfo
    ****************************************************************************************/
    public enum STONE_VIEW
    {
        NORMAL_VIEW = 0,
        WHITE_VIEW,
        BLACK_VIEW,
        BLINDE_VIEW
    };
    public enum OptionSetInfo_Values
    {
        OP_BGM = 0,
        OP_SOUND_EFFECT,//add
        OP_BGTYPE,
        OP_ATARI,
        OP_JOSEKI,
        OP_STONE_MARK,
        OP_KIFU_SPEED,
        OP_REAL_TERR,
        OP_SE,
        OP_EXTEND,
        //OP_2TOUCH,
        OP_MAX,
    };
    public class StOptionSetInfo : ByteSerialize
    {
        public int nBGM;               //対局中に再生するBGMを選びます。	0:ランダム  1:Aタイプ  2:Bタイプ  3:Cタイプ  4:OFF
        public int nSoundEffect;        //ＯＮ/ＯＦＦ
        public int nBGType;            //対局画面の背景を選びます。		0:ランダム  1:Aタイプ  2:Bタイプ  3:Cタイプ
        public int nAtariWarn;         //アタリになった時に警告メッセージを表示します。
        public int nShowJoseki;        //対局中に定石手のガイド表示を行います。
        public int nStoneMark;         //碁石上に表示する手順の設定を行います。	0:最終手のみ  1:全て表示  2:OFF.
        public int nKifuReplaySpeed;   //棋譜の自動再生時の速度を選びます。		0:ゆっくり  1:ふつう  2:はやい
        public int nRealTerr;          //対局中、常に地合が表示されます。
        public int nSE;                //打たれた石の位置を読み上げます。
                                       //	int			nStoneView;			// 0 : 標準, 1 : 一色碁（白）, 2 : 一色碁（黒）, 3 : 目隠し碁

        public int nExtendType;        //手動/自動
        //public int n2Touch;            //Off/On
                                       //	int			nBackTouch;			//Off/On
        public StOptionSetInfo(int BGM,
                                int SoundEffect,
                                int BGType,
                                int AtariWarn,
                                int ShowJoseki,
                                int StoneMark,
                                int KifuReplaySpeed,
                                int RealTerr,
                                int SE,
                                int ExtendType
                                /*,
                                int b2Touch*/)
        {
            //Debug.Log("StOptionSetInfo0 initial");

            nBGM = BGM;
            nSoundEffect = SoundEffect;
            nBGType = BGType;
            nAtariWarn = AtariWarn;
            nShowJoseki = ShowJoseki;
            nStoneMark = StoneMark;
            nKifuReplaySpeed = KifuReplaySpeed;
            nRealTerr = RealTerr;
            nSE = SE;
            nExtendType = ExtendType;
            //n2Touch = b2Touch;
        }
        public StOptionSetInfo()
        {
            //Debug.Log("StOptionSetInfo1 initial");

            nBGM = 0;
            nSoundEffect = 0;
            nBGType = 0;
            nAtariWarn = 0;
            nShowJoseki = 0;
            nStoneMark = 0;
            nKifuReplaySpeed = 0;
            nRealTerr = 0;
            nSE = 0;
            nExtendType = 0;
            //n2Touch = 0;
        }
        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            Read(binReader, ref nBGM);
            Read(binReader, ref nSoundEffect);
            Read(binReader, ref nBGType);
            Read(binReader, ref nAtariWarn);
            Read(binReader, ref nShowJoseki);
            Read(binReader, ref nStoneMark);
            Read(binReader, ref nKifuReplaySpeed);
            Read(binReader, ref nRealTerr);
            Read(binReader, ref nSE);
            
            // Backward compatibility: Handle old save files without nExtendType
            try
            {
                Read(binReader, ref nExtendType);
            }
            catch (System.IO.EndOfStreamException)
            {
                nExtendType = 0; // Default value for old save files
            }
            
            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            Write(binWriter, nBGM);
            Write(binWriter, nSoundEffect);
            Write(binWriter, nBGType);
            Write(binWriter, nAtariWarn);
            Write(binWriter, nShowJoseki);
            Write(binWriter, nStoneMark);
            Write(binWriter, nKifuReplaySpeed);
            Write(binWriter, nRealTerr);
            Write(binWriter, nSE);
            Write(binWriter, nExtendType);
            return base.Save(binWriter);
        }
        public StOptionSetInfo getCloneObject()
        {
            StOptionSetInfo temp = new StOptionSetInfo();
            temp.nBGM = this.nBGM;
            temp.nSoundEffect = this.nSoundEffect;
            temp.nBGType = this.nBGType;
            temp.nAtariWarn = this.nAtariWarn;
            temp.nShowJoseki = this.nShowJoseki;
            temp.nStoneMark = this.nStoneMark;
            temp.nKifuReplaySpeed = this.nKifuReplaySpeed;
            temp.nRealTerr = this.nRealTerr;
            temp.nSE = this.nSE;
            temp.nExtendType = this.nExtendType;
            return temp;
        }
    };
    //[StructLayout(LayoutKind.Explicit)]
    public class OptionSetInfo : ByteSerialize
    {
        public StOptionSetInfo st_option;
        public int[] m_nOptions;
        //[FieldOffset(0)] public StOptionSetInfo st_option;
        //[FieldOffset(0)] public int[] m_nOptions = new int[(int)OptionSetInfo_Values.OP_MAX];
        //   union
        //{
        //	StOptionSetInfo st_option;
        //       int m_nOptions[OP_MAX];
        //   };
        public OptionSetInfo()
        {
            //Debug.Log("OptionSetInfo initial");
            st_option = new StOptionSetInfo();
            m_nOptions = new int[(int)OptionSetInfo_Values.OP_MAX];
            System.Array.Clear(m_nOptions, 0, m_nOptions.Length);
            
        }
        public void updateObjectToArray()
        {
            m_nOptions[0]= st_option.nBGM;
            m_nOptions[1]= st_option.nSoundEffect;
            m_nOptions[2]= st_option.nBGType;
            m_nOptions[3]= st_option.nAtariWarn;
            m_nOptions[4]= st_option.nShowJoseki;
            m_nOptions[5]= st_option.nStoneMark;
            m_nOptions[6]= st_option.nKifuReplaySpeed;
            m_nOptions[7]= st_option.nRealTerr;
            m_nOptions[8]= st_option.nSE;
            if (m_nOptions.Length > 9)
                m_nOptions[9]= st_option.nExtendType;
        }
        public void updateArrayToObject()
        {
            st_option.nBGM = m_nOptions[0];
            st_option.nSoundEffect = m_nOptions[1];
            st_option.nBGType = m_nOptions[2];
            st_option.nAtariWarn = m_nOptions[3];
            st_option.nShowJoseki = m_nOptions[4];
            st_option.nStoneMark = m_nOptions[5];
            st_option.nKifuReplaySpeed = m_nOptions[6];
            st_option.nRealTerr = m_nOptions[7];
            st_option.nSE = m_nOptions[8];
            if (m_nOptions.Length > 9)
                st_option.nExtendType = m_nOptions[9];
        }
        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            st_option.Load(binReader);
            
            // Read array with backward compatibility for old save files
            long startPos = binReader.BaseStream.Position;
            long remainingBytes = binReader.BaseStream.Length - startPos;
            int numIntsAvailable = (int)(remainingBytes / 4); // 4 bytes per int32
            
            if (numIntsAvailable >= m_nOptions.Length)
            {
                // New save file with all fields
                Read(binReader, ref m_nOptions);
            }
            else
            {
                // Old save file: read available data, set rest to defaults
                for (int i = 0; i < m_nOptions.Length; i++)
                {
                    if (i < numIntsAvailable)
                    {
                        m_nOptions[i] = binReader.ReadInt32();
                    }
                    else
                    {
                        m_nOptions[i] = 0; // Default value for new fields
                    }
                }
            }
            
            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            st_option.Save(binWriter);
            Write(binWriter, m_nOptions);
            return base.Save(binWriter);
        }
        public OptionSetInfo getCloneObject()
        {
            OptionSetInfo temp = new OptionSetInfo();
            temp.st_option.nBGM = this.st_option.nBGM;
            temp.st_option.nSoundEffect = this.st_option.nSoundEffect;
            temp.st_option.nBGType = this.st_option.nBGType;
            temp.st_option.nAtariWarn = this.st_option.nAtariWarn;
            temp.st_option.nShowJoseki = this.st_option.nShowJoseki;
            temp.st_option.nStoneMark = this.st_option.nStoneMark;
            temp.st_option.nKifuReplaySpeed = this.st_option.nKifuReplaySpeed;
            temp.st_option.nRealTerr = this.st_option.nRealTerr;
            temp.st_option.nSE = this.st_option.nSE;
            for (int i = 0; i < m_nOptions.Length; i++)
                temp.m_nOptions[i] = this.m_nOptions[i];
            return temp;
        }
        public bool isSameObject(OptionSetInfo temp)
        {
            if (temp.st_option.nBGM != this.st_option.nBGM)
                return false;
            if (temp.st_option.nSoundEffect != this.st_option.nSoundEffect)
                return false;
            if (temp.st_option.nBGType != this.st_option.nBGType)
                return false;
            if (temp.st_option.nAtariWarn != this.st_option.nAtariWarn)
                return false;
            if (temp.st_option.nShowJoseki != this.st_option.nShowJoseki)
                return false;
            if (temp.st_option.nStoneMark != this.st_option.nStoneMark)
                return false;
            if (temp.st_option.nKifuReplaySpeed != this.st_option.nKifuReplaySpeed)
                return false;
            if (temp.st_option.nRealTerr != this.st_option.nRealTerr)
                return false;
            if (temp.st_option.nSE != this.st_option.nSE)
                return false;
            for (int i = 0; i < m_nOptions.Length; i++)
            {
                if (temp.m_nOptions[i] != this.m_nOptions[i])
                    return false;
            }
            return true;
        }

    };
    public enum OPP_TAB_MODE
    {
        OPP_TAB_1 = 0,
        OPP_TAB_2,
        OPP_TAB_3,
        OPP_TAB_4,
        OPP_TAB_MAX
    };
    public class COptionSetInfo 
    {
        private OptionSetInfo m_option = new OptionSetInfo();//init함수에서 다시 초기값들을 설정한다.
        private int m_nTab;
        private int m_nFocus;
        private BOOL[] m_bOptActive = new BOOL[(int)OptionSetInfo_Values.OP_MAX];

        public COptionSetInfo()
        {
            //Debug.Log("COptionSetInfo initial");

            Init();
        }
        ~COptionSetInfo() { }
        public void Init()
        {
            for (int i = 0; i < (int)OptionSetInfo_Values.OP_MAX; i++)
                m_bOptActive[i] = Constants.TRUE;
            m_option.st_option = Globals.OPTION_INIT.getCloneObject();//초기값들을 설정한다.
            m_option.updateObjectToArray();

            UpdateActivity(-1);
        }
        public int GetPlayBGM() { return m_option.st_option.nBGM; }
        public int IsSoundEffect() { return m_option.st_option.nSoundEffect; }
        public int GetPlayBGType() { return m_option.st_option.nBGType; }
        public BOOL IsAtariWarn() { return (m_option.st_option.nAtariWarn == 0 ? Constants.TRUE : Constants.FALSE); }
        public BOOL IsShowJoseki() { return (m_option.st_option.nShowJoseki == 0 ? Constants.TRUE : Constants.FALSE); }
        public int GetStoneMark() { return m_option.st_option.nStoneMark; }
        public int GetKifuSpeed() { return (m_option.st_option.nKifuReplaySpeed); }
        public BOOL IsRealTerri() { return (m_option.st_option.nRealTerr == 0 ? Constants.TRUE : Constants.FALSE); }
        public BOOL IsPlaySE() { return (m_option.st_option.nSE == 0 ? Constants.TRUE : Constants.FALSE); }
        public BOOL IsPlayBGM() { return m_option.st_option.nBGM != 4; }
        //public int GetExtendType() { return m_option.st_option.nExtendType; }
        //public BOOL Is2Touch() { return (m_option.st_option.n2Touch == 0 ? Constants.TRUE : Constants.FALSE); }//csc change int->BOOL
        public int GetSettingIndex() { return Globals.OPP_OPID_ARRAY[m_nTab][m_nFocus]; }
        public int GetVal(int nIndex)
        {
            //ASSERT((nIndex >= 0) && (nIndex < OP_MAX));
            return m_option.m_nOptions[nIndex];
        }
        public void SetVal(int nIndex, int nValue)
        {
            //ASSERT((nIndex >= 0) && (nIndex < OP_MAX));
            //ASSERT((nValue >= 0) && (nValue < OP_VALUE_MAX[nIndex]));
            m_option.m_nOptions[nIndex] = nValue;
            m_option.updateArrayToObject();
        }
        public BOOL NextValue()
        {
            if (IsActive(GetSettingIndex()) == Constants.FALSE)
                return Constants.FALSE;

            //ASSERT((GetSettingIndex() >= 0) && (GetSettingIndex() < OP_MAX));
            if (++m_option.m_nOptions[GetSettingIndex()] >= Globals.OP_VALUE_MAX[GetSettingIndex()])
                m_option.m_nOptions[GetSettingIndex()] = 0;
            m_option.updateArrayToObject();
            UpdateActivity(GetSettingIndex());
            return Constants.TRUE;
        }
        public BOOL PrevValue()
        {
            if (IsActive(GetSettingIndex()) == Constants.FALSE)
                return Constants.FALSE;

            //ASSERT((GetSettingIndex() >= 0) && (GetSettingIndex() < OP_MAX));
            if (--m_option.m_nOptions[GetSettingIndex()] < 0)
                m_option.m_nOptions[GetSettingIndex()] = Globals.OP_VALUE_MAX[GetSettingIndex()] - 1;
            m_option.updateArrayToObject();
            UpdateActivity(GetSettingIndex());
            return Constants.TRUE;
        }
        public BOOL NextFocus()
        {
            int nOld = m_nFocus;
            m_nFocus++;
            if (m_nFocus >= Globals.OPP_TAB_ITEM_NUM[m_nTab])
                m_nFocus = 0;
            return (nOld != m_nFocus);
        }
        public BOOL PrevFocus()
        {
            int nOld = m_nFocus;
            m_nFocus--;
            if (m_nFocus < 0)
                m_nFocus = Globals.OPP_TAB_ITEM_NUM[m_nTab] - 1;
            return (nOld != m_nFocus);
        }
        public BOOL SelectFocus(int nIndex)
        {
            if (nIndex < 0)
                return Constants.FALSE;
            if (nIndex >= Globals.OPP_TAB_ITEM_NUM[m_nTab])
                return Constants.FALSE;

            m_nFocus = nIndex;
            return Constants.TRUE;
        }
        public BOOL NextTab()
        {
            int nOld = m_nTab;
            do
            {
                m_nTab++;
                if (m_nTab >= (int)OPP_TAB_MODE.OPP_TAB_MAX)
                    m_nTab = 0;

                if (m_nTab == nOld)
                    return Constants.FALSE;

                if (SetFocus_Tab()) break;
            } while (true);
            return Constants.TRUE;
        }
        public BOOL PrevTab()
        {
            int nOld = m_nTab;
            do
            {
                m_nTab--;
                if (m_nTab < 0)
                    m_nTab = (int)OPP_TAB_MODE.OPP_TAB_MAX - 1;

                if (m_nTab == nOld)
                    return Constants.FALSE;

                if (SetFocus_Tab()) break;
            } while (true);
            return Constants.TRUE;
        }
        public BOOL SelectTab(int nIndex)
        {
            if (nIndex < 0)
                return Constants.FALSE;
            if (nIndex >= (int)OPP_TAB_MODE.OPP_TAB_MAX)
                return Constants.FALSE;

            int nOld = m_nTab;
            m_nTab = nIndex;
            if (!SetFocus_Tab())
            {
                m_nTab = nOld;
                return Constants.FALSE;
            }
            return Constants.TRUE;
        }
        public BOOL SetFocus_Tab()
        {
            m_nFocus = 0;
            return Constants.TRUE;
        }
        public int GetOptionNum_InTab(int nSettingIndex)
        {
            for (int i = 0; i < Globals.OPP_TAB_ITEM_NUM[m_nTab]; i++)
            {
                if (Globals.OPP_OPID_ARRAY[m_nTab][i] == nSettingIndex)
                {
                    return i;
                }
            }
            return -1;
        }
        public BOOL IsActive(int nIndex)
        {
            if (nIndex < 0 || nIndex >= (int)OptionSetInfo_Values.OP_MAX)
            {
                //ASSERT(FALSE);
                return Constants.TRUE;
            }
            return m_bOptActive[nIndex];
        }
        public void UpdateActivity(int nSelIndex) { }
        public int GetTabIndex() { return m_nTab; }
        public int GetFocusIndex() { return m_nFocus; }
        //////////////////////////////////////////////////////////////////////////
        public STONE_VIEW GetStoneView() { return (int)STONE_VIEW.NORMAL_VIEW; }
        public void SetStoneView(int val) { }
        public OptionSetInfo GetOptionSetInfo()
        {
            return m_option;
        }
        public void SetOptionSetInfo(ref OptionSetInfo optInfo)
        {
            m_option = optInfo;
            m_option.updateObjectToArray();
            UpdateActivity(-1);
        }
    };
    /***************************************************************************************
				    class CRuleSetInfo
    ****************************************************************************************/
    public enum RuleSetInfo_Values
    {
        RULE_SETTING_LEVEL = 0,
        RULE_SETTING_PLAYER,
        RULE_SETTING_HANDI,
        RULE_SETTING_GOMI,
        RULE_SETTING_BOARD,
        RULE_SETTING_FIRST,
        //RULE_SETTING_PAIR_FIRST,
        RULE_SETTING_COUNT
    };
    public class RuleSetInfo_Data : ByteSerialize
    {
        public int nCpuLevel;          // 0~11 : 入門/9級/8級/7級/6級/5級/4級/3級/2級/1級/初段/二段
        public int nFirstPlayer;       // 0~2  : プレイヤー１/プレイヤー２/ニギリ
        public int nHandicap;          // 0~9  : 互先/定先/2子/3子/4子/5子/6子/7子/8子/9子
        public int nKomi;              // 0~19 : なし/半目/1目/1目半/・・・6目半/7目/7目半/8目/8目半/9目/9目半
        public int nBoardSize;         // 0~2  : 9路/13路/19路
        public int nFirstMove;         // 0~2  : 指定しない/右上/左下
                                       //			int			n2PInput;			// 0~1  : ON/OFF
        //public int nPairFirst;         // 0~2  : Random/Player/Partner

        public RuleSetInfo_Data()
        {
            nCpuLevel = 0;
            nFirstPlayer = 0;
            nHandicap = 0;
            nKomi = 0;
            nBoardSize = 0;
            nFirstMove = 0;
            //nPairFirst = 0;
        }
        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            Read(binReader, ref nCpuLevel);
            Read(binReader, ref nFirstPlayer);
            Read(binReader, ref nHandicap);
            Read(binReader, ref nKomi);
            Read(binReader, ref nBoardSize);
            Read(binReader, ref nFirstMove);
            
            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            Write(binWriter, nCpuLevel);
            Write(binWriter, nFirstPlayer);
            Write(binWriter, nHandicap);
            Write(binWriter, nKomi);
            Write(binWriter, nBoardSize);
            Write(binWriter, nFirstMove);

            return base.Save(binWriter);
        }
    };
    //[StructLayout(LayoutKind.Explicit)]
    public class RuleSetInfo : ByteSerialize
    {
        //[FieldOffset(0)]
        public RuleSetInfo_Data ruleSetInfo_Data;
        //[FieldOffset(0)]
        public int[] m_nSettingVals;
        public RuleSetInfo()
        {
            ruleSetInfo_Data = new RuleSetInfo_Data();
            m_nSettingVals = new int[(int)RuleSetInfo_Values.RULE_SETTING_COUNT];
            System.Array.Clear(m_nSettingVals, 0, m_nSettingVals.Length);
        }
        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            ruleSetInfo_Data.Load(binReader);
            Read(binReader, ref m_nSettingVals);
            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            ruleSetInfo_Data.Save(binWriter);
            Write(binWriter, m_nSettingVals);
            return base.Save(binWriter);
        }
        public void updateObjectToArray()
        {
            m_nSettingVals[0] = ruleSetInfo_Data.nCpuLevel;
            m_nSettingVals[1] = ruleSetInfo_Data.nFirstPlayer;
            m_nSettingVals[2] = ruleSetInfo_Data.nHandicap;
            m_nSettingVals[3] = ruleSetInfo_Data.nKomi;
            m_nSettingVals[4] = ruleSetInfo_Data.nBoardSize;
            m_nSettingVals[5] = ruleSetInfo_Data.nFirstMove;
           
        }
        public void updateArrayToObject()
        {
            ruleSetInfo_Data.nCpuLevel  = m_nSettingVals[0];
            ruleSetInfo_Data.nFirstPlayer = m_nSettingVals[1];
            ruleSetInfo_Data.nHandicap = m_nSettingVals[2];
            ruleSetInfo_Data.nKomi = m_nSettingVals[3];
            ruleSetInfo_Data.nBoardSize = m_nSettingVals[4];
            ruleSetInfo_Data.nFirstMove = m_nSettingVals[5];
        }
        public RuleSetInfo getCloneObject()
        {
            RuleSetInfo temp = new RuleSetInfo();
            temp.ruleSetInfo_Data.nCpuLevel = this.ruleSetInfo_Data.nCpuLevel;
            temp.ruleSetInfo_Data.nFirstPlayer = this.ruleSetInfo_Data.nFirstPlayer;
            temp.ruleSetInfo_Data.nHandicap = this.ruleSetInfo_Data.nHandicap;
            temp.ruleSetInfo_Data.nKomi = this.ruleSetInfo_Data.nKomi;
            temp.ruleSetInfo_Data.nBoardSize = this.ruleSetInfo_Data.nBoardSize;
            temp.ruleSetInfo_Data.nFirstMove = this.ruleSetInfo_Data.nFirstMove;
            for (int i = 0; i < m_nSettingVals.Length; i++)
                temp.m_nSettingVals[i] = this.m_nSettingVals[i];
            return temp;
        }
        public bool isSameObject(RuleSetInfo temp)
        {
            if (temp.ruleSetInfo_Data.nCpuLevel != this.ruleSetInfo_Data.nCpuLevel)
                return false;
            if (temp.ruleSetInfo_Data.nFirstPlayer != this.ruleSetInfo_Data.nFirstPlayer)
                return false;
            if (temp.ruleSetInfo_Data.nHandicap != this.ruleSetInfo_Data.nHandicap)
                return false;
            if (temp.ruleSetInfo_Data.nKomi != this.ruleSetInfo_Data.nKomi)
                return false;
            if (temp.ruleSetInfo_Data.nBoardSize != this.ruleSetInfo_Data.nBoardSize)
                return false;
            if (temp.ruleSetInfo_Data.nFirstMove != this.ruleSetInfo_Data.nFirstMove)
                return false;
            for (int i = 0; i < m_nSettingVals.Length; i++)
            {
                if (temp.m_nSettingVals[i] != this.m_nSettingVals[i])
                    return false;
            }
            return true;
        }
        //union
        //{
        // struct

        //       {

        //                   int nCpuLevel;          // 0~11 : 入門/9級/8級/7級/6級/5級/4級/3級/2級/1級/初段/二段
        //           int nFirstPlayer;       // 0~2  : プレイヤー１/プレイヤー２/ニギリ
        //           int nHandicap;          // 0~9  : 互先/定先/2子/3子/4子/5子/6子/7子/8子/9子
        //           int nKomi;              // 0~19 : なし/半目/1目/1目半/・・・6目半/7目/7目半/8目/8目半/9目/9目半
        //           int nBoardSize;         // 0~2  : 9路/13路/19路
        //           int nFirstMove;         // 0~2  : 指定しない/右上/左下
        //                                   //			int			n2PInput;			// 0~1  : ON/OFF
        //           int nPairFirst;         // 0~2  : Random/Player/Partner
        //       };
        //        int m_nSettingVals[RULE_SETTING_COUNT];
        //};
    };
    public enum RULE_MODE
    {
        RULESET_CPU = 0,
        RULESET_2P,
        RULESET_KIFU_INPUT,
        //RULESET_PAIR,
        RULESET_MAX
    };
    //매 경우의 rule들을 보관관리한다.(cpu,사람끼리, 기보일떄 의 각각의 rule)
    public class CRuleSetInfo : ByteSerialize
    {
        private RULE_MODE m_nMode;
        private int m_nTab;
        private int m_nFocus;

        private BOOL[] m_bRuleVisible = new BOOL[(int)RuleSetInfo_Values.RULE_SETTING_COUNT];
        private BOOL[] m_bRuleActive = new BOOL[(int)RuleSetInfo_Values.RULE_SETTING_COUNT];

        private RuleSetInfo[] m_setInfo = new RuleSetInfo[(int)RULE_MODE.RULESET_MAX];

        public CRuleSetInfo getCloneObject()
        {
            CRuleSetInfo temp = new CRuleSetInfo();
            temp.m_nMode = this.m_nMode;
            temp.m_nTab = this.m_nTab;
            temp.m_nFocus = this.m_nFocus;
            for(int i = 0; i < m_bRuleVisible.Length; i++)
                temp.m_bRuleVisible[i] = this.m_bRuleVisible[i];
            for (int i = 0; i < m_bRuleActive.Length; i++)
                temp.m_bRuleActive[i] = this.m_bRuleActive[i];
            for (int i = 0; i < m_setInfo.Length; i++)
                temp.m_setInfo[i] = this.m_setInfo[i].getCloneObject();
            return temp;
        }
        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            Read(binReader, ref m_nMode);
            Read(binReader, ref m_nTab);
            Read(binReader, ref m_nFocus);
            Read(binReader, ref m_bRuleVisible);
            Read(binReader, ref m_bRuleVisible);
            for (int i = 0; i < m_setInfo.Length; i++)
                m_setInfo[i].Load(binReader);
            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            Write(binWriter, m_nMode);
            Write(binWriter, m_nTab);
            Write(binWriter, m_nFocus);
            Write(binWriter, m_bRuleVisible);
            Write(binWriter, m_bRuleVisible);
            for (int i = 0; i < m_setInfo.Length; i++)
                m_setInfo[i].Save(binWriter);
            return base.Save(binWriter);
        }

        public CRuleSetInfo()
        {
            m_nMode = RULE_MODE.RULESET_CPU;
            Init();
        }
        ~CRuleSetInfo() { }
        public void Init()
        {
            for(int i = 0; i < m_setInfo.Length; i++)
                m_setInfo[i] = new RuleSetInfo();

            RuleSetInfo pRule;// = null;

            pRule = m_setInfo[(int)RULE_MODE.RULESET_CPU];
            pRule.ruleSetInfo_Data.nCpuLevel = 0;   // 入門
            pRule.ruleSetInfo_Data.nFirstPlayer = 2;    // ニギリ
            pRule.ruleSetInfo_Data.nHandicap = 0;   // 互先
            pRule.ruleSetInfo_Data.nKomi = 13;  // ６目半
            pRule.ruleSetInfo_Data.nBoardSize = 2;  // 19路
            pRule.ruleSetInfo_Data.nFirstMove = 0;  // 指定しない
                                                    //	pRule->n2PInput		= 0;	// 
                                                    //pRule.ruleSetInfo_Data.nPairFirst = 0;  // 
            pRule.updateObjectToArray();



            pRule = m_setInfo[(int)RULE_MODE.RULESET_2P];
            pRule.ruleSetInfo_Data.nCpuLevel = 0;   // 入門 : 2p-modeではこの項目は無視します。
            pRule.ruleSetInfo_Data.nFirstPlayer = 2;    // ニギリ
            pRule.ruleSetInfo_Data.nHandicap = 0;   // 互先
            pRule.ruleSetInfo_Data.nKomi = 13;  // ６目半
            pRule.ruleSetInfo_Data.nBoardSize = 2;  // 19路
            pRule.ruleSetInfo_Data.nFirstMove = 0;  // 指定しない
                                                    //	pRule->n2PInput		= 0;	// 
            //pRule.ruleSetInfo_Data.nPairFirst = 0;  // 
            pRule.updateObjectToArray();




            pRule = m_setInfo[(int)RULE_MODE.RULESET_KIFU_INPUT];
            pRule.ruleSetInfo_Data.nCpuLevel = 0;   // 入門 : 2p-modeではこの項目は無視します。
            pRule.ruleSetInfo_Data.nFirstPlayer = 0;    // プレイヤー１
            pRule.ruleSetInfo_Data.nHandicap = 0;   // 互先
            pRule.ruleSetInfo_Data.nKomi = 13;  // ６目半
            pRule.ruleSetInfo_Data.nBoardSize = 2;  // 19路
            pRule.ruleSetInfo_Data.nFirstMove = 0;  // 指定しない
                                                    //	pRule->n2PInput		= 0;	// 
                                                    //pRule.ruleSetInfo_Data.nPairFirst = 0;  // 
            pRule.updateObjectToArray();


        }
        public void SetMode(GAME_MODE gameMode)
        {

            if (gameMode == GAME_MODE.MODE_KIFU_INPUT)
                m_nMode = RULE_MODE.RULESET_KIFU_INPUT;
            else
            {
                if (Globals.IS_CPU_GAME(gameMode))
                    m_nMode = RULE_MODE.RULESET_CPU;
                else
                    m_nMode = RULE_MODE.RULESET_2P;
            }

            BOOL bContinueGame = Constants.FALSE;
            if (Globals.IS_CONT_GAME(gameMode))
                bContinueGame = Constants.TRUE;

            m_nFocus = 0;
            int i = 0;
            for (i = 0; i < (int)RuleSetInfo_Values.RULE_SETTING_COUNT; i++)
            {
                m_bRuleVisible[i] = Constants.TRUE;
                m_bRuleActive[i] = Constants.TRUE;
            }
            m_nTab = 0;

            switch (m_nMode)
            {
                case RULE_MODE.RULESET_CPU:
                    //m_bRuleVisible[(int)RuleSetInfo_Values.RULE_SETTING_PAIR_FIRST] = Constants.FALSE;
                    break;
                case RULE_MODE.RULESET_2P:
                    m_bRuleVisible[(int)RuleSetInfo_Values.RULE_SETTING_LEVEL] = Constants.FALSE;
                    m_bRuleVisible[(int)RuleSetInfo_Values.RULE_SETTING_FIRST] = Constants.FALSE;
                    //m_bRuleVisible[(int)RuleSetInfo_Values.RULE_SETTING_PAIR_FIRST] = Constants.FALSE;
                    break;
                case RULE_MODE.RULESET_KIFU_INPUT:
                    m_bRuleVisible[(int)RuleSetInfo_Values.RULE_SETTING_LEVEL] = Constants.FALSE;
                    m_bRuleVisible[(int)RuleSetInfo_Values.RULE_SETTING_PLAYER] = Constants.FALSE;
                    m_bRuleVisible[(int)RuleSetInfo_Values.RULE_SETTING_FIRST] = Constants.FALSE;
                    //m_bRuleVisible[(int)RuleSetInfo_Values.RULE_SETTING_PAIR_FIRST] = Constants.FALSE;
                    break;
                default:
                    break;
            }

            AdjustValue();
            if (bContinueGame)
            {
                m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_HANDI] = Constants.FALSE;
                m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_BOARD] = Constants.FALSE;
                m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_FIRST] = Constants.FALSE;
                //m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_PAIR_FIRST] = Constants.FALSE;
            }
        }

        public BOOL NextValue()
        {
            RuleSetInfo pSetInfo = m_setInfo[(int)m_nMode];

            if (!m_bRuleVisible[GetSettingIndex()])
                NextFocus();
            if (!m_bRuleActive[GetSettingIndex()])
                return Constants.FALSE;

            int nOld = pSetInfo.m_nSettingVals[GetSettingIndex()];
            // Increase value of current selected option item.
            int nCounter = 0;
            do
            {
                IncVal();
                // for prevent endless loop.
                nCounter++;
                if (nCounter >= 100)
                {
                    //ASSERT(FALSE);
                    break;
                }
            } while (!IsValidVal());

            if (nCounter >= 100)
            {
                pSetInfo.m_nSettingVals[GetSettingIndex()] = nOld;
                pSetInfo.updateArrayToObject();
            }
            AdjustValue();

            return (nOld != pSetInfo.m_nSettingVals[GetSettingIndex()]);
        }
        public BOOL PrevValue()
        {
            RuleSetInfo pSetInfo = m_setInfo[(int)m_nMode];

            if (!m_bRuleVisible[GetSettingIndex()])
                PrevFocus();
            if (!m_bRuleActive[GetSettingIndex()])
                return Constants.FALSE;

            int nOld = pSetInfo.m_nSettingVals[GetSettingIndex()];
            // Decrease value of current selected option item.
            int nCounter = 0;
            do
            {
                DecVal();

                // for prevent endless loop.
                nCounter++;
                if (nCounter >= 100)
                {
                    //ASSERT(FALSE);
                    break;
                }
            } while (!IsValidVal());

            if (nCounter >= 100)
            {
                pSetInfo.m_nSettingVals[GetSettingIndex()] = nOld;
                pSetInfo.updateArrayToObject();
            }
            AdjustValue();

            return (nOld != pSetInfo.m_nSettingVals[GetSettingIndex()]);
        }
        public BOOL NextFocus()
        {
            int nOld = m_nFocus;
            do
            {
                m_nFocus++;
                if (m_nFocus >= Globals.RULE_TAB_ITEM_NUM[(int)m_nMode][m_nTab])
                    m_nFocus = 0;

                if (m_nFocus == nOld)
                    break;
            } while (!m_bRuleVisible[GetSettingIndex()]);

            return (nOld != m_nFocus);
        }
        public BOOL PrevFocus()
        {
            int nOld = m_nFocus;
            do
            {
                m_nFocus--;
                if (m_nFocus < 0)
                    m_nFocus = Globals.RULE_TAB_ITEM_NUM[(int)m_nMode][m_nTab] - 1;

                if (m_nFocus == nOld)
                    break;
            } while (!m_bRuleVisible[GetSettingIndex()]);

            return (nOld != m_nFocus);
        }
        public BOOL SelectFocus(int nIndex)
        {
            if (nIndex < 0)
                return Constants.FALSE;
            if (nIndex >= Globals.RULE_TAB_ITEM_NUM[(int)m_nMode][m_nTab])
                return Constants.FALSE;

            int nOld = m_nFocus;
            m_nFocus = nIndex;
            if (!m_bRuleVisible[GetSettingIndex()])
            {
                m_nFocus = nOld;
                return Constants.FALSE;
            }

            return Constants.TRUE;
        }
        public BOOL NextTab()
        {
            int nOld = m_nTab;
            do
            {
                m_nTab++;
                if (m_nTab >= Globals.RULE_TAB_NUM[(int)m_nMode])
                    m_nTab = 0;

                if (m_nTab == nOld)
                    return Constants.FALSE;

                if (SetFocus_Tab())
                    break;
            } while (true);
            return Constants.TRUE;
        }
        public BOOL PrevTab()
        {
            int nOld = m_nTab;
            do
            {
                m_nTab--;

                if (m_nTab < 0)
                    m_nTab = Globals.RULE_TAB_NUM[(int)m_nMode] - 1;

                if (m_nTab == nOld)
                    return Constants.FALSE;

                if (SetFocus_Tab())
                    break;
            } while (true);
            return Constants.TRUE;
        }
        public BOOL SelectTab(int nIndex)
        {
            if (nIndex < 0)
                return Constants.FALSE;
            if (nIndex >= Globals.RULE_TAB_NUM[(int)m_nMode])
                return Constants.FALSE;

            int nOld = m_nTab;
            m_nTab = nIndex;
            if (!SetFocus_Tab())
            {
                m_nTab = nOld;
                return Constants.FALSE;
            }
            return Constants.TRUE;
        }
        public int GetGameMode() { return (int)m_nMode; }
        public int GetTabIndex() { return m_nTab; }
        public int GetFocusIndex() { return m_nFocus; }

        //1 Page
        public int GetCpuLevel()
        {
            return m_setInfo[(int)m_nMode].ruleSetInfo_Data.nCpuLevel;
        }
        public void SetCpuLevel(int val)
        {
            m_setInfo[(int)m_nMode].ruleSetInfo_Data.nCpuLevel = val;
            m_setInfo[(int)m_nMode].updateObjectToArray();
        }

        public int GetFirstPlayer()
        {
            return m_setInfo[(int)m_nMode].ruleSetInfo_Data.nFirstPlayer;
        }
        public void SetBlackPlayer(int val)
        {
            m_setInfo[(int)m_nMode].ruleSetInfo_Data.nFirstPlayer = val;
            m_setInfo[(int)m_nMode].updateObjectToArray();
        }

        public int GetTeai()
        {
            return m_setInfo[(int)m_nMode].ruleSetInfo_Data.nHandicap;
        }
        public void SetTeai(int val)
        {
            m_setInfo[(int)m_nMode].ruleSetInfo_Data.nHandicap = val;
            m_setInfo[(int)m_nMode].updateObjectToArray();
        }

        public int GetKomi()
        {
            return m_setInfo[(int)m_nMode].ruleSetInfo_Data.nKomi;
        }
        public void SetKomi(int val)
        {
            m_setInfo[(int)m_nMode].ruleSetInfo_Data.nKomi = val;
            m_setInfo[(int)m_nMode].updateObjectToArray();
        }

        public int GetBoardSize()
        {
            return m_setInfo[(int)m_nMode].ruleSetInfo_Data.nBoardSize;
        }
        public void SetBoardSize(int val)
        {
            m_setInfo[(int)m_nMode].ruleSetInfo_Data.nBoardSize = val;
            m_setInfo[(int)m_nMode].updateObjectToArray();
        }
        public int GetBoardSizeVal()
        {
            int[] nBoardSizeArr = { 9, 13, 19 };
            int nBoardSize = m_setInfo[(int)m_nMode].ruleSetInfo_Data.nBoardSize;

            if (nBoardSize < 0)
                nBoardSize = 0;
            if (nBoardSize >= Globals.RULE_MAX[(int)RuleSetInfo_Values.RULE_SETTING_BOARD])
                nBoardSize = Globals.RULE_MAX[(int)RuleSetInfo_Values.RULE_SETTING_BOARD] - 1;

            return nBoardSizeArr[nBoardSize];
        }
        public int BoardSize2Index(int nBoardSize)
        {
            int nRet = 0;
            switch (nBoardSize)
            {
                case 9:
                    nRet = 0;
                    break;
                case 13:
                    nRet = 1;
                    break;
                case 19:
                    nRet = 2;
                    break;
                    //default:
                    //    ASSERT(FALSE);
            }
            return nRet;
        }

        public int GetFirstMove()      /*const*/   { return m_setInfo[(int)m_nMode].ruleSetInfo_Data.nFirstMove; }
        public void SetFirstMove(int val) {
            m_setInfo[(int)m_nMode].ruleSetInfo_Data.nFirstMove = val;
            m_setInfo[(int)m_nMode].updateObjectToArray();
        }

        //public int GetFirstPlayerInPair()  /*const*/   { return m_setInfo[(int)m_nMode].ruleSetInfo_Data.nPairFirst; }
        //public void SetFirstPlayerInPair(int val) { m_setInfo[(int)m_nMode].ruleSetInfo_Data.nPairFirst = val; }

        // additional Functions.
        public int GetBlackPlayer(int nNigiriResult = 0)
        {
            RuleSetInfo pInfo = m_setInfo[(int)m_nMode];

            int nFirstPlayer;
            if (pInfo.ruleSetInfo_Data.nFirstPlayer == 2) // 先手がニギリの時
                return nNigiriResult;
            else
                nFirstPlayer = pInfo.ruleSetInfo_Data.nFirstPlayer;

            int nBlackPlayer;
            nBlackPlayer = nFirstPlayer;

            return nBlackPlayer;
        } // デフォルトはニギリ結果プレイヤー１が先手。

        public RuleSetInfo GetRuleSetInfo()
        {
            return m_setInfo[(int)m_nMode];
        }

        public BOOL SetRuleSetInfo(RuleSetInfo setInfo)
        {
            m_setInfo[(int)m_nMode] = setInfo;
            AdjustValue();
            return Constants.TRUE;
        }

        public int GetSettingIndex() { return Globals.RULE_OPID_ARRAY[(int)m_nMode][m_nTab, m_nFocus]; }
        public int GetValue(int nIndex) { return m_setInfo[(int)m_nMode].m_nSettingVals[nIndex]; }
        public BOOL IsVisible(int nItem) { return m_bRuleVisible[nItem]; }
        public BOOL IsActive(int nIndex) { return m_bRuleActive[nIndex]; }
        public int GetOptionNum_InTab(int nSettingIndex)
        {
            for (int i = 0; i < Globals.RULE_TAB_ITEM_NUM[(int)m_nMode][m_nTab]; i++)
            {
                if (Globals.RULE_OPID_ARRAY[(int)m_nMode][m_nTab, i] == nSettingIndex)
                {
                    if (IsVisible(nSettingIndex))
                        return i;
                    //ASSERT(0);
                    return -1;
                }
            }
            return -1;
        }
        public void IncVal()
        {
            if (++m_setInfo[(int)m_nMode].m_nSettingVals[GetSettingIndex()] >= Globals.RULE_MAX[GetSettingIndex()])
                m_setInfo[(int)m_nMode].m_nSettingVals[GetSettingIndex()] = 0;
            m_setInfo[(int)m_nMode].updateArrayToObject();

        }
        public void DecVal()
        {
            if (--m_setInfo[(int)m_nMode].m_nSettingVals[GetSettingIndex()] < 0)
                m_setInfo[(int)m_nMode].m_nSettingVals[GetSettingIndex()] = Globals.RULE_MAX[GetSettingIndex()] - 1;
            m_setInfo[(int)m_nMode].updateArrayToObject();
        }

        public BOOL IsValidVal()
        {
            RuleSetInfo pSetInfo = m_setInfo[(int)m_nMode];

            // 先手決定中
            if (GetSettingIndex() == (int)RuleSetInfo_Values.RULE_SETTING_PLAYER)
            {
                // 再開対局の時 : 先手は振り駒ができない
                if (Globals.IsContinueGame() && pSetInfo.ruleSetInfo_Data.nFirstPlayer == 2)
                    return Constants.FALSE;
            }

            if (GetSettingIndex() == (int)RuleSetInfo_Values.RULE_SETTING_HANDI)
            {
                if (pSetInfo.ruleSetInfo_Data.nHandicap != 0 && pSetInfo.ruleSetInfo_Data.nFirstPlayer == 2)
                    return Constants.FALSE;
            }

            if (GetSettingIndex() == (int)RuleSetInfo_Values.RULE_SETTING_GOMI)
            {
                if (pSetInfo.ruleSetInfo_Data.nHandicap != 0 && pSetInfo.ruleSetInfo_Data.nKomi != 0)
                    return Constants.FALSE;
            }

            return Constants.TRUE;
        }
        public void AdjustValue()
        {//option을 보여주겠는가 말겠는가 결정 및 초기화
            RuleSetInfo pSetInfo = m_setInfo[(int)m_nMode];

            if (Globals.IsContinueGame() && pSetInfo.ruleSetInfo_Data.nFirstPlayer == 2)
                pSetInfo.ruleSetInfo_Data.nFirstPlayer = 0;

            if (Globals.IsNewGame())
            {
                if (pSetInfo.ruleSetInfo_Data.nFirstPlayer == 2)
                {
                    pSetInfo.ruleSetInfo_Data.nHandicap = 0;
                    m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_HANDI] = Constants.FALSE;
                }
                else
                {
                    m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_HANDI] = Constants.TRUE;
                }

                if (Globals.IsCpuGame())
                {
                    if ((pSetInfo.ruleSetInfo_Data.nFirstPlayer == 1) &&
                        (pSetInfo.ruleSetInfo_Data.nHandicap == 0 || pSetInfo.ruleSetInfo_Data.nHandicap == 1))
                    {
                        m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_FIRST] = Constants.TRUE;
                    }
                    else
                    {
                        pSetInfo.ruleSetInfo_Data.nFirstMove = 0;
                        m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_FIRST] = Constants.FALSE;
                    }
                }
            }

            if (pSetInfo.ruleSetInfo_Data.nHandicap != 0)
            {
                pSetInfo.ruleSetInfo_Data.nKomi = 0;
                m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_GOMI] = Constants.FALSE;
            }
            else
            {
                if ((m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_GOMI] == Constants.FALSE) && (pSetInfo.ruleSetInfo_Data.nKomi == 0))
                    pSetInfo.ruleSetInfo_Data.nKomi = 13;
                m_bRuleActive[(int)RuleSetInfo_Values.RULE_SETTING_GOMI] = Constants.TRUE;
            }

            if (pSetInfo.ruleSetInfo_Data.nBoardSize == 0)
            {
                Globals.RULE_MAX[(int)RuleSetInfo_Values.RULE_SETTING_HANDI] = 5;
                if (pSetInfo.ruleSetInfo_Data.nHandicap > Globals.RULE_MAX[(int)RuleSetInfo_Values.RULE_SETTING_HANDI] - 1)
                    pSetInfo.ruleSetInfo_Data.nHandicap = Globals.RULE_MAX[(int)RuleSetInfo_Values.RULE_SETTING_HANDI] - 1;
            }
            else
            {
                Globals.RULE_MAX[(int)RuleSetInfo_Values.RULE_SETTING_HANDI] = 10;
            }
            pSetInfo.updateObjectToArray();
        }
        public BOOL SetFocus_Tab()
        {
            m_nFocus = 0;

            int nOld = m_nFocus;
            do
            {
                if (m_bRuleVisible[GetSettingIndex()])
                    return Constants.TRUE;

                m_nFocus++;
                if (m_nFocus >= Globals.RULE_TAB_ITEM_NUM[(int)m_nMode][m_nTab])
                    m_nFocus = 0;

                if (m_nFocus == nOld)
                    return Constants.FALSE;
            } while (true);
        }
    };

    /***************************************************************************************
                    class CUserInfo
    ****************************************************************************************/
    //메뉴나 옵션메뉴에서 선택한 게임 mode를 보관한다.
    public class CUserInfo
    {
        private GAME_MODE m_nGameMode;
        private int m_nFirstTurn;       // SS_BLACK, SS_WHITE
        private int m_nNigiriResult;	// 0:player1, 1:player2.  : for nigiri game.

        public CUserInfo()
        {
            m_nGameMode = GAME_MODE.MODE_CPU_NEW;
            m_nFirstTurn = Common.SS_NONE;
            m_nNigiriResult = -1;
        }
        ~CUserInfo() { }

        public GAME_MODE GetGameMode()
        {
            return m_nGameMode;
        }
        public void SetGameMode(GAME_MODE mode)
        {
            m_nGameMode = mode;
            Globals.g_RuleSetInfo.SetMode(mode);
        }

        public int GetFirstTurn()
        {
            return m_nFirstTurn;
        }
        public void SetFirstTurn(int nFirstTurn)
        {
            m_nFirstTurn = nFirstTurn;
        }

        public int GetNigiriResult()
        {
            return m_nNigiriResult;
        }
        public void SetNigiriResult(int nNigiri)
        {
            m_nNigiriResult = nNigiri;
        }
    };

    //extern char* GetWNumText(int nNum, int unit);
    //extern char* GetNumText(int nNum, int unit);
    ///***************************************************************************************
    //				T2G Path String
    //****************************************************************************************/

    //extern BOOL AutoSaveProc();
    //extern std::wstring utf8Str_To_twcharStr(std::string& strSrc);
    //extern std::wstring utf8_To_twchar(char* strSrc);


    //////////////----------------cpp---------------------


    /////////////////////////////////////////////////////////
    //char __sz_wnum[100];
    //char* GetWNumText(int nNum, int unit)
    //{
    //    char* pszText = __sz_wnum;
    //    char* szWNum[] = { "０", "１", "２", "３", "４", "５", "６", "７", "８", "９", };
    //    memset(__sz_wnum, 0, sizeof(__sz_wnum));

    //    while (unit > 0)
    //    {
    //        int n = (nNum / unit) % 10;
    //        strcpy(pszText, szWNum[n]);
    //        pszText += strlen(szWNum[n]);
    //        nNum %= unit;
    //        unit /= 10;
    //    }
    //    return __sz_wnum;
    //}

    //char* GetNumText(int nNum, int unit)
    //{
    //    char* pszText = __sz_wnum;
    //    char* szWNum[] = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", };
    //    memset(__sz_wnum, 0, sizeof(__sz_wnum));

    //    while (unit > 0)
    //    {
    //        int n = (nNum / unit) % 10;
    //        strcpy(pszText, szWNum[n]);
    //        pszText += strlen(szWNum[n]);
    //        nNum %= unit;
    //        unit /= 10;
    //    }
    //    return __sz_wnum;
    //}




    //std::wstring utf8Str_To_twcharStr(std::string& strSrc)
    //{
    //    char szSrc[2048];
    //    wchar_t wszDest[1024];

    //    int nByteSize = strSrc.size();
    //    ASSERT(nByteSize < 2048);
    //    strcpy(szSrc, strSrc.c_str());

    //    int k = 0;
    //    for (int i = 0; i < nByteSize; i++)
    //    {
    //        if ((BYTE)szSrc[i] < 0x80)
    //        {
    //            wszDest[k] = szSrc[i];
    //        }
    //        else if ((BYTE)szSrc[i] < 0xE0)
    //        {
    //            wszDest[k] = ((szSrc[i] & 0x1F) << 6) | (szSrc[i + 1] & 0x3F);
    //            i = i + 1;
    //        }
    //        else
    //        {
    //            wszDest[k] = ((szSrc[i] & 0x0F) << 12) | ((szSrc[i + 1] & 0x3F) << 6) | szSrc[i + 2] & 0x3F;
    //            i = i + 2;
    //        }
    //        k++;
    //    }
    //    wszDest[k] = 0;

    //    std::wstring strDest = wszDest;
    //    return strDest;
    //}

    //std::wstring utf8_To_twchar(char* strSrc)
    //{
    //    char szSrc[2048];
    //    wchar_t wszDest[1024];

    //    int nByteSize = strlen(strSrc);
    //    ASSERT(nByteSize < 2048);
    //    strcpy(szSrc, strSrc);

    //    int k = 0;
    //    for (int i = 0; i < nByteSize; i++)
    //    {
    //        if ((BYTE)szSrc[i] < 0x80)
    //        {
    //            wszDest[k] = szSrc[i];
    //        }
    //        else if ((BYTE)szSrc[i] < 0xE0)
    //        {
    //            wszDest[k] = ((szSrc[i] & 0x1F) << 6) | (szSrc[i + 1] & 0x3F);
    //            i = i + 1;
    //        }
    //        else
    //        {
    //            wszDest[k] = ((szSrc[i] & 0x0F) << 12) | ((szSrc[i + 1] & 0x3F) << 6) | szSrc[i + 2] & 0x3F;
    //            i = i + 2;
    //        }
    //        k++;
    //    }
    //    wszDest[k] = 0;

    //    std::wstring strDest = wszDest;
    //    return strDest;
    //}
}
