using UnityEngine;
using System.Collections;


public class Global {

    public enum TEST_FUNC
    {
        NONE = 0,
        AUTO_SCREEN = 1,
        AUTO_GAME,
    }

    public static TEST_FUNC TEST_TOOL = TEST_FUNC.NONE;

	//-------------------
	// rule.h
	//-------------------
	public const int BSIZE = 64;		//board size
	public const int MAXPIECE = 16;	//piece number of team
	public const int MAXKIBO = 400;	//enpassant pos array
	
	public const int PAWN_VALUE = 100;
	public const int KNIGHT_VALUE = 300;
	public const int BISHOP_VALUE = 300;
	public const int ROOK_VALUE = 500;
	public const int QUEEN_VALUE = 900;
	
	public enum TEAM { WHITE, BLACK };
	public enum ORDER { SC_DOWN = TEAM.WHITE, SC_UP };
	// PIECE
	public const int NONE = 0;
	public const int PAWN = 1;
	public const int KNIGHT = 2;
	public const int BISHOP = 3;
	public const int ROOK = 4;
	public const int QUEEN = 5;
	public const int KING = 6;
	public const int PIECE_KINDS = KING; //lci add PIECE_KINDS. 08.04.18


	public enum POS
	{ 
		A1, B1, C1, D1, E1, F1, G1, H1,
		A2, B2, C2, D2, E2, F2, G2, H2,
		A3, B3, C3, D3, E3, F3, G3, H3,
		A4, B4, C4, D4, E4, F4, G4, H4,
		A5, B5, C5, D5, E5, F5, G5, H5,
		A6, B6, C6, D6, E6, F6, G6, H6,
		A7, B7, C7, D7, E7, F7, G7, H7,
		A8, B8, C8, D8, E8, F8, G8, H8
	};
	
	public int CASTLE_LEFT = 1;
	public int CASTLE_RIGHT = 2;
	public int CASTLE_MASK = 3;
	/*
	from : 6, to : 6, piece : 4, capture : 4, promote : 4, enpassant : 2
	*/
	public static uint Move(uint from, uint to, uint piece, uint capture, uint promote, uint enpassant)
	{
        piece =(uint) Mathf.Abs((sbyte)piece);

        return (from | (to << 6) | (piece << 12) | (capture << 16) | (promote << 20) | (enpassant << 24));
	}
	public static uint From(uint a)			{	return (a & 0x3f);			}
	public static uint To(uint a)			{	return ((a >> 6) & 0x3f);	}
	public static uint Piece(uint a)		{	return ((a>>12) & 0x0f);	}
	public static uint Captured(uint a)		{	return ((a>>16) & 0x0f);	}
	public static uint Promote(uint a)		{	return ((a>>20) & 0x0f);	}
	public static uint Enpassant(uint a)	{	return ((a>>24) & 0x03);	}
	
	public static uint MATE_VALUE = 40000;

	//-------------------
	// stdafx.h
	//-------------------

	public struct MOVE
	{
		public uint	nMove;
		public uint	nTurn;
        public int nTime;

        public override string ToString()
        {
            string str = string.Format("{0}, {1}", nMove, nTurn);
            return str;
        }
	};

	public enum STATE
	{
		ST_NONE,
		ST_GAME,
		ST_REPLAY
	};
	
	public const string VERSION = "1.0.8.4.3";
	public const int MAX_KIFU = 4000;
	public const int MAX_KIFU_WINDOW = 300;
	
	public const int REPLAY_START = 0x1000;
	public const int REPLAY_END = 0x2000;
	public const int REPLAY_NEXT = 1;
	public const int REPLAY_PREV = -1;
	
	public static int UI_POS(int suz, int dan)	{	return suz+dan*8;	}		//suz,dan => interface board
	public static int SUZ(int pos)				{	return pos % 8;	}
	public static int DAN(int pos)				{	return pos / 8;	}
	
	public const int MAX_KIFUS = 10;

