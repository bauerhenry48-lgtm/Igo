using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
namespace IgoGame
{
    public enum KEY_CODE
    {
        KEY_SELECT = (1 << 00),
        KEY_START = (1 << 01),
        KEY_UP = (1 << 02),
        KEY_RIGHT = (1 << 03),
        KEY_DOWN = (1 << 04),
        KEY_LEFT = (1 << 05),
        KEY_L = (1 << 06),
        KEY_R = (1 << 07),
        KEY_TRIANGLE = (1 << 12),
        KEY_CIRCLE = (1 << 13),
        KEY_CROSS = (1 << 14),
        KEY_SQUARE = (1 << 15),
        KEY_NONE = 0
    };
    public class Common
    {
        /****************************************************************************
                                    common.h
         ***************************************************************************/
        //public static int MAX_POS		422
        //public static int STARTPOS	21
        //public static int ENDPOS		400

        public static int SS_NONE = -1;
        public static int SS_EMPTY = 0; //HJ-04/3/15
        public static int SS_WHITE = 1;
        public static int SS_BLACK = 2;

        //< lus pair game
        public static int SS_PAIR_NONE = 0;
        public static int SS_PAIR_MAN = 1;
        public static int SS_PAIR_PARTNER = 2;
        //>

        public static int GAME_NONE = 0x1000;
        public static int GAME_PASS = 0x2000;
        public static int GAME_PASSPOS = 0x25A;
        public static int GAME_MOVE = 0x4000;
        public static int GAME_STOP = 0x4040;

        public static int SIZE6 = 6;
        public static int SIZE7 = 7;
        public static int SIZE8 = 8;
        public static int SIZE9 = 9;
        public static int SIZE13 = 13;
        public static int SIZE19 = 19;

        public static int SS_SUICIDE = 3;
        public static int SS_PASS = 2;
        public static int SS_DANSU = 1;
        public static int SS_OK = 0;
        public static int SS_NOTPLACE = -1;
        public static int SS_COUNTOVER = -2;
        public static int SS_OUTBOARD = -3;
        public static int SS_PRESTONE = -4;
        public static int SS_PAEPOS = -5;
        public static int SS_NOSTONE = -7;
        public static int SS_NO_SUICIDE = -8;


        public static int MSG_ID_PRESTONE = 114;//-1
        public static int MSG_ID_ATARI = 115;//-1
        public static int MSG_ID_PASS = 116;//-1
        public static int MSG_ID_MENU_TORYO = 201;
        public static int MSG_ID_MENU_EXIT = 204;
        public static int MSG_ID_Block_ProcRestart_InReplay_IDS_REOPEN = 301;
        public static int MSG_ID_Block_ProcRestart_InReplay_IDS_REOPEN1 = 302;
        public static int MSG_ID_Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET = 303;
        public static int MSG_ID_Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT = 311;
        public static int MSG_ID_Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU = 312;
        public static int MSG_ID_Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET = 321;

        //        //  HJ-04/4/19<<
        //public static int OPEN_UJ_FILE		0x01//0001
        //public static int OPEN_PO_FILE		0x02//0010
        //public static int NO_OPEN_UJ_FILE		0x04//0100
        //public static int NO_OPEN_PO_FILE		0x08//1000
        //public static int NO_OPEN_ALL_FILE	0x0C//1100//NO_OPEN_UJ_FILE | NO_OPEN_PO_FILE
        //        //  >>HJ-04/4/19

        //        typedef BYTE DBOARD[19][19];
        //typedef BYTE BOARD[421];
        //typedef int POS_ARRAY[421];



        //public static int WM_FINDEND			(WM_USER + 11)

        //#ifdef GSIGO_DEV
        //public static int WM_INTERRUPT		(WM_USER + 12)
        //#endif

        //public static int WM_TSUME_MOVE		( WM_USER + 13 )
        //public static int WM_TSUME_SOLVE		( WM_USER + 14 )


//# ifdef _USER_GAME_WIN_
        public static int g_nUserGameWin = 0;
//#endif
        public static bool g_bAutoScreenTest = false;
//# ifdef _AUTO_GAME_MODE_
        public static bool g_bAutoGameTest = false;
        public static int g_nBTestLevel = 11;
        public static int g_nWTestLevel = 11;
        public static int g_nBWin = 0;
        public static int g_nWWin = 0;
        public static int g_nAutoSave = 0;
        public static int g_nWinColor = 0;
//#endif

    }
    [System.Serializable]
    public class MOVE : ByteSerialize
    {
        public int nStoneNum;
        public int nStoneColor;
        public int x;
        public int y;
        public int nTime;
        //public int nDeadCount;

        public int nPreNumber;
        public int nNextNumber;
        public int nSideNumber;
        public int nBlackTimeCount;
        public int nWhiteTimeCount;
        public int nBlackTime;
        public int nWhiteTime;
        public MOVE()
        {
            nStoneNum = 0;
            nStoneColor = 0;
            x = 0;
            y = 0;
            nTime = 0;
            //nDeadCount = 0;
            nPreNumber = 0;
            nNextNumber = 0;
            nSideNumber = 0;
            nBlackTimeCount = 0;
            nWhiteTimeCount = 0;
            nBlackTime = 0;
            nWhiteTime = 0;
        }

        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            Read(binReader, ref nStoneNum);
            Read(binReader, ref nStoneColor);
            Read(binReader, ref x);
            Read(binReader, ref y);
            Read(binReader, ref nTime);
            //Read(binReader, ref nDeadCount);
            Read(binReader, ref nPreNumber);
            Read(binReader, ref nNextNumber);
            Read(binReader, ref nSideNumber);
            Read(binReader, ref nBlackTimeCount);
            Read(binReader, ref nWhiteTimeCount);
            Read(binReader, ref nBlackTime);
            Read(binReader, ref nWhiteTime);
            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            Write(binWriter, nStoneNum);//湛丸郁飼
            Write(binWriter, nStoneColor);//講丸郁飼
            Write(binWriter, x);//冴苔滞
            Write(binWriter, y);//粗人烏
            Write(binWriter, nTime);//Computer冴紗
            //Write(binWriter, nDeadCount);//慰欠
            Write(binWriter,  nPreNumber);
            Write(binWriter,  nNextNumber);
            Write(binWriter,  nSideNumber);
            Write(binWriter,  nBlackTimeCount);
            Write(binWriter,  nWhiteTimeCount);
            Write(binWriter,  nBlackTime);
            Write(binWriter,  nWhiteTime);
            return base.Save(binWriter);
        }
        public void importData(int[] data)
        {
            nStoneNum = data[0];
            nStoneColor = data[1];
            x = data[2];
            y = data[3];
            nTime = data[4];
            //nDeadCount = data[5];
            nPreNumber = data[5];
            nNextNumber = data[6];
            nSideNumber = data[7];
            nBlackTimeCount = data[8];
            nWhiteTimeCount = data[9];
            nBlackTime = data[10];
            nWhiteTime = data[11];
        }
        public int[] exportData()
        {
            int[] data = new int[12];
            data[0] = nStoneNum;
            data[1] = nStoneColor;
            data[2] = x;
            data[3] = y;
            data[4] = nTime;
            // data[5] = nDeadCount;
            data[5] = nPreNumber;
            data[6] = nNextNumber;
            data[7] = nSideNumber;
            data[8] = nBlackTimeCount;
            data[9] = nWhiteTimeCount;
            data[10] = nBlackTime;
            data[11] = nWhiteTime;
            return data;
        }
    }
}

