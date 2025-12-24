using UnityEngine;
using System.Collections;

public class csCommon {

	public string[] statement1;
	public string[] statement2;
	public string[] statement3;
	public bool[] shuiming1;
	public bool[] wenti1;
	public bool[] shuiming2;
	public bool[] wenti2;
	public bool[] shuiming3;
	public bool[] wenti3;

	public bool[] hasExplain;
	public bool[] hasProblem;
	public const int PYON_MAX = 3;
	public const int KWON_MAX = 6;
	public const int JANG_MAX = 8;

	public const int TOGGLE_SPEED = 7;
	public int m_nCurProb = 0;
	public int m_nCurProbSize;
	public csProblem[] m_byProblem;
	public byte[,,]	m_byTheme;
	public byte[,,] m_nAryProb;
	public byte[,,] m_nAryProbSize;

	public string[,] g_sTitle;
	public byte[,,] m_nIndex;

	public byte[]  m_nKwonCount;
	public byte[,] m_nJangCount;

	private static csCommon self;

	public static csCommon instance {
		get {
			if (self == null)
				self = new csCommon ();

			return self;
		}
	}

	private csCommon()  {
		initValues ();
	}

	void initValues() {
		statement1 = new string[]{""
			, "1-1", "1-2", "1-3", "1-4", "1-5", "1-6", "1-7", "1-8"
			, "2-1", "2-2", "2-3", "2-4", "2-5"
			, "3-1", "3-2", "3-3", "3-4"
			, "4-1", "4-2", "4-3", "4-4", "4-5"
			, "5-1", "5-2", "5-3", "5-4"
			, "6-1", "6-2", "6-3", "6-4", "6-5"};
		statement2 = new string[] {""
			, "1-1", "1-2", "1-3", "1-4"
			, "2-1", "2-2", "2-3"
			, "3-1", "3-2", "3-3", "3-4"
			, "4-1", "4-2", "4-3"};
		statement3 = new string[] {""
			, "1-1", "1-2", "1-3", "1-4", "1-5"
			, "2-1", "2-2", "2-3", "2-4", "2-5"};
		shuiming1 = new bool[] {false
			,    true,    true,    true,    true,    true,    true,    true,    true
			,    true,    true,    true,    true,    true
			,    true,    true,    true,    true
			,    true,    true,    true,    true,    true
			,    true,    true,    true,    true
			,   false,   false,   false,   false,   false};
		wenti1 = new bool[] {false
			,   false,   false,    true,    true,    true,    true,    true,    true
			,    true,    true,    true,    true,    true
			,    true,    true,    true,    true
			,    true,    true,    true,    true,    true
			,    true,    true,    true,   false
			,    true,    true,    true,    true,    true};
		shuiming2 = new bool[]{false
			,    true,    true,    true,    true
			,    true,    true,    true
			,    true,    true,    true,    true
			,    true,    false,    false};
		wenti2 = new bool[]{false
			,    true,    true,    true,    true
			,    true,    true,    true
			,    true,    false,    true,    true
			,    true,    true,    true};
		shuiming3 = new bool[]{false
			,    true,    false,    false,    false, false
			,    false,    false,    false, false, false};
		wenti3 = new bool[]{false
			,    true,    true,    true,    true, true
			,    true,    true,    true, true, true};

		hasExplain = new bool[]{
			true, true, true, true, true, true, true, true, 
			true, true, true, true, true, 
			true, true, true, true, 
			true, true, true, true, true, 
			true, true, true, true, 
			false, false, false, false, false, 
			true, true, true, true, //
			true, true, true,
			true, true, true, true, 
			true, false, false,
			true, false, false, false, false, //
			false, false, false, false, false
		};
		hasProblem = new bool[]{
			false, false, true, true, true, true, true, true,
			true, true, true, true, true,
			true, true, true, true,
			true, true, true, true, true,
			true, true, true, false,
			true, true, true, true, true,
			true, true, true, true, //
			true, true, true, 
			true, false, true, true, 
			true, true, true, 
			true, true, true, true, true, //
			true, true, true, true, true
		};
		m_byProblem = new csProblem[PYON_MAX];
		for (int i = 0; i < PYON_MAX; i++)
			m_byProblem [i] = new csProblem ();
		
		m_byTheme   = new byte[PYON_MAX, KWON_MAX, JANG_MAX];
		m_nAryProb = new byte[PYON_MAX, KWON_MAX, JANG_MAX];
		m_nAryProbSize = new byte[,,] {
			{
				{	0,	0,  28,	28,	28,	28,	36,	10},
				{	52,	34,	36,	28,	36,	0,	0,	0},
				{	72,	35,	48,	40,	0,	0,	0,	0},
				{	24,	20,	36,	22,	37,	0,	0,	0},
				{	18,	40,	86,	0,	0,	0,	0,	0},
				{	40,	40,	112,80,	124,0,	0,	0}
			},
			{
				{	42,	44,	104,100, 0,	0,	0,	0},
				{	25,	96,	112,0,	0,	0,	0,	0},
				{	44,	0,  12,	196,0,	0,	0,	0},
				{	56,	104,100,0,	0,	0,	0,	0},
				{	0,	0,	0,	0,	0,	0,	0,	0},
				{	0,	0,	0,	0,	0,	0,	0,	0}
			},
			{
				{	70,	68,	72, 44, 30,	0,	0,	0},
				{	88,	32,	64,104,	30,	0,	0,	0},
				{	0,	0,	0,	0,	0,	0,	0,	0},
				{	0,	0,	0,	0,	0,	0,	0,	0},
				{	0,	0,	0,	0,	0,	0,	0,	0},
				{	0,	0,	0,	0,	0,	0,	0,	0}
			}
		};

		g_sTitle = new string[,] {
			{"入門編 1-1", "囲碁のルール"},
			{"入門編 1-2", "対局の流れ"},
			{"入門編 1-3", "活路（生きる道）"},
			{"入門編 1-4", "アタリ"},
			{"入門編 1-5", "石を取る方法"},
			{"入門編 1-6", "石を生かす方法"},
			{"入門編 1-7", "アタリの石探し"},
			{"入門編 1-8", "活路探し"},
			{"入門編 2-1", "アタリの方向"},
			{"入門編 2-2", "逃げられますか？"},
			{"入門編 2-3", "両アタリ"},
			{"入門編 2-4", "着手禁止点"},
			{"入門編 2-5", "コウ"},
			{"入門編 3-1", "石のつながりと切り"},
			{"入門編 3-2", "切れますか？"},
			{"入門編 3-3", "シチョウ"},
			{"入門編 3-4", "ゲタ"},
			{"入門編 4-1", "ウッテガエシ"},
			{"入門編 4-2", "オイオトシ"},
			{"入門編 4-3", "攻め合い"},
			{"入門編 4-4", "囲まれた石の死活"},
			{"入門編 4-5", "地"},
			{"入門編 5-1", "セキ"},
			{"入門編 5-2", "死活(生きる手)"},
			{"入門編 5-3", "死活(二眼を作らせない手)"},
			{"入門編 5-4", "碁を打つ順序"},
			{"入門編 6-1", "活路とアタリ"},
			{"入門編 6-2", "つながりと切り"},
			{"入門編 6-3", "シチョウ・ゲタ・\nウッテガエシ・セキ・コウ"},
			{"入門編 6-4", "オイオトシ・攻め合い"},
			{"入門編 6-5", "死活・ヨセの基礎"},
			{"初級編 1-1", "石の形と用語"},
			{"初級編 1-2", "石運びの基礎"},
			{"初級編 1-3", "死活(生きる手、取る手)"},
			{"初級編 1-4", "手筋(形の急所と手順)"},
			{"初級編 2-1", "布石の基礎"},
			{"初級編 2-2", "手筋(オイオトシ、連絡、\n切断、攻め合い)"},
			{"初級編 2-3", "死活(生きる手、取る手)"},
			{"初級編 3-1", "基本定石"},
			{"初級編 3-2", "布石"},
			{"初級編 3-3", "ヨセの基礎"},
			{"初級編 3-4", "死活(生きる手、取る手)"},
			{"初級編 4-1", "基本定石"},
			{"初級編 4-2", "死活\n(生きる手、取る手)"},
			{"初級編 4-3", "総合問題"},
			{"中級編 1-1", "定石、布石"},
			{"中級編 1-2", "石の運び"},
			{"中級編 1-3", "手筋(石の連絡、石の切断)"},
			{"中級編 1-4", "死活(生きる手、取る手)"},
			{"中級編 1-5", "ヨセ(ヨセ問題)"},
			{"中級編 2-1", "手筋(攻め合い)"},
			{"中級編 2-2", "死活(コウの死活)"},
			{"中級編 2-3", "最善の一手"},
			{"中級編 2-5", "総合問題"}
		};
		m_nIndex = new byte[,,] {
			{
				{  0,  1,  2,  3,  4,  5,  6,  7 },
				{  8,  9, 10, 11, 12,  0,  0,  0 },
				{ 13, 14, 15, 16,  0,  0,  0,  0 },
				{ 17, 18, 19, 20, 21,  0,  0,  0 },
				{ 22, 23, 24, 25,  0,  0,  0,  0 },
				{ 26, 27, 28, 29, 30,  0,  0,  0 }
			},
			{
				{ 31, 32, 33, 34,  0,  0,  0,  0 },
				{ 35, 36, 37,  0,  0,  0,  0,  0 },
				{ 38, 39, 40, 41,  0,  0,  0,  0 },
				{ 42, 43, 44,  0,  0,  0,  0,  0 },
				{  0,  0,  0,  0,  0,  0,  0,  0 },
				{  0,  0,  0,  0,  0,  0,  0,  0 }
			},
			{
				{ 45, 46, 47, 48, 49,  0,  0,  0 },
				{ 50, 51, 52, 53, 54,  0,  0,  0 },
				{  0,  0,  0,  0,  0,  0,  0,  0 },
				{  0,  0,  0,  0,  0,  0,  0,  0 },
				{  0,  0,  0,  0,  0,  0,  0,  0 },
				{  0,  0,  0,  0,  0,  0,  0,  0 }
			}
		};

		m_nKwonCount = new byte[] {
			6, 4, 2
		};

		m_nJangCount = new byte[,] {
			{8, 5, 4, 5, 4, 5},
			{4, 3, 4, 3, 0, 0},
			{5, 5, 0, 0, 0, 0}
		};
	}
}
