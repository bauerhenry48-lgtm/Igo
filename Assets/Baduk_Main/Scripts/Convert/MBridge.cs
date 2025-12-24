using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;
using System.IO;
namespace IgoGame
{
    [System.Serializable]
    public class PLAY_SETTING : ByteSerialize
    {
        public int nBlackPlayer;//湛丸郁飼
        public int nWhitePlayer;//講丸郁飼
        public int nHandicap;//冴苔滞
        public int nBoardSize;//粗人烏
        public int nComLevel;//Computer冴紗
        public int nGomi;//慰欠
        public int nRule;//咽掌
        public int nExComLevel;//丁Computer冴紗(Com 丸 Com)
        public int nMasterEngine;//毎手芝漁
        //public int n1stMoveCorner;
        //public int nFirstPlayerInPair;
        public int nBlackLimitHourIndex;
        public int nBlackLimitSecondIndex;
        public int nWhiteLimitHourIndex;
        public int nWhiteLimitSecondIndex;
        public int nBlackTimeCount;
        public int nWhiteTimeCount;
        public int nSpirit;
        public int nCornerNumFirstMove;
        public int nBComTimeIndex;//LUS 20110909
        public int nWComTimeIndex;//LUS 20110909

        public PLAY_SETTING()
        {
            nBlackPlayer = 0;//湛丸郁飼
            nWhitePlayer = 0;//講丸郁飼
            nHandicap = 0;//冴苔滞
            nBoardSize = 0;//粗人烏
            nComLevel = 0;//Computer冴紗
            nGomi = 0;//慰欠
            nRule = 0;//咽掌
            nExComLevel = 0;//丁Computer冴紗(Com 丸 Com)
            nMasterEngine = 0;//毎手芝漁
            //n1stMoveCorner = 0;
            //nFirstPlayerInPair = 0;
            nBlackLimitHourIndex = 0;
            nBlackLimitSecondIndex = 0;
            nWhiteLimitHourIndex = 0;
            nWhiteLimitSecondIndex = 0;
            nBlackTimeCount = 0;
            nWhiteTimeCount = 0;
            nSpirit = 0;
            nCornerNumFirstMove = 0;
            nBComTimeIndex = 0;//LUS 20110909
            nWComTimeIndex = 0;//LUS 20110909
        }

