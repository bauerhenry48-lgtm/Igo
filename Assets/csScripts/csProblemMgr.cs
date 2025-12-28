using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using IgoGame;
public class csProblemMgr : MonoBehaviour {

    public GameObject BgAudioSource;
    public AudioClip BgAudioClip;

    public GameObject title = null;
    public GameObject txtProblem = null;
    public GameObject txtCaption = null;
    public GameObject objProblem;
    public GameObject objMainMenu;
    public GameObject objMainMgr;
    public GameObject LI;
    public GameObject objLIMgr;
    public GameObject dialog;
    public GameObject dlgMenu = null;
    public GameObject dlgSave = null;
    public GameObject txtMainMenu = null;
    public GameObject wentiList = null;
    public GameObject guideObj;
    GUIStyle style;
    public int m_nCurJang = 2;

	private bool m_bKeyEnable;

    //global
    int TOGGLE_SPEED = 7;
    int m_nCurProbSize = 28;
    //int m_nCurProb = 0;

    //setsel
    bool isSetSel = false;
    bool isBtnAgain = false;
    int nLimit = 0;
    //yose
    int m_nProbKind;
    int m_nSolveState;
    const int RS_STATE_GONOTE_SOLVE_1 = 7;
    const int RS_STATE_GONOTE_SOLVE_2 = 8;
    int m_nWho;
    int m_nFuseki;
    int[] m_nStoneInfo  = new int[100];
    int[] m_nStoneInfo_1 = new int[100];
    string m_sSolveProb;
    int m_nCurrStoneNum;
    int m_nInfoResNum;
    int m_nInfoProbNum;
    int[,] m_nSolveData = new int[500, 20];
    int m_nSolveDataNum;
    int m_nSolveCount;
    string[] m_sSolveData = new string[300];
    int m_nBoardDrift;
    string[] m_sProbEx = new string[200];
    //add guru
    const int RES_WIDTH = 648;
    const int RES_HEIGHT = 648;

    //add guru 2016.11.09 for waiting
    bool isSleeping = false;

    public const int MAX_PROBLEM_SIZE = 200;
	public const int MAX_STONE_SIZE = 100;
	public const int MAX_ANSWER_STONE_SIZE = 30;
	public const int MAX_ANSWER_NUM = 10;
	public const int MAX_ANSWER_LENGTH = 30;

	public const int MAX_STONE_TYPE_NAME = 50;
           
	public const int NUM_KWON_JANG_NAME_UNIT	= 3;
	public const int MAX_SPEC_STONE_ANS = 16;

    public const int
        MOVE_LEFT = 0,
        MOVE_RIGHT = 1,
        MOVE_UP = 2,
        MOVE_DOWN = 3;
    public const byte 
		ANSWER_STONE_B		= 0, 	//Normal lay stone :Black or White Stone  (x,y)
		ANSWER_CHECK 		= 1, 	//(Select Wrong) : O   or   X
		ANSWER_LETTER 		= 2, 	// ア　or イ　Select:(x,y,strInformation)
		ANSWER_ROUND		= 3, 	// Click Board lay Green circle.(Position Click)
		ANSWER_WHITE_ROUND 	= 4, 	//draw white O to white stone :02/06/26
		ANSWER_DIGIT 		= 5,	//Input digit
		ANSWER_SWAP 		= 6,	//Laying stone with it's pasted number (x,y)
		ANSWER_TERM 		= 7,	// Select Word
		ANSWER_PICK 		= 8,	//Select stone ;(x,y)
		ANSWER_COUNT 		= 9, 	//
	    ANSWER_STONE_W 		= 10,	//
		ANSWER_HWALO  		= 11;	// 	
	
    public const byte 
		STATUS_NONE			= 0,
		STATUS_SOLVED		= 1,
		STATUS_VIEW_ANSWER	= 2;
	
	public const byte
		PROB_NONE			= 0,
		PROB_NONE_ANSWER	= 1,	//none answer			(S-0)
		PROB_YES_NO			= 2,	//specify yes and no	(S-1)
		PROB_A_I_U			= 3,	//specify A or I letter	(S-2)
		PROB_SPEC_EMPTY		= 4,	//specify empty pos		(S-3)
		PROB_SPEC_STONE		= 5,	//specify stone pos		(S-4)
		PROB_NORMAL			= 6,	//place stone			(S-5)
		PROB_DIGIT			= 7,	//specify digit			(S-6)
		PROB_SPEC_TYPE		= 8;	//specify type of stone	(S-7)
	
	public const int
		NO_SOLVE 			= -1,
		SOLVE_PLAYING		= 0,
		SOLVE_FAILED		= 1,
		SOLVE_SUCCESS		= 2;

    public const int
		ST_NONE 			= 0xFF,
		ST_BLACK			= 0,
		ST_WHITE			= 1,
		ST_BLACK_TRIAN		= 2,
		ST_WHITE_TRIAN		= 3,
		ST_JPN_CHAR_A 		= 4,
		ST_JPN_CHAR_I		= 5,
		ST_JPN_CHAR_U		= 6,
		ST_SPEC_ELLIPSE		= 7,
		ST_EMPTY_POS		= 8,
		ST_STONE_POS		= 9,
		ST_BLOCK_X			= 10,
		ST_ARROW_LEFT		= 11,
		ST_ARROW_RIGHT		= 12,
		ST_ARROW_UP			= 13,
		ST_ARROW_DOWN		= 14,
		ST_ANS_STAR			= 15,
		ST_ANS_X			= 16,
		ST_ANS_ELLIPSE		= 17;

    public const int
		TM_AUTOPLAY		= 0,
		TMS_AUTOPLAY	= 20,
		TM_AUTO_ANS		= 1,
		TMS_AUTO_ANS	= 5/*100*/,
		TM_SEL_BLINK	= 2,
		TMS_SEL_BLINK	= 100;

	public const byte
		ANSDISP_RESULT	= 0,
		ANSDISP_ANSWER	= 1,
		
		FACE_NORMAL		= 0,
		FACE_SIDE		= 1,
		FACE_OK			= 2,
		FACE_NG			= 3,
		
		MES_SHOW		= 1,
		MES_HIDE		= 2,
		MES_OPEN		= 3,
		MES_CLOSE		= 4;
    
    public class STONE_POS
    {
        public byte m_byType;
        public byte m_byXPos;
        public byte m_byYPos;
        public byte m_byNum;

        public STONE_POS()
        {
            Init();
        }
        public void Init()
        {
            m_byType = ST_NONE;
            m_byXPos = ST_NONE;
            m_byYPos = ST_NONE;
            m_byNum = ST_NONE;
        }
        public void copyof(STONE_POS sp)
        {
            m_byType = sp.m_byType;
            m_byXPos = sp.m_byXPos;
            m_byYPos = sp.m_byYPos;
            m_byNum = sp.m_byNum;
        }
        public bool IsEqual(STONE_POS sp)
        {
            if (m_byType != sp.m_byType)
                return false;
            if (m_byXPos != sp.m_byXPos)
                return false;
            if (m_byYPos != sp.m_byYPos)
                return false;
            if (m_byNum != sp.m_byNum)
                return false;
            return true;
        }
        public bool IsEqual_main(STONE_POS sp)
        {
            if (m_byType != sp.m_byType)
                return false;
            if (m_byXPos != sp.m_byXPos)
                return false;
            if (m_byYPos != sp.m_byYPos)
                return false;
            return true;
        }
    };

    public class NORMAL_PROB_INFO {
		public byte	m_byTreeNum;
		public byte[]	m_byAnswerSize = new byte [MAX_ANSWER_NUM];
		public STONE_POS[,]	m_stoneAns = new STONE_POS [MAX_ANSWER_NUM, MAX_ANSWER_LENGTH];
		public byte	m_byUseTree;
		
		public NORMAL_PROB_INFO() {
			Init();
		}
		public void Init() {
			int i, j;
			m_byTreeNum = 0;
			for (i = 0; i < MAX_ANSWER_NUM; i ++)
				m_byAnswerSize[i] = 0;
			for (i = 0; i < MAX_ANSWER_NUM; i ++) {
				for (j = 0; j < MAX_ANSWER_LENGTH; j ++)
					m_stoneAns[i, j] = new STONE_POS();
			}
			m_byUseTree = 0;
		}
		public void copyof(NORMAL_PROB_INFO npi) {
			int i, j;
			m_byTreeNum = npi.m_byTreeNum;
			for (i = 0; i < MAX_ANSWER_NUM; i ++)
				m_byAnswerSize[i] = npi.m_byAnswerSize[i];
			for (i = 0; i < MAX_ANSWER_NUM; i ++) {
				for (j = 0; j < MAX_ANSWER_LENGTH; j ++)
					m_stoneAns[i, j].copyof(npi.m_stoneAns[i, j]);
			}
			m_byUseTree = npi.m_byUseTree;
		}
	};

    public class PROBLEM_INFO {
		public byte			m_byBoard_Type;	//Upper 4Bit:19, 13
										//Lower 4Bit: 0 - 7 = PROBLEM_TYPE
		public byte			m_byStoneSize;
		public STONE_POS[]		m_stonesAndAnswer = new STONE_POS [MAX_STONE_SIZE];
		public byte			m_byAnswer;	//PROB_YES_NO = 1:Yes, 0:No
									//PROB_A_I_U = 1:ア, 2:イ, 3:ウ
									//PROB_SPEC_EMPTY = number of empty pos
									//PROB_SPEC_STONE = number of stone pos
									//PROB_NORMAL = AnswerNumber								
									//PROB_DIGIT = 1 - 255
									//PROB_SPEC_TYPE = 0 - 2, 
		public byte			m_byFirstStoneColor;//ST_BLACK, ST_WHITE, ST_NONE
		public byte			m_byTitleID;
		public byte			m_byTextID;
		public string[]			m_szStoneTypeName = new string[3];//m_szStoneTypeName[3][MAX_STONE_TYPE_NAME];
		
		public PROBLEM_INFO() {
			Init();
		}
		public void Init() {
			int i;
			m_byBoard_Type = 0;
			m_byStoneSize = 0;
			for (i = 0; i < MAX_STONE_SIZE; i ++) {
				m_stonesAndAnswer[i] = new STONE_POS();
			}
			m_byAnswer = 0;
			m_byFirstStoneColor = 0;
			m_byTitleID = 0;
			m_byTextID = 0;
			for (i = 0; i < 3; i ++)
				m_szStoneTypeName[i] = "";
		}
		public void copyof(PROBLEM_INFO pi) {
			int i;
			m_byBoard_Type = pi.m_byBoard_Type;
			m_byStoneSize = pi.m_byStoneSize;
			for (i = 0; i < MAX_STONE_SIZE; i ++) {
				m_stonesAndAnswer[i].copyof(pi.m_stonesAndAnswer[i]);
			}
			m_byAnswer = pi.m_byAnswer;
			m_byFirstStoneColor = pi.m_byFirstStoneColor;
			m_byTitleID = pi.m_byTitleID;
			m_byTextID = pi.m_byTextID;
			for (i = 0; i < 3; i ++)
				m_szStoneTypeName[i] = pi.m_szStoneTypeName[i];
		}
	}

    public class SOLVE_HISTORY
    {
        public byte m_byProbSolved;
        public byte m_byAnswer1;
        public byte m_byAnswer2;
        public byte m_byLastStoneXPos;
        public byte m_byLastStoneYPos;

        public SOLVE_HISTORY()
        {
            Init();
        }
        public void Init()
        {
            m_byProbSolved = 0;
            m_byAnswer1 = 0;
            m_byAnswer2 = 0;
            m_byLastStoneXPos = 0;
            m_byLastStoneYPos = 0;
        }
        public void cpyof(SOLVE_HISTORY sh)
        {
            m_byProbSolved = sh.m_byProbSolved;
            m_byAnswer1 = sh.m_byAnswer1;
            m_byAnswer2 = sh.m_byAnswer2;
            m_byLastStoneXPos = sh.m_byLastStoneXPos;
            m_byLastStoneYPos = sh.m_byLastStoneYPos;
        }
    };

    public class ProblemEngine
	{
		public int				m_nKwonNum;
		public int				m_nJangNum;
		public int				m_nProbSize;
		public PROBLEM_INFO[]	m_pPInfo = new PROBLEM_INFO[MAX_PROBLEM_SIZE];

		public int				m_nBoardSize;
		public byte[,]			m_byBoard = new byte [19, 19];
		
		public ProblemEngine() {
			Init();
		}
		public void Init() {
			int i, j;
			m_nKwonNum = 0;
			m_nJangNum = 0;
			m_nProbSize = 0;
			for (i = 0; i < MAX_PROBLEM_SIZE; i ++) {
				m_pPInfo[i] = new PROBLEM_INFO();
			}
			m_nBoardSize  = 0;
			for (i = 0; i < 19; i ++) {
				for (j = 0; j > 19; j ++)
					m_byBoard[i, j] = 0;
			}
		}
		public void copyof(ProblemEngine pe) {
			int i, j;
			m_nKwonNum = pe.m_nKwonNum;
			m_nJangNum = pe.m_nJangNum;
			m_nProbSize = pe.m_nProbSize;
			for (i = 0; i < MAX_PROBLEM_SIZE; i ++) {
				m_pPInfo[i].copyof(pe.m_pPInfo[i]);
			}
			m_nBoardSize  = pe.m_nBoardSize;
			for (i = 0; i < 19; i ++) {
				for (j = 0; j > 19; j ++)
					m_byBoard[i, j] = pe.m_byBoard[i, j];
			}
		}
	};

    Texture txBoard;

    Texture[] txMark = new Texture[200];
    Texture txMesWnd;
    bool bShowTxMes = true;
    Texture txChara;
    Texture txResult;
    bool bShowTxRes = true;
    bool bResultTrue = true;
    Texture txSel;
    Texture txAnswer;
    Texture txCursor;
    bool bShowCursor = true;
    Texture txHistory;
    bool bShowTxHistory;
    Texture txSetSel;
    Texture txScrollUp;
    Texture txScrollDown;
    // Individual choice button textures
    Texture txChoiceBtn1;
    Texture txChoiceBtn2;
    Texture txChoiceBtn3;
    Texture txChoiceBtn1Focus;
    Texture txChoiceBtn2Focus;
    Texture txChoiceBtn3Focus;
    Texture[] txReturnArrowState = new Texture[3];
    Texture[] txNextArrowState = new Texture[3];
    Texture txReturnArrow;
    Texture txNextArrow;
    Rect rcDraw = new Rect();
    //Sprite m_BGView;
    
    Vector2[] m_ptMark = new Vector2[200];
    int m_nMarkCount;
    
    Vector2 m_ptSelView;
    Vector2 m_ptCursor;
	bool isVisibleCursor;
    int m_nCurX;
    int m_nCurY;
    bool m_bMoveCursor;

    string[] m_sTitle = new string[3];
    string m_sProblem;
    string m_sCaption;
    string[] m_arCaption = new string[2];
    string m_sSelect;

    private int m_nAction;
    private int m_nFrame;
    private int m_nAlpha;

    int m_nAniSel; //Animate Frame -1:none animate, 0 >= animate frame
    int m_nAniResult;

    int m_nTIAutoPlay; //timer Interval frame
    int m_nTCAutoPlay; //timer count frame
    int m_nTIAutoAns;
    int m_nTCAutoAns;

    //Game
    bool m_bInit;
    bool m_bShowAnswer;
    bool m_bShowProbText;
    int m_nShowSelect;
    int m_nGuideGroup;
    int m_nShowAnimate;

    bool m_bTimerAutoPlay;
    bool m_bTimerAutoAns;
    int m_nInitSize;
    int m_nCurNum;
    int m_nProbStatus;
    int m_nKwonNum;
    int m_nJangNum;
    int m_nProbNum;
    int m_nProbSize;
    int m_nTotalProbID;

    int m_nBoardSize;
    int m_nXPosCursor;
    int m_nYPosCursor;
    int m_nAnsSelCursor;
    STONE_POS[] m_stones = new STONE_POS[MAX_STONE_SIZE];
    int m_nStoneMax;
    int m_nBaseStoneNum;
    int m_nCurStoneColor;
    STONE_POS[] m_AnswerStone = new STONE_POS[MAX_ANSWER_STONE_SIZE];
    int m_nAnswerStone;
    byte m_probType;// = new PROBLEM_TYPE();
    int m_nProbSolve;
    byte m_byAns_YesNo;			//Answer of PROB_YES_NO
    byte m_byAns_ABC;			//Answer of PROB_SPEC_TYPE
    byte m_byAns_AIU;			//Answer of PROB_A_I_U

    STONE_POS[] m_SolveStone = new STONE_POS[30];		//Answer of PROB_DOWN, PROB_SPEC_EMPTY, PROB_SPEC_STONE
    int m_nSolveStone;
    byte[] m_bySPEC_Stone_Ans = new byte[MAX_SPEC_STONE_ANS];

    byte m_byKifuStart;
    byte m_byKifuNum;			//Current Stone Number
    byte m_byAns_Digit;			//Answer of PROB_DIGIT

    ProblemEngine m_pProbEngine;
    NORMAL_PROB_INFO m_stNormInfo = new NORMAL_PROB_INFO();
    SOLVE_HISTORY m_solveCur;
    bool m_bModified;

    int m_nLoadedBoardSize;
    int m_nCurCharacterFace;

    bool m_bTimerEnable;
    int m_nTimerChangeTurn;
    int m_nTimerDelayResult;
    int m_nTimerLongTouch;
    int m_nLongTouchKind;

    private bool m_bUIEnable;

    bool isTimer = false;
    float pressTime, responseTime;
    float lastTime;
    float timerInterval = 0.1f;
    //FirstSun
    Texture txBtnMenu;
    Texture txBtnMenuFocus;
    //Texture txBtnPrevMove;
    //Texture txBtnNextMove;
    Texture txBtnAnswer;
    Texture txBtnUndo;
    //Texture txBtnBack;
    //Texture txBtnMovOn;
    Texture txMainBtn;
    Texture txMainBtnFocus;
    bool isMenuBtnDown = false;
    //bool isPrevMoveBtnDown = false;
    //bool isNextMoveBtnDown = false;
    bool isAnswerBtnDown = false;
    bool isUndoBtnDown = false;
    //bool isBackBtnDown = false;
    //bool isMovOnBtnDown = false;
    
    // Mouse hover tracking
    bool isMenuBtnHovered = false;
    bool isAnswerBtnHovered = false;
    bool isUndoBtnHovered = false;
    bool isNextArrowHovered = false;
    bool isReturnArrowHovered = false;
    int hoveredChoiceButtonIndex = -1; // -1 means no choice button is hovered, 0-2 for choice buttons
    
    // Mouse click tracking (to show normal texture when clicked)
    bool isMenuBtnClicked = false;
    bool isAnswerBtnClicked = false;
    bool isUndoBtnClicked = false;
    bool isNextArrowClicked = false;
    bool isReturnArrowClicked = false;
    int clickedChoiceButtonIndex = -1; // -1 means no choice button is clicked
    float clickTime = 0f; // Time when button was clicked
    float lastNextPrevActionTime = 0f; // Time when last next/prev action was executed (for cooldown)
    bool isNextPrevActionInProgress = false; // Flag to prevent multiple rapid clicks on next/prev buttons


    void Awake() { 
        
    }
	// Use this for initialization
	void Start () {
        // OnActive();
    }
    public void OnActive()
    {
		csGlobal.SetStatus (csGlobal.TR1_DisplayProb); //No.238

        m_nCurProbSize = csCommon.instance.m_nAryProbSize[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang];
        csCommon.instance.m_nCurProbSize = m_nCurProbSize;

        OnLoadResource();
        OnShowWindow();
    }
	// Update is called once per frame
	void Update () {

            
        //< No.270	
        csGuide guide = guideObj.GetComponent<csGuide>();
		if (guide.isLoadingStatus) {
			guide.isLoadingStatus = false;
			guide.KillTimer_Load ();
		}
        //>

        if (csGlobal.m_bBGM == true)
        {

            if (BgAudioSource.GetComponent<AudioSource>().clip != BgAudioClip)
            {
                BgAudioSource.GetComponent<AudioSource>().clip = BgAudioClip;
                BgAudioSource.GetComponent<AudioSource>().Play();
            }
            else if (BgAudioSource.GetComponent<AudioSource>().isPlaying == false)
                BgAudioSource.GetComponent<AudioSource>().Play();

            //if (transform.GetComponent<AudioSource>().isPlaying == false)
            //    transform.GetComponent<AudioSource>().Play();
        }
        else
        {
            BgAudioSource.GetComponent<AudioSource>().Stop();

            //transform.GetComponent<AudioSource>().Stop();
        }

        if (csGlobal.isWaitingProb2Li == true)
        {
            csGlobal.colorOut.a = 1.0f;
            return;
        }
        if (csGlobal.isWaitingOut == true)
        {
            csGlobal.colorOut.a = (csGlobal.inverval_SceneJump - (Time.time - csGlobal.lastTime)) / (csGlobal.inverval_SceneJump);
			if (csGlobal.colorOut.a < 0.0f) {
				csGlobal.colorOut.a = 0.0f;
			}
            return;
        }
        if (csGlobal.isWaitingIn == true)
        {
            csGlobal.colorOut.a = (Time.time - csGlobal.lastTime) / (csGlobal.inverval_SceneJump);
			if (csGlobal.colorOut.a > 1.0f) {
				csGlobal.colorOut.a = 1.0f;
				csGlobal.isWaitingIn = false;
			}
            return;
        }

        if (isTimer == true)
        {
            if (Time.time - lastTime > timerInterval)
            {
                lastTime = Time.time;
                OnTimer();
            }
        }
            //OnTimer();
//        drawBackGround();
        if (csGlobal.nStatus == csGlobal.LI1_ProbList)
            return;
        ProcessGuide();
	}
    