	public static int[]	g_InitBoard = {
		  ROOK,  KNIGHT,  BISHOP,  QUEEN,  KING,  BISHOP,  KNIGHT,  ROOK ,
		  PAWN,    PAWN,    PAWN,   PAWN,  PAWN,    PAWN,    PAWN,  PAWN ,	
		  NONE,    NONE,    NONE,   NONE,  NONE,    NONE,    NONE,  NONE ,	
		  NONE,    NONE,    NONE,   NONE,  NONE,    NONE,    NONE,  NONE ,	
		  NONE,    NONE,    NONE,   NONE,  NONE,    NONE,    NONE,  NONE ,	
		  NONE,    NONE,    NONE,   NONE,  NONE,    NONE,    NONE,  NONE ,	
		 -PAWN,   -PAWN,   -PAWN,  -PAWN, -PAWN,   -PAWN,   -PAWN, -PAWN ,	
		 -ROOK, -KNIGHT, -BISHOP, -QUEEN, -KING, -BISHOP, -KNIGHT, -ROOK 
	};


	//-------------------
	// Global.h
	//-------------------
	public const int PLAYER_MAN		= 0;
	public const int PLAYER_COM		= 1;
	
	public const int TOP_MENU_BAR_HEIGHT	= 0;
	
	public const int BOARD_LEFT		= 0;		
	public const int BOARD_TOP		= 60;		

	public const int RES_KOMA_WIDTH	= 40;		
	public const int RES_KOMA_HEIGHT = 40;		

	public const int ONEBOX_WIDTH	= 40;		
	public const int ONEBOX_HEIGHT	= 40;		

	public const int BOARDSIZE		= 8;

	//-------------------
	// interface.h
	//-------------------
	public const int DRAW_Threefold_Repetition = 1;
	public const int DRAW_Perpetual_Check = 2;
	public const int DRAW_DeadPosition = 3;
	public const int DRAW_MoveOver = 4;
	public const int DRAW_50_Move_Rule = 5;
	public const int DRAW_Stalemate = 6;

	//-------------------
	// appdelegate.h
	//-------------------
	public const int GAMEKIND_NEWGAME = 0;
	public const int GAMEKIND_REPLAYGAME = 1;

	public static bool	m_bSoundEffect = true;
	public static bool	m_bOute = true;
	public static bool	m_bShowLastMove = true;
	public static bool	m_bShowCandi = true;
	public static bool	m_bComWhite = true;
	public static int	m_nComLevel = 0;
	public static int	m_nGameKind = GAMEKIND_NEWGAME;
	public static bool	m_bSuspend = false;

	//-------------------
	// GameView.h
	//-------------------
	public const int BOARD_CX			= 320;				//Board size CX
	public const int BOARD_CY			= 320;				//Board size CY
	public const int BOARD_POSX			= BOARD_LEFT;		//Board left
	public const int BOARD_POSY			= BOARD_TOP;		//Board top
	public const int BACK_CX			= 100;		//Background image size CX
	public const int BACK_CY			= 100;		//Background image size CY
	public const int INFOBKG_CX			= 113;		//Info image size CX
	public const int INFOBKG_CY			= 113;		//Info image size CY
	public const int INFOBKG_POSX		= 650;		//Info image left
	public const int INFOBKG_POSY1		= 50;		//Info image top
	public const int INFOBKG_POSY2		= 355;		//Info image2 top
	public const int PIECE_HEIGHT		= 258;   
	public const int BACK_BOARD			= 30;		
	public const int PIECE_SIZE			= RES_KOMA_WIDTH;		//Piece size
	public const int PIECE_SIZEUPDATE	= 0;
	public const int PIECE_SIZEPOSUPDATE	= 0;
	
	public const int BOARDMARGIN_LEFT	= 0;
	public const int BOARDMARGIN_TOP		= 0;
	
	public const int KIBO_ID = 0;		//Kibo Timer ID
}