        public override BinaryReader Load(BinaryReader binReader)
        {
            binReader = base.Load(binReader);
            Read(binReader, ref nBlackPlayer);//湛丸郁飼
            Read(binReader, ref nWhitePlayer);//講丸郁飼
            Read(binReader, ref nHandicap);//冴苔滞
            Read(binReader, ref nBoardSize);//粗人烏
            Read(binReader, ref nComLevel);//Computer冴紗
            Read(binReader, ref nGomi);//慰欠
            Read(binReader, ref nRule);//咽掌
            Read(binReader, ref nExComLevel);//丁Computer冴紗(Com 丸 Com)
            Read(binReader, ref nMasterEngine);//毎手芝漁
            //Read(binReader, ref n1stMoveCorner);
            //Read(binReader, ref nFirstPlayerInPair);
            Read(binReader, ref nBlackLimitHourIndex);
            Read(binReader, ref nBlackLimitSecondIndex);
            Read(binReader, ref nWhiteLimitHourIndex);
            Read(binReader, ref nWhiteLimitSecondIndex);
            Read(binReader, ref nBlackTimeCount);
            Read(binReader, ref nWhiteTimeCount);
            Read(binReader, ref nSpirit);
            Read(binReader, ref nCornerNumFirstMove);
            Read(binReader, ref nBComTimeIndex);
            Read(binReader, ref nWComTimeIndex);
            return base.Load(binReader);
        }
        public override BinaryWriter Save(BinaryWriter binWriter = null)
        {
            binWriter = base.Save(binWriter);
            Write(binWriter, nBlackPlayer);//湛丸郁飼
            Write(binWriter, nWhitePlayer);//講丸郁飼
            Write(binWriter, nHandicap);//冴苔滞
            Write(binWriter, nBoardSize);//粗人烏
            Write(binWriter, nComLevel);//Computer冴紗
            Write(binWriter, nGomi);//慰欠
            Write(binWriter, nRule);//咽掌
            Write(binWriter, nExComLevel);//丁Computer冴紗(Com 丸 Com)
            Write(binWriter, nMasterEngine);//毎手芝漁
            //Write(binWriter, n1stMoveCorner);
            //Write(binWriter, nFirstPlayerInPair);
            Write(binWriter, nBlackLimitHourIndex);
            Write(binWriter, nBlackLimitSecondIndex);
            Write(binWriter, nWhiteLimitHourIndex);
            Write(binWriter, nWhiteLimitSecondIndex);
            Write(binWriter, nBlackTimeCount);
            Write(binWriter, nWhiteTimeCount);
            Write(binWriter, nSpirit);
            Write(binWriter, nCornerNumFirstMove);
            Write(binWriter, nBComTimeIndex);
            Write(binWriter, nWComTimeIndex);
            return base.Save(binWriter);
        }
        public void importData(int[] data)
        {
            nBlackPlayer = data[0];
            nWhitePlayer = data[1];
            nHandicap = data[2];
            nBoardSize = data[3];
            nComLevel = data[4];
            nGomi = data[5];
            nRule = data[6];
            nExComLevel = data[7];
            nMasterEngine = data[8];
            //n1stMoveCorner = data[9];
            //nFirstPlayerInPair = data[10];
            nBlackLimitHourIndex = data[9];
            nBlackLimitSecondIndex = data[10];
            nWhiteLimitHourIndex = data[11];
            nWhiteLimitSecondIndex = data[12];
            nBlackTimeCount = data[13];
            nWhiteTimeCount = data[14];
            nSpirit = data[15];
            nCornerNumFirstMove = data[16];
            nBComTimeIndex = data[17];
            nWComTimeIndex = data[18];
        }
        public int[] exportData()
        {
            int[] data = new int[19];
            data[0] = nBlackPlayer;
            data[1] = nWhitePlayer;
            data[2] = nHandicap;
            data[3] = nBoardSize;
            data[4] = nComLevel;
            data[5] = nGomi;
            data[6] = nRule;
            data[7] = nExComLevel;
            data[8] = nMasterEngine;
            //data[9] = n1stMoveCorner;
            //data[10] = nFirstPlayerInPair;
            data[9] = nBlackLimitHourIndex;
            data[10] = nBlackLimitSecondIndex;
            data[11] = nWhiteLimitHourIndex;
            data[12] = nWhiteLimitSecondIndex;
            data[13] = nBlackTimeCount;
            data[14] = nWhiteTimeCount;
            data[15] = nSpirit;
            data[16] = nCornerNumFirstMove;
            data[17] = nBComTimeIndex;
            data[18] = nWComTimeIndex;
            return data;
        }
        public PLAY_SETTING getCloneObject()
        {
            PLAY_SETTING temp = new PLAY_SETTING();
            temp.nBlackPlayer = this.nBlackPlayer;//湛丸郁飼
            temp.nWhitePlayer = this.nWhitePlayer;//講丸郁飼
            temp.nHandicap = this.nHandicap;//冴苔滞
            temp.nBoardSize = this.nBoardSize;//粗人烏
            temp.nComLevel = this.nComLevel;//Computer冴紗
            temp.nGomi = this.nGomi;//慰欠
            temp.nRule = this.nRule;//咽掌
            temp.nExComLevel = this.nExComLevel;//丁Computer冴紗(Com 丸 Com)
            temp.nMasterEngine = this.nMasterEngine;//毎手芝漁
            //n1stMoveCorner = 0;
            //nFirstPlayerInPair = 0;
            temp.nBlackLimitHourIndex = this.nBlackLimitHourIndex;
            temp.nBlackLimitSecondIndex = this.nBlackLimitSecondIndex;
            temp.nWhiteLimitHourIndex = this.nWhiteLimitHourIndex;
            temp.nWhiteLimitSecondIndex = this.nWhiteLimitSecondIndex;
            temp.nBlackTimeCount = this.nBlackTimeCount;
            temp.nWhiteTimeCount = this.nWhiteTimeCount;
            temp.nSpirit = this.nSpirit;
            temp.nCornerNumFirstMove = this.nCornerNumFirstMove;
            temp.nBComTimeIndex = this.nBComTimeIndex;//LUS 20110909
            temp.nWComTimeIndex = this.nWComTimeIndex;//LUS 20110909
            return temp;
        }
    };
    public class PLAY_SETTING2 : PLAY_SETTING
    {
        public int nHabit;
        public new int nSpirit;
    };
    public class MBridge
    {
        public static int SS_MAN = 0;
        //public static int  SS_NET			1
        public static int SS_COM = 0x100;