    void OnLoadResource() { 
        //sound bgm_game
        InitializeGame();
        createBackGround();

        m_nAction = 0;
        m_nFrame = 0;
        isTimer = true;
        m_bTimerEnable = true;

        m_bUIEnable = false;
    }
	void InitializeGame()
    {
        int i;
        
        for (i = 0; i < MAX_STONE_SIZE; i++)
        {
            m_stones[i] = new STONE_POS();
        }

        for (i = 0; i < MAX_ANSWER_STONE_SIZE; i++)
        {
            m_AnswerStone[i] = new STONE_POS();
        }

        for (i = 0; i < 30; i++)
        {
            m_SolveStone[i] = new STONE_POS();
        }

        Problem_Init();

        m_nAniSel = -1;
        m_nAniResult = -1;

        m_nTCAutoPlay = -1;
        m_nTCAutoAns = -1;

        m_nMarkCount = 0;

		isVisibleCursor = false; //No.236, 237 
		m_nCurX = 0; //No.236, 237 // m_nCurX = -1;
		m_nCurY = 0; //No.236, 237 // m_nCurY = -1;


        m_nTimerChangeTurn = -1;
        m_nTimerDelayResult = -1;
        m_nTimerLongTouch = -1;
        m_nLongTouchKind = 0;

		m_bKeyEnable = true;
    }
    void Problem_Init()
    {
        int i;
        m_bInit = true;
        m_nShowAnimate = 0;
        m_nGuideGroup = 1;
        m_nShowSelect = 0;
        m_bShowProbText = false;
        m_bShowAnswer = false;
        m_nLoadedBoardSize = 0;
        m_nCurCharacterFace = -1;
        m_nProbStatus = STATUS_NONE;
        m_nBoardSize = 0;
        for (i = 0; i < MAX_STONE_SIZE; i++)
        {
            m_stones[i].Init();
        }
        m_nStoneMax = 0;
        m_nCurStoneColor = 0;
        for (i = 0; i < MAX_ANSWER_STONE_SIZE; i++)
        {
            m_AnswerStone[i].Init();
        }
        m_nAnswerStone = 0;
        m_probType = PROB_NONE;
        m_nProbSolve = 0;
        m_byAns_YesNo = 0;
        m_byAns_ABC = 0;
        m_byAns_AIU = 0;
        for (i = 0; i < 30; i++)
        {
            m_SolveStone[i].Init();
        }
        m_nSolveStone = 0;
        m_byKifuStart = 0;
        m_byKifuNum = 0;
        m_byAns_Digit = 0;
        m_stNormInfo.Init();
    }
    void createBackGround()
    {
        //m_BGView = Resources.Load<Sprite>("exp_prob/COMN_background");
        //m_BoardView = Resources.Load<Sprite>("PNG/COMN/COMN_board");
        txBoard = Resources.Load<Texture>("PNG/COMN/COMN_board");
        //m_MesWnd = Resources.Load<Sprite>("PNG/COMN/COMN_txt_window");
        txMesWnd = Resources.Load<Texture>("PNG/COMN/COMN_txt_window");
        //m_CharaView = Resources.Load<Sprite>("PNG/COMN/COMN_chara_normal_1");
        txChara = Resources.Load<Texture>("PNG/COMN/COMN_chara_normal_1");
        //m_HistoryView = Resources.Load<Sprite>("exp_prob/PR1_clear");
        txHistory = Resources.Load<Texture>("PNG/TR-1/TR1_clear");
        //m_SelView = Resources.Load<Sprite>("exp_prob/PR1_btn_sel");
        //m_SelView.setVisible(false);
        txSel = Resources.Load<Texture>("PNG/TR-1/TR1_window_s");
        txAnswer = Resources.Load<Texture>("PNG/TR-1/TR1_answer0");
        isSetSel = false;
        txScrollUp = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_up_1");
        txScrollDown = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_down_3");
        // Load choice button textures (fallback to main button if specific textures don't exist)
        txChoiceBtn1 = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_choice1");
        if (txChoiceBtn1 == null) txChoiceBtn1 = Resources.Load<Texture>("PNG/TR-1/TR1_window_s");
        txChoiceBtn1Focus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_choice1_cursor");
        if (txChoiceBtn1Focus == null) txChoiceBtn1Focus = Resources.Load<Texture>("PNG/TR-1/TR1_window_c");
        txChoiceBtn2 = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_choice2");
        if (txChoiceBtn2 == null) txChoiceBtn2 = Resources.Load<Texture>("PNG/TR-1/TR1_window_s");
        txChoiceBtn2Focus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_choice2_cursor");
        if (txChoiceBtn2Focus == null) txChoiceBtn2Focus = Resources.Load<Texture>("PNG/TR-1/TR1_window_c");
        txChoiceBtn3 = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_choice3");
        if (txChoiceBtn3 == null) txChoiceBtn3 = Resources.Load<Texture>("PNG/TR-1/TR1_window_s");
        txChoiceBtn3Focus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_choice3_cursor");
        if (txChoiceBtn3Focus == null) txChoiceBtn3Focus = Resources.Load<Texture>("PNG/TR-1/TR1_window_c");
        for (int i = 0; i < 3; i++)
        {
            txReturnArrowState[i] = Resources.Load<Texture>("PNG/TR-1/TR1_btn_retrun_" + (i + 1));
            txNextArrowState[i] = Resources.Load<Texture>("PNG/TR-1/TR1_btn_next_" + (i + 1));
        }
        txReturnArrow = txReturnArrowState[0];
        txNextArrow = txNextArrowState[0];

        //csc
        txMainBtn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn");
        txMainBtnFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_cursor");
        txBtnMenu = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_menu1");
        txBtnMenuFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_menu_cursor1");
        //txBtnPrevMove = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Return-one-hand");
        //txBtnNextMove = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Move-one-step");
        txBtnAnswer = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_answer");
        txBtnUndo = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Undoing");
        //txBtnBack = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Return");
        //txBtnMovOn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_move-on");
    }
    void OnShowWindow()
    {
        //Globals.playBGM(MySoundManager.bgm_game);
        //if (csCommon.instance.m_nCurProb == 0)
        //    m_nCurProb = 0;
        //else
        //    m_nCurProb = csCommon.instance.m_nCurProb;
        //dlgMenu.SetActive(false);
        //wentiList.SetActive(false);
        SetTitle();

        ///////////////////////// Initialize GoRoom Problem
        if (m_bInit)
        {
            Problem_New();
            Problem_Set();
            //			CheckInterface();
        }
        SetBoard();
        ///////////////////////////////////////////////////

        SetTitleText();

        m_nCurCharacterFace = -1;
        SetCharacter(FACE_NORMAL);

        if (m_bInit)
        {
            SetGuide();
            isBtnAgain = false;
            //m_btnAgain.setEnable(false);
        }
        else
        {
            CheckInterface();
        }

        if (m_bInit == false && m_bShowAnswer)
        {
            m_bShowAnswer = false;
            //StartCoroutine("DrawAnswerDlg", ANSDISP_ANSWER);
            DrawAnswerDlg(ANSDISP_ANSWER);
        }

        if (m_bInit)
            SetMesWnd(MES_OPEN);
        else if (m_bShowProbText)
            SetMesWnd(MES_SHOW);

        if (m_bInit == false)
        {
            if (m_bTimerAutoPlay)
                setMyTimer(TM_AUTOPLAY, TMS_AUTOPLAY);
            if (m_bTimerAutoAns)
                setMyTimer(TM_AUTO_ANS, TMS_AUTO_ANS);
        }

        CheckInterface();
        m_bInit = false;
    }
    void SetTitle()
    {
        int nPyon = csGlobal.m_pyon;
        int nKwon = csGlobal.m_kwon;
        int nJang = csGlobal.m_jang;
        if (nPyon == 0 && nKwon == 0 && nJang == 0) {
            nPyon = 0; nKwon = 0; nJang = 2;
        }

        //m_sTitle = csCommon.instance.g_sTitle[csCommon.instance.m_nIndex[nPyon, nKwon, nJang]];
    }
    void Problem_New()
    {
        m_byAns_YesNo = 0;
        m_pProbEngine = new ProblemEngine();

        if (m_pProbEngine == null)
            return;

        m_probType = PROB_NONE;
        m_bModified = false;
        if (false == Engine_Init(csGlobal.m_kwon, csGlobal.m_jang))
            return;
    }
    bool Engine_Init(int nKwonNum, int nJangNum)
    {
        bool bRet = false;

        if (csGlobal.m_pyon == 0)
        {
            if (nKwonNum >= 6)
                return false;
            if (nJangNum >= 8)
                return false;
        }
        else if (csGlobal.m_pyon == 1)
        {
            if (nKwonNum >= 4)
                return false;
            if (nJangNum >= 4)
                return false;
        }
        else if (csGlobal.m_pyon == 2)
        {
            if (nKwonNum >= 2)
                return false;
            if (nJangNum >= 5)
                return false;
        }

        m_pProbEngine.Init();

        m_pProbEngine.m_nKwonNum = nKwonNum;
        m_pProbEngine.m_nJangNum = nJangNum;

        Engine_Problem_Theme_Delete();
        if (!Engine_Problem_Theme_Init(m_nCurProbSize))
            return false;

        if (!Engine_LoadProblem(nKwonNum + 1, nJangNum + 1))
            return false;

        Engine_TitleText_Delete();
        bRet = Engine_LoadProblemText();
        bRet = Engine_LoadProblemTitle();
        //bRet = LoadProbEx();

        return bRet;
    }
    void Engine_Problem_Theme_Delete() { }
    bool Engine_Problem_Theme_Init(int nProblemSize)
    {
        for (int i = 0; i < nProblemSize; i++)
            m_pProbEngine.m_pPInfo[i].Init();
        return true;
    }
    //like load file
    bool Engine_LoadProblem(int nKwonNum, int nJangNum)
    {
        byte nPyon, nKwon, nJang;
        int nSize = 0, nDataCount = 0, nRound = 0;
        //		int			nFileSize;
        byte[] szHeader = new byte[8];
        int i = 0, j = 0, k = 0, m = 0;
        int index = 0;
        //ByteArrayInputStream baos;
        string sFile;
        if (IsYoseProblem())
        {//yose2 test
            MyLoadYoseProblem(nKwonNum);
            return true;
        }else
			sFile = "Data/problem/" + (csGlobal.m_pyon + 1) + "-problem.bytes";
		byte[] buf = csData.readAllBytesFromFile(sFile);

        if (buf == null)
            return false;

            //Read Header
            for (i = 0; i < 8; i++)
                szHeader[i] = buf[i];
            index += 8;
            while (nRound < 100)
            {
                nPyon = buf[index];
                index++;
                nKwon = buf[index];
                index++;
                nJang = buf[index];
                index++;
                nSize = FourByte2int(buf[index], buf[index + 1], buf[index + 2], buf[index + 3]);
                index += 4;
                
                if ((nKwonNum != nKwon) || (nJangNum != nJang))
                {
                    index += nSize;
                    nRound++;
                    continue;
                }

                //Read Problem Size
                nDataCount = FourByte2int(buf[index], buf[index + 1], buf[index + 2], buf[index + 3]);
                index += 4;
                //ASSERT( nDataCount <= g_GoRoom->m_nCurProbSize );

                for (i = 0; i < nDataCount; i++)
                {
                    byte byJangTitle;
                    byte byAnswerType;
                    byte byProbString;
                    int nDataCount1;
                    int[] nArrayGo = new int[MAX_STONE_SIZE];
                    int nDataCount2;
                    int[] nArrayPointer = new int[MAX_ANSWER_NUM];
                    int nDataCount3;
                    int[] nArrayAnswer = new int[MAX_STONE_SIZE];
                    int kk = 0;
                    int nRealStoneCount = 0;
                    bool bBoard19 = false;

                    byJangTitle = buf[index];
                    index++;
                    byAnswerType = buf[index];
                    index++;
                    byProbString = buf[index];
                    index++;
                    nDataCount1 = FourByte2int(buf[index], buf[index + 1], buf[index + 2], buf[index + 3]);
                    index += 4;

                    for (j = 0; j < nDataCount1; j++)
                    {
                        //ASSERT(j < MAX_STONE_SIZE);
                        nArrayGo[j] = FourByte2int(buf[index], buf[index + 1], buf[index + 2], buf[index + 3]);
                        index += 4;
                    }
                    nDataCount2 = FourByte2int(buf[index], buf[index + 1], buf[index + 2], buf[index + 3]);
                    index += 4;

                    for (j = 0; j < nDataCount2; j++)
                    {
                        //ASSERT(j < MAX_ANSWER_NUM);
                        nArrayPointer[j] = FourByte2int(buf[index], buf[index + 1], buf[index + 2], buf[index + 3]);
                        index += 4;
                    }
                    nDataCount3 = FourByte2int(buf[index], buf[index + 1], buf[index + 2], buf[index + 3]);
                    index += 4;

                    for (j = 0; j < nDataCount3; j++)
                    {
                        //ASSERT(j < MAX_STONE_SIZE);
                        nArrayAnswer[j] = FourByte2int(buf[index], buf[index + 1], buf[index + 2], buf[index + 3]);
                        index += 4;
                    }

                    // Value Setting -------------------------
                    switch (byAnswerType)
                    {
                        case ANSWER_HWALO:
                            m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_NONE_ANSWER;
                            break;
                        case ANSWER_CHECK:
                            m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_YES_NO;
                            break;
                        case ANSWER_LETTER:
                        case ANSWER_COUNT:
                            m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_A_I_U;
                            break;
                        case ANSWER_ROUND:
                            m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_SPEC_EMPTY;
                            break;
                        case ANSWER_PICK:
                        case ANSWER_WHITE_ROUND:
                            m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_SPEC_STONE;
                            break;
                        case ANSWER_STONE_B:
                        case ANSWER_STONE_W:
                        case ANSWER_SWAP:
                            m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_NORMAL;
                            break;
                        case ANSWER_DIGIT:
                            m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_DIGIT;
                            break;
                        case ANSWER_TERM:
                            m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_SPEC_TYPE;
                            break;
                        default:
                            m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_NONE_ANSWER;
                            break;
                    }
                    if (nDataCount3 == 0)
                        m_pProbEngine.m_pPInfo[i].m_byBoard_Type = PROB_NONE_ANSWER;

                    nRealStoneCount = nDataCount1;
                    // 19, 13 BoardType
                    for (j = 0; j < nDataCount1; j++)
                    {
                        int nx = (nArrayGo[j] & 0xFF0000) >> 16;
                        int ny = (nArrayGo[j]) >> 24;

                        if ((nx < 0) || (nx > 18) || (ny < 0) || (ny > 18))
                        {
                            nRealStoneCount--;
                            nArrayGo[j] = nArrayGo[nRealStoneCount];
                            continue;
                        }

                        if ((nx > 11) || (ny < 8))
                        {
                            bBoard19 = true;
                            break;
                        }
                    }

                    if (nDataCount3 == 0)
                        bBoard19 = true;

                    nDataCount1 = nRealStoneCount;

                    if (bBoard19)
                        m_pProbEngine.m_pPInfo[i].m_byBoard_Type |= 0x10;

                    m_pProbEngine.m_pPInfo[i].m_byStoneSize = (byte)nDataCount1;

                    for (j = 0; j < nDataCount1; j++)
                    {
                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byNum = (byte)((nArrayGo[j] & 0xFF00) >> 8);

                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byXPos = (byte)((nArrayGo[j] & 0xFF0000) >> 16);
                        if (!bBoard19)
                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byYPos = (byte)(18 - (nArrayGo[j] >> 24));
                        else
                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byYPos = (byte)(nArrayGo[j] >> 24);

                        switch (nArrayGo[j] & 0xFF)
                        {
                            case 0x21:
                            case 0x01:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_BLACK;
                                break;
                            case 0x22:
                            case 0x02:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_WHITE;
                                break;
                            case 0x11:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_BLACK_TRIAN;
                                break;
                            case 0x12:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_WHITE_TRIAN;
                                break;
                            case 0x00:
                                {
                                    switch (m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byNum)
                                    {
                                        case 0:
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_JPN_CHAR_A;
                                            break;
                                        case 1:
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_JPN_CHAR_I;
                                            break;
                                        case 2:
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_JPN_CHAR_U;
                                            break;
                                    }
                                }
                                break;
                            case 0x10:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_ARROW_LEFT;
                                break;
                            case 0x20:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_ARROW_RIGHT;
                                break;
                            case 0x30:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_ARROW_UP;
                                break;
                            case 0x40:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_ARROW_DOWN;
                                break;
                            case 0x31:
                            case 0x32:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = ST_STONE_POS;
                                break;
                            default:
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[j].m_byType = (byte)ST_NONE;
                                break;
                        }
                    }


                    kk = nDataCount1;

                    if (byAnswerType == ANSWER_STONE_B)
                    {
                        for (j = 0; j < nDataCount3; j++)
                        {
                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byNum = 1;
                            kk++;
                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byXPos = (byte)((nArrayAnswer[j] & 0xFF0000) >> 16);

                            if (!bBoard19)
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(18 - (nArrayAnswer[j] >> 24));
                            else
                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(nArrayAnswer[j] >> 24);

                            //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byXPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byXPos < 19);
                            //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byYPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byYPos < 19);

                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byType = ST_BLACK;
                            kk++;
                        }
                        m_pProbEngine.m_pPInfo[i].m_byAnswer = (byte)nDataCount3;
                    }
                    else
                    {
                        for (j = 0; j < nDataCount2; j++)
                        {
                            int nStart, nEnd;
                            nEnd = (nArrayPointer[j] >> 16);
                            nStart = (nArrayPointer[j] & 0xFFFF);
                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byNum = (byte)(nEnd - nStart);

                            kk++;
                            for (k = nStart; k < nEnd; k++)
                            {
                                switch (byAnswerType)
                                {
                                    case ANSWER_CHECK:
                                        m_pProbEngine.m_pPInfo[i].m_byAnswer = (byte)(nArrayAnswer[0] >> 16);
                                        break;
                                    case ANSWER_DIGIT:
                                        m_pProbEngine.m_pPInfo[i].m_byAnswer = (byte)((nArrayAnswer[0] & 0xFF0000) >> 16);
                                        break;
                                    case ANSWER_STONE_B:
                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byXPos = (byte)((nArrayAnswer[k] & 0xFF0000) >> 16);

                                        if (!bBoard19)
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(18 - (nArrayAnswer[k] >> 24));
                                        else
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(nArrayAnswer[k] >> 24);

                                        //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byXPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byXPos < 19);
                                        //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byYPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byYPos < 19);

                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byType = ST_BLACK;
                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byNum = (byte)(k - nStart + 1);
                                        break;
                                    case ANSWER_STONE_W:
                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byXPos = (byte)((nArrayAnswer[k] & 0xFF0000) >> 16);

                                        if (!bBoard19)
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(18 - (nArrayAnswer[k]) >> 24);
                                        else
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(nArrayAnswer[k] >> 24);

                                        //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byXPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byXPos < 19);
                                        //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byYPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byYPos < 19);

                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byType = ST_WHITE;
                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byNum = (byte)(k - nStart + 1);
                                        break;
                                    case ANSWER_ROUND:
                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byXPos = (byte)((nArrayAnswer[k] & 0xFF0000) >> 16);

                                        if (!bBoard19)
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(18 - (nArrayAnswer[k] >> 24));
                                        else
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(nArrayAnswer[k] >> 24);

                                        //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byXPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byXPos < 19);
                                        //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byYPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byYPos < 19);

                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byType = ST_EMPTY_POS;
                                        m_pProbEngine.m_pPInfo[i].m_byAnswer = (byte)nDataCount3;
                                        break;
                                    case ANSWER_PICK:
                                    case ANSWER_WHITE_ROUND:
                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byXPos = (byte)((nArrayAnswer[k] & 0xFF0000) >> 16);

                                        if (!bBoard19)
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(18 - (nArrayAnswer[k] >> 24));
                                        else
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(nArrayAnswer[k] >> 24);

                                        //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byXPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byXPos < 19);
                                        //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byYPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byYPos < 19);

                                        m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byType = ST_STONE_POS;
                                        m_pProbEngine.m_pPInfo[i].m_byAnswer = (byte)nDataCount3;
                                        break;
                                    case ANSWER_LETTER:
                                    case ANSWER_COUNT:
                                        {
                                            int nX, nY;
                                            nX = m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byXPos = (byte)((nArrayAnswer[k] & 0xFF0000) >> 16);

                                            if (!bBoard19)
                                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(18 - (nArrayAnswer[k] >> 24));
                                            else
                                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(nArrayAnswer[k] >> 24);

                                            //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byXPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byXPos < 19);
                                            //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byYPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byYPos < 19);

                                            nY = m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos;

                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byType = ST_SPEC_ELLIPSE;
                                            for (m = 0; m < nDataCount1; m++)
                                            {
                                                if ((m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[m].m_byXPos == nX) &&
                                                    (m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[m].m_byYPos == nY))
                                                {
                                                    m_pProbEngine.m_pPInfo[i].m_byAnswer = m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[m].m_byType;
                                                    break;
                                                }
                                            }
                                        }
                                        break;
                                    case ANSWER_SWAP:
                                        {
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byXPos = (byte)((nArrayAnswer[k] & 0xFF0000) >> 16);

                                            if (!bBoard19)
                                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(18 - (nArrayAnswer[k] >> 24));
                                            else
                                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byYPos = (byte)(nArrayAnswer[k] >> 24);

                                            //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byXPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byXPos < 19);
                                            //ASSERT(pInfo[i].m_stonesAndAnswer[kk].m_byYPos >= 0 && pInfo[i].m_stonesAndAnswer[kk].m_byYPos < 19);

                                            if ((k - nStart) % 2 == 0)
                                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byType = ST_BLACK;
                                            else
                                                m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byType = ST_WHITE;
                                            m_pProbEngine.m_pPInfo[i].m_stonesAndAnswer[kk].m_byNum = (byte)(k - nStart + 1);
                                            m_pProbEngine.m_pPInfo[i].m_byAnswer = (byte)nDataCount2;
                                        }
                                        break;
                                    case ANSWER_TERM:
                                        break;
                                    case ANSWER_HWALO:
                                        break;
                                }
                                kk++;
                            }
                        }
                    }

                    switch (byAnswerType)
                    {
                        case ANSWER_STONE_B:
                            m_pProbEngine.m_pPInfo[i].m_byFirstStoneColor = ST_BLACK;
                            break;
                        case ANSWER_STONE_W:
                            m_pProbEngine.m_pPInfo[i].m_byFirstStoneColor = ST_WHITE;
                            break;
                        case ANSWER_SWAP:
                            m_pProbEngine.m_pPInfo[i].m_byFirstStoneColor = ST_BLACK;
                            break;
                        default:
                            m_pProbEngine.m_pPInfo[i].m_byFirstStoneColor = (byte)ST_NONE;
                            break;
                    }

                    m_pProbEngine.m_pPInfo[i].m_byTitleID = byJangTitle;
                    m_pProbEngine.m_pPInfo[i].m_byTextID = byProbString;

                    if (m_pProbEngine.m_pPInfo[i].m_byBoard_Type == PROB_SPEC_TYPE)
                    {
                        int[, ] nRR = { { 0, 1, 2 }, { 0, 2, 1 }, { 1, 0, 2 }, { 1, 2, 0 }, { 2, 0, 1 }, { 2, 1, 0 } };
                        string[] strType = new string[3];
                        byte[] byArrayAnswer = new byte[4 * nDataCount3];

                        for (int p = 0; p < nDataCount3; p++)
                        {
                            
                            Int2Bytes(byArrayAnswer, p * 4, nArrayAnswer[p]);
                            //							byArrayAnswer[p * 4] = (byte)(nArrayAnswer[p] & 0xFF);
                            //							byArrayAnswer[p * 4 + 1] = (byte)((nArrayAnswer[p] >> 8) & 0xFF);
                            //							byArrayAnswer[p * 4 + 2] = (byte)((nArrayAnswer[p] >> 16) & 0xFF);
                            //							byArrayAnswer[p * 4 + 3] = (byte)((nArrayAnswer[p] >> 24) & 0xFF);
                        }

                        int nSolveNum = 0, nR;
                        int[] nRand = new int[3];

                        for (int t = 0; t < 3; t++)
                        {
                            byte[] byStrType = new byte[byArrayAnswer[t]];

                            int s1 = 3;
                            int s2 = 3 + byArrayAnswer[0];
                            int s3 = 3 + byArrayAnswer[0] + byArrayAnswer[1];
                            for (int s = 0; s < byArrayAnswer[t]; s++)
                            {
                                if (t == 0)
                                    byStrType[s] = byArrayAnswer[s1 + s];
                                else if (t == 1)
                                    byStrType[s] = byArrayAnswer[s2 + s];
                                else
                                    byStrType[s] = byArrayAnswer[s3 + s];
                            }
                            //strType[t] =  System.Text.Encoding.UTF8.GetString(byStrType);

						strType[t] = USEncoder.ToEncoding.ToUnicode(byStrType);
                            //strType[t] =  System.Text.Encoding.UTF32.GetString(byStrType);
                            //strType[t] = new System.String(byte2char(byStrType, 4 * nDataCount3));
                        }

                        nR = i % 6;

                        nRand[0] = nRR[nR, 0]; nRand[1] = nRR[nR, 1]; nRand[2] = nRR[nR, 2];

                        // string cat
                        j = 0;
                        while (j < 3)
                        {
                            if (nRand[j] == 0) // Solution Num
                                nSolveNum = j;
                            m_pProbEngine.m_pPInfo[i].m_szStoneTypeName[j] = strType[nRand[j]];
                            j++;
                        }
                        m_pProbEngine.m_pPInfo[i].m_byAnswer = (byte)nSolveNum;
                    }
                }
                break;

            }

            if (nRound >= 100)
                return false;
        return true;
    }
    int FourByte2int(byte b1, byte b2, byte b3, byte b4)
    {
        long result = 0;
        int n1, n2, n3, n4;
        n1 = (int)b1;
        n2 = (int)b2;
        n3 = (int)b3;
        n4 = (int)b4;
        if (b1 < 0x80)
            result = (n4 * 256 + n3) * 256 * 256 + n2 * 256 + n1;
        else
            result = (n4 * 256 + n3) * 256 * 256 + n2 * 256 + n1 - ((long)256 * 256 * 256 * 256);

        return (int)result;
    }
    short TwoByte2Short(byte b1, byte b2)
    {
        int result = 0;
        int n1, n2;
        n1 = (int)b1;
        n2 = (int)b2;
        if (n2 < 0x80)
            result = n2 * 256 + n1;
        else
            result = n2 * 256 + n1 - (256 * 256);
        return (short)result;
    }
    void Int2Bytes(byte[] dest, int offset, int value)
    {
        dest[offset + 3] = (byte)((value & 0xff000000) >> 24);
        dest[offset + 2] = (byte)((value & 0x00ff0000) >> 16);
        dest[offset + 1] = (byte)((value & 0x0000ff00) >> 8);
        dest[offset + 0] = (byte)((value & 0x000000ff));
    }
    char[] byte2char(byte[] source, int nLen) {
        nLen = source.Length;
        char[] ret = new char[nLen];
        for (int i = 0; i < nLen; i++) {
            ret[i] = (char)source[i];
        }
        return ret;
    }
    void Engine_TitleText_Delete() { }
    bool Engine_LoadProblemText() { return true; }
    bool Engine_LoadProblemTitle() { return true; }
    void Problem_Set()
    {
        int i, j;
        int nBoardIndex;
        int nTempBoardSize = 13;

        m_nTimerChangeTurn = -1; // add guru 2016.11.09

        m_nProbStatus = STATUS_NONE;
        m_nKwonNum = csGlobal.m_kwon + 1;
        m_nJangNum = csGlobal.m_jang + 1;
        m_nProbNum = csCommon.instance.m_nCurProb;
        m_nProbSize = m_nCurProbSize;

        m_nTotalProbID = Engine_GetProblemID(m_nKwonNum, m_nJangNum, m_nProbNum);

        Engine_NormalProb_Delete();

        for (i = 0; i < MAX_STONE_SIZE; i++)
            m_stones[i].Init();

        nBoardIndex = m_pProbEngine.m_pPInfo[m_nProbNum].m_byBoard_Type >> 4;
        nTempBoardSize = (nBoardIndex == 0) ? 13 : 19;
        m_probType = (byte)(m_pProbEngine.m_pPInfo[m_nProbNum].m_byBoard_Type & 0x0F);

        if (m_nBoardSize != nTempBoardSize)
        {
            m_nBoardSize = nTempBoardSize;
            m_nXPosCursor = 0;
            m_nYPosCursor = 0;
            SetBoard();
        }

        m_nStoneMax = m_pProbEngine.m_pPInfo[m_nProbNum].m_byStoneSize;
        m_nCurStoneColor = m_pProbEngine.m_pPInfo[m_nProbNum].m_byFirstStoneColor;

        for (i = 0; i < m_nStoneMax; i++)
        {
            m_stones[i].copyof(m_pProbEngine.m_pPInfo[m_nProbNum].m_stonesAndAnswer[i]);
        }

        m_nBaseStoneNum = 0;
        for (i = 0; i < m_nStoneMax; i++)
            if (m_nBaseStoneNum < m_stones[i].m_byNum)
                m_nBaseStoneNum = m_stones[i].m_byNum;

        if (m_probType == PROB_NORMAL)
            Engine_NormalProb_Init();

        m_nProbSolve = NO_SOLVE;
        
        //Answer Initialize
        m_byAns_YesNo = 0;
        m_byAns_AIU = 0;
        m_byAns_ABC = 0;

        for (i = 0; i < 30; i++)
            m_SolveStone[i].Init();
        m_nSolveStone = 0;

        //modiified 
        m_nShowAnimate = 0;
        m_bShowAnswer = false;
        m_nAnsSelCursor = 0;
        m_nCurNum = 0; //20061104
        m_nInitSize = m_nStoneMax;
        m_bTimerAutoPlay = false;
        m_bTimerAutoAns = false;
        //m_bTimerSelBlink = false;

        m_byAns_Digit = 0;

        if (m_probType == PROB_NONE_ANSWER)
        {
            SortStones(m_nStoneMax);

            for (i = 0; i < m_nStoneMax; i++)
            {
                if (m_stones[i].m_byNum >= 1)
                {
                    m_byKifuNum = 0;
                    m_byKifuStart = (byte)i;
                    break;
                }
            }
        }
        else
        {
            m_byKifuStart = 0;
            m_byKifuNum = 0;
        }

        for (i = 0; i < MAX_ANSWER_STONE_SIZE; i++)
            m_AnswerStone[i].Init();
        m_nAnswerStone = 0;

        for (i = 0; i < 19; i++)
        {
            for (j = 0; j < 19; j++)
                m_pProbEngine.m_byBoard[i, j] = 0;
        }
        m_pProbEngine.m_nBoardSize = m_nBoardSize;

        m_bModified = false;

        for (i = 0; i < MAX_SPEC_STONE_ANS; i++ )
        {
            m_bySPEC_Stone_Ans[i] = 0;
        }

        txScrollDown = csGlobal.instance.txScrollDown3;
        txScrollUp = csGlobal.instance.txScrollUp1;
        //m_bySPEC_Stone_Ans.Initialize();

		//< Cursor No.401
		if ( (m_nCurX < 0) || (m_nCurX > m_nBoardSize - 1) ||
			(m_nCurY < 0) || (m_nCurY > m_nBoardSize - 1) )
		{
			m_nCurX = 0;
			m_nCurY = 0;
			m_ptCursor = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, m_nCurX, m_nCurY);
		}
		//>

