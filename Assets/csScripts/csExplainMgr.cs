using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;
using System.Timers;
using IgoGame;
public class csExplainMgr : MonoBehaviour {

    public GameObject BgAudioSource;
    public AudioClip BgAudioClip;

    public GameObject MainMenu;
    public GameObject m_Title = null;
    public GameObject DlgMenu = null;
    public GameObject m_Caption;
    public GameObject guideObj;

    int m_nAlpha;

    Timer timer = new Timer();
    Texture txBoard;
    Texture txBS;
    Texture txWS;
    Texture[] txBNum = new Texture[41];
    Texture[] txWNum = new Texture[41];
    Texture txBMark;
    Texture txWMark;
    Texture[] txBText = new Texture[8];
    Texture[] txWText = new Texture[8];
    Texture txUp, txDown, txLeft, txRight;
    Texture[] txMark = new Texture[3];
    Texture txNigiri;
    Texture txChara;
    Texture txCharaMouth;
    Texture txKifu;
    bool isDrawCharaMouth = true;
    Texture txMesWnd;
    Vector2 ptMesWnd = Vector2.one;
    float alpha_MesWnd;
    Texture txMask;

	public Text textTitle0;
	public Text textTitle0_shadow;
	public Text textTitle1;
	public Text textTitle1_shadow;
	public Text textTitle2;
	public Text textTitle2_shadow;
    
	float s_width, s_height, s_scaleW, s_scaleH;

    GUIStyle style;
    
    bool bShowMesWnd;
    public const int
        TE_ANIMATION = 0,
        TE_DRAW_EXPLAIN = 1,
        TMS_DRAW_EXPLAIN = 2,
        TE_ONOFF = 2,
        TMS_ONOFF = 20;

    public const int
		MAX_BOARD_CHANGE_COUNT	= 50,//150,
		MAX_MOVE_COUNT			= 180;//200;

    public const byte
		EMPTY_MARK			= 0,
		BLACK_STONE			= 1,
		WHITE_STONE			= 2,
		BLACK_LAND			= 3,
		WHITE_LAND			= 4,
		BLACK_STONELAND		= 5,
		WHITE_STONELAND		= 6,
		BLACK_STONETRI		= 7,
		WHITE_STONETRI		= 8,
		POINT_MARK			= 9,
		CHAR_JPN_A			= 10,
		CHAR_JPN_I			= 11,
		CHAR_JPN_U			= 12,
		CHAR_EN_A			= 13,
		CHAR_EN_B			= 14,
		CHAR_EN_X			= 15;

    public const int
		ADD_BLACK_CIRCLE	= 0x10,
		ADD_WHITE_CIRCLE	= 0x20,
		ADD_DOWN_ARROW		= 0x30,
		ADD_LEFT_ARROW		= 0x40,
		ADD_UP_ARROW		= 0x50,
		ADD_RIGHT_ARROW		= 0x60,
		ADD_DL_ARROW		= 0x70,
		ADD_LU_ARROW		= 0x80,
		ADD_UR_ARROW		= 0x90,
		ADD_RD_ARROW		= 0xA0,
		ADD_RDL_ARROW		= 0xB0,
		ADD_DLU_ARROW		= 0xC0,
		ADD_LUR_ARROW		= 0xD0,
		ADD_URD_ARROW		= 0xE0,
		ADD_DLUR_ARROW		= 0xF0;
	
    public const byte
		IMG_EMPTY_MARK		= 0xFF,
		IMG_BLACK_STONE		= 0x13,
		IMG_WHITE_STONE		= 0x14,
		IMG_BLACK_LAND		= 0x15,
		IMG_WHITE_LAND		= 0x16,
		IMG_BLACK_STONELAND	= 0x17,
		IMG_WHITE_STONELAND	= 0x18,
		IMG_BLACK_STONETRI	= 0x19,
		IMG_WHITE_STONETRI	= 0x1a,
		IMG_CHAR_JPN_A		= 0x1b,
		IMG_CHAR_JPN_I		= 0x1c,
		IMG_CHAR_JPN_U		= 0x1d,
		IMG_CHAR_EN_A		= 0x1e,
		IMG_CHAR_EN_B		= 0x1f,
		IMG_CHAR_EN_X		= 0x20,
		IMG_POINT_MARK		= 0x21,
		IMG_BLACK_CIRCLE	= 0x22,
		IMG_WHITE_CIRCLE	= 0x23,
		IMG_DOWN_ARROW		= 0x24,
		IMG_LEFT_ARROW		= 0x25,
		IMG_UP_ARROW		= 0x26,
		IMG_RIGHT_ARROW		= 0x27,
		IMG_2MOK			= 0x67,
		IMG_4MOK			= 0x68,
		IMG_5MOK			= 0x69,
		IMG_6MOK			= 0x6a,
		IMG_AMARK			= 0x6b,
		IMG_BMARK			= 0x6c,
		IMG_CMARK			= 0x6d,
		IMG_DMARK			= 0x6e,
		IMG_EMARK			= 0x6f,
		IMG_FMARK			= 0x70;

    public const byte
		FACE_DOWN	= 0,
		FACE_LEFT	= 1,
		FACE_FRONT	= 2;

    public const int
		ADD_DOWN_ANI 	= 0x4000,
		ADD_UP_ANI		= 0x8000;

    public const byte
		WINDOW_NONE		= 0,
		WINDOW_CONTINUE = 1,
		WINDOW_OPEN		= 2,
		WINDOW_CLOSE	= 3;

    public class SCREEN_INFO
    {
        public int nFaceDirection;
        public int nWindowStatus;
        public int nBoardSize;
        public int nBoardChangeCount;
        public int nContinueScreen;
        public int nKifuReplay;
        public int nATStatus;

        public void init()
        {
            nFaceDirection = 0;
            nWindowStatus = 0;
            nBoardSize = 0;
            nBoardChangeCount = 0;
            nContinueScreen = 0;
            nKifuReplay = 0;
            nATStatus = 0;
        }
    };

    public class MOVE_INFO
    {
        public byte byXPos;
        public byte byYPos;
        public short wKind;

        public void init()
        {
            byXPos = 0;
            byYPos = 0;
            wKind = 0;
        }
    };

    public const byte
		BOARD_INDEX_19		= 0,
		BOARD_INDEX_13		= 1,
		BOARD_INDEX_09		= 2,
		BOARD_INDEX_06		= 3;

    public const int SPEED_ANIM = 20;
	public const int SPEED_KIFU = 20;

    private int m_nAction;
    private int m_nFrame;
    private int m_nAlp;

    int g_nKifuPlaySpeed;
    int g_nAnimSpeed;
    bool g_bPutStone;

    int m_nAniSpeak; //Animate Frame -1:none animate, 0 >= animate frame
    int m_nAniMesWndOn;
    int m_nAniMesWndOff;

    int m_nTIAni; //timer Interval frame
    int m_nTCAni; //timer count frame
    int m_nTITxt;
    int m_nTCTxt;
    int m_nTIOnOff;
    int m_nTCOnOff;

	byte[] m_ExplainDatBuf = null;
	byte[] m_ExplainTxtBuf = null;
	byte[] m_ExplainTxtBufNew = null;
	byte[] byCaption = null;
	byte[] byExplain = null;
    //Game
	int			m_nScreenCount;
	int[]		m_narrayMoveCount = new int[MAX_BOARD_CHANGE_COUNT];
	SCREEN_INFO m_stScreenInfo = new SCREEN_INFO();
	MOVE_INFO[,]	m_stMoveInfo = new MOVE_INFO[MAX_BOARD_CHANGE_COUNT, MAX_MOVE_COUNT];
	string[]		m_sTitle = new string[3];
	string		m_sCaption;
    string[]    m_sSubTitle = new string[2];
	string		m_sExplain;
	string		m_sText;
	string[] 	strTemp = new string[2];

	int			m_nTextAlpha;
	
	int			m_nCurScreenIndex;
	int			m_nCurChangeIndex;
	int			m_nCurBoardSize;

    short[,]	m_wBoard = new short[19, 19];

    bool m_bDown;
    bool m_bAnimationStatus;
    int m_nOpenClose;
    int m_nExplainLenth;
    int m_nDrawExplainEndIndex;
    bool m_bAniStone;
    bool m_bDrawExplain;
    bool m_bInit;

    int m_nLoadedBoardSize;
    int m_nShowAnimate;

    bool m_bTimerEnable;
    int m_nTimerLongTouch;
    int m_nLongTouchKind;

    private bool m_bUIEnable;

    private bool m_bNowTimer = false;
    private bool m_bDraw = false;
    private bool m_bLoadingMark = false;

    bool isTimer = false;
    float timerInterval;
    float lastTime;
    float pressTime;

    //FirstSun
    Texture txBtnClose;
    Texture txBtnCloseFocuse;

    Texture txBtnMenu;
    Texture txBtnMenuFocus;

    Texture txBtnPrevMove;
    Texture txBtnNextMove;
    //Texture txBtnAnswer;
    //Texture txBtnUndo;
    Texture txBtnBack;
    Texture txBtnMovOn;
    Texture txMainBtn;
    Texture txMainBtnFocus;
    bool isMenuBtnDown = false;
    bool isPrevMoveBtnDown = false;
    bool isNextMoveBtnDown = false;
    //bool isAnswerBtnDown = false;
    //bool isUndoBtnDown = false;
    bool isBackBtnDown = false;
    bool isMovOnBtnDown = false;
    bool isCloseBtnDown = false;
    // Use this for initialization
    void Start () {
        // OnActive();
    }
    public void OnActive()
    {
        csGlobal.SetStatus(csGlobal.EX1_ExplainScene);
        createBackground();
        InitializeGame();
        OnShowWindow();
    }
    void OnDestory()
    {
    }
    // Update is called once per frame
    void Update()	
    {
		//< No.270	
		csGuide guide = guideObj.GetComponent<csGuide>();
		if ( guide.isLoadingStatus /*&& (csGlobal.isWaitingIn == false)*/) {
			guide.isLoadingStatus = false;
			guide.KillTimer_Load ();
		}
		//>
	
        if (Time.frameCount % 40 == 0)
        {
            GC.Collect(); 
        }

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

        if (csGlobal.isWaitingOut == true)
        {
            csGlobal.colorOut.a = (csGlobal.inverval_SceneJump - (Time.time - csGlobal.lastTime)) / (csGlobal.inverval_SceneJump);
            return;
        }
        if (csGlobal.isWaitingIn == true)
        {
            csGlobal.colorOut.a = (Time.time - csGlobal.lastTime) / (csGlobal.inverval_SceneJump);
            return;
        }

        if (DlgMenu.activeSelf == true)
        {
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
        
        ProcessGuide();
    }
    void GotoMenuDialog()
    {
        csGlobal.SetStatus(csGlobal.EX1_Menu);
        csGlobal.SoundEffect(csGlobal.SOUND_MENUOPEN);
        csDialog.nDlgType = csGlobal.EXBRANCH;
        csDialog.eventReceiver = gameObject;
        DlgMenu.SetActive(true);
    }
    void ProcessGuide()
    {
		if (csSaveData.instance.getIsAutoSaving ())
			return;

        // Enable mouse input for COMN scene
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            if (Time.frameCount % 10 == 0) // Log every 10 frames to avoid spam
            {
                Debug.Log($"csExplainMgr: Mouse button down at position: {mousePos}");
            }
            OnMouseDown(mousePos);
        }
        if (Input.GetMouseButtonUp(0))
        {
            Vector2 mousePos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            if (Time.frameCount % 10 == 0)
            {
                Debug.Log($"csExplainMgr: Mouse button up at position: {mousePos}");
            }
            OnMouseUp(mousePos);
        }

        //start
        if (InputManager.Instance.IsTrigger(BTN.START))//switch plus
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_ExplainScene:
                case csGlobal.EX1_Kifu:
                    GotoMenuDialog();
                    break;
            }
        }
        //*
        if (InputManager.Instance.IsTrigger(BTN.B))
        {
            Debug.Log($"csExplainMgr: BTN.B triggered! nStatus: {csGlobal.nStatus}");
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_ExplainScene:
                case csGlobal.EX1_Kifu:
                    Debug.Log("csExplainMgr: Calling OnCancel()");
                    OnCancel();
                    break;
                case csGlobal.EX1_Menu:
                    Debug.Log("csExplainMgr: BTN.B pressed but in EX1_Menu, ignoring");
                    break;
            }
        }
        //O
        if (InputManager.Instance.IsTrigger(BTN.A))
        {
            Debug.Log($"csExplainMgr: BTN.A triggered! nStatus: {csGlobal.nStatus}");
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_ExplainScene:
                case csGlobal.EX1_Kifu:
                    Debug.Log("csExplainMgr: Calling OnOK()");
                    OnOK();
                    break;
                case csGlobal.EX1_Menu:
                    Debug.Log("csExplainMgr: BTN.A pressed but in EX1_Menu, ignoring");
                    break;
            }
        }
        //triangle
        if (InputManager.Instance.IsTrigger(BTN.X))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_ExplainScene:
                    if (ptMesWnd.y == 360f - 3 || ptMesWnd.y == 460f - 3)
                    {
                        if (m_stScreenInfo.nWindowStatus == WINDOW_CONTINUE)
                        {
                            if (m_nShowAnimate == 0)
                            {
                                m_nShowAnimate = 1;
                                bShowMesWnd = true;
                                m_nTextAlpha = 0;
                                m_nAniMesWndOn = 0;
                            }
                            else if (m_nShowAnimate == 1)
                            {
                                m_nAniMesWndOff = 0;
                                m_nShowAnimate = 0;
                            }
                        }
                        csGlobal.SoundEffect(csGlobal.SOUND_WINDOWS);
                    }
                    
                    //bShowMesWnd = !bShowMesWnd;
                    break;
                case csGlobal.EX1_Menu:
                    break;
            }
        }
        //[] button