        //public static int  SS_ENGINE1		     1
        //public static int  SS_ENGINE1_1		 0x101
        //public static int  SS_ENGINE1_2		 0x102
        //public static int  SS_ENGINE1_3		 0x103
        //public static int  SS_ENGINE1_4		 0x104

        //public static int  SS_ENGINE1PW		2
        //public static int  SS_ENGINE1PW_1	    0x201
        //public static int  SS_ENGINE1PW_2	    0x202
        //public static int  SS_ENGINE1PW_3	    0x203
        //public static int  SS_ENGINE1PW_4	    0x204

        //public static int  SS_ENGINE2			 3
        //public static int  SS_ENGINE2_1	     0x301
        //public static int  SS_ENGINE2_2	     0x302
        //public static int  SS_ENGINE2_3		 0x303
        //public static int  SS_ENGINE2_4		 0x304

        //public static int  SS_ENGINE2PW		4
        //public static int  SS_ENGINE2PW_1		0x401
        //public static int  SS_ENGINE2PW_2		0x402
        //public static int  SS_ENGINE2PW_3		0x403
        //public static int  SS_ENGINE2PW_4		0x404

        //public static int  SS_ENGINE3			 5
        //public static int  SS_ENGINE3_1		 0x501
        //public static int  SS_ENGINE3_2		 0x502
        //public static int  SS_ENGINE3_3		 0x503
        //public static int  SS_ENGINE3_4		 0x504

        //public static int  SS_ENGINE4			 6
        //public static int  SS_ENGINE4_1		 0x601
        //public static int  SS_ENGINE4_2		 0x602
        //public static int  SS_ENGINE4_3		 0x603
        //public static int  SS_ENGINE4_4		 0x604

        public static int SS_ENGINE5 = 7;
        public static int SS_ENGINE5_1 = 0x701;//Beginer
        public static int SS_ENGINE5_2 = 0x702;//9K
        public static int SS_ENGINE5_3 = 0x703;//8K
        public static int SS_ENGINE5_4 = 0x704;//7K
        public static int SS_ENGINE5_5 = 0x705;//6K
        public static int SS_ENGINE5_6 = 0x706;//5K
        public static int SS_ENGINE5_7 = 0x707;//4K
        public static int SS_ENGINE5_8 = 0x708;//3K
        public static int SS_ENGINE5_9 = 0x709;//2K
        public static int SS_ENGINE5_10 = 0x70A;//1K
        public static int SS_ENGINE5_11 = 0x70B;//1D
        public static int SS_ENGINE5_12 = 0x70C;//2D
        public static int SS_ENGINE5_13 = 0x70D;//3D
        public static int SS_ENGINE5_14 = 0x70E;//4D
        public static int SS_ENGINE5_15 = 0x70F;//5D
        public static int SS_ENGINE5_16 = 0x710;//6D

        public static int COM_THINK_START = 1;
        public static int COM_THINK_END = -1;
        public static int COM_THINK_NONE = 0;

        public static int CALLBACK_BLOCK_START = 1;
        public static int CALLBACK_BLOCK_END = -1;
        public static int CALLBACK_BLOCK_NONE = 0;

        public static int THINK_MAIN = 1;
        public static int THINK_HINT = 2;

        //public static int  SS_ACCEPT			1
        //public static int  SS_NOACCEPT			0

        public static int SS_INIT_KIFU = 0;
        public static int SS_DEL_KIFU = 1;
        public static int SS_DEL_LAST = 2;