		m_bKeyEnable = true;
    }
    int Engine_GetProblemID(int nKwonNum, int nJangNum, int nProbNum)
    {
        int nProbID = 0, i;

        if ((nKwonNum <= 0) || (nJangNum <= 0))
            return 0;

        nKwonNum--;
        nJangNum--;

        if ((nKwonNum <= 0) && (nJangNum <= 0))//Then StartGR
            return nProbNum;

        for (i = 0; i < (nKwonNum * 8 + nJangNum); i++)
        {
            nProbID += csCommon.instance.m_nAryProbSize[csGlobal.m_pyon, i / 8, i % 8];
        }

        nProbID += nProbNum;
        return nProbID;
    }
    bool Engine_NormalProb_Delete()
    {
        m_stNormInfo.Init();

        return true;
    }
    bool Engine_NormalProb_Init()
    {

        int i, j, nAnswerStartPos = 0;
        PROBLEM_INFO pProb = new PROBLEM_INFO();

        m_stNormInfo.Init();

        if (m_probType != PROB_NORMAL)
            return false;

        pProb.copyof(m_pProbEngine.m_pPInfo[m_nProbNum]);

        m_stNormInfo.m_byTreeNum = pProb.m_byAnswer;
        m_stNormInfo.m_byUseTree = (byte)0xFF;

        nAnswerStartPos = (int)(pProb.m_byStoneSize);

        i = 0;
        while (m_stNormInfo.m_byTreeNum > i)
        {
            int nStoneNum = 0;

            nStoneNum = pProb.m_stonesAndAnswer[nAnswerStartPos].m_byNum;
            if (nStoneNum <= 0 || nStoneNum >= MAX_ANSWER_LENGTH)
                break;

            for (j = 0; j < nStoneNum; j++)
                m_stNormInfo.m_stoneAns[i, j].Init();

            m_stNormInfo.m_byAnswerSize[i] = (byte)nStoneNum;
            for (j = 0; j < nStoneNum; j++)
            {
                m_stNormInfo.m_stoneAns[i, j].copyof(pProb.m_stonesAndAnswer[nAnswerStartPos + j + 1]);
            }

            nAnswerStartPos += nStoneNum + 1;
            i++;
        }

        if (i < m_stNormInfo.m_byTreeNum)
            return false;
        else
            return true;
    }
    bool SortStones(int nStoneSize)
    {
        STONE_POS[] pTempStones = new STONE_POS[nStoneSize];
        int i, j, nCurNum = 0;

        if (nStoneSize <= 0)
            return false;

        if (csGlobal.m_pyon == 1)
        {
            if (m_nKwonNum == 3 && m_nJangNum == 1 && m_nProbNum == 44)
            {
                i = 0;
                while (nStoneSize > i)
                {
                    if (m_stones[i].m_byXPos == 12 && m_stones[i].m_byYPos == 15)
                        m_stones[i].m_byNum = 12;
                    i++;
                }
            }
        }

        for (i = 0; i < nStoneSize; i++)
        {
            pTempStones[i] = new STONE_POS();
        }

        nCurNum = 0;
        i = 0;
        while (nStoneSize > i)
        {
            for (j = 0; j < nStoneSize; j++)
            {
                if (nCurNum == m_stones[j].m_byNum)
                {
                    pTempStones[i].copyof(m_stones[j]);
                    i++;
                }
            }
            nCurNum++;
        }

        for (i = 0; i < nStoneSize; i++)
        {
            m_stones[i].copyof(pTempStones[i]);
        }

        return true;
    }
    void SetBoard()
    {
        if (m_nLoadedBoardSize == m_nBoardSize)
            return;

        m_nLoadedBoardSize = m_nBoardSize;

        switch (m_nBoardSize)
        {
            case 6:
                txBoard = Resources.Load<Texture>("PNG/board/COMN_board6");
                break;
            case 9:
                txBoard = Resources.Load<Texture>("PNG/board/COMN_board9");
                break;
            case 13:
				txBoard = Resources.Load<Texture>("PNG/board/COMN_board19trim"); // No.234 // txBoard = Resources.Load<Texture>("PNG/board/COMN_board13");
                break;
            default:
                txBoard = Resources.Load<Texture>("PNG/board/COMN_board19");
                break;
        }
        //m_BoardPanel.GetComponent<Image>().sprite = m_BoardView;
    }
    void SetTitleText()
    {
        string strProbNum, strProbSize;
        if (m_nProbNum + 1 < 10)
            strProbNum = "00" + (m_nProbNum + 1);
        else if (m_nProbNum + 1 < 100)
            strProbNum = "0" + (m_nProbNum + 1);
        else
            strProbNum = "" + (m_nProbNum + 1);

        if (m_nProbSize < 10)
            strProbSize = "00" + m_nProbSize;
        else if (m_nProbSize < 100)
            strProbSize = "0" + m_nProbSize;
        else
            strProbSize = "" + m_nProbSize;

        m_sProblem = "問題(" + strProbNum + "/" + strProbSize + ")";
        
        int nTitleID = (int)m_pProbEngine.m_pPInfo[m_nProbNum].m_byTitleID;
        if (csGlobal.m_pyon == 0)
            m_sCaption = g_szTitleProb[nTitleID];
        else if (csGlobal.m_pyon == 2)
            m_sCaption = g_szTitleProb2[nTitleID];
        else
            m_sCaption = g_szTitleProb1[nTitleID];

        m_arCaption = m_sCaption.Split(csGlobal.separatorString, System.StringSplitOptions.RemoveEmptyEntries);
        
        nTitleID = csCommon.instance.m_nIndex[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang];
        //string title;
        m_sTitle[0] = csCommon.instance.g_sTitle[nTitleID, 0];
        m_sTitle[1] = csCommon.instance.g_sTitle[nTitleID, 1];
        m_sTitle[2] = "";
        string[] strTemp = new string[2];
        strTemp = m_sTitle[1].Split(csGlobal.separatorString, System.StringSplitOptions.RemoveEmptyEntries);
        if (strTemp.Length >= 2)
        {
            m_sTitle[1] = strTemp[0];
            m_sTitle[2] = strTemp[1];
        }
        //m_sTitle = title.Split(csGlobal.separatorString, 2, System.StringSplitOptions.RemoveEmptyEntries);
        //txtProblem.GetComponent<Text>().text = m_sProblem;
        //title.GetComponent<Text>().text = m_sTitle;
        //txtCaption.GetComponent<Text>().text = m_sCaption;

    }
    string[] g_szTitleProb = {
		"",
		"生きる手",
		"取る手",
		"地の数え方",
		"打ってはいけないところ",
        	
	};
    string[] g_szTitleProb1 = {
	    "",
	    "ツケにはハネよ",
	    "ハネにはノビよ",
	    "引きにはツギ",
	    "キリにはノビよ",
	    "カケツギの所が急所",
	    "分断",
	    "生きる手",
	    "取る手",
	    "オイオトシ",
	    "連絡",
	    "切断",
	    "攻め合い"
    };
    string[] g_szTitleProb2 = { 
        "",
	    "定石",
	    "布石",
	    "打ち込み",
	    "攻め",
	    "サバキ、シノギ\n守りの手筋",
	    "石の連絡",
	    "石の切断",
	    "生きる手",
	    "取る手"
    };
    void SetCharacter(int nFace)
    {
        if (m_nCurCharacterFace == nFace)
            return;

        m_nCurCharacterFace = nFace;

        switch (nFace)
        {
            case FACE_NORMAL:
                //m_CharaView = Resources.Load<Sprite>("PNG/COMN/COMN_chara_normal_1");
                txChara = Resources.Load<Texture>("PNG/COMN/COMN_chara_normal_1");
                break;
            case FACE_SIDE:
                //m_CharaView = Resources.Load<Sprite>("PNG/COMN/COMN_chara_left_1");
                txChara = Resources.Load<Texture>("PNG/COMN/COMN_chara_left_1");
                break;
            case FACE_OK:
                //m_CharaView = Resources.Load<Sprite>("PNG/COMN/COMN_chara_correct");
                txChara = Resources.Load<Texture>("PNG/COMN/COMN_chara_correct");
                break;
            case FACE_NG:
                //m_CharaView = Resources.Load<Sprite>("PNG/COMN/COMN_chara_incorrect");
                txChara = Resources.Load<Texture>("PNG/COMN/COMN_chara_incorrect");
                break;
        }
    }
    void SetGuide()
    {
        if ((m_nProbStatus != STATUS_SOLVED) || (m_nProbSolve != SOLVE_FAILED))
        { }//    m_btnAnswer.setEnable(false);
        else { }
            //m_btnAnswer.setEnable(true);
    }///////////////////////////////////////////guru
    void CheckInterface()
    {
        //Check Character
        //	if ((m_nProbStatus == STATUS_VIEW_ANSWER) || (m_nGuideGroup == 2))
        //		[self SetCharacter:FACE_SIDE];

        if (m_nProbStatus == STATUS_NONE && m_bShowProbText)
            SetCharacter(FACE_NORMAL);
        else
            SetCharacter(FACE_SIDE);

        if (m_nGuideGroup == 3)
            SetCharacter(FACE_OK);
        else if (m_nGuideGroup == 4)
            SetCharacter(FACE_NG);

        //Check Problem button
        if (m_nProbNum > 0)
        { }//    m_btnListPrev.setEnable(true);
        else
        { }// m_btnListPrev.setEnable(false);

        if (m_nProbNum < m_nProbSize - 1)
        { }//    m_btnListNext.setEnable(true);
        else
        { }// m_btnListNext.setEnable(false);

        //Check Ans sel status
        if ((m_nShowSelect % 2) == 1)
        {
            if (m_probType == PROB_YES_NO)
                nLimit = 1;
            else if (m_probType == PROB_SPEC_TYPE)
                nLimit = 2;
            else// if (m_probType == PROB_DIGIT)
                nLimit = 98;

            if (m_nAnsSelCursor < nLimit)
            { }//    m_btnSelUp.setEnable(true);
            else
            { }// m_btnSelUp.setEnable(false);

            if (m_nAnsSelCursor > 0)
            { }//    m_btnSelDown.setEnable(true);
            else
            { }// m_btnSelDown.setEnable(false);
        }

        if (m_bShowProbText)
        {
            isBtnAgain = false;
        }//    m_btnAgain.setEnable(false);
        else
        {
            isBtnAgain = true;
        }// m_btnAgain.setEnable(true);

        if ((m_nProbStatus != STATUS_SOLVED) || (m_nProbSolve != SOLVE_FAILED))
        { }//    m_btnAnswer.setEnable(false);
        else
        { }// m_btnAnswer.setEnable(true);

        if (m_nProbStatus == STATUS_NONE &&
                m_bShowProbText == false &&
                (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE))
        {
            isSetSel = true;//    m_btnSetSel.setVisible(true);
        }
        else
        {
            isSetSel = false;// m_btnSetSel.setVisible(false);
        }
        //		UpdateWindow();
    }

    void SleepForSeconds(float fTime)
    {   
        isSleeping = true;
        StartCoroutine("sleep", fTime);
        while (true)
        {
            if (isSleeping == false)
                break;
        }
    }
    IEnumerable sleep(float fTime) {
        yield return new WaitForSeconds(fTime);
        isSleeping = false;
    }
    void DrawAnswerDlg(int nType){

        if (m_bShowAnswer)
            return;
		
		if ( nType == ANSDISP_RESULT )
		{   
			if (m_nProbStatus == STATUS_SOLVED)
			{
                if (m_probType != PROB_YES_NO && m_probType != PROB_DIGIT && m_probType != PROB_SPEC_TYPE)
                {
                    //STD.sleep(500);
                    //Sleep(0.5f);
                    //yield return new WaitForSeconds(0.5f);
                    //SleepForSeconds(0.5f);
                }
				
				if ( m_nProbSolve == SOLVE_SUCCESS )
				{
                    csGlobal.SoundEffect(csGlobal.SOUND_OK);
					SetCharacter(FACE_OK);
					m_nGuideGroup = 3;
					
                    //global guru
					// if (csCommon.instance.m_byProblem[csGlobal.m_pyon].data[csGlobal.m_kwon, csGlobal.m_jang, csCommon.instance.m_nCurProb + 1] == 0)
					{
						//Globals.g_Global.SetCheckProblem();
                        csGlobal.SetCheckProblem();
                        bShowTxHistory = true;//m_HistoryView.setVisible(true);
					}
                    //m_ResultView = Resources.Load<Sprite>("Images/exp_prob/PR1_correct");
                    txResult = Resources.Load<Texture>("PNG/TR-1/TR1_correct");
                    if (csCommon.instance.m_nCurProbSize - 1 == csCommon.instance.m_nCurProb)
                    {
                        csGlobal.SetStatus(csGlobal.ClearLastProb);
                    }else
                        csGlobal.SetStatus(csGlobal.TR1_Correct);
                    bShowTxRes = true;//result.SetActive(true);//m_ResultView.setVisible(true);
                    bResultTrue = true;
					m_nShowAnimate = 1;
					m_bUIEnable = false;
					m_nTimerDelayResult = 0;
				}
				else if ( m_nProbSolve == SOLVE_FAILED )
				{
					//Globals.playSE(MySoundManager.se_no);
                    csGlobal.SoundEffect(csGlobal.SOUND_NO);
					SetCharacter(FACE_NG);
					m_nGuideGroup = 4;

                    txResult = Resources.Load<Texture>("PNG/TR-1/TR1_incorrect");
                    csGlobal.SetStatus(csGlobal.TR1_Incorrect);
                    bShowTxRes = true;//result.SetActive(true);//ResultView.setVisible(true);
                    bResultTrue = false;
					m_nShowAnimate = 2;
					m_bUIEnable = false;
					m_nTimerDelayResult = 0;
					
					//m_btnAnswer.setEnable(true);
				}
			}
			
			isVisibleCursor = false; //No.236, 237 // m_nCurX = -1;

            bShowCursor = false;//cursor.SetActive(false);//m_CursorView.setVisible(false);
            //yield return null;
			return;
		}
        byte byAnswer = m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer;
        //csc add---------
        if (csGlobal.m_pyon == 0 && csGlobal.m_kwon == 5 && csGlobal.m_jang == 4 && csCommon.instance.m_nCurProb == 118)
            byAnswer = 6;
        //-------------

        //string sAnswer = System.Text.Encoding.UTF8.GetString(byAnswer);
        if (m_probType == PROB_DIGIT)
        {
            //			m_lblSelect.font = [UIFont boldSystemFontOfSize:21];
            m_sSelect = "" + byAnswer;
            //m_sSelect = byAnswer.ToString();
        }
        else if (m_probType == PROB_YES_NO)
        {
            //			m_lblSelect.font = [UIFont boldSystemFontOfSize:21];
            if (byAnswer == 0)
                m_sSelect = "×";
            else
                m_sSelect = "○";
        }
        else if (m_probType == PROB_SPEC_TYPE)
        {
            //			m_lblSelect.font = [UIFont boldSystemFontOfSize:13];
            //			int len = strlen(m_pProbEngine.m_pPInfo[m_nProbNum].m_szStoneTypeName[byAnswer]);
            //			NSData *strData = [NSData dataWithBytes:m_pProbEngine.m_pPInfo[m_nProbNum].m_szStoneTypeName[byAnswer] length:len];
            //			sAnswer = [[NSString alloc] initWithData:strData encoding:NSShiftJISStringEncoding];
            
            m_sSelect = m_pProbEngine.m_pPInfo[m_nProbNum].m_szStoneTypeName[byAnswer];
            if (csGlobal.m_pyon == 0 && csGlobal.m_kwon == 5 && csGlobal.m_jang == 4 && csCommon.instance.m_nCurProb == 118)
                m_sSelect = "6";
        }
        else
        {
            //yield return null;
            return;
        }

        //m_btnSelUp.setVisible(false);
        //m_btnSelDown.setVisible(false);

        //m_SelView.setVisible(true);

        m_ptSelView.x = 345;
        m_ptSelView.y = 265;

        m_bShowAnswer = true;
        //yield return null;
        return;
    }
    void SetMesWnd(int nMode)
    {
        if (nMode == MES_OPEN && m_bShowProbText == false)
        {
            m_bShowProbText = true;
            //messagePanel.SetActive(true);//m_MesWnd.setVisible(true);
            bShowTxMes = true;
            if (m_nCurX >= 0)
            {
				//No.236, 237  // m_nCurX = -1;
				//No.236, 237  // m_nCurY = -1;
                bShowCursor = false;//cursor.SetActive(false);//m_CursorView.setVisible(false);
            }
			isVisibleCursor = false; //No.236, 237 
        }
        else if (nMode == MES_CLOSE && m_bShowProbText == true)
        {
            //messagePanel.SetActive(false);//m_MesWnd.setVisible(false);
            bShowTxMes = false;
            m_bShowProbText = false;
        }
        else if (nMode == MES_SHOW)
        {
            //messagePanel.SetActive(true);//m_MesWnd.setVisible(true);
            bShowTxMes = true;
            m_bShowProbText = true;
        }
    }
    void setMyTimer(int timerKind, int timerInterval)
    {
        switch (timerKind)
        {
            case TM_AUTOPLAY:
                m_nTIAutoPlay = timerInterval;
                m_nTCAutoPlay = 0;
                m_bTimerAutoPlay = true;
                break;
            case TM_AUTO_ANS:
                m_nTIAutoAns = timerInterval;
                m_nTCAutoAns = 0;
                m_bTimerAutoAns = true;
                break;
        }
    }
    void OnTimer()
    {
        if (m_bTimerEnable == false)
        {
            return;
        }

        if (m_nTimerChangeTurn >= 0)
        {
            m_nTimerChangeTurn++;
            if (m_nTimerChangeTurn > 5)
            {
                m_nTimerChangeTurn = -1;
                changeTurn();
                return;
            }
        }

        if (m_nTimerDelayResult >= 0)
        {
            m_nTimerDelayResult++;
            if (m_nTimerDelayResult > 30)
            {
                m_nTimerDelayResult = -1;
                endDelayResult();
                return;
            }
        }

        if (m_nTCAutoPlay >= 0)
        {
            if (m_nTCAutoPlay == 0)
                OnTimer_AutoPlay();
            if (m_nTCAutoPlay >= 0)
                m_nTCAutoPlay = (m_nTCAutoPlay + 1) % m_nTIAutoPlay;
        }

        if (m_nTCAutoAns >= 0)
        {
            if (m_nTCAutoAns == 0)
                OnTimer_AutoAns();
            if (m_nTCAutoAns >= 0)
                m_nTCAutoAns = (m_nTCAutoAns + 1) % m_nTIAutoAns;
        }

        if (m_nFrame < 0)
        {
            if (m_nAction == 0)
            {
                m_nAlpha = (csCommon.TOGGLE_SPEED + m_nFrame) * 255 / csCommon.TOGGLE_SPEED;
            }
            else
            {
                if (m_nFrame < -3)
                    m_nAlpha = (-m_nFrame) * 255 / csCommon.TOGGLE_SPEED;
                else
                    m_nAlpha = 0;
            }
            //setComponentAlpha();

        }
        else if (m_nFrame == 0)
        {
            if (m_nAction == 0)
            {
                m_bUIEnable = true;
                m_nAlpha = 255;
                //setComponentAlpha();
            }
            else
            {
                isTimer = false;
                
                m_bTimerEnable = false;
                if (m_nAction == 1)
                {
                    //DestroyWindow(frmWndMgr.WND_MENU);
                }
                else if (m_nAction == 2)
                {
                    m_nAction = 0;
                    //DestroyWindow(frmWndMgr.WND_LIST);
                }
            }
        }
        else
        {
            if (m_nFrame > 100000)
                m_nFrame = 1;

            if (m_nTimerLongTouch >= 0)
            {
                m_nTimerLongTouch++;
                if (m_nTimerLongTouch >= 10)
                {
                    m_nTimerLongTouch = 0;
                    if (m_nLongTouchKind == 1)
                    {
                        OnListPrev();
                    }
                    else if (m_nLongTouchKind == 2)
                    {
                        OnListNext();
                    }
                }
            }

            if (m_nAniSel >= 0)
            {
                //if ((m_nAniSel % 2) == 0)
                {
                    m_nShowSelect++;
                    DrawSelectDlg();
                }

                m_nAniSel++;
                if (m_nShowSelect >= 9)
                {
					m_nShowSelect = 9;
                    m_nAniSel = -1;
					m_bKeyEnable = true;
                    m_bUIEnable = true;
                    //StartCoroutine("DrawAnswerDlg", ANSDISP_RESULT);
                    DrawAnswerDlg(ANSDISP_RESULT);
                }
            }

            if (m_nAniResult >= 0)
            {
                m_nAniResult++;
                if (m_nAniResult == 6)
                {
                    m_nAniResult = -1;
                    //StartCoroutine("DrawAnswerDlg", ANSDISP_RESULT);
                    DrawAnswerDlg(ANSDISP_RESULT);
                }
            }
        }

        m_nFrame++;
    }
    void changeTurn()
    {
        if (m_bTimerEnable == false)
        {
            return;
        }

        m_bUIEnable = true;

        if (m_nProbStatus == STATUS_NONE)
        {
            m_nCurStoneColor = 1 - m_nCurStoneColor;
            print("Change turn");
            if (m_nCurStoneColor == ST_WHITE)
            {
                //OnSolveProblem();
                Vector2 pt = new Vector2(0, 0);
                OnOk(pt);
            }
        }
    }
    void endDelayResult()
    {
        if (m_bTimerEnable == false)
        {
            return;
        }

        m_bUIEnable = true;
    }
    void OnTimer_AutoPlay()
    {
        if (m_probType == PROB_NORMAL)
        {
            //Globals.playSE(MySoundManager.se_stone);
            csGlobal.SoundEffect(csGlobal.SOUND_STONE);
            OnForward();
            if (m_nStoneMax == m_nInitSize + m_nSolveStone)
            {
                killMyTimer(TM_AUTOPLAY);
                //				UpdateWindow();
            }
        }
        else if (m_probType == PROB_NONE_ANSWER)
        {
            OnForward();
            int nMaxNum = m_pProbEngine.m_pPInfo[m_nProbNum].m_byStoneSize;
            if (m_byKifuNum == nMaxNum)
            {
                killMyTimer(TM_AUTOPLAY);
                //				UpdateWindow();
            }
        }
    }
    void OnTimer_AutoAns()
    {
        //Globals.playSE(MySoundManager.se_stone);
        csGlobal.SoundEffect(csGlobal.SOUND_STONE);
        OnForward();
        if (m_nStoneMax == m_nInitSize + m_nSolveStone)
        {
            killMyTimer(TM_AUTO_ANS);
        }
    }
    void OnListPrev()
    {
        if (m_nProbNum > 0)
        {
            csGlobal.SoundEffect(csGlobal.SOUND_UP);//csc change
            PrevProblemAndTheme();
            m_nGuideGroup = 1;
            SetTitleText();
            SetGuide();
            SetMesWnd(MES_OPEN);
            CheckInterface();
            return;
        }
        else if (m_nTimerLongTouch >= 0)
        {
            m_nTimerLongTouch = -1;
            m_nLongTouchKind = 0;
        }
        
    }
    void OnListNext()
    {
        if (m_nProbNum < m_nProbSize - 1)
        {
            csGlobal.SoundEffect(csGlobal.SOUND_UP);
            NextProblemAndTheme();
            m_nGuideGroup = 1;
            SetTitleText();
            SetGuide();
            SetMesWnd(MES_OPEN);
            CheckInterface();
            return;
        }
        else if (m_nTimerLongTouch >= 0)
        {
            m_nTimerLongTouch = -1;
            m_nLongTouchKind = 0;
        }
       
    }
    void DrawSelectDlg()
    {
        if (m_bShowAnswer)
            return;

        if (m_probType == PROB_DIGIT)
        {
            m_sSelect = "" + (m_nAnsSelCursor + 1);
        }
        else if (m_probType == PROB_YES_NO)
        {
            if (m_nAnsSelCursor == 1)
                m_sSelect = "×";
            else
                m_sSelect = "○";
        }
        else if (m_probType == PROB_SPEC_TYPE)
        {
            m_sSelect = m_pProbEngine.m_pPInfo[m_nProbNum].m_szStoneTypeName[m_nAnsSelCursor];
            if (csGlobal.m_pyon == 0 && csGlobal.m_kwon == 5 && csGlobal.m_jang == 4 && csCommon.instance.m_nCurProb == 118)
                m_sSelect = "6";
        }
        else
        {
            isSetSel = false;
            //m_SelView.setVisible(false);
            //m_btnSelUp.setVisible(false);
            //m_btnSelDown.setVisible(false);
            return;
        }

        if (m_bShowProbText)
        {
            isSetSel = false;
            //m_SelView.setVisible(false);
            //m_btnSelUp.setVisible(false);
            //m_btnSelDown.setVisible(false);
            return;
        }

        isSetSel = true;
        //m_SelView.setVisible(true);
        //m_btnSelUp.setVisible(true);
        //m_btnSelDown.setVisible(true);

        m_ptSelView.x = 639;
        m_ptSelView.y = 386;
    }
    void OnSolveProblem()
    {
        //Problem_Set();
        m_bShowProbText = false;
        csGlobal.SoundEffect(csGlobal.SOUND_SET);
        SetSelectWnd();
        SetMesWnd(MES_CLOSE);

        if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
        {
            isSetSel = true;
            //m_btnSetSel.setVisible(true);
        }
        else
        {
			//No.236, 237 // m_nCurX = 0;
			//No.236, 237 // m_nCurY = 0;
            //if (m_nBoardSize == 13)
            txCursor = Resources.Load<Texture>("PNG/TR-1/TR1_boardcursor");
            //else
            //m_CursorView = Resources.Load<Sprite>("Images/exp_prob/PR1_cursor19");
            m_ptCursor = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, m_nCurX, m_nCurY);
            //m_ptCursor.y = -m_ptCursor.y;
            bShowCursor = true;//cursor.SetActive(true);////m_CursorView.setVisible(true);
			isVisibleCursor = true; //No.236, 237 
        }
        CheckInterface();

    }
    void OnOk(Vector2 pt)
    {
        if (!m_bShowProbText)
        {
            if (m_nProbSolve > SOLVE_PLAYING)
            {
                m_nProbStatus = STATUS_SOLVED;

                if (m_nGuideGroup == 3)
                {
                    if (m_nProbNum < m_nProbSize - 1)
                    {
                        csGlobal.SoundEffect(csGlobal.SOUND_SET);
                        NextProblemAndTheme();
                        m_nGuideGroup = 1;
                        SetTitleText();
                        SetGuide();
                        SetMesWnd(MES_OPEN);
                    }

                    else
                    {
                        /*
                        m_nAction = 1;
                        m_nFrame = -csCommon.TOGGLE_SPEED;
                        m_bUIEnable = false;
                        //Globals.playSE(MySoundManager.se_set);
                        csGlobal.SoundEffect(csGlobal.SOUND_SET);
                         */
                    }
                }
            }
            else
            {
                if (m_nProbStatus != STATUS_VIEW_ANSWER)
                {
                    if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
                    {
                        ProbKey_AnswerSelect(pt);
                        OnSetSel();
                    }
                    else
                    {
                        ProbKey_BoardSelect(pt);
                    }
                }
            }
        }

        CheckInterface();
    }
    bool ProbKey_AnswerSelect(Vector2 pt)
    {
        return false;
    }
    bool ProbKey_BoardSelect(Vector2 pt)
    {
        if (m_nCurStoneColor != ST_WHITE && getCursorPos(pt) == false)
            return false;

        switch (m_probType)
        {
            case PROB_SPEC_EMPTY:
                //Globals.playSE(MySoundManager.se_set);
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                Problem_PutStone(m_nXPosCursor, m_nYPosCursor, ST_EMPTY_POS, m_nStoneMax);
                m_nProbSolve = Engine_IsCorrect_SPEC_EMPTY();
                break;
            case PROB_SPEC_STONE:
                //Globals.playSE(MySoundManager.se_set);
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                Problem_PutStone(m_nXPosCursor, m_nYPosCursor, ST_STONE_POS, m_nStoneMax);
                m_nProbSolve = Engine_IsCorrect_SPEC_STONE();
                break;
            case PROB_A_I_U:
                {
                    m_byAns_AIU = Engine_GetStone(m_nXPosCursor, m_nYPosCursor);
                    if (m_byAns_AIU == ST_JPN_CHAR_A || m_byAns_AIU == ST_JPN_CHAR_I || m_byAns_AIU == ST_JPN_CHAR_U)
                    {
                        //Globals.playSE(MySoundManager.se_set);
                        csGlobal.SoundEffect(csGlobal.SOUND_SET);
                        Problem_PutStone(m_nXPosCursor, m_nYPosCursor, ST_SPEC_ELLIPSE, m_nStoneMax);
                        //					UpdateWindow();
                        //Sleep( 500 );			

                        m_nProbSolve = Engine_IsCorrect_AIU();
                    }
                }
                break;
            case PROB_NORMAL:
                {
                    STONE_POS[] stoneTemp = new STONE_POS[1];
                    stoneTemp[0] = new STONE_POS();
                    if (m_nCurStoneColor == ST_BLACK)
                    {
                        if (Engine_GetStone(m_nXPosCursor, m_nYPosCursor) != ST_NONE)
                            break;

                        m_nProbSolve = SOLVE_PLAYING;
                        //Globals.playSE(MySoundManager.se_stone);
                        csGlobal.SoundEffect(csGlobal.SOUND_STONE);
                        Problem_PutStone(m_nXPosCursor, m_nYPosCursor, m_nCurStoneColor, m_nStoneMax);
                        //					UpdateWindow();
                        m_nProbSolve = Engine_IsCorrect_Normal();
                        
                        OnChangeTurn();
                        break;
                    }
                    else if (m_nCurStoneColor == ST_WHITE)
                    {
                        if (m_nProbSolve == SOLVE_PLAYING)
                        {
                            if (Engine_Put_NormalProbStone(stoneTemp))
                            {
                                //Globals.playSE(MySoundManager.se_stone);
                                csGlobal.SoundEffect(csGlobal.SOUND_STONE);
                                Problem_PutStone(stoneTemp[0].m_byXPos, stoneTemp[0].m_byYPos, m_nCurStoneColor, m_nStoneMax);
                                //							UpdateWindow();
                                if (m_nSolveStone == m_stNormInfo.m_byAnswerSize[m_stNormInfo.m_byUseTree])
                                    m_nProbSolve = Engine_IsCorrect_Normal();

								changeTurn();// OnChangeTurn(); // No.238
                            }
                        }
                    }
                }
                break;
            default:
                break;
        }

        if (m_nProbSolve > SOLVE_PLAYING)
        {            
            m_nProbStatus = STATUS_SOLVED;
            m_nAniResult = 0;//[self DrawAnswerDlg:ANSDISP_RESULT];
            //DrawAnswerDlg(ANSDISP_RESULT);
        }

        return true;
    }
    byte Engine_GetStone(int nXPos, int nYPos)
    {
        byte stone = ST_NONE;
        int i;

        for (i = 0; i < m_nStoneMax; i++)
        {
            if ((m_stones[i].m_byXPos == (byte)nXPos) && (m_stones[i].m_byYPos == (byte)nYPos))
                break;
        }
        if (i < m_nStoneMax)
            stone = m_stones[i].m_byType;
        else
            stone = ST_NONE;

        return stone;
    }
    void OnChangeTurn()
    {
        m_bUIEnable = false;
        m_nTimerChangeTurn = 0;
    }
    bool getCursorPos(Vector2 pt)
    {
        //float width, heigth;
        //width = m_BoardPanel.GetComponent<RectTransform>().rect.width;
        //heigth = m_BoardPanel.GetComponent<RectTransform>().rect.height;
        //pt *= 648 / width;
        switch (m_nBoardSize)
        {
            case 19:
                {
                    //if (pt.x < 15 || pt.x > 622 || pt.y < 15 || pt.y > 622)
                    //    return false;
                    m_nXPosCursor = (int)(pt.x - 15) / 32;
                    m_nYPosCursor = (int)(pt.y - 15) / 32;
                }
                break;
            case 13:
                {
                    //if (pt.x < 7 || pt.x > 630 || pt.y < 7 || pt.y > 630)
                    //    return false;
                    m_nXPosCursor = (int)(pt.x) / 41;
                    m_nYPosCursor = (int)(pt.y) / 41;
                }
                break;
            case 9:
                {
                    if (pt.x < 4 || pt.x > 633 || pt.y < 4 || pt.y > 633)
                        return false;
                    m_nXPosCursor = (int)(pt.x - 4) / 70;
                    m_nYPosCursor = (int)(pt.y - 4) / 70;
                }
                break;
            case 6:
                {
                    if (pt.x < 5 || pt.x > 634 || pt.y < 5 || pt.y > 634)
                        return false;
                    m_nXPosCursor = (int)(pt.x - 5) / 105;
                    m_nYPosCursor = (int)(pt.y - 5) / 105;
                }
                break;
        }

        return true;
    }
    void Problem_PutStone(int nXPos, int nYPos, int stType, int nCurStoneNum)
    {
        STONE_POS stTemp = new STONE_POS();

        if (m_probType == PROB_SPEC_EMPTY || m_probType == PROB_NORMAL || m_probType == PROB_SPEC_STONE)
        {
            stTemp.m_byNum = 0;
            stTemp.m_byType = (byte)stType;
            stTemp.m_byXPos = (byte)nXPos;
            stTemp.m_byYPos = (byte)nYPos;

            if (m_probType == PROB_SPEC_EMPTY || m_probType == PROB_SPEC_STONE)
            {
                if (Engine_IsIncludeStone(stTemp, m_SolveStone, 0, (byte)m_nSolveStone) >= 0)
                    return;
            }
            m_SolveStone[m_nSolveStone].m_byType = (byte)stType;
            m_SolveStone[m_nSolveStone].m_byXPos = (byte)nXPos;
            m_SolveStone[m_nSolveStone].m_byYPos = (byte)nYPos;
            m_SolveStone[m_nSolveStone].m_byNum = (byte)(m_nSolveStone + 1);
            m_nSolveStone++;
        }

        m_stones[nCurStoneNum].m_byType = (byte)stType;
        m_stones[nCurStoneNum].m_byXPos = (byte)nXPos;
        m_stones[nCurStoneNum].m_byYPos = (byte)nYPos;
        m_stones[nCurStoneNum].m_byNum = (byte)(m_nSolveStone + m_nBaseStoneNum);

        m_nStoneMax++;
        m_nCurNum++;

        if (m_probType == PROB_NORMAL)
        {
            Engine_SetBoard(m_nStoneMax);
            Engine_FindDeadStones(nXPos, nYPos, stType);
            Engine_SetStone(m_nStoneMax);
        }

    }
    int Engine_IsCorrect_SPEC_EMPTY()
    {
        int i;
        int nRet = SOLVE_PLAYING;
        bool bEqual = false;
        int nStoneNum = -1;


        if (m_probType != PROB_SPEC_EMPTY)
            return nRet;

        for (i = 0; i < m_nSolveStone; i++)
        {
            bEqual = false;
            if (m_SolveStone[i].m_byNum == 0xFF)
                continue;

            nStoneNum = Engine_IsIncludeStone(m_SolveStone[i],
                    m_pProbEngine.m_pPInfo[m_nProbNum].m_stonesAndAnswer,
                    m_pProbEngine.m_pPInfo[m_nProbNum].m_byStoneSize + 1,
                    m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer);

            if (nStoneNum >= 0)
            {
                bEqual = true;
                m_bySPEC_Stone_Ans[nStoneNum] = 1;
            }
            if (!bEqual)
                break;
        }

        if (!bEqual)
        {
            //Globals.playSE(MySoundManager.se_no);
            //csGlobal.SoundEffect(csGlobal.SOUND_NO);
            nRet = SOLVE_FAILED;
        }
        else if (i >= m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer)
        {
            //Globals.playSE(MySoundManager.se_ok);
            //csGlobal.SoundEffect(csGlobal.SOUND_OK);
            nRet = SOLVE_SUCCESS;
        }

        m_bModified = true;
        return nRet;
    }
    int Engine_IsCorrect_SPEC_STONE()
    {
        int i, nRet = SOLVE_PLAYING, nStoneNum = -1;
        bool bEqual = false;


        if (m_probType != PROB_SPEC_STONE)
            return nRet;

        for (i = 0; i < m_nSolveStone; i++)
        {
            bEqual = false;
            if (m_SolveStone[i].m_byNum == 0xFF)
                continue;

            nStoneNum = Engine_IsIncludeStone(m_SolveStone[i],
                         m_pProbEngine.m_pPInfo[m_nProbNum].m_stonesAndAnswer,
                         m_pProbEngine.m_pPInfo[m_nProbNum].m_byStoneSize + 1,
                         m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer);

            if (nStoneNum >= 0)
            {
                bEqual = true;
                m_bySPEC_Stone_Ans[nStoneNum] = 1;
            }
            if (!bEqual)
                break;
        }

        if (!bEqual)
        {
            //Globals.playSE(MySoundManager.se_no);
            //csGlobal.SoundEffect(csGlobal.SOUND_NO);
            nRet = SOLVE_FAILED;
        }
        else if (i >= m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer)
        {
            //Globals.playSE(MySoundManager.se_ok);
            //csGlobal.SoundEffect(csGlobal.SOUND_OK);
            nRet = SOLVE_SUCCESS;
        }

        m_bModified = true;
        return nRet;
    }
    int Engine_IsCorrect_AIU()
    {
        int nRet = SOLVE_PLAYING;

        if (m_probType != PROB_A_I_U)
            return nRet;

        if ((int)m_byAns_AIU == -1)
            return nRet;

        if (m_byAns_AIU == m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer)
        {
            //Globals.playSE(MySoundManager.se_ok);
            //csGlobal.SoundEffect(csGlobal.SOUND_OK);
            nRet = SOLVE_SUCCESS;
        }
        else
        {
            //Globals.playSE(MySoundManager.se_no);
            //csGlobal.SoundEffect(csGlobal.SOUND_NO);
            nRet = SOLVE_FAILED;
        }

        m_bModified = true;
        return nRet;
    }
    int Engine_IsCorrect_Normal()
    {
        int nRet = SOLVE_PLAYING;

        if (m_probType != PROB_NORMAL)
            return nRet;
        nRet = Engine_Solve_ManyAnswer();

        m_bModified = true;
        return nRet;
    }
    bool Engine_Put_NormalProbStone(STONE_POS[] pStone)
    {
        byte byUseTree;

        //		if ( !pStone )
        //			return false;

        byUseTree = m_stNormInfo.m_byUseTree;
        if (byUseTree == 0xFF)
            return false;

        pStone[0].copyof(m_stNormInfo.m_stoneAns[byUseTree, m_nSolveStone]);

        return true;
    }
    int Engine_IsIncludeStone(STONE_POS pStone, STONE_POS[] pStoneAry, int nArrayPoint, byte nStoneSize)
    {
        int i;
        bool bEqual = false;

        //		if ( !pStone || !pStoneAry || !nStoneSize )
        //			return -1;

        for (i = 0; i < nStoneSize; i++)
        {
            if (pStone.m_byXPos == pStoneAry[nArrayPoint + i].m_byXPos &&
                pStone.m_byYPos == pStoneAry[nArrayPoint + i].m_byYPos &&
                pStone.m_byType == pStoneAry[nArrayPoint + i].m_byType)
            {
                bEqual = true;
                break;
            }
        }

        if (bEqual)
            return i;
        else
            return -1;
    }
    bool Engine_SetBoard(int nStoneSize)
    {
        int nXPos, nYPos, i;
        byte byType;

        if (nStoneSize <= 0)
            return false;

        for (i = 0; i < nStoneSize; i++)
        {
            nXPos = m_stones[i].m_byXPos;
            nYPos = m_stones[i].m_byYPos;

            byType = m_stones[i].m_byType;
            if (byType >= (byte)ST_JPN_CHAR_A || byType == (byte)ST_NONE)
                continue;
            else
                byType++;

            m_pProbEngine.m_byBoard[nYPos, nXPos] = (byte)(2 - (byType % 2));
        }
        return true;
    }
    void Engine_FindDeadStones(int x, int y, int nColor)
    {
        byte byType;
        int nTemp;

        byType = (byte)nColor;
        if (byType >= (byte)ST_JPN_CHAR_A || byType == (byte)ST_NONE)
            return;
        byType++;

        nColor = 2 - (byType % 2);

        nColor = 3 - nColor;

        nTemp = m_pProbEngine.m_nBoardSize;
        m_pProbEngine.m_nBoardSize = 19;

        if ((y > 0) && (m_pProbEngine.m_byBoard[y - 1, x] == nColor))
            Engine_TestStoneB(x, y - 1);
        if ((x > 0) && (m_pProbEngine.m_byBoard[y, x - 1] == nColor))
            Engine_TestStoneB(x - 1, y);
        if ((y < m_pProbEngine.m_nBoardSize - 1) && (m_pProbEngine.m_byBoard[y + 1, x] == nColor))
            Engine_TestStoneB(x, y + 1);
        if ((x < m_pProbEngine.m_nBoardSize - 1) && (m_pProbEngine.m_byBoard[y, x + 1] == nColor))
            Engine_TestStoneB(x + 1, y);

        m_pProbEngine.m_nBoardSize = nTemp;
    }
    bool Engine_SetStone(int nStoneSize)
    {
        int x, y, i;

        if (nStoneSize <= 0)
            return false;

        for (i = 0; i < nStoneSize; i++)
        {
            x = m_stones[i].m_byXPos;
            if (x < 0 || x == 255)
                continue;
            y = m_stones[i].m_byYPos;
            if (y < 0 || y == 255)
                continue;

            if (m_pProbEngine.m_byBoard[y, x] == 0)
            {
                m_stones[i].m_byType = (byte)ST_NONE;
                m_stones[i].m_byNum = (byte)ST_NONE;
                m_stones[i].m_byXPos = (byte)ST_NONE;
                m_stones[i].m_byYPos = (byte)ST_NONE;
            }
        }
        return true;
    }
    int Engine_Solve_ManyAnswer()
    {
        int nRet = SOLVE_PLAYING;
        int i, j, nPlaceStone;
        bool bEqual = false;

        nPlaceStone = m_nSolveStone;

        for (i = 0; i < m_stNormInfo.m_byTreeNum; i++)
        {
            for (j = 0; j < nPlaceStone; j++)
            {
                bEqual = m_SolveStone[j].IsEqual_main(m_stNormInfo.m_stoneAns[i, j]);
                if (bEqual == false)
                    break;
            }
            if (bEqual)
            {
                m_stNormInfo.m_byUseTree = (byte)i;
                break;
            }
        }

        if (bEqual)
        {
            if (nPlaceStone >= m_stNormInfo.m_byAnswerSize[i])
            {
                nRet = SOLVE_SUCCESS;
            }
            else
                nRet = SOLVE_PLAYING;
        }
        else
        {
            nRet = SOLVE_FAILED;
        }

        return nRet;
    }
    void Engine_TestStoneB(int x, int y) {
		byte[,]	byTemp = new byte [19, 19];
		int	nTemp, x1, y1;
		byte nColor = m_pProbEngine.m_byBoard[y, x];
		
		for (y1 = 0; y1 < 19; y1 ++) {
			for (x1 = 0; x1 < 19; x1 ++)
				byTemp[y1, x1] = 0;
		}
		byTemp[y, x] = 1;
		
		do
		{
			nTemp = 0;
			for(y1 = 0; y1 < m_pProbEngine.m_nBoardSize; y1 ++)
				for(x1 = 0; x1 < m_pProbEngine.m_nBoardSize; x1 ++)
				{
					if(byTemp[y1, x1] != 0 || (m_pProbEngine.m_byBoard[y1, x1] != nColor))
						continue;
					if(((x1 > 0) && (byTemp[y1, x1 - 1] != 0))
					   || ((y1 > 0) && (byTemp[y1 - 1, x1] != 0))
					   || ((x1 < m_pProbEngine.m_nBoardSize - 1) && (byTemp[y1, x1 + 1] != 0))
					   || ((y1 < m_pProbEngine.m_nBoardSize - 1) && (byTemp[y1 + 1, x1] != 0)))
					{
						byTemp[y1, x1] = 1;
						nTemp ++;
					}
				}
		} while(nTemp != 0);
		
		nTemp = 0;
		for(y1 = 0; y1 < m_pProbEngine.m_nBoardSize; y1 ++)
		{
			for(x1 = 0; x1 < m_pProbEngine.m_nBoardSize; x1 ++)
			{
				if(m_pProbEngine.m_byBoard[y1, x1] != 0)
					continue;
				if(((x1 > 0) && (byTemp[y1, x1 - 1] != 0))
				   || ((y1 > 0) && (byTemp[y1 - 1, x1] != 0))
				   || ((x1 < m_pProbEngine.m_nBoardSize - 1) && (byTemp[y1, x1 + 1] != 0))
				   || ((y1 < m_pProbEngine.m_nBoardSize - 1) && (byTemp[y1 + 1, x1] != 0)))
					break;
			}
			if(x1 < m_pProbEngine.m_nBoardSize)
				break;
		}
		if(y1 < m_pProbEngine.m_nBoardSize)
			return;
		
		for(y1 = 0; y1 < m_pProbEngine.m_nBoardSize; y1 ++)
		{
			for(x1 = 0; x1 < m_pProbEngine.m_nBoardSize; x1 ++)
			{
				if(byTemp[y1, x1] == 0)
					continue;
				m_pProbEngine.m_byBoard[y1, x1] = 0;
			}
		}
	}
    void OnForward()
    {
        if (m_probType == PROB_NORMAL)
        {
            if (m_nStoneMax == m_nInitSize + m_nSolveStone)
                return;
            m_nCurNum++;
            GotoNum(m_nCurNum);
        }
        else if (m_probType == PROB_NONE_ANSWER)
        {
            int nMaxNum = m_pProbEngine.m_pPInfo[m_nProbNum].m_byStoneSize;

            if (m_byKifuNum == nMaxNum)
                return;

            m_bModified = true;
            m_byKifuNum++;
        }
    }
    void killMyTimer(int timerKind)
    {
        switch (timerKind)
        {
            case TM_AUTOPLAY:
                m_bTimerAutoPlay = false;
                m_nTCAutoPlay = -1;
                break;
            case TM_AUTO_ANS:
                m_bTimerAutoAns = false;
                m_nTCAutoAns = -1;
                break;
        }
    }
    void PrevProblemAndTheme()
    {
        if (csCommon.instance.m_nCurProb == 0)
        {
            //PlaySE(ID_SE_NO);
            return;
        }

        if (m_bTimerAutoAns)
        { }// KillTimer(TM_AUTO_ANS);

        //Globals.playSE(MySoundManager.se_set);
        //csGlobal.SoundEffect(csGlobal.SOUND_SET);
        csCommon.instance.m_nCurProb--;
        Problem_Set();
    }
    void NextProblemAndTheme()
    {
        if (csCommon.instance.m_nCurProb >= (m_nCurProbSize - 1))
        {
            //PlaySE(ID_SE_NO);
            return;
        }

        if (m_bTimerAutoAns)
        { }// KillTimer(TM_AUTO_ANS);

        //Globals.playSE(MySoundManager.se_set);
        //csGlobal.SoundEffect(csGlobal.SOUND_UP);
        csCommon.instance.m_nCurProb++;
        Problem_Set();
    }
    void SetSelectWnd()
    {
        if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
        {
            m_nShowSelect = 1;
        }
        else
        {
            m_nShowSelect = 0;
        }
    }
    void GotoNum(int nNum)
    {
        int i, j;
        m_nStoneMax = m_nInitSize;
        for (i = 0; i < MAX_STONE_SIZE; i++)
            m_stones[i].Init();

        for (i = 0; i < 19; i++)
        {
            for (j = 0; j < 19; j++)
                m_pProbEngine.m_byBoard[i, j] = 0;
        }

        for (i = 0; i < m_nInitSize; i++)
            m_stones[i].copyof(m_pProbEngine.m_pPInfo[m_nProbNum].m_stonesAndAnswer[i]);

        //stone information 
        if (nNum == 0)
        {
            //			UpdateWindow();
            return;
        }

        m_nStoneMax = m_nInitSize + nNum;
        int nSolv = 0;
        for (i = m_nInitSize; i < m_nStoneMax; i++)
        {
            m_stones[i].m_byType = m_SolveStone[nSolv].m_byType;
            m_stones[i].m_byXPos = m_SolveStone[nSolv].m_byXPos;
            m_stones[i].m_byYPos = m_SolveStone[nSolv].m_byYPos;
            m_stones[i].m_byNum = m_SolveStone[nSolv].m_byNum;
            nSolv++;

            Engine_SetBoard(i + 1);
            Engine_FindDeadStones(m_stones[i].m_byXPos, m_stones[i].m_byYPos, m_stones[i].m_byType);
            Engine_SetStone(i + 1);
        }
    }

    void drawBackGround()
    {
        int i;
        m_nMarkCount = 0;

        //m_BGView.draw(0, 0);
        if (m_nAlpha <= 0)
        {
            //drawRectStr(230, 270, 500, 100, 0xFFFFFFFF, 48, ANCHOR_CENTER | ANCHOR_MIDDLE, "Loading...");
            // return;
        }
        GUI.depth = 2;
        // csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground);
        MyDrawTexture(0, 0, txBoard);

        DrawStone();

        for (i = 0; i < m_nMarkCount; i++)
        {
            MyDrawTexture(m_ptMark[i].x - txMark[i].width / 2 / 2, m_ptMark[i].y - txMark[i].height / 2 / 2, txMark[i]);//csc scale
        }

        ////csc add test
        //for (i = 0; i < 19; i++)
        //{
        //    Vector2 pt = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, i, 2);
        //    MyDrawTexture(pt.x - txMark[0].width / 2 / 2, pt.y - txMark[0].height / 2 / 2, txMark[0]);//csc scale
        //}



        if (m_nCurX >= 0)
        {
            if (isVisibleCursor == true)
            {
                if (bShowCursor == true)
                {
                 
                    if (m_nBoardSize == 19)//그리기는 6으로 , 마으수는 8로한다.
                        MyDrawTexture_2(m_ptCursor.x - txCursor.width / 6, m_ptCursor.y - txCursor.height / 6, txCursor);//csc scale
                    else
                        MyDrawTexture(m_ptCursor.x - txCursor.width / 2 / 2, m_ptCursor.y - txCursor.height / 2 / 2, txCursor);//csc scale
                }
            }
        }

        if (csCommon.instance.m_byProblem[csGlobal.m_pyon].data[csGlobal.m_kwon, csGlobal.m_jang, csCommon.instance.m_nCurProb + 1] > 0) 
        {
            
            MyDrawTexture(603, 184, txHistory);
            //m_HistoryView.draw(655, 331);
        }

        if (m_bShowProbText == true)
        {
            //m_MesWnd.draw(0, 457);
            MyDrawTexture(0, 360 - 3, txMesWnd);
            int nTxtID = (int)m_pProbEngine.m_pPInfo[m_nProbNum].m_byTextID;
            //drawRectStr(24, 463, 560, 164, color, 30, ANCHOR_LEFT | ANCHOR_TOP, g_szTextProb[]);
            //csGlobal.DrawTextByFont(70, 374, 450, 300, 25, 0, g_szTextProb[nTxtID]);
            if (csGlobal.m_pyon == 2)
                csGlobal.DrawTextInTxtWindow(1, g_szTextProb3[nTxtID]);
            else if (csGlobal.m_pyon == 0)
                csGlobal.DrawTextInTxtWindow(1, g_szTextProb1[nTxtID]);
            else
                csGlobal.DrawTextInTxtWindow(1, g_szTextProb2[nTxtID]);
            //message.GetComponent<Text>().text = g_szTextProb[nTxtID];
        }
        if (csGlobal.isWaitingProb2Li || csGlobal.isWaitingReturnLi2Prob)
            GUI.color = Color.white;
        MyDrawTexture(648, 175, txChara);//632
        //chara.GetComponent<Image>().sprite = m_CharaView;
        //m_CharaView.draw(677, 236);

        if (m_nShowAnimate != 0)
        {
            //result.SetActive(true);
            //result.GetComponent<Image>().sprite = m_ResultView;//m_ResultView.draw(86, 86); 
            if (bShowTxRes == true)
                MyDrawTexture(43, 42, txResult);
        }
        else
        {
            //result.SetActive(false);
        }

        DrawSelectDlg();

        if (isSetSel == true)
        {
            // Draw individual choice buttons instead of toggle buttons
            if (m_probType == PROB_YES_NO)
            {
                // Draw 2 choice buttons for Yes/No (text will be drawn at the end of method)
                float btnX = 443f;
                float btnY1 = 374f;
                float btnY2 = 450f;
                
                // Use normal button texture size as reference to ensure consistent sizing
                Texture refTexture = txChoiceBtn1 != null ? txChoiceBtn1 : txChoiceBtn1Focus;
                float btnWidth = refTexture != null ? refTexture.width : 200f;
                float btnHeight = refTexture != null ? refTexture.height : 60f;
                
                // Draw all button textures with consistent size
                // Draw button 1 (Yes/○) - upper button (index 0)
                // Only show focus texture when keyboard selected (not on hover) - clicks update m_nAnsSelCursor which shows focus
                if (m_nAnsSelCursor == 0)
                    DrawTextureFixedSize(btnX, btnY1, txChoiceBtn1Focus, btnWidth, btnHeight);
                else
                    MyDrawTexture(btnX, btnY1, txChoiceBtn1);
                
                // Draw button 2 (No/×) - lower button (index 1)
                refTexture = txChoiceBtn2 != null ? txChoiceBtn2 : txChoiceBtn2Focus;
                btnWidth = refTexture != null ? refTexture.width : 200f;
                btnHeight = refTexture != null ? refTexture.height : 60f;
                // Only show focus texture when keyboard selected (not on hover) - clicks update m_nAnsSelCursor which shows focus
                if (m_nAnsSelCursor == 1)
                    DrawTextureFixedSize(btnX, btnY2, txChoiceBtn2Focus, btnWidth, btnHeight);
                else
                    MyDrawTexture(btnX, btnY2, txChoiceBtn2);
                
                // Text will be drawn at the end of drawBackGround() method to ensure it's on top
            }
            else if (m_probType == PROB_SPEC_TYPE)
            {
                // Draw all 3 choice buttons for stone type (text will be drawn at the end of method)
                float btnX = 443f;
                float btnY1 = 318f;
                float btnY2 = 387f;
                float btnY3 = 456f;
                
                // Use normal button texture size as reference to ensure consistent sizing
                Texture refTexture = txChoiceBtn1 != null ? txChoiceBtn1 : txChoiceBtn1Focus;
                float btnWidth = refTexture != null ? refTexture.width : 200f;
                float btnHeight = refTexture != null ? refTexture.height : 60f;
                
                // Draw all button textures with consistent size
                // Draw button 1 - upper button (index 0)
                // Only show focus texture when keyboard selected (not on hover) - clicks update m_nAnsSelCursor which shows focus
                if (m_nAnsSelCursor == 0)
                    DrawTextureFixedSize(btnX, btnY1, txChoiceBtn1Focus, btnWidth, btnHeight);
                else
                    MyDrawTexture(btnX, btnY1, txChoiceBtn1);
                
                // Draw button 2 - middle button (index 1)
                refTexture = txChoiceBtn2 != null ? txChoiceBtn2 : txChoiceBtn2Focus;
                btnWidth = refTexture != null ? refTexture.width : 200f;
                btnHeight = refTexture != null ? refTexture.height : 60f;
                // Only show focus texture when keyboard selected (not on hover) - clicks update m_nAnsSelCursor which shows focus
                if (m_nAnsSelCursor == 1)
                    DrawTextureFixedSize(btnX, btnY2, txChoiceBtn2Focus, btnWidth, btnHeight);
                else
                    MyDrawTexture(btnX, btnY2, txChoiceBtn2);
                
                // Draw button 3 - lower button (index 2)
                refTexture = txChoiceBtn3 != null ? txChoiceBtn3 : txChoiceBtn3Focus;
                btnWidth = refTexture != null ? refTexture.width : 200f;
                btnHeight = refTexture != null ? refTexture.height : 60f;
                // Only show focus texture when keyboard selected (not on hover) - clicks update m_nAnsSelCursor which shows focus
                if (m_nAnsSelCursor == 2)
                    DrawTextureFixedSize(btnX, btnY3, txChoiceBtn3Focus, btnWidth, btnHeight);
                else
                    MyDrawTexture(btnX, btnY3, txChoiceBtn3);
                
                // Text will be drawn at the end of drawBackGround() method to ensure it's on top - all 3 answers
            }
            else
            {
                // For PROB_DIGIT, keep the old toggle system
                MyDrawTexture(m_ptSelView.x, m_ptSelView.y, txSel);
                MyDrawTexture(443, 384/*388*/, txScrollUp);
                MyDrawTexture(443, 450/*446*/, txScrollDown);
            }
        }
        

        int color = 0xFFFFFF | (m_nAlpha << 24);

        // Don't show old center text display for YES_NO and SPEC_TYPE (answers are on buttons now)
        if ((m_nShowSelect % 2) != 0 || m_bShowAnswer == true)
        {
            if (m_bShowProbText == false)
            {
                // Only show center text for PROB_DIGIT, not for YES_NO or SPEC_TYPE
                if (m_probType != PROB_YES_NO && m_probType != PROB_SPEC_TYPE)
                {
                    if (m_probType == PROB_SPEC_TYPE)
                    {
                        //drawRectStr((int)m_ptSelView.x, (int)m_ptSelView.y, 210, 70, color, 24, ANCHOR_CENTER | ANCHOR_MIDDLE, m_sSelect);
                        if (m_ptSelView.x == 345 && m_ptSelView.y == 265)
                        {
                            MyDrawTexture(345, 265, txSel);
                            MyDrawTexture(302, 242, txAnswer);
                        }
                        csGlobal.DrawTextByFont(m_ptSelView.x - 200, m_ptSelView.y, txSel.width / 2, txSel.height / 2, 24, csGlobal.Text_MiddleCenter, m_sSelect);
                    }
                    else
                    {
                        //drawRectStr((int)m_ptSelView.x, (int)m_ptSelView.y, 210, 70, color, 36, ANCHOR_CENTER | ANCHOR_MIDDLE, m_sSelect);
                        if (m_ptSelView.x == 345 && m_ptSelView.y == 265)
                        {
                            MyDrawTexture(345, 265, txSel);
                            MyDrawTexture(302, 242, txAnswer);
                        }
                        csGlobal.DrawTextByFont(m_ptSelView.x - 200 , m_ptSelView.y, txSel.width / 2, txSel.height / 2, 36, csGlobal.Text_MiddleCenter, m_sSelect);

                    }
                }
            }
        }

        csGlobal.DrawTextByFont(562, 7, 300, 50, 25, 0, m_sTitle[0]);
        csGlobal.DrawTextByFont(587, 34, 300, 30, 25, 0, m_sTitle[1]);
        csGlobal.DrawTextByFont(587, 60, 300, 30, 25, 0, m_sTitle[2]);
        csGlobal.DrawTextByFont(654, 91, 190, 40, 25, 0, m_sProblem);
        if (m_arCaption.Length >= 1)
            csGlobal.DrawTextByFont(610, 124, 500, 60, 25, 0, m_arCaption[0]);
        if (m_arCaption.Length >= 2)
            csGlobal.DrawTextByFont(610, 151, 500, 60, 25, 0, m_arCaption[1]);

        // Draw next/return arrows with hover and click support
        if (csCommon.instance.m_nCurProb == csCommon.instance.m_nCurProbSize - 1)
            MyDrawTexture(849, 89, txNextArrowState[2]);
        else if (isNextArrowClicked)
            MyDrawTexture(849, 89, txNextArrow); // Normal texture when clicked
        else if (isNextArrowHovered)
            MyDrawTexture(849, 89, txNextArrowState[1]); // Use hover state if available
        else
            MyDrawTexture(849, 89, txNextArrow);

        if (csCommon.instance.m_nCurProb == 0)
            MyDrawTexture(602, 89, txReturnArrowState[2]);
        else if (isReturnArrowClicked)
            MyDrawTexture(602, 89, txReturnArrow); // Normal texture when clicked
        else if (isReturnArrowHovered)
            MyDrawTexture(602, 89, txReturnArrowState[1]); // Use hover state if available
        else
            MyDrawTexture(602, 89, txReturnArrow);

        // if (csSaveData.instance.IsVisibleListWnd ())
        //	csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground_Black);

        //csc add - Menu button with hover and click support
        // When clicked, show normal texture; when hovered (not clicked), show focus texture
        if (isMenuBtnClicked)
            MyDrawTexture(889, 13, txBtnMenu); // Normal texture when clicked
        else if (isMenuBtnHovered)
            MyDrawTexture(889, 13, txBtnMenuFocus); // Focus texture when hovered
        else
            MyDrawTexture(889, 13, txBtnMenu); // Normal texture otherwise

        // Undo button with hover and click support
        if (csGlobal.nStatus == csGlobal.TR1_SolveProb 
            || csGlobal.nStatus == csGlobal.TR1_Incorrect
            || csGlobal.nStatus == csGlobal.TR1_Correct
            || csGlobal.nStatus == csGlobal.ClearLastProb)
        {
            if (isUndoBtnClicked)
                MyDrawTexture(811, 492, txMainBtn); // Normal texture when clicked
            else if (isUndoBtnHovered)
                MyDrawTexture(811, 492, txMainBtnFocus); // Focus texture when hovered
            else
                MyDrawTexture(811, 492, txMainBtn); // Normal texture otherwise
            MyDrawTexture(811, 492, txBtnUndo);
        }
        // Answer button with hover and click support
        if (csGlobal.nStatus == csGlobal.TR1_Incorrect)
        {
            if (isAnswerBtnClicked)
                MyDrawTexture(674, 492, txMainBtn); // Normal texture when clicked
            else if (isAnswerBtnHovered)
                MyDrawTexture(674, 492, txMainBtnFocus); // Focus texture when hovered
            else
                MyDrawTexture(674, 492, txMainBtn); // Normal texture otherwise
            MyDrawTexture(674, 492, txBtnAnswer);
        }
        //////
        ////if (isPrevMoveBtnDown)
        ////    csGlobal.MyDrawTexture(25, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(25, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(25, 500, txBtnPrevMove);
        //////
        ////if (isNextMoveBtnDown)
        ////    csGlobal.MyDrawTexture(170, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(170, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(170, 500, txBtnNextMove);
        ////
        //////
        ////if (isBackBtnDown)
        ////    csGlobal.MyDrawTexture(650, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(650, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(650, 500, txBtnBack);
        //////
        ////if (isMovOnBtnDown)
        ////    csGlobal.MyDrawTexture(785, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(785, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(785, 500, txBtnMovOn);
        
        // Draw answer text on top of everything (highest layer) for multiple choice questions
        if (isSetSel == true && (m_probType == PROB_YES_NO || m_probType == PROB_SPEC_TYPE))
        {
            float btnX = 443f;
            float btnWidth = (txChoiceBtn1 != null) ? txChoiceBtn1.width : 200f;
            float btnHeight = (txChoiceBtn1 != null) ? txChoiceBtn1.height : 60f;
            float textXOffset = -250f; // Move text 200 pixels to the left
            float textYOffset = -5f; // Move text 10 pixels up
            
            // Save original GUI color
            Color originalTextColor = GUI.color;
            
            if (m_probType == PROB_YES_NO)
            {
                // Draw all 2 answer texts on top
                float btnY1 = 308f;
                float btnY2 = 384f;
                string[] yesNoLabels = GetYesNoLabels();
                string yesLabel = yesNoLabels[0];
                string noLabel = yesNoLabels[1];
                
                // Change text color to gray when hovered (button index 0)
                if (hoveredChoiceButtonIndex == 0)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray color
                else
                    GUI.color = Color.white; // White when not hovered
                DrawTextByFont(btnX + btnWidth / 2 + textXOffset, btnY1 + btnHeight / 2 + textYOffset, btnWidth / 2, btnHeight / 2, 24, csGlobal.Text_MiddleCenter, yesLabel);
                
                // Change text color to gray when hovered (button index 1)
                if (hoveredChoiceButtonIndex == 1)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray color
                else
                    GUI.color = Color.white; // White when not hovered
                DrawTextByFont(btnX + btnWidth / 2 + textXOffset, btnY2 + btnHeight / 2 + textYOffset, btnWidth / 2, btnHeight / 2, 24, csGlobal.Text_MiddleCenter, noLabel);
            }
            else if (m_probType == PROB_SPEC_TYPE)
            {
                // Draw all 3 answer texts on top
                float btnY1 = 250f;
                float btnY2 = 319f;
                float btnY3 = 392f;
                
                string text1 = m_pProbEngine.m_pPInfo[m_nProbNum].m_szStoneTypeName[0];
                if (csGlobal.m_pyon == 0 && csGlobal.m_kwon == 5 && csGlobal.m_jang == 4 && csCommon.instance.m_nCurProb == 118 && 0 == 0)
                    text1 = "6";
                
                string text2 = m_pProbEngine.m_pPInfo[m_nProbNum].m_szStoneTypeName[1];
                if (csGlobal.m_pyon == 0 && csGlobal.m_kwon == 5 && csGlobal.m_jang == 4 && csCommon.instance.m_nCurProb == 118 && 1 == 0)
                    text2 = "6";
                
                string text3 = m_pProbEngine.m_pPInfo[m_nProbNum].m_szStoneTypeName[2];
                if (csGlobal.m_pyon == 0 && csGlobal.m_kwon == 5 && csGlobal.m_jang == 4 && csCommon.instance.m_nCurProb == 118 && 2 == 0)
                    text3 = "6";
                
                // Draw all 3 texts with color change on hover
                // Change text color to gray when hovered (button index 0)
                if (hoveredChoiceButtonIndex == 0)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray color
                else
                    GUI.color = Color.white; // White when not hovered
                DrawTextByFont(btnX + btnWidth / 2 + textXOffset, btnY1 + btnHeight / 2 + textYOffset, btnWidth / 2, btnHeight / 2, 24, csGlobal.Text_MiddleCenter, text1);
                
                // Change text color to gray when hovered (button index 1)
                if (hoveredChoiceButtonIndex == 1)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray color
                else
                    GUI.color = Color.white; // White when not hovered
                DrawTextByFont(btnX + btnWidth / 2 + textXOffset, btnY2 + btnHeight / 2 + textYOffset, btnWidth / 2, btnHeight / 2, 24, csGlobal.Text_MiddleCenter, text2);
                
                // Change text color to gray when hovered (button index 2)
                if (hoveredChoiceButtonIndex == 2)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray color
                else
                    GUI.color = Color.white; // White when not hovered
                DrawTextByFont(btnX + btnWidth / 2 + textXOffset, btnY3 + btnHeight / 2 + textYOffset, btnWidth / 2, btnHeight / 2, 24, csGlobal.Text_MiddleCenter, text3);
            }
            
            // Restore original GUI color
            GUI.color = originalTextColor;
        }
    }

    void DrawStone()
    {
        int i, nStoneSize;
        bool bShowLastMark;
        bool is6_5_119 = false;
        if (csGlobal.m_pyon == 0 && csGlobal.m_kwon == 5 && csGlobal.m_jang == 4 && csCommon.instance.m_nCurProb == 118)
            is6_5_119 = true;
        if (m_probType == PROB_NONE_ANSWER)
        {
            nStoneSize = m_byKifuNum + m_byKifuStart;
        }
        else
        {
            nStoneSize = m_nStoneMax;
        }
        
        int nLastNum = nStoneSize - 1;

        for (i = 0; i < nStoneSize; i++)
        {
            if (is6_5_119 == true)
            {
                if (m_stones[i].m_byXPos == 0 && m_stones[i].m_byYPos == 4 && m_stones[i].m_byType == ST_WHITE)
                {
                    m_stones[i].m_byType = ST_NONE;
                }
                if (m_stones[i].m_byXPos == 1 && m_stones[i].m_byYPos == 4 && m_stones[i].m_byType == ST_WHITE)
                {
                    m_stones[i].m_byYPos = 3;
                    //m_stones[i].m_byType = ST_NONE;
                }
            }
            if (m_stones[i].m_byType == (byte)ST_NONE)
                continue;
            
            if (i >= m_nInitSize && m_nProbStatus == STATUS_VIEW_ANSWER && m_probType == PROB_NORMAL && IsManyAns())
            {
                DrawNumberStone(m_stones[i].m_byXPos, m_stones[i].m_byYPos, m_stones[i].m_byType, i - m_nInitSize + 1);
            }
            else
            {
                DrawNormalMark(m_stones[i].m_byXPos, m_stones[i].m_byYPos, m_stones[i].m_byType, m_stones[i].m_byNum);

                if (m_stones[i].m_byNum > 0)
                    continue;

                bShowLastMark = false;

                if ((nLastNum == i) && (m_nProbSolve >= SOLVE_PLAYING) &&
                    (m_probType == PROB_NORMAL) && (nLastNum != m_nInitSize - 1))
                {
                    bShowLastMark = true;
                }
                else if ((nLastNum == i) && (m_nProbStatus == STATUS_VIEW_ANSWER) &&
                         (m_probType == PROB_NORMAL) && (nLastNum != m_nInitSize - 1))
                {
                    bShowLastMark = true;
                }
                else if ((m_probType == PROB_NONE_ANSWER) && (nLastNum == i))
                {
                    bShowLastMark = true;
                }

                if (bShowLastMark)
                {
                    Vector2 pt = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, m_stones[i].m_byXPos, m_stones[i].m_byYPos);
                    Texture texture;
                    texture = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_mark" + m_nBoardSize + "_3");
                    m_ptMark[m_nMarkCount] = pt;
                    txMark[m_nMarkCount] = texture;
                    m_nMarkCount++;
                }
            }
        }

        if (m_nProbStatus == STATUS_VIEW_ANSWER && m_probType == PROB_NORMAL && IsManyAns())
            return;

        if (m_nProbStatus == STATUS_VIEW_ANSWER)
        {
            for (i = 0; i < m_nAnswerStone; i++)
            {
                DrawNormalMark(m_AnswerStone[i].m_byXPos, m_AnswerStone[i].m_byYPos, m_AnswerStone[i].m_byType, (byte)0);
            }
        }

    }
    bool IsManyAns()
    {
        int nSize = m_stNormInfo.m_byAnswerSize[0];
        if (nSize == 1)
            return false;
        else
            return true;
    }
    void DrawNumberStone(byte byX, byte byY, byte byType, int num)
    {
        if (m_nBoardSize < 13 || num > MAX_ANSWER_LENGTH)
            return;

        Vector2 pt = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, byX, byY);
        Texture texture;
        switch (byType)
        {
            case ST_BLACK:
                texture = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "bstone" + m_nBoardSize);
                txMark[m_nMarkCount] = texture;
                m_ptMark[m_nMarkCount] = pt;
                //m_sizeMark[m_nMarkCount] = new Vector2(sprite.rect.width, sprite.rect.height);
                m_nMarkCount++;

                if (num != 0)
                {
                    if (num < 10)
                    {
                        texture = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumW_0" + num);
                    }
                    else
                    {
                        texture = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumW_" + num);
                    }
                    txMark[m_nMarkCount] = texture;
                    m_ptMark[m_nMarkCount] = pt;
                    //m_sizeMark[m_nMarkCount] = new Vector2(sprite.rect.width, sprite.rect.height);
                    m_nMarkCount++;
                }
                break;
            case ST_WHITE:
                texture = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "wstone" + m_nBoardSize);
                m_ptMark[m_nMarkCount] = pt;
                txMark[m_nMarkCount] = texture;
                //m_sizeMark[m_nMarkCount] = new Vector2(sprite.rect.width, sprite.rect.height);
                m_nMarkCount++;

                if (num != 0)
                {
                    if (num < 10)
                    {
                        texture = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumB_0" + num);
                    }
                    else
                    {
                        texture = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumB_" + num);
                    }
                    txMark[m_nMarkCount] = texture;
                    m_ptMark[m_nMarkCount] = pt;
                    //m_sizeMark[m_nMarkCount] = new Vector2(sprite.rect.width, sprite.rect.height);
                    m_nMarkCount++;
                }
                break;
        }

    }
    void DrawNormalMark(byte byX, byte byY, byte byType, byte byNum)
    {
        Vector2 pt = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, byX, byY);
        Texture texture;
        switch (byType)
        {
            case ST_BLACK:
                texture = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "bstone" + m_nBoardSize);
                txMark[m_nMarkCount] = texture;
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;

                if (byNum != 0)
                {
                    if (byNum < 10)
                    {
                        //m_Mark[m_nMarkCount] = Resources.Load<Sprite>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumW_0" + byNum);
                        txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumW_0" + byNum);
                    }
                    else
                    {
                        txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumW_" + byNum);
                        /*m_Mark[m_nMarkCount] = Resources.Load<Sprite>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumW_" + byNum);*/
                    }
                    m_ptMark[m_nMarkCount] = pt;
                    m_nMarkCount++;
                }
                break;
            case ST_WHITE:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "wstone" + m_nBoardSize);
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;

                if (byNum != 0)
                {
                    if (byNum < 10)
                    {
                        txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumB_0" + byNum);
                    }
                    else
                    {
                        txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumB_" + byNum);
                    }
                    m_ptMark[m_nMarkCount] = pt;
                    m_nMarkCount++;
                }
                break;
            case ST_BLACK_TRIAN:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "bstone" + m_nBoardSize);
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;

                if (m_nBoardSize == 6)
                {
                    txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_mark" + m_nBoardSize + "_W");
                }
                else
                {
                    txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "TextW_08");
                }
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;
                break;
            case ST_WHITE_TRIAN:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "wstone" + m_nBoardSize);
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;

                if (m_nBoardSize == 6)
                {
                    txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_mark" + m_nBoardSize + "_B");
                }
                else
                {
                    txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "TextB_08");
                }
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;
                break;
            case ST_JPN_CHAR_A:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "TextW_01");
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;
                break;
            case ST_JPN_CHAR_I:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "TextW_02");
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;
                break;
            case ST_JPN_CHAR_U:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "TextW_03");
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;
                break;
            case ST_SPEC_ELLIPSE:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_mark" + m_nBoardSize + "_2");
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;
                break;
            case ST_EMPTY_POS:
            case ST_STONE_POS:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_mark" + m_nBoardSize + "_1");
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;
                break;
            case ST_ANS_STAR:
                byNum = (byte)(m_nBaseStoneNum + 1);
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "bstone" + m_nBoardSize);
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;

                if (byNum != 0)
                {
                    if (byNum < 10)
                    {
                        txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumW_0" + byNum);
                    }
                    else
                    {
                        txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "NumW_" + byNum);
                    }
                    m_ptMark[m_nMarkCount] = pt;
                    m_nMarkCount++;
                }
                break;
            case ST_ANS_X:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_stone" + m_nBoardSize + "TextW_06");
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;
                break;
            case ST_ANS_ELLIPSE:
                txMark[m_nMarkCount] = Resources.Load<Texture>("PNG/" + m_nBoardSize + "Road/" + "COMN_mark" + m_nBoardSize + "_2");
                m_ptMark[m_nMarkCount] = pt;
                m_nMarkCount++;
                break;
        }
    }
    Vector2 ConvertPos_Logic2Real(int nBoardSize, int x, int y) {
        Vector2 ret = Vector2.zero;
        //float width, heigth;
        //width = m_BoardPanel.GetComponent<RectTransform>().rect.width;
        //heigth = m_BoardPanel.GetComponent<RectTransform>().rect.height;

        switch (nBoardSize) { 
            case 19:
                ret.x = 10 + x * 32;
                ret.y = 10 + y * 32;
                break;
            case 13:
                {
                    ret.x = 0 + x * 41;
                    ret.y = 0 + y * 41;
                }
                break;
            case 9:
                {
                    ret.x = -8 + x * 70;
                    ret.y = -4 + y * 70;
                }
                break;
            case 6:
                {
                    ret.x = -15 + x * 105;
                    ret.y = -15 + y * 105;
                }
                break;

        }
        //ret *= width / 648;
        return ret;
    }
    Vector2 getPos_Logic2Real(int nBoardSize, int x, int y) {
		Vector2 ret = Vector2.one;
        //float width, heigth;
        //width = m_BoardPanel.GetComponent<RectTransform>().rect.width;
        //heigth = m_BoardPanel.GetComponent<RectTransform>().rect.height;
		switch( nBoardSize )
		{
			case 19:
			{
				ret.x = 31 + x * 32;
				ret.y = 31 + y * 32;
			}
				break;
			case 13:
			{
                    ret.x = x * 41;//csc remove
                    ret.y = y * 41;//csc remove
                    //Debug.Log(x+":"+y);
                    //ret.x = x * 45f;//csc add
                    //ret.y = y * 45f;//csc add
            }
                break;
			case 9:
			{
				ret.x = 39 + x * 70;
				ret.y = 39 + y * 70;
			}
				break;
			case 6:
			{
				ret.x = 57 + x * 105;
				ret.y = 57 + y * 105;
			}
				break;
		}
		//ret *= width / 648;
		return ret;
	}
    public void OnArrowButtonDown(){
        if (m_nCurX >= 0){
			if (isVisibleCursor == true) {
				if (m_bMoveCursor == false){
					Vector2 pt = getPos_Logic2Real(m_nBoardSize, m_nCurX, m_nCurY);
					OnOk(pt);
				}
			}
        }

        m_bMoveCursor = false;
    }
    public void OnMove(int nDirection) {
        // m_bMoveCursor = true; // 20170124 del No.329
        int nCurX, nCurY;

        nCurX = m_nCurX;
        nCurY = m_nCurY;

        switch (nDirection){
            case MOVE_LEFT:
                m_nCurX--;
                break;
            case MOVE_RIGHT:
                m_nCurX++;
                break;
            case MOVE_UP:
                m_nCurY--;
                break;
            case MOVE_DOWN:
                m_nCurY++;
                break;
        }

        if (m_nCurX < 0)
        {
            m_nCurX = 0;
            return;
        }
        else if (m_nCurX > m_nBoardSize - 1)
        {
            m_nCurX = m_nBoardSize - 1;
            return;
        }

        if (m_nCurY < 0)
        {
            m_nCurY = 0;
            return;
        }
        else if (m_nCurY > m_nBoardSize - 1)
        {
            m_nCurY = m_nBoardSize - 1;
            return;
        }

        csGlobal.SoundEffect(csGlobal.SOUND_CURSOR2);
        if (m_nCurX != nCurX || m_nCurY != nCurY) {
            m_ptCursor = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, m_nCurX, m_nCurY);
        }
        m_bMoveCursor = false;
    }
    public void onCancel() {
        
        //bool TM_AUTO_ANS = true;
        if (m_bTimerAutoAns)
            killMyTimer(TM_AUTO_ANS);

        Problem_Set();
        SetSelectWnd();
        m_nGuideGroup = 2;

        if (m_bShowProbText == false)
            SetMesWnd(MES_OPEN);

        CheckInterface();
        bShowTxRes = false;
        
    }
    public void OnShowAnswer()
    { //OnTriangle
        //Globals.playSE(MySoundManager.se_set);
        csGlobal.SoundEffect(csGlobal.SOUND_SET);
        if (m_nProbSolve == SOLVE_FAILED)
        {
            if (m_nProbStatus != STATUS_VIEW_ANSWER)
                Problem_ViewAnswer();
        }

        CheckInterface();
    }
    void Problem_ViewAnswer()
    {
        int nStoneSize, nAnswerSize, i, j;

        if (m_probType == PROB_NONE || m_probType == PROB_NONE_ANSWER)
            return;
        if (m_nProbStatus == STATUS_VIEW_ANSWER)
            return;

        if (m_nProbStatus != STATUS_VIEW_ANSWER)
        {
            Problem_Set();
            m_nProbStatus = STATUS_VIEW_ANSWER;
        }

        m_nGuideGroup = 5;

        for (i = 0; i < MAX_ANSWER_STONE_SIZE; i++)
            m_AnswerStone[i].Init();

        nStoneSize = m_pProbEngine.m_pPInfo[m_nProbNum].m_byStoneSize;
        m_nAnswerStone = 0;

        if (m_probType == PROB_SPEC_EMPTY)
        {
            nAnswerSize = m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer;
            for (i = 0; i < nAnswerSize; i++)
                m_AnswerStone[i].copyof(m_pProbEngine.m_pPInfo[m_nProbNum].m_stonesAndAnswer[nStoneSize + 1 + i]);
            m_nAnswerStone = nAnswerSize;

            for (i = 0; i < nAnswerSize; i++)
            {
                m_AnswerStone[i].m_byType = ST_ANS_X;
            }

            for (i = 0; i < nAnswerSize; i++)
            {
                for (j = 0; j < m_nSolveStone; j++)
                {
                    if ((m_AnswerStone[i].m_byXPos == m_SolveStone[j].m_byXPos)
                        && (m_AnswerStone[i].m_byYPos == m_SolveStone[j].m_byYPos))
                    {
                        m_AnswerStone[i].m_byType = ST_EMPTY_POS;
                        break;
                    }
                }
            }
        }
        else if (m_probType == PROB_SPEC_STONE)
        {
            nAnswerSize = m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer;
            for (i = 0; i < nAnswerSize; i++)
                m_AnswerStone[i].copyof(m_pProbEngine.m_pPInfo[m_nProbNum].m_stonesAndAnswer[nStoneSize + 1 + i]);
            m_nAnswerStone = nAnswerSize;
            for (i = 0; i < nAnswerSize; i++)
                m_AnswerStone[i].m_byType = ST_ANS_X;
            for (i = 0; i < nAnswerSize; i++)
            {
                for (j = 0; j < m_nSolveStone; j++)
                {
                    if ((m_AnswerStone[i].m_byXPos == m_SolveStone[j].m_byXPos)
                        && (m_AnswerStone[i].m_byYPos == m_SolveStone[j].m_byYPos))
                    {
                        m_AnswerStone[i].m_byType = ST_STONE_POS;
                        break;
                    }
                }
            }
        }
        else if (m_probType == PROB_A_I_U)
        {
            nAnswerSize = m_pProbEngine.m_pPInfo[m_nProbNum].m_stonesAndAnswer[nStoneSize].m_byNum;
            for (i = 0; i < nAnswerSize; i++)
                m_stones[nStoneSize + i].copyof(m_pProbEngine.m_pPInfo[m_nProbNum].m_stonesAndAnswer[nStoneSize + 1 + i]);
            m_stones[nStoneSize].m_byType = ST_ANS_ELLIPSE;
            m_nStoneMax = nStoneSize + nAnswerSize;
        }
        else if (m_probType == PROB_NORMAL)
        {
            m_nAnswerStone = Engine_NormalGetAnswer(m_nSolveStone);

            if (IsManyAns())
            {
                AnswerKifu();
                OnGotoFirst();
                setMyTimer(TM_AUTO_ANS, TMS_AUTO_ANS);
            }
        }
        else if ((m_probType == PROB_DIGIT) || (m_probType == PROB_YES_NO) || (m_probType == PROB_SPEC_TYPE))
        {
            //StartCoroutine("DrawAnswerDlg", ANSDISP_ANSWER);
            DrawAnswerDlg(ANSDISP_ANSWER);
        }
    }
    int Engine_NormalGetAnswer(int nStoneIndex)
    {
        int nAnswerNum = 0, i, j;

        //		if ( !pStones )
        //			return nAnswerNum;

        for (i = 0; i < m_stNormInfo.m_byTreeNum; i++)
        {
            for (j = 0; j < m_stNormInfo.m_byAnswerSize[i]; j++)
            {
                if (nStoneIndex <= 0)
                {
                    m_AnswerStone[nAnswerNum].copyof(m_stNormInfo.m_stoneAns[i, j]);
                    nAnswerNum++;
                    break;
                }

                if (m_SolveStone[nStoneIndex - 1].IsEqual(m_stNormInfo.m_stoneAns[i, j]) == true)
                {
                    m_AnswerStone[nAnswerNum].copyof(m_stNormInfo.m_stoneAns[i, j + 1]);
                    nAnswerNum++;
                    break;
                }
            }
        }

        for (i = 0; i < nAnswerNum; i++)
        {
            m_AnswerStone[i].m_byType = ST_ANS_STAR;
        }

        return nAnswerNum;
    }
    void AnswerKifu()
    {
        int nSize = m_stNormInfo.m_byAnswerSize[0];
        STONE_POS stone = new STONE_POS();
        int nColor = m_nCurStoneColor;

        for (int i = 0; i < nSize; i++)
        {
            stone.copyof(m_stNormInfo.m_stoneAns[0, i]);
            Problem_PutStone(stone.m_byXPos, stone.m_byYPos, nColor, m_nStoneMax);
            if (nColor == ST_BLACK)
                nColor = ST_WHITE;
            else
                nColor = ST_BLACK;
        }
    }
    void OnGotoFirst()
    {
        if (m_probType == PROB_NORMAL)
        {
            if (m_nStoneMax == m_nInitSize)
                return;
            m_nCurNum = 0;
            GotoNum(m_nCurNum);
        }
        else if (m_probType == PROB_NONE_ANSWER)
        {
            m_byKifuNum = 0;
            m_bModified = true;
            //			UpdateWindow();
        }
    }
    string[] g_szTextProb = {
		"黒の活路をすべて押さえてみましょう。",
		"黒△の活路をすべて押さえてみましょう。",
		"白△が「アタリである」か\n「アタリでない」か\nを選択して下さい。",
		"白石をとるのに不要な石をすべて\n選択して下さい。",
		"黒の手番。\n白△を取ってみましょう。",
		"黒の手番。\n黒△が取られそうです。\n石を打って生かしてください。",
		"アタリになっている白石をすべて\n選択してみましょう。",
		"黒△はアとイのなかでどちらに\n逃げればよいでしょうか。\nアとイのいずれか一つを選択して下さい。",
		"黒が白△をとるためにはア、イの\nどちらに打てばよいでしょうか。\nアとイのいずれか一つを選択して下さい。",
		"黒が白△を取るためにはどちらから\nアタリにしますか。\n碁盤に石を打ってください。",
		"黒△が「逃げられる」か\n「逃げられない」か\nを選択して下さい。",
		"白△を両アタリにするところはどこですか？\n碁盤に石を打ってください。",
		"白石を両アタリにするところはどこですか？\n碁盤に石を打ってください。",
		"ア、イのどちらが正しい両アタリですか？\nアとイのいずれか一つを選択して下さい。",
		"黒△と「打てる」か\n「切れない」か\nを選択して下さい。",
		"黒の番です。コウの形を作ってみましょう。\n碁盤に石を打ってください。",
		"白△と打ったところです。\n黒の次の一手はどこですか？",
		"黒△の石を助けるにはどこに打ちますか？",
		"黒△をつなぐにはどう打ちますか？\n碁盤に石を打ってください。",
		"白△を切るにはどう打ちますか？\n碁盤に石を打ってください。",
		"黒△と「切れる」か\n「反則負けになる」か\nを選択して下さい。",
		"白△をシチョウで最後まで\n追いかけて取ってください。",
		"「シチョウになる」か\n「シチョウにならない」か\nを選択して下さい。",
		"黒の手番。\n白△をゲタで取ってみましょう。",
		"黒の手番。\n白△をウッテガエシで取ってみましょう。",
		"黒の手番。\n白△をオイオトシで取ってみましょう。",
		"黒△と白△が攻め合いの形です。\n黒の次の手はどこでしょう。",
		"黒△と白△が攻め合いの形です。\nこのまま黒から打ち続けた場合、\n黒が勝つか、打たなくても黒が\n勝つかを選択して下さい。",
		"黒の手番。\n二眼を作って黒を生きてみましょう。",
		"黒の手番。\n白の二眼を阻止してみましょう。",
		"完全な地を作るためには黒は\nどこに打ちますか？",
		"黒地は何目ですか？\n目数を入力して下さい。",
		"黒地は何目ですか？\n（黒地の中の白石のところは\n２目に数えます）\n目数を入力して下さい。",
		"黒△をセキで生きるためには\nどこに打ちますか？\n碁盤に石を打って下さい。",
		"黒△と白△が「セキである」か\n「セキでない」か\nを選択して下さい。",
		"黒の手番。\n二眼を作って黒を生きてみましょう。",
		"黒の手番。\nカケ眼にして白の二眼を\n阻止してみましょう。",
		"黒の手番。\n白の広さをせばめて二眼を\n阻止してみましょう。",
		"黒の手番。\n急所に打って白の二眼を\n阻止してみましょう。",
		"黒の活路はいくつありますか？\n位置を選択して下さい。",
		"白△を取るためにはどう打ちますか？\n碁盤に石を打って下さい。",
		"黒△と「打てる」か\n「打てない」か\nを選択して下さい。",
		"白△が取れるようにアタリに\nしてみましょう。",
		"白△を両アタリにしてみましょう。\n碁盤に石を打って下さい。",
		"黒△をつなぐにはどう打ちますか？\n碁盤に石を打って下さい。",
		"白△を切断するためにはどう\n打ちますか？\n碁盤に石を打って下さい。",
		"白△をシチョウで取ってみましょう。\n碁盤に石を打って下さい。",
		"白△をゲタで取ってみましょう。\n碁盤に石を打って下さい。",
		"白△をウッテガエシで取ってみましょう。\n碁盤に石を打って下さい。",
		"黒△をセキにして助けてみましょう。\n碁盤に石を打って下さい。",
		"黒の手番、コウの形にしてみましょう。\n碁盤に石を打って下さい。",
		"白△をオイオトシで取ってみましょう。\n碁盤に石を打って下さい。",
		"黒△と白△の攻め合いです。\n黒はどう打ちますか。\n碁盤に石を打って下さい。",
		"黒が生きる手は？\n碁盤に石を打って下さい。",
		"白を取る手は？\n碁盤に石を打って下さい。",
		"黒地は何目ですか？\n目数を入力して下さい。",
		"白△は何目のヨセですか？\n目数を入力して下さい。"
	};
    
    public void OnProblemMenu()
    {
        //Globals.playSE(MySoundManager.se_set);
        csGlobal.SoundEffect(csGlobal.SOUND_SET);
        csGlobal.SetStatus(csGlobal.TR1_Menu);
        //KillTimer(TM_AUTOPLAY);
        //KillTimer(TM_AUTO_ANS);
        if (csGlobal.m_pyon == 2)
            txtMainMenu.GetComponent<Text>().text = "中級編メニュー";
        else if (csGlobal.m_pyon == 1)
            txtMainMenu.GetComponent<Text>().text = "初級編メニュー";
        else
            txtMainMenu.GetComponent<Text>().text = "入門編メニュー";

        dlgMenu.SetActive(true);
        //this.postActivityMsg(frmActivity.AM_SHOW_MENU, R.array.wnd_problem_menu, 0);
    }
		
    void GotoMainMenu()
    {
        //csGlobal.SetStatus(csGlobal.B2_MainMenu);
        //gameObject.SetActive(false);
        //objMainMenu.SetActive(true);
		csCommon.instance.m_nAryProb[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang] = (byte)csCommon.instance.m_nCurProb;

		csGlobal.AutoSaveGameData();
		StartCoroutine("WaitingProb2Main");
    }
    public IEnumerator WaitingProb2Main()
    {
        csGlobal.lastTime = Time.time;
        csGlobal.isWaitingOut = true;
        yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
        
        //save
        csGlobal.SetStatus(csGlobal.Being_Save);
        csGuide guide = guideObj.GetComponent<csGuide>();
		guide.SetTimer_Save ();
        bool oldVisible = guide.IsVisible();
        guide.MakeVisible(true);
		do
		{
			yield return new WaitForSeconds(0.5f);
		}
		while( csSaveData.instance.getIsAutoSaving() );
        
		guide.PressSelectButton();
        yield return new WaitForSeconds(0.5f);
        guide.MakeVisible(oldVisible);
        csGlobal.SetStatus(csGlobal.B2_MainMenu);
        gameObject.SetActive(false);
        /////////
        csGlobal.colorOut.a = 0;
        csGlobal.isWaitingOut = false;
        objMainMenu.SetActive(true);
//         csGuide guideScript = objMainMenu.GetComponent<csGuide>();
//         guideScript.MakeVisible(true);
        
        csGlobal.lastTime = Time.time;
        csGlobal.isWaitingIn = true;
        yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
        csGlobal.isWaitingIn = false;
        csGlobal.colorOut.a = 1;
    }
    public void OnDestroyDialogBranch(int nChoice)
    {
        if (nChoice == 0)
        {
            GotoLI();
        }
        else if (nChoice == 1)
        {
            GotoMainMenu();
        }
        else
        {
            //Debug.Log("Save");
            //StartCoroutine(showTR1_SaveDlg());
            csDialog.nDlgType = csGlobal.PRSAVE;
            dialog.GetComponent<csDialog>().SetDefaultChoice(1);
            csDialog.eventReceiver = gameObject;
            csGlobal.SetStatus(csGlobal.TR1_Save);
            dialog.SetActive(true);
        }
    }
    IEnumerator showTR1_SaveDlg()
    {
        yield return new WaitForSeconds(0.001f);
        csDialog.nDlgType = csGlobal.PRSAVE;
        dialog.GetComponent<csDialog>().SetDefaultChoice(1);
        csDialog.eventReceiver = gameObject;
        csGlobal.SetStatus(csGlobal.TR1_Save);
        dialog.SetActive(true);
    }
    public void OnDestroyDialogSave(int nChoice)
    {
        if (nChoice == 0)
        {
			csGlobal.ListSaveGameData ();
            
            

        }
        else
        {
        }
    }
    void GotoLI()
    {
        csGlobal.SoundEffect(csGlobal.SOUND_SET);//SOUND_WINDOWS
        csGuide guideScript = guideObj.GetComponent<csGuide>();
        // guideScript.MakeVisible(false);
        csGlobal.isWaitingProb2Li = true;
        
        csGlobal.GotoScene(gameObject, LI);
    }
    void OnGUI()
    {
        GUI.depth = 2;

        if (csGlobal.isWaitingIn || csGlobal.isWaitingOut)
            GUI.color = csGlobal.colorOut;
        
        if (csGlobal.isWaitingReturnLi2Prob)
            GUI.color = Color.white;
        else
            GUI.color = csGlobal.colorOut;
        if (csGlobal.isWaitingProb2Li)
            GUI.color = Color.white;

		//
        drawBackGround();
    }
    void MyDrawTexture(float x, float y, Texture tx)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW / 2;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleH / 2;//csc scale
        GUI.DrawTexture(rcDraw, tx);
    }
    void DrawTextureFixedSize(float x, float y, Texture tx, float width, float height)
    {
        // Draw texture at a fixed size regardless of texture's actual dimensions
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = width * csGlobal.scaleW / 2;//csc scale
        rcDraw.height = height * csGlobal.scaleH / 2;//csc scale
        GUI.DrawTexture(rcDraw, tx);
    }
    void MyDrawTexture_2(float x, float y, Texture tx)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW / 2 / 1.5f;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleH / 2 / 1.5f;//csc scale
        GUI.DrawTexture(rcDraw, tx);
    }
    void MyDrawTexture2(float x, float y, Texture tx)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW ;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleH ;//csc scale
        GUI.DrawTexture(rcDraw, tx);
    }
    void MyDrawText(float x, float y, float width, float height, string str)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = width * csGlobal.scaleW;
        rcDraw.height = height * csGlobal.scaleH;
        style = GUI.skin.label;
        style.fontSize = (int)(25 * csGlobal.scaleW);
        style.alignment = TextAnchor.UpperLeft;
        GUI.Label(rcDraw, str, style);
    }
    void DrawTextByFont(float x, float y, float width, float height, int nFont, int position, string str)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = width * csGlobal.scaleW;
        rcDraw.height = height * csGlobal.scaleH;
        style = GUI.skin.label;
        style.fontSize = (int)(nFont * csGlobal.scaleW);
        if (position == 0)
            style.alignment = TextAnchor.UpperLeft;
        else if (position == 1)
            style.alignment = TextAnchor.MiddleCenter;
        else if (position == 2)
            style.alignment = TextAnchor.UpperCenter;
        else
            style.alignment = TextAnchor.UpperLeft;
        
        GUI.Label(rcDraw, str, style);
    }
    // Get Yes/No answer text labels based on problem identifier
    // Returns: string array [YesLabel, NoLabel]
    string[] GetYesNoLabels()
    {
        int pyon = csGlobal.m_pyon;
        int kwon = csGlobal.m_kwon;
        int jang = csGlobal.m_jang;
        int probNum = csCommon.instance.m_nCurProb; // 0-based
        
        // 入門編 (pyon = 0)
        if (pyon == 0)
        {
            // 1-4: problems 1-14 (0-13 in 0-based)
            if (kwon == 0 && jang == 3)
            {
                if (probNum >= 0 && probNum <= 13)
                    return new string[] { "アタリである", "アタリでない" };
            }
            // 2-2: problems 1-34 (0-33 in 0-based)
            else if (kwon == 1 && jang == 1)
            {
                if (probNum >= 0 && probNum <= 33)
                    return new string[] { "逃げられる", "逃げられない" };
            }
            // 2-4: problems 1-28 (0-27 in 0-based)
            else if (kwon == 1 && jang == 3)
            {
                if (probNum >= 0 && probNum <= 27)
                    return new string[] { "打てる", "反則負けになる" };
            }
            // 3-2: problems 1-35 (0-34 in 0-based)
            else if (kwon == 2 && jang == 1)
            {
                if (probNum >= 0 && probNum <= 34)
                    return new string[] { "切れる", "切れない" };
            }
            // 3-3: problems 43-48 (42-47 in 0-based)
            else if (kwon == 2 && jang == 2)
            {
                if (probNum >= 42 && probNum <= 47)
                    return new string[] { "シチョウになる", "ならない" };
            }
            // 4-3: problems 31-36 (30-35 in 0-based)
            else if (kwon == 3 && jang == 2)
            {
                if (probNum >= 30 && probNum <= 35)
                    return new string[] { "黒が勝つ", "打たなくて良い" };
            }
            // 5-1: problems 13-18 (12-17 in 0-based)
            else if (kwon == 4 && jang == 0)
            {
                if (probNum >= 12 && probNum <= 17)
                    return new string[] { "セキである", "セキでない" };
            }
            // 6-1: problems 17-24 (16-23 in 0-based)
            else if (kwon == 5 && jang == 0)
            {
                if (probNum >= 16 && probNum <= 23)
                    return new string[] { "打てる", "打てない" };
            }
        }
        // 初級編 (pyon = 1)
        else if (pyon == 1)
        {
            // 1-1: problems 27-42 (26-41 in 0-based)
            if (kwon == 0 && jang == 0)
            {
                if (probNum >= 26 && probNum <= 41)
                    return new string[] { "正しい", "間違い" };
            }
            // 4-3: problems 8,32,53,64,89 (7,31,52,63,88 in 0-based)
            else if (kwon == 3 && jang == 2)
            {
                if (probNum == 7 || probNum == 31 || probNum == 52 || probNum == 63 || probNum == 88)
                    return new string[] { "必要", "不要" };
            }
        }
        
        // Default: return ○ and ×
        return new string[] { "○", "×" };
    }
    
    bool IsYoseProblem()
    {
	    if ( csGlobal.m_kwon == 0 && csGlobal.m_jang == 4 && csGlobal.m_pyon == 2)
		    return true;
        if (csGlobal.m_kwon == 1 && csGlobal.m_jang == 4 && csGlobal.m_pyon == 2)
		    return true;
        return false;
    }
    void MyLoadYoseProblem(int nKwonNum)
    {
        string sOpenFile;

        if (nKwonNum == 1)//gonode
        {
            m_nProbKind = 1;

        }
        else//yose
        {
            m_nProbKind = 0;
        }
        if (m_nProbKind == 0)
            sOpenFile = "Data/problem/yose/" + (m_nProbNum + 1);
        else
            sOpenFile = "Data/problem/gonode/" + (m_nProbNum + 1);

        if (m_nProbKind != 0 && m_nSolveState == RS_STATE_GONOTE_SOLVE_1)
			sOpenFile = sOpenFile + "-1.bytes";
        else if (m_nProbKind != 0 && m_nSolveState == RS_STATE_GONOTE_SOLVE_2)
			sOpenFile = sOpenFile + "-2.bytes";
        else
			sOpenFile = sOpenFile + ".bytes";

		byte[] buf = csData.readAllBytesFromFile(sOpenFile);
		string[] fileData = csData.readStringsFromFile(sOpenFile, System.Text.Encoding.UTF8);

        
    }
    void LoadYoseProblem(int nKwonNum)
    {
        string sOpenFile;
        byte[] cTemp = new byte[420];
        byte[] sTemp = new byte[256];
		int nTemp, i, j, nTempWho;//, nBack;

        m_nBoardSize = 4;

        if (nKwonNum == 1)//gonode
        {
            m_nProbKind = 1;
            m_probType = PROB_DIGIT;
        }
        else
        {
            m_nProbKind = 0;
            m_probType = PROB_NORMAL;
        }

        if (m_nProbKind == 0)
            sOpenFile = "Data/problem/yose/" + (m_nProbNum + 1);
        else
            sOpenFile = "Data/problem/gonode/" + (m_nProbNum + 1);

        if (m_nProbKind != 0 && m_nSolveState == RS_STATE_GONOTE_SOLVE_1)
			sOpenFile = sOpenFile + "-1.bytes";
        else if (m_nProbKind != 0 && m_nSolveState == RS_STATE_GONOTE_SOLVE_2)
			sOpenFile = sOpenFile + "-2.bytes";
        else
			sOpenFile = sOpenFile + ".bytes";

		byte[] buf = csData.readAllBytesFromFile(sOpenFile);

        ReadLine(ref buf, ref sTemp);
        if (sTemp[0] == 'B')
            m_nWho = 10000;
        else if (sTemp[0] == 'W')
            m_nWho = 20000;
        else
            return;

        ReadLine(ref buf, ref cTemp);
        m_sSolveProb = System.Text.Encoding.UTF8.GetString(cTemp);
        m_nFuseki = 0;
        for (i = 0; i < 30; i++)
            m_nStoneInfo[i] = -1;

        m_nCurrStoneNum = 0;
        m_nInfoResNum = 0;
        m_nInfoProbNum = 0;
        nTemp = 0;
        while (nTemp != 999)
        {
            ReadInt(ref buf, ref nTemp);
            if (nTemp != 999)
            {
                m_nStoneInfo[m_nCurrStoneNum] = 10000 + nTemp;
                m_nStoneInfo_1[m_nCurrStoneNum] = 10000 + nTemp;
                m_nCurrStoneNum++;
                byte[] by = { (byte)',' };
                ReadTo(ref buf, by);
            }

            if (m_nCurrStoneNum > 1000)
                break;
        }

        ReadLine(ref buf, ref cTemp);
        nTemp = 0;
        while (nTemp != 999)
        {
            ReadInt(ref buf, ref nTemp);
            if (nTemp != 999)
            {
                m_nStoneInfo[m_nCurrStoneNum] = 20000 + nTemp;
                m_nStoneInfo_1[m_nCurrStoneNum] = 20000 + nTemp;
                m_nCurrStoneNum++;
                byte[] by = { (byte)',' };
                ReadTo(ref buf, by);
            }

            if (m_nCurrStoneNum > 1000)
                break;
        }

        m_nSolveData.Initialize();
        if (m_nProbKind == 1)
        {
            ReadLine(ref buf, ref cTemp);
            int n = 0;
            bool bABCD = false;
            nTemp = 0;
            while (nTemp != 999)
            {
                ReadInt(ref buf, ref nTemp);
                if (nTemp != 999)
                {
                    byte[] by = { (byte)',' };
                    ReadTo(ref buf, by);
                }

                if (nTemp == 888)
                {
                    bABCD = true;
                    n = -1;
                }
                if (bABCD && n >= 0)
                    m_nSolveData[3, n] = nTemp;
                else if (!bABCD && n >= 0)
                {
                    if (nTemp != 999)
                    {
                        if (m_nWho == 10000)
                            m_nSolveData[0, n] = m_nWho + nTemp + (n % 2) * 10000;
                        else if (m_nWho == 20000)
                            m_nSolveData[0, n] = m_nWho + nTemp - (n % 2) * 10000;
                    }
                }

                n++;

                if (n > 100)
                    break;
            }

            if ((m_nSolveState == RS_STATE_GONOTE_SOLVE_1) || (m_nSolveState == RS_STATE_GONOTE_SOLVE_2))
            {
                ReadLine(ref buf, ref cTemp);
                n = 0;
                nTemp = 0;
                while (nTemp != 999)
                {
                    ReadInt(ref buf, ref nTemp);
                    if (nTemp != 999)
                    {
                        m_nSolveData[1, n] = m_nWho + nTemp;
                        byte[] by = { (byte)',' };
                        ReadTo(ref buf, by);
                        n++;
                    }
                    if (n > 100)
                        break;
                }

                ReadLine(ref buf, ref cTemp);
                n = 0;
                nTemp = 0;
                while (nTemp != 999)
                {
                    if (buf == null)
                        break;
                    if (buf[0] == 0)
                        break;
                    ReadInt(ref buf, ref nTemp);
                    if (nTemp != 999)
                    {
                        byte[] by = { (byte)',' };
                        ReadTo(ref buf, by);
                        m_nSolveData[2, n] = nTemp;
                        n++;
                    }
                    if (n > 100)
                        break;
                }
            }

            ReadLine(ref buf, ref cTemp);
            ReadLine(ref buf, ref cTemp);
            m_nSolveDataNum = System.BitConverter.ToInt32(cTemp, 0);

            //ASSERT(m_nSolveDataNum < 500);
            if (m_nSolveDataNum >= 500)
            {
                //("Data Error!!!");
                return;
            }
        }
        else
        {
            m_nSolveDataNum = 0;
            ReadLine(ref buf, ref cTemp);
            int n = 0;
            nTemp = 0;
            while (nTemp != 999)
            {
                ReadInt(ref buf, ref nTemp);
                if (nTemp < 100)
                {
                    m_nSolveDataNum = nTemp;
                    break;
                }
                if (nTemp != 999)
                {
                    byte[] by = { (byte)',' };
                    ReadTo(ref buf, by);
                    m_nSolveData[2, n] = nTemp;
                    n++;
                }
                if (n > 100)
                    break;
            }

            if (m_nSolveDataNum == 0)
            {
                ReadLine(ref buf, ref cTemp);
                m_nSolveDataNum = System.BitConverter.ToInt32(cTemp, 0); //m_nSolveDataNum = atoi(pBuffer);
                if (m_nSolveDataNum >= 500)
                {
                    //("Data Error!!!");
                    return;
                }
            }
            ReadLine(ref buf, ref cTemp);

            m_nSolveCount = 0;
            for (i = 0; i < m_nSolveDataNum; i++)
            {
                nTemp = 0;
                j = 0;
                nTempWho = m_nWho;
                bool bABCD = false;
                while (nTemp != 999)
                {
                    ReadInt(ref buf, ref nTemp);
                    if (nTemp == 888)
                    {
                        m_nSolveData[i, j] = 999;
                        bABCD = true;
                        j = -1;
                    }
                    if (nTemp != 999)
                    {
                        byte[] by = { (byte)',' };
                        ReadTo(ref buf, by);
                    }
                    if (bABCD && (j >= 0))
                    {
                        m_nSolveData[3, j] = nTemp;
                    }
                    else if (!bABCD && (j >= 0))
                    {
                        m_nSolveData[i, j] = nTempWho + nTemp;
                        nTempWho = 30000 - nTempWho;
                    }

                    //ASSERT(j < 20);
                    if (j >= 20)
                    {
                        //("Data Error!!!");
                        return;
                    }
                    j++;
                    if (i == 0 && !bABCD)
                        m_nSolveCount++;
                    if (j > 100)
                        break;
                }
                if (j < 100 && i == 0 && !bABCD)
                    m_nSolveCount--;
                ReadLine(ref buf, ref cTemp);
                //nBack = pBuffer - pTempBuffer;
                nTemp = System.BitConverter.ToInt32(cTemp, 0);//nTemp = atoi(cTemp);
                //nBack = pBuffer - pTempBuffer;
                ReadLine(ref buf, ref cTemp);
                //strcpy(sTemp, cTemp);
                string strTemp;
                strTemp = System.Text.Encoding.UTF8.GetString(cTemp);
                if (strTemp.Length > 300)
                {
                    m_sSolveData[i] = "";//strcpy(m_sSolveData[i], "");
                    //pBuffer = pTempBuffer + nBack;
                }
                else
                    m_sSolveData[i] = strTemp;//strcpy(m_sSolveData[i], sTemp);
            }
        }
        
		int[,] nArray = new int[100, 4];
		m_nBoardSize = 4;
		m_nBoardDrift = 2;
		for(i = 0; i < m_nCurrStoneNum; i ++)
		{
			int nX, nY;
			nTemp = m_nStoneInfo[i] % 1000;
			nX = nTemp % 20;
			nY = nTemp / 20;

			if ((nX < 6) && (nY < 6))
				nArray[i, 0] = 1;
			if ((nX >= 13) && (nY < 6))
				nArray[i, 1] = 1;
			if ((nX < 6) && (nY >= 13))
				nArray[i, 2] = 1;
			if ((nX >= 13) && (nY >= 13))
				nArray[i, 3] = 1;
			if ((nX >= 6) && (nX < 13) && (nY < 6))
			{
				nArray[i, 0] = 1;
				nArray[i, 1] = 1;
			}
			if ((nY >= 6) && (nY < 13) && (nX < 6))
			{
				nArray[i, 0] = 1;
				nArray[i, 2] = 1;
			}
			if ((nX >= 6) && (nX < 13) && (nY >= 13))
			{
				nArray[i, 2] = 1;
				nArray[i, 3] = 1;
			}
			if ((nY >= 6) && (nY < 13) && (nX >= 13))
			{
				nArray[i, 1] = 1;
				nArray[i, 3] = 1;
			}
			if ((nX >= 6) && (nX < 13) && (nY >= 6) && (nY < 13))
			{
				nArray[i, 0] = 1;
				nArray[i, 1] = 1;
				nArray[i, 2] = 1;
				nArray[i, 3] = 1;
			}
		}

		for(i = 0; i < 4; i++)
		{
			nTemp = 0;
			for(j = 0; j < m_nCurrStoneNum; j ++)
				nTemp += nArray[j, i];

			if (nTemp == m_nCurrStoneNum)
			{
				m_nBoardDrift = i + 1;
				break;
			}
		}
    }
    void ReadLine(ref byte[] pSrc, ref byte[] pDest)
    {
        if (pSrc == null)
            return;
        int i = 0, n, j;
        n = pSrc.Length;
        for (i = 0; i < n; i++)
        {
            if (pSrc[i] == '\n')
                break;
            pDest[i] = pSrc[i];
        }
        for (j = i + 1; j < n; j++ )
            pSrc[j - i - 1] = pSrc[j];
        return;
    }
    void ReadInt(ref byte[] pSrc, ref int nDst)
    {
        if (pSrc == null)
            return;

        int i = 0, n, j;
        n = pSrc.Length;
        byte[] pDst = new byte[20];
        for (i = 0; i < n; i++)
        {
            if (pSrc[i] >= '0' && pSrc[i] <= 9)
            {
                pDst[i] = pSrc[i];
                if (i == 20)
                    return;
            }else
                break;
        }
        for (j = i; j < n; j++)
            pSrc[j - i] = pSrc[j];
        nDst = System.BitConverter.ToInt32(pDst, 0);
    }
    void ReadTo(ref byte[] pSrc, byte[] pTo)
    {
        if (pSrc == null || pTo == null)
            return;

        int i, n, j, m, k;
        n = pSrc.Length;
        m = pTo.Length;
        for (i = 0; i < n - m + 1; i++)
        {
            if (pSrc[i] == pTo[0])
            {
                
                for (j = 1; j < m; j++)
                    if (pSrc[i + j] != pTo[j])
                        break;
                    
                if (j == m)
                {
                    //find pTo
                    for (k = i + j; k < n; k++)
                    {
                        pSrc[k - i - j] = pSrc[k];
                    }
                    return;
                }
            }
        }
    }

    //
	void OnSelUp(byte nCounter)
    {
        
        if (m_nProbSolve > SOLVE_PLAYING)
            m_nProbStatus = STATUS_SOLVED;
        else
        {
            if (m_nProbStatus != STATUS_VIEW_ANSWER)
            {
                if (m_probType == PROB_NONE_ANSWER)
                {
                    return;
                }
                else if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
                {
                    nLimit = 0;
                    if (m_probType == PROB_YES_NO)
                        nLimit = 1;
                    else if (m_probType == PROB_SPEC_TYPE)
                        nLimit = 2;
                    else if (m_probType == PROB_DIGIT)
                        nLimit = 98;

                    if (m_nAnsSelCursor < nLimit)
                    {
						m_nAnsSelCursor += nCounter;
						if (m_nAnsSelCursor > nLimit)
							m_nAnsSelCursor = nLimit;
						
                        csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    }
                }
            }
        }

        CheckInterface();
    }

	void OnSelDown(byte nCounter)
    {
        if (m_nProbSolve > SOLVE_PLAYING)
            m_nProbStatus = STATUS_SOLVED;
        else
        {
            if (m_nProbStatus != STATUS_VIEW_ANSWER)
            {
                if (m_probType == PROB_NONE_ANSWER)
                {
                    return;
                }
                else if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
                {
                    if (m_nAnsSelCursor > 0)
                    {
						m_nAnsSelCursor -= nCounter;
						if (m_nAnsSelCursor < 0)
							m_nAnsSelCursor = 0;
                        csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    }
                }
            }
        }

        CheckInterface();
    }
    void OnSetSel()
    {
        m_nAniSel = 0;
		m_bKeyEnable = false;
        m_bUIEnable = false;
        //m_btnSetSel.setVisible(false);

        //Globals.playSE(MySoundManager.se_set);
        csGlobal.SoundEffect(csGlobal.SOUND_SET);
        //Debug.Log("m_probType:" + m_probType);

        if (m_probType == PROB_YES_NO)
            ProbCommand_YesNo();
        else if (m_probType == PROB_DIGIT)
            ProbCommand_Digit();
        else if (m_probType == PROB_SPEC_TYPE)
            ProbCommand_Word();
    }
    bool ProbCommand_YesNo()
    {
        if (m_nProbStatus == STATUS_VIEW_ANSWER)
            return false;

        if (m_probType != PROB_YES_NO)
            return false;

        if (m_nAnsSelCursor == 0)
            m_byAns_YesNo = 1;
        else if (m_nAnsSelCursor == 1)
            m_byAns_YesNo = 0;

        m_nProbSolve = Engine_IsCorrect_YesNo();
        if (m_nProbSolve > SOLVE_PLAYING)
            m_nProbStatus = STATUS_SOLVED;

        return true;
    }
    int Engine_IsCorrect_YesNo()
    {
        int nRet = SOLVE_PLAYING;
        int nAnswer;

        if (m_probType != PROB_YES_NO)
            return nRet;

        nAnswer = m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer;

        if (m_byAns_YesNo == nAnswer)
        {
            //Globals.playSE(MySoundManager.se_ok);
            //csGlobal.SoundEffect(csGlobal.SOUND_OK);
            nRet = SOLVE_SUCCESS;
        }
        else
        {
            //Globals.playSE(MySoundManager.se_no);
            //csGlobal.SoundEffect(csGlobal.SOUND_NO);
            nRet = SOLVE_FAILED;
        }

        m_bModified = true;
        return nRet;
    }
    bool ProbCommand_Digit()
    {
        if (m_nProbStatus == STATUS_VIEW_ANSWER)
            return false;
        if (m_nProbSolve > SOLVE_PLAYING)
            return false;

        if (m_probType != PROB_DIGIT)
            return false;

        m_byAns_Digit = (byte)(m_nAnsSelCursor + 1);
        //Debug.Log("m_byAns_Digit:" + m_byAns_Digit);
        m_nProbSolve = Engine_IsCorrect_Digit();
        //Debug.Log("m_nProbSolve:" + m_nProbSolve);
        if (m_nProbSolve > SOLVE_PLAYING)
            m_nProbStatus = STATUS_SOLVED;

        return true;
    }
    int Engine_IsCorrect_Digit()
    {
        int nRet = NO_SOLVE;
        if (m_probType != PROB_DIGIT)
            return nRet;

        if (m_byAns_AIU == 0xFF)
            return nRet;

        if (csGlobal.m_pyon == 0 && csGlobal.m_kwon == 5 && csGlobal.m_jang == 4 && csCommon.instance.m_nCurProb == 118){
            if (m_byAns_Digit == 6)
            {
                nRet = SOLVE_SUCCESS;
                //csGlobal.SoundEffect(csGlobal.SOUND_OK);
            }
            else
            {
                //csGlobal.SoundEffect(csGlobal.SOUND_NO);
                nRet = SOLVE_FAILED;
            }
            m_bModified = true;
            return nRet;
        }
        if (m_byAns_Digit == m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer)
        {
            //Globals.playSE(MySoundManager.se_ok);
            nRet = SOLVE_SUCCESS;
            //csGlobal.SoundEffect(csGlobal.SOUND_OK);
        }
        else
        {
            //Globals.playSE(MySoundManager.se_no);
            //csGlobal.SoundEffect(csGlobal.SOUND_NO);
            nRet = SOLVE_FAILED;
        }

        m_bModified = true;
        return nRet;
    }
    bool ProbCommand_Word()
    {
        if (m_nProbStatus == STATUS_VIEW_ANSWER)
            return false;

        if (m_probType != PROB_SPEC_TYPE)
            return false;

		m_byAns_ABC = (byte)m_nAnsSelCursor;

        m_nProbSolve = Engine_IsCorrect_ABC();
        if (m_nProbSolve > SOLVE_PLAYING)
            m_nProbStatus = STATUS_SOLVED;

        return true;
    }
    int Engine_IsCorrect_ABC()
    {
        int nRet = SOLVE_PLAYING;

        if (m_probType != PROB_SPEC_TYPE)
            return nRet;

        if (m_byAns_ABC == 0xFF)
            return nRet;

        if (m_byAns_ABC == m_pProbEngine.m_pPInfo[m_nProbNum].m_byAnswer)
        {
            //Globals.playSE(MySoundManager.se_ok);
            //csGlobal.SoundEffect(csGlobal.SOUND_OK);
            nRet = SOLVE_SUCCESS;
        }
        else
        {
            //Globals.playSE(MySoundManager.se_no);
            //csGlobal.SoundEffect(csGlobal.SOUND_NO);
            nRet = SOLVE_FAILED;
        }

        m_bModified = true;
        return nRet;
    }
    void GotoMenu()
    {
        csGlobal.SetStatus(csGlobal.TR1_Menu);
        csGlobal.SoundEffect(csGlobal.SOUND_MENUOPEN);
        csDialog.nDlgType = csGlobal.PRBRANCH;
        csDialog.eventReceiver = gameObject;
        dialog.SetActive(true);
    }
    void ProcessGuide()
    {
        //Debug.Log(m_bKeyEnable);
		if (!m_bKeyEnable)
			return;
		
		if (csSaveData.instance.getIsAutoSaving ())
			return;

        if (dialog.activeSelf == true)
            return;

        //FirstSun - Enable mouse click detection
        if (Input.GetMouseButtonDown(0))
            HandleMouseDown(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        if (Input.GetMouseButtonUp(0))
            HandleMouseUp(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        // Update mouse hover every frame for button brightness adjustment
        UpdateMouseHover(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        OnMouseMove(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        
        // Check if 0.1 seconds have passed since click to execute button function
        if (clickTime > 0f && Time.time - clickTime >= 0.1f)
        {
            ExecuteDelayedButtonAction();
            clickTime = 0f; // Reset click time
        }


        //Debug.Log(csGlobal.nStatus);
        if (InputManager.Instance.IsTrigger(BTN.START))//switch plus
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
				case csGlobal.ClearLastProb:
                    GotoMenu();
                    break;
            }
        }

        if (InputManager.Instance.IsTrigger(BTN.Y))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
				case csGlobal.ClearLastProb:
                    GotoLI();
                    break;
            }
        }

        if (InputManager.Instance.IsTrigger(BTN.X))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_Incorrect:
                    OnShowAnswer();
                    csGlobal.SetStatus(csGlobal.TR1_AnswerProb);
                    break;
            }
        }

        if (InputManager.Instance.IsTrigger(BTN.B))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_SolveProb:
                case csGlobal.TR1_Correct:
				case csGlobal.TR1_Incorrect:
				case csGlobal.ClearLastProb:
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    onCancel();
                    break;
            }
        }

        if (InputManager.Instance.IsTrigger(BTN.A))
        {
            
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_DisplayProb:
                    csGlobal.SetStatus(csGlobal.TR1_SolveProb);
                    OnSolveProblem();
                    //OnOk(Vector2.one);
                    break;
                case csGlobal.TR1_SolveProb:
                    if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
                    {
                        OnSetSel();
                        return;
                    }
                    if (m_nCurX >= 0)
                    {
						if (isVisibleCursor == true) {
						if (m_bMoveCursor == false)
						{
							if (m_nProbStatus == STATUS_NONE)
							{
								//m_nCurStoneColor = 1 - m_nCurStoneColor;
								//print("Change turn");
								if (m_nTimerChangeTurn >= 0)
									return;
							}
							Vector2 pt = getPos_Logic2Real(m_nBoardSize, m_nCurX, m_nCurY);
							OnOk(pt);
							return;
						}
						}
                    }
                    
                    break;
                case csGlobal.TR1_Correct:
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    csGlobal.SoundEffect(csGlobal.SOUND_SET);
                    NextProblemAndTheme();
                    m_nGuideGroup = 1;
                    SetTitleText();
                    SetGuide();
                    SetMesWnd(MES_OPEN);
                    CheckInterface();
                    break;
                case csGlobal.TR1_Incorrect:
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    onCancel();
                    break;
                case csGlobal.TR1_AnswerProb:
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    onCancel();
                    break;
                case csGlobal.ClearLastProb:
                    GotoMainMenu();
                    break;
            }
        }

        if (InputManager.Instance.IsTrigger(BTN.L))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
				case csGlobal.ClearLastProb:
                    //csGlobal.SoundEffect(csGlobal.SOUND_DOWN);
                    OnListPrev();
                    if (csCommon.instance.m_nCurProb == 0)
                        txReturnArrow = txReturnArrowState[2];
                    else
                        txReturnArrow = txReturnArrowState[1];
                    txNextArrow = txNextArrowState[0];
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    break;
            }
        }
        if (Input.GetKeyUp(csKeyCode.KEY_L1))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                    if (csCommon.instance.m_nCurProb == 0)
                        txReturnArrow = txReturnArrowState[2];
                    else
                        txReturnArrow = txReturnArrowState[0];
                    break;
            }
        }
        if (InputManager.Instance.IsHold(BTN.L))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                    //csGlobal.SoundEffect(csGlobal.SOUND_DOWN);
                    OnListPrev();
                    break;
            }
        }

        if (InputManager.Instance.IsTrigger(BTN.R))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                    //csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    OnListNext();
                    if (csCommon.instance.m_nCurProb == csCommon.instance.m_nCurProbSize - 1)
                        txNextArrow = txNextArrowState[2];
                    else
                        txNextArrow = txNextArrowState[1];
                    txReturnArrow = txReturnArrowState[0];
                    break;
            }
        }
        if (Input.GetKeyUp(csKeyCode.KEY_R1))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:

                    if (csCommon.instance.m_nCurProb == csCommon.instance.m_nCurProbSize - 1)
                        txNextArrow = txNextArrowState[2];
                    else
                        txNextArrow = txNextArrowState[0];
                    break;
            }
        }
        if (InputManager.Instance.IsHold(BTN.R))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                    //csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    OnListNext();
                    break;
            }
        }

        if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
        {
            
            if (csGlobal.nStatus != csGlobal.TR1_SolveProb)
                return;
			if (m_probType == PROB_DIGIT) {
                //Debug.Log("PROB_DIGIT");
				if (InputManager.Instance.IsTrigger(BTN.LEFT)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_LEFT)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_LEFT))
				{
					pressTime = Time.time;
					responseTime = Time.time;
					OnSelDown(10);
					if (m_nAnsSelCursor <= 0)
						txScrollDown = csGlobal.instance.txScrollDown3;
					else
						txScrollDown = csGlobal.instance.txScrollDown2;
					txScrollUp = csGlobal.instance.txScrollUp1;
				}
				if (InputManager.Instance.IsHold(BTN.LEFT)
                    || InputManager.Instance.IsHold(BTN.PD_L_LEFT)
                    || InputManager.Instance.IsHold(BTN.PD_R_LEFT))
				{
					if (Time.time - pressTime < csGlobal.downReadyInterval)
						return;
					if (Time.time - responseTime < csGlobal.responseInterval)
						return;
					responseTime = Time.time;
					OnSelDown(10);
					if (m_nAnsSelCursor <= 0)
						txScrollDown = csGlobal.instance.txScrollDown3;
					else
						txScrollDown = csGlobal.instance.txScrollDown2;
					txScrollUp = csGlobal.instance.txScrollUp1;
				}
				if (InputManager.Instance.IsTrigger(BTN.RIGHT)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_RIGHT)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_RIGHT))
				{
					pressTime = Time.time;
					responseTime = Time.time;
					OnSelUp(10);
					if (m_nAnsSelCursor >= nLimit)
						txScrollUp = csGlobal.instance.txScrollUp3;
					else
						txScrollUp = csGlobal.instance.txScrollUp2;
					txScrollDown = csGlobal.instance.txScrollDown1;
				}
				if (InputManager.Instance.IsHold(BTN.RIGHT)
                    || InputManager.Instance.IsHold(BTN.PD_L_RIGHT)
                    || InputManager.Instance.IsHold(BTN.PD_R_RIGHT))
				{
					if (Time.time - pressTime < csGlobal.downReadyInterval)
						return;
					if (Time.time - responseTime < csGlobal.responseInterval)
						return;
					responseTime = Time.time;
					OnSelUp(10);
					if (m_nAnsSelCursor >= nLimit)
						txScrollUp = csGlobal.instance.txScrollUp3;
					else
						txScrollUp = csGlobal.instance.txScrollUp2;
					txScrollDown = csGlobal.instance.txScrollDown1;
				}
			}

            // For YES_NO and SPEC_TYPE, reverse UP/DOWN and add wraparound
            if (m_probType == PROB_YES_NO || m_probType == PROB_SPEC_TYPE)
            {
                // Set nLimit first
                if (m_probType == PROB_YES_NO)
                    nLimit = 1;
                else if (m_probType == PROB_SPEC_TYPE)
                    nLimit = 2;
                
                // UP key - go to upper button (decrease cursor with wraparound)
                if (InputManager.Instance.IsTrigger(BTN.UP)
                        || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
                        || InputManager.Instance.IsTrigger(BTN.PD_R_UP))
                {
                    pressTime = Time.time;
                    responseTime = Time.time;
                    // Reverse: UP decreases cursor (goes to upper button)
                    if (m_nAnsSelCursor <= 0)
                    {
                        // Wraparound: at top, go to bottom
                        m_nAnsSelCursor = nLimit;
                    }
                    else
                    {
                        m_nAnsSelCursor--;
                    }
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    CheckInterface();
                }
                if (InputManager.Instance.IsHold(BTN.UP)
                        || InputManager.Instance.IsHold(BTN.PD_L_UP)
                        || InputManager.Instance.IsHold(BTN.PD_R_UP))
                {
                    if (Time.time - pressTime < csGlobal.downReadyInterval)
                        return;
                    if (Time.time - responseTime < csGlobal.responseInterval)
                        return;
                    responseTime = Time.time;
                    // Reverse: UP decreases cursor (goes to upper button)
                    if (m_nAnsSelCursor <= 0)
                    {
                        // Wraparound: at top, go to bottom
                        m_nAnsSelCursor = nLimit;
                    }
                    else
                    {
                        m_nAnsSelCursor--;
                    }
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    CheckInterface();
                }
                
                // DOWN key - go to lower button (increase cursor with wraparound)
                if (InputManager.Instance.IsTrigger(BTN.DOWN)
                        || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
                        || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
                {
                    pressTime = Time.time;
                    responseTime = Time.time;
                    // Reverse: DOWN increases cursor (goes to lower button)
                    if (m_nAnsSelCursor >= nLimit)
                    {
                        // Wraparound: at bottom, go to top
                        m_nAnsSelCursor = 0;
                    }
                    else
                    {
                        m_nAnsSelCursor++;
                    }
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    CheckInterface();
                }
                if (InputManager.Instance.IsHold(BTN.DOWN)
                        || InputManager.Instance.IsHold(BTN.PD_L_DOWN)
                        || InputManager.Instance.IsHold(BTN.PD_R_DOWN))
                {
                    if (Time.time - pressTime < csGlobal.downReadyInterval)
                        return;
                    if (Time.time - responseTime < csGlobal.responseInterval)
                        return;
                    responseTime = Time.time;
                    // Reverse: DOWN increases cursor (goes to lower button)
                    if (m_nAnsSelCursor >= nLimit)
                    {
                        // Wraparound: at bottom, go to top
                        m_nAnsSelCursor = 0;
                    }
                    else
                    {
                        m_nAnsSelCursor++;
                    }
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    CheckInterface();
                }
            }
            else
            {
                // For PROB_DIGIT, keep original behavior
                if (InputManager.Instance.IsTrigger(BTN.UP)
                        || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
                        || InputManager.Instance.IsTrigger(BTN.PD_R_UP))
                {
                    //Debug.Log("1");
                    pressTime = Time.time;
                    responseTime = Time.time;
                    OnSelUp(1);
                    if (m_nAnsSelCursor >= nLimit)
                        txScrollUp = csGlobal.instance.txScrollUp3;
                    else
                        txScrollUp = csGlobal.instance.txScrollUp2;
                    txScrollDown = csGlobal.instance.txScrollDown1;
                }
                if (Input.GetKeyUp(csKeyCode.KEY_UP))
                {
                    if (m_nAnsSelCursor >= nLimit)
                        txScrollUp = csGlobal.instance.txScrollUp3;
                    else
                        txScrollUp = csGlobal.instance.txScrollUp1;
                }
                if (InputManager.Instance.IsHold(BTN.UP)
                        || InputManager.Instance.IsHold(BTN.PD_L_UP)
                        || InputManager.Instance.IsHold(BTN.PD_R_UP))
                {
                    if (Time.time - pressTime < csGlobal.downReadyInterval)
                        return;
                    if (Time.time - responseTime < csGlobal.responseInterval)
                        return;
                    responseTime = Time.time;
                    OnSelUp(1);

                }
                if (Input.GetKeyUp(csKeyCode.KEY_DOWN))
                {
                    if (m_nAnsSelCursor <= 0)
                        txScrollDown = csGlobal.instance.txScrollDown3;
                    else
                        txScrollDown = csGlobal.instance.txScrollDown1;
                }
                if (InputManager.Instance.IsTrigger(BTN.DOWN)
                        || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
                        || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
                {
                    pressTime = Time.time;
                    responseTime = Time.time;
                    OnSelDown(1);
                    if (m_nAnsSelCursor <= 0)
                        txScrollDown = csGlobal.instance.txScrollDown3;
                    else
                        txScrollDown = csGlobal.instance.txScrollDown2;
                    txScrollUp = csGlobal.instance.txScrollUp1;
                }
                if (InputManager.Instance.IsHold(BTN.DOWN)
                        || InputManager.Instance.IsHold(BTN.PD_L_DOWN)
                        || InputManager.Instance.IsHold(BTN.PD_R_DOWN))
                {
                    if (Time.time - pressTime < csGlobal.downReadyInterval)
                        return;
                    if (Time.time - responseTime < csGlobal.responseInterval)
                        return;
                    responseTime = Time.time;
                    OnSelDown(1);
                }
            }

        }
        else
        {
            if (csGlobal.nStatus != csGlobal.TR1_SolveProb)
                return;
            if (InputManager.Instance.IsTrigger(BTN.LEFT)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_LEFT)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_LEFT))
            {
                pressTime = Time.time;
                responseTime = Time.time;
                OnMove(MOVE_LEFT);
            }
            if (InputManager.Instance.IsHold(BTN.LEFT)
                    || InputManager.Instance.IsHold(BTN.PD_L_LEFT)
                    || InputManager.Instance.IsHold(BTN.PD_R_LEFT))
            {
                if (Time.time - pressTime < csGlobal.downReadyInterval)
                    return;
                if (Time.time - responseTime < csGlobal.responseInterval)
                    return;
                responseTime = Time.time;
                OnMove(MOVE_LEFT);
            }
            if (InputManager.Instance.IsTrigger(BTN.RIGHT)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_RIGHT)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_RIGHT))
            {
                pressTime = Time.time;
                responseTime = Time.time;
                OnMove(MOVE_RIGHT);
            }

            if (InputManager.Instance.IsTrigger(BTN.UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_UP))
            {
                //Debug.Log("2");
                pressTime = Time.time;
                responseTime = Time.time;
                OnMove(MOVE_UP);
            }

            if (InputManager.Instance.IsTrigger(BTN.DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
            {
                pressTime = Time.time;
                responseTime = Time.time;
                OnMove(MOVE_DOWN);
            }
            if (InputManager.Instance.IsHold(BTN.RIGHT)
                    || InputManager.Instance.IsHold(BTN.PD_L_RIGHT)
                    || InputManager.Instance.IsHold(BTN.PD_R_RIGHT))
            {
                if (Time.time - pressTime < csGlobal.downReadyInterval)
                    return;
                if (Time.time - responseTime < csGlobal.responseInterval)
                    return;
                responseTime = Time.time;
                OnMove(MOVE_RIGHT);
            }

            if (InputManager.Instance.IsHold(BTN.UP)
                    || InputManager.Instance.IsHold(BTN.PD_L_UP)
                    || InputManager.Instance.IsHold(BTN.PD_R_UP))
            {
                if (Time.time - pressTime < csGlobal.downReadyInterval)
                    return;
                if (Time.time - responseTime < csGlobal.responseInterval)
                    return;
                responseTime = Time.time;
                OnMove(MOVE_UP);
            }

            if (InputManager.Instance.IsHold(BTN.DOWN)
                    || InputManager.Instance.IsHold(BTN.PD_L_DOWN)
                    || InputManager.Instance.IsHold(BTN.PD_R_DOWN))
            {
                if (Time.time - pressTime < csGlobal.downReadyInterval)
                    return;
                if (Time.time - responseTime < csGlobal.responseInterval)
                    return;
                responseTime = Time.time;
                OnMove(MOVE_DOWN);
            }
        }
    }
    string[] g_szTextProb1 = {
		"黒の活路をすべて押さえてみましょう。",
		"黒△の活路をすべて押さえてみましょう。",
		"白△が「アタリである」か\n「アタリでない」か\nを選択して下さい。",
		"白石をとるのに不要な石をすべて\n選択して下さい。",
		"黒の手番。\n白△を取ってみましょう。",
		"黒の手番。\n黒△が取られそうです。\n石を打って生かしてください。",
		"アタリになっている白石をすべて\n選択してみましょう。",
		"黒△はアとイのなかでどちらに\n逃げればよいでしょうか。\nアとイのいずれか一つを選択して下さい。",
		"黒が白△をとるためにはア、イの\nどちらに打てばよいでしょうか。\nアとイのいずれか一つを選択して下さい。",
		"黒が白△を取るためにはどちらから\nアタリにしますか。\n碁盤に石を打ってください。",
		"黒△が「逃げられる」か\n「逃げられない」か\nを選択して下さい。",
		"白△を両アタリにするところはどこですか？\n碁盤に石を打ってください。",
		"白石を両アタリにするところはどこですか？\n碁盤に石を打ってください。",
		"ア、イのどちらが正しい両アタリですか？\nアとイのいずれか一つを選択して下さい。",
		"黒△と「打てる」か\n「切れない」か\nを選択して下さい。",
		"黒の番です。コウの形を作ってみましょう。\n碁盤に石を打ってください。",
		"白△と打ったところです。\n黒の次の一手はどこですか？",
		"黒△の石を助けるにはどこに打ちますか？",
		"黒△をつなぐにはどう打ちますか？\n碁盤に石を打ってください。",
		"白△を切るにはどう打ちますか？\n碁盤に石を打ってください。",
		"黒△と「切れる」か\n「反則負けになる」か\nを選択して下さい。",
		"白△をシチョウで最後まで\n追いかけて取ってください。",
		"「シチョウになる」か\n「シチョウにならない」か\nを選択して下さい。",
		"黒の手番。\n白△をゲタで取ってみましょう。",
		"黒の手番。\n白△をウッテガエシで取ってみましょう。",
		"黒の手番。\n白△をオイオトシで取ってみましょう。",
		"黒△と白△が攻め合いの形です。\n黒の次の手はどこでしょう。",
		"黒△と白△が攻め合いの形です。\nこのまま黒から打ち続けた場合、\n黒が勝つか、打たなくても黒が\n勝つかを選択して下さい。",
		"黒の手番。\n二眼を作って黒を生きてみましょう。",
		"黒の手番。\n白の二眼を阻止してみましょう。",
		"完全な地を作るためには黒は\nどこに打ちますか？",
		"黒地は何目ですか？\n目数を入力して下さい。",
		"黒地は何目ですか？\n（黒地の中の白石のところは\n２目に数えます）\n目数を入力して下さい。",
		"黒△をセキで生きるためには\nどこに打ちますか？\n碁盤に石を打って下さい。",
		"黒△と白△が「セキである」か\n「セキでない」か\nを選択して下さい。",
		"黒の手番。\n二眼を作って黒を生きてみましょう。",
		"黒の手番。\nカケ眼にして白の二眼を\n阻止してみましょう。",
		"黒の手番。\n白の広さをせばめて二眼を\n阻止してみましょう。",
		"黒の手番。\n急所に打って白の二眼を\n阻止してみましょう。",
		"黒の活路はいくつありますか？\n位置を選択して下さい。",
		"白△を取るためにはどう打ちますか？\n碁盤に石を打って下さい。",
		"黒△と「打てる」か\n「打てない」か\nを選択して下さい。",
		"白△が取れるようにアタリに\nしてみましょう。",
		"白△を両アタリにしてみましょう。\n碁盤に石を打って下さい。",
		"黒△をつなぐにはどう打ちますか？\n碁盤に石を打って下さい。",
		"白△を切断するためにはどう\n打ちますか？\n碁盤に石を打って下さい。",
		"白△をシチョウで取ってみましょう。\n碁盤に石を打って下さい。",
		"白△をゲタで取ってみましょう。\n碁盤に石を打って下さい。",
		"白△をウッテガエシで取ってみましょう。\n碁盤に石を打って下さい。",
		"黒△をセキにして助けてみましょう。\n碁盤に石を打って下さい。",
		"黒の手番、コウの形にしてみましょう。\n碁盤に石を打って下さい。",
		"白△をオイオトシで取ってみましょう。\n碁盤に石を打って下さい。",
		"黒△と白△の攻め合いです。\n黒はどう打ちますか。\n碁盤に石を打って下さい。",
		"黒が生きる手は？\n碁盤に石を打って下さい。",
		"白を取る手は？\n碁盤に石を打って下さい。",
		"黒地は何目ですか？\n目数を入力して下さい。",
		"白△は何目のヨセですか？\n目数を入力して下さい。"
	};

    string[] g_szTextProb2 = {
		"黒△と打つのを何といいますか？\n答えを選んで下さい。",
		"次のシマリで「正しい」か\n「間違い」かを選択して下さい",
		"次のシマリで「正しい」か\n「間違い」かを選択して下さい",
		"白△とツケてきたところです。\n次に黒がハネを打つ場合、\n最も正しい場所はどこですか？",
		"白△とハネてきたところです。\n次に黒がノビを打つ場合、\n最も正しい場所はどこですか？",
		"白△と引いたところです。\n次に黒がツギを打つ場合、\n最も正しい場所はどこですか？",
		"白△と切られたところです。\n黒△から正しくノビてみましょう。",
		"白△と打ったところです。\n黒の次の一手はどこですか？",
		"白△を分断してみましょう。",
		"黒の手番。\n黒が生きるにはどう打ちますか？",
		"黒の手番。\n白を取ってみましょう。",
		"黒の手番。\n白を取る手筋をさがしてみましょう。",
		"黒番です。\nこの布石の急所はどこですか？\n（石の位置は安定する三線が普通です）",
		"白1と打った場面です。\n黒△はどうヒラけばいいでしょうか？",
		"ア、イ、ウの中でワリウチするのに\n一番良いところはどこでしょうか？",
		"白1と打ったところです。\n黒△をしっかりさせるにはどこに\nうちますか？",
		"白△を取る手筋をさがしてみましょう。",
		"黒△を連絡する手筋をさがしてみましょう。",
		"白△を切断する手筋をさがしてみましょう。",
		"黒の手番。\n攻め合いで勝つ手筋をさがしてみましょう。",
		"黒の手番。\n黒を生きてみましょう。",
		"白△と打った場面です。\n次の黒はどこに打ちますか？",
		"白△と打ったところです。\n黒はどちらに打ちますか？\nアとイのいずれか一つを選択して下さい。",
		"白△と打った場面です。\n黒はどう打ちますか？",
		"黒の手番。\nコウの形で黒を生きてみましょう。",
		"黒の手番。\nコウの形で白を取ってみましょう。",
		"黒△の手を何といいますか？\n答えを選んで下さい。",
		"黒の手番。\n定石通りに次の一手を打ってください。",
		"黒の手番。\n攻め合いで白を取ってみましょう。",
		"黒の手番。\n黒から正しくヨセてみましょう。",
		"黒△は何目のヨセですか？\n黒△によって、黒の得た目数と、白が\n失った目数の合計を計算してください。",
		"黒の手番。\n白△に対して黒は応手が必要でしょうか？\n「必要」か「不要」かを選択して下さい。",
		"白△は何目のヨセですか？\n白△によって、白の得た目数と、黒が\n失った目数の合計を計算してください。",
		"黒の手番。\n黒を正しくヨセてみましょう。",
		"黒の手番。\n手筋を見つけてみましょう。",
		"黒△の手を何といいますか？\n答えを選んで下さい。",
		"黒の手番。白△を取る為には、まだ応手\nが必要でしょうか？　応手が\n「必要」か「不要」かを選択して下さい。",
		"黒の手番。\nダメヅマリの白△を利用して、\n更に他の白を取る手を打ってみましょう。",
		"黒の手番。\n黒△をつなげてみましょう。",
		"この盤面の悪手を選んでください。",
		"黒の手番。\n白△に対して、\n正しく応手を打ってみましょう。",
		"黒の手番。\n白△を分断してみましょう。",
		"黒の手番。\n黒は応手が必要ですか？",
		"黒の手番。\nセキの形で黒を生きてみましょう。",
		"黒の手番。\nダメヅマリの白△を利用して、\n更に他の白を取る手を打ってみましょう",
		"黒の手番。\n黒をつなげてみましょう。"
	};

    string[] g_szTextProb3 = {
		"白△と打った場面です。\n黒の次の一手は？",
		"黒番。\nア、イ、ウの中で正しいものは\nどれですか？",
		"ア、イのどちらが打ち込みの\n急所でしょうか？",
		"白△と打った場面です。\n白を攻める急所は？（3手まで）",
		"白△と打った場面です。\n黒の次の手は？（3手まで）",
		"黒を連絡するにはどう打ちますか？",
		"白を切断するにはどう打ちますか？",
		"黒の手番。\n黒を生きてみましょう。",
		"黒の手番。\n白を取ってみましょう。",
		"白を取る手筋をさがしてみましょう。",
		"黒の手番。\nコウの形で黒を生きてみましょう。",
		"黒の手番。\nコウの形で白を取ってみましょう。",
		"黒の手番。\nア、イ、ウの中で最善の一手は\nどれですか？",
		"黒の手番。\n最善の一手を打ってください。",
		"黒1と打った場面です。\n隅の黒地は何目ですか？",
		"黒の手番。\n定石通りに次の一手を打ってください。",
		"黒の手番。\n手筋を見つけてみましょう。",
		"黒1は何目のヨセですか？\n黒1によって、黒の得た目数と、白が\n失った目数の合計を計算してください。",
		"黒の手番。\n黒を正しくヨセてみましょう。",
		"黒の手番。\n黒から正しくヨセてみましょう。",
		"黒の手番。\n手筋を見つけてみましょう。",
		"黒の手番。\n攻め合いで白を取ってみましょう。",
		"黒の手番。\n白のダメヅマリを利用して、\n白を取ってみましょう",
		"黒の手番。\nコウになる上手い手筋があります。\n見つけてみましょう。",
		"黒の手番。\n黒△をつなげてみましょう。",
		"黒の手番。\n白が中央に侵入できないように\n封鎖してみましょう。",
		"黒の手番。\n黒△を捨石とした手筋があります。\n見つけてみましょう。",
		"黒の手番。\nこの局面での最善の一手を\n打ってみましょう。",
		"黒の手番。\n黒△と白△が攻め合いの形です。\nコウの形で白△を取ってみましょう。",
		"黒の手番。\nこの局面の急所を見つけてみましょう。",
		"黒の手番。\nシチョウで白石を取ってみましょう。",
		"黒の手番。\nゲタの一手を打ってください。"
	};
    //FirstSun
    bool isNextBtnDown = false;
    bool isReturnBtnDown = false;
    bool isUpBtnDown = false;
    bool isDownBtnDown = false;
    bool isBoardDown = false;
    private void resetMainBtnFlag()
    {
        isMenuBtnDown = false;
        //isPrevMoveBtnDown = false;
        //isNextMoveBtnDown = false;
        isAnswerBtnDown = false;
        isUndoBtnDown = false;
        //isBackBtnDown = false;
        //isMovOnBtnDown = false;
        //
        isNextBtnDown = false;
        isReturnBtnDown = false;
        isUpBtnDown = false;
        isDownBtnDown = false;
        isBoardDown = false;
    }
    
    private void UpdateMouseHover(Vector2 mousePos)
    {
        // Reset all hover states
        isMenuBtnHovered = false;
        isAnswerBtnHovered = false;
        isUndoBtnHovered = false;
        isNextArrowHovered = false;
        isReturnArrowHovered = false;
        hoveredChoiceButtonIndex = -1;
        
        // Check menu button hover
        if (csGlobal.isMouseInTexture(mousePos, 889, 13, txBtnMenu) || 
            csGlobal.isMouseInTexture(mousePos, 889, 13, txBtnMenuFocus))
        {
            isMenuBtnHovered = true;
        }
        
        // Check undo button hover
        if (csGlobal.nStatus == csGlobal.TR1_SolveProb 
            || csGlobal.nStatus == csGlobal.TR1_Incorrect
            || csGlobal.nStatus == csGlobal.TR1_Correct
            || csGlobal.nStatus == csGlobal.ClearLastProb)
        {
            if (csGlobal.isMouseInTexture(mousePos, 811, 492, txMainBtn) || 
                csGlobal.isMouseInTexture(mousePos, 811, 492, txMainBtnFocus))
            {
                isUndoBtnHovered = true;
            }
        }
        
        // Check answer button hover
        if (csGlobal.nStatus == csGlobal.TR1_Incorrect)
        {
            if (csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtn) || 
                csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtnFocus))
            {
                isAnswerBtnHovered = true;
            }
        }
        
        // Check next/return arrow hover
        if (csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrow) || 
            csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrowState[1]) ||
            csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrowState[2]))
        {
            isNextArrowHovered = true;
        }
        
        if (csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrow) || 
            csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrowState[1]) ||
            csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrowState[2]))
        {
            isReturnArrowHovered = true;
        }
        
        // Check choice button hover (for YES_NO and SPEC_TYPE)
        if (isSetSel == true)
        {
            if (m_probType == PROB_YES_NO)
            {
                // Check button 1 (Yes/○) - upper button (index 0)
                if (csGlobal.isMouseInTexture(mousePos, 443, 374, txChoiceBtn1) || 
                    csGlobal.isMouseInTexture(mousePos, 443, 374, txChoiceBtn1Focus))
                {
                    hoveredChoiceButtonIndex = 0;
                }
                // Check button 2 (No/×) - lower button (index 1)
                else if (csGlobal.isMouseInTexture(mousePos, 443, 450, txChoiceBtn2) || 
                         csGlobal.isMouseInTexture(mousePos, 443, 450, txChoiceBtn2Focus))
                {
                    hoveredChoiceButtonIndex = 1;
                }
            }
            else if (m_probType == PROB_SPEC_TYPE)
            {
                // Check button 1 - upper button (index 0)
                if (csGlobal.isMouseInTexture(mousePos, 443, 318, txChoiceBtn1) || 
                    csGlobal.isMouseInTexture(mousePos, 443, 318, txChoiceBtn1Focus))
                {
                    hoveredChoiceButtonIndex = 0;
                }
                // Check button 2 - middle button (index 1)
                else if (csGlobal.isMouseInTexture(mousePos, 443, 387, txChoiceBtn2) || 
                         csGlobal.isMouseInTexture(mousePos, 443, 387, txChoiceBtn2Focus))
                {
                    hoveredChoiceButtonIndex = 1;
                }
                // Check button 3 - lower button (index 2)
                else if (csGlobal.isMouseInTexture(mousePos, 443, 456, txChoiceBtn3) || 
                         csGlobal.isMouseInTexture(mousePos, 443, 456, txChoiceBtn3Focus))
                {
                    hoveredChoiceButtonIndex = 2;
                }
            }
        }
    }
    //FirstSun
    private void HandleMouseDown(Vector2 mousePos)
    {
        // Reset all click states (except next/prev which have their own cooldown)
        isMenuBtnClicked = false;
        isAnswerBtnClicked = false;
        isUndoBtnClicked = false;
        // Don't reset next/prev here - they have cooldown logic
        clickedChoiceButtonIndex = -1;

        //csc add
        if (csGlobal.isMouseInTexture(mousePos, 889, 13, txBtnMenu) || 
            csGlobal.isMouseInTexture(mousePos, 889, 13, txBtnMenuFocus))
        {
            isMenuBtnDown = true;
            isMenuBtnClicked = true;
            clickTime = Time.time; // Record click time for delayed execution
            return;
        }
        if (csGlobal.nStatus == csGlobal.TR1_SolveProb
            || csGlobal.nStatus == csGlobal.TR1_Incorrect
            || csGlobal.nStatus == csGlobal.TR1_Correct
            || csGlobal.nStatus == csGlobal.ClearLastProb)
        {
            if (csGlobal.isMouseInTexture(mousePos, 811, 492, txMainBtn) || 
                csGlobal.isMouseInTexture(mousePos, 811, 492, txMainBtnFocus))
            {
                isUndoBtnDown = true;
                isUndoBtnClicked = true;
                clickTime = Time.time; // Record click time for delayed execution
                return;
            }
        }
        if (csGlobal.nStatus == csGlobal.TR1_Incorrect)
        {
            if (csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtn) || 
                csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtnFocus))
            {
                isAnswerBtnDown = true;
                isAnswerBtnClicked = true;
                clickTime = Time.time; // Record click time for delayed execution
                return;
            }
        }
        ////
        //if (csGlobal.isMouseInTexture(mousePos, 25, 500, txMainBtn))
        //{ isPrevMoveBtnDown = true; }
        ////
        //if (csGlobal.isMouseInTexture(mousePos, 170, 500, txMainBtn))
        //{ isNextMoveBtnDown = true; }
        //
       
        //
        
        ////
        //if (csGlobal.isMouseInTexture(mousePos, 650, 500, txMainBtn))
        //{ isBackBtnDown = true; }
        ////
        //if (csGlobal.isMouseInTexture(mousePos, 785, 500, txMainBtn))
        //{ isMovOnBtnDown = true; }

        // Handle next/return arrows with click feedback and delay logic
        if (csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrow) || 
            csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrowState[1]) ||
            csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrowState[2]))
        {
            // Prevent multiple rapid clicks - check cooldown period only for next/prev buttons
            if (isNextPrevActionInProgress || (Time.time - lastNextPrevActionTime < 0.1f))
            {
                // Still in cooldown or action in progress, ignore new clicks
                return;
            }
            // Only process if not already clicked (prevent multiple rapid clicks)
            if (!isNextArrowClicked)
            {
                isNextBtnDown = true;
                isNextArrowClicked = true;
                isNextPrevActionInProgress = true; // Set flag to prevent multiple clicks
                clickTime = Time.time; // Record click time for delayed execution
            }
            return;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrow) || 
                 csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrowState[1]) ||
                 csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrowState[2]))
        {
            // Prevent multiple rapid clicks - check cooldown period only for next/prev buttons
            if (isNextPrevActionInProgress || (Time.time - lastNextPrevActionTime < 0.3f))
            {
                // Still in cooldown or action in progress, ignore new clicks
                return;
            }
            // Only process if not already clicked (prevent multiple rapid clicks)
            if (!isReturnArrowClicked)
            {
                isReturnBtnDown = true;
                isReturnArrowClicked = true;
                isNextPrevActionInProgress = true; // Set flag to prevent multiple clicks
                clickTime = Time.time; // Record click time for delayed execution
            }
            return;
        }
        if (isSetSel == true)
        {
            if (m_probType == PROB_YES_NO)
            {
                // Check clicks on individual choice buttons for Yes/No
                if (csGlobal.isMouseInTexture(mousePos, 443, 374, txChoiceBtn1) || 
                    csGlobal.isMouseInTexture(mousePos, 443, 374, txChoiceBtn1Focus))
                {
                    // Button 1 (Yes/○) clicked
                    clickedChoiceButtonIndex = 0;
                    clickTime = Time.time; // Record click time for delayed execution
                    return;
                }
                else if (csGlobal.isMouseInTexture(mousePos, 443, 450, txChoiceBtn2) || 
                         csGlobal.isMouseInTexture(mousePos, 443, 450, txChoiceBtn2Focus))
                {
                    // Button 2 (No/×) clicked
                    clickedChoiceButtonIndex = 1;
                    clickTime = Time.time; // Record click time for delayed execution
                    return;
                }
            }
            else if (m_probType == PROB_SPEC_TYPE)
            {
                // Check clicks on individual choice buttons for stone type
                if (csGlobal.isMouseInTexture(mousePos, 443, 318, txChoiceBtn1) || 
                    csGlobal.isMouseInTexture(mousePos, 443, 318, txChoiceBtn1Focus))
                {
                    // Button 1 clicked
                    clickedChoiceButtonIndex = 0;
                    clickTime = Time.time; // Record click time for delayed execution
                    return;
                }
                else if (csGlobal.isMouseInTexture(mousePos, 443, 387, txChoiceBtn2) || 
                         csGlobal.isMouseInTexture(mousePos, 443, 387, txChoiceBtn2Focus))
                {
                    // Button 2 clicked
                    clickedChoiceButtonIndex = 1;
                    clickTime = Time.time; // Record click time for delayed execution
                    return;
                }
                else if (csGlobal.isMouseInTexture(mousePos, 443, 456, txChoiceBtn3) || 
                         csGlobal.isMouseInTexture(mousePos, 443, 456, txChoiceBtn3Focus))
                {
                    // Button 3 clicked
                    clickedChoiceButtonIndex = 2;
                    clickTime = Time.time; // Record click time for delayed execution
                    return;
                }
            }
            else
            {
                // For PROB_DIGIT, keep the old toggle button behavior
                if (csGlobal.isMouseInTexture(mousePos, 443, 384, txScrollUp))
                {
                    isUpBtnDown = true;
                }
                else if (csGlobal.isMouseInTexture(mousePos, 443, 450, txScrollDown))
                {
                    isDownBtnDown = true;
                }
            }
        }
        if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
        {
            if (csGlobal.nStatus != csGlobal.TR1_SolveProb)
                return;
            //if (m_probType == PROB_DIGIT)
            //{
            //    Debug.Log("PROB_DIGIT");
            //    if (Input.GetKeyDown(csKeyCode.KEY_LEFT))
            //    {
            //        pressTime = Time.time;
            //        responseTime = Time.time;
            //        OnSelDown(10);
            //        if (m_nAnsSelCursor <= 0)
            //            txScrollDown = csGlobal.instance.txScrollDown3;
            //        else
            //            txScrollDown = csGlobal.instance.txScrollDown2;
            //        txScrollUp = csGlobal.instance.txScrollUp1;
            //    }
            //    if (Input.GetKey(csKeyCode.KEY_LEFT))
            //    {
            //        if (Time.time - pressTime < csGlobal.downReadyInterval)
            //            return;
            //        if (Time.time - responseTime < csGlobal.responseInterval)
            //            return;
            //        responseTime = Time.time;
            //        OnSelDown(10);
            //        if (m_nAnsSelCursor <= 0)
            //            txScrollDown = csGlobal.instance.txScrollDown3;
            //        else
            //            txScrollDown = csGlobal.instance.txScrollDown2;
            //        txScrollUp = csGlobal.instance.txScrollUp1;
            //    }
            //    if (Input.GetKeyDown(csKeyCode.KEY_RIGHT))
            //    {
            //        pressTime = Time.time;
            //        responseTime = Time.time;
            //        OnSelUp(10);
            //        if (m_nAnsSelCursor >= nLimit)
            //            txScrollUp = csGlobal.instance.txScrollUp3;
            //        else
            //            txScrollUp = csGlobal.instance.txScrollUp2;
            //        txScrollDown = csGlobal.instance.txScrollDown1;
            //    }
            //    if (Input.GetKey(csKeyCode.KEY_RIGHT))
            //    {
            //        if (Time.time - pressTime < csGlobal.downReadyInterval)
            //            return;
            //        if (Time.time - responseTime < csGlobal.responseInterval)
            //            return;
            //        responseTime = Time.time;
            //        OnSelUp(10);
            //        if (m_nAnsSelCursor >= nLimit)
            //            txScrollUp = csGlobal.instance.txScrollUp3;
            //        else
            //            txScrollUp = csGlobal.instance.txScrollUp2;
            //        txScrollDown = csGlobal.instance.txScrollDown1;
            //    }
            //}
            if (isUpBtnDown)
            {
                pressTime = Time.time;
                responseTime = Time.time;
                OnSelUp(1);
                if (m_nAnsSelCursor >= nLimit)
                    txScrollUp = csGlobal.instance.txScrollUp3;
                else
                    txScrollUp = csGlobal.instance.txScrollUp2;
                txScrollDown = csGlobal.instance.txScrollDown1;
            }
            //if (Input.GetKeyUp(csKeyCode.KEY_UP))
            //{
            //    if (m_nAnsSelCursor >= nLimit)
            //        txScrollUp = csGlobal.instance.txScrollUp3;
            //    else
            //        txScrollUp = csGlobal.instance.txScrollUp1;
            //}
            //if (Input.GetKey(csKeyCode.KEY_UP))
            //{
            //    if (Time.time - pressTime < csGlobal.downReadyInterval)
            //        return;
            //    if (Time.time - responseTime < csGlobal.responseInterval)
            //        return;
            //    responseTime = Time.time;
            //    OnSelUp(1);

            //}
            //if (Input.GetKeyUp(csKeyCode.KEY_DOWN))
            //{
            //    if (m_nAnsSelCursor <= 0)
            //        txScrollDown = csGlobal.instance.txScrollDown3;
            //    else
            //        txScrollDown = csGlobal.instance.txScrollDown1;
            //}
            if (isDownBtnDown)
            {
                pressTime = Time.time;
                responseTime = Time.time;
                OnSelDown(1);
                if (m_nAnsSelCursor <= 0)
                    txScrollDown = csGlobal.instance.txScrollDown3;
                else
                    txScrollDown = csGlobal.instance.txScrollDown2;
                txScrollUp = csGlobal.instance.txScrollUp1;
            }
            //if (Input.GetKey(csKeyCode.KEY_DOWN))
            //{
            //    if (Time.time - pressTime < csGlobal.downReadyInterval)
            //        return;
            //    if (Time.time - responseTime < csGlobal.responseInterval)
            //        return;
            //    responseTime = Time.time;
            //    OnSelDown(1);
            //}

        }
        else
        {
            if (csGlobal.nStatus != csGlobal.TR1_SolveProb)
                return;

            //if (Input.GetKeyDown(csKeyCode.KEY_LEFT))
            //{
            //    pressTime = Time.time;
            //    responseTime = Time.time;
            //    OnMove(MOVE_LEFT);
            //}
            //if (Input.GetKey(csKeyCode.KEY_LEFT))
            //{
            //    if (Time.time - pressTime < csGlobal.downReadyInterval)
            //        return;
            //    if (Time.time - responseTime < csGlobal.responseInterval)
            //        return;
            //    responseTime = Time.time;
            //    OnMove(MOVE_LEFT);
            //}
            //if (Input.GetKeyDown(csKeyCode.KEY_RIGHT))
            //{
            //    pressTime = Time.time;
            //    responseTime = Time.time;
            //    OnMove(MOVE_RIGHT);
            //}

            //if (Input.GetKeyDown(csKeyCode.KEY_UP))
            //{
            //    Debug.Log("2");
            //    pressTime = Time.time;
            //    responseTime = Time.time;
            //    OnMove(MOVE_UP);
            //}

            //if (Input.GetKeyDown(csKeyCode.KEY_DOWN))
            //{
            //    pressTime = Time.time;
            //    responseTime = Time.time;
            //    OnMove(MOVE_DOWN);
            //}
            //if (Input.GetKey(csKeyCode.KEY_RIGHT))
            //{
            //    if (Time.time - pressTime < csGlobal.downReadyInterval)
            //        return;
            //    if (Time.time - responseTime < csGlobal.responseInterval)
            //        return;
            //    responseTime = Time.time;
            //    OnMove(MOVE_RIGHT);
            //}

            //if (Input.GetKey(csKeyCode.KEY_UP))
            //{
            //    if (Time.time - pressTime < csGlobal.downReadyInterval)
            //        return;
            //    if (Time.time - responseTime < csGlobal.responseInterval)
            //        return;
            //    responseTime = Time.time;
            //    OnMove(MOVE_UP);
            //}

            //if (Input.GetKey(csKeyCode.KEY_DOWN))
            //{
            //    if (Time.time - pressTime < csGlobal.downReadyInterval)
            //        return;
            //    if (Time.time - responseTime < csGlobal.responseInterval)
            //        return;
            //    responseTime = Time.time;
            //    OnMove(MOVE_DOWN);
            //}
            if(csGlobal.isMouseInTexture(mousePos, 0, 0, txBoard))
            {
                isBoardDown = true;
                for(int i = 0; i < m_nBoardSize; i++)
                {
                    for (int j = 0; j < m_nBoardSize; j++)
                    {
                        Vector2 rect = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, i, j);
                        int scaleRate = 4;
                        if (m_nBoardSize == 19)
                            scaleRate = 8;
                        if (csGlobal.isMouseInTexture(mousePos, rect.x - txCursor.width / scaleRate, rect.y - txCursor.height / scaleRate, txCursor))//csc scale
                        {
                            m_nCurX = i;
                            m_nCurY = j;
                            m_ptCursor = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, m_nCurX, m_nCurY);
                            m_bMoveCursor = false;
                        }
                    }
                }
            }
        }

        
    }
    private void OnMouseMove(Vector2 mousePos)
    {
        // Disable OnMouseMove actions for next/prev buttons when using delayed click system
        // This prevents multiple rapid executions when mouse moves while button is held
        if (isNextArrowClicked || isReturnArrowClicked || isNextPrevActionInProgress)
        {
            // Button click is being processed with delay, don't execute here
            return;
        }
        
        // Keep the old behavior for other cases (if needed)
        // But disable for next/return arrows to prevent multiple steps
        /*
        if (isNextBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrow))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                    //csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    OnListNext();
                    break;
            }
            return;
        }
        else if (isReturnBtnDown && csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrow))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                    //csGlobal.SoundEffect(csGlobal.SOUND_DOWN);
                    OnListPrev();
                    break;
            }
            return;
        }
        */
        if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
        {
            if (csGlobal.nStatus != csGlobal.TR1_SolveProb)
                return;

            // Only handle toggle button hold/repeat for PROB_DIGIT
            // PROB_YES_NO and PROB_SPEC_TYPE use individual buttons (handled in mouse down)
            if (m_probType == PROB_DIGIT)
            {
                if (isSetSel && isUpBtnDown && csGlobal.isMouseInTexture(mousePos, 443, 384, txScrollUp))
                {
                    if (Time.time - pressTime < csGlobal.downReadyInterval)
                        return;
                    if (Time.time - responseTime < csGlobal.responseInterval)
                        return;
                    responseTime = Time.time;
                    OnSelUp(1);
                }
                if (isSetSel && isDownBtnDown && csGlobal.isMouseInTexture(mousePos, 443, 450, txScrollDown))
                {
                    if (Time.time - pressTime < csGlobal.downReadyInterval)
                        return;
                    if (Time.time - responseTime < csGlobal.responseInterval)
                        return;
                    responseTime = Time.time;
                    OnSelDown(1);
                }
            }
            
        }
        else
        {
            if (csGlobal.nStatus != csGlobal.TR1_SolveProb)
                return;

            if (isBoardDown && csGlobal.isMouseInTexture(mousePos, 0, 0, txBoard))
            {
                for (int i = 0; i < m_nBoardSize; i++)
                {
                    for (int j = 0; j < m_nBoardSize; j++)
                    {
                        Vector2 rect = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, i, j);
                        int scaleRate = 4;
                        if (m_nBoardSize == 19)
                            scaleRate = 8;
                        if (isBoardDown && csGlobal.isMouseInTexture(mousePos, rect.x - txCursor.width / scaleRate, rect.y - txCursor.height / scaleRate, txCursor))//csc scale
                        {
                            m_nCurX = i;
                            m_nCurY = j;
                            m_ptCursor = csGlobal.ConvertCursorOfPos_Logic2Real(m_nBoardSize, m_nCurX, m_nCurY);
                            m_bMoveCursor = false;
                        }
                    }
                }
            }
        }
    }
    private void HandleMouseUp(Vector2 mousePos)
    {
        // Mouse up is now handled by delayed execution - just reset flags if mouse is released outside button
        // The actual button actions will be executed after 0.1 seconds in ExecuteDelayedButtonAction
        if (isMenuBtnDown && !csGlobal.isMouseInTexture(mousePos, 889, 13, txBtnMenu) && 
            !csGlobal.isMouseInTexture(mousePos, 889, 13, txBtnMenuFocus))
        {
            // Mouse released outside button, cancel click
            isMenuBtnClicked = false;
            isMenuBtnDown = false;
            clickTime = 0f;
        }
        if (isAnswerBtnDown && !csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtn) && 
            !csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtnFocus))
        {
            isAnswerBtnClicked = false;
            isAnswerBtnDown = false;
            clickTime = 0f;
        }
        if (isUndoBtnDown && !csGlobal.isMouseInTexture(mousePos, 811, 492, txMainBtn) && 
            !csGlobal.isMouseInTexture(mousePos, 811, 492, txMainBtnFocus))
        {
            isUndoBtnClicked = false;
            isUndoBtnDown = false;
            clickTime = 0f;
        }
        if (isNextBtnDown && !csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrow) && 
            !csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrowState[1]) &&
            !csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrowState[2]))
        {
            isNextArrowClicked = false;
            isNextBtnDown = false;
            isNextPrevActionInProgress = false; // Clear flag when mouse released outside
            clickTime = 0f;
        }
        if (isReturnBtnDown && !csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrow) && 
            !csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrowState[1]) &&
            !csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrowState[2]))
        {
            isReturnArrowClicked = false;
            isReturnBtnDown = false;
            isNextPrevActionInProgress = false; // Clear flag when mouse released outside
            clickTime = 0f;
        }
        if (clickedChoiceButtonIndex >= 0)
        {
            // Check if mouse is still over the clicked choice button
            bool stillOverButton = false;
            if (m_probType == PROB_YES_NO)
            {
                if (clickedChoiceButtonIndex == 0)
                    stillOverButton = csGlobal.isMouseInTexture(mousePos, 443, 374, txChoiceBtn1) || 
                                     csGlobal.isMouseInTexture(mousePos, 443, 374, txChoiceBtn1Focus);
                else if (clickedChoiceButtonIndex == 1)
                    stillOverButton = csGlobal.isMouseInTexture(mousePos, 443, 450, txChoiceBtn2) || 
                                     csGlobal.isMouseInTexture(mousePos, 443, 450, txChoiceBtn2Focus);
            }
            else if (m_probType == PROB_SPEC_TYPE)
            {
                if (clickedChoiceButtonIndex == 0)
                    stillOverButton = csGlobal.isMouseInTexture(mousePos, 443, 318, txChoiceBtn1) || 
                                     csGlobal.isMouseInTexture(mousePos, 443, 318, txChoiceBtn1Focus);
                else if (clickedChoiceButtonIndex == 1)
                    stillOverButton = csGlobal.isMouseInTexture(mousePos, 443, 387, txChoiceBtn2) || 
                                     csGlobal.isMouseInTexture(mousePos, 443, 387, txChoiceBtn2Focus);
                else if (clickedChoiceButtonIndex == 2)
                    stillOverButton = csGlobal.isMouseInTexture(mousePos, 443, 456, txChoiceBtn3) || 
                                     csGlobal.isMouseInTexture(mousePos, 443, 456, txChoiceBtn3Focus);
            }
            if (!stillOverButton)
            {
                clickedChoiceButtonIndex = -1;
                clickTime = 0f;
            }
        }
        
        // Reset button down flags (but keep clicked flags for visual feedback)
        if (isMenuBtnDown || isAnswerBtnDown || isUndoBtnDown || isNextBtnDown || isReturnBtnDown)
        {
            // Don't reset here - let ExecuteDelayedButtonAction handle it after delay
        }
        ////
        //if (isBackBtnDown && csGlobal.isMouseInTexture(mousePos, 650, 500, txMainBtn))
        //{
        //    resetMainBtnFlag();
        //    return;
        //}
        ////
        //if (isMovOnBtnDown && csGlobal.isMouseInTexture(mousePos, 785, 500, txMainBtn))
        //{
        //    resetMainBtnFlag();
        //    return;
        //}

        //up, down select
        if (isUpBtnDown || isDownBtnDown)
        {
            if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
            {
                if (csGlobal.nStatus != csGlobal.TR1_SolveProb)
                    return;
                if (csGlobal.nStatus == csGlobal.TR1_SolveProb)
                {
                    // Only handle toggle button state updates for PROB_DIGIT
                    // PROB_YES_NO and PROB_SPEC_TYPE use individual buttons
                    if (m_probType == PROB_DIGIT)
                    {
                        if (isSetSel && isUpBtnDown && csGlobal.isMouseInTexture(mousePos, 443, 384, txScrollUp))
                        {
                            if (m_nAnsSelCursor >= nLimit)
                                txScrollUp = csGlobal.instance.txScrollUp3;
                            else
                                txScrollUp = csGlobal.instance.txScrollUp1;

                        }

                        if (isSetSel && isDownBtnDown && csGlobal.isMouseInTexture(mousePos, 443, 450, txScrollDown))
                        {
                            if (m_nAnsSelCursor <= 0)
                                txScrollDown = csGlobal.instance.txScrollDown3;
                            else
                                txScrollDown = csGlobal.instance.txScrollDown1;
                        }
                    }
                }
            }
            else
            {
                //if (csGlobal.nStatus != csGlobal.TR1_SolveProb)
                //    return;

                //if (isUpBtnDown && csGlobal.isMouseInTexture(mousePos, 743, 364, txScrollUp))
                //{
                //    if (Time.time - pressTime < csGlobal.downReadyInterval)
                //        return;
                //    if (Time.time - responseTime < csGlobal.responseInterval)
                //        return;
                //    responseTime = Time.time;
                //    OnMove(MOVE_UP);
                //}

                //if (isDownBtnDown && csGlobal.isMouseInTexture(mousePos, 743, 450, txScrollDown))
                //{
                //    if (Time.time - pressTime < csGlobal.downReadyInterval)
                //        return;
                //    if (Time.time - responseTime < csGlobal.responseInterval)
                //        return;
                //    responseTime = Time.time;
                //    OnMove(MOVE_DOWN);
                //}
            }
        }
        //left, right select problem
        else if (isNextBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrow))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:

                    if (csCommon.instance.m_nCurProb == csCommon.instance.m_nCurProbSize - 1)
                        txNextArrow = txNextArrowState[2];
                    else
                        txNextArrow = txNextArrowState[0];
                    break;
            }
            resetMainBtnFlag();
            return;
        }
        else if (isReturnBtnDown && csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrow))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                    if (csCommon.instance.m_nCurProb == 0)
                        txReturnArrow = txReturnArrowState[2];
                    else
                        txReturnArrow = txReturnArrowState[0];
                    break;
            }
            resetMainBtnFlag();
            return;
        }
        else//click screen
        {
            
            //Debug.Log("csGlobal.nStatus:" + csGlobal.nStatus);
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_DisplayProb:
                    csGlobal.SetStatus(csGlobal.TR1_SolveProb);
                    OnSolveProblem();
                    //OnOk(Vector2.one);
                    break;
                case csGlobal.TR1_SolveProb:

                    if (m_probType == PROB_YES_NO || m_probType == PROB_DIGIT || m_probType == PROB_SPEC_TYPE)
                    {
                        //Debug.Log("csGlobal.nStatus:" + csGlobal.nStatus);
                        
                        // Only trigger OnSetSel if click is on a button (button clicks are handled in ExecuteDelayedButtonAction)
                        // For PROB_DIGIT, keep the old behavior (click anywhere to toggle)
                        // For PROB_YES_NO and PROB_SPEC_TYPE, button clicks are handled in ExecuteDelayedButtonAction,
                        // so don't call OnSetSel() here (which would trigger for clicks anywhere)
                        if (m_probType == PROB_DIGIT)
                        {
                            OnSetSel();
                        }
                        // PROB_YES_NO and PROB_SPEC_TYPE button clicks are handled in ExecuteDelayedButtonAction,
                        // so we don't call OnSetSel() here to prevent triggering events for clicks outside buttons
                    }
                    else if (m_nCurX >= 0)
                    {
                        if (isVisibleCursor == true)
                        {
                            if (m_bMoveCursor == false)
                            {
                                if (m_nProbStatus == STATUS_NONE)
                                {
                                    if (m_nTimerChangeTurn >= 0)
                                        break;//FirstSun  return;
                                }
                                if (isBoardDown)//FirstSun
                                {
                                    Vector2 pt = getPos_Logic2Real(m_nBoardSize, m_nCurX, m_nCurY);
                                    OnOk(pt);
                                }
                            }
                        }
                    }

                    break;
                case csGlobal.TR1_Correct:
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    csGlobal.SoundEffect(csGlobal.SOUND_SET);
                    NextProblemAndTheme();
                    m_nGuideGroup = 1;
                    SetTitleText();
                    SetGuide();
                    SetMesWnd(MES_OPEN);
                    CheckInterface();
                    break;
                case csGlobal.TR1_Incorrect:
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    onCancel();
                    break;
                case csGlobal.TR1_AnswerProb:
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    onCancel();
                    break;
                case csGlobal.ClearLastProb:
                    GotoMainMenu();
                    break;
            }
        }

        resetMainBtnFlag();
    }
    
    private void ExecuteDelayedButtonAction()
    {
        // Execute button actions after 0.1 second delay
        if (isMenuBtnClicked)
        {
            isMenuBtnClicked = false;
            isMenuBtnDown = false;
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                case csGlobal.ClearLastProb:
                    GotoMenu();
                    break;
            }
            return;
        }
        
        if (isAnswerBtnClicked)
        {
            isAnswerBtnClicked = false;
            isAnswerBtnDown = false;
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_Incorrect:
                    OnShowAnswer();
                    csGlobal.SetStatus(csGlobal.TR1_AnswerProb);
                    break;
            }
            return;
        }
        
        if (isUndoBtnClicked)
        {
            isUndoBtnClicked = false;
            isUndoBtnDown = false;
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_SolveProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_Incorrect:
                case csGlobal.ClearLastProb:
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    onCancel();
                    break;
            }
            return;
        }
        
        if (isNextArrowClicked)
        {
            isNextArrowClicked = false;
            isNextBtnDown = false;
            isNextPrevActionInProgress = false; // Clear flag
            lastNextPrevActionTime = Time.time; // Record execution time for cooldown
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    OnListNext();
                    if (csCommon.instance.m_nCurProb == csCommon.instance.m_nCurProbSize - 1)
                        txNextArrow = txNextArrowState[2];
                    else
                        txNextArrow = txNextArrowState[0];
                    txReturnArrow = txReturnArrowState[0];
                    break;
            }
            return;
        }
        
        if (isReturnArrowClicked)
        {
            isReturnArrowClicked = false;
            isReturnBtnDown = false;
            isNextPrevActionInProgress = false; // Clear flag
            lastNextPrevActionTime = Time.time; // Record execution time for cooldown
            switch (csGlobal.nStatus)
            {
                case csGlobal.TR1_AnswerProb:
                case csGlobal.TR1_Correct:
                case csGlobal.TR1_DisplayProb:
                case csGlobal.TR1_Incorrect:
                case csGlobal.TR1_SolveProb:
                case csGlobal.ClearLastProb:
                    OnListPrev();
                    if (csCommon.instance.m_nCurProb == 0)
                        txReturnArrow = txReturnArrowState[2];
                    else
                        txReturnArrow = txReturnArrowState[0];
                    txNextArrow = txNextArrowState[0];
                    csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
                    break;
            }
            return;
        }
        
        if (clickedChoiceButtonIndex >= 0)
        {
            int buttonIndex = clickedChoiceButtonIndex;
            clickedChoiceButtonIndex = -1;
            m_nAnsSelCursor = buttonIndex;
            OnSetSel();
            return;
        }
    }


}