#if TEST_MODE
        if (Input.GetKeyDown(csKeyCode.KEY_SQUARE))
        {
            pressTime = Time.time;

        }
        if (Input.GetKey(csKeyCode.KEY_SQUARE))
        {
            if (Time.time - pressTime < 1)
                return;
            pressTime = Time.time;
            FinishExplain();
        }
#endif
        //arrow
        if (InputManager.Instance.IsTrigger(BTN.LEFT)
            || InputManager.Instance.IsTrigger(BTN.PD_L_LEFT)
            || InputManager.Instance.IsTrigger(BTN.PD_R_LEFT))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_Kifu:
                    OnKifuPrev();
                    break;
            }
        }
        if (InputManager.Instance.IsTrigger(BTN.RIGHT)
            || InputManager.Instance.IsTrigger(BTN.PD_L_RIGHT)
            || InputManager.Instance.IsTrigger(BTN.PD_R_RIGHT))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_Kifu:
                    OnKifuNext();
                    break;
            }
        }
        if (InputManager.Instance.IsTrigger(BTN.UP)
            || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
            || InputManager.Instance.IsTrigger(BTN.PD_R_UP))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_Kifu:
                    OnKifuFirst();
                    break;
            }
        }
        if (InputManager.Instance.IsTrigger(BTN.DOWN)
            || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
            || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_Kifu:
                    OnKifuLast();
                    break;
            }
        }
    }
#if TEST_MODE	
    void FinishExplain()
    {
		m_nCurScreenIndex = m_nScreenCount - 1;

        ProcContinue();
        m_nDrawExplainEndIndex = m_nExplainLenth;
        DrawExplainText();
//         if (m_nDrawExplainEndIndex < m_nExplainLenth)
//         {
//             m_nDrawExplainEndIndex = m_nExplainLenth;
//             DrawExplainText();
//         }
//         else
//         {
//             if (m_bAnimationStatus == true && m_nCurChangeIndex < m_stScreenInfo.nBoardChangeCount)
//             {
//                 m_nCurChangeIndex = m_stScreenInfo.nBoardChangeCount;
//                 killMyTimer(TE_ANIMATION);
//                 m_bAnimationStatus = false;
//                 if (m_stScreenInfo.nATStatus == 0)
//                 {
//                     setMyTimer(TE_DRAW_EXPLAIN, 0);
//                     m_bDrawExplain = true;
//                     return;
//                 }
//                 if (m_stScreenInfo.nContinueScreen == 1)
//                     ProcContinue();
// 
//                 ChangeBoardByMove();
//             }
//             else
//             {
//                 ProcContinue();
//             }
//         }
    }
#endif
    public void OnKifuPrev()
    {
        if (!isKifuPlay())
            return;

        if (m_nCurChangeIndex > 0)
        {   
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            m_nCurChangeIndex--;
            ChangeBoardByMove();
            SetGuide();
        }
        else
        {
            csGlobal.SoundEffect(csGlobal.SOUND_NO);
        }
    }
    public void OnKifuNext()
    {
        if (!isKifuPlay())
            return;

        if (m_nCurChangeIndex < (m_stScreenInfo.nBoardChangeCount - 1))
        {   
            csGlobal.SoundEffect(csGlobal.SOUND_STONE);
            m_nCurChangeIndex++;
            ChangeBoardByMove();
            SetGuide();
        }
        else
        {
            csGlobal.SoundEffect(csGlobal.SOUND_NO);
        }
    }
    public void OnKifuLast()
    {
        if (!isKifuPlay())
            return;

        if (m_nCurChangeIndex < (m_stScreenInfo.nBoardChangeCount - 1))
        {   
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            m_nCurChangeIndex = m_stScreenInfo.nBoardChangeCount - 1;
            ChangeBoardByMove();
            SetGuide();
        }
        else
        {
            csGlobal.SoundEffect(csGlobal.SOUND_NO);
            //Globals.playSE(MySoundManager.se_no);
        }
    }
    public void OnKifuFirst()
    {
        if (!isKifuPlay())
            return;

        if (m_nCurChangeIndex > 0)
        {   
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            m_nCurChangeIndex = 0;
            ChangeBoardByMove();
            //			UpdateWindow();
            SetGuide();
        }
        else
        {
            csGlobal.SoundEffect(csGlobal.SOUND_NO);
            //Globals.playSE(MySoundManager.se_no);
        }
    }
    public void OnDestroyDialog(int nChoice)
    {
        
        if (nChoice == 0)
            fromStart();
        else
        {
            GotoMainMenu();
        }

            
    }
    void createBackground()
    {
        txChara = Resources.Load<Texture>("PNG/COMN/COMN_chara_normal_1");
        txMesWnd = Resources.Load<Texture>("PNG/COMN/COMN_txt_window");
        txCharaMouth = Resources.Load<Texture>("PNG/COMN/COMN_chara_normal_4");
        txMask = Resources.Load<Texture>("PNG/COMN_mask");
        txKifu = Resources.Load<Texture>("PNG/EX-1/TR1_kihuguide");

        //csc
        txMainBtn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn");
        txMainBtnFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_cursor");
        txBtnMenu = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_menu1");
        txBtnMenuFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_menu_cursor1");

        txBtnPrevMove = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Return-one-hand");
        txBtnNextMove = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Move-one-step");
        //txBtnAnswer = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_answer");
        //txBtnUndo = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Undoing");
        txBtnBack = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Return");
        txBtnMovOn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_move-on");

        txBtnClose = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Cancel");
        txBtnCloseFocuse = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Cancel_cursor");
    }
    public void OnShowWindow()
    {
        g_nKifuPlaySpeed = SPEED_KIFU;
        m_nAction = 1;
        m_nFrame = -csCommon.TOGGLE_SPEED;
        isTimer = true;
        lastTime = Time.time;
        timerInterval = 0.02f;
        m_bTimerEnable = true;
        m_bUIEnable = false;

        SetTitle();
        if (m_bInit == false)
        {
            if (m_bAnimationStatus)
            {
                if (g_bPutStone)
                    setMyTimer(TE_ANIMATION, g_nKifuPlaySpeed);
                else
                    setMyTimer(TE_ANIMATION, g_nAnimSpeed);
            }
            if (m_bDrawExplain)
                setMyTimer(TE_DRAW_EXPLAIN, TMS_DRAW_EXPLAIN);

            setMyTimer(TE_ONOFF, TMS_ONOFF);

            DrawExplainText();
        }

        SetTitleText();
        SetBoard();
        SetMesWnd();
        SetCharacter();

        if (m_bInit)
        {
            setMyTimer(TE_ONOFF, TMS_ONOFF);

            if (m_stScreenInfo.nKifuReplay == 0)
            {
                if (m_stScreenInfo.nATStatus == 0)
                {
                    setMyTimer(TE_ANIMATION, g_nAnimSpeed);
                    m_bAnimationStatus = true;
                }
                else
                {
                    setMyTimer(TE_DRAW_EXPLAIN, TMS_DRAW_EXPLAIN);
                    m_bDrawExplain = true;
                }
            }
            m_bInit = false;
        }
    }
    public void InitializeGame() {
        int i, j;
        
        
        //csGlobal.LoadSetInfo2();
        //csGlobal.LoadSetInfo3();
        style = new GUIStyle();
        style.fontSize = 35;
        m_nTimerLongTouch = -1;
        m_nLongTouchKind = 0;
        m_nShowAnimate = 0;
        m_nLoadedBoardSize = 0;
        m_bInit = true;
        m_bDrawExplain = false;
        m_bAniStone = true;
        m_nOpenClose = 0;
        m_bAnimationStatus = false;
        m_nCurScreenIndex = 0;
        m_nCurChangeIndex = 0;
        m_nDrawExplainEndIndex = 0;
        m_nExplainLenth = 0;
        m_nScreenCount = 0;
        m_nTextAlpha = 0;
        for (i = 0; i < MAX_BOARD_CHANGE_COUNT; i++ )
        {
            m_narrayMoveCount[i] = 0;
        }
        m_stScreenInfo.init();
        for (i = 0; i < MAX_BOARD_CHANGE_COUNT; i++)
        {
            for (j = 0; j < MAX_MOVE_COUNT; j++)
            {
                m_stMoveInfo[i, j] = new MOVE_INFO();
                m_stMoveInfo[i, j].init();
            }
        }
        m_sTitle[0] = "";
        m_sTitle[1] = ""; 
		m_sTitle[2] = ""; 
        m_sExplain = "";
        m_sCaption = "";
		//< No.231 
		if ( m_sSubTitle.Length >= 1 )
			m_sSubTitle [0] = "";
		if ( m_sSubTitle.Length >= 2 )
			m_sSubTitle [1] = ""; 
		//>
        m_nAniSpeak = -1;
        m_nAniMesWndOn = -1;
        m_nAniMesWndOff = -1;

        m_nTCAni = -1;
        m_nTCTxt = -1;
        m_nTCOnOff = -1;

        g_nAnimSpeed = SPEED_ANIM;
        g_nKifuPlaySpeed = SPEED_KIFU;

        LoadFile();
		LoadExplain ();
    }
    
    public void setMyTimer(int timerKind, int timerInterval)
    {
        
        switch (timerKind)
        {
            case TE_ANIMATION:
                m_nTIAni = timerInterval;
                m_nTCAni = 0;
                break;
            case TE_DRAW_EXPLAIN:
                m_nTITxt = timerInterval;
                m_nTCTxt = 1;
                break;
            case TE_ONOFF:
                m_nTIOnOff = timerInterval;
                m_nTCOnOff = 1;
                break;
        }
        
    }
    void SetTitle()
    {
        int idx = csCommon.instance.m_nIndex[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang];
        if (idx < 0 || idx > 54)
            return;
        m_sTitle[0] = csCommon.instance.g_sTitle[idx, 0];
        m_sTitle[1] = csCommon.instance.g_sTitle[idx, 1];
        m_sTitle[2] = "";
        
		strTemp = m_sTitle[1].Split(csGlobal.separatorString, System.StringSplitOptions.RemoveEmptyEntries);
        if (strTemp.Length >= 2)
        {
            m_sTitle[1] = strTemp[0];
            m_sTitle[2] = strTemp[1];
        }

		// DrawTitle ();
    }
    void DrawExplainText()
    {
        m_sExplain = m_sText.Substring(0, m_nDrawExplainEndIndex);
    }
    void SetTitleText() { }
    void SetBoard()
    {
        if (m_nLoadedBoardSize == m_nCurBoardSize)
            return;
        
        switch (m_nCurBoardSize)
        {
            case 6:
                txBoard = Resources.Load<Texture>("PNG/board/COMN_board6");
                break;
            case 9:
                txBoard = Resources.Load<Texture>("PNG/board/COMN_board9");
                break;
            case 13:
                txBoard = Resources.Load<Texture>("PNG/board/COMN_board19trim");
                break;
            default:
                txBoard = Resources.Load<Texture>("PNG/board/COMN_board19");
                break;
        }
        m_bLoadingMark = true;
        
        LoadMark(m_nCurBoardSize);
        m_nLoadedBoardSize = m_nCurBoardSize;
        m_bLoadingMark = false;
    }
    void SetMesWnd()
    {
        if (m_stScreenInfo.nWindowStatus == WINDOW_NONE)
        {
            if (m_nAniMesWndOn >= 0 || m_nAniMesWndOff >= 0)
                return;
            
            //bShowMesWnd = false;
            alpha_MesWnd = 0;
            //m_MesWnd.setAlpha(0);
            //m_btnMesClose.setAlpha(0);
            m_nTextAlpha = 0;
            m_nShowAnimate = 0;
        }
        else if (m_stScreenInfo.nWindowStatus == WINDOW_CONTINUE)
        {
            if (m_nAniMesWndOn >= 0 || m_nAniMesWndOff >= 0)
                return;

            ptMesWnd.y = 360 - 3;

            alpha_MesWnd = 1.0f;
            m_nShowAnimate = 1;
            //bShowMesWnd = true;
            //m_MesWnd.SetActive(true);
            //m_btnMesClose.setAlpha(255);
            //m_btnMesClose.setEnable(true);
            m_nTextAlpha = 255;
        }
        else if (m_stScreenInfo.nWindowStatus == WINDOW_OPEN && m_nShowAnimate == 0)
        {
            ptMesWnd.y = 460 - 3;
            bShowMesWnd = true;
            //m_MesWnd.SetActive(true);
            //m_MesWnd.setVisible(true);
            //m_btnMesClose.setEnable(false);
            m_nAniMesWndOn = 0;
        }
        else if (m_stScreenInfo.nWindowStatus == WINDOW_CLOSE && m_nShowAnimate == 1)
        {
            ptMesWnd.y = 360 - 3;
            //bShowMesWnd = true;
            //m_btnMesClose.setEnable(false);
            m_nAniMesWndOff = 0;
        }
    }
    void SetCharacter()
    {

        if (m_stScreenInfo.nFaceDirection == FACE_FRONT)
        {
            txChara = Resources.Load<Texture>("PNG/COMN/COMN_chara_normal_1");
            txCharaMouth = Resources.Load<Texture>("PNG/COMN/COMN_chara_normal_4");
        }
        else
        {
            txChara = Resources.Load<Texture>("PNG/COMN/COMN_chara_left_1");
            txCharaMouth = Resources.Load<Texture>("PNG/COMN/COMN_chara_left_4");
        }

        if (m_nOpenClose != 0)
            m_nAniSpeak = 0;
        else
        {
            m_nAniSpeak = -1;
            isDrawCharaMouth = false;
        }
    }

	void LoadFile()
	{
		string strPath = "Data/explain/dat_" + (csGlobal.m_pyon + 1)+ "-" + (csGlobal.m_kwon + 1) + "-" + (csGlobal.m_jang + 1) + ".dat";
		m_ExplainDatBuf = csData.readAllBytesFromFile(strPath);

		strPath = "Data/explain/txt_" + (csGlobal.m_pyon + 1) + "-" + (csGlobal.m_kwon + 1) + "-" + (csGlobal.m_jang + 1) + ".txt";
		m_ExplainTxtBuf = csData.readAllBytesFromFile(strPath);

		m_ExplainTxtBufNew = new byte[m_ExplainTxtBuf.Length];
	}

    void LoadExplain()
    {
        int i;
        for (i = 0; i < MAX_BOARD_CHANGE_COUNT; i++ )
        {
            m_narrayMoveCount[i] = 0;
        }

        // string strPath = "Data/explain/dat_" + (csGlobal.m_pyon + 1)+ "-" + (csGlobal.m_kwon + 1) + "-" + (csGlobal.m_jang + 1) + ".dat";
		// byte[] buf = csData.readAllBytesFromFile(strPath);

		if (m_ExplainDatBuf == null)
            return;

        i = 0;
		m_nScreenCount = FourByte2int(m_ExplainDatBuf[i], m_ExplainDatBuf[i + 1], m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
        i += 4;
        //screen_info = new SCREEN_INFO();
        for (int nScreenNum = 0; nScreenNum <= m_nCurScreenIndex; nScreenNum++)
        {
            if (nScreenNum == m_nCurScreenIndex)
            {
				m_stScreenInfo.nFaceDirection = FourByte2int(m_ExplainDatBuf[i], m_ExplainDatBuf[i + 1], m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
                i += 4;
				m_stScreenInfo.nWindowStatus = FourByte2int(m_ExplainDatBuf[i], m_ExplainDatBuf[i + 1], m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
                i += 4;
				m_stScreenInfo.nBoardSize = FourByte2int(m_ExplainDatBuf[i], m_ExplainDatBuf[i + 1], m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
                i += 4;
            }
            else
            {
                i += 12;
            }

			int nb = FourByte2int(m_ExplainDatBuf[i], m_ExplainDatBuf[i + 1], m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
            m_stScreenInfo.nBoardChangeCount = nb;
            i += 4;
            if (m_stScreenInfo.nBoardChangeCount > MAX_BOARD_CHANGE_COUNT)
            {
                print("Max board chane stack over flow!");
                return;
            }

            if (nScreenNum == m_nCurScreenIndex)
            {
				m_stScreenInfo.nContinueScreen = FourByte2int(m_ExplainDatBuf[i], m_ExplainDatBuf[i + 1], m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
                i += 4;
				m_stScreenInfo.nKifuReplay = FourByte2int(m_ExplainDatBuf[i], m_ExplainDatBuf[i + 1], m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
                i += 4;
                if (m_stScreenInfo.nKifuReplay == 1)
                    csGlobal.SetStatus(csGlobal.EX1_Kifu);
				m_stScreenInfo.nATStatus = FourByte2int(m_ExplainDatBuf[i], m_ExplainDatBuf[i + 1], m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
                i += 4;
            }
            else
            {
                i += 12;
            }
            for (int j = 0; j < MAX_BOARD_CHANGE_COUNT; j++ )
            {
                m_narrayMoveCount[j] = 0;
            }
            for (int nChangeIndex = 0; nChangeIndex < m_stScreenInfo.nBoardChangeCount; nChangeIndex++)
            {
				m_narrayMoveCount[nChangeIndex] = FourByte2int(m_ExplainDatBuf[i], m_ExplainDatBuf[i + 1], m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
                i += 4;
                if (m_narrayMoveCount[nChangeIndex] >= MAX_MOVE_COUNT)
                {

                    print("Max move count stack over flow!");
                    return;
                }

                if (nScreenNum == m_nCurScreenIndex)
                {
                    for (int nMoveCount = 0; nMoveCount < m_narrayMoveCount[nChangeIndex]; nMoveCount++)
                    {
						m_stMoveInfo[nChangeIndex, nMoveCount].byXPos = m_ExplainDatBuf[i];
						m_stMoveInfo[nChangeIndex, nMoveCount].byYPos = m_ExplainDatBuf[i + 1];
						m_stMoveInfo[nChangeIndex, nMoveCount].wKind = TwoByte2Short(m_ExplainDatBuf[i + 2], m_ExplainDatBuf[i + 3]);
                        i += 4;
                    }
                }
                else
                {
                    i += m_narrayMoveCount[nChangeIndex] * 4;
                }

				//< No.240 初級編　４－１
				if ((csGlobal.m_pyon == 1) && (csGlobal.m_kwon == 3) && (csGlobal.m_jang == 0)) {
					if ( (m_nCurScreenIndex == 86) || (m_nCurScreenIndex == 87) || (m_nCurScreenIndex == 88) )
						m_narrayMoveCount [nChangeIndex] = 17;
				}
				//>
            }
        }

        // string strPath = "Data/explain/txt_" + (csGlobal.m_pyon + 1) + "-" + (csGlobal.m_kwon + 1) + "-" + (csGlobal.m_jang + 1) + ".txt";
		// byte[] buftxt = csData.readAllBytesFromFile(strPath);

		if (m_ExplainTxtBuf == null)
			return;

		int nSize = m_ExplainTxtBuf.Length;

		Array.Copy (m_ExplainTxtBuf, m_ExplainTxtBufNew, nSize);

		SetTitleExplainText1(m_ExplainTxtBufNew, nSize);
        m_nCurBoardSize = m_stScreenInfo.nBoardSize;
        
        if (m_stScreenInfo.nKifuReplay == 1)
            m_nCurChangeIndex = m_stScreenInfo.nBoardChangeCount - 1;
        else
            m_nCurChangeIndex = 0;

		ChangeBoardByMove();
        
        g_bPutStone = GetPutStoneProp();
    }
    void SetTitleExplainText1(byte[] pTxtData, int nLen)
    {
        int nTitleSize = 0, nExplainSize = 0;
        int nEnterCount = 0;
        int nTitleStartCharIndex = 0;
        int nTitleEndCharIndex = 0;
        int nExplainStartCharIndex = 0;
        int nExplainEndCharIndex = 0;

        if (m_nCurScreenIndex == 0)
            nTitleStartCharIndex = 0;
        int i;

        for (i = 0; i < (nLen - 1); i++)
        {
            if ((pTxtData[i] == 0x0d) &&
                (pTxtData[i + 1] == 0x0a))
            {
                nEnterCount++;
                if (m_nCurScreenIndex * 2 == nEnterCount)
                    nTitleStartCharIndex = i + 2;
                if ((m_nCurScreenIndex * 2 + 1) == nEnterCount)
                {
                    nTitleEndCharIndex = i - 1;
                    nExplainStartCharIndex = i + 2;
                }

                if ((m_nCurScreenIndex * 2 + 2) == nEnterCount)
                {
                    nExplainEndCharIndex = i - 1;
                    break;
                }
            }
        }

        if (nTitleEndCharIndex > nTitleStartCharIndex)
        {
            nTitleSize = nTitleEndCharIndex - nTitleStartCharIndex + 1;
            for (i = nTitleStartCharIndex; i < nTitleStartCharIndex + nTitleSize - 1; i++)
            {
                if ((pTxtData[i] == ':') && (pTxtData[i + 1] == ':'))
                {
                    pTxtData[i] = 0x0d;
                    pTxtData[i + 1] = 0x0a;
                }
            }
            
			byCaption = null;
			/* byte[] */byCaption = new byte[nTitleSize];
            for (i = 0; i < nTitleSize; i++)
                byCaption[i] = (byte)pTxtData[nTitleStartCharIndex + i];
            //m_sCaption = "aaa";
            m_sCaption = System.Text.Encoding.UTF8.GetString(byCaption);
            //m_sCaption = new string(byCaption, 0, nTitleSize, System.Text.Encoding.UTF8);

			//< No.231 
			if ( m_sSubTitle.Length >= 1 )
				m_sSubTitle [0] = "";
			if ( m_sSubTitle.Length >= 2 )
				m_sSubTitle [1] = ""; 
			//>
			m_sSubTitle = m_sCaption.Split(csGlobal.separatorString1, 2, System.StringSplitOptions.RemoveEmptyEntries);
        }
        if (nExplainEndCharIndex > nExplainStartCharIndex)
        {
            nExplainSize = nExplainEndCharIndex - nExplainStartCharIndex + 1;
            for (i = nExplainStartCharIndex; i < nExplainStartCharIndex + nExplainSize - 1; i++)
            {
                if ((pTxtData[i] == ':') && (pTxtData[i + 1] == ':'))
                {
                    pTxtData[i] = 0x0d;
                    pTxtData[i + 1] = 0x0a;
                }
            }
            
				byExplain = null;
                /* byte[] */byExplain = new byte[nExplainSize];
                for (i = 0; i < nExplainSize; i++)
                    byExplain[i] = (byte)pTxtData[nExplainStartCharIndex + i];

                m_sText = System.Text.Encoding.UTF8.GetString(byExplain);
                //m_sText = new string(byExplain);
                m_nDrawExplainEndIndex = 1;
            
        }
        else
        {
            m_sText = "";
            m_nDrawExplainEndIndex = 0;
        }

        m_nExplainLenth = m_sText.Length;
    }
    void SetTitleExplainText(string txt)
    {
        int nTitleSize = 0, nExplainSize = 0;
        int nEnterCount = 0;
        int nTitleStartCharIndex = 0;
        int nTitleEndCharIndex = 0;
        int nExplainStartCharIndex = 0;
        int nExplainEndCharIndex = 0;

        if (m_nCurScreenIndex == 0)
        {
            nTitleStartCharIndex = 0;
        }

        int i = 0;
        int nLen = txt.Length;
        for (i = 0; i < nLen - 1; i++)
        {
            string letter = txt.Substring(i, 1);
            if (letter == "\n")
            {
                nEnterCount++;
                if (m_nCurScreenIndex * 2 == nEnterCount)
                    nTitleEndCharIndex = i + 2;
                if ((m_nCurScreenIndex * 2 + 1) == nEnterCount)
                {
                    nTitleEndCharIndex = i - 1;
                    nExplainStartCharIndex = i + 1;
                }

                if (m_nCurScreenIndex * 2 + 2 == nEnterCount)
                {
                    nExplainEndCharIndex = i - 1;
                    break;
                }
            }
        }
        if (nTitleEndCharIndex > nTitleStartCharIndex)
        {
            nTitleSize = nTitleEndCharIndex - nTitleStartCharIndex + 1;
            m_sCaption = txt.Substring(nTitleStartCharIndex, nTitleSize);
            m_sCaption = m_sCaption.Replace("::", "\r\n");
        }
        if (nExplainEndCharIndex > nExplainStartCharIndex)
        {
            nExplainSize = nExplainEndCharIndex - nExplainStartCharIndex;
            m_sText = txt.Substring(nExplainStartCharIndex, nExplainSize);
            m_sText = m_sText.Replace("::", "\n");
            m_nDrawExplainEndIndex = 1;
        }
        else
        {
            m_sText = "";
            m_nDrawExplainEndIndex = 0;
        }
        m_nExplainLenth = m_sText.Length;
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
    bool ChangeBoardByMove() {
        
		int i, j;
		int nPutStoneCount = 0;
		short[,] wTmpBoard = new short [19, 19];
		for (i = 0; i < 19; i ++) {
			for(j = 0; j < 19; j ++) {
				m_wBoard[i, j] = 0;
				wTmpBoard[i, j] = 0;
			}
		}
		
		bool bSpecial = false;
		if ((csGlobal.m_pyon == 1) && (csGlobal.m_kwon == 3) && (csGlobal.m_jang == 0))
			bSpecial = true;

		for (int n = 0; n <= m_nCurChangeIndex; n ++)
		{
			int nMoveCount = m_narrayMoveCount[n];
			for (int nMoveIndex = 0; nMoveIndex < nMoveCount; nMoveIndex ++)
			{
				byte byXPos = m_stMoveInfo[n, nMoveIndex].byXPos;
				byte byYPos = m_stMoveInfo[n, nMoveIndex].byYPos;
				if (m_nCurBoardSize == 13)
					byYPos = (byte)(12 - byYPos);
				else if (bSpecial)
					byYPos = (byte)(18 - byYPos);
				short wKind = m_stMoveInfo[n, nMoveIndex].wKind;
				
				if (byXPos < 0 || byYPos < 0 || byXPos >= m_nCurBoardSize || byYPos >= m_nCurBoardSize)
					continue;
				
				if ((wKind & 0xF0) != 0)
				{
					m_wBoard[byYPos, byXPos] = (short)((m_wBoard[byYPos, byXPos] & 0xFF0F ) | (wKind & 0xF0));
				}
				else if ((wKind & 0x0F) != 0)
				{
					m_wBoard[byYPos, byXPos] = (short)((m_wBoard[byYPos, byXPos] & 0xFFF0 ) | (wKind & 0x0F));
				}
				else if ((wKind & 0x3F00) != 0)
				{
					m_wBoard[byYPos, byXPos] = (short)((m_wBoard[byYPos, byXPos] & 0xC0FF ) | (wKind & 0x3F00));
				}
				else if ((wKind & 0xC000) != 0)
				{
					m_wBoard[byYPos, byXPos] = (short)((m_wBoard[byYPos, byXPos] & 0x03FFF ) | (wKind & 0xC000));
				}
				else
				{
					m_wBoard[byYPos, byXPos] = wKind;
				}
                
			}
			
			if (n == m_nCurChangeIndex - 1)
				for (i = 0; i < 19; i ++) {
					for(j = 0; j < 19; j ++) {
						wTmpBoard[i, j] = m_wBoard[i, j];
					}
				}
		}

		if (m_nCurChangeIndex > 0)
		{
			for (byte byYPos = 0; byYPos < m_nCurBoardSize; byYPos ++)
			{
				for (byte byXPos = 0; byXPos < m_nCurBoardSize; byXPos ++)
				{
					int wOldKind, wNewKind;
					wOldKind = wTmpBoard[byYPos, byXPos] & 0x0F;
					wNewKind = m_wBoard[byYPos, byXPos] & 0x0F;
					
					if (wOldKind != wNewKind)
					{
						if (wNewKind == BLACK_STONE || wNewKind == WHITE_STONE ||
							wNewKind == BLACK_STONETRI || wNewKind == WHITE_STONETRI)
						{
							nPutStoneCount ++;
                            if (nPutStoneCount > 1)
                            {
                               
                                return false;
                            }
						}
					}
				}
			}
		}

		if (nPutStoneCount == 1)
			return true;
		
		return false;
	}
    bool GetPutStoneProp() {
		if (m_stScreenInfo.nKifuReplay == 1)
			return false;
		
		int i, j;
		short[, ]	wOldBoard = new short[19, 19];
		short[, ]	wNewBoard = new short[19, 19];
		int		nPutStoneCount = 0;
		
		
		bool bSpecial = false;
		if ((csGlobal.m_pyon == 1) && 
				(csGlobal.m_kwon == 3) && 
				(csGlobal.m_jang == 0))
			bSpecial = true;
		
		for (i = 0; i < 19; i ++) {
			for (j = 0; j < 19; j ++)
				wOldBoard[i, j] = 0;
		}
		
		for (int n = 0; n < m_stScreenInfo.nBoardChangeCount; n ++)
		{
			for (i = 0; i < 19; i ++) {
				for (j = 0; j < 19; j ++)
					wNewBoard[i, j] = 0;
			}
			
			int nMoveCount = m_narrayMoveCount[n];
			//ASSERT(nMoveCount < 200);
			for (int nMoveIndex = 0; nMoveIndex < nMoveCount;nMoveIndex ++)
			{
				byte byXPos = m_stMoveInfo[n, nMoveIndex].byXPos;
				byte byYPos = m_stMoveInfo[n, nMoveIndex].byYPos;
				if (m_nCurBoardSize == 13)
					byYPos = (byte)(12 - byYPos);
				else if (bSpecial)
					byYPos = (byte)(18 - byYPos);
				short wKind = m_stMoveInfo[n, nMoveIndex].wKind;
				
				if (byXPos < 0 || byYPos < 0 || byXPos >= m_nCurBoardSize || byYPos >= m_nCurBoardSize)
					continue;
				
				if ((wKind & 0xF0) != 0)
				{
					wNewBoard[byYPos, byXPos] = (short)((wNewBoard[byYPos, byXPos] & 0xFF0F ) | (wKind & 0xF0));
				}
				else if ((wKind & 0x0F) != 0)
				{
					wNewBoard[byYPos, byXPos] = (short)((wNewBoard[byYPos, byXPos] & 0xFFF0 ) | (wKind & 0x0F));
				}
				else if ((wKind & 0x3F00) != 0)
				{
					wNewBoard[byYPos, byXPos] = (short)((wNewBoard[byYPos, byXPos] & 0xC0FF ) | (wKind & 0x3F00));
				}
				else if ((wKind & 0xC000) != 0)
				{
					wNewBoard[byYPos, byXPos] = (short)((wNewBoard[byYPos, byXPos] & 0x03FFF ) | (wKind & 0xC000));
				}
				else
				{
					wNewBoard[byYPos, byXPos] = wKind;
				}
			}
			
			nPutStoneCount = 0;
			
			for (byte byYPos = 0; byYPos < m_nCurBoardSize; byYPos ++)
			{
				for (byte byXPos = 0; byXPos < m_nCurBoardSize; byXPos ++)
				{
					int wOldKind, wNewKind;
					wOldKind = wOldBoard[byYPos, byXPos] & 0x0F;
					wNewKind = wNewBoard[byYPos, byXPos] & 0x0F;
					
					if (wOldKind != wNewKind)
					{
						if (wNewKind == BLACK_STONE || wNewKind == WHITE_STONE ||
							wNewKind == BLACK_STONETRI || wNewKind == WHITE_STONETRI)
						{
							nPutStoneCount ++;
							if (nPutStoneCount > 1)
								break;
						}
					}
				}
				
				if (nPutStoneCount > 1)
					break;
			}
			
			if (nPutStoneCount == 1)
				return true;
			
			for (i = 0; i < 19; i ++) {
				for (j = 0; j < 19; j ++)
					wOldBoard[i, j] = wNewBoard[i, j];
			}
		}
		
		return false;
	}
    void LoadMark(int nBoardSize) {
        switch (nBoardSize)
        {
            case 6: Load6Mark(); break;
            case 9: Load9Mark(); break;
            case 13: Load13Mark(); break;
            case 19: Load19Mark(); break;
        }
    }
    void Load6Mark()
    {
        int i;
        txBS = Resources.Load<Texture>("PNG/6Road/bstone6");
        txWS = Resources.Load<Texture>("PNG/6Road/wstone6");
        for (i = 1; i <= 23; i++)
        {
            if (i < 10)
            {
                txBNum[i - 1] = Resources.Load<Texture>("PNG/6Road/COMN_stone6NumB_0" + i);
                txWNum[i - 1] = Resources.Load<Texture>("PNG/6Road/COMN_stone6NumW_0" + i);
            }
            else
            {
                txBNum[i - 1] = Resources.Load<Texture>("PNG/6Road/COMN_stone6NumB_" + i);
                txWNum[i - 1] = Resources.Load<Texture>("PNG/6Road/COMN_stone6NumW_" + i);
            }
        }
        txBMark = Resources.Load<Texture>("PNG/6Road/COMN_mark6_B");
        txWMark = Resources.Load<Texture>("PNG/6Road/COMN_mark6_W");
    }
    void Load9Mark()
    {
        int i;
        txBS = Resources.Load<Texture>("PNG/9Road/bstone9");
        txWS = Resources.Load<Texture>("PNG/9Road/wstone9");
        for (i = 1; i <= 23; i++)
        {
            if (i < 10)
            {
                txBNum[i - 1] = Resources.Load<Texture>("PNG/9Road/COMN_stone9NumB_0" + i);
                txWNum[i - 1] = Resources.Load<Texture>("PNG/9Road/COMN_stone9NumW_0" + i);
            }
            else
            {
                txBNum[i - 1] = Resources.Load<Texture>("PNG/9Road/COMN_stone9NumB_" + i);
                txWNum[i - 1] = Resources.Load<Texture>("PNG/9Road/COMN_stone9NumW_" + i);
            }
        }

        for (i = 1; i <= 8; i++)
        {
            txBText[i - 1] = Resources.Load<Texture>("PNG/9Road/COMN_stone9TextB_0" + i);
            txWText[i - 1] = Resources.Load<Texture>("PNG/9Road/COMN_stone9TextW_0" + i);
        }

        for (i = 1; i <= 3; i++)
            txMark[i - 1] = Resources.Load<Texture>("PNG/9Road/COMN_mark9_" + i);
        //m_mMark[i - 1] = Resources.Load<Sprite>("PNG/9Road/COMN_mark9_" + i);
    }
    void Load13Mark()
    {
        int i;
        txBS = Resources.Load<Texture>("PNG/13Road/bstone13");
        txWS = Resources.Load<Texture>("PNG/13Road/wstone13");
        //m_mBS = Resources.Load<Sprite>("PNG/13Road/bstone13");
        //m_mWS = Resources.Load<Sprite>("PNG/13路/wstone13");
        for (i = 1; i <= 41; i++)
        {
            if (i < 10)
            {
                txBNum[i - 1] = Resources.Load<Texture>("PNG/13Road/COMN_stone13NumB_0" + i);
                txWNum[i - 1] = Resources.Load<Texture>("PNG/13Road/COMN_stone13NumW_0" + i);
                //m_mBNum[i - 1] = Resources.Load<Sprite>("PNG/13路/COMN_stone13NumB_0" + i);
                //m_mWNum[i - 1] = Resources.Load<Sprite>("PNG/13路/COMN_stone13NumW_0" + i);
            }
            else
            {
                txBNum[i - 1] = Resources.Load<Texture>("PNG/13Road/COMN_stone13NumB_" + i);
                txWNum[i - 1] = Resources.Load<Texture>("PNG/13Road/COMN_stone13NumW_" + i);
                //m_mBNum[i - 1] = Resources.Load<Sprite>("PNG/13路/COMN_stone13NumB_" + i);
                //m_mWNum[i - 1] = Resources.Load<Sprite>("PNG/13路/COMN_stone13NumW_" + i);
            }
        }

        for (i = 1; i <= 8; i++)
        {
            txBText[i - 1] = Resources.Load<Texture>("PNG/13Road/COMN_stone13TextB_0" + i);
            txWText[i - 1] = Resources.Load<Texture>("PNG/13Road/COMN_stone13TextB_0" + i);
            //m_mBText[i - 1] = Resources.Load<Sprite>("PNG/13Road/COMN_stone13TextB_0" + i);
            //m_mWText[i - 1] = Resources.Load<Sprite>("PNG/13Road/COMN_stone13TextB_0" + i);
        }

        for (i = 1; i <= 3; i++)
            txMark[i - 1] = Resources.Load<Texture>("PNG/13Road/COMN_mark13_" + i);
        //m_mMark[i - 1] = Resources.Load<Sprite>("PNG/13Road/COMN_mark13_" + i);

        txUp = Resources.Load<Texture>("PNG/13Road/COMN_arrow13_up");
        txDown = Resources.Load<Texture>("PNG/13Road/COMN_arrow13_down");
        txLeft = Resources.Load<Texture>("PNG/13Road/COMN_arrow13_left");
        txRight = Resources.Load<Texture>("PNG/13Road/COMN_arrow13_right");
        //m_mUp = Resources.Load<Sprite>("PNG/13路/COMN_arrow13_up");
        //m_mDown = Resources.Load<Sprite>("PNG/13路/COMN_arrow13_down");
        //m_mLeft = Resources.Load<Sprite>("PNG/13路/COMN_arrow13_left");
        //m_mRight = Resources.Load<Sprite>("PNG/13路/COMN_arrow13_right");
    }
    void Load19Mark()
    {
        int i;
        txBS = Resources.Load<Texture>("PNG/19Road/bstone19");
        txWS = Resources.Load<Texture>("PNG/19Road/wstone19");
        for (i = 1; i <= 41; i++)
        {
            if (i < 10)
            {
                txBNum[i - 1] = Resources.Load<Texture>("PNG/19Road/COMN_stone19NumB_0" + i);
                txWNum[i - 1] = Resources.Load<Texture>("PNG/19Road/COMN_stone19NumW_0" + i);
                //m_mBNum[i - 1] = Resources.Load<Sprite>("PNG/19路/COMN_stone19NumB_0" + i);
                //m_mWNum[i - 1] = Resources.Load<Sprite>("PNG/19路/COMN_stone19NumW_0" + i);
            }
            else
            {
                txBNum[i - 1] = Resources.Load<Texture>("PNG/19Road/COMN_stone19NumB_" + i);
                txWNum[i - 1] = Resources.Load<Texture>("PNG/19Road/COMN_stone19NumW_" + i);
                //m_mBNum[i - 1] = Resources.Load<Sprite>("PNG/19路/COMN_stone19NumB_" + i);
                //m_mWNum[i - 1] = Resources.Load<Sprite>("PNG/19路/COMN_stone19NumW_" + i);
            }
        }

        for (i = 1; i <= 8; i++)
        {
            txBText[i - 1] = Resources.Load<Texture>("PNG/19Road/COMN_stone19TextB_0" + i);
            txWText[i - 1] = Resources.Load<Texture>("PNG/19Road/COMN_stone19TextW_0" + i);
            //m_mBText[i - 1] = Resources.Load<Sprite>("PNG/19路/COMN_stone19TextB_0" + i);
            //m_mWText[i - 1] = Resources.Load<Sprite>("PNG/19路/COMN_stone19TextW_0" + i);
        }

        for (i = 1; i <= 3; i++)
            txMark[i - 1] = Resources.Load<Texture>("PNG/19Road/COMN_mark19_" + i);
            //m_mMark[i - 1] = Resources.Load<Sprite>("PNG/19路/COMN_mark19_" + i);

        txUp = Resources.Load<Texture>("PNG/19Road/COMN_arrow19_up");
        txDown = Resources.Load<Texture>("PNG/19Road/COMN_arrow19_down");
        txLeft = Resources.Load<Texture>("PNG/19Road/COMN_arrow19_left");
        txRight = Resources.Load<Texture>("PNG/19Road/COMN_arrow19_right");

        //m_mUp = Resources.Load<Sprite>("PNG/19路/COMN_arrow19_up");
        //m_mDown = Resources.Load<Sprite>("PNG/19路/COMN_arrow19_down");
        //m_mLeft = Resources.Load<Sprite>("PNG/19路/COMN_arrow19_left");
        //m_mRight = Resources.Load<Sprite>("PNG/19路/COMN_arrow19_right");
    }
    public void OnOK()
    {
        
        if (m_nDrawExplainEndIndex < m_nExplainLenth)
        {
            m_nDrawExplainEndIndex = m_nExplainLenth;
            DrawExplainText();
        }
        else
        {
            if (m_bAnimationStatus == true && m_nCurChangeIndex < m_stScreenInfo.nBoardChangeCount)
            {
                m_nCurChangeIndex = m_stScreenInfo.nBoardChangeCount;
                killMyTimer(TE_ANIMATION);
                m_bAnimationStatus = false;
                if (m_stScreenInfo.nATStatus == 0)
                {
                    setMyTimer(TE_DRAW_EXPLAIN, TMS_DRAW_EXPLAIN);
                    m_bDrawExplain = true;
                    return;
                }
                if (m_stScreenInfo.nContinueScreen == 1)
                    ProcContinue();

                ChangeBoardByMove();
            }
            else
            {
                ProcContinue();
            }
        }
    }
    
    void killMyTimer(int timerKind)
    {
        switch (timerKind)
        {
            case TE_ANIMATION:
                m_nTCAni = -1;
                break;
            case TE_DRAW_EXPLAIN:
                m_nTCTxt = -1;
                break;
            case TE_ONOFF:
                m_nTCOnOff = -1;
                break;
        }
        
    }
    void GotoMainMenu_()
    {
        csGlobal.SetStatus(csGlobal.B2_MainMenu);
        csGlobal.GotoScene(gameObject, MainMenu);
        //gameObject.SetActive(false);
        //MainMenu.SetActive(true);
    }
    void GotoMainMenu()
    {
        //csGlobal.SetStatus(csGlobal.B2_MainMenu);
        //gameObject.SetActive(false);
        //objMainMenu.SetActive(true);

		csGlobal.AutoSaveGameData();
		StartCoroutine("WaitingEx2Main");
    }
    public IEnumerator WaitingEx2Main()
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
        
        MainMenu.SetActive(true);
        //         csGuide guideScript = objMainMenu.GetComponent<csGuide>();
        //         guideScript.MakeVisible(true);

        csGlobal.lastTime = Time.time;
        csGlobal.isWaitingIn = true;
        yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
        csGlobal.isWaitingIn = false;
        csGlobal.colorOut.a = 1;
    }
    void ProcContinue()
    {
        if (m_nCurScreenIndex >= (m_nScreenCount - 1))
        {
            csGlobal.SetCheckTheme();
            m_nAction = 3;
            m_nFrame = -csCommon.TOGGLE_SPEED;
            m_bUIEnable = false;
            killMyTimer(TE_ONOFF);
            killMyTimer(TE_ANIMATION);
            killMyTimer(TE_DRAW_EXPLAIN);
            GotoMainMenu();
            return;
        }

        killMyTimer(TE_ONOFF);
        if (m_bAnimationStatus)
        {
            killMyTimer(TE_ANIMATION);
            m_bAnimationStatus = false;
        }

        killMyTimer(TE_DRAW_EXPLAIN);
        m_bDrawExplain = false;

        m_nCurScreenIndex++;

		LoadExplain();
        m_nOpenClose = 0;
        m_bAniStone = true;
        setMyTimer(TE_ONOFF, TMS_ONOFF);

        SetGuide();

        m_nDrawExplainEndIndex = 0;
        DrawExplainText();

        SetTitleText();
        SetBoard();
        SetCharacter();
        SetMesWnd();

        if (m_stScreenInfo.nKifuReplay == 0)
        {
            if ((csGlobal.m_pyon == 0) &&
                (csGlobal.m_kwon == 0) &&
                (csGlobal.m_jang == 0) &&
                ((m_nCurScreenIndex == 44) ||
                 (m_nCurScreenIndex == 45)))
            {
                setMyTimer(TE_DRAW_EXPLAIN, TMS_DRAW_EXPLAIN);
                m_bDrawExplain = true;
            }
            else
            {
                if (m_stScreenInfo.nATStatus == 0)
                {
                    if (g_bPutStone)
                        setMyTimer(TE_ANIMATION, g_nKifuPlaySpeed);
                    else
                        setMyTimer(TE_ANIMATION, g_nAnimSpeed);
                    m_bAnimationStatus = true;
                }
                else
                {
                    setMyTimer(TE_DRAW_EXPLAIN, TMS_DRAW_EXPLAIN);
                    m_bDrawExplain = true;
                }
            }
        }
    }
    void SetGuide()
    {
        if (isKifuPlay())
            csGlobal.SetStatus(csGlobal.EX1_Kifu);
        else
            csGlobal.SetStatus(csGlobal.EX1_ExplainScene);
    }
    bool isKifuPlay()
    {
        if (m_stScreenInfo.nBoardChangeCount > 0 && m_stScreenInfo.nKifuReplay != 0)
            return true;

        return false;
    }
    void OnTimer()
    {
        if (m_bTimerEnable == false)
        {
            return;
        }

        m_bNowTimer = true;

        float mesMove = 20;

        if (m_nAniSpeak >= 0)
        {
            if ((m_nAniSpeak % 6) == 0)
            {

                if (((m_nAniSpeak / 2) % 2) == 0)
                    isDrawCharaMouth = true;
                else
                    isDrawCharaMouth = false;
            }

            m_nAniSpeak++;
            if (m_nAniSpeak > 100000)
                m_nAniSpeak = 0;

        }
        else if (m_nAniMesWndOn >= 0)
        {
            m_nAniMesWndOn++;

            if ((m_nAniMesWndOn % 2) == 0)
            {
                ptMesWnd.y -= mesMove;
                m_nTextAlpha = (m_nAniMesWndOn / 2) * 51;
                alpha_MesWnd = m_nTextAlpha;// / 255;
            }

            if (m_nAniMesWndOn >= 10)
            {
                m_nAniMesWndOn = -1;
                m_nShowAnimate = 1;
            }
            m_bNowTimer = false;
            return;
        }
        else if (m_nAniMesWndOff >= 0)
        {
            m_nAniMesWndOff++;

            if ((m_nAniMesWndOff % 2) == 0)
            {

                ptMesWnd.y += mesMove;
                m_nTextAlpha = 255 - (m_nAniMesWndOff / 2) * 51;
                alpha_MesWnd = m_nTextAlpha;// / 255;
                //m_MesWnd.setAlpha(m_nTextAlpha);
                //m_btnMesClose.setAlpha(m_nTextAlpha);
            }

            if (m_nAniMesWndOff >= 10)
            {
                m_nAniMesWndOff = -1;
                m_nShowAnimate = 0;
            }
            m_bNowTimer = false;
            return;
        }


        if (m_nAction == 0)
        {
            if (m_nTimerLongTouch >= 0)
            {
                m_nTimerLongTouch++;
                if (m_nTimerLongTouch >= 10)
                {
                    m_nTimerLongTouch = 0;
                    if (m_nLongTouchKind == 1)
                    {
                        OnOK();
                    }
                }
            }

            if (m_nTCAni >= 0)
            {
                //csGlobal.SetStatus(csGlobal.EX1_Kifu);
                if (m_nTCAni == 0)
                    OnTimer_Animation();
                if (m_nTCAni >= 0)
                    m_nTCAni = (m_nTCAni + 1) % m_nTIAni;
            }

            if (m_nTCTxt >= 0)
            {
                if (m_nTCTxt == 0)
                    OnTimer_Explain();
                if (m_nTCTxt >= 0)
                    m_nTCTxt = (m_nTCTxt + 1) % m_nTITxt;
            }

            if (m_nTCOnOff >= 0)
            {
                if (m_nTCOnOff == 0)
                    OnTimer_ONOFF();
                if (m_nTCOnOff >= 0)
                    m_nTCOnOff = (m_nTCOnOff + 1) % m_nTIOnOff;
            }
        }

        if (m_nFrame < 0)
        {
            if (m_nAction == 1)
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
            if (m_nAction == 1)
            {
                m_bUIEnable = true;
                m_nAlpha = 255;
                //setComponentAlpha();
            }
            else if (m_nAction == 4)
            {
                OnFromStart();
            }
            else
            {
                isTimer = false;
                m_bTimerEnable = false;
                if (m_nAction == 2)
                {
                    //DestroyWindow(frmWndMgr.WND_TITLE);
                    
                }
                else if (m_nAction == 3)
                {
                    //DestroyWindow(frmWndMgr.WND_MENU);
                    //Application.LoadLevel("");
                }
            }
            m_nAction = 0;
        }
        else
        {
            if (m_nFrame > 100000)
                m_nFrame = 1;
        }
        m_nFrame++;
        m_bNowTimer = false;
    }
    void OnTimer_Animation()
    {
        if ((csGlobal.m_pyon == 0) &&
            (csGlobal.m_kwon == 0) &&
            (csGlobal.m_jang == 0))
        {
            if ((m_nCurScreenIndex == 44) ||
                (m_nCurScreenIndex == 45))
            {
                return;
            }
        }

        m_nCurChangeIndex++;
        if (ChangeBoardByMove())
        {
            csGlobal.SoundEffect(csGlobal.SOUND_STONE);
            //Globals.playSE(MySoundManager.se_stone);
        }

        if (m_nCurChangeIndex >= m_stScreenInfo.nBoardChangeCount)
        {
            killMyTimer(TE_ANIMATION);
            m_bAnimationStatus = false;
            if (m_stScreenInfo.nATStatus == 0)
            {
                setMyTimer(TE_DRAW_EXPLAIN, TMS_DRAW_EXPLAIN);
                m_bDrawExplain = true;
                return;
            }
            if (m_stScreenInfo.nContinueScreen == 1)
                ProcContinue();
        }

        //		UpdateWindow();
    }
    void OnTimer_Explain() {
		if (m_bLoadingMark)
			return;
		
		if (m_nDrawExplainEndIndex >= m_nExplainLenth)
		{
			if (m_nOpenClose != 0)
			{
				m_nOpenClose = 0;
				SetCharacter();
			}
			killMyTimer(TE_DRAW_EXPLAIN);
			m_bDrawExplain = false;
			
			if (m_stScreenInfo.nATStatus == 1)
			{
				setMyTimer(TE_ANIMATION, g_nAnimSpeed);
				m_bAnimationStatus = true;
				return;
			}
			
			if (m_stScreenInfo.nContinueScreen == 1)
				ProcContinue();
			
			return;
		}
		
		m_nDrawExplainEndIndex ++;
		DrawExplainText();
		if (m_stScreenInfo.nWindowStatus == WINDOW_CONTINUE)
		{
			int nOpenClose = (m_nDrawExplainEndIndex / 8) % 2;
			if (nOpenClose != m_nOpenClose)
			{
				m_nOpenClose = nOpenClose;
				SetCharacter();
			}
		}
	}
    void OnTimer_ONOFF()
    {
        
        m_bAniStone = !m_bAniStone;
        
        if ((csGlobal.m_pyon == 0) &&
            (csGlobal.m_kwon == 0) &&
            (csGlobal.m_jang == 0))
        {
            if ((m_nCurScreenIndex == 44) ||
                (m_nCurScreenIndex == 45))
            {
                m_nCurChangeIndex++;
                if (m_nCurChangeIndex == 5)
                    m_nCurChangeIndex = 1;
                if (ChangeBoardByMove())
                {
                    csGlobal.SoundEffect(csGlobal.SOUND_STONE);
                    //Globals.playSE(MySoundManager.se_stone);
                }

            }
        }
    }
    void OnFromStart()
    {
        //Globals.playBGM(MySoundManager.bgm_setsumei);
        m_bUIEnable = true;
    }
    void drawBackGround()
    {
        m_bDraw = true;
        GUI.depth = 2;

        // csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground);
        csGlobal.MyDrawTexture(0, 0, txBoard);

        DrawBoard();
        DrawSpecialEffect();

        //if (csGlobal.nStatus == csGlobal.EX1_Kifu)//csc remove
        //    csGlobal.MyDrawTexture(566, 291, txKifu);//csc remove

        //if (bShowMesWnd == true)



        {
            float a;
            a = (float)m_nTextAlpha / 255;
            if (a < 0)
                a = 0;
            if (a > 1)
                a = 1;

            DrawMesWnd(txMesWnd, new Rect(0 + csGlobal.left, ptMesWnd.y * s_scaleH + csGlobal.upper, 960 * s_scaleW, 151 * s_scaleH));

            //csc--add
            ////MyDrawTexture(916, 343, txBtnCloseFocuse);
            //if (isCloseBtnDown)
            //    DrawMesWnd(txBtnCloseFocuse, new Rect(916 * s_scaleH + csGlobal.left, 
            //        (ptMesWnd.y - 17) * s_scaleH + csGlobal.upper,
            //        txBtnCloseFocuse.width * s_scaleW / 2.0f,
            //        txBtnCloseFocuse.height * s_scaleH / 2.0f));
            //else
            //    DrawMesWnd(txBtnClose, new Rect(916 * s_scaleH + csGlobal.left,
            //        (ptMesWnd.y - 17) * s_scaleH + csGlobal.upper,
            //        txBtnClose.width * s_scaleW / 2.0f,
            //        txBtnClose.height * s_scaleH / 2.0f));
            //csc---------



            if (ptMesWnd.y == 360 - 3)
                csGlobal.DrawTextInTxtWindow(m_nTextAlpha, m_sExplain);
        }

        DrawMark(0, 0, txChara, new Vector2(648, 175));//632  

        if (isDrawCharaMouth == true)
        {
            if (m_stScreenInfo.nFaceDirection == FACE_FRONT)
                DrawMark(0, 0, txCharaMouth, new Vector2(648, 175));//new Vector2(775f, 307.5f));//770
            else
                DrawMark(0, 0, txCharaMouth, new Vector2(648, 175));//new Vector2(768.5f, 310));//762
        }

        csGlobal.DrawTextByFont(562, 7, 500, 30, 25, 0, m_sTitle[0]);
		csGlobal.DrawTextByFont(587, 34, 500, 30, 25, 0, m_sTitle[1]);
		csGlobal.DrawTextByFont(587, 60, 500, 30, 25, 0, m_sTitle[2]);

		if (m_sSubTitle.Length >= 1) {
			csGlobal.DrawTextByFont (610, 97, 500, 30, 25, 0, m_sSubTitle [0]);
		}
		if (m_sSubTitle.Length >= 2) {
			csGlobal.DrawTextByFont (610, 124, 500, 30, 25, 0, m_sSubTitle [1]);
		}

//        if (m_sSubTitle.Length >= 3)
//            csGlobal.DrawTextByFont(610, 151, 500, 50, 25, 0, m_sSubTitle[2]);
        m_bDraw = false;

        //csc add
        //if (isMenuBtnDown)
        //    csGlobal.MyDrawTexture(889, 13, txBtnMenuFocus);
        //else
        //    csGlobal.MyDrawTexture(889, 13, txBtnMenu);
        ////csGlobal.MyDrawTexture(800, 20, txBtnMenu);

        //if (csGlobal.nStatus == csGlobal.EX1_Kifu)
        //{
        //    //
        //    if(m_nCurChangeIndex > 0)
        //    {
        //        if (isPrevMoveBtnDown)
        //            csGlobal.MyDrawTexture(17, 492, txMainBtnFocus);
        //        else
        //            csGlobal.MyDrawTexture(17, 492, txMainBtn);
        //        csGlobal.MyDrawTexture(17, 492, txBtnPrevMove);
        //    }
           

        //    //
        //    if(m_nCurChangeIndex < (m_stScreenInfo.nBoardChangeCount - 1))
        //    {
        //        if (isNextMoveBtnDown)
        //            csGlobal.MyDrawTexture(154, 492, txMainBtnFocus);
        //        else
        //            csGlobal.MyDrawTexture(154, 492, txMainBtn);
        //        csGlobal.MyDrawTexture(154, 492, txBtnNextMove);
        //    }
        //}
        
        //////
        ////if (isAnswerBtnDown)
        ////    csGlobal.MyDrawTexture(650, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(650, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(650, 500, txBtnAnswer);
        //////
        ////if (isUndoBtnDown)
        ////    csGlobal.MyDrawTexture(785, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(785, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(785, 500, txBtnUndo);
        ////
        //if (isBackBtnDown)
        //    csGlobal.MyDrawTexture(674, 492, txMainBtnFocus);
        //else
        //    csGlobal.MyDrawTexture(674, 492, txMainBtn);
        //csGlobal.MyDrawTexture(674, 492, txBtnBack);
        ////
        //if (isMovOnBtnDown)
        //    csGlobal.MyDrawTexture(811, 492, txMainBtnFocus);
        //else
        //    csGlobal.MyDrawTexture(811, 492, txMainBtn);
        //csGlobal.MyDrawTexture(811, 492, txBtnMovOn);
    }
    void DrawText(float x, float y, float w, float h, string str){
        style = GUI.skin.label;
        style.fontSize = (int)(25 * s_scaleW);
        style.alignment = TextAnchor.UpperLeft;
        GUI.Label(new Rect(x * s_scaleW + csGlobal.left, y * s_scaleW + csGlobal.upper, w * s_scaleW, h * s_scaleH), str, style);
    }
    void DrawBoard()
    {
        if (m_bLoadingMark)
            return;

        int nBoardIndex = BOARD_INDEX_19;
        switch (m_nCurBoardSize)
        {
            case 6:
                nBoardIndex = BOARD_INDEX_06;
                break;
            case 9:
                nBoardIndex = BOARD_INDEX_09;
                break;
            case 13:
                nBoardIndex = BOARD_INDEX_13;
                break;
            default:
                nBoardIndex = BOARD_INDEX_19;
                break;
        }

        byte byX, byY;

        for (byY = 0; byY < m_nCurBoardSize; byY++)
        {
            for (byX = 0; byX < m_nCurBoardSize; byX++)
            {
                if (csGlobal.m_pyon == 0 && csGlobal.m_kwon == 2 && csGlobal.m_jang == 3)
                {
                    if (m_nCurScreenIndex == 5)
                    {
                        if (m_sExplain == "" || m_sExplain.Length < 3)
                        {
                            if (byX == 5 && byY == 3)
                            {   
                                Vector2 pt = ConvertPos_Logic2Real(13, 5, 3);
                                DrawMark(5, 3, txWS, pt);
                                
                                continue;
                            }

                        }
                    }


                }
                switch (m_wBoard[byY, byX] & 0x0F)
                {
                    case BLACK_STONE: DrawNormalMark(byX, byY, IMG_BLACK_STONE, nBoardIndex); break;
                    case WHITE_STONE: DrawNormalMark(byX, byY, IMG_WHITE_STONE, nBoardIndex); break;
                    case BLACK_LAND: DrawNormalMark(byX, byY, IMG_BLACK_LAND, nBoardIndex); break;
                    case WHITE_LAND: DrawNormalMark(byX, byY, IMG_WHITE_LAND, nBoardIndex); break;
                    case BLACK_STONELAND: DrawNormalMark(byX, byY, IMG_BLACK_STONELAND, nBoardIndex); break;
                    case WHITE_STONELAND: DrawNormalMark(byX, byY, IMG_WHITE_STONELAND, nBoardIndex); break;
                    case BLACK_STONETRI: DrawNormalMark(byX, byY, IMG_BLACK_STONETRI, nBoardIndex); break;
                    case WHITE_STONETRI: DrawNormalMark(byX, byY, IMG_WHITE_STONETRI, nBoardIndex); break;
                    case POINT_MARK: DrawNormalMark(byX, byY, IMG_POINT_MARK, nBoardIndex); break;
                    case CHAR_JPN_A: DrawNormalMark(byX, byY, IMG_CHAR_JPN_A, nBoardIndex); break;
                    case CHAR_JPN_I: DrawNormalMark(byX, byY, IMG_CHAR_JPN_I, nBoardIndex); break;
                    case CHAR_JPN_U: DrawNormalMark(byX, byY, IMG_CHAR_JPN_U, nBoardIndex); break;
                    case CHAR_EN_A: DrawNormalMark(byX, byY, IMG_CHAR_EN_A, nBoardIndex); break;
                    case CHAR_EN_B: DrawNormalMark(byX, byY, IMG_CHAR_EN_B, nBoardIndex); break;
                    case CHAR_EN_X: DrawNormalMark(byX, byY, IMG_CHAR_EN_X, nBoardIndex); break;
                    //default:
                    //    DrawNormalMark(byX, byY, 0, nBoardIndex);
                    //    break;
                }
            }
        }

        for (byY = 0; byY < m_nCurBoardSize; byY++)
        {
            for (byX = 0; byX < m_nCurBoardSize; byX++)
            {
                short wBoard = (short)(m_wBoard[byY, byX] & 0xF0);
                if (wBoard == 0)
                    continue;
                switch (wBoard)
                {
                    case ADD_BLACK_CIRCLE:
                        DrawNormalMark(byX, byY, IMG_BLACK_CIRCLE, nBoardIndex);
                        break;
                    case ADD_WHITE_CIRCLE:
                        if ((csGlobal.m_pyon == 0) &&
                            (csGlobal.m_kwon == 0) &&
                            (csGlobal.m_jang == 1) &&
                            (m_nCurScreenIndex == 57))
                            DrawNormalMark(byX, byY, IMG_CHAR_JPN_A, nBoardIndex);
                        else
                            DrawNormalMark(byX, byY, IMG_WHITE_CIRCLE, nBoardIndex);
                        break;

                    case ADD_DOWN_ARROW:
                        DrawNormalMark(byX, byY, IMG_DOWN_ARROW, nBoardIndex);
                        break;
                    case ADD_LEFT_ARROW:
                        DrawNormalMark(byX, byY, IMG_LEFT_ARROW, nBoardIndex);
                        break;
                    case ADD_UP_ARROW:
                        DrawNormalMark(byX, byY, IMG_UP_ARROW, nBoardIndex);
                        break;
                    case ADD_RIGHT_ARROW:
                        DrawNormalMark(byX, byY, IMG_RIGHT_ARROW, nBoardIndex);
                        break;

                    case ADD_DL_ARROW:
                        DrawNormalMark(byX, byY, IMG_DOWN_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_LEFT_ARROW, nBoardIndex);
                        break;
                    case ADD_LU_ARROW:
                        DrawNormalMark(byX, byY, IMG_LEFT_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_UP_ARROW, nBoardIndex);
                        break;
                    case ADD_UR_ARROW:
                        DrawNormalMark(byX, byY, IMG_UP_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_RIGHT_ARROW, nBoardIndex);
                        break;
                    case ADD_RD_ARROW:
                        DrawNormalMark(byX, byY, IMG_RIGHT_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_DOWN_ARROW, nBoardIndex);
                        break;

                    case ADD_RDL_ARROW:
                        DrawNormalMark(byX, byY, IMG_RIGHT_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_DOWN_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_LEFT_ARROW, nBoardIndex);
                        break;
                    case ADD_DLU_ARROW:
                        DrawNormalMark(byX, byY, IMG_DOWN_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_LEFT_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_UP_ARROW, nBoardIndex);
                        break;
                    case ADD_LUR_ARROW:
                        DrawNormalMark(byX, byY, IMG_LEFT_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_UP_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_RIGHT_ARROW, nBoardIndex);
                        break;
                    case ADD_URD_ARROW:
                        DrawNormalMark(byX, byY, IMG_UP_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_RIGHT_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_DOWN_ARROW, nBoardIndex);
                        break;

                    case ADD_DLUR_ARROW:
                        DrawNormalMark(byX, byY, IMG_DOWN_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_LEFT_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_UP_ARROW, nBoardIndex);
                        DrawNormalMark(byX, byY, IMG_RIGHT_ARROW, nBoardIndex);
                        break;
                }
            }
        }

        DrawNumber();
    }
    void DrawNormalMark(byte byX, byte byY, int nImgID, int nBoardIndex)
    {
        //ASSERT(byY < 19);
        //ASSERT(byX < 19);
        short wBoard = (short)(m_wBoard[byY, byX] & 0xC000);

        if ((csGlobal.m_pyon == 0) &&
            (csGlobal.m_kwon == 0) &&
            (csGlobal.m_jang == 1) &&
            (m_nCurScreenIndex == 57))
        {
            if (m_bAniStone)
            {
                if (((int)wBoard == ADD_UP_ANI) || (wBoard == ADD_DOWN_ANI))
                    return;
            }
        }
        else
        {
            if (m_bAniStone)
            {
                if ((int)wBoard == ADD_UP_ANI)
                {
                    if (nImgID > IMG_WHITE_STONETRI)
                        return;
                }
                else if (wBoard == ADD_DOWN_ANI)
                {
                    if (nImgID <= IMG_WHITE_STONETRI)
                        return;
                }
            }
        }

        if ((csGlobal.m_pyon == 0) &&
            (csGlobal.m_kwon == 1) &&
            (csGlobal.m_jang == 0) &&
            (m_nCurScreenIndex == 17))
        {
            if ((nImgID == IMG_LEFT_ARROW) && (byX == 4) && (byY == 0))
                byX = 5;
            if ((nImgID == IMG_RIGHT_ARROW) && (byX == 6) && (byY == 0))
                byX = 5;
        }

        int nBoardSize = 19;

        switch (nBoardIndex)
        {
            case BOARD_INDEX_19: nBoardSize = 19; break;
            case BOARD_INDEX_13: nBoardSize = 13; break;
            case BOARD_INDEX_09: nBoardSize = 9; break;
            case BOARD_INDEX_06: nBoardSize = 6; break;
        }

        Vector2 pt = ConvertPos_Logic2Real(nBoardSize, byX, byY);
        switch (nImgID)
        {
            case IMG_BLACK_STONE:
                DrawMark(byX, byY, txBS, pt);
                break;
            case IMG_WHITE_STONE:
                DrawMark(byX, byY, txWS, pt);
                break;
            case IMG_BLACK_LAND:
                if (m_nCurBoardSize == 6)
                    DrawMark(byX, byY, txBMark, pt);
                else
                    DrawMark(byX, byY, txBText[6], pt);
                break;
            case IMG_WHITE_LAND:
                if (m_nCurBoardSize == 6)
                    DrawMark(byX, byY, txWMark, pt);
                else
                    DrawMark(byX, byY, txWText[6], pt);
                break;
            case IMG_BLACK_STONELAND:
                DrawMark(byX, byY, txBS, pt);
                if (m_nCurBoardSize == 6)
                    DrawMark(byX, byY, txWMark, pt);
                else
                    DrawMark(byX, byY, txWText[6], pt);
                break;
            case IMG_WHITE_STONELAND:
                DrawMark(byX, byY, txWS, pt);
                if (m_nCurBoardSize == 6)
                    DrawMark(byX, byY, txBMark, pt);
                else
                    DrawMark(byX, byY, txBText[6], pt);
                break;
            case IMG_BLACK_STONETRI:
                DrawMark(byX, byY, txBS, pt);
                if (m_nCurBoardSize == 6)
                    DrawMark(byX, byY, txWMark, pt);
                else
                    DrawMark(byX, byY, txWText[7], pt);
                break;
            case IMG_WHITE_STONETRI:
                DrawMark(byX, byY, txWS, pt);
                if (m_nCurBoardSize == 6)
                    DrawMark(byX, byY, txBMark, pt);
                else
                    DrawMark(byX, byY, txBText[7], pt);
                break;
            case IMG_CHAR_JPN_A:
                DrawMark(byX, byY, txWText[0], pt);
                break;
            case IMG_CHAR_JPN_I:
                DrawMark(byX, byY, txWText[1], pt);
                break;
            case IMG_CHAR_JPN_U:
                DrawMark(byX, byY, txWText[2], pt);
                break;
            case IMG_CHAR_EN_A:
                DrawMark(byX, byY, txWText[3], pt);
                break;
            case IMG_CHAR_EN_B:
                DrawMark(byX, byY, txWText[4], pt);
                break;
            case IMG_CHAR_EN_X:
                DrawMark(byX, byY, txWText[5], pt);
                break;
            case IMG_POINT_MARK:
                DrawMark(byX, byY, txMark[0], pt);
                break;
            case IMG_DOWN_ARROW:
                if (m_nCurBoardSize == 13)
                    DrawMark(byX, byY, txUp, pt);
                else
                    DrawMark(byX, byY, txDown, pt);
                break;
            case IMG_LEFT_ARROW:
                DrawMark(byX, byY, txLeft, pt);
                break;
            case IMG_UP_ARROW:
                if (m_nCurBoardSize == 13)
                    DrawMark(byX, byY, txDown, pt);
                else
                    DrawMark(byX, byY, txUp, pt);
                break;
            case IMG_RIGHT_ARROW:
                DrawMark(byX, byY, txRight, pt);
                break;
            default:
                return;
        }
    }
    void DrawNumber()
    {
        byte byX, byY;

        for (byY = 0; byY < m_nCurBoardSize; byY++)
        {
            for (byX = 0; byX < m_nCurBoardSize; byX++)
            {
                byte byKind = (byte)((m_wBoard[byY, byX] & 0x3F00) >> 8);
                if (byKind != 0)
                {
                    short wBoard = (short)(m_wBoard[byY, byX] & 0xC000);
                    if (m_bAniStone)
                    {
                        if (((int)wBoard == ADD_UP_ANI) ||
                            (wBoard == ADD_DOWN_ANI))
                            continue;
                    }

                    int num = byKind;
                    Vector2 pt = ConvertPos_Logic2Real(m_nCurBoardSize, byX, byY);
                    if (((m_wBoard[byY, byX] & 0x0F) == BLACK_STONE) ||
                        ((m_wBoard[byY, byX] & 0x0F) == BLACK_LAND))
                    {   
                        DrawMark(byX, byY, txWNum[num - 1], pt);
                    }
                    else
                    {   
                        DrawMark(byX, byY, txBNum[num - 1], pt);
                    }
                }
            }
        }
    }
    void DrawSpecialEffect()
    {
        if ((csGlobal.m_pyon == 0) &&
            (csGlobal.m_kwon == 0) &&
            (csGlobal.m_jang == 1))
        {
            if (m_nCurScreenIndex >= 9 && m_nCurScreenIndex <= 15)
            {
                if (m_nCurScreenIndex <= 11)
                    txNigiri = Resources.Load<Texture>("PNG/EX-1/EX1_nigiri_1");
                else if (m_nCurScreenIndex == 12)
                    txNigiri = Resources.Load<Texture>("PNG/EX-1/EX1_nigiri_2");
                else if (m_nCurScreenIndex == 13)
                    txNigiri = Resources.Load<Texture>("PNG/EX-1/EX1_nigiri_3");
                else
                    txNigiri = Resources.Load<Texture>("PNG/EX-1/EX1_nigiri_4");

                //DrawMark(0, 0, txNigiri, new Vector2(176, 93));//csc remove
                //DrawMark(0, 0, txNigiri, new Vector2(174.5f, 91.0f));//csc add
                DrawMark(0, 0, txNigiri, new Vector2(0,0 ));//csc add
            }
        }
    }
    void ProcBackward()
    {        
        //at first erase mark
        
        killMyTimer(TE_ONOFF);
        if (m_bAnimationStatus)
        {
            killMyTimer(TE_ANIMATION);
            m_bAnimationStatus = false;
        }

        killMyTimer(TE_DRAW_EXPLAIN);
        m_bDrawExplain = false;

        do
        {
            m_nCurScreenIndex--;
			LoadExplain();
        } while (m_stScreenInfo.nContinueScreen == 1 && m_nCurScreenIndex > 0);

        m_nOpenClose = 0;
        m_bAniStone = true;
        setMyTimer(TE_ONOFF, TMS_ONOFF);

        SetGuide();

        m_nDrawExplainEndIndex = 0;
        DrawExplainText();

        SetTitleText();
        SetBoard();
        SetCharacter();
        SetMesWnd();

        if (m_stScreenInfo.nKifuReplay == 0)
        {
            if ((csGlobal.m_pyon == 0) &&
                (csGlobal.m_kwon == 0) &&
                (csGlobal.m_jang == 0) &&
                ((m_nCurScreenIndex == 44) ||
                 (m_nCurScreenIndex == 45)))
            {
                setMyTimer(TE_DRAW_EXPLAIN, TMS_DRAW_EXPLAIN);
                m_bDrawExplain = true;
            }
            else
            {
                if (m_stScreenInfo.nATStatus == 0)
                {
                    if (g_bPutStone)
                        setMyTimer(TE_ANIMATION, g_nKifuPlaySpeed);
                    else
                        setMyTimer(TE_ANIMATION, g_nAnimSpeed);
                    m_bAnimationStatus = true;
                }
                else
                {
                    setMyTimer(TE_DRAW_EXPLAIN, TMS_DRAW_EXPLAIN);
                    m_bDrawExplain = true;
                }
            }
        }
    }
    public void OnCancel() {
        if (m_nCurScreenIndex > 0)
        {
            //Globals.playSE(MySoundManager.se_cancel);
            csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
            ProcBackward();
        }
    }
  
    public void fromStart()
    {
        csGlobal.SetStatus(csGlobal.EX1_ExplainScene);
        csGlobal.SoundEffect(csGlobal.SOUND_SET);
        //Globals.playSE(MySoundManager.se_set);
        //Globals.stopBGM();

        m_nShowAnimate = 0;
        m_bDrawExplain = false;
        m_bAniStone = true;
        m_nOpenClose = 0;
        m_bAnimationStatus = false;
        m_nCurScreenIndex = 0;
        m_nCurChangeIndex = 0;
        m_nDrawExplainEndIndex = 0;
        m_nExplainLenth = 0;
        //m_narrayMoveCount = new int[MAX_BOARD_CHANGE_COUNT];
        for (int i = 0; i < MAX_BOARD_CHANGE_COUNT; i++ )
        {
            m_narrayMoveCount[i] = 0;
        }
        m_stScreenInfo.init();
        m_stScreenInfo.nFaceDirection = FACE_FRONT;
        m_stScreenInfo.nWindowStatus = WINDOW_CLOSE;
        for (int i = 0; i < MAX_BOARD_CHANGE_COUNT; i++)
        {
            for (int j = 0; j < MAX_MOVE_COUNT; j++)
            {
                m_stMoveInfo[i, j].init();
            }
        }
        //m_sTitle[0] = ""; m_sTitle[1] = ""; m_sTitle[2] = "";
        m_sExplain = "";
        m_sCaption = "";

		//< No.231 
		if ( m_sSubTitle.Length >= 1 )
			m_sSubTitle [0] = "";
		if ( m_sSubTitle.Length >= 2 )
			m_sSubTitle [1] = ""; 
		// m_sSubTitle = new string[2];
		//>

        ChangeBoardByMove();

        m_nCurScreenIndex = -1;

        SetTitleText();
        SetBoard();
        SetMesWnd();
        SetCharacter();

        ProcContinue();

        m_nAction = 4;
        m_nFrame = 0;


    }
    Vector2 ConvertPos_Logic2Real(int nBoardSize, int x, int y)
    {
        Vector2 ret = Vector2.one;

        switch (nBoardSize)
        {
            case 19:
                {
                    //ret.x = 10 + x * 27;//csc remove
                    //ret.y = 10 + y * 27;//csc remove
                    ret.x = 9 + x * 26.95f;//csc add
                    ret.y = 9 + y * 26.95f;//csc add
                }
                break;
            case 13:
                {
                    //ret.x = 0 + x * 41;//csc remove
                    //ret.y = 0 + y * 41;//csc remove
                    ret.x = 0 + x * 40.5f;//csc add
                    ret.y = 0 + y * 40.5f;//csc add
                }
                break;
            case 9:
                {
                    //ret.x = -8 + x * 60;//csc remove
                    //ret.y = -4 + y * 60;//csc remove
                    ret.x = -2 + x * 58.5f;//csc add
                    ret.y = -4 + y * 58.5f;//csc add
                }
                break;
            case 6:
                {
                    ret.x = -15 + x * 90;
                    ret.y = -15 + y * 90;
                }
                break;
        }

        return ret;
    }
    void DrawMark(byte byX, byte byY, Texture tx, Vector2 pt) {
        GUI.DrawTexture(new Rect(pt.x * s_scaleW + csGlobal.left, pt.y * s_scaleH + csGlobal.upper,
            tx.width * s_scaleW / 2, tx.height * s_scaleH / 2), tx);//csc scale
    }

    void DrawMesWnd(Texture tx, Rect rect) {
        float a;
        a = (float)m_nTextAlpha / 255;
        if (a < 0)
            a = 0;
        if (a > 1)
            a = 1;
        if (csGlobal.isWaitingOut == true)
            GUI.color = csGlobal.colorOut;
        else
            GUI.color = new Color(1, 1, 1, a/*alpha_MesWnd*/);
        GUI.DrawTexture(rect, tx);

         GUI.color = csGlobal.colorOut;
        
    }

    /// <summary>
    /// ////////////////Test for GUI
    /// </summary>
    ///
    void OnGUI() {
		s_width = Screen.width;
        s_height = Screen.height;
        s_scaleW = csGlobal.scaleW;
        s_scaleH = csGlobal.scaleW;        //GUI.DrawTexture(new Rect(0, 0, s_scaleW * 551, s_scaleH*551), Resources.Load<Texture>("PNG/基盤/COMN_board6"));
        GUI.depth = 2;
        GUI.color = csGlobal.colorOut;
        drawBackGround();
    }

	void DrawTitle() 
	{
		textTitle0.text = m_sTitle [0];
		textTitle0_shadow.text = m_sTitle [0];
		textTitle1.text = m_sTitle [1];
		textTitle1_shadow.text = m_sTitle [1];
		textTitle2.text = m_sTitle [2];
		textTitle2_shadow.text = m_sTitle [2];
	}

    //FirstSun
    private void OnMouseUp(Vector2 pos)
    {
        Debug.Log($"csExplainMgr: OnMouseUp called with pos: {pos}, isMenuBtnDown: {isMenuBtnDown}, isBackBtnDown: {isBackBtnDown}, isMovOnBtnDown: {isMovOnBtnDown}");
        //csc add
        if (isMenuBtnDown && csGlobal.isMouseInTexture(pos, 889, 13, txBtnMenu))
        {
            Debug.Log("csExplainMgr: Menu button clicked!");
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_ExplainScene:
                case csGlobal.EX1_Kifu:
                    GotoMenuDialog();
                    break;
            }
            resetMainBtnFlag();
            return;
        }
        if (csGlobal.nStatus == csGlobal.EX1_Kifu)
        {
            //
            if (isPrevMoveBtnDown && csGlobal.isMouseInTexture(pos, 17, 492, txMainBtn))
            {
                switch (csGlobal.nStatus)
                {
                    case csGlobal.EX1_Kifu:
                        OnKifuPrev();
                        break;
                }

                resetMainBtnFlag();
                return;
            }
            //
            if (isNextMoveBtnDown && csGlobal.isMouseInTexture(pos, 154, 492, txMainBtn))
            {
                switch (csGlobal.nStatus)
                {
                    case csGlobal.EX1_Kifu:
                        OnKifuNext();
                        break;
                }
                resetMainBtnFlag();
                return;
            }
        }
        
        ////
        //if (isAnswerBtnDown && csGlobal.isMouseInTexture(pos, 650, 500, txMainBtn))
        //{
        //}
        ////
        //if (isUndoBtnDown && csGlobal.isMouseInTexture(pos, 785, 500, txMainBtn))
        //{
        //}
        //
        if (isBackBtnDown && csGlobal.isMouseInTexture(pos, 674, 492, txMainBtn))
        {
            Debug.Log("csExplainMgr: Back button clicked!");
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_ExplainScene:
                case csGlobal.EX1_Kifu:
                    OnCancel();
                    break;
                case csGlobal.EX1_Menu:
                    break;
            }

            resetMainBtnFlag();
            return;
        }
        //
        if (isMovOnBtnDown && csGlobal.isMouseInTexture(pos, 811, 492, txMainBtn))
        {
            Debug.Log("csExplainMgr: Move On (OK) button clicked!");
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_ExplainScene:
                case csGlobal.EX1_Kifu:
                    OnOK();
                    break;
                case csGlobal.EX1_Menu:
                    break;
            }

            resetMainBtnFlag();
            return;
        }
        else if (isCloseBtnDown && csGlobal.isMouseInTexture(pos, 916, (ptMesWnd.y - 17), txBtnClose))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_ExplainScene:
                    if (ptMesWnd.y == 360f - 3 || ptMesWnd.y == 460f - 3)
                    {
                        if (m_stScreenInfo.nWindowStatus == WINDOW_CONTINUE)
                        {
                            if (m_nShowAnimate == 0)
                            {
                                m_nShowAnimate = 1;
                                bShowMesWnd = true;
                                m_nTextAlpha = 0;
                                m_nAniMesWndOn = 0;
                            }
                            else if (m_nShowAnimate == 1)
                            {
                                m_nAniMesWndOff = 0;
                                m_nShowAnimate = 0;
                            }
                        }
                        csGlobal.SoundEffect(csGlobal.SOUND_WINDOWS);
                    }

                    //bShowMesWnd = !bShowMesWnd;
                    break;
                case csGlobal.EX1_Menu:
                    break;
            }
            resetMainBtnFlag();
            return;
        }
        else
        {
            //if user click screen only not button
            switch (csGlobal.nStatus)
            {
                case csGlobal.EX1_ExplainScene:
                    if (ptMesWnd.y == 460f - 3)
                    {
                        if (m_stScreenInfo.nWindowStatus == WINDOW_CONTINUE)
                        {
                            if (m_nShowAnimate == 0)
                            {
                                m_nShowAnimate = 1;
                                bShowMesWnd = true;
                                m_nTextAlpha = 0;
                                m_nAniMesWndOn = 0;
                            }
                            else if (m_nShowAnimate == 1)
                            {
                                m_nAniMesWndOff = 0;
                                m_nShowAnimate = 0;
                            }
                        }
                        else
                        {
                            OnOK();
                        }
                        csGlobal.SoundEffect(csGlobal.SOUND_WINDOWS);
                    }
                    else
                    {
                        OnOK();
                    }
                    //bShowMesWnd = !bShowMesWnd;
                    break;
                case csGlobal.EX1_Kifu:
                    OnOK();
                    break;
                case csGlobal.EX1_Menu:
                    break;
            }

            //way1
            //switch (csGlobal.nStatus)
            //{
            //    case csGlobal.EX1_ExplainScene:
            //    case csGlobal.EX1_Kifu:
            //        OnOK();
            //        break;
            //    case csGlobal.EX1_Menu:
            //        break;
            //}

            resetMainBtnFlag();
            return;
        }
       

    }
    //FirstSun
    private void OnMouseDown(Vector2 pos)
    {
        Debug.Log($"csExplainMgr: OnMouseDown called with pos: {pos}");
        //csc add
        if (csGlobal.isMouseInTexture(pos, 889, 13, txBtnMenu))
        { 
            isMenuBtnDown = true;
            Debug.Log("csExplainMgr: Menu button down detected");
        }
        if (csGlobal.nStatus == csGlobal.EX1_Kifu)
        {
            //
            if (csGlobal.isMouseInTexture(pos, 17, 492, txMainBtn))
            { isPrevMoveBtnDown = true; }
            //
            if (csGlobal.isMouseInTexture(pos, 154, 492, txMainBtn))
            { isNextMoveBtnDown = true; }
        }
        
        ////
        //if (csGlobal.isMouseInTexture(pos, 650, 500, txMainBtn))
        //{ isAnswerBtnDown = true; }
        ////
        //if (csGlobal.isMouseInTexture(pos, 785, 500, txMainBtn))
        //{ isUndoBtnDown = true; }
        //
        if (csGlobal.isMouseInTexture(pos, 674, 492, txMainBtn))
        { isBackBtnDown = true; }
        //
        if (csGlobal.isMouseInTexture(pos, 811, 492, txMainBtn))
        { isMovOnBtnDown = true; }

        if (csGlobal.isMouseInTexture(pos, 916, (ptMesWnd.y - 17), txBtnClose))
        { isCloseBtnDown = true; }

    }
    private void resetMainBtnFlag()
    {
        isMenuBtnDown = false;
        isPrevMoveBtnDown = false;
        isNextMoveBtnDown = false;
        //isAnswerBtnDown = false;
        //isUndoBtnDown = false;
        isBackBtnDown = false;
        isMovOnBtnDown = false;

        isCloseBtnDown = false;
        //
        //isNextBtnDown = false;
        //isReturnBtnDown = false;
        //isUpBtnDown = false;
        //isDownBtnDown = false;
        //isBoardDown = false;
    }
}