        public static int SS_LEVEL_START = 1;
        public static int SS_LEVEL_9KYU = 2;
        public static int SS_LEVEL_8KYU = 3;
        public static int SS_LEVEL_7KYU = 4;
        public static int SS_LEVEL_6KYU = 5;
        public static int SS_LEVEL_5KYU = 6;
        public static int SS_LEVEL_4KYU = 7;
        public static int SS_LEVEL_3KYU = 8;
        public static int SS_LEVEL_2KYU = 9;
        public static int SS_LEVEL_1KYU = 10;
        public static int SS_LEVEL_1DAN = 11;
        public static int SS_LEVEL_2DAN = 12;
        public static int SS_LEVEL_3DAN = 13;
        public static int SS_LEVEL_4DAN = 14;
        public static int SS_LEVEL_5DAN = 15;
        public static int SS_LEVEL_6DAN = 16;
        public static int SS_LEVEL_7DAN = 17;
        public static int SS_LEVEL_8DAN = 18;
        public static int SS_LEVEL_9DAN = 19;
        public static int SS_LEVEL_LONG = SS_LEVEL_2DAN;//Long Level


        //public static int  SS_LEVEL_LOW		1
        //public static int  SS_LEVEL_STANDARD	2
        //public static int  SS_LEVEL_HI			3
        //public static int  SS_LEVEL_MOSTHI		4
        //public static int  SS_LEVEL_MAX		5

        //public static int  MAX_CANDIS	5

        public static int SS_THINK_ERROR = -1;
        public static int SS_THINK_NONE = 0;
        public static int SS_THINK_MOVE = 1;

        public static int SS_ST_NONE = 0;
        public static int SS_ST_REPLAY = 1;
        public static int SS_ST_EDIT_TERR = 2;
        public static int SS_ST_EDIT = 3;
        public static int SS_ST_PLAY = 4;
        public static int SS_ST_AUTOPLAY = 40;
        public static int SS_ST_NETPLAY = 5;
        public static int SS_ST_INTERNETPLAY = 6;
        public static int SS_ST_GAMEOVER = 7;

        public static int SS_ST_NIGIRI = 8;

        public static int SS_ST_TSUME = -1;

        //public static int  SS_REPLAY_START		0x1000
        //public static int  SS_REPLAY_END		0x2000

        public static int SS_RULE_KOREA = 1;
        public static int SS_RULE_JAPAN = 2;
        public static int SS_RULE_CHINA = 3;

        //public static int  SS_MOVE_PASS	-1
        //public static int  SS_MOVE_THROW 	-2

        //public static int  SS_MAIN_ENGINE 	 1
        //public static int  SS_EX_ENGINE 	 2

        //public static int  SS_INIT_ERROR	 0
        //public static int  SS_INIT_OK		 1
        //public static int  SS_INIT_REARRAY	 2

        public static int SS_KIFU_NUM = 0;
        public static int SS_KIFU_INDEX = 1;

        public static int MAX_KIBO_COUNT = 401;
        //// public static int  MAX_KIBO_COUNT  11

        //// macros for modes getting area information
        public static int GA_MODE_NORMAL = 1;
        public static int GA_MODE_ONECALL = 2;
        public static int GA_MODE_NOCALL = 3;

        //public static int  SBO_NONE		0
        //public static int  SBO_PRESTONE	1
        //public static int  SBO_MATA		2
        //public static int  SBO_HINT		3
        //public static int  SBO_ATARI		4
        //public static int  SBO_OTHERSEL	5
        //public static int  SBO_MANPASS		6
        //public static int  SBO_COMPASS		7
        //public static int  SBO_PAEPOS		8
        //public static int  SBO_NOTPLACE	9

        //public static int  SBO_SAVEKIFU	10
        //public static int  SBO_SETOPTION	11
        //public static int  SBO_GAMEEND		12
        //public static int  SBO_THINKAREA	13
        //public static int  SBO_SHOWAREA	14
        //public static int  SBO_ENDREADY	15

        //public static int  SBO_JUSTPUT		0x10

        //public static int  MAX_KEDIT_NUM	1000

        //public static int   ALPHA_ENGINE	0//
        //public static int   MON_ENGINE		1
    }
}