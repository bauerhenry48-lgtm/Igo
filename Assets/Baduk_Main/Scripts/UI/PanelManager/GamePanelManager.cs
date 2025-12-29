using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OYC.TransformUtil;
using System.Threading;
//using SFB;
using System.IO;
using nn.hid;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public enum GAME_MENU_TYPE
    {
        GAME_MENU_DEFAULT = 0,
        GAME_MENU_PLAY = 0,
        GAME_MENU_REPLAY,
        GAME_MENU_INPUT,
        GAME_MENU_REINPUT,
        //GAME_MENU_EXPLAY,
    };
    public enum GAME_MENU_ITEMS
    {
        ID_MENU_CLOSE = 0,
        ID_MENU_RESIGN,
        ID_MENU_SAVE,
        ID_MENU_OPTION,
        ID_MENU_2TITLE,

        MENU_BTN_COUNT,

        ID_MENU_RESTART = ID_MENU_RESIGN,
        ID_MENU_INPUTEND = ID_MENU_RESIGN,
        ID_MENU_REINPUT = ID_MENU_RESIGN,
        ID_MENU_PAUSE = ID_MENU_SAVE,
    };
    public enum KEDIT_TYPES
    {
        KEDIT_TR = 0,
        KEDIT_RC,
        KEDIT_LT,
    };
    public enum GAME_RESULT
    {
        RESULT_NONE = -1,
        RESULT_WIN_1P,
        RESULT_WIN_2P,
        RESULT_DRAW,

        RESULT_WIN_BLACK,
        RESULT_WIN_WHITE
    };
    public enum ENDING_TYPES
    {
        ENDING_NONE = -1,
        ENDING_NORMAL = 0,      // pass-pass ending
        ENDING_TORYO,           // toryo ending
        ENDING_KIFUOVER,        // kifu over, and so on draw ending.
        ENDING_TIMEOUT,         // timeout ending
    };
    public class HINT_MOVE
    {
        public BYTE byHintPosX;
        public BYTE byHintPosY;
        public int nHintColor;
    };
    // by KWJ added.
    // in all state global using
    public enum ANIM_STATE
    {
        ANIM_NONE = 0,              // 追加に表示するアニメーがない状態。
        ANIM_GAME_START,            // 新しい対局を始めるアニメを再生する状態
        ANIM_GAME_END,              // 対局結果のアニメを表示する状態
        ANIM_PUT_STONE,             // 石を打つアニメーを再生する状態
    };
    public enum GAME_BTN_LIST
    {
        //ID_BTN_MENU = 0,//remove
        // BTN_STU_GAME_PLAY
        ID_BTN_GP_MENU = 0,//add
        ID_BTN_GP_PUTSTONE,
        ID_BTN_GP_RETRACT,
        ID_BTN_GP_PASS,
        ID_BTN_GP_AREA,
        ID_BTN_GP_HINT,
        //ID_BTN_GP_CONFIRMEND,
        // BTN_STU_KIFU_CONFIRM,
        ID_BTN_KC_DECISION,
        ID_BTN_KC_CANCEL,
        // BTN_STU_KIFU_PLAY
        ID_BTN_KP_MENU,//add
        ID_BTN_KP_PLAY,
        ID_BTN_KP_STOP,
        ID_BTN_KP_NEXT,
        ID_BTN_KP_PREV,
        ID_BTN_KP_END,
        ID_BTN_KP_BEGIN,
        // BTN_STU_KIFU_INPUT,
        ID_BTN_KI_MENU,//add
        ID_BTN_KI_PUTSTONE,
        ID_BTN_KI_RETRACT,
        ID_BTN_KI_PASS,
        ID_BTN_KI_AREA,
        // BTN_STU_GAME_AREA
        ID_BTN_GA_NEXT,
        ID_BTN_GA_DEL,
        ID_BTN_GA_WHITE,
        ID_BTN_GA_BLACK,
        // BTN_STU_GAME_END
        ID_BTN_GE_SELECT,
        ID_BTN_GE_DEL,
        ID_BTN_GE_WHITE,
        ID_BTN_GE_BLACK,
        //// BTN_STU_EXGAME_END
        //ID_BTN_EGE_NEXT,

        ID_BTN_COUNT,
    };
    public enum GAME_BTN_STATUS
    {
        BTN_STU_NON = -1,
        BTN_STU_GAME_PLAY,
        BTN_STU_KIFU_CONFIRM,
        BTN_STU_KIFU_PLAY,
        BTN_STU_KIFU_INPUT,
        BTN_STU_GAME_AREA,
        BTN_STU_GAME_END,
        //BTN_STU_EXGAME_END,

        BTN_STATUS_COUNT,
    };
    public enum ID_TIMERS
    {
        ID_TIMER_0 = 0,
        ID_TIMER_1, ID_TIMER_2, ID_TIMER_3,
        ID_TIMER_4, ID_TIMER_5, ID_TIMER_6,
        ID_TIMER_7,
        TIMER_COUNT
    };
    public enum MSG_DATA
    {
        MSG_NONE = -1,
        MSG_1P_BLACK = 0,
        MSG_2P_BLACK,
        MSG_PLAYER_BLACK,
        MSG_CPU_BLACK,

        MSG_ATARI,
        MSG_PAE,
        MSG_PRESTONE,
        MSG_NOPLACE,
        MSG_PASS
    };
    public enum AREA_MODE
    {
        AREA_NONE = -1,
        AREA_GA_DEL = 0,
        AREA_GA_WHITE,
        AREA_GA_BLACK,
        AREA_GE_DEL,
        AREA_GE_WHITE,
        AREA_GE_BLACK,
    };

    public class GamePanelManager : KeyEventHandler, MessageControlEvent
    {
        public static GamePanelManager ME;

        [Header("General UI")]
        public GameObject UIManager;
        public GameObject COMN_nullBlack;
        public GameObject BGObj;
        public Texture[] BGTextures;
        [Header("Game UI")]
        public GameTitle m_GameTitle;
        public GameInfo m_GameInfo;
        public PlayerInfo m_BPInfo;
        public PlayerInfo m_WPInfo;
        public GameMsg m_GameMsg;
        public GameKifu m_GameKifu;

        [Header("Menu UI")]
        public GameObject[] SideMenus;
        public GameObject[] SideBtns;
        public GameObject[] PopupMenus;

        public Texture[] AreaBtnTextures;
        public Texture[] SideBtnTextures1;
        public Texture[] SideBtnTextures2;
        AREA_MODE mAreaEditMode = AREA_MODE.AREA_NONE;
        [Header("Game Other UI")]
        public GameObject NigiriDlg;
        public GameObject GameStartAnim;
        public GameObject GameWinAnim;
        public GameObject GameLoseAnim;
        public GameObject GameDrowAnim;


        [Header("Board Objects")]
        GameObject CurrentBoardObj;
        public GameObject Board9Obj;
        public GameObject Board13Obj;
        public GameObject Board19Obj;

        byte[] byBoard = new byte[361];
        public Texture[] BoardObjTextures;//보드판에서 쓰는 texture들을 모아둔다.

        public GameObject stoneCursor9;
        public GameObject stoneCursor13;
        public GameObject stoneCursor19;

        public GameObject stoneEffect9;
        public GameObject stoneEffect13;
        public GameObject stoneEffect19;

        public GameObject area9Obj;
        public GameObject area13Obj;
        public GameObject area19Obj;

        public GameObject stoneNumber9;
        public GameObject stoneNumber13;
        public GameObject stoneNumber19;

        public GameObject stoneRect9;
        public GameObject stoneRect13;
        public GameObject stoneRect19;

        public GameObject jongsok19;

        [Header("Properties")]
        Vector2 m_ptCursor = new Vector2();
        WND_LIST nPrevWnd = WND_LIST.WND_NONE;
        bool bBackReq;

        [Header("Keypress")]
        //bool isKeyUP = false;
        //bool isKeyDown = false;
        bool isKeyLeft = false;
        bool isKeyRight = false;
        //float KeyUP_PressTime = 0;
        //float KeyDown_PressTime = 0;
        float KeyLeft_PressTime = 0;
        float KeyRight_PressTime = 0;

        private bool canClickBtn = true;
        private float MicroClickBtn = 0f;
        private HoldBtnState upholdState = HoldBtnState.none;
        private HoldBtnState downholdState = HoldBtnState.none;

        [Header("Call Block")]//함수 callback을 위한 block변수들
        int Block_Window_Flag = MBridge.CALLBACK_BLOCK_END;
        //restart game
        int Block_ProcRestart_InReplay_IDS_REOPEN = MBridge.CALLBACK_BLOCK_END;
        int Block_ProcRestart_InReplay_IDS_REOPEN_RETURN = 0;
        int Block_ProcRestart_InReplay_IDS_REOPEN1 = MBridge.CALLBACK_BLOCK_END;
        int Block_ProcRestart_InReplay_IDS_REOPEN1_RETURN = 0;
        int Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET = MBridge.CALLBACK_BLOCK_END;
        int Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET_RETURN = 0;
        //kifu_input
        int Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT = MBridge.CALLBACK_BLOCK_END;
        int Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT_RETURN = 0;
        int Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU = MBridge.CALLBACK_BLOCK_END;
        int Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU_RETURN = 0;
        //KifuConfirm
        int Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET = MBridge.CALLBACK_BLOCK_END;
        int Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET_RETURN = 0;
        void Awake()
        {
            ME = this;
        }
        private void Start()
        {
            //Board19Obj.SetActive(false);
            //Board13Obj.SetActive(false);
            //Board9Obj.SetActive(false);
            for (int y = 0; y < 9; y++)
            {
                for (int x = 0; x < 9; x++)
                {
                    GameObject stone = Board9Obj.transform.GetChild<Transform>("bg/Grid")
                        .GetChild(y).GetChild(x).GetChild<Transform>("stone").gameObject;
                    stone.GetComponent<UIWidget>().depth = 10 + y;
                }
            }
            for (int y = 0; y < 13; y++)
            {
                for (int x = 0; x < 13; x++)
                {
                    GameObject stone = Board13Obj.transform.GetChild<Transform>("bg/Grid")
                        .GetChild(y).GetChild(x).GetChild<Transform>("stone").gameObject;
                    stone.GetComponent<UIWidget>().depth = 10 + y;
                }
            }
            for (int y = 0; y < 19; y++)
            {
                for (int x = 0; x < 19; x++)
                {
                    GameObject stone = Board19Obj.transform.GetChild<Transform>("bg/Grid")
                        .GetChild(y).GetChild(x).GetChild<Transform>("stone").gameObject;
                    stone.GetComponent<UIWidget>().depth = 10 + y;
                }
            }
        }
        void changeAppletMode(Applet_MODE mode)
        {
            // Skip controller applet calls in Unity Editor to prevent infinite loops
            #if UNITY_EDITOR
            if (mode == Applet_MODE.Two_Mode)
            {
                Globals.applet_Mode = Applet_MODE.Two_Mode;
                SetControllerMode((int)Globals.applet_Mode);
                updateBtnTextures();
            }
            else if (mode == Applet_MODE.One_Mode)
            {
                Globals.applet_Mode = Applet_MODE.One_Mode;
                SetControllerMode((int)Globals.applet_Mode);
                updateBtnTextures();
            }
            return;
            #endif

            if(mode == Applet_MODE.Two_Mode)
            {
                if (Globals.Is2PGame() && Globals.applet_Mode != Applet_MODE.Two_Mode)
                {
                    // Add timeout to prevent infinite loop
                    float timeout = 10.0f; // 10 seconds timeout
                    float startTime = Time.time;
                    
                    int maxIterations = 1000; // Maximum iterations to prevent infinite loop
                    int iterationCount = 0;
                    
                    while (iterationCount < maxIterations)
                    {
                        iterationCount++;
                        
                        // Check timeout
                        if (Time.time - startTime > timeout)
                        {
                            Debug.LogWarning("GamePanelManager: changeAppletMode timeout for Two_Mode, setting mode directly");
                            Globals.applet_Mode = Applet_MODE.Two_Mode;
                            break;
                        }
                        
                        bool bol_value = ControllerAppletScript.ShowControllerSupportApplet(2);
                        if (bol_value == true)
                        {
                            if (ControllerAppletScript.checkCorrect2PMode())
                            {
                                Globals.applet_Mode = Applet_MODE.Two_Mode;
                                //updateBtnTextures();
                                break;
                            }
                        }
                    }
                    
                    if (iterationCount >= maxIterations)
                    {
                        Debug.LogWarning("GamePanelManager: changeAppletMode reached max iterations for Two_Mode, setting mode directly");
                        Globals.applet_Mode = Applet_MODE.Two_Mode;
                    }
                }

                SetControllerMode((int)Globals.applet_Mode);
                updateBtnTextures();
            }
            else if (mode == Applet_MODE.One_Mode)
            {
                if (Globals.applet_Mode != Applet_MODE.One_Mode)
                {
                    // Add timeout to prevent infinite loop
                    float timeout = 10.0f; // 10 seconds timeout
                    float startTime = Time.time;
                    
                    int maxIterations = 1000; // Maximum iterations to prevent infinite loop
                    int iterationCount = 0;
                    
                    while (iterationCount < maxIterations)
                    {
                        iterationCount++;
                        
                        // Check timeout
                        if (Time.time - startTime > timeout)
                        {
                            Debug.LogWarning("GamePanelManager: changeAppletMode timeout for One_Mode, setting mode directly");
                            Globals.applet_Mode = Applet_MODE.One_Mode;
                            break;
                        }
                        
                        bool bol_value = ControllerAppletScript.ShowControllerSupportApplet(1);
                        if (bol_value == true)
                        {
                            Globals.applet_Mode = Applet_MODE.One_Mode;
                            break;
                        }
                    }
                    
                    if (iterationCount >= maxIterations)
                    {
                        Debug.LogWarning("GamePanelManager: changeAppletMode reached max iterations for One_Mode, setting mode directly");
                        Globals.applet_Mode = Applet_MODE.One_Mode;
                    }
                }
                SetControllerMode((int)Globals.applet_Mode);
                updateBtnTextures();
            }
        }
        public void updateBtnsByControllerMode(Applet_MODE mode)
        {
            Globals.applet_Mode = mode;
            SetControllerMode((int)Globals.applet_Mode);
            updateBtnTextures();
        }
        public void onStartWindow(WND_LIST prevWndID, bool isBackReq = false)
        {

            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
            nPrevWnd = prevWndID;
            bBackReq = isBackReq;
            
            // If returning from OptionPanel, only apply settings without restarting
            // Check this FIRST before any initialization, even if gameObject is inactive
            if (prevWndID == WND_LIST.WND_OPTION)
            {
                // Ensure gameObject is active
                if (gameObject.activeSelf == false)
                {
                    gameObject.SetActive(true);
                }
                
                // Just update the display and apply option changes, don't restart the game
                Block_Window_Flag = MBridge.CALLBACK_BLOCK_END;
                UpdateGameInfo();
                UpdateGameMsg();
                UpdateGameKifu();
                DrawStone();
                DrawStoneNumber(); // Update stone numbers based on new settings
                DrawLastMark(); // Update last mark based on new settings
                
                // Setup mouse handlers after drawing stones
                SetupStones();
                
                // Play fade in animation
                COMN_nullBlack.GetComponent<Animator>().Play("FadeIn_01");
                return; // Don't continue with initialization
            }
            
            if(gameObject.activeSelf == false)//게임화면이 표준으로 시작
            {
                gameObject.SetActive(true);
                GamePanelManager_constructor();
            }
            else//게임도중에 다른화면으로 이행하였다가 왔다는 의미이다.
            {
                Block_Window_Flag = MBridge.CALLBACK_BLOCK_END;
            }
            //화면의 시작animation들을 실행시킨다.
            COMN_nullBlack.GetComponent<Animator>().Play("FadeIn_01");//20ms

            //isKeyUP = false;
            //isKeyDown = false;
            isKeyLeft = false;
            isKeyRight = false;
            //KeyUP_PressTime = 0;
            //KeyDown_PressTime = 0;
            KeyLeft_PressTime = 0;
            KeyRight_PressTime = 0;

            // Setup mouse click handlers for all buttons and stones immediately
            try
            {
                Debug.Log("GamePanelManager: onStartWindow - About to call SetupButtons");
                SetupButtons();
                Debug.Log("GamePanelManager: onStartWindow - SetupButtons completed");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"GamePanelManager: Error in SetupButtons: {e.Message}\n{e.StackTrace}");
            }
            
            try
            {
                Debug.Log("GamePanelManager: onStartWindow - About to call SetupStones");
                SetupStones();
                Debug.Log("GamePanelManager: onStartWindow - SetupStones completed");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"GamePanelManager: Error in SetupStones: {e.Message}\n{e.StackTrace}");
            }
            
            // Also invoke onAfterStartAction after animations complete
            Invoke("onAfterStartAction", 0.5f);

        }
        public void onAfterStartAction()
        {
            //시작animation이 끝난후 처리를 한다.
            Debug.Log("GamePanelManager: onAfterStartAction called");
            
            // Setup mouse click handlers for all buttons and stones again (in case they weren't ready before)
            try
            {
                Debug.Log("GamePanelManager: onAfterStartAction - About to call SetupButtons");
                SetupButtons();
                Debug.Log("GamePanelManager: onAfterStartAction - SetupButtons completed");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"GamePanelManager: Error in SetupButtons (onAfterStartAction): {e.Message}\n{e.StackTrace}");
            }
            
            try
            {
                Debug.Log("GamePanelManager: onAfterStartAction - About to call SetupStones");
                SetupStones();
                Debug.Log("GamePanelManager: onAfterStartAction - SetupStones completed");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"GamePanelManager: Error in SetupStones (onAfterStartAction): {e.Message}\n{e.StackTrace}");
            }
        }
        IEnumerator onDestoryAction(WND_LIST nextWnd, bool isBackReq = false)
        {
            UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
            if (isBackReq == false)//게임이 표준적으로 끝나서 다음 화면으로 이행할떄
            {
                Destroy((int)nextWnd);
                //화면의 끝날때animation들을 실행시킨다.
                COMN_nullBlack.GetComponent<Animator>().Play("FadeOut_01");//20ms disappear효과
                yield return new WaitForSeconds(0.4f);

                StopAllCoroutines();
                gameObject.SetActive(false);
                UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_GAME, nextWnd, isBackReq);
            }
            else//게임도중에 다른 화면으로 이행하여야 할떄
            {
                COMN_nullBlack.GetComponent<Animator>().Play("FadeOut_01");//20ms disappear효과
                yield return new WaitForSeconds(0.4f);
                UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_GAME, nextWnd, isBackReq);
            }

            if ((nextWnd >= 0) && (nextWnd != WND_LIST.WND_OPTION && nextWnd != WND_LIST.WND_KIFU_SAVE))
                SoundManager.ME.StopBGM();
            CIgoYomiage.ME.YomiAgeSoundStop();

            //끝내기animation이 끝난후 처리를 한다.
        }

        // Main Member Functions.
        public void GamePanelManager_constructor()
        {
            Block_Window_Flag = MBridge.CALLBACK_BLOCK_END;
            //m_sBScoreText = "";
            //m_sWScoreText = "";
            //m_sGomiText = "";
            //m_sTotalScoreText = "";

            m_bReadState = Constants.FALSE;
            //m_pRule = new Rule();
            //m_pSetInfo = new PLAY_SETTING();
            //m_pEditEngine = new CMiniEngine();

            m_bKifuEdit = Constants.FALSE;
            //m_nKEditMode = 0;

            m_bShowArea = Constants.FALSE;

            m_nPreStatus = GameEngineInterface.DoSS_GetStatus();
            GameEngineInterface.DoSetModifiedFlag(0/*Constants.FALSE*/);
            //g_pSS_Interface->SS_RegisterTimerProc(GameDrawTimerProc, this);
            m_nOtherSelecting = 0;
            m_bFirst = Constants.TRUE;

            //m_nNigiriFocus = 0;

            //m_bDrawResult = Constants.FALSE;
            //m_nGameMsg = -1;
            m_nCursorID = -1;
            //m_nStatusBar = STB_NONE;
            //m_nStatusBar1 = STB_NONE;

            //m_bStop5Beep = Constants.FALSE;

            m_nNigiriResult = -1;

            m_HintMove = new HINT_MOVE();
            m_HintMove.nHintColor = Common.SS_NONE;

            //m_nNextWnd = -1;

            //            SetTimeLimits(0, 2);

            //# ifdef _USER_GAME_WIN_
            //            g_nUserGameWin = 0;
            //#endif

            //m_bTimerEvent = Constants.FALSE;
            m_bHideCursor = Constants.FALSE;
            m_bRetract = Constants.FALSE;

            mAreaEditMode = AREA_MODE.AREA_NONE;//csc add
            ////< lus pair game
            //m_bPairThink = Constants.FALSE;
            ////>
            OnCreate();
        }
        void OnCreate()
        {
            m_nBgmType = Globals.g_OptionInfo.GetPlayBGM();
            if (m_nBgmType < 0) m_nBgmType = 0;
            if (m_nBgmType == 0)
                m_nBgmType = (int)(Globals.GetTickCount() % 3 + 1);

            if (Globals.g_OptionInfo.GetPlayBGType() == 0)
                m_nBGIndex = (int)(Globals.GetTickCount() % 3);
            else
                m_nBGIndex = Globals.g_OptionInfo.GetPlayBGType() - 1;
            if (m_nBGIndex < 0) m_nBGIndex = 0;
            if (m_nBGIndex > 2) m_nBGIndex = 2;
            BGObj.GetComponent<UITexture>().mainTexture = BGTextures[m_nBGIndex];

            m_bFirstInited = Constants.FALSE;

            m_ShowAnimState = ANIM_STATE.ANIM_NONE;
            //m_bSwitching = Constants.FALSE;

            m_bPreviewState = Constants.FALSE;
            m_bEditArea = Constants.FALSE;
            m_nCurNum = 0;
            m_Time = 0;
            m_byArea = new byte[361];
            m_bShowHint = Constants.FALSE;
            m_nHintCount = 0;
            //m_nCandis = 0;
            m_nOtherSelecting = 0;
            //m_bIsEdited = Constants.FALSE;
            //m_nEditMode = BEM_BLACKWHITE;
            //m_nCurEditStone = 0;
            //m_nKEditMode = 0;
            m_bShowArea = Constants.FALSE;

            //m_bEnableNext = Constants.FALSE;
            //m_bEnableBack = Constants.FALSE;
            //m_bEnableOther = Constants.FALSE;

            //< lus pair game
            //m_bPairThink = Constants.FALSE;
            //>
            Debug.Log("GamePanelManager.OnCreate ---- 6");
            OnInitWindow();//test
            Debug.Log("GamePanelManager.OnCreate ---- 7");
        }
        void OnInitWindow()
        {
            m_bThinkInterface = MBridge.COM_THINK_NONE;

            m_BPInfo.SetColor((BYTE)Common.SS_BLACK);
            m_WPInfo.SetColor((BYTE)Common.SS_WHITE);

            //g_bEnableTrophy = Constants.FALSE;
            GAME_MODE nGameMode = Globals.g_UserInfo.GetGameMode();
            //if (IsExGameMode())
            //    g_bEnableTrophy = Constants.TRUE;

            if (Globals.IsNewGame())        // 新規対局
            {
                //if (GetGameMode() == GAME_MODE_CHALLENGE)
                //    Doc2Engine(Globals.g_ReplayGameDoc);//대국재개, 기보로부터 얻은 대국상황을 엔진에 설정하는 함수
                //else
                RuleSetting2Engine(Constants.TRUE);//새 대국을 진행할떄 엔진에다 설정하는 함수
                //g_bEnableTrophy = Constants.TRUE;
            }
            else if (nGameMode == GAME_MODE.MODE_KIFU_INPUT)  // 棋譜入力モード
            {
                RuleSetting2Engine(Constants.TRUE);
            }
            //else if (nGameMode == GAME_MODE.MODE_BOARD_EDIT)  // 盤面編集モード
            //{
            //    BoardEditSetting2Engine();
            //}
            else if (Globals.IsContinueGame())              // 再開対局
            {
                Doc2Engine(ref Globals.g_ReplayGameDoc);//새게임이 아니므로..
            }
            else if ((int)(nGameMode & GAME_MODE.MODE_KIFU_REPLAY) != 0)  // 棋譜再現モード
            {
                Doc2Engine(ref Globals.g_ReplayGameDoc);
            }
            //else
            //{
            //    ////ASSERT(Constants.FALSE);
            //    //Destroy(WND_MAINMENU);
            //}

            ////엔진에 다 설정되였으니 정보들을 얻을수 있다. 아래코드부터
            m_nBoardSize = GameEngineInterface.DoSS_GetBoardSize();
            Board19Obj.SetActive(false);
            Board13Obj.SetActive(false);
            Board9Obj.SetActive(false);

            if (m_nBoardSize == 19)
                CurrentBoardObj = Board19Obj;
            else if (m_nBoardSize == 13)
                CurrentBoardObj = Board13Obj;
            else if (m_nBoardSize == 9)
                CurrentBoardObj = Board9Obj;
            CurrentBoardObj.SetActive(true);
            ////LOG_OUT("@@@@@@@ 000 Board Size = %d\n", m_nBoardSize);

            ////m_BAreaMark.SetAlpha(0x80);
            ////m_BAreaMark.SetColor(0);
            ////m_WAreaMark.SetAlpha(0x80);
            ////m_WAreaMark.SetColor(0xFFFFFF);

            ////// create Necessary member animations.
            ////m_animTurnPlayer1.Create(this, &m_lytGame0, &m_t2gGame0, "G0_playerInfo1_f", Constants.FALSE);
            ////m_animTurnPlayer2.Create(this, &m_lytGame0, &m_t2gGame0, "G0_playerInfo2_f", Constants.FALSE);

            ////m_animPutStoneAnim19.Create(this, &m_lytGame0, &m_t2gGame0, "G0_effStone19", Constants.FALSE);
            ////m_animPutStoneAnim13.Create(this, &m_lytGame0, &m_t2gGame0, "G0_effStone13", Constants.FALSE);
            ////m_animPutStoneAnim9.Create(this, &m_lytGame0, &m_t2gGame0, "G0_effStone9", Constants.FALSE);

            ////m_animZoomIn.Create(this, &m_lytGame0, &m_t2gGame0, "G0_zoomAni_1", Constants.FALSE);
            ////m_animZoomOut.Create(this, &m_lytGame0, &m_t2gGame0, "G0_zoomAni_2", Constants.FALSE);

            m_ptCursor.x = m_nBoardSize / 2;
            m_ptCursor.y = m_ptCursor.x;

            //SetTextures();
            InitGameCtrls();

            ////CGameTouchWnd::OnInitWindow();

            //////< Create Button
            CreateGameButton();
            ////Animation(&m_t2gGame0, &m_lytGame0, "G0_OutAniBtnNormal");
            ////Animation(&m_t2gGame0, &m_lytGame0, "G0_OutAniBtnCheck");
            ////Animation(&m_t2gGame0, &m_lytGame0, "G0_OutAniBtnPlay");
            ////Animation(&m_t2gGame0, &m_lytGame0, "G0_OutAniBtnIn");
            ////Animation(&m_t2gGame0, &m_lytGame0, "G0_OutAniBtnJiai");
            ////Animation(&m_t2gGame0, &m_lytGame0, "G0_OutAniBtnEnd");
            ////Animation(&m_t2gGame0, &m_lytGame0, "G0_OutAniBtnNext");
            ////Animation(&m_t2gGame0, &m_lytGame0, "G0_OutAniBtnMenu");
            //////>
            //대면부초기화
            removeAllCursorObj();
            DrawStone();//이떄는 빈판으로 만들어 진다.
            // Setup stone mouse handlers after board is initialized
            SetupStones();
            OnShowWindow();//test
        }
        void OnShowWindow()//update호출되기전에 화면이 밝아질때 그림처음그리기//대국 화명에 들어올때 엔진 설정및 그리기
        {
            m_bFirstInited = Constants.TRUE;
            SoundManager.ME.SetEnableBGM(Globals.g_OptionInfo.IsPlayBGM());
            UpdateGameInfo();
            UpdateGameMsg();
            UpdateGameKifu();

            if (Constants.FALSE == m_bFirst)
            {
                if (GameEngineInterface.DoSS_GetStatus() == MBridge.SS_ST_PLAY)
                {
                    if (IsAbleShowArea())
                        GetArea();//땅 평가얻는 함수
                    UpdateGuideBar_OnPlay();
                    PlayBGM_ByState();
                }

                //if (!m_bSwitching)
                //delete OnShowWindow();
                return;
            }
            m_bFirst = Constants.FALSE;
            UpdatePlayerInfo();
            //대국이 시작된다.
            GAME_MODE nGameMode = Globals.g_UserInfo.GetGameMode();
            if (Globals.IsNewGame())
            {
                UpdateGameCtrls();
                //delete OnShowWindow();
                //if (GetGameMode() == GAME_MODE.GAME_MODE_CHALLENGE)
                //    StartChallengeGame();
                //else if (GetGameMode() == GAME_MODE.GAME_MODE_RATING)
                //    StartRatingGame();
                //else if (GetGameMode() == GAME_MODE.GAME_MODE_PAIR)
                //    StartPairGame();
                //else
                {
                    StartGame();//게임을 시작한다.
                    UpdateGameCtrls();
                }
                return;
            }
            else if (nGameMode == GAME_MODE.MODE_KIFU_INPUT)  // 棋譜入力モード
            {
                UpdateGameTitle();
                //delete OnShowWindow();
                StartGame();
                PlayBGM_ByState();
                UpdateGameCtrls();
                return;
            }
            //else if (nGameMode == GAME_MODE.MODE_BOARD_EDIT)  // 盤面編集モード
            //{
            //    m_GameTitle.Enable(Constants.FALSE);
            //    m_GameInfo.Enable(Constants.FALSE);
            //    m_GameMsg.Enable(Constants.FALSE);
            //    m_GameKifu.Enable(Constants.FALSE);
            //    m_BPInfo.Enable(Constants.FALSE);
            //    m_WPInfo.Enable(Constants.FALSE);

            //    GotoBoardEdit();
            //    UpdateGameCtrls();
            //}
            else if (Globals.IsContinueGame())
            {
                //if (IsExGameMode())
                //{
                //    m_bPreviewState = Constants.FALSE;

                //    MOVE move;
                //    CheckKifu();
                //    //for (int i = 0; i < g_pSS_Interface->SS_GetKifuSize(); i++)
                //    //{
                //    //    g_pSS_Interface->SS_Replay_Add(1);
                //    //    if (i + 1 > g_pSS_Interface->SS_GetKifuSize())
                //    //        break;
                //    //    g_pSS_Interface->SS_GetKifuMove(i + 1, move);
                //    //}
                //    //>

                //    UpdateGameTitle();
                //    /*g_pSS_Interface->*/
                //    SS_SetStatus(MBridge.SS_ST_NONE);
                //    //delete OnShowWindow();
                //    StartGame();

                //    UpdateGameCtrls();
                //    return;
                //}
                //else//대국재개일떄 
                {
                    m_bPreviewState = Constants.TRUE;
                    GotoKifuReplay();//gotoplay와 마찬가지
                    UpdateGameCtrls();
                    DrawStone();//csc --률을 설정한후 돌들을 다시 표시하기 위하여
                    PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);
                }
            }
            else if ((int)(nGameMode & GAME_MODE.MODE_KIFU_REPLAY) != 0)  // 棋譜再現モード//기보 재현
            {
                m_bPreviewState = Constants.TRUE;
                GotoKifuReplay();
                UpdateGameCtrls();
                DrawStone();//csc --률을 설정한후 돌들을 다시 표시하기 위하여
                PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);
            }
            
            
            ////delete OnShowWindow();
        }


        //---------Game Component Controling. 설정함수들---------------------------------------------------------------------------------------------------
        void InitGameCtrls()
        {
            m_BPInfo.Init();
            m_WPInfo.Init();

            UpdateGameTitle();
            m_GameInfo.Init();
            m_GameMsg.Init();
            m_GameKifu.Init();
        }
        void UpdateGameTitle()
        {
            string pszTexture = null;
            int nGameStatus = GameEngineInterface.DoSS_GetStatus();
            GAME_MODE nMode = GetGameMode();
            //BOOL bExGame = IsExGameMode();
            switch (nGameStatus)
            {
                case 0:// MBridge.SS_ST_NONE:
                case 4:// MBridge.SS_ST_PLAY:
                    if (Globals.g_UserInfo.GetGameMode() == GAME_MODE.MODE_KIFU_INPUT)
                        pszTexture = "GK_texTitleIn.gxt";
                    else
                    {
                        //if (bExGame)
                        //{
                        //    if (nMode == GAME_MODE.GAME_MODE_RATING)
                        //        pszTexture = "GK_texTitleRat.gxt";
                        //    else if (nMode == GAME_MODE.GAME_MODE_CHALLENGE)
                        //        pszTexture = "GK_texTitleChal.gxt";
                        //    else if (nMode == GAME_MODE.GAME_MODE_PAIR)
                        //        pszTexture = "GK_texTitlePair.gxt";
                        //}
                        //else
                        pszTexture = "GK_texTitleGame.gxt";
                    }
                    break;
                case 3:// MBridge.SS_ST_EDIT:
                    pszTexture = "GK_texTitleIn.gxt";
                    break;
                case 2:// MBridge.SS_ST_EDIT_TERR:
                    if (m_nPreStatus == MBridge.SS_ST_PLAY)
                        pszTexture = "GK_texTitleJiai.gxt";
                    else
                        pszTexture = "GK_texTitleEnd.gxt";
                    break;
                case 1:// MBridge.SS_ST_REPLAY:
                    //if (bExGame)
                    //{
                    //    if (nMode == GAME_MODE.GAME_MODE_RATING)
                    //        pszTexture = "GK_texTitleRat.gxt";
                    //    else if (nMode == GAME_MODE.GAME_MODE_CHALLENGE)
                    //        pszTexture = "GK_texTitleChal.gxt";
                    //    else if (nMode == GAME_MODE.GAME_MODE_PAIR)
                    //        pszTexture = "GK_texTitlePair.gxt";
                    //}
                    //else
                    {
                        if (m_bPreviewState) // is now preview state.
                            pszTexture = "GK_texTitlecheck.gxt";
                        else
                            pszTexture = "GK_texTitlePlay.gxt";
                    }
                    break;
                case 40:// MBridge.SS_ST_AUTOPLAY:
                    pszTexture = "GK_texTitlePlay.gxt";
                    break;
                case 7:// MBridge.SS_ST_GAMEOVER:
                    pszTexture = "GK_texTitleEnd.gxt";
                    break;
            }
            if (pszTexture != null)
                m_GameTitle.Init(pszTexture);
        }
        void UpdateGameCtrls()
        {
            UpdateGameTitle();
            UpdatePlayerInfo();
            UpdateGameInfo();
            UpdateGameMsg();
            UpdateGameKifu();
        }
        void UpdatePlayerInfo()
        {
            UpdatePlayerInfo_Name();
            UpdatePlayerInfo_Time();
        }
        void UpdatePlayerInfo_Name()
        {
            //니기리이면 니기리값을 돌려주고 아니면 첫 player값을 돌려준다. 즉 콤이 첫인가 player가 첫인가 등등
            //시작할때 한번 호출되고 nigiri인경우 또 호출된다.
            int nBlackPlayer = Globals.g_playRule.GetBlackPlayer(m_nNigiriResult);
            m_BPInfo.SetBlackPlayer(nBlackPlayer);
            m_WPInfo.SetBlackPlayer(nBlackPlayer);
            m_BPInfo.UpdateName();
            m_WPInfo.UpdateName();
        }
        void UpdatePlayerInfo_Time()
        {
            int nState = GameEngineInterface.DoSS_GetStatus();
            int nCur = GameEngineInterface.DoSS_GetCurrentNum();
            int nBTime = GameEngineInterface.DoSS_GetTimeToNum(nCur, Common.SS_BLACK);
            int nWTime = GameEngineInterface.DoSS_GetTimeToNum(nCur, Common.SS_WHITE);
            int nBDead = GameEngineInterface.DoSS_GetDeadToNum(nCur, Common.SS_WHITE);
            int nWDead = GameEngineInterface.DoSS_GetDeadToNum(nCur, Common.SS_BLACK);

            int nBCurTime = 0, nWCurTime = 0;

            if (nState == MBridge.SS_ST_PLAY || nState == MBridge.SS_ST_EDIT_TERR)
            {
                if (GameEngineInterface.DoSS_GetTurn() == Common.SS_BLACK)
                    nBCurTime = (int)m_Time;
                if (GameEngineInterface.DoSS_GetTurn() == Common.SS_WHITE)
                    nWCurTime = (int)m_Time;
            }
            m_BPInfo.SetDeadStone(nBDead);
            m_WPInfo.SetDeadStone(nWDead);
            m_BPInfo.SetTime(nBTime + nBCurTime);
            m_WPInfo.SetTime(nWTime + nWCurTime);
        }
        void UpdateGameInfo()
        {
            m_GameInfo.Init();
        }
        void UpdateGameMsg()
        {
            int nState = GameEngineInterface.DoSS_GetStatus();
            if (nState == MBridge.SS_ST_PLAY)
            {
                if (m_bReadState)
                    m_GameMsg.SetMsgString("読み実行中", Constants.FALSE);
                else if (Globals.IsCpuGame())
                {
                    //if (!Globals.IsPairGame())
                    //{
                        if (IsOrderComputer())
                        {
                            if (m_nOtherSelecting == 3) // other select blanking
                                m_GameMsg.SetMsgString("別の候補手を表示\nしています。\n切り替えたい手を\n選んでください", Constants.FALSE);
                            else
                            {
                                if (m_bShowHint)
                                    m_GameMsg.SetMsgString("ヒント思考中", Constants.TRUE);
                                else
                                    m_GameMsg.SetMsgString("思考中", Constants.TRUE);
                            }
                        }
                        else
                        {
                            if (GameEngineInterface.DoSS_GetPassCount() == 1)
                            {
                                m_GameMsg.SetMsgString("プレイヤーの\n手番です。\nコンピュータは\nパスしました。", Constants.FALSE);
                            }
                            else
                            {
                                m_GameMsg.SetMsgString("プレイヤーの\n手番です。", Constants.FALSE);
                            }
                        }
                    //}
                    //else
                    //{
                    //    int nPairTurn = g_pSS_Interface->SS_GetPairTurn();

                    //    if (IsOrderComputer())
                    //    {
                    //        if (m_nOtherSelecting == 3) // other select blanking
                    //            m_GameMsg.SetMsgString("別の候補手を表示\nしています。\n切り替えたい手を\n選んでください", Constants.FALSE);
                    //        else
                    //        {
                    //            if (m_bShowHint)
                    //                m_GameMsg.SetMsgString("ヒント思考中", Constants.TRUE);
                    //            else
                    //            {
                    //                if (g_pSS_Interface->SS_GetPassCount() == 1)
                    //                {
                    //                    if (nPairTurn == Common.SS_PAIR_MAN)
                    //                        m_GameMsg.SetMsgString("対戦相手の\n手番です。\nパートナーはパス\nしました", Constants.TRUE);
                    //                    else
                    //                        m_GameMsg.SetMsgString("対戦相手の\n手番です。\n思考中", Constants.TRUE);
                    //                }
                    //                else
                    //                {
                    //                    m_GameMsg.SetMsgString("対戦相手の\n手番です。\n思考中", Constants.TRUE);
                    //                }
                    //            }
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (nPairTurn == Common.SS_PAIR_PARTNER)
                    //        {
                    //            if (g_pSS_Interface->SS_GetPassCount() == 1)
                    //            {
                    //                m_GameMsg.SetMsgString("パートナーの\n手番です。\n対戦相手はパス\nしました", Constants.TRUE);
                    //            }
                    //            else
                    //            {
                    //                m_GameMsg.SetMsgString("パートナーの\n手番です。\n思考中", Constants.TRUE);
                    //            }
                    //        }
                    //        else
                    //        {
                    //            if (g_pSS_Interface->SS_GetPassCount() == 1)
                    //            {
                    //                m_GameMsg.SetMsgString("プレイヤーの\n手番です。\n対戦相手は\nパスしました。 ", Constants.FALSE);
                    //            }
                    //            else
                    //            {
                    //                m_GameMsg.SetMsgString("プレイヤーの\n手番です。", Constants.FALSE);
                    //            }
                    //        }



                    //    }
                    //}
                }
                else
                {
                    int nTurnPlayer = MM_GetTurnPlayer();
                    if (nTurnPlayer == 0)
                    {
                        if (GameEngineInterface.DoSS_GetPassCount() == 1)
                        {
                            m_GameMsg.SetMsgString("プレイヤー１の\n手番です。\nプレイヤー２は\nパスしました。", Constants.FALSE);
                        }
                        else
                        {
                            m_GameMsg.SetMsgString("プレイヤー１の\n手番です。", Constants.FALSE);
                        }
                    }
                    else if (nTurnPlayer == 1)
                    {
                        if (GameEngineInterface.DoSS_GetPassCount() == 1)
                        {
                            m_GameMsg.SetMsgString("プレイヤー２の\n手番です。\nプレイヤー１は\nパスしました。", Constants.FALSE);
                        }
                        else
                        {
                            m_GameMsg.SetMsgString("プレイヤー２の\n手番です。", Constants.FALSE);
                        }
                    }
                }
            }

            if (nState == MBridge.SS_ST_EDIT)
                m_GameMsg.SetMsgString("盤面編集", Constants.FALSE);

            if ((nState == MBridge.SS_ST_EDIT_TERR) && (m_bEditArea))
            {
                //< lus 20130325 for area
                GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);
                GameEnd_ShowResult();

                //>
            }

            if (nState == MBridge.SS_ST_REPLAY)
            {
                if (m_bPreviewState) // is now preview state.
                {
                    m_GameMsg.SetMsgString("ロードした棋譜の\n最終局面を表示し\nています。", Constants.FALSE);
                }
                else
                {
                    m_GameMsg.SetMsgString(""/*"棋譜再生"*/, Constants.FALSE);
                }
            }

            if (nState == MBridge.SS_ST_NONE)
                m_GameMsg.SetMsgString("", Constants.FALSE);
        }
        void UpdateGameKifu()
        {
            m_GameKifu.KifuUpdate();
        }
        void SetMsgText(string szMsg, BOOL bAnimation)
        {
            m_GameMsg.SetMsgString(szMsg, bAnimation);
        }

        //---------Game Result Relations.설정함수들---------------------------------------------------------------------------------------------------

        // Game Result Relations.
        void InitGameResults()
        {
            m_gameResult = GAME_RESULT.RESULT_NONE;
            m_endType = ENDING_TYPES.ENDING_NONE;
        }
        // func --- save game result to m_gameResult, m_endType
        // input ---	endType : ENDING_TYPES
        //				nWho : 0, 1 : player1, player2
        void GetGameResult(ENDING_TYPES endType, int nWho)
        {
            m_endType = endType;

            switch (endType)
            {
                case ENDING_TYPES.ENDING_NONE:
                    //ASSERT(Constants.FALSE);
                    m_gameResult = GAME_RESULT.RESULT_NONE;
                    break;
                case ENDING_TYPES.ENDING_NORMAL:
                    {
                        int nGameResult = 0, nEndingType = 0;
                        GameEngineInterface.DoSS_GetGameResultForAnimation(ref nGameResult, ref nEndingType);
                        if (nGameResult == 0) // player win
                            m_gameResult = GAME_RESULT.RESULT_WIN_1P;
                        else if (nGameResult == 1) // player lose
                            m_gameResult = GAME_RESULT.RESULT_WIN_2P;
                        else if (nGameResult == 2) // draw
                            m_gameResult = GAME_RESULT.RESULT_DRAW;
                        else if (nGameResult == 5) // black player win
                            m_gameResult = GAME_RESULT.RESULT_WIN_BLACK;
                        else if (nGameResult == 6) // white player is win
                            m_gameResult = GAME_RESULT.RESULT_WIN_WHITE;
                        else
                        {
                            ////ASSERT(Constants.FALSE);
                            m_gameResult = GAME_RESULT.RESULT_NONE;
                        }
                    }
                    break;
                case ENDING_TYPES.ENDING_TORYO:
                    if (nWho == 0)          // player1 toryo
                        m_gameResult = GAME_RESULT.RESULT_WIN_2P;
                    else if (nWho == 1) // player2 toryo
                        m_gameResult = GAME_RESULT.RESULT_WIN_1P;
                    else
                    {
                        ////ASSERT(Constants.FALSE);
                        m_gameResult = GAME_RESULT.RESULT_NONE;
                    }
                    break;
                case ENDING_TYPES.ENDING_KIFUOVER:
                    m_gameResult = GAME_RESULT.RESULT_DRAW;
                    break;
                case ENDING_TYPES.ENDING_TIMEOUT:
                    if (nWho == 0)          // player1 is timeouted
                        m_gameResult = GAME_RESULT.RESULT_WIN_2P;
                    else if (nWho == 1) // player2 is time outted
                        m_gameResult = GAME_RESULT.RESULT_WIN_1P;
                    else
                    {
                        ////ASSERT(Constants.FALSE);
                        m_gameResult = GAME_RESULT.RESULT_NONE;
                    }
                    break;
            }
        }
        // Return : GAME_RESULT.RESULT_NONE, GAME_RESULT.RESULT_WIN_BLACK, GAME_RESULT.RESULT_WIN_WHITE, GAME_RESULT.RESULT_DRAW
        GAME_RESULT GetWinner_BW()
        {
            if (m_gameResult != GAME_RESULT.RESULT_WIN_1P && m_gameResult != GAME_RESULT.RESULT_WIN_2P)
                return m_gameResult;

            int nBlackPlayer = Globals.g_playRule.GetBlackPlayer(m_nNigiriResult);
            if (nBlackPlayer != 0 && nBlackPlayer != 1)
            {
                // //ASSERT(Constants.FALSE);
                return GAME_RESULT.RESULT_NONE;
            }

            GAME_RESULT ret = GAME_RESULT.RESULT_NONE;
            if (nBlackPlayer == 0)          // player1 is black
            {
                if (m_gameResult == GAME_RESULT.RESULT_WIN_1P)  // player1 won.
                    ret = GAME_RESULT.RESULT_WIN_BLACK;
                else
                    ret = GAME_RESULT.RESULT_WIN_WHITE;
            }
            else                            // player1 is white
            {
                if (m_gameResult == GAME_RESULT.RESULT_WIN_1P)  // player1 won.
                    ret = GAME_RESULT.RESULT_WIN_WHITE;
                else
                    ret = GAME_RESULT.RESULT_WIN_BLACK;
            }
            return ret;
        }
        // Return : GAME_RESULT.RESULT_NONE, GAME_RESULT.RESULT_WIN_1P, GAME_RESULT.RESULT_WIN_2P, GAME_RESULT.RESULT_DRAW
        GAME_RESULT GetWinner_1P2P()
        {
            if (m_gameResult != GAME_RESULT.RESULT_WIN_BLACK && m_gameResult != GAME_RESULT.RESULT_WIN_WHITE)
                return m_gameResult;

            int nBlackPlayer = Globals.g_playRule.GetBlackPlayer(m_nNigiriResult);
            if (nBlackPlayer != 0 && nBlackPlayer != 1)
            {
                ////ASSERT(Constants.FALSE);
                return GAME_RESULT.RESULT_NONE;
            }

            GAME_RESULT ret = GAME_RESULT.RESULT_NONE;
            if (nBlackPlayer == 0)          // player1 is black
            {
                if (m_gameResult == GAME_RESULT.RESULT_WIN_BLACK)   // black won.
                    ret = GAME_RESULT.RESULT_WIN_1P;
                else
                    ret = GAME_RESULT.RESULT_WIN_2P;
            }
            else                            // player1 is white
            {
                if (m_gameResult == GAME_RESULT.RESULT_WIN_BLACK)   // black won.
                    ret = GAME_RESULT.RESULT_WIN_2P;
                else
                    ret = GAME_RESULT.RESULT_WIN_1P;
            }
            return ret;
        }

        //---------rule설정함수들---------------------------------------------------------------------------------------------------
        void RuleSetting2Engine(BOOL bNewGame)
        {
            int nFirstPlayer = Globals.g_playRule.GetFirstPlayer();
            if (nFirstPlayer == 2) // firstplayer is nigiri
            {
                //		//ASSERT( m_nNigiriResult != -1 );//-1이 되지 말아야 한다.
                nFirstPlayer = m_nNigiriResult;
            }

            PLAY_SETTING setinfo = new PLAY_SETTING();//PLAY_SETTING2
            int nEngineKind = (MBridge.SS_ENGINE5 << 8) + Globals.g_playRule.GetCpuLevel() + 1;

            if (Globals.IsCpuGame())        // CPU Game Mode
            {
                if (nFirstPlayer == 0) // first Player is just player1.
                {
                    {
                        setinfo.nBlackPlayer = MBridge.SS_MAN;
                        setinfo.nWhitePlayer = nEngineKind;
                    }
                }
                else            // first-player is player2.
                {
                    {
                        setinfo.nBlackPlayer = nEngineKind;
                        setinfo.nWhitePlayer = MBridge.SS_MAN;
                    }
                }
            }
            else        // 2P Game Mode
            {
                setinfo.nBlackPlayer = MBridge.SS_MAN;
                setinfo.nWhitePlayer = MBridge.SS_MAN;
            }

            setinfo.nBoardSize = Globals.g_playRule.GetBoardSizeVal();
            setinfo.nGomi = Globals.g_playRule.GetKomi() * 5;
            setinfo.nHandicap = Globals.g_playRule.GetTeai();
            setinfo.nMasterEngine = nEngineKind;
            setinfo.nRule = MBridge.SS_MAN;
            setinfo.nComLevel = Globals.g_playRule.GetCpuLevel();
            setinfo.nExComLevel = Globals.g_playRule.GetCpuLevel();
            setinfo.nCornerNumFirstMove = Globals.g_playRule.GetFirstMove();//n1stMoveCorner
            //< lus pair game
            //setinfo.nFirstPlayerInPair = Globals.g_playRule.GetFirstPlayerInPair() - 1;
            //>

            if (bNewGame)
                GameEngineInterface.DoSS_SetPlayInfo(setinfo, 1/*Constants.TRUE*/);//Constants.TRUE이면 새대국, 엔진을 완전히 초기화
            else
                GameEngineInterface.DoSS_SetPlayInfo(setinfo, 0/*Constants.FALSE*/);//False이면 엔진 초기화는 하지 않고 rule설정만 한다.

            GotoInit();

        }
        //---------side menu함수들---------------------------------------------------------------------------------------------------
        void CreateGameButton()
        {
            //CreateMenuButton();
            //CreateNormalButton();
            //CreateKifuConfirmButton();
            //CreateKifuPlayButton();
            //CreateKifuInputButton();
            //CreateGameAreaButton();
            //CreateGameEndButton();
            //CreateExGameEndButton();

            //SetDecideKey(KEY_NONE);
            //SetFocusButton(NULL);
            m_nBtnStatus = GAME_BTN_STATUS.BTN_STU_NON;
        }
        IEnumerator UpdateGameBtnMode()
        {
            if (!m_bFirstInited)
                yield break;
            //int[][] nBtnStatusArr = new int[(int)GAME_BTN_STATUS.BTN_STATUS_COUNT][]
            //                            {
            //                                new int[3]{1, 6, 1},
            //                                new int[3]{7, 8, 0},
            //                                new int[3]{9, 14, 1},
            //                                new int[3]{15, 18, 1},
            //                                new int[3]{19, 22, 0},
            //                                new int[3]{23, 26, 0},
            //                                new int[3]{27, 27, 0}
            //                            };

            //string[][] pszAnim = new string[(int)GAME_BTN_STATUS.BTN_STATUS_COUNT][]
            //{
            //    new string[2]{"G0_InAniBtnNormal",  "G0_OutAniBtnNormal"},
            //    new string[2]{"G0_InAniBtnCheck",   "G0_OutAniBtnCheck"},
            //    new string[2]{"G0_InAniBtnPlay",        "G0_OutAniBtnPlay"},
            //    new string[2]{"G0_InAniBtnIn",      "G0_OutAniBtnIn"},
            //    new string[2]{"G0_InAniBtnJiai",        "G0_OutAniBtnJiai"},
            //    new string[2]{"G0_InAniBtnEnd",     "G0_OutAniBtnEnd"},
            //    new string[2]{"G0_InAniBtnNext",        "G0_OutAniBtnNext"},
            //};

            GAME_BTN_STATUS nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_NON;//이변수는 현재 게임상태에 따르는 메뉴의 형태를 지정한다.

            int nStatus = GameEngineInterface.DoSS_GetStatus();
            GAME_MODE nMode = GetGameMode();
            ////BOOL bExGame = ((nMode == GAME_MODE.GAME_MODE_RATING) || (nMode == GAME_MODE.GAME_MODE_CHALLENGE) || (nMode == GAME_MODE.GAME_MODE_PAIR));

           
            if (nStatus == MBridge.SS_ST_NONE)
            {
            }
            else if (nStatus == MBridge.SS_ST_NIGIRI)
            {
            }
            else if (nStatus == MBridge.SS_ST_PLAY)
            {
                if (Globals.IsCpuGame())
                {
                    //if (bExGame)
                    //{
                    //	if (nMode == GAME_MODE.GAME_MODE_RATING )
                    //		nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_GAME_PLAY;
                    //	else if (nMode == GAME_MODE.GAME_MODE_CHALLENGE )
                    //		nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_GAME_PLAY;
                    //	else if (nMode == GAME_MODE.GAME_MODE_PAIR )
                    //		nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_GAME_PLAY;
                    //	else
                    //		nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_GAME_PLAY;
                    //}
                    //else
                    nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_GAME_PLAY;
                }
                else if (Globals.Is2PGame())
                    nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_GAME_PLAY;
                else if (Globals.g_UserInfo.GetGameMode() == GAME_MODE.MODE_KIFU_INPUT)
                    nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_KIFU_INPUT;
            }
            else if (nStatus == MBridge.SS_ST_EDIT_TERR)
            {
                //if (bExGame)
                //    nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_EXGAME_END;
                //else 
                if (m_nPreStatus == MBridge.SS_ST_PLAY)
                    nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_GAME_AREA;
                else
                    nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_GAME_END;
            }
            else if (nStatus == MBridge.SS_ST_REPLAY || nStatus == MBridge.SS_ST_AUTOPLAY)
            {
                if (m_bPreviewState)//게임 메뉴로부터 대국재개로 들어왔을떄 메뉴
                    nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_KIFU_CONFIRM;
                else
                    nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_KIFU_PLAY;
            }
            else if (nStatus == MBridge.SS_ST_GAMEOVER)
            {
                //if (bExGame)
                //        nCurBtnStatus = GAME_BTN_STATUS.BTN_STU_EXGAME_END;

            }

            //Debug.Log("//////////////UpdateGameBtnMode-----");
            //Debug.Log("-----m_nBtnStatus-----:" + m_nBtnStatus);
            //Debug.Log("-----nCurBtnStatus-----:" + nCurBtnStatus);
            //Debug.Log("-----nMode-----:" + nMode);
            //Debug.Log("-----nStatus-----:" + nStatus);

            if (m_nBtnStatus == nCurBtnStatus)
                yield break;
            //csc add-----------------SideMenus에서 active인것을 close animation하고 
            if ((m_nBtnStatus > GAME_BTN_STATUS.BTN_STU_NON) && (m_nBtnStatus < GAME_BTN_STATUS.BTN_STATUS_COUNT))
            {
                //SideMenus[(int)m_nBtnStatus].GetComponent<Animator>().Play("G_1_FadeOutBtn_01_2");
                Animator[] childAnimators = SideMenus[(int)m_nBtnStatus].GetComponentsInChildren<Animator>();
                foreach (Animator childAnimator in childAnimators)
                    childAnimator.Play("G_1_FadeOutBtn_01_1");//20ms
                yield return new WaitForSeconds(0.33f);
                //startcoroutine으로 이함수 를 구현해서 련달아 두번이상 생기는 경우를 위해 한번 더 따져준다.//후에 검토할것
                if ((m_nBtnStatus > GAME_BTN_STATUS.BTN_STU_NON) && (m_nBtnStatus < GAME_BTN_STATUS.BTN_STATUS_COUNT))
                    SideMenus[(int)m_nBtnStatus].SetActive(false);
            }



            //-----------------SideMenus에서 GAME_BTN_STATUS.BTN_STU_GAME_PLAY과 같은 항목을 active하고  start animation해준다. 
            //현재 메뉴를 close하는 action을 실행한다.
            //string szAnimation;//[100];
            //if ((m_nBtnStatus > GAME_BTN_STATUS.BTN_STU_NON) && (m_nBtnStatus < GAME_BTN_STATUS.BTN_STATUS_COUNT))
            //{
            //    //CAnimParallel animBtnClose;
            //    //CTSAnim animMenu1, animBtn1;

            //    //animBtn1.Create(this, &m_lytGame0, &m_t2gGame0, pszAnim[m_nBtnStatus][1], Constants.FALSE);
            //    //animBtnClose.AddChild( &animBtn1 );

            //    //animMenu1.Create(this, &m_lytGame0, &m_t2gGame0, "G0_OutAniBtnMenu", Constants.FALSE);
            //    //animBtnClose.AddChild( &animMenu1 );

            //    //animBtnClose.Animate();
            //}
            //현재 상태에 대한 메뉴를 보여준다.
            ////for (int nBtnIndex = 0; nBtnIndex<(int)GAME_BTN_LIST.GAME_BTN_LIST.ID_BTN_COUNT; nBtnIndex++)
            ////{
            ////    if (nBtnIndex == 0)
            ////    {
            ////    	if (nBtnStatusArr[(int)nCurBtnStatus][2] == 1)
            ////    	{
            ////    		m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].EnableWindow(Constants.TRUE);
            ////            m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].ShowWindow(Constants.TRUE);
            ////    	}
            ////    	else
            ////    	{
            ////    		m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].EnableWindow(Constants.FALSE);
            ////            m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].ShowWindow(Constants.FALSE);
            ////    	}
            ////    }
            ////    else if (nBtnIndex >= nBtnStatusArr[nCurBtnStatus][0] && nBtnIndex <= nBtnStatusArr[nCurBtnStatus][1] )
            ////    {
            ////    	 m_animBtn[nBtnIndex].EnableWindow(Constants.TRUE);
            ////        m_animBtn[nBtnIndex].ShowWindow(Constants.TRUE);
            ////    }
            ////    else
            ////    {
            ////    	m_animBtn[nBtnIndex].EnableWindow(Constants.FALSE);
            ////        m_animBtn[nBtnIndex].ShowWindow(Constants.FALSE);
            ////    }
            ////}


            m_nBtnStatus = nCurBtnStatus;

            Invoke("UpdateGameBtnStatus", 0.4f);

            //-----새메뉴를 actitve하고 animation 실행

            //SideMenus[(int)nCurBtnStatus].GetComponent<Animator>().Play("G_1_FadeInBtn_01_5");
            if ((nCurBtnStatus > GAME_BTN_STATUS.BTN_STU_NON) && (nCurBtnStatus < GAME_BTN_STATUS.BTN_STATUS_COUNT))
            {
                SideMenus[(int)nCurBtnStatus].SetActive(true);
                Animator[] newchildAnimators = SideMenus[(int)nCurBtnStatus].GetComponentsInChildren<Animator>();
                for (int i = 0; i < newchildAnimators.Length; i++)
                {
                    newchildAnimators[i].Play("G_1_FadeInBtn_01_" + (newchildAnimators.Length - i));
                }

                ////땅편집일떄 특수처리
                //if (nCurBtnStatus == GAME_BTN_STATUS.BTN_STU_GAME_AREA || nCurBtnStatus == GAME_BTN_STATUS.BTN_STU_GAME_END)
                //   updateAreaBtns(GAME_BTN_LIST.ID_BTN_COUNT);
            }
            ////if ((nCurBtnStatus > GAME_BTN_STATUS.BTN_STU_NON) && (nCurBtnStatus<GAME_BTN_STATUS.BTN_STATUS_COUNT) )
            ////{
            ////    CAnimParallel animBtnOpen;
            ////    CTSAnim animMenu2, animBtn2;

            ////    animBtn2.Create(this, &m_lytGame0, &m_t2gGame0, pszAnim[nCurBtnStatus][0], Constants.FALSE);
            ////    animBtnOpen.AddChild( &animBtn2 );

            ////    if(nBtnStatusArr [nCurBtnStatus][2] == 1)
            ////    {
            ////        animMenu2.Create(this, &m_lytGame0, &m_t2gGame0, "G0_InAniBtnMenu", Constants.FALSE);
            ////        animBtnOpen.AddChild(&animMenu2);
            ////    }

            ////    animBtnOpen.Animate();
            ////}
        }
        public void updateBtnTextures()
        {
            for (int i = 0; i < (int)GAME_BTN_LIST.ID_BTN_COUNT; i++)
            {
                if (Globals.applet_Mode == Applet_MODE.One_Mode)
                {
                    SideBtns[i].GetComponent<UITexture>().mainTexture = SideBtnTextures1[i];
                }
                else
                {
                    NpadId[] id2P = { NpadId.No1, NpadId.No2 };
                    NpadId npadId_1 = id2P[0];
                    NpadStyle npadStyle_1 = Npad.GetStyleSet(npadId_1);
                    NpadId npadId_2 = id2P[1];
                    NpadStyle npadStyle_2 = Npad.GetStyleSet(npadId_2);
                    if (npadStyle_1 == NpadStyle.FullKey || npadStyle_1 == NpadStyle.JoyDual)
                    {
                        SideBtns[i].GetComponent<UITexture>().mainTexture = SideBtnTextures1[i];
                    }
                    else if (npadStyle_2 == NpadStyle.FullKey || npadStyle_2 == NpadStyle.JoyDual)
                    {
                        SideBtns[i].GetComponent<UITexture>().mainTexture = SideBtnTextures1[i];
                    }
                    else
                    {
                        SideBtns[i].GetComponent<UITexture>().mainTexture = SideBtnTextures2[i];
                    }
                }
            }
        }
        void updateAreaBtns(GAME_BTN_LIST selectedBtn)
        {
            SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_AREA].transform.GetChild<Transform>("ID_BTN_GA_DEL").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[0];
            SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_AREA].transform.GetChild<UITexture>("ID_BTN_GA_WHITE").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[1];
            SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_AREA].transform.GetChild<UITexture>("ID_BTN_GA_BLACK").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[2];

            SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_END].transform.GetChild<UITexture>("ID_BTN_GE_DEL").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[0];
            SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_END].transform.GetChild<UITexture>("ID_BTN_GE_WHITE").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[1];
            SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_END].transform.GetChild<UITexture>("ID_BTN_GE_BLACK").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[2];

            if (selectedBtn == GAME_BTN_LIST.ID_BTN_COUNT)
            {
                mAreaEditMode = AREA_MODE.AREA_NONE;
                return;
            }
            else if (selectedBtn == GAME_BTN_LIST.ID_BTN_GA_DEL)
            {
                mAreaEditMode = AREA_MODE.AREA_GA_DEL;
                SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_AREA].transform.GetChild<Transform>("ID_BTN_GA_DEL").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[3];
            }
            else if (selectedBtn == GAME_BTN_LIST.ID_BTN_GA_WHITE)
            {
                mAreaEditMode = AREA_MODE.AREA_GA_WHITE;
                SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_AREA].transform.GetChild<Transform>("ID_BTN_GA_WHITE").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[4];
            }
            else if (selectedBtn == GAME_BTN_LIST.ID_BTN_GA_BLACK)
            {
                mAreaEditMode = AREA_MODE.AREA_GA_BLACK;
                SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_AREA].transform.GetChild<Transform>("ID_BTN_GA_BLACK").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[5];
            }
            else if (selectedBtn == GAME_BTN_LIST.ID_BTN_GE_DEL)
            {
                mAreaEditMode = AREA_MODE.AREA_GE_DEL;
                SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_END].transform.GetChild<Transform>("ID_BTN_GE_DEL").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[3];
            }
            else if (selectedBtn == GAME_BTN_LIST.ID_BTN_GE_WHITE)
            {
                mAreaEditMode = AREA_MODE.AREA_GE_WHITE;
                SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_END].transform.GetChild<Transform>("ID_BTN_GE_WHITE").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[4];
            }
            else if (selectedBtn == GAME_BTN_LIST.ID_BTN_GE_BLACK)
            {
                mAreaEditMode = AREA_MODE.AREA_GE_BLACK;
                SideMenus[(int)GAME_BTN_STATUS.BTN_STU_GAME_END].transform.GetChild<Transform>("ID_BTN_GE_BLACK").gameObject.GetComponent<UITexture>().mainTexture = AreaBtnTextures[5];
            }
            DrawCursor();
        }
        void UpdateGameBtnStatus()
        {
            if (!m_bFirstInited)
                return;

            //if (SetBtnStatusThinking())
            //    return;

            switch (m_nBtnStatus)
            {
                case GAME_BTN_STATUS.BTN_STU_GAME_PLAY:
                    {
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GP_MENU);

                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GP_PUTSTONE);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GP_RETRACT);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GP_PASS);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GP_AREA);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GP_HINT);
                        //UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GP_CONFIRMEND);
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_KIFU_CONFIRM:
                    {
                        //UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_MENU);

                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KC_DECISION);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KC_CANCEL);
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_KIFU_PLAY:
                    {
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KP_MENU);

                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KP_PLAY);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KP_STOP);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KP_NEXT);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KP_PREV);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KP_END);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KP_BEGIN);
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_KIFU_INPUT:
                    {
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KI_MENU);

                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KI_PUTSTONE);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KI_RETRACT);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KI_PASS);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_KI_AREA);
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_GAME_AREA:
                    {
                        //UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_MENU);

                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GA_NEXT);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GA_DEL);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GA_WHITE);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GA_BLACK);
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_GAME_END:
                    {
                        //UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_MENU);

                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GE_SELECT);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GE_DEL);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GE_WHITE);
                        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_GE_BLACK);
                        break;
                    }

                //case GAME_BTN_STATUS.BTN_STU_EXGAME_END:
                //    {
                //        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_MENU);

                //        UpdateBtnStatus(GAME_BTN_LIST.ID_BTN_EGE_NEXT);
                //        break;
                //    }
            }
        }
        BOOL SetBtnStatusThinking()
        {
            BOOL bThinking = GameEngineInterface.DoSS_IsThinking() == 1 ? true : false;
            for (int nBtnIndex = 0; nBtnIndex < (int)GAME_BTN_LIST.ID_BTN_COUNT; nBtnIndex++)
            {
                if(bThinking == true)
                {
                    //SideBtns[nBtnIndex].GetComponent<UIButton>().enabled = false;
                    SideBtns[nBtnIndex].GetComponent<Animator>().Play("MenuBtn_01_3");
                }
                else
                {
                    //SideBtns[nBtnIndex].GetComponent<UIButton>().enabled = true;
                    SideBtns[nBtnIndex].GetComponent<Animator>().Play("MenuBtn_01_4");
                }
                
                //m_animBtn[nBtnIndex].EnableWindow(!bThinking);
            }
            return bThinking;
        }
        void UpdateBtnStatus(GAME_BTN_LIST btnID)
        {
            int nStatus = GameEngineInterface.DoSS_GetStatus();
            GAME_MODE nMode = GetGameMode();

            int nCurPos = GameEngineInterface.DoSS_GetCurrentNum();
            int nAllStoneNum = GetAllStoneNum();
            //Debug.Log("UpdateBtnStatus:nCurPos : " + nCurPos);
            //Debug.Log("UpdateBtnStatus:nAllStoneNum : " + nAllStoneNum);
            switch (btnID)
            {
               case GAME_BTN_LIST.ID_BTN_GP_MENU:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_MENU].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_MENU].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_KP_MENU:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_MENU].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_MENU].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_KI_MENU:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_MENU].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_MENU].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].EnableWindow(Constants.TRUE);
                    break;
                // Normal Game
                case GAME_BTN_LIST.ID_BTN_GP_PUTSTONE:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_PUTSTONE].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_PUTSTONE].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GP_PUTSTONE].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_GP_RETRACT:
                    if (/*IsExGameMode() ||*/ (nCurPos <= 0))
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_RETRACT].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_RETRACT].GetComponent<Animator>().Play ("MenuBtn_01_3");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_GP_RETRACT].EnableWindow(Constants.FALSE);
                        return;
                    }
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_RETRACT].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_RETRACT].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GP_RETRACT].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_GP_PASS:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_PASS].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_PASS].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GP_PASS].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_GP_AREA:
                    if (/*(GetGameMode() == GAME_MODE.GAME_MODE_RATING) ||*/ Globals.g_OptionInfo.IsRealTerri())
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_AREA].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_AREA].GetComponent<Animator>().Play("MenuBtn_01_3");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_GP_AREA].EnableWindow(Constants.FALSE);
                    }
                    else
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_AREA].GetComponent<UIButton>().enabled = true;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_AREA].GetComponent<Animator>().Play("MenuBtn_01_4");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_GP_AREA].EnableWindow(Constants.TRUE);
                    }
                    break;
                case GAME_BTN_LIST.ID_BTN_GP_HINT:
                    //if (IsExGameMode())
                    //{
                    //    m_animBtn[GAME_BTN_LIST.ID_BTN_GP_HINT].EnableWindow(Constants.FALSE);
                    //    return;
                    //}
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_HINT].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_HINT].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GP_HINT].EnableWindow(Constants.TRUE);
                    break;
                //case GAME_BTN_LIST.ID_BTN_GP_CONFIRMEND:
                //    if (Globals.IsCpuGame())
                //        m_animBtn[GAME_BTN_LIST.ID_BTN_GP_CONFIRMEND].EnableWindow(Constants.TRUE);
                //    else
                //        m_animBtn[GAME_BTN_LIST.ID_BTN_GP_CONFIRMEND].EnableWindow(Constants.FALSE);
                //    break;

                case GAME_BTN_LIST.ID_BTN_KC_DECISION:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KC_DECISION].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_KC_DECISION].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_KC_DECISION].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_KC_CANCEL:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KC_CANCEL].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_KC_CANCEL].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_KC_CANCEL].EnableWindow(Constants.TRUE);
                    break;

                case GAME_BTN_LIST.ID_BTN_KP_PLAY:
                    if (nStatus == MBridge.SS_ST_AUTOPLAY || (nCurPos >= nAllStoneNum))
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_PLAY].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_PLAY].GetComponent<Animator>().Play("MenuBtn_01_3");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_PLAY].EnableWindow(Constants.FALSE);
                    }
                    else
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_PLAY].GetComponent<UIButton>().enabled = true;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_PLAY].GetComponent<Animator>().Play("MenuBtn_01_4");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_PLAY].EnableWindow(Constants.TRUE);
                    }
                    break;
                case GAME_BTN_LIST.ID_BTN_KP_STOP:
                    if (nStatus == MBridge.SS_ST_AUTOPLAY)
                    {
                        //Debug.Log("GAME_BTN_LIST.ID_BTN_KP_STOP:true");
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_STOP].GetComponent<UIButton>().enabled = true;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_STOP].GetComponent<Animator>().Play("MenuBtn_01_4");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_STOP].EnableWindow(Constants.TRUE);
                    }
                    else
                    {
                        //Debug.Log("GAME_BTN_LIST.ID_BTN_KP_STOP:false");
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_STOP].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_STOP].GetComponent<Animator>().Play("MenuBtn_01_3");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_STOP].EnableWindow(Constants.FALSE);
                    }
                    break;
                case GAME_BTN_LIST.ID_BTN_KP_NEXT:
                    if ((nStatus == MBridge.SS_ST_AUTOPLAY) || (nCurPos >= nAllStoneNum))
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_NEXT].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_NEXT].GetComponent<Animator>().Play("MenuBtn_01_3");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_NEXT].EnableWindow(Constants.FALSE);
                    }
                    else
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_NEXT].GetComponent<UIButton>().enabled = true;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_NEXT].GetComponent<Animator>().Play("MenuBtn_01_4");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_NEXT].EnableWindow(Constants.TRUE);
                    }
                    break;
                case GAME_BTN_LIST.ID_BTN_KP_PREV:
                    if ((nStatus == MBridge.SS_ST_AUTOPLAY) || (nCurPos <= 0))
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_PREV].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_PREV].GetComponent<Animator>().Play("MenuBtn_01_3");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_PREV].EnableWindow(Constants.FALSE);
                    }
                    else
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_PREV].GetComponent<UIButton>().enabled = true;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_PREV].GetComponent<Animator>().Play("MenuBtn_01_4");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_PREV].EnableWindow(Constants.TRUE);
                    }
                    break;
                case GAME_BTN_LIST.ID_BTN_KP_END:
                    if ((nStatus == MBridge.SS_ST_AUTOPLAY) || (nCurPos >= nAllStoneNum))
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_END].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_END].GetComponent<Animator>().Play("MenuBtn_01_3");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_END].EnableWindow(Constants.FALSE);
                    }
                    else
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_END].GetComponent<UIButton>().enabled = true;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_END].GetComponent<Animator>().Play("MenuBtn_01_4");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_END].EnableWindow(Constants.TRUE);
                    }
                    break;
                case GAME_BTN_LIST.ID_BTN_KP_BEGIN:
                    if ((nStatus == MBridge.SS_ST_AUTOPLAY) || (nCurPos <= 0))
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_BEGIN].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_BEGIN].GetComponent<Animator>().Play("MenuBtn_01_3");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_BEGIN].EnableWindow(Constants.FALSE);
                    }
                    else
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_BEGIN].GetComponent<UIButton>().enabled = true;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KP_BEGIN].GetComponent<Animator>().Play("MenuBtn_01_4");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KP_BEGIN].EnableWindow(Constants.TRUE);
                    }
                    break;

                case GAME_BTN_LIST.ID_BTN_KI_PUTSTONE:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_PUTSTONE].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_PUTSTONE].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_KI_PUTSTONE].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_KI_RETRACT:
                    if (/*IsExGameMode() ||*/ (nCurPos <= 0))
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_RETRACT].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_RETRACT].GetComponent<Animator>().Play("MenuBtn_01_3");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KI_RETRACT].EnableWindow(Constants.FALSE);
                        return;
                    }
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_RETRACT].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_RETRACT].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_KI_RETRACT].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_KI_PASS:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_PASS].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_PASS].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_KI_PASS].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_KI_AREA:
                    if (Globals.g_OptionInfo.IsRealTerri())
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_AREA].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_AREA].GetComponent<Animator>().Play("MenuBtn_01_4");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KI_AREA].EnableWindow(Constants.FALSE);
                    }
                    else
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_AREA].GetComponent<UIButton>().enabled = true;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_KI_AREA].GetComponent<Animator>().Play("MenuBtn_01_4");
                        //m_animBtn[GAME_BTN_LIST.ID_BTN_KI_AREA].EnableWindow(Constants.TRUE);
                    }
                    break;

                case GAME_BTN_LIST.ID_BTN_GA_NEXT:
                   // SideBtns[(int)GAME_BTN_LIST.ID_BTN_GA_NEXT].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GA_NEXT].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GA_NEXT].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_GA_DEL:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GA_DEL].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GA_DEL].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GA_DEL].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_GA_WHITE:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GA_WHITE].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GA_WHITE].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GA_WHITE].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_GA_BLACK:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GA_BLACK].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GA_BLACK].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GA_BLACK].EnableWindow(Constants.TRUE);
                    break;

                case GAME_BTN_LIST.ID_BTN_GE_SELECT:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GE_SELECT].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GE_SELECT].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GE_SELECT].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_GE_DEL:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GE_DEL].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GE_DEL].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GE_DEL].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_GE_WHITE:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GE_WHITE].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GE_WHITE].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GE_WHITE].EnableWindow(Constants.TRUE);
                    break;
                case GAME_BTN_LIST.ID_BTN_GE_BLACK:
                    //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GE_BLACK].GetComponent<UIButton>().enabled = true;
                    SideBtns[(int)GAME_BTN_LIST.ID_BTN_GE_BLACK].GetComponent<Animator>().Play("MenuBtn_01_4");
                    //m_animBtn[GAME_BTN_LIST.ID_BTN_GE_BLACK].EnableWindow(Constants.TRUE);
                    break;

                //case GAME_BTN_LIST.ID_BTN_EGE_NEXT:
                //    m_animBtn[GAME_BTN_LIST.ID_BTN_EGE_NEXT].EnableWindow(Constants.TRUE);
                //    break;
            }
        }


        //---------other함수들---------------------------------------------------------------------------------------------------
        // Changing state relations.
        void GotoInit()
        {
            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_NONE);
        }
        void SS_SetStatus(int nStatus)
        {
            GameEngineInterface.DoSS_SetStatus(nStatus);
            StartCoroutine(UpdateGameBtnMode());
        }
        GAME_MODE GetGameMode()
        {
            GAME_MODE nMode = Globals.g_UserInfo.GetGameMode();
            //if ((nMode & GAME_MODE.GAME_MODE_RATING) == GAME_MODE.GAME_MODE_RATING)
            //    return GAME_MODE.GAME_MODE_RATING;
            //if ((nMode & GAME_MODE.GAME_MODE_CHALLENGE) == GAME_MODE.GAME_MODE_CHALLENGE)
            //    return GAME_MODE.GAME_MODE_CHALLENGE;
            //if ((nMode & GAME_MODE.GAME_MODE_PAIR) == GAME_MODE.GAME_MODE_PAIR)
            //    return GAME_MODE.GAME_MODE_PAIR;
            return nMode;
        }
        BOOL IsOrderComputer()
        {
            PLAY_SETTING setPlay = new PLAY_SETTING();
            GameEngineInterface.DoSS_GetPlayInfo(ref setPlay);

            int nTurn = GameEngineInterface.DoSS_GetTurn();
            if (((setPlay.nWhitePlayer >= MBridge.SS_COM) && (nTurn == Common.SS_WHITE))
                || ((setPlay.nBlackPlayer >= MBridge.SS_COM) && (nTurn == Common.SS_BLACK)))
                return Constants.TRUE;
            return Constants.FALSE;
        }
        // return	< 0 : invalid.
        //			0 : cur turn is player1
        //			1 : cur turn is player2
        int MM_GetTurnPlayer()
        {
            // Change Turn animation.
            int nBlackPlayer = Globals.g_playRule.GetBlackPlayer(m_nNigiriResult);
            if (nBlackPlayer != 0 && nBlackPlayer != 1)
            {
                ////ASSERT(Constants.FALSE);
                return -1;
            }
            int nTurnPlayer;
            int nTurn = GameEngineInterface.DoSS_GetTurn();
            if (nTurn == Common.SS_BLACK)          // Turn is Black player
            {
                if (nBlackPlayer == 0)      // Black Player is 1P
                    nTurnPlayer = 0;
                else
                    nTurnPlayer = 1;
            }
            else if (nTurn == Common.SS_WHITE) // Turn is white player.
            {
                if (nBlackPlayer == 0)      // Black Player is 1P
                    nTurnPlayer = 1;
                else
                    nTurnPlayer = 0;
            }
            else
            {
                ////ASSERT(Constants.FALSE);
                return -1;
            }

            return nTurnPlayer;
        }
        //---------Nigiri함수들---------------------------------------------------------------------------------------------------

        public void NigiriProc_Callback(int result)
        {
            //Debug.Log(result);
            m_nNigiriResult = result;

            //if (IsAppExit())
            //    return;
            //ASSERT(m_nNigiriResult == 0 || m_nNigiriResult == 1);
            Globals.g_playRule.SetBlackPlayer(m_nNigiriResult);

            //BYTE[] byBoard = new BYTE[361];
            GameEngineInterface.DoSS_GetBoard(byBoard);
            // Inflect Nigiri Result to Engine
            RuleSetting2Engine(Constants.TRUE);
            // inflect nigiri result to player info
            UpdatePlayerInfo_Name();
            GameEngineInterface.DoSS_SetBoard(byBoard);

            // Update Black Player's Texture.
            //int nMsgID = MSG_NONE;
            //if (Globals.IsCpuGame())
            //{
            //    if (m_nNigiriResult == 0)
            //        nMsgID = MSG_PLAYER_BLACK;
            //    else
            //        nMsgID = MSG_CPU_BLACK;
            //}
            //else if (Globals.Is2PGame())
            //{
            //    if (m_nNigiriResult == 0)
            //        nMsgID = MSG_1P_BLACK;
            //    else
            //        nMsgID = MSG_2P_BLACK;
            //}
            //else
            //    //ASSERT(Constants.FALSE);
            //ShowMessage(nMsgID);

            // Inflect Nigiri Result to Engine
            RuleSetting2Engine(Constants.TRUE);






            ////>
            ////대국개시 같은 animation을 보여준다.
            ////< lus add 20130330
            //if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
            //{
            StartCoroutine(GameStart_Animation());
            //    return;
            //}
            ////>
            //StartGame_step2();
        }
        void StartGame_step2()
        {

            //상태개 play상태로 전환
            GotoPlay();
            PlayBGM_ByState();
            //g_pSS_Interface->SS_ReplayJongsok();
            DrawStone();//csc --play상태에서 정석을 그려주기 위하여 추가함
            UpdateWnd_OnStateChange();

            // all starting proc
            //StartPlayingAnims();
            // TODO : start timer.

            // Initializing
            InitGameResults();
            m_nCurNum = (short)GameEngineInterface.DoSS_GetCurrentNum();//현재 몇수까지 썻다는것,현재 대면부에 보이는수 

            ChangeTurn_Proc(Constants.TRUE);
//# ifdef _AUTO_GAME_MODE_
            if (Common.g_bAutoGameTest)
            {
                Common.g_nAutoSave = 1;
                if (GameEngineInterface.DoSS_GetStatus() == MBridge.SS_ST_PLAY)
                {
                    if (IsOrderComputer())
                    {
                        ComputerPlaceStone();
                    }
                    else
                    {
                        ManAutoPlaceStone();
                    }
                }
                return;
            }
//#endif
            if (IsOrderComputer())// 콤퓨터차레일떄
            {
                //Sleep(1000);
                ComputerPlaceStone();//콤퓨터수 사고
            }
            //<
            //else
            //{
            //    if (IsPairGame() && g_pSS_Interface->SS_GetPairTurn() == Common.SS_PAIR_PARTNER)
            //        PairPlaceStone();
            //}
            //>
        }









































        #region parameter
        //public static ID_TIMERS TE_GAME = ID_TIMERS.ID_TIMER_0;
        //public static ID_TIMERS TE_HINT = ID_TIMERS.ID_TIMER_1;
        //public static ID_TIMERS TE_OTHER_SELECT = ID_TIMERS.ID_TIMER_2;
        //public static ID_TIMERS TE_REAL_STONE_VIEW = ID_TIMERS.ID_TIMER_3;
        //public static ID_TIMERS TE_AUTOPLAY = ID_TIMERS.ID_TIMER_1;
        //public static ID_TIMERS TE_AREA = ID_TIMERS.ID_TIMER_1;
        //public static ID_TIMERS TE_CALLSE = ID_TIMERS.ID_TIMER_3;

        //public static int BEM_REMOVE = 0;
        //public static int BEM_BLACK = 1;
        //public static int BEM_WHITE = 2;
        //public static int BEM_BLACKWHITE = 3;
        //public static int BEM_AREA = 4;
        //public static int BEM_SELECT = 5;

        public static string IDS_PRESTONE = "既に石があります。";
        public static string IDS_GAMEABORT = "400手を超えました。\n対局を中止します。";
        public static string IDS_GAMEABORT1 = "400手を超えました。\nこれ以上入力はできません。";
        public static string IDS_CANNOT = "コウです。";
        public static string IDS_CANDIE = "着手禁止点です。";
        public static string IDS_PASS = "コンピュータはパスしました。";
        public static string IDS_PARTNER_PASS = "パートナーはパスしました。";
        public static string IDS_ATARI = "アタリです。";
        public static string IDS_REOPEN = "今の状態より先の手を破棄して、対局を再開します。\nよろしいですか？";
        public static string IDS_REOPEN1 = "今の状態より先の手を破棄して、棋譜入力を再開します。\nよろしいですか？";
        public static string IDS_ASKORDER = "黒番にしますか？";

        public static string IDS_ASK_EDIT = "盤面編集を行うと棋譜が破棄されます。\nよろしいですか？";
        public static string IDS_ASK_EXIT = "対局を終了します。よろしいですか？";
        public static string IDS_KEDIT_OVER = "これ以上の編集はできません。";
        public static string IDS_ASK_TORYO = "投了してもよろしいですか？";

        public static string IDS_ASK_SAVE = "棋譜を保存しますか？";
        ////#define _SLEEP(ntime)		SleepWithUpdate(ntime)
        public static int MAX_HINT_COUNT = 6;

        //public static int STB_NONE = 0;
        //public static int STB_PLAY = 1;
        //public static int STB_RESULT = 2;
        //public static int STB_AREA = 4;
        //public static int STB_YOMI = 8;
        //public static int STB_REPLAY = 16;
        //public static int STB_EDIT = 32;

        public static int IMG_CUR_ARROW = 2;
        public static int IMG_CUR_BHUMAN = 0;
        public static int IMG_CUR_WHUMAN = 1;
        public static int IMG_CUR_BCOMPUTER = -1;
        public static int IMG_CUR_WCOMPUTER = -1;
        public static int IMG_CUR_DELSTONE = 2;
        public static int IMG_CUR_KEDIT = 2;
        public static int IMG_CUR_BTRANS = -1;
        public static int IMG_CUR_WTRANS = -1;
        public static int IMG_CUR_BSTONE = 2;
        public static int IMG_CUR_WSTONE = 2;

        //public static int[] nPlaySpeed = new int[5] { 300, 500, 1000, 5000, 10000 };
        public static float[] nPlaySpeed = new float[5] { 0.3f, 0.5f, 1.0f, 5.0f, 10.0f };

        public static string IDS_NIGIRI_START = "奇数先、偶数先の\nどちらかを選んで\nください。";
        public static string IDS_CHANGE_SET = "対局設定を変更しますか？";
        public static string IDS_EXIT_FROM_BOARD_EDIT = "この盤面でよろしいですか？\n（「中止」を選択すると、編集内容が破棄されます。\n編集を再開する場合は×ボタンを押してください。）";
        public static string IDS_EXIT_FROM_AREA_EDIT = "この地合でよろしいですか？";
        public static string IDS_SELECT_REOPEN_RULESET = "対局設定を変更しますか？";
        public static string IDS_ASK_TURN = "どちらの手番から打ちますか？";
        public static string IDS_PAUSEGAME = "対局を中断します。よろしいですか？";
        // AfxMessageBox Messages
        public static string IDS_EXIT_KIFU_INPUT = "棋譜入力を完了します。\nよろしいですか？";
        public static string IDS_ASK_SAVEKIFU = "棋譜を保存しますか？";
        public static string IDS_SAVEKIFU_NOSPACE = "セーブデータを削除しますか？";

        //public static string IDS_RATING_WIN0 = "%dポイント上がり、%dポイントになりました。";
        //public static string IDS_RATING_WIN1 = "%dポイント上がり、%dポイントになりました。\n%sに昇格しました。";
        //public static string IDS_RATING_WIN2 = "%dポイント上がり、%dポイントになりました。\n（ポイント上限に達しました）";
        //public static string IDS_RATING_LOSE0 = "%dポイント下がり、%dポイントになりました。";
        //public static string IDS_RATING_LOSE1 = "%dポイント下がり、%dポイントになりました。\n%sに降格しました。";
        //public static string IDS_RATING_DRAW = "引き分けのため、ポイントは変わりません。";

        //public static string IDS_CHALLENGE_LOSE = "チャレンジに失敗しました。";
        //public static string IDS_CHALLENGE_WIN0 = "チャレンジに成功しました。";
        //public static string IDS_CHALLENGE_WIN1 = "チャレンジに成功しました。\n新たにレベル２が選択可能になりました。";
        //public static string IDS_CHALLENGE_WIN2 = "チャレンジに成功しました。\n新たにレベル３が選択可能になりました。";
        //public static string IDS_CHALLENGE_WIN3 = "チャレンジに成功しました。\n新たにレベル４が選択可能になりました。";
        //public static string IDS_CHALLENGE_WIN4 = "チャレンジに成功しました。\n新たにレベル５が選択可能になりました。";
        //public static string IDS_CHALLENGE_WIN5 = "チャレンジに成功しました。\n新たにレベル６が選択可能になりました。";
        //public static string IDS_CHALLENGE_WIN6 = "チャレンジに成功しました。\n新たにレベル７が選択可能になりました。";
        //public static string IDS_CHALLENGE_WIN7 = "チャレンジに成功しました。\n新たにレベル８が選択可能になりました。";
        //public static string IDS_CHALLENGE_WIN8 = "チャレンジに成功しました。\n新たにレベル９が選択可能になりました。";
        //public static string IDS_CHALLENGE_WIN9 = "チャレンジに成功しました。\n新たにレベル１０が選択可能になりました。";
        //public static string IDS_CHALLENGE_WIN10 = "おめでとうございます！\n全てのチャレンジに成功しました！";

        //public static string IDS_CHALLENGE_TXT0 = "プレイヤーは白番。\n白は３隅を占めています。黒は上辺の地が大きい。\n白は右辺の地合化と、左辺の黒３子取りが大きい。\n大ヨセの順番と大小に対する判断力を試されます。";
        //public static string IDS_CHALLENGE_TXT1 = "プレイヤーは白番。\n黒は左下の白２子の丸飲みとすぐ上の左辺白石を狙っています。\n白は2十二に引けば生きは有りそうです。\n下辺白２子のシノギが勝負処です。\nまた、11六にトブと左辺からノビている黒石を狙えそうです。\n手順が大事です。";
        //public static string IDS_CHALLENGE_TXT2 = "プレイヤーは黒番。\n白は左辺に地を確保しており黒の容易ならぬ局面です。\n黒は上辺の白２子と下辺の白６子を攻めながら局面を打開します。";
        //public static string IDS_CHALLENGE_TXT3 = "プレイヤーは白番。\n黒が若干有利な流れです。\n黒は5七にツグよりも11十二にノビて下辺を地にする方が良かった。\n白は下辺の３子をシノグ事により逆転の道を探しましょう。";
        //public static string IDS_CHALLENGE_TXT4 = "プレイヤーは黒番。\n右辺の白が大きい。\nだが左上の白はまだ繋がっておらず弱点が残っています。\n黒はこの白への攻めをみながら、右辺白の削減をはかります。";
        //public static string IDS_CHALLENGE_TXT5 = "プレイヤーは白番。\n右辺の黒の厚みが強い。\n白は右辺の５子が分離されると大変つらいので早めの対処が必要です。\n白は上辺右辺へのウチコミと右辺の黒の厚み等をみながら\n打開しなければならず難しい局面です。";
        //public static string IDS_CHALLENGE_TXT6 = "プレイヤーは白番。\n白は３隅に地を確保していますが、\n黒は上辺と右下辺に大きな地模様があります。\n白は下辺黒の攻めをみながら、右辺の黒模様をどう減らすかが\n勝負処です。";
        //public static string IDS_CHALLENGE_TXT7 = "プレイヤーは黒番。\n白が若干地合いで先行しています。\n黒は右下の白を狙いながら上辺の黒の厚みをどう生かすかが重要です。";
        //public static string IDS_CHALLENGE_TXT8 = "プレイヤーは黒番。\n黒は３隅を占めていますが、全体的には白の厚みに負けています。\n黒は右辺白に対するヨセと左辺白の圧縮、\nおよび、右上隅の地を大事にしながら大ヨセを積極的に進めるのが\n勝機に結びつきます。";
        //public static string IDS_CHALLENGE_TXT9 = "プレイヤーは黒番。\n上辺の要石（ポン抜き）を取られ黒の不利な局面です。\n上辺の白地を減らしながら左辺の黒地を育てられるでしょうか？\n黒は大ヨセをどの順番で処理するのか苦心の場面です。";

        //public static string IDS_RATING_TXT0 = "コンピュータの棋力がプレイヤーより高いため、\nコンピュータが白石を持って対局を開始します。";
        //public static string IDS_RATING_TXT1 = "プレイヤーの棋力がコンピュータより高いため、\nプレイヤーが白石を持って対局を開始します。";

        //public static string IDS_PAIR_TXT0 = "ペア内の先番は\nプレイヤーに決まりました。";
        //public static string IDS_PAIR_TXT1 = "ペア内の先番は\nパートナーに決まりました。";

        //public static string IDS_PAIR_RESULT0 = "経験値%d獲得しました。\n次の棋力に必要な経験値は%dです。";
        //public static string IDS_PAIR_RESULT1 = "経験値%d獲得しました。\nパートナーの棋力が%sになりました。";
        //public static string IDS_PAIR_RESULT2 = "経験値%d獲得しました。\nパートナーの棋力が二段になりました。\n最高レベル到達です！　おめでとうございます！";
        //public static string IDS_PAIR_RESULT3 = "経験値%d獲得しました。";

        public static int TE_GAME = 0;//			CWnd::ID_TIMER_0
        public static int TE_HINT = 1;//               CWnd::ID_TIMER_1
        public static int TE_OTHER_SELECT = 2;//   CWnd::ID_TIMER_2
        public static int TE_REAL_STONE_VIEW = 3;//  CWnd::ID_TIMER_3
        public static int TE_AUTOPLAY = 1;//         CWnd::ID_TIMER_1
        public static int TE_AREA = 1;//           CWnd::ID_TIMER_1
        public static int TE_CALLSE = 3;//		CWnd::ID_TIMER_3
        static int g_nTimeTic = 0;
        //static void GameDrawTimerProc(void* p)
        //{
        //    CGameWnd* pWnd = (CGameWnd*)p;
        //    if (pWnd)
        //    {
        //        g_nTimeTic++;
        //        if (g_nTimeTic == 10)
        //        {
        //            pWnd->SendMessage(WM_TIMER, TE_GAME);
        //            g_nTimeTic = 0;
        //        }
        //        pWnd->UpdateWindow();
        //    }
        //}
        Coroutine Coroutine_GameTimerProc_TE_GAME = null;
        IEnumerator GameTimerProc_TE_GAME(int TimeID, float duration)
        {
            while (true)
            {
                yield return new WaitForSeconds(duration);
                g_nTimeTic++;
                if (g_nTimeTic == 10)
                {
                    OnTimer(TimeID);
                    //                    pWnd->PostMessage(WM_TIMER, TE_GAME);
                    g_nTimeTic = 0;
                }
            }
        }
        Coroutine Coroutine_GameTimerProc_TE_HINT = null;
        IEnumerator GameTimerProc_TE_HINT(int TimeID, float duration)
        {
            while (true)
            {
                yield return new WaitForSeconds(duration);
                OnTimer(TimeID);
            }
        }
        Coroutine Coroutine_GameTimerProc_TE_AUTOPLAY = null;
        IEnumerator GameTimerProc_TE_AUTOPLAY(int TimeID, float duration)
        {
            while (true)
            {
                yield return new WaitForSeconds(duration);
                OnTimer(TimeID);
            }
        }
        
        static void AreaTimeProc(/*void* p*/)
        {
            //g_pSS_Interface->SS_SetTimerFlag(Constants.TRUE);
        }
        //static void AreaWaitProc(void* p)
        //{
        //    CGameWnd* pWnd = (CGameWnd*)p;
        //    if (pWnd)
        //    {
        //        pWnd->UpdateWindow();
        //    }
        //}
        //static void CallSEProc(void* p)
        //{
        //    (void)p;
        //}

        private BOOL m_bFirstInited;


        //CTIGroup m_t2gGame0;
        //CTSLayout m_lytGame0;
        //CTIGroup m_t2gGame1;
        //CTSLayout m_lytGame1;
        //CTIGroup m_t2gGameMenu;
        //CTSLayout m_lytGameMenu;

        //CTSAnim m_animTurnPlayer1;
        //CTSAnim m_animTurnPlayer2;

        //CTSAnim m_animPartnerTurnPlayer1;
        //CTSAnim m_animPartnerTurnPlayer2;
        //// CTSAnim		m_animKifuCursor;
        //CTSAnim m_animPutStoneAnim19;
        //CTSAnim m_animPutStoneAnim13;
        //CTSAnim m_animPutStoneAnim9;

        ////< Zoom
        //CTSAnim m_animZoomIn;
        //CTSAnim m_animZoomOut;
        ////>

        //CTSPicturePane m_paneCursor;
        int m_nCursorID;        // 0:Black, 1:White, 2:Other
        //CTile m_BAreaMark;
        //CTile m_WAreaMark;

        PLAY_SETTING m_oldSet = new PLAY_SETTING();

        //MOVE[] m_moveCandi = new MOVE[10];
        BOOL m_bReadState;
        ////Rule m_pRule;
        //PLAY_SETTING m_pSetInfo;
        //BYTE[,] m_byReadIniBoard = new BYTE[19, 19];

        ////MiniEngine m_pEditEngine;

        BOOL m_bKifuEdit;
        //int m_nKEditMode;

        int m_nPreStatus;
        int m_nOtherSelecting;  // 0:None, 1:Otherable, 2:??, 3:Other_Blanking

        short m_nCurNum;
        byte[] m_byArea = new byte[361];
        byte[] m_byBackArea = new byte[361];
        BOOL m_bEditArea;
        BOOL m_bShowArea;
        DWORD m_Time;
        BOOL m_bShowHint;
        int m_nHintCount;
        HINT_MOVE m_HintMove;
        //int m_nCandis;
        //BOOL m_bIsEdited;
        //int m_nEditMode;
        //int m_nCurEditStone;
        BOOL m_bFirst;
        int m_nBoardSize;

        //BOOL m_bRealStone;
        int m_nLastStatus;

        //int m_nNigiriFocus;

        //string m_sBScoreText;// = new char[30];
        //string m_sWScoreText;// = new char[30];
        //string m_sGomiText;// = new char[30];
        ////string m_sTotalScoreText;// = new char[30];

        //BOOL m_bDrawResult;
        GAME_RESULT m_gameResult;       // -1: none, 0:player1 win, 1:player2 win, 2:draw
        ENDING_TYPES m_endType;

        int m_nBGIndex = 0;
        int m_nBgmType;

        byte[] m_byMarkBoard = new byte[361];
        //int m_nSelEdit;

        //int m_nGameMsg;
        //int m_nStatusBar;
        //int m_nStatusBar1;

        //int m_nMemState;

        //BOOL m_bEnableNext;
        //BOOL m_bEnableBack;
        //BOOL m_bEnableOther;

        //BOOL m_bStop5Beep;
        ////IgoYomiage m_ShogiYomiage;

        ANIM_STATE m_ShowAnimState; // この状態にしたがって追加的にペインを表示する
        int m_nNigiriResult;    // 0:Player1 is Black, 1:Player2(CPU) is Black
        //BOOL m_bSwitching;      // Constants.TRUE : is now preview<->selopp<->gameset<->game switching.
        //                        // MBridge.SS_ST_REPLAY using
        BOOL m_bPreviewState;

        //int m_nNextWnd;

        ////< lus pair game
        //BOOL m_bPairThink;
        ////>
        //BOOL m_bTimerEvent;
        BOOL m_bHideCursor;
        BOOL m_bRetract;
        ////< Button
        ////CTSAnimButton m_animBtn[ID_BTN_COUNT];
        GAME_BTN_STATUS m_nBtnStatus;

        BOOL m_bThinkEngine;
        int m_bThinkInterface;
        #endregion parameter

        //////////--------------------cpp
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////
        //
        //					Game Main Member Functions.
        //
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////










        //        public void LoadMainRes()
        //        {

        //        }



        //        ~GamePanelManager()
        //        {
        //            //g_pSS_Interface->SS_StopThink();

        //            //delete m_pEditEngine;
        //            //delete m_pRule;
        //            //delete m_pSetInfo;
        //        }


        //        void OnLoadResource()
        //        {
        //            //m_t2gGame0.OpenT2g(STR_T2G_GAME0);
        //            //m_t2gGame1.OpenT2g(STR_T2G_GAME1);
        //            //m_t2gGameMenu.OpenT2g(STR_T2G_GAMEM);

        //            //LoadLayout();

        //            //CGameTouchWnd::SetResource(&m_t2gGame0, &m_lytGame0);

        //            //m_GameTitle.SetResource(&m_t2gGame0, &m_lytGame0);
        //            //m_BPInfo.SetResource(&m_t2gGame0, &m_lytGame0);
        //            //m_WPInfo.SetResource(&m_t2gGame0, &m_lytGame0);
        //            //m_GameInfo.SetResource(&m_t2gGame0, &m_lytGame0);
        //            //m_GameMsg.SetResource(&m_t2gGame0, &m_lytGame0);
        //            //m_GameKifu.SetResource(&m_t2gGame0, &m_lytGame0);

        //        }

        //        void OnSetGraphicsData()
        //        {
        //        }

        //        void LoadLayout()
        //        {
        //            //if (m_lytGame0.Load(&m_t2gGame0, "G0", this) == Constants.FALSE)
        //            //{
        //            //    LOG_OUT("Error! Load Layout Fail(G0)\n");
        //            //    return;
        //            //}
        //            //if (m_lytGame1.Load(&m_t2gGame1, "G1", this) == Constants.FALSE)
        //            //{
        //            //    LOG_OUT("Error! Load Layout Fail(G1)\n");
        //            //    return;
        //            //}
        //            //if (m_lytGameMenu.Load(&m_t2gGameMenu, "GM", this) == Constants.FALSE)
        //            //{
        //            //    LOG_OUT("Error! Load Layout Fail(GM)\n");
        //            //    return;
        //            //}
        //        }



        //        void OnActive()
        //        {
        //        }
        //void SetTextures()
        //{
        //    //char szTempName[100];
        //    //char* szBStone[] = { "GK_stone9B.gxt", "GK_stone13B.gxt", "GK_stone13B.gxt" };
        //    //char* szWStone[] = { "GK_stone9W.gxt", "GK_stone13W.gxt", "GK_stone13W.gxt" };
        //    //char* szRStone[] = { "GK_last9.gxt", "GK_last13.gxt", "GK_last13.gxt" };
        //    //char* szBHintStone[] = { "GK_stone9B_hint.gxt", "GK_stone13B_hint.gxt", "GK_stone13B_hint.gxt" };
        //    //char* szWHintStone[] = { "GK_stone9W_hint.gxt", "GK_stone13W_hint.gxt", "GK_stone13W_hint.gxt" };


        //    GameResource(Constants.TRUE);

        //    //m_picBStone.Load(&m_t2gGame0, szBStone[GetBoardIndex()]);
        //    //m_picWStone.Load(&m_t2gGame0, szWStone[GetBoardIndex()]);

        //    //m_picBHintStone.Load(&m_t2gGame0, szBHintStone[GetBoardIndex()]);
        //    //m_picWHintStone.Load(&m_t2gGame0, szWHintStone[GetBoardIndex()]);

        //    //sprintf(szTempName, "Cursor%d", m_nBoardSize);
        //    //m_paneCursor = m_lytGame0.GetPicturePane(szTempName);

        //    //m_picLastMark.Load(&m_t2gGame0, szRStone[GetBoardIndex()]);

        //    //if (m_nBoardSize == SIZE19)
        //    //{
        //    //    m_picBJMark.Load(&m_t2gGame0, "GK_joseki13B.gxt");
        //    //    m_picWJMark.Load(&m_t2gGame0, "GK_joseki13W.gxt");
        //    //}
        //}
        //        void GameResource(BOOL bLoad)
        //        {
        //            //LOG_OUT(" GameResource()	bLoad = %d\n", bLoad);

        //            LoadMainRes();
        //        }



        void Destroy(int nNextWnd)
        {
            //if (g_pSS_Interface->SS_IsThinking())
            //{

            //}
            //m_nNextWnd = nNextWnd;
            ///*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_NONE);

            //DestroyWindow(nNextWnd);
        }

        //        //        void OnDestroy()
        //        //        {
        //        //            //if ((m_nNextWnd >= 0) && (m_nNextWnd != WND_OPTION))
        //        //            //    StopBGM();
        //        //            //m_ShogiYomiage.YomiAgeSoundStop();
        //        //            //OnDestroy();
        //        //        }



        //////////////////////////////////////////////////////////////////////////////////////////////////
        //							Private Member Functions.
        //////////////////////////////////////////////////////////////////////////////////////////////////
        void UpdateFindMove()//콤퓨터가 수를 썼을떄(엔진스레드에서 콤퓨터 사고가 끝났을떄 호출
        {
            //printf("m_bThinkEngine = Constants.FALSE \n");
            m_bThinkEngine = Constants.FALSE;
            GameEngineInterface.DoSS_SetTimerFlag(0/*Constants.FALSE*/);
            //------------------------------------------------------------------
            //------------------- Think Result Proc Function --------------------	
            int nStatus = GameEngineInterface.DoSS_GetStatus();
            ////ASSERT(nStatus >= MBridge.MBridge.SS_ST_PLAY);
            if (nStatus < MBridge.SS_ST_PLAY)
                return;

            //< lus 20140409 End Confirm
            BOOL bConfirmPass = Constants.FALSE;
            int nConfirm = GameEngineInterface.DoSS_IsInConfirm();//대국이 끝났는가 상태 검사.
            if (nConfirm > 0)//끝난 상태인지 알고 푸다.
            {
                if (GameEngineInterface.DoSS_EndConfirm() == 0)
                {
                    //AfxMessageBox("コンピュータは\n終局に同意しませんでした。");//
                    MessageControl.OnShowWindow("コンピュータは\n終局に同意しませんでした。", MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_ATARI, this);

                    SetStBarAnim(Constants.TRUE);
                    UpdateStatusBar(Constants.FALSE);
                    UpdateGameMsg();

                    return;
                }
                Vector2 pt = new Vector2(-1, -1);
                if (nConfirm == 2)
                {
                    PlaceManMove((int)pt.x, (int)pt.y);

                    SetStBarAnim(Constants.TRUE);
                    UpdateStatusBar(Constants.FALSE);
                    UpdateGameMsg();
                    return;
                }

                PlaceManMove((int)pt.x, (int)pt.y, Constants.FALSE, Constants.TRUE);
                bConfirmPass = Constants.TRUE;
            }
            //>

            int nCurrPlayer = GameEngineInterface.DoSS_GetCurrentPlayer();
            ////ASSERT(nCurrPlayer >= MBridge.SS_COM);
            if (nCurrPlayer < MBridge.SS_COM)
                return;

            //while (CIgoYomiage.ME.IsSoundPlay())
            //{
            //    //if (m_bTimerEvent)
            //    //    SendMessage(WM_TIMER, TE_GAME);
            //    //m_bTimerEvent = Constants.FALSE;
            //    //UpdateWindow();
            //}

            int npos;
            MOVE stMove = new MOVE();

            stMove.nStoneColor = (BYTE)GameEngineInterface.DoSS_GetComColor();//->m_nComColor;
            stMove.nStoneNum = (short)(m_nCurNum + 1);
            //stMove.nDeadCount = 0;

            npos = GameEngineInterface.DoSS_GetMove(MBridge.THINK_MAIN, ref stMove);// 콤퓨터수를 얻는다.

            //# ifdef _USER_GAME_WIN_
            //            if ((!m_bShowHint) && (g_nUserGameWin != 0))
            //            {
            //                stMove.x = -1;
            //                stMove.y = -1;
            //            }
            //#endif

            if (m_bShowHint)//hint일때 도 이 함수 에 들어 온다.
            {
                int nColor = 0, nScore = 0;
                GameEngineInterface.DoSS_GetAhead(ref nColor, ref nScore);

                GameEngineInterface.DoSS_SetPlayInfo(m_oldSet, 0/*Constants.FALSE*/);
                GameEngineInterface.DoSS_SetAhead(nColor, nScore);

                SetStBarAnim(Constants.TRUE);
                UpdatePlayerInfo_Time();
                if (GameEngineInterface.DoSS_GetStatus() != MBridge.SS_ST_PLAY)
                {
                    m_bShowHint = Constants.FALSE;
                    return;
                }
//# ifdef _AUTO_GAME_MODE_	
                if (Common.g_bAutoGameTest)
                {
                    m_bShowHint = false;
                    UpdateStatusBar(false);
                    UpdateGameMsg();
                    int npos1;
                    //	int		ncount= 0;
                    MOVE stMove1 = new MOVE();

                    stMove1.nStoneColor = (BYTE)GameEngineInterface.DoSS_GetComColor();
                    stMove1.nStoneNum = (short)(m_nCurNum + 1);
                    //stMove.nDeadCount = 0;

                    npos1 = GameEngineInterface.DoSS_GetMove(MBridge.THINK_MAIN, ref stMove1);

                    /*	DBOARD byBoard;
                    g_pSS_Interface->SS_GetBoard(byBoard);
                    if (stMove.x != -1)
                    {
                    if ((byBoard[stMove.y][stMove.x] == SS_WHITE) || (byBoard[stMove.y][stMove.x] == SS_BLACK))
                    {
                    AfxMessageBox("Error!");
                    ManAutoPlaceStone();
                    }
                    }*/

                    PlaceManMove(stMove1.x, stMove1.y);
                    return;
                }
//#endif
                //UpdateWindow();
                if (stMove.x == -1)//hint가 없으면 time을 정지시키고 처음 hint를 눌렀을때 시간으로 되돌려놓는것 같은데 잘 모르겠다.
                {
                    m_bShowHint = Constants.FALSE;
                    EndTimers();
                    UpdateStatusBar(Constants.FALSE);
                    if (!isCurrentCursorEnable())
                        DrawCursor();//csc add
                    if (Globals.IsCpuGame())
                        SetMsgText("プレイヤーの\n手番です。\nヒントの候補手は\nありません。", Constants.FALSE);
                    else
                    {
                        if (MM_GetTurnPlayer() == 0)
                            SetMsgText("プレイヤー１の\n手番です。\nヒントの候補手は\nありません。", Constants.FALSE);
                        else
                            SetMsgText("プレイヤー２の\n手番です。\nヒントの候補手は\nありません。", Constants.FALSE);
                    }

                    //UpdateWindow();
                    RestartTimers();
                    return;
                }
                StartHintTimer();
                UpdateStatusBar(Constants.FALSE);
                UpdateGameMsg();
                return;
            }

            //< lus pair game
            //if (m_bPairThink)
            //{
            //    int nColor, nScore;
            //    g_pSS_Interface->SS_GetAhead(nColor, nScore);

            //    g_pSS_Interface->SS_SetPlayInfo(m_oldSet, Constants.FALSE);
            //    g_pSS_Interface->SS_SetAhead(nColor, nScore);
            //    m_bPairThink = Constants.FALSE;

            //}
            //>

            //LUS Move
            m_nOtherSelecting = 0;

            //if (stMove.x != -1)
            //{
            //    m_nCandis = g_pSS_Interface->SS_GetCandidates(m_moveCandi);//후보수 개수 //다른수표시를 위해서
            //    if (m_nCandis > 0)
            //    {
            //        m_nOtherSelecting = 1;//by Sim
            //    }
            //}

            m_nCurNum++;

            if (npos == Common.GAME_NONE)
            {
                m_nOtherSelecting = 0;
                UpdateGameMsg();
                return;
            }

            stMove.nStoneColor = (BYTE)(GameEngineInterface.DoSS_GetTurn());

            DWORD time = (m_Time == 0) ? 1 : m_Time;
            stMove.nTime = (int)time;

            int nret = GameEngineInterface.DoSS_PutStone(stMove);//엔진에 돌놓기

            if (nret == Common.SS_COUNTOVER)//기보넘침일떄
            {
                m_nOtherSelecting = 0;
                SetStBarAnim(Constants.TRUE);
                UpdatePlayerInfo_Time();
                if (GameEngineInterface.DoSS_GetStatus() != MBridge.SS_ST_PLAY)
                {
                    UpdateGameMsg();
                    return;
                }
//# ifdef _AUTO_GAME_MODE_	
                if (Common.g_bAutoGameTest)
                {
                    AutoEndProc();
                    AutoRestart();
                }
                else
//#endif
                {
                    SoundManager.ME.StopEM(0);
                    SoundManager.ME.StopEM(1);
                    SetMsgText("", Constants.FALSE);
                    //DispMessage(IDS_GAMEABORT, MB_OK);
                    MessageControl.OnShowWindow(IDS_GAMEABORT, MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_ATARI, this);

                    OnPause();

                }
                UpdateGameMsg();
                return;
            }
            if (nret < Common.SS_OK)
            {
//# ifdef _AUTO_GAME_MODE_
                if (Common.g_bAutoGameTest)
                {

                    string szErr = "";
                    szErr = string.Format("Error(ComputerPlaceStone) ,\n {0} (x = {1}, y = {2})\n", nret, stMove.x, stMove.y);
                    //sprintf(szErr, "Error(PlaceManMove) ,\n SS_NOTPLACE(x = %d, y = %d)\n", nPosX, nPosY);
                    AutoError(szErr);
                }
//#endif
                m_nOtherSelecting = 0;
                UpdateGameMsg();
                return;
            }


            if (IsAbleShowArea())//< lus 20130416
                GetArea();

            AddLastStone(ref stMove);

            SoundManager.ME.StopEM(0);
            SoundManager.ME.StopEM(1);
            if (stMove.x != -1)
            {
                // Play EM
                SoundManager.ME.PlayEM(SND_EFFECT.SE_STONE, 1);
                PlaySoundKifu(stMove.nStoneColor, stMove.x, stMove.y);
            }

            GameEngineInterface.DoSS_NextTurn();

            //PutStoneEffect(stMove);
            ChangeTurn_Proc();

            //m_bTimerEvent = Constants.FALSE;

            if (GameEngineInterface.DoSS_GetStatus() != MBridge.SS_ST_PLAY)
            {
                m_nOtherSelecting = 0;
                return;
            }
            DrawPutStoneAnim();
            DrawStone();//UpdateWindow();//onpaint와 같이 재그리기 함수 같아 보인다.
            UpdateGameBtnStatus();//csc--돌을 그릴때 마다 단추들을 update한다.
            UpdateCallSe();

            if ((nret == Common.SS_DANSU) && (Globals.g_OptionInfo.IsAtariWarn() == Constants.TRUE))//단수일떄 경고
            {
                if (Globals.g_OptionInfo.IsAtariWarn() == Constants.TRUE)
                {
//# ifdef _AUTO_GAME_MODE_
                    if (!Common.g_bAutoGameTest)
//#endif
                    {
                        MessageControl.OnShowWindow(IDS_ATARI, MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_ATARI, this);

                        //DispMessage(IDS_ATARI, MB_OK);
                        SoundManager.ME.StopEM(0);
                        SoundManager.ME.StopEM(1);
                    }
                }
            }
            else if ((nret == Common.SS_PASS) && (!bConfirmPass))//콤퓨터가 pass했다고 메쎼지 알려준다.
            {
//# ifdef _AUTO_GAME_MODE_
                if (!Common.g_bAutoGameTest)
//#endif
                {
                    //if (!IsPairGame())
                    MessageControl.OnShowWindow(IDS_PASS, MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_PASS, this);

                        //DispMessage(IDS_PASS, MB_OK);
                    //else
                    //{
                    //    if (IsOrderComputer())
                    //        DispMessage(IDS_PARTNER_PASS, MB_OK);
                    //    else
                    //        DispMessage(IDS_PASS, MB_OK);
                    //}
                }
                m_Time = 0;

                SoundManager.ME.StopEM(0);
                SoundManager.ME.StopEM(1);
            }

            if (GameEngineInterface.DoSS_GetPassCount() == 2)//pass 두번이므로 대국 끝낸다.
            {
                m_nOtherSelecting = 0;
                SoundManager.ME.StopEM(0);
                SoundManager.ME.StopEM(1);
                SetStBarAnim(Constants.TRUE);
                GameEngineInterface.DoSS_NextTurn();
                ProcGameOver(ENDING_TYPES.ENDING_NORMAL, -1);
                return;
            }

            //<製品履歴書PS3銀星囲碁2_評価 No.322
            if (GameEngineInterface.DoSS_GetKifuSize() >= MBridge.MAX_KIBO_COUNT - 1)
            {
                m_nOtherSelecting = 0;
                SoundManager.ME.StopEM(0);
                SoundManager.ME.StopEM(1);
                SetStBarAnim(Constants.TRUE);
                GameEngineInterface.DoSS_NextTurn();
                ProcGameOver(ENDING_TYPES.ENDING_KIFUOVER, -1);
                return;
            }
            //>

            SetStBarAnim(Constants.TRUE);
            UpdateStatusBar(Constants.FALSE);

            UpdateGameMsg();
            //if (GameEngineInterface.DoSS_GetCurrentPlayer() >= MBridge.SS_COM)//만약 콤대 콤이면
            //    ComputerPlaceStone();
            ////<
            //else
            //{
            //    if (IsPairGame() && g_pSS_Interface->SS_GetPairTurn() == Common.SS_PAIR_PARTNER)
            //        PairPlaceStone();
            //}
            //>

            //# ifdef _AUTO_GAME_MODE_	
            if (Common.g_bAutoGameTest)
            {
                if (GameEngineInterface.DoSS_GetCurrentPlayer() == MBridge.SS_MAN)
                    ManAutoPlaceStone();
            }
//#endif
        }

        //        // SS_Interface relation functions.
        //        // Engine Setting Relations.


        void Doc2Engine(ref GameDoc doc)
        {

            //doc >> g_pSS_Interface;
            doc.exportGameInterface();
            m_nNigiriResult = Globals.g_UserInfo.GetNigiriResult();
            GotoInit();
        }

        //        void BoardEditSetting2Engine()
        //        {
        //            //PLAY_SETTING2 set;
        //            //g_pSS_Interface->SS_GetPlayInfo(set);

        //            //set.nBoardSize = Globals.g_playRule.GetBoardSizeVal();
        //            //set.nBlackPlayer = MBridge.SS_MAN;
        //            //set.nWhitePlayer = MBridge.SS_MAN;
        //            //set.nGomi = 65;
        //            //set.nHandicap = 0;
        //            //set.nHabit = 0;
        //            //set.nSpirit = 0;
        //            //set.nMasterEngine = MBridge.SS_ENGINE5_12;
        //            //set.nRule = MBridge.SS_MAN;
        //            //set.nExComLevel = MBridge.SS_LEVEL_2DAN;
        //            //set.nComLevel = (set.nMasterEngine & 0xff) - 1;
        //            //set.n1stMoveCorner = 0;

        //            //g_pSS_Interface->SS_SetPlayInfo(set, Constants.TRUE);

        //            GotoInit();
        //        }


        void GotoNigiri()
        {
            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_NIGIRI);
        }
        void GotoPlay()
        {
            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_PLAY);

            if (IsAbleShowArea())
                GetArea();
        }
        void GotoKifuReplay()
        {
            MOVE move = new MOVE();
            CheckKifu();
            for (int i = 0; i < GameEngineInterface.DoSS_GetKifuSize(); i++)
            {
                GameEngineInterface.DoSS_Replay_Add(1);
                if (i + 1 > GameEngineInterface.DoSS_GetKifuSize())
                    break;
                GameEngineInterface.DoSS_GetKifuMove(i + 1, ref move);
            }

            ///*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_REPLAY);
        }
        //        void GotoBoardEdit()
        //        {
        //            /*g_pSS_Interface->*/
        //            SS_SetStatus(MBridge.SS_ST_EDIT);
        //        }



        //        ///////////////////////////////////////
        //        //	Game Component Controling.


        void PlayBGM_ByState()
        {
            SND_EFFECT nBgmIndex = SND_EFFECT.BGM_GAME1;
            int nGameStatus = GameEngineInterface.DoSS_GetStatus();

            //PRINTF("PlayBGM_ByState: nGameStatus = %d, m_nBgmType = %d\n", nGameStatus, m_nBgmType);

            if (m_nBgmType == 4)
            {
                SoundManager.ME.StopBGM();
                SoundManager.ME.SetEnableBGM(Globals.g_OptionInfo.IsPlayBGM());

                return;
            }

            switch (nGameStatus)
            {
                case 4:// MBridge.SS_ST_PLAY:
                    switch (m_nBgmType)
                    {
                        case 1: nBgmIndex = SND_EFFECT.BGM_GAME1; break;
                        case 2: nBgmIndex = SND_EFFECT.BGM_GAME2; break;
                        case 3: nBgmIndex = SND_EFFECT.BGM_GAME3; break;
                        //case 4: nBgmIndex = BGM_GAME4; break;
                        //case 5: nBgmIndex = BGM_GAME5; break;
                        //case 6: nBgmIndex = BGM_GAME6; break;
                        default: return;
                    }
                    break;
                case 2:// MBridge.SS_ST_EDIT_TERR:
                    if (m_nPreStatus == MBridge.SS_ST_PLAY)
                    {
                        switch (m_nBgmType)
                        {
                            case 1: nBgmIndex = SND_EFFECT.BGM_GAME1; break;
                            case 2: nBgmIndex = SND_EFFECT.BGM_GAME2; break;
                            case 3: nBgmIndex = SND_EFFECT.BGM_GAME3; break;
                            //case 4: nBgmIndex = BGM_GAME4; break;
                            //case 5: nBgmIndex = BGM_GAME5; break;
                            //case 6: nBgmIndex = BGM_GAME6; break;
                            default: return;
                        }
                    }
                    else
                        nBgmIndex = SND_EFFECT.BGM_REPLAY; break;
                case 3:// MBridge.SS_ST_EDIT:
                case 1:// MBridge.SS_ST_REPLAY:
                case 40:// MBridge.SS_ST_AUTOPLAY:
                case 7:// MBridge.SS_ST_GAMEOVER:
                    nBgmIndex = SND_EFFECT.BGM_REPLAY;
                    break;
            }

            //LoadBGM(nBgmIndex);
            SoundManager.ME.PlayBGM(nBgmIndex);
        }


        //        //        void PlayWinLoseBGM(int nSeID, BOOL d)
        //        //        {

        //        //            {
        //        //                LoadBGM(nSeID);
        //        //                PlayBGM(nSeID, Constants.FALSE);
        //        //            }
        //        //        }


        void PlaySoundKifu(int nColor, int nX, int nY)
        {
            int nStatus = GameEngineInterface.DoSS_GetStatus();
            if (Globals.g_OptionInfo.IsPlaySE() == Constants.TRUE && nStatus == MBridge.SS_ST_PLAY)
            {
            }
            else
                return;

            //m_ShogiYomiage.YomiAgeGibo(nColor, nX, nY);
            CIgoYomiage.ME.YomiAgeGibo(nColor, nY, nX);
        }

        //        //        //////////////////////////////////////////////////////////////////////////////////////////////////
        //        //        //							Game State Changing Functions
        //        //        //									SetState();
        //        //        //////////////////////////////////////////////////////////////////////////////////////////////////
        //        //        // function : restart a new game use setting of Globals.g_playRule and Globals.g_UserInfo.m_GameMode.
        //        //        // ???->MBridge.SS_ST_NONE->MBridge.SS_ST_PLAY
        //        //        void ProcGameStart()
        //        //        {
        //        //            m_nNigiriResult = -1;

        //        //            RuleSetting2Engine(Constants.TRUE);

        //        //            InitGameCtrls();
        //        //            UpdateGameCtrls();

        //        //            //	ShowStartingAnimations();//lus del 20130330
        //        //            StartGame();
        //        //        }
        // function : start a game with setting info's of g_pSS_Interface.
        // {NONE | BOARDEDIT}->MBridge.SS_ST_PLAY
        void StartGame()
        {
            changeAppletMode(Applet_MODE.Two_Mode);

            //# ifdef _USER_GAME_WIN_
            //Common.g_nUserGameWin = 0;
            //#endif
            if (Globals.g_OptionInfo.IsPlaySE() == Constants.TRUE)
            {
                CIgoYomiage.ME.YomiAgeSoundStop();
            }
            //처음에는 아무상태아니다.
            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_NONE);
            UpdateGameTitle();

            //기보입력이 아는경우에 니기리결정
            //< lus add 20130330
            if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
            {
                if (Globals.g_playRule.GetFirstPlayer() == 2 && m_nNigiriResult == -1) // ニギリの時ニギリアニメー
                {
                    NigiriProc();
                    return;
                }
            }
            //>
            //대국개시 같은 animation을 보여준다.
            //< lus add 20130330
            if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
            {
                StartCoroutine(GameStart_Animation());
                return;
            }
            //>

            StartGame_step2();
        }
        // Function : Game ending proc.
        // MBridge.SS_ST_PLAY -> MBridge.SS_ST_GAMEOVER -> MBridge.SS_ST_EDIT_TERR(MBridge.SS_ST_REPLAY)
        void ProcGameOver(ENDING_TYPES endType, int nWho)//댁구이 끝았을떄  , 현재 차례색이 누구인가.  
        {//기권인가, pass와 pass인가.
            //AutoBoardZoomOut();

            // all ending process.
            EndTimers();
            StopPlayingAnims();//필요없음
            StopTurnAnim();//필요없음

            //< 製品履歴書PS3銀星囲碁2_評価 No.333
            CIgoYomiage.ME.YomiAgeSoundStop();

            //>

            // game ending process.
            switch (endType)
            {
                case ENDING_TYPES.ENDING_NORMAL:
                    m_bHideCursor = Constants.TRUE;
                    removeAllCursorObj();//csc add

                    m_GameMsg.SetMsgString("地合計算中", Constants.TRUE);
                    UpdateWindow();
                    GetArea();
                    m_bShowArea = Constants.TRUE;
                    //if (IsExGameMode())
                    //    m_bEditArea = Constants.FALSE;
                    //else
                        m_bEditArea = Constants.TRUE;

                    /*g_pSS_Interface->*/
                    SS_SetStatus(MBridge.SS_ST_GAMEOVER);
                    GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                    //DrawStone();//csc--게임이 끝나면 마크를 없애고 땅을 그려준다.
                    DrawArea();//csc--게임이 끝나면 땅을 그려준다.
                    break;
                case ENDING_TYPES.ENDING_TORYO:
                    m_bHideCursor = Constants.TRUE;
                    removeAllCursorObj();//csc add

                    Stop();
                    m_Time = 0;
                    /*g_pSS_Interface->*/
                    SS_SetStatus(MBridge.SS_ST_GAMEOVER);
                    break;
                case ENDING_TYPES.ENDING_KIFUOVER://기보제한으로 끝날떄
                    m_bHideCursor = Constants.TRUE;
                    Stop();
                    m_Time = 0;

                    UpdateWindow();
                    GetArea();
                    m_bShowArea = Constants.TRUE;

                    /*g_pSS_Interface->*/
                    SS_SetStatus(MBridge.SS_ST_GAMEOVER);
                    GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                    //DrawStone();//csc--게임이 끝나면 마크를 없애고 땅을 그려준다.
                    DrawArea();//csc--게임이 끝나면 땅을 그려준다.
                    break;
                case ENDING_TYPES.ENDING_TIMEOUT:
                    if (GameEngineInterface.DoSS_GetStatus() != MBridge.SS_ST_PLAY)
                        return;
                    if (GameEngineInterface.DoSS_IsThinking() == 1)
                        return;

                    m_bHideCursor = Constants.TRUE;
                    SoundManager.ME.StopEM(0);
                    SoundManager.ME.StopEM(1);
                    Stop();
                    //if (m_bReadState)
                    //    OnReadStop();
                    m_Time = 0;

                    /*g_pSS_Interface->*/
                    SS_SetStatus(MBridge.SS_ST_GAMEOVER);
                    //DrawStone();//csc--게임이 끝나면 마크를 없애고 땅을 그려준다.
                    DrawArea();//csc--게임이 끝나면 땅을 그려준다.
                    break;
                default:
                case ENDING_TYPES.ENDING_NONE:
                    break;
            }
            UpdateWnd_OnStateChange();

            // Get Game Result
            GetGameResult(endType, nWho);

            // Sound Proc
            //GameEnd_SoundProc();//csc remove
            // Show Game Reuslt.
            GameEnd_ShowResult();
            StartCoroutine(GameEnd_Animation(endType, nWho));



            ////if (endType == ENDING_TYPES.ENDING_NORMAL)
            ////{
            ////    ExGameTrophyProc();
            ////}

            ////while (IsPlayBGM())
            ////{
            ////    Sleep(100);
            ////    UpdateWindow();
            ////}

            //m_bHideCursor = Constants.FALSE;

            //// Goto next state.
            //switch (endType)
            //{
            //    case ENDING_TYPES.ENDING_NORMAL:
            //        {
            //            m_bShowArea = Constants.FALSE;
            //            //if (IsExGameMode())
            //            //    m_bEditArea = Constants.FALSE;
            //            //else
            //                m_bEditArea = Constants.TRUE;
            //            m_nPreStatus = MBridge.SS_ST_EDIT_TERR;
            //            /*g_pSS_Interface->*/
            //            SS_SetStatus(MBridge.SS_ST_EDIT_TERR);

            //            ChangeCursor();
            //            UpdateGameMsg();
            //            //SetStatusBar(STB_RESULT);
            //            UpdateWnd_OnStateChange();

            //            //PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT); //lus add 20130530 製品履歴書PS3銀星囲碁2 No.297
            //        }
            //        break;
            //    //case ENDING_TYPES.ENDING_TORYO:
            //    //    {
            //    //        if (IsExGameMode())
            //    //        {
            //    //            ExGameTrophyProc();
            //    //            ExGameEndProc();
            //    //        }
            //    //        else
            //    //        {
            //    //            /*g_pSS_Interface->*/
            //    //            SS_SetStatus(MBridge.SS_ST_REPLAY);

            //    //            ChangeCursor();
            //    //            UpdateGameMsg();
            //    //            SetStatusBar(STB_REPLAY);
            //    //            UpdateWnd_OnStateChange();

            //    //            PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);
            //    //        }
            //    //    }
            //    //    break;

            //    //case ENDING_TYPES.ENDING_KIFUOVER:
            //    //    {
            //    //        m_bShowArea = Constants.FALSE;
            //    //        if (IsExGameMode())
            //    //        {
            //    //            ExGameTrophyProc();
            //    //            ExGameEndProc();
            //    //        }
            //    //        else
            //    //        {
            //    //            /*g_pSS_Interface->*/
            //    //            SS_SetStatus(MBridge.SS_ST_REPLAY);

            //    //            ChangeCursor();
            //    //            UpdateGameMsg();
            //    //            SetStatusBar(STB_REPLAY);
            //    //            UpdateWnd_OnStateChange();

            //    //            PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);
            //    //        }
            //    //    }
            //    //    break;

            //    //case ENDING_TYPES.ENDING_TIMEOUT:
            //    //    {
            //    //        if (IsExGameMode())
            //    //        {
            //    //            ExGameTrophyProc();
            //    //            ExGameEndProc();
            //    //        }
            //    //        else
            //    //        {
            //    //            /*g_pSS_Interface->*/
            //    //            SS_SetStatus(MBridge.SS_ST_REPLAY);

            //    //            ChangeCursor();
            //    //            UpdateGameMsg();
            //    //            SetStatusBar(STB_REPLAY);
            //    //            UpdateWnd_OnStateChange();

            //    //            PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);
            //    //        }
            //    //    }
            //    //    break;
            //    //default:
            //    //case ENDING_TYPES.ENDING_NONE:
            //    //    break;
            //}
        }
        void ProcGameOver_step2(ENDING_TYPES endType, int nWho)
        {
            changeAppletMode(Applet_MODE.One_Mode);

            //if (endType == ENDING_TYPES.ENDING_NORMAL)
            //{
            //    ExGameTrophyProc();
            //}

            //while (IsPlayBGM())
            //{
            //    Sleep(100);
            //    UpdateWindow();
            //}

            m_bHideCursor = Constants.FALSE;


//# ifdef _AUTO_GAME_MODE_
            if (Common.g_bAutoGameTest)
            {
                /*g_pSS_Interface->*/
                SS_SetStatus(MBridge.SS_ST_EDIT_TERR);

                int nGameResult = 0, nEndingType = 0;
                GameEngineInterface.DoSS_GetGameResultForAnimation(ref nGameResult, ref nEndingType);
                if (nEndingType != 2)
                {
                    PLAY_SETTING set = new PLAY_SETTING();
                    GameEngineInterface.DoSS_GetPlayInfo(ref set);
                    int nManColor = (set.nBlackPlayer == MBridge.SS_MAN) ? Common.SS_BLACK : Common.SS_WHITE;

                    if (nGameResult == 0)
                    {
                        if (nManColor == Common.SS_BLACK)
                            Common.g_nBWin++;
                        else
                            Common.g_nWWin++;
                    }
                    if (nGameResult == 1)
                    {
                        if (nManColor == Common.SS_BLACK)
                            Common.g_nWWin++;
                        else
                            Common.g_nBWin++;
                    }

                }
                SleepWithUpdate(20 * 1000);
                AutoEndProc();
                AutoRestart();
                return;
            }
//#endif
            // Goto next state.
            switch (endType)
            {
                case ENDING_TYPES.ENDING_NORMAL:
                    {
                        m_bShowArea = Constants.FALSE;
                        //if (IsExGameMode())
                        //    m_bEditArea = Constants.FALSE;
                        //else
                        m_bEditArea = Constants.TRUE;
                        m_nPreStatus = MBridge.SS_ST_EDIT_TERR;
                        /*g_pSS_Interface->*/
                        SS_SetStatus(MBridge.SS_ST_EDIT_TERR);

                        ChangeCursor();
                        UpdateGameMsg();
                        //SetStatusBar(STB_RESULT);
                        UpdateWnd_OnStateChange();

                        PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT); //lus add 20130530 製品履歴書PS3銀星囲碁2 No.297
                        DrawStone();//승패후animation후 마크들을 없애고 area만 그려주게 하기 위하여
                    }
                    break;
                case ENDING_TYPES.ENDING_TORYO:
                    {
                        //if (IsExGameMode())
                        //{
                        //    ExGameTrophyProc();
                        //    ExGameEndProc();
                        //}
                        //else
                        //{
                            /*g_pSS_Interface->*/
                            SS_SetStatus(MBridge.SS_ST_REPLAY);

                            ChangeCursor();
                            UpdateGameMsg();
                            //SetStatusBar(STB_REPLAY);
                            UpdateWnd_OnStateChange();

                            PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);
                        //}
                        DrawStone();//승패후animation후 마크들을 없애고 area만 그려주게 하기 위하여
                    }
                    break;

                case ENDING_TYPES.ENDING_KIFUOVER:
                    {
                        m_bShowArea = Constants.FALSE;
                        //if (IsExGameMode())
                        //{
                        //    ExGameTrophyProc();
                        //    ExGameEndProc();
                        //}
                        //else
                        {
                            /*g_pSS_Interface->*/
                            SS_SetStatus(MBridge.SS_ST_REPLAY);

                            ChangeCursor();
                            UpdateGameMsg();
                            //SetStatusBar(STB_REPLAY);
                            UpdateWnd_OnStateChange();

                            PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);
                            DrawStone();//승패후animation후 마크들을 없애고 area만 그려주게 하기 위하여
                        }
                    }
                    break;

                case ENDING_TYPES.ENDING_TIMEOUT:
                    {
                        //if (IsExGameMode())
                        //{
                        //    ExGameTrophyProc();
                        //    ExGameEndProc();
                        //}
                        //else
                        {
                            /*g_pSS_Interface->*/
                            SS_SetStatus(MBridge.SS_ST_REPLAY);

                            ChangeCursor();
                            UpdateGameMsg();
                            //SetStatusBar(STB_REPLAY);
                            UpdateWnd_OnStateChange();

                            PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);
                            DrawStone();//승패후animation후 마크들을 없애고 area만 그려주게 하기 위하여
                        }
                    }
                    break;
                default:
                case ENDING_TYPES.ENDING_NONE:
                    break;
            }
        }
        // Game Restarting Proc
        IEnumerator ProcRestart_InReplay()
        {
            if (Globals.g_OptionInfo.IsPlaySE() == Constants.TRUE)
            {
                CIgoYomiage.ME.YomiAgeSoundStop();
            }

            int nstonenum = GetAllStoneNum();
            if (nstonenum < 0)
                yield break;

            int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();

            if (nstonenum > nCurNum)
            {
                int retReOpen;
                if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
                {
                    Block_ProcRestart_InReplay_IDS_REOPEN = MBridge.CALLBACK_BLOCK_START;
                    Block_ProcRestart_InReplay_IDS_REOPEN_RETURN = 0;
                    MessageControl.OnShowWindow(IDS_REOPEN, MESSAGE_TYPE.MSG_TYPE_YN, Common.MSG_ID_Block_ProcRestart_InReplay_IDS_REOPEN, this);
                    while (true)
                    {
                        yield return new WaitForSeconds(0.01f);
                        if (Block_ProcRestart_InReplay_IDS_REOPEN == MBridge.CALLBACK_BLOCK_END)
                        {
                            retReOpen = Block_ProcRestart_InReplay_IDS_REOPEN_RETURN;
                            break;
                        }
                    }
                    //retReOpen = AfxMessageBox(IDS_REOPEN, MB_YESNO, 1);
                }
                else
                {
                    Block_ProcRestart_InReplay_IDS_REOPEN1 = MBridge.CALLBACK_BLOCK_START;
                    Block_ProcRestart_InReplay_IDS_REOPEN1_RETURN = 0;
                    MessageControl.OnShowWindow(IDS_REOPEN, MESSAGE_TYPE.MSG_TYPE_YN, Common.MSG_ID_Block_ProcRestart_InReplay_IDS_REOPEN1, this);
                    while (true)
                    {
                        yield return new WaitForSeconds(0.01f);
                        if (Block_ProcRestart_InReplay_IDS_REOPEN1 == MBridge.CALLBACK_BLOCK_END)
                        {
                            retReOpen = Block_ProcRestart_InReplay_IDS_REOPEN1_RETURN;
                            break;
                        }

                    }
                    //retReOpen = AfxMessageBox(IDS_REOPEN1, MB_YESNO, 1);
                }
                //if (IsAppExit())
                //    return;
                if (retReOpen != (int)MESSABE_YN_LIST.IDYES)//0 Yes, 1 : no
                    yield break;
            }

            if (nCurNum > nstonenum)
                nCurNum = nstonenum;


            BOOL bRuleSet = Constants.FALSE;
            if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
            {
                int retRuleSet = 0;// AfxMessageBox(IDS_SELECT_REOPEN_RULESET, MB_ASK_CONT, 2);
                Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET = MBridge.CALLBACK_BLOCK_START;
                Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET_RETURN = 0;
                MessageControl.OnShowWindow(IDS_SELECT_REOPEN_RULESET,
                    MESSAGE_TYPE.MSG_TYPE_COS,
                    Common.MSG_ID_Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET, 
                    this);
                while (true)
                {
                    yield return new WaitForSeconds(0.01f);
                    if (Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET == MBridge.CALLBACK_BLOCK_END)
                    {
                        retRuleSet = Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET_RETURN;
                        break;
                    }

                }
                
                //if (IsAppExit())
                //    return;
                switch (retRuleSet)
                {
                    case (int)MESSABE_COS_LIST.ID_SAME_RESTART:       // continue game.
                        break;
                    case (int)MESSABE_COS_LIST.ID_DIFF_RESTART:       // continue with new setting.
                        bRuleSet = Constants.TRUE;
                        break;
                    case (int)MESSABE_COS_LIST.IDCANCEL:
                        yield break;
                }

                int nStatus = GameEngineInterface.DoSS_GetStatus();
                // switching & resetting.
                if (MBridge.SS_ST_REPLAY == nStatus || MBridge.SS_ST_AUTOPLAY == nStatus)// if( Globals.g_UserInfo.GetGameMode() & GAME_MODE.MODE_KIFU_REPLAY )
                {
                    PLAY_SETTING setInfo = new PLAY_SETTING();
                    GameEngineInterface.DoSS_GetPlayInfo(ref setInfo);
                    if ((setInfo.nBlackPlayer >= MBridge.SS_COM) || (setInfo.nWhitePlayer >= MBridge.SS_COM))
                        Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_CPU_CONT);
                    else
                        Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_2P_CONT);


                    if ((bRuleSet) || ((Globals.g_playRule.GetFirstPlayer() == 2) && (Globals.g_UserInfo.GetNigiriResult() == -1)))
                    {
                        //bRuleSet = Constants.TRUE;
                        //////ASSERT(!((Globals.g_playRule.GetFirstPlayer() == 2) &&
                        ////    (Globals.g_UserInfo.GetNigiriResult() == -1)));
                        
                        Block_Window_Flag = MBridge.CALLBACK_BLOCK_START;
                        StartCoroutine(SwitchWindow(WND_LIST.WND_SELOPP));
                        while (true)
                        {
                            yield return new WaitForSeconds(0.01f);
                            if (Block_Window_Flag == MBridge.CALLBACK_BLOCK_END)
                                break;
                        }
                        WND_LIST nRetSwitch = nPrevWnd;
                        //m_bSwitching = Constants.TRUE;
                        //int nRetSwitch = SwitchWindow(WND_SELOPP);
                        //m_bSwitching = Constants.FALSE;

                        if (nRetSwitch != WND_LIST.WND_RULESET)//WND_GAME)//새로운 률이 아니면
                        {
                            //delete OnShowWindow();
                            if ((setInfo.nBlackPlayer >= MBridge.SS_COM) || (setInfo.nWhitePlayer >= MBridge.SS_COM))
                                Globals.g_UserInfo.SetGameMode((GAME_MODE)(GAME_MODE.MODE_KIFU_REPLAY | GAME_MODE.GAME_MODE_CPU));
                            else
                                Globals.g_UserInfo.SetGameMode((GAME_MODE)(GAME_MODE.MODE_KIFU_REPLAY | GAME_MODE.GAME_MODE_2P));

                            PlayBGM_ByState();
                            yield break;
                        }
                        RuleSetting2Engine(Constants.FALSE);
                    }
                }
                else
                {
                    ////ASSERT(Constants.FALSE);
                    PLAY_SETTING setInfo = new PLAY_SETTING();
                    GameEngineInterface.DoSS_GetPlayInfo(ref setInfo);
                    if ((setInfo.nBlackPlayer >= MBridge.SS_COM) || (setInfo.nWhitePlayer >= MBridge.SS_COM))
                        Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_CPU_CONT);
                    else
                        Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_2P_CONT);

                    if (bRuleSet)
                    {
                        ////ASSERT(Constants.FALSE);
                        Globals.g_UserInfo.SetGameMode(GAME_MODE.GAME_MODE_CONT);
                        //m_bSwitching = Constants.TRUE;
                        //int nRetSwitch = SwitchWindow(WND_SELOPP);
                        //m_bSwitching = Constants.FALSE;
                        Block_Window_Flag = MBridge.CALLBACK_BLOCK_START;
                        StartCoroutine(SwitchWindow(WND_LIST.WND_SELOPP));
                        while (true)
                        {
                            yield return new WaitForSeconds(0.01f);
                            if (Block_Window_Flag == MBridge.CALLBACK_BLOCK_END)
                                break;
                        }
                        WND_LIST nRetSwitch = nPrevWnd;

                        if (nRetSwitch != WND_LIST.WND_RULESET)//WND_GAME)//새로운 률이 아니면
                        {
                            //delete OnShowWindow();
                            if ((setInfo.nBlackPlayer >= MBridge.SS_COM) || (setInfo.nWhitePlayer >= MBridge.SS_COM))
                                Globals.g_UserInfo.SetGameMode((GAME_MODE)(GAME_MODE.MODE_KIFU_REPLAY | GAME_MODE.GAME_MODE_CPU));
                            else
                                Globals.g_UserInfo.SetGameMode((GAME_MODE)(GAME_MODE.MODE_KIFU_REPLAY | GAME_MODE.GAME_MODE_2P));

                            PlayBGM_ByState();
                            yield break;
                        }

                        RuleSetting2Engine(Constants.FALSE);
                    }
                }

            }

            GameEngineInterface.DoSS_Replay(nCurNum);
            GameEngineInterface.DoSS_InitMoveKifu(MBridge.SS_DEL_KIFU);
            CheckKifu();

            UpdateGameCtrls();

            //if (bRuleSet)
                //delete OnShowWindow();
            StartGame();
        }
        //        //        void ProcRestart_InBoardEdit()
        //        //        {
        //        //            int nTurn = g_pSS_Interface->SS_GetTurn();
        //        //            if (nTurn == SS_NONE)
        //        //            {
        //        //                BOOL bEmptyBoard = g_pSS_Interface->SS_IsEmptyBoard();
        //        //                if (bEmptyBoard)
        //        //                    g_pSS_Interface->SS_SetTurn(Common.SS_BLACK);
        //        //                else
        //        //                {
        //        //                    PLAY_SETTING set;
        //        //                    g_pSS_Interface->SS_GetPlayInfo(set);
        //        //                    set.nGomi = 0;
        //        //                    set.n1stMoveCorner = 0;
        //        //                    g_pSS_Interface->SS_SetPlayInfo(set, Constants.FALSE);

        //        //                    int nResult = DispMessage(IDS_ASKORDER, MB_YESNO);
        //        //                    if (nResult == IDYES)
        //        //                        g_pSS_Interface->SS_SetTurn(Common.SS_BLACK);
        //        //                    else
        //        //                        g_pSS_Interface->SS_SetTurn(Common.SS_WHITE);
        //        //                }
        //        //            }

        //        //            StartGame();
        //        //        }

        //        //        // MBridge.SS_ST_PLAY -> MBridge.SS_ST_EDIT_TERR(editarea=Constants.FALSE, showarea=Constants.TRUE)
        void ProcOnArea()
        {
            //AutoBoardZoomOut();
            mAreaEditMode = AREA_MODE.AREA_NONE;

            EndTimers();

            m_nPreStatus = GameEngineInterface.DoSS_GetStatus();
            m_GameMsg.SetMsgString("地合計算中", Constants.TRUE);
            //UpdateWindow();

            GetArea();
            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_EDIT_TERR);

            //if (IsExGameMode())
            //    m_bEditArea = Constants.FALSE;
            //else
            m_bEditArea = Constants.TRUE;//lus 20130325 for area, m_bEditArea = Constants.FALSE;
            GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);

            //ChangeCursor();//ProcOnAreaEditStart함수에서 호출해줘서 필요없을것 같다.
            //UpdateGameMsg();//ProcOnAreaEditStart함수에서 호출해줘서 필요없을것 같다.
            //SetStatusBar(STB_RESULT);//ProcOnAreaEditStart함수에서 호출해줘서 필요없을것 같다.
            //UpdateWnd_OnStateChange();//ProcOnAreaEditStart함수에서 호출해줘서 필요없을것 같다.

            //GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);//ProcOnAreaEditStart함수에서 호출해줘서 필요없을것 같다.
            //GameEnd_ShowResult();//ProcOnAreaEditStart함수에서 호출해줘서 필요없을것 같다.

            ProcOnAreaEditStart();//lus 20130325 for area
        }
        //        //        // MBridge.SS_ST_EDIT_TERR(editarea=Constants.FALSE, showarea=Constants.TRUE) -> MBridge.SS_ST_PLAY(MBridge.SS_ST_REPLAY)
        void ProcOnAreaExit()
        {
            //removeArea();
            if (m_nPreStatus == MBridge.SS_ST_PLAY)
            {
                InitGameResults();

                /*g_pSS_Interface->*/
                SS_SetStatus(MBridge.SS_ST_PLAY);

                RestartTimers();
                ChangeCursor();
                UpdateGameMsg();
                //SetStatusBar(STB_PLAY);
            }
            else
            {
                //if (IsExGameMode())
                //{
                //    ExGameEndProc();
                //    return;
                //}

                InitGameResults();

                /*g_pSS_Interface->*/
                SS_SetStatus(MBridge.SS_ST_REPLAY);

                ChangeCursor();
                UpdateGameMsg();
                //SetStatusBar(STB_REPLAY);
                PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);
            }
            DrawStone();
            UpdateWnd_OnStateChange();
        }
        //        //        // MBridge.SS_ST_EDIT_TERR(editarea=Constants.FALSE, showarea=Constants.TRUE) -> MBridge.SS_ST_EDIT_TERR(editarea=Constants.TRUE, showarea=Constants.TRUE)
        void ProcOnAreaEditStart()
        {
            //if (IsExGameMode())
            //    m_bEditArea = Constants.FALSE;
            //else
                m_bEditArea = Constants.TRUE;//lus 20130325 for area, m_bEditArea = Constants.FALSE;
            for (int i = 0; i < m_byBackArea.Length; i++)
                m_byBackArea[i] = m_byArea[i];;
            InitGameResults();

            ChangeCursor();
            //UpdateGameMsg();
            //SetStatusBar(STB_AREA);
            UpdateWnd_OnStateChange();
            DrawStone();//csc--게임이 끝나면 마크를 없애고 땅을 그려준다.
            //DrawArea();//csc add
        }
        //        //        // MBridge.SS_ST_EDIT_TERR(editarea=Constants.TRUE, showarea=Constants.TRUE) -> MBridge.SS_ST_EDIT_TERR(editarea=Constants.FALSE, showarea=Constants.TRUE)
        void ProcOnAreaEditEnd(BOOL bOk)
        {
            m_bEditArea = Constants.FALSE;
            //AutoBoardZoomOut();

            if (!bOk)
            {
                for (int i = 0; i < m_byBackArea.Length; i++)
                    m_byArea[i] = m_byBackArea[i];
                //memcpy(m_byArea, m_byBackArea, sizeof(DBOARD));
            }
            GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);

            GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);

            GameEnd_ShowResult();


            //SetStatusBar(STB_RESULT);
            UpdateWnd_OnStateChange();

            ProcOnAreaExit();//lus 20130325 for area
        }

        // Kifu Input Mode Relations.
        IEnumerator ProcOnInputEnd()//menu하고 PlaceManMove에서도 호출한다.
        {
            int nEndReason = 0; // 0:popupMenu->end, 1:pass-pass.
            if (GameEngineInterface.DoSS_GetPassCount() == 2)
                nEndReason = 1; // Two Pass -> end

            //int nRet = AfxMessageBox(IDS_EXIT_KIFU_INPUT, MB_YESNO, IDNO);
            int nRet = 0;// AfxMessageBox(IDS_EXIT_KIFU_INPUT, MB_YESNO, IDNO);
            Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT = MBridge.CALLBACK_BLOCK_START;
            Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT_RETURN = 0;
            MessageControl.OnShowWindow(IDS_EXIT_KIFU_INPUT,
                MESSAGE_TYPE.MSG_TYPE_YN,
                Common.MSG_ID_Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT,
                this);
            while (true)
            {
                yield return new WaitForSeconds(0.01f);
                if (Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT == MBridge.CALLBACK_BLOCK_END)
                {
                    nRet = Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT_RETURN;
                    break;
                }

            }
            ////if (IsAppExit())
            ////    return;
            if (nRet != (int)MESSABE_YN_LIST.IDYES)
            {
                if (nEndReason == 1)
                {
                    //delete last pass move
                        OnRetract(Constants.FALSE);
                }
                yield break;
            }

            //nRet = AfxMessageBox(IDS_ASK_SAVEKIFU, MB_YESNO, 0);
            nRet = 0;
            Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU = MBridge.CALLBACK_BLOCK_START;
            Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU_RETURN = 0;
            MessageControl.OnShowWindow(IDS_ASK_SAVEKIFU,
                MESSAGE_TYPE.MSG_TYPE_YN,
                Common.MSG_ID_Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU,
                this);
            while (true)
            {
                yield return new WaitForSeconds(0.01f);
                if (Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU == MBridge.CALLBACK_BLOCK_END)
                {
                    nRet = Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU_RETURN;
                    break;
                }
            }
            //if (IsAppExit())
            //    return;
            if (nRet == (int)MESSABE_YN_LIST.IDYES)
            {
                StartCoroutine(SaveKifuWnd()); //SaveKifu();
            }

            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_REPLAY);

            ChangeCursor();
            UpdateGameCtrls();//lus 20130322 UpdateGameMsg();
            CIgoYomiage.ME.YomiAgeSoundStop();
            //SetStatusBar(STB_REPLAY);
            UpdateWnd_OnStateChange();
            PlayBGM_ByState();
        }


        // Output : m_byArea - area board information.
        void GetArea(int nMode = 1/*MBridge.GA_MODE_NORMAL*/, BOOL bMustGroupSimulFlag = false)
        {
            //byte[] byBoard = new byte[361];
            //int i, j;

            //GameEngineInterface.DoSS_RegisterTimerProc(AreaWaitProc, this);
            GameEngineInterface.DoSS_GetTerritory(m_byArea, nMode, bMustGroupSimulFlag==true?1:0);
            //GameEngineInterface.DoSS_RegisterTimerProc(GameDrawTimerProc, this);
            GameEngineInterface.DoSS_GetBoard(byBoard);

            //# ifdef _USER_GAME_WIN_
            //            PLAY_SETTING set;
            //            int nColor = SS_NONE;
            //            g_pSS_Interface->SS_GetPlayInfo(&set);
            //            if (set.nBlackPlayer == MBridge.SS_MAN)
            //                nColor = Common.SS_BLACK;
            //            if (set.nWhitePlayer == MBridge.SS_MAN)
            //                nColor = Common.SS_WHITE;

            //            if (g_nUserGameWin != 0)
            //            {
            //                if (g_nUserGameWin == 2)
            //                    set.nGomi = 0;
            //                g_pSS_Interface->SS_SetPlayInfo(&set, Constants.FALSE);

            //                MOVE move;
            //                int nKifuCount = g_pSS_Interface->SS_GetKifuSize();
            //                for (i = 0; i < nKifuCount; i++)
            //                {
            //                    g_pSS_Interface->SS_GetKifuMove(i, &move);
            //                    move.nDeadCount = 0;
            //                    g_pSS_Interface->SS_SetKifuMove(i, &move);
            //                }

            //                for (i = 0; i < m_nBoardSize; i++)
            //                {
            //                    for (j = 0; j < m_nBoardSize; j++)
            //                    {
            //                        m_byArea[i][j] = ((g_nUserGameWin == 1) ? nColor : SS_EMPTY);
            //                    }
            //                }
            //                g_pSS_Interface->SS_SetViewAreaBoard(m_byArea);
            //            }
            //#endif

            for (int i = 0; i < m_nBoardSize; i++)
            {
                for (int j = 0; j < m_nBoardSize; j++)
                {
                    if (m_byArea[i* 19 + j] == 0)
                        continue;
                    if (m_byArea[i* 19 + j] == byBoard[i * 19 + j])
                        m_byArea[i * 19 + j] = 0;
                }
            }
        }






        //        //        ////////////////////////////////////////////////////////////////////////////
        //        //        //
        //        //        //				この製品固有の仕様をための関数
        //        //        //
        //        //        ////////////////////////////////////////////////////////////////////////////
        //        //        // Game Starting graphics ready process.
        //        //        // Show OnShowing animation.
        //        void ShowStartingAnimations()
        //        {
        //            if (Globals.g_playRule.GetFirstPlayer() == 2 && m_nNigiriResult == -1) // ニギリの時ニギリアニメー
        //                NigiriProc();

        //            StartCoroutine(GameStart_Animation());
        //        }
        //        //        // Show Nigiri anim, and get nigiri result in m_nNigiriResult
        void NigiriProc()
        {

            GotoNigiri();
            //            m_GameMsg.SetMsgString("", Constants.FALSE);//m_GameMsg.SetMsgString("奇数先、偶数先の\nどちらかを選んで\nください。", Constants.FALSE);//lus 20130325
            //            m_nNigiriResult = ShowNigiriDlg(&m_t2gGame1, &m_lytGame1);
            NigiriDlg.GetComponent<NigiriDlgManager>().onShowNigiriSelDlg();

            //            if (IsAppExit())
            //                return;
            //            //ASSERT(m_nNigiriResult == 0 || m_nNigiriResult == 1);
            //            Globals.g_playRule.SetBlackPlayer(m_nNigiriResult);

            //            BOARD byBoard;
            //            memcpy(byBoard, g_pSS_Interface->m_byBoard, sizeof(BOARD));
            //            // Inflect Nigiri Result to Engine
            //            RuleSetting2Engine(Constants.TRUE);
            //            // inflect nigiri result to player info
            //            UpdatePlayerInfo_Name();
            //            memcpy(g_pSS_Interface->m_byBoard, byBoard, sizeof(BOARD));

            //            // Update Black Player's Texture.
            //            int nMsgID = MSG_NONE;
            //            if (Globals.IsCpuGame())
            //            {
            //                if (m_nNigiriResult == 0)
            //                    nMsgID = MSG_PLAYER_BLACK;
            //                else
            //                    nMsgID = MSG_CPU_BLACK;
            //            }
            //            else if (Is2PGame())
            //            {
            //                if (m_nNigiriResult == 0)
            //                    nMsgID = MSG_1P_BLACK;
            //                else
            //                    nMsgID = MSG_2P_BLACK;
            //            }
            //            else
            //                //ASSERT(Constants.FALSE);
            //            ShowMessage(nMsgID);

            //            // Inflect Nigiri Result to Engine
            //            RuleSetting2Engine(Constants.TRUE);
        }
        //        // Show New Game Starting Animation.
        IEnumerator GameStart_Animation()
        {
            SoundManager.ME.StopBGM();
            SetMsgText("", Constants.FALSE);


            //CTSAnim anim;
            //anim.Create(this, &m_lytGame1, &m_t2gGame1, "G1_AniS", Constants.FALSE);
            yield return new WaitForSeconds(1.0f);//csc--add

            SoundManager.ME.PlayWinLoseBGM(SND_EFFECT.BGM_GAME_START);

            m_ShowAnimState = ANIM_STATE.ANIM_GAME_START;
            GameStartAnim.SetActive(true);//배경을 내놓은 객체들은 자동 animation된다.
            GameStartAnim.transform.GetChild<Animator>("GameMesBg_1").Play("gameMesStart_01_0");
            yield return new WaitForSeconds(6.0f);//2.6f    2s+34ms
                                                  //anim.Animate();
            GameStartAnim.SetActive(false);
            m_ShowAnimState = ANIM_STATE.ANIM_NONE;

            //while (IsPlayBGM())
            //{
            //    Sleep(100);
            //    UpdateWindow();
            //}
            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_PLAY);
            StartGame_step2();
        }

        // Game Ending Relations.
        void GameEnd_SoundProc()
        {
            GAME_RESULT gameResult = GetWinner_1P2P();
            //ASSERT(gameResult != GAME_RESULT.RESULT_NONE);

            SoundManager.ME.StopBGM();
            if (Globals.IsCpuGame() && gameResult != GAME_RESULT.RESULT_WIN_1P)
            {
                SoundManager.ME.PlayWinLoseBGM(SND_EFFECT.BGM_LOSE);
            }
            else
            {
                SoundManager.ME.PlayWinLoseBGM(SND_EFFECT.BGM_WIN);
            }
        }

        ENDING_TYPES GetGameEndType()
        {
            return m_endType;
        }
        void GameEnd_ShowResult()
        {
            //var japaneseEncoding = System.Text.Encoding.GetEncoding(932);

            ENDING_TYPES endType = GetGameEndType();
            GAME_RESULT gameResult = GetWinner_BW();
            //ASSERT(gameResult != GAME_RESULT.RESULT_NONE);

            string szMsg = "";
            if (endType == ENDING_TYPES.ENDING_TIMEOUT)
            {
                //ASSERT(gameResult != GAME_RESULT.RESULT_DRAW);
                if (gameResult == GAME_RESULT.RESULT_WIN_BLACK)
                    szMsg = "白の時間切れ負け";
                else
                    szMsg = "黒の時間切れ負け";
                m_GameMsg.SetMsgString(szMsg, Constants.FALSE);
            }
            else if (endType == ENDING_TYPES.ENDING_NORMAL)
            {
                byte[] szBScoreText = new byte[30];
                byte[] szWScoreText = new byte[30];
                byte[] szGomiText1 = new byte[30];
                byte[] szGomiText2 = new byte[30];
                byte[] szGomiText3 = new byte[30];
                byte[] szTotalScoreText = new byte[30];

                GameEngineInterface.DoSS_GetGameResultString(szBScoreText, szWScoreText, szGomiText1, szGomiText2, szGomiText3, szTotalScoreText);
                //for (int i = 0; i < 30; i++)
                //{
                //    Debug.Log(szBScoreText[i] + ":"
                //        + szWScoreText[i] + ":"
                //        + szGomiText1[i] + ":"
                //        + szGomiText2[i] + ":"
                //        + szGomiText3[i] + ":"
                //        + szTotalScoreText[i] + ":");
                //}
                m_GameMsg.SetLandMsgString(
                    System.Text.Encoding.UTF8.GetString(szBScoreText),
                    System.Text.Encoding.UTF8.GetString(szWScoreText),
                    System.Text.Encoding.UTF8.GetString(szGomiText1),
                    System.Text.Encoding.UTF8.GetString(szGomiText2),
                    System.Text.Encoding.UTF8.GetString(szGomiText3),
                    System.Text.Encoding.UTF8.GetString(szTotalScoreText));
            }
            else if (endType == ENDING_TYPES.ENDING_TORYO)
            {
                szMsg = "投了";
                m_GameMsg.SetMsgString(szMsg, Constants.FALSE);
            }
            else if (endType == ENDING_TYPES.ENDING_KIFUOVER)
            {
                byte[] szBScoreText = new byte[30];
                byte[] szWScoreText = new byte[30];
                byte[] szGomiText1 = new byte[30];
                byte[] szGomiText2 = new byte[30];
                byte[] szGomiText3 = new byte[30];
                byte[] szTotalScoreText = new byte[30];

                GameEngineInterface.DoSS_GetGameResultString(szBScoreText, szWScoreText, szGomiText1, szGomiText2, szGomiText3, szTotalScoreText);
                // szTotalScoreText = "持碁";
                m_GameMsg.SetLandMsgString(
                    System.Text.Encoding.UTF8.GetString(szBScoreText),
                    System.Text.Encoding.UTF8.GetString(szWScoreText),
                    System.Text.Encoding.UTF8.GetString(szGomiText1),
                    System.Text.Encoding.UTF8.GetString(szGomiText2),
                    System.Text.Encoding.UTF8.GetString(szGomiText3),
                    "持碁");

            }
            else
            {
                //ASSERT(Constants.FALSE);
                szMsg = "";
                m_GameMsg.SetMsgString(szMsg, Constants.FALSE);
            }

        }
        IEnumerator GameEnd_Animation(ENDING_TYPES endType, int nWho)
        {
            yield return new WaitForSeconds(0.01f);
            while(MessageControl.ME.GetComponent<UIPanel>().alpha != 0)//man 패스 다음 콤 이 패스하면 message창이 뜨는데 이게 없어질떄까지 기다린다.
            {
                yield return new WaitForSeconds(0.01f);
            }
            // Sound Proc
            GameEnd_SoundProc();//csc add

            GAME_RESULT gameResult = GetWinner_1P2P();
            //ASSERT(gameResult != GAME_RESULT.RESULT_NONE);

            //char* pszAnimName = NULL;

            //m_lytGame1.GetPicturePane("playerMsV").SetVisible(Constants.FALSE);
            if (gameResult == GAME_RESULT.RESULT_DRAW)          // Game Draw.
            {
                GameDrowAnim.SetActive(true);//배경을 내놓은 객체들은 자동 animation된다.
                GameDrowAnim.transform.GetChild<Animator>("GameMesBg_1").Play("gameMesDrow_01_0");
                yield return new WaitForSeconds(8.0f);//8s//1s+10ms = 1.2f
                GameDrowAnim.SetActive(false);
                //pszAnimName = "G1_AniD";
            }
            else
            {
                if (Globals.IsCpuGame())
                {
                    if (gameResult == GAME_RESULT.RESULT_WIN_1P)    // player won
                    {
                        GameWinAnim.SetActive(true);//배경을 내놓은 객체들은 자동 animation된다.
                        GameWinAnim.transform.GetChild<Animator>("GameMesBg_1").Play("gameMesWin_01_0");
                        GameWinAnim.transform.GetChild<Transform>("GameMesBg_2").gameObject.SetActive(false);
                        GameWinAnim.transform.GetChild<Transform>("GameMestxt").gameObject.SetActive(false);
                        yield return new WaitForSeconds(5.0f);//5s//1s+10ms
                        GameWinAnim.SetActive(false);
                        //pszAnimName = "G1_AniV";
                        //TrophyProc();
                    }
                    else                                // player lose
                    {
                        GameLoseAnim.SetActive(true);//배경을 내놓은 객체들은 자동 animation된다.
                        GameLoseAnim.transform.GetChild<Animator>("GameMesBg_1").Play("gameMesLose_01_0");
                        GameLoseAnim.transform.GetChild<Transform>("GameMesBg_2").gameObject.SetActive(false);
                        GameLoseAnim.transform.GetChild<Transform>("GameMestxt").gameObject.SetActive(false);
                        yield return new WaitForSeconds(8.0f);//8s//1s+10ms = 1.2f
                        GameLoseAnim.SetActive(false);
                        //pszAnimName = "G1_AniL";
                    }
                }
                else if (Globals.Is2PGame())
                {
                    //m_lytGame1.GetPicturePane("playerMsV").SetVisible(Constants.TRUE);
                    if (gameResult == GAME_RESULT.RESULT_WIN_1P)    // player1 won
                    {
                        GameWinAnim.SetActive(true);//배경을 내놓은 객체들은 자동 animation된다.
                        GameWinAnim.transform.GetChild<Animator>("GameMesBg_1").Play("gameMesWin_01_0");
                        GameWinAnim.transform.GetChild<Transform>("GameMesBg_2").gameObject.SetActive(true);
                        GameWinAnim.transform.GetChild<Transform>("GameMestxt").gameObject.SetActive(true);
                        GameWinAnim.transform.GetChild<Transform>("GameMestxt/GameMestxt_1").gameObject.SetActive(true);
                        GameWinAnim.transform.GetChild<Transform>("GameMestxt/GameMestxt_2").gameObject.SetActive(false);
                        yield return new WaitForSeconds(5.0f);//5s//1s+10ms
                        GameWinAnim.SetActive(false);
                        //m_lytGame1.GetPicturePane("playerMsV").SetTexture(&m_t2gGame1, "GK_msPlayer1.gxt");
                        //pszAnimName = "G1_AniV";
                    }
                    else                                // player2 won
                    {
                        GameWinAnim.SetActive(true);//배경을 내놓은 객체들은 자동 animation된다.
                        GameWinAnim.transform.GetChild<Animator>("GameMesBg_1").Play("gameMesWin_01_0");
                        GameWinAnim.transform.GetChild<Transform>("GameMesBg_2").gameObject.SetActive(true);
                        GameWinAnim.transform.GetChild<Transform>("GameMestxt").gameObject.SetActive(true);
                        GameWinAnim.transform.GetChild<Transform>("GameMestxt/GameMestxt_1").gameObject.SetActive(false);
                        GameWinAnim.transform.GetChild<Transform>("GameMestxt/GameMestxt_2").gameObject.SetActive(true);
                        yield return new WaitForSeconds(5.0f);//5s//1s+10ms
                        GameWinAnim.SetActive(false);

                        //m_lytGame1.GetPicturePane("playerMsV").SetTexture(&m_t2gGame1, "GK_msPlayer2.gxt");
                        //pszAnimName = "G1_AniV";
                    }
                }
            }
            //if (pszAnimName == NULL)
            //{     
            //    //ASSERT(Constants.FALSE);
            //}
            //else
            //{
            //    m_ShowAnimState = ANIM_GAME_END;

            //    CTSAnim anim;
            //    anim.Create(this, &m_lytGame1, &m_t2gGame1, pszAnimName, Constants.FALSE);
            //    anim.Animate();
            //    m_ShowAnimState = ANIM_NONE;
            //}
            ProcGameOver_step2(endType, nWho);
        }

        //        // ゲーム中に再生させるアニメー
        void StartPlayingAnims()
        {

        }
        void StopPlayingAnims()
        {

        }



        // state independent Game Window global functions
        void UpdateWnd_OnStateChange()
        {
            UpdateGameCtrls();
        }
        // MessageBox showing animation and wait for user response.
        void ShowMessage(int nMsgID)
        {

        }
        //        //        void WaitUserConfirm(char* pszLoopAnimName)
        //        //        {

        //        //        }


        //        //        /////////////////////////////////////////
        //        //        // MBridge.SS_ST_PLAY state private functions.
        //        //        /////////////////////////////////////////
        void PutStoneEffect(MOVE move)
        {
            if (move.x == -1 || move.y == -1)   // PASS
                return;
            if (move.x < 0 || move.x >= m_nBoardSize ||
                move.y < 0 || move.y >= m_nBoardSize)
            {
                //ASSERT(Constants.FALSE);
                return;
            }

            //char* pszEffName;
            //char* pszPaneName;
            //switch (m_nBoardSize)
            //{
            //    case SIZE9:
            //        pszPaneName = "effStone9";
            //        pszEffName = "G0_effStone9";
            //        break;

            //    case SIZE13:
            //        pszEffName = "G0_effStone13";
            //        pszPaneName = "effStone13";
            //        break;

            //    case SIZE19:
            //        pszEffName = "G0_effStone19";
            //        pszPaneName = "effStone19";
            //        break;

            //    default:
            //        //ASSERT(Constants.FALSE);
            //}

            //float fPosX = m_fPaneX[move.x];
            //float fPosY = m_fPaneY[move.y];
            //// move pane
            //CPoint pos(fPosX, fPosY);
            //m_lytGame0.GetPane(pszPaneName).SetCenterPoint(pos);

            //m_ShowAnimState = ANIM_PUT_STONE;

            //CTSAnim anim;
            //anim.Create(this, &m_lytGame0, &m_t2gGame0, pszEffName, Constants.FALSE);
            //anim.Animate();

            //m_ShowAnimState = ANIM_NONE;
        }

        void StopTurnAnim()
        {
            //m_animTurnPlayer1.Stop();
            //m_animTurnPlayer2.Stop();
        }

        void ChangeTurn_Proc(BOOL bStartGame = false)//대면부에 나오는 순번이 바뀔떄 대면표시갱신. 실례로 사람이 수를 쓰고 다음 콤퓨터차례가 되였을때 그에 따르는 대변부갱신
        {
            ////(void)bStartGame;

            GAME_MODE gameMode = Globals.g_UserInfo.GetGameMode();

            ChangeCursor();
            UpdateGameMsg();
            UpdateGuideBar_OnPlay();


            // Timer restarting proc.
            if (gameMode != GAME_MODE.MODE_KIFU_INPUT)
            {
                if(Coroutine_GameTimerProc_TE_GAME != null)
                    StopCoroutine(Coroutine_GameTimerProc_TE_GAME); //KillTimer(TE_GAME);
                m_Time = 0;
                StartGameTimer();
            }


            StopTurnAnim();
            //if (!IsPairGame())
            //{
                //< lus pair game
                UpdatePlayerInfo_Name();
                //>
                UpdatePlayerInfo_Time();

                // Change Turn animation.
                BYTE byColor =(BYTE)GameEngineInterface.DoSS_GetTurn();
                if (byColor == Common.SS_BLACK)        // current player is 1P
                {
                    //m_animTurnPlayer1.Start();
                    //Animation(&m_t2gGame0, &m_lytGame0, "G0_playerInfo2_n");
                }
                else if (byColor == Common.SS_WHITE)   // current player is 2P
                {
                    //m_animTurnPlayer2.Start();
                    //Animation(&m_t2gGame0, &m_lytGame0, "G0_playerInfo1_n");
                }
                else
                {
                    //ASSERT(Constants.FALSE);
                }
            //}
            //else
            //{
            //    // Change Turn animation.
            //    BYTE byColor = g_pSS_Interface->SS_GetTurn();
            //    if (byColor == Common.SS_BLACK)        // current player is 1P
            //    {
            //        m_animTurnPlayer1.Start();
            //        Animation(&m_t2gGame0, &m_lytGame0, "G0_playerInfo2_n");
            //    }
            //    else if (byColor == Common.SS_WHITE)   // current player is 2P
            //    {
            //        m_animTurnPlayer2.Start();
            //        Animation(&m_t2gGame0, &m_lytGame0, "G0_playerInfo1_n");
            //    }
            //    else
            //    {
            //        //ASSERT(Constants.FALSE);
            //    }

            //    PLAY_SETTING setInfo;
            //    g_pSS_Interface->SS_GetPlayInfo(&setInfo);
            //    //ASSERT(Globals.IsCpuGame());
            //    int nPairTurn = g_pSS_Interface->SS_GetPairTurn();

            //    if (setInfo.nBlackPlayer == MBridge.SS_MAN)
            //    {
            //        if (IsOrderComputer() && !bStartGame)
            //        {

            //            Animation(&m_t2gGame0, &m_lytGame0, "G0_changeInfo1_1");
            //            UpdatePlayerInfo();
            //            UpdatePlayerInfo_Time();
            //            Animation(&m_t2gGame0, &m_lytGame0, "G0_changeInfo1_2");
            //        }
            //        else
            //        {
            //            UpdatePlayerInfo();
            //            UpdatePlayerInfo_Time();
            //        }
            //    }
            //    else
            //    {
            //        if (IsOrderComputer() && !bStartGame)
            //        {
            //            Animation(&m_t2gGame0, &m_lytGame0, "G0_changeInfo2_1");
            //            UpdatePlayerInfo();
            //            UpdatePlayerInfo_Time();
            //            Animation(&m_t2gGame0, &m_lytGame0, "G0_changeInfo2_2");
            //        }
            //        else
            //        {
            //            UpdatePlayerInfo();
            //            UpdatePlayerInfo_Time();
            //        }
            //    }
            //}
        }

            //        //        /////////////////////////////////////////
            //        //        // MBridge.SS_ST_REPLAY state private functions.
            //        //        /////////////////////////////////////////


            //        //        int GetBoardIndex()
            //        //        {
            //        //            switch (m_nBoardSize)
            //        //            {
            //        //                case SIZE9:
            //        //                    return 0;
            //        //                case SIZE13:
            //        //                    return 1;
            //        //                case SIZE19:
            //        //                default:
            //        //                    return 2;
            //        //            }
            //        //        }

            //        //        void Animation(CTIGroup* pT2g, CTSLayout* pLyt, char* pszAni)
            //        //        {
            //        //            CTSAnim ani;
            //        //            ani.Create(this, pLyt, pT2g, pszAni);
            //        //            ani.Animate();
            //        //        }
        void SetStBarAnim(BOOL bActive)
        {
            //(void)bActive;
        }

        void UpdateWindow()// OnPaint()//항시적인 그리기 함수
        {
            int nStatus = GameEngineInterface.DoSS_GetStatus();

            //g_commonBG.DrawGameBG(m_nBGIndex);

            //DrawBoard();//판대기 그리기

            ////포석정석 글기기
            //if (
            //    (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT) &&
            //    (nStatus != MBridge.SS_ST_EDIT) &&
            //    (Globals.g_OptionInfo.IsShowJoseki() == Constants.TRUE) &&
            //    (Globals.g_OptionInfo.GetStoneView() != STONE_VIEW.BLINDE_VIEW)
            //    )
            //{
            //    if (nStatus == MBridge.SS_ST_PLAY)
            //        DrawPJMark();
            //}

            //DrawPutStoneAnim();//돌 났을떄 animation
            DrawStone();//돌들 그리기
            UpdateGameBtnStatus();//csc--물리기한다음 단추상태검사.

            //<製品履歴書PS3銀星囲碁2_評価 No.332
            if (nStatus == MBridge.SS_ST_PLAY)//player1과 2에 
            {
                //m_lytGame0.GetPane("cursorP1").Draw();
                //m_lytGame0.GetPane("cursorP2").Draw();
            }
            //>



            //// Draw stone mark(last mark or stone number)
            //if ((nStatus != MBridge.SS_ST_EDIT_TERR) && (nStatus != MBridge.SS_ST_EDIT) && (nStatus != MBridge.SS_ST_NIGIRI))
            //{

            //    if (Globals.g_OptionInfo.GetStoneMark() == 0)   // show stone numbers.
            //        DrawStoneNumber();
            //}

            //if (nStatus == MBridge.SS_ST_REPLAY)
            //{

            //}

            //if ((nStatus == MBridge.SS_ST_EDIT_TERR) || (IsAbleShowArea()) ||
            //    ((nStatus == MBridge.SS_ST_GAMEOVER) && (m_bShowArea)))
            //{
            //    if ((!m_bReadState) && (nStatus != MBridge.SS_ST_REPLAY) && (nStatus != MBridge.SS_ST_AUTOPLAY) && (nStatus != MBridge.SS_ST_NONE))
            //        DrawArea();//땅그리기
            //}

            //// Draw stone mark(last mark or stone number)
            //if ((nStatus != MBridge.SS_ST_EDIT_TERR) && (nStatus != MBridge.SS_ST_EDIT) && (nStatus != MBridge.SS_ST_NIGIRI))
            //{
            //    if (Globals.g_OptionInfo.GetStoneMark() == 1)       // last mark
            //        DrawLastMark();//마지막수 표시
            //}

            //DrawHintStone();//힌트표시
            //DrawCandiStone();//후보돌표시
            //DrawCursor();//돌cursor
            //DrawTitle();
            //m_GameTitle.Draw();
            //m_BPInfo.Draw();
            //m_WPInfo.Draw();
            //m_GameInfo.Draw();
            //m_GameMsg.Draw();
            //m_GameKifu.Draw();

            //DrawGuideButtons();

            //DrawAnimStatePanes();
        }

        void UpdateMark()
        {
        }

        //        void DrawMark()
        //        {
        //            // TODO : draw Over stone marks like {"▲", "■", "ア","イ", "A", "B", "X"};
        //        }

        void DrawCursor()
        {
            removeAllCursorObj();//csc add

            if (m_bHideCursor)
                return;

            int nStatus = GameEngineInterface.DoSS_GetStatus();
            if (nStatus == MBridge.SS_ST_NIGIRI)
                return;

            if ((nStatus != MBridge.SS_ST_PLAY) && (nStatus != MBridge.SS_ST_EDIT_TERR) && (nStatus != MBridge.SS_ST_EDIT))
            {
                if ((nStatus != MBridge.SS_ST_REPLAY) || !m_bKifuEdit)
                    return;
            }
            if ((nStatus == MBridge.SS_ST_EDIT_TERR) && (!m_bEditArea))
                return;
            if (nStatus == MBridge.SS_ST_PLAY)
            {
                if (IsOrderComputer())
                {
                    if (m_bShowHint)
                        return;
                    //if (m_nOtherSelecting != 3)
                    //    return;
                    return;//csc add
                }
                //< lus pair game
                else
                {
                    //if (m_bPairThink)
                    //    return;
                    //if (IsPairGame())
                    //{
                    //    int nPairTurn = g_pSS_Interface->SS_GetPairTurn();
                    //    if (nPairTurn == Common.SS_PAIR_PARTNER)
                    //        return;
                    //}
                }
                
                //>
            }
            if (GameEngineInterface.DoSS_IsThinking() == 1)
                return;
            if ((m_nCursorID < 0) || (m_nCursorID > 2))
                return;

            //if (nStatus == MBridge.SS_ST_EDIT_TERR && mAreaEditMode == AREA_MODE.AREA_NONE)//땅평가 첫 시기에
            //    return;
            

            //float fPosX = m_fPaneX[m_ptCursor.x];
            //float fPosY = m_fPaneY[m_ptCursor.y];
            //CPoint pos(fPosX, fPosY);
            //m_paneCursor.SetCenterPoint(pos);
            //m_paneCursor.Draw();

            
            for (int y = 0; y < m_nBoardSize; y++)
            {
                for (int x = 0; x < m_nBoardSize; x++)
                {
                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                        .GetChild(y).GetChild(x).gameObject;

                    if(y == m_ptCursor.y && x == m_ptCursor.x)
                    {
                        //Debug.Log("add:      " + x + ":" + y + ":");
                        addCursorObjInStone(stone, m_nBoardSize);
                        return;
                    }
                    
                }
            }
        }
        bool isCurrentCursorEnable()
        {
            for (int x = 0; x < m_nBoardSize; x++)
            {
                for (int y = 0; y < m_nBoardSize; y++)
                {
                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                       .GetChild(y).GetChild(x).gameObject;
                    Transform obj = findCursorObjInStone(stone, m_nBoardSize);
                    if (obj != null)
                    {
                        if(obj.gameObject.activeSelf == true)
                            return true;
                    }
                }
            }
            return false;
        }
        void removeAllCursorObj()
        {
            for (int x = 0; x < m_nBoardSize; x++)
            {
                for (int y = 0; y < m_nBoardSize; y++)
                {
                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                       .GetChild(y).GetChild(x).gameObject;
                    Transform obj = findCursorObjInStone(stone, m_nBoardSize);
                    if (obj != null)
                    {
                        //Debug.Log("remove:      " + x + ":" + y + ":" + obj.gameObject);
                        DestroyImmediate(obj.gameObject);
                        //Destroy(obj.gameObject);
                        return;
                    }
                }
            }
        }
        Transform findCursorObjInStone(GameObject stone, int BoardSize)
        {
            Transform obj = null;
            if (BoardSize == 9)
                obj = stone.transform.Find("CursorObj9(Clone)"); 
            else if (BoardSize == 13)
                obj = stone.transform.Find("CursorObj13(Clone)");
            else if (BoardSize == 19)
                obj = stone.transform.Find("CursorObj19(Clone)");
            return obj;
        }
        GameObject addCursorObjInStone(GameObject stone, int BoardSize)
        {

            GameObject areaObj = null;
            if (BoardSize == 9)
            {
                areaObj = NGUITools.AddChild(stone, stoneCursor9);
                areaObj.transform.localPosition = stoneCursor9.transform.localPosition;
                if(m_nCursorID == IMG_CUR_BHUMAN)
                    areaObj.transform.GetChild(0).gameObject.GetComponent<UITexture>().mainTexture = BoardObjTextures[6];// "G1_CursorB09";
                else
                    areaObj.transform.GetChild(0).gameObject.GetComponent<UITexture>().mainTexture = BoardObjTextures[9];// "G1_CursorW09";
            }
            else if (BoardSize == 13)
            {
                areaObj = NGUITools.AddChild(stone, stoneCursor13);
                areaObj.transform.localPosition = stoneCursor13.transform.localPosition;
                if (m_nCursorID == IMG_CUR_BHUMAN)
                    areaObj.transform.GetChild(0).gameObject.GetComponent<UITexture>().mainTexture = BoardObjTextures[7];// "G1_CursorB13";
                else
                    areaObj.transform.GetChild(0).gameObject.GetComponent<UITexture>().mainTexture = BoardObjTextures[10];// "G1_CursorW13";
            }
            else if (BoardSize == 19)
            {
                areaObj = NGUITools.AddChild(stone, stoneCursor19);
                areaObj.transform.localPosition = stoneCursor19.transform.localPosition;
                if (m_nCursorID == IMG_CUR_BHUMAN)
                    areaObj.transform.GetChild(0).gameObject.GetComponent<UITexture>().mainTexture = BoardObjTextures[8];// "G1_CursorB19";
                else
                    areaObj.transform.GetChild(0).gameObject.GetComponent<UITexture>().mainTexture = BoardObjTextures[11];// "G1_CursorW19";
            }
            return areaObj;
        }
        //        void DrawBoard()
        //        {
        //            //m_lytGame0.GetPane("Board_s").Draw();
        //            //switch (m_nBoardSize)
        //            //{
        //            //    case Common.SIZE9:
        //            //        m_lytGame0.GetPane("Boardside9").Draw();
        //            //        m_lytGame0.GetPane("Board9").Draw();
        //            //        break;

        //            //    case Common.SIZE13:
        //            //        m_lytGame0.GetPane("Boardside13").Draw();
        //            //        m_lytGame0.GetPane("Board13").Draw();
        //            //        break;

        //            //    case Common.SIZE19:
        //            //        m_lytGame0.GetPane("Boardside19").Draw();
        //            //        m_lytGame0.GetPane("Board19").Draw();
        //            //        break;

        //            //    default:
        //            //        //ASSERT(Constants.FALSE);
        //            //}
        //        }

        void DrawStone()
        {
           
            //int y;
            //int nBoardIndex = 0;
            //int nStoneIndex = 0;
            //BYTE[] byBoard = new BYTE[361];
            int nBoardSize = m_nBoardSize;

            int nStatus = GameEngineInterface.DoSS_GetStatus();
            //if (m_bReadState)
            //    GameEngineInterface.DoSS_GetBoard(byBoard);// m_pRule->GetBoard(byBoard);
            //else if (nStatus == MBridge.SS_ST_EDIT)
            //    m_pEditEngine->GetBoard(byBoard);
            //else
                GameEngineInterface.DoSS_GetBoard(byBoard);

            //if (nBoardSize == Common.SIZE13) nBoardIndex = 1;
            //else if (nBoardSize == Common.SIZE9) nBoardIndex = 2;
            //else if (nBoardSize == Common.SIZE6) nBoardIndex = 3;
            //nStoneIndex = 2 - nBoardIndex;

            //STONE_VIEW nViewMode = Globals.g_OptionInfo.GetStoneView();
            //if (nStatus == MBridge.SS_ST_NIGIRI)
            //    nViewMode = STONE_VIEW.NORMAL_VIEW;

            //if (m_bPreviewState) // is now preview state.
            //    nViewMode = STONE_VIEW.NORMAL_VIEW;

            //for (int y = 0; y < nBoardSize; y++)
            //{
            //    for (int x = 0; x < nBoardSize; x++)
            //    {
            //        switch (nViewMode)
            //        {
            //            case STONE_VIEW.NORMAL_VIEW:
            //                if (byBoard[y* 19 + x] != Common.SS_BLACK)
            //                    continue;
            //                break;
            //            case STONE_VIEW.BLACK_VIEW:
            //                if (byBoard[y * 19 + x] == 0)
            //                    continue;
            //                break;
            //            case STONE_VIEW.WHITE_VIEW:
            //                continue;
            //            case STONE_VIEW.BLINDE_VIEW:
            //                {
            //                    if (byBoard[y * 19 + x] != Common.SS_BLACK)
            //                        continue;
            //                    int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();

            //                    MOVE move = new MOVE();
            //                    GameEngineInterface.DoSS_GetKifuMove(nCurNum, ref move);
            //                    int xLast = move.x;
            //                    int yLast = move.y;
            //                    if ((xLast >= nBoardSize) || (yLast >= nBoardSize) ||
            //                        (xLast < 0) || (yLast < 0))
            //                    {
            //                        continue;
            //                    }
            //                    if ((x != xLast) || (y != yLast))
            //                    {
            //                        continue;
            //                    }
            //                }
            //                break;
            //        }
            //        DrawOneStone(x, y, (BYTE)Common.SS_BLACK);
            //    }
            //}
            //for (int y = 0; y < nBoardSize; y++)
            //{
            //    for (int x = 0; x < nBoardSize; x++)
            //    {
            //        switch (nViewMode)
            //        {
            //            case STONE_VIEW.NORMAL_VIEW:
            //                if (byBoard[y * 19 + x] != Common.SS_WHITE)
            //                    continue;
            //                break;
            //            case STONE_VIEW.WHITE_VIEW:
            //                if (byBoard[y * 19 + x] == 0)
            //                    continue;
            //                break;
            //            case STONE_VIEW.BLACK_VIEW:
            //                continue;
            //            case STONE_VIEW.BLINDE_VIEW:
            //                if (byBoard[y * 19 + x] != Common.SS_WHITE)
            //                    continue;
            //                int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();

            //                MOVE move = new MOVE();
            //                GameEngineInterface.DoSS_GetKifuMove(nCurNum, ref move);
            //                int xLast = move.x;
            //                int yLast = move.y;
            //                if ((xLast >= nBoardSize) || (yLast >= nBoardSize) ||
            //                    (xLast < 0) || (yLast < 0))
            //                {
            //                    continue;
            //                }
            //                if ((x != xLast) || (y != yLast))
            //                {
            //                    continue;
            //                }
            //                break;
            //        }
            //        //Don't erase!!!


            //        DrawOneStone(x, y, (BYTE)Common.SS_WHITE);
            //    }
            //}

            // Draw Board Stone
            for (int y = 0; y < m_nBoardSize; y++)
            {
                for (int x = 0; x < m_nBoardSize; x++)
                {
                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                        .GetChild(y).GetChild(x).GetChild<Transform>("stone").gameObject;
                    int nTurn = byBoard[y * 19 + x];
                    if (nTurn == Common.SS_EMPTY)
                    {
                        stone.SetActive(false);
                        continue;
                    }
                    else
                    {
                        stone.SetActive(true);
                        setStoneImage(stone, nTurn, m_nBoardSize);
                    }
                }
            }

            DrawPJMark();

            DrawLastMark();//마지막수 표시
            DrawStoneNumber();
            DrawArea();
        }

        void DrawOneStone(int x, int y, BYTE byColor)
        {
            //if (byColor == Common.SS_BLACK)
            //    m_picBStone.Draw(m_fStoneX[x], m_fStoneY[y]);
            //else if (byColor == Common.SS_WHITE)
            //    m_picWStone.Draw(m_fStoneX[x], m_fStoneY[y]);
        }
        void DrawOneHintStone(int x, int y, BYTE byColor)
        {
            //if (byColor == Common.SS_BLACK)
            //    m_picBHintStone.Draw(m_fStoneX[x], m_fStoneY[y]);
            //else if (byColor == Common.SS_WHITE)
            //    m_picWHintStone.Draw(m_fStoneX[x], m_fStoneY[y]);
        }

        void TouchPutStone()
        {
            if (m_nBtnStatus == GAME_BTN_STATUS.BTN_STU_GAME_PLAY)
            {
                OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_PUTSTONE);
            }
            else if (m_nBtnStatus == GAME_BTN_STATUS.BTN_STU_KIFU_INPUT)
            {
                OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_PUTSTONE);
            }
        }

        //        //        void AnimateZoom(BOOL bZoomIn)
        //        //        {
        //        //            if (bZoomIn)
        //        //                m_animZoomIn.Start();
        //        //            else
        //        //                m_animZoomOut.Start();
        //        //        }

        //        //        BOOL IsTouchable()
        //        //        {
        //        //            if (IsKeyLock())
        //        //                return Constants.FALSE;

        //        //            if (g_pSS_Interface->SS_IsThinking())
        //        //                return Constants.FALSE;

        //        //            return Constants.TRUE;
        //        //        }

        //        //        void OnTouchDown( const CPoint & touch )
        //        //        {
        //        //            if (!IsTouchable())
        //        //                return;

        //        //            CGameTouchWnd::OnTouchDown(touch);
        //        //        }

        //        //    void OnTouchMove( const CPoint & touch )
        //        //    {
        //        //        if (!IsTouchable())
        //        //            return;

        //        //        CGameTouchWnd::OnTouchMove(touch);
        //        //    }
        //        //    void OnTouchUp( const CPoint & touch )
        //        //    {
        //        //        if (!IsTouchable())
        //        //            return;
        //        //        CGameTouchWnd::OnTouchUp(touch);
        //        //    }

        //        //    void OnGesturePinch(int nCenterPosX, int nCenterPosY, float fScale)
        //        //    {
        //        //        if (!IsTouchable())
        //        //            return;
        //        //        CGameTouchWnd::OnGesturePinch(nCenterPosX, nCenterPosY, fScale);
        //        //    }


        //        //    void OnKeyPress(DWORD dwKey)
        //        //    {
        //        //        OnKeyDown(dwKey);

        //        //    }
        
        
        //----BTN_STU_GAME_PLAY
        IEnumerator Call_OnCommand(WORD id, float delay, bool actionFirst = true)
        {
            if(actionFirst == true)
            {
                UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                yield return new WaitForSeconds(delay);
                UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();

                OnCommand(id);
            }
            else
            {
                OnCommand(id);

                UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                yield return new WaitForSeconds(delay);
                UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();


                //특별처리  : 물리기 단추 눌렀을떄 소리가 동시에 나오게 하기 위하여 그리고 다 물린다음 disable시키기 위하여
                if (id == (WORD)GAME_BTN_LIST.ID_BTN_GP_RETRACT ||
                    id == (WORD)GAME_BTN_LIST.ID_BTN_KI_RETRACT)
                {
                    int nCurPos = GameEngineInterface.DoSS_GetCurrentNum();
                    if (nCurPos <= 0)
                    {
                        //SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_RETRACT].GetComponent<UIButton>().enabled = false;
                        SideBtns[(int)GAME_BTN_LIST.ID_BTN_GP_RETRACT].GetComponent<Animator>().Play("MenuBtn_01_3");
                    }
                }
            }

            //yield return new WaitForSeconds(5.0f);
            //Debug.Log("hint_cnt: " + hint_cnt);
            //hint_cnt++;
            //StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_HINT, 0.4f));
        }
        int hint_cnt = 0;
        public void onClick_ID_BTN_GP_MENU(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_MENU, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GP_PUTSTONE(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_PUTSTONE, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GP_RETRACT(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_RETRACT, 0.4f, false));
            //OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_RETRACT);
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GP_PASS(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_PASS, 0.4f));
            //OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_PASS);
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GP_AREA(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_AREA, 0.4f));
            //OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_AREA);
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GP_HINT(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_HINT, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        //-----BTN_STU_GAME_AREA
        public void onClick_ID_BTN_GA_NEXT(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_NEXT, 0.4f));
            //OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_NEXT);
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GA_DEL(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_DEL, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GA_WHITE(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_WHITE, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GA_BLACK(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_BLACK, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }

        //-----BTN_STU_GAME_END
        public void onClick_ID_BTN_GE_SELECT(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GE_SELECT, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GE_DEL(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GE_DEL, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GE_WHITE(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GE_WHITE, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_GE_BLACK(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GE_BLACK, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        //-----BTN_STU_KIFU_PLAY
        public void onClick_ID_BTN_KP_MENU(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_MENU, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KP_STOP(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_STOP, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KP_PLAY(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_PLAY, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KP_END(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_END, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KP_PREV(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_PREV, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KP_NEXT(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_NEXT, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KP_BEGIN(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_BEGIN, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        //-----BTN_STU_KIFU_INPUT
        public void onClick_ID_BTN_KI_MENU(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_MENU, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KI_PUTSTONE(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_PUTSTONE, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KI_RETRACT(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_RETRACT, 0.4f, false));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KI_PASS(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_PASS, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KI_AREA(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_AREA, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        //-----BTN_STU_KIFU_CONFIRM
        public void onClick_ID_BTN_KC_DECISION(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KC_DECISION, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        public void onClick_ID_BTN_KC_CANCEL(GameObject button)
        {
            StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KC_CANCEL, 0.4f));
            button.GetComponent<Animator>().Play("MenuBtn_01_2G");
        }
        void OnCommand(WORD nCmd)//단추들을 눌렀을떄 물기기 , 앞으로
        {
            if (GameEngineInterface.DoSS_IsThinking() == 1)
                return;

            switch (m_nBtnStatus)//게임상태
            {
                case GAME_BTN_STATUS.BTN_STU_GAME_PLAY://게임놀떄
                    {
                        OnCommand_NormalGame(nCmd);
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_KIFU_CONFIRM://게임 메뉴로부터 대국재개로 들어왔을떄 메뉴
                    {
                        StartCoroutine(OnCommand_KifuConfirm(nCmd));
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_KIFU_PLAY://게임 승패결정후 땅평가한후 기보열람
                    {
                        OnCommand_KifuPlay(nCmd);
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_KIFU_INPUT:
                    {
                        OnCommand_KifuInput(nCmd);
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_GAME_AREA://게임도중 땅평가할떄
                    {
                        OnCommand_GameArea(nCmd);
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_GAME_END://게임 승패결정후 땅평가할떄
                    {
                        OnCommand_GameEnd(nCmd);
                        break;
                    }
                //case GAME_BTN_STATUS.BTN_STU_EXGAME_END:
                //    {
                //        //OnCommand_ExGameEnd(nCmd);
                //        break;
                //    }
            }
        }

        void OnTimer(int nTimerID)
        {
            int nStatus = GameEngineInterface.DoSS_GetStatus();
            int nCurNum;
            switch (nTimerID)
            {
                //case TE_REAL_STONE_VIEW:
                //    {
                //        m_bRealStone = (!m_bRealStone);
                //        return;
                //    }
                //    break;
                case 0://TE_GAME:
                    {
                        //< psvita「銀星囲碁」_質疑応答 No.201 
                        int nConfirm = GameEngineInterface.DoSS_IsInConfirm();
                        if (nConfirm > 0)
                            return;
                        //>
                        if (Globals.g_KeyEnable || Block_Window_Flag == MBridge.CALLBACK_BLOCK_START || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())//메뉴가 떠있을떄
                            return;
                        //g_dwPlayTime++;//필요가 없음
                        m_Time++;
                        //m_bRealStone = (!m_bRealStone);//필요가 없음
                        UpdatePlayerInfo_Time();
                        return;
                    }
                case 1://TE_HINT: TE_AUTOPLAY:
                    {
                        if ((nStatus == MBridge.SS_ST_REPLAY) || (nStatus == MBridge.SS_ST_AUTOPLAY))
                        {

                            //	case TE_AUTOPLAY:
                            if (nStatus == MBridge.SS_ST_REPLAY)
                            {
                                EndPlayTimer();
                                break;
                            }
                            if (nStatus == MBridge.SS_ST_AUTOPLAY)
                            {
                                if (Coroutine_GameTimerProc_TE_AUTOPLAY != null)
                                    StopCoroutine(Coroutine_GameTimerProc_TE_AUTOPLAY);
                            }

                            nCurNum = GameEngineInterface.DoSS_GetCurrentNum();

                            if (nCurNum < GetAllStoneNum())
                                OnStepforward();
                            if (nCurNum == GetAllStoneNum())
                                OnAutoplaystop();
                            if (GameEngineInterface.DoSS_GetStatus() == MBridge.SS_ST_AUTOPLAY)
                            {
                                StartPlayTimer();
                            }
                            

                        }
                        else
                        {
                            m_nHintCount++;
                            DrawHintStone();
                            if (m_nHintCount / 2 > MAX_HINT_COUNT)
                                StopHint();
                        }
                        break;
                    }
                    //case TE_OTHER_SELECT:
                    //    {
                    //        if (m_nOtherSelecting != 3)
                    //            return;
                    //        m_nHintCount++;

                    //        break;
                    //    }
            }
        }

        void ChangeCursor()
        {
            PLAY_SETTING set = new PLAY_SETTING();
            GameEngineInterface.DoSS_GetPlayInfo(ref set);

            int nStatus = GameEngineInterface.DoSS_GetStatus();
            int nTurn = GameEngineInterface.DoSS_GetTurn();

            //if (m_bReadState)
            //{
            //    nTurn = m_pRule->GetTurn();
            //    ChangeCursorTo((nTurn == Common.SS_BLACK) ? IMG_CUR_BHUMAN : IMG_CUR_WHUMAN);
            //    return;
            //}
            //if (m_bKifuEdit)
            //{
            //    ChangeCursorTo(IMG_CUR_KEDIT);
            //    return;
            //}
            if (nStatus == MBridge.SS_ST_PLAY)
            {
                //if (m_nOtherSelecting == 3)
                //{
                //    if (nTurn == Common.SS_BLACK)
                //        ChangeCursorTo(IMG_CUR_BHUMAN);
                //    else
                //        ChangeCursorTo(IMG_CUR_WHUMAN);
                //    return;
                //}
                //if ((set.nBlackPlayer != MBridge.SS_MAN) || (set.nWhitePlayer != MBridge.SS_MAN))
                //{
                //    if (IsOrderHuman())
                //        ChangeCursorTo((nTurn == Common.SS_BLACK) ? IMG_CUR_BHUMAN : IMG_CUR_WHUMAN);
                //    else if (IsOrderComputer())
                //        ChangeCursorTo((nTurn == Common.SS_BLACK) ? IMG_CUR_BCOMPUTER : IMG_CUR_WCOMPUTER);
                //    else
                //        ChangeCursorTo((nTurn == Common.SS_BLACK) ? IMG_CUR_BTRANS : IMG_CUR_WTRANS);
                //}
                //else
                //{
                    if (nTurn == Common.SS_BLACK)
                        ChangeCursorTo(IMG_CUR_BHUMAN);
                    else
                        ChangeCursorTo(IMG_CUR_WHUMAN);
                //}
            }
            //else if (nStatus == MBridge.SS_ST_EDIT)
            //{
            //    if (m_nEditMode == BEM_REMOVE)
            //        ChangeCursorTo(IMG_CUR_DELSTONE);
            //    else
            //        ChangeCursorTo((m_nCurEditStone == Common.SS_BLACK) ? IMG_CUR_BSTONE : IMG_CUR_WSTONE);
            //}
            else if ((nStatus == MBridge.SS_ST_EDIT_TERR) && (m_bEditArea))
            {
                //< lus 20130531
                if (Globals.IsCpuGame())
                {
                    ChangeCursorTo((set.nBlackPlayer == MBridge.SS_MAN) ? IMG_CUR_BHUMAN : IMG_CUR_WHUMAN);
                }
                else
                {
                    ChangeCursorTo((Globals.g_playRule.GetBlackPlayer(m_nNigiriResult) == 0) ? IMG_CUR_BHUMAN : IMG_CUR_WHUMAN);
                }

                //>
            }
            else
                ChangeCursorTo(-1);
        }

        void StartGameTimer()
        {
            if (Globals.g_UserInfo.GetGameMode() == GAME_MODE.MODE_KIFU_INPUT)
                return;
            g_nTimeTic = 0;
            if (Coroutine_GameTimerProc_TE_GAME != null)
                StopCoroutine(Coroutine_GameTimerProc_TE_GAME); //KillTimer(TE_GAME);
            Coroutine_GameTimerProc_TE_GAME = StartCoroutine(GameTimerProc_TE_GAME(TE_GAME, 0.1f));//SetTimer(TE_GAME, 100, GameTimerProc);
        }



        void RestartTimers()
        {
            int nStatus = GameEngineInterface.DoSS_GetStatus();

            if (nStatus == MBridge.SS_ST_PLAY)
                StartGameTimer();
            else if (nStatus == MBridge.SS_ST_AUTOPLAY)
                StartPlayTimer();
        }

        void StartPlayTimer()
        {
            if (Coroutine_GameTimerProc_TE_AUTOPLAY != null)
                StopCoroutine(Coroutine_GameTimerProc_TE_AUTOPLAY); 
            Coroutine_GameTimerProc_TE_AUTOPLAY 
                = StartCoroutine(GameTimerProc_TE_AUTOPLAY(TE_AUTOPLAY, nPlaySpeed[Globals.g_OptionInfo.GetKifuSpeed()]));
            //Debug.Log(nPlaySpeed[2 - Globals.g_OptionInfo.GetKifuSpeed()]);
            //SetTimer(TE_AUTOPLAY, nPlaySpeed[2 - Globals.g_OptionInfo.GetKifuSpeed()]);
        }

        void ComputerPlaceStone()
        {
            SetStBarAnim(Constants.FALSE);

            int nComColor = (BYTE)GameEngineInterface.DoSS_GetComColor();

            //<lus 20130416
            if (IsAbleShowArea())
                GetArea();
            //>

            Thread engineThread = new Thread(Engine_StartThink);
            engineThread.Start();
            StartCoroutine("Check_EngineThink");
        }
        void Engine_StartThink()
        {
            m_bThinkInterface = MBridge.COM_THINK_START;
            m_bThinkEngine = Constants.TRUE;//사고를 시작하겠다.
            GameEngineInterface.DoSS_StartThink();//엔진에서 스레드 뛰여 사고를 시작한다.
            m_bThinkInterface = MBridge.COM_THINK_END;
        }
        IEnumerator Check_EngineThink()
        {
            yield return new WaitForSeconds(0.05f);
            SetBtnStatusThinking();//csc 콤퓨터사고일떄 단추들을 disable시기키 위해서이다.
            DrawCursor();//csc add for remove cursor

            while (true)
            {
                yield return new WaitForSeconds(0.05f);

                if (m_bThinkInterface == MBridge.COM_THINK_END)
                {
                    m_bThinkInterface = MBridge.COM_THINK_NONE;
                    GameEngineInterface.DoSS_StopThink();
                    //yield return new WaitForSeconds(5.0f);//test
                    while (CIgoYomiage.ME.IsSoundPlay())
                    {
                        yield return new WaitForSeconds(0.01f);
                        //if (m_bTimerEvent)
                        //    SendMessage(WM_TIMER, TE_GAME);
                        //m_bTimerEvent = Constants.FALSE;
                        //UpdateWindow();
                    }
                    UpdateFindMove();
                    SetBtnStatusThinking();//csc 콤퓨터사고 끝났을떄 단추들을 enable시키기 위해서이다.
                    yield break;
                }
            }
        }

        void CheckKifu()
        {

            int nKifuSize = 0;
            MOVE move1 = new MOVE(), move2 = new MOVE();
            nKifuSize = GameEngineInterface.DoSS_GetKifuSize();
            if (nKifuSize < 2)
                return;
            GameEngineInterface.DoSS_GetKifuMove(nKifuSize - 1, ref move1);
            GameEngineInterface.DoSS_GetKifuMove(nKifuSize, ref move2);

            //<製品履歴書PS3銀星囲碁2_評価 No.322
            if ((move1.x == -1) && (move2.x == -1))
            {
                GameEngineInterface.DoSS_Replay(nKifuSize - 2);
                GameEngineInterface.DoSS_InitMoveKifu(MBridge.SS_DEL_KIFU);
            }

            if (GameEngineInterface.DoSS_GetKifuSize() >= MBridge.MAX_KIBO_COUNT - 1)
            {
                GameEngineInterface.DoSS_Replay(MBridge.MAX_KIBO_COUNT - 2);
                GameEngineInterface.DoSS_InitMoveKifu(MBridge.SS_DEL_KIFU);
            }
            return;
            //>
        }

        void ProcKeyInGame(KEYS key)
        {
            if (GameEngineInterface.DoSS_IsThinking() == 1)
            {
//# ifdef _DEBUG_SET_STONE_
//                if ((key & KEY_CIRCLE) || (key & KEY_CROSS) || (key & KEY_TRIANGLE) || (key & KEY_SQUARE)
//                    || (key & KEY_R) || (key & KEY_L) || (key & KEY_START))
//                    PlayEM(SE_NO);
//#else
                //if ((key & KEY_CIRCLE) || (key & KEY_CROSS) || (key & KEY_TRIANGLE) || (key & KEY_SQUARE)
                //    || (key & KEY_R) || (key & KEY_START))
                //    PlayEM(SE_NO);
//#endif
                return;
            }
            if (!isCurrentCursorEnable())
                return;
            if (key == KEYS.LEFT)//key & KEY_LEFT)
            {
                DecCursorX();
            }
            if (key == KEYS.RIGHT)//key & KEY_RIGHT)
            {
                IncCursorX();
            }
            if (key == KEYS.UP)//key & KEY_UP)
            {
                DecCursorY();
            }
            if (key == KEYS.DOWN)//key & KEY_DOWN)
            {
                IncCursorY();
            }
           
            
            //            switch (key)
            //            {

            //# ifdef _USER_GAME_WIN_

            //                case KEY_SELECT:
            //                    TestGameWin();
            //                    break;
            //#endif
            //            }

        }

        //        //        void ProcKeyInExGame(u16 key)
        //        //        {
        //        //            if (g_pSS_Interface->SS_IsThinking())
        //        //            {
        //        //# ifdef _DEBUG_SET_STONE_
        //        //                if ((key & KEY_CIRCLE) || (key & KEY_TRIANGLE) || (key & KEY_START) || (key & KEY_L))
        //        //                    PlayEM(SE_NO);
        //        //#else
        //        //                if ((key & KEY_CIRCLE) || (key & KEY_TRIANGLE) || (key & KEY_START))
        //        //                    PlayEM(SE_NO);
        //        //#endif

        //        //                return;
        //        //            }
        //        //            if (key & KEY_LEFT)
        //        //            {
        //        //                DecCursorX();
        //        //            }
        //        //            if (key & KEY_RIGHT)
        //        //            {
        //        //                IncCursorX();
        //        //            }
        //        //            if (key & KEY_UP)
        //        //            {
        //        //                DecCursorY();
        //        //            }
        //        //            if (key & KEY_DOWN)
        //        //            {
        //        //                IncCursorY();
        //        //            }

        //        //            switch (key)
        //        //            {

        //        //# ifdef _USER_GAME_WIN_

        //        //                case KEY_SELECT:
        //        //                    TestGameWin();
        //        //                    break;
        //        //#endif
        //        //            }
        //        //        }

        void DecCursorX()
        {
            SoundManager.ME.PlayEM((SND_EFFECT)SoundManager.SE_GAME_CURSOR);
            m_ptCursor.x--;
            if (m_ptCursor.x < 0)
                m_ptCursor.x = m_nBoardSize - 1;
            DrawCursor();//csc add
        }
        void IncCursorX()
        {
            SoundManager.ME.PlayEM((SND_EFFECT)SoundManager.SE_GAME_CURSOR);
            m_ptCursor.x++;
            if (m_ptCursor.x > m_nBoardSize - 1)
                m_ptCursor.x = 0;
            DrawCursor();//csc add
        }
        void DecCursorY()
        {
            SoundManager.ME.PlayEM((SND_EFFECT)SoundManager.SE_GAME_CURSOR);
            m_ptCursor.y--;
            if (m_ptCursor.y < 0)
                m_ptCursor.y = m_nBoardSize - 1;
            DrawCursor();//csc add
        }
        void IncCursorY()
        {
            SoundManager.ME.PlayEM((SND_EFFECT)SoundManager.SE_GAME_CURSOR);
            m_ptCursor.y++;
            if (m_ptCursor.y > m_nBoardSize - 1)
                m_ptCursor.y = 0;
            DrawCursor();//csc add
        }
        public void onClickStone(GameObject stoneObj)
        {
            //Debug.Log(stoneObj.name);
            // Try to parse coordinates from GameObject names (original method)
            try
            {
                string str = stoneObj.name;
                int x = int.Parse(str) - 1;
                str = stoneObj.transform.parent.gameObject.name;
                int y = int.Parse(str) - 1;
                
                onClickStoneAtPosition(x, y);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"GamePanelManager: onClickStone failed to parse coordinates from GameObject names. stoneObj.name: '{stoneObj.name}', parent.name: '{stoneObj.transform.parent.gameObject.name}'. Error: {e.Message}");
                // Fallback: try to find coordinates from the grid structure
                Transform parent = stoneObj.transform.parent;
                if (parent != null)
                {
                    Transform row = parent.parent;
                    if (row != null)
                    {
                        Transform grid = row.parent;
                        if (grid != null)
                        {
                            // Find row and column indices
                            int y = row.GetSiblingIndex();
                            int x = parent.GetSiblingIndex();
                            onClickStoneAtPosition(x, y);
                            return;
                        }
                    }
                }
                Debug.LogError($"GamePanelManager: Could not determine coordinates for stone click");
            }
        }
        
        /// <summary>
        /// Handle stone click at a specific board position
        /// </summary>
        void onClickStoneAtPosition(int x, int y)
        {
            int nStatus = GameEngineInterface.DoSS_GetStatus();
            if (nStatus == MBridge.SS_ST_PLAY || nStatus == MBridge.SS_ST_EDIT_TERR)
            {
                m_ptCursor.x = x;
                m_ptCursor.y = y;
                if (nStatus == MBridge.SS_ST_PLAY)
                {
                    TouchPutStone();//SendMessage(WM_COMMAND, 1);
                }
                else if(nStatus == MBridge.SS_ST_EDIT_TERR)
                {
                    //TouchArea();
                    DrawCursor();
                }
            }
            //PlaceStoneOnPlay(x, y);
        }
        void TouchArea()
        {
            if (mAreaEditMode == AREA_MODE.AREA_NONE)
                return;
            else if(mAreaEditMode == AREA_MODE.AREA_GA_DEL)
            {
                //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);//아래 두행은 UpdateGameMsg에도 있다.
                GameEnd_ShowResult();
                DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                //DrawArea();
            }
            else if (mAreaEditMode == AREA_MODE.AREA_GA_WHITE)
            {
                //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                //DBOARD byBoard;
                GameEngineInterface.DoSS_GetBoard(byBoard);
                if (byBoard[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] != Common.SS_WHITE)
                {
                    m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = (byte)Common.SS_WHITE;
                    GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                }
                else
                    m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;

                GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);
                GameEnd_ShowResult();
                DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                //DrawArea();
            }
            else if (mAreaEditMode == AREA_MODE.AREA_GA_BLACK)
            {
                //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                //DBOARD byBoard;
                GameEngineInterface.DoSS_GetBoard(byBoard);
                if (byBoard[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] != Common.SS_BLACK)
                {
                    m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = (byte)Common.SS_BLACK;
                    GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                }
                else
                    m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);
                GameEnd_ShowResult();
                DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                //DrawArea();
            }
            else if (mAreaEditMode == AREA_MODE.AREA_GE_DEL)
            {
                //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);//아래 두행은 UpdateGameMsg에도 있다.
                GameEnd_ShowResult();
                DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                //DrawArea();
            }
            else if (mAreaEditMode == AREA_MODE.AREA_GE_WHITE)
            {
                //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                //DBOARD byBoard;
                GameEngineInterface.DoSS_GetBoard(byBoard);
                if (byBoard[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] != Common.SS_WHITE)
                {
                    m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = (byte)Common.SS_WHITE;
                    GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                }
                else
                    m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);
                GameEnd_ShowResult();
                DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                //DrawArea();

            }
            else if (mAreaEditMode == AREA_MODE.AREA_GE_BLACK)
            {
                //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                //DBOARD byBoard;
                GameEngineInterface.DoSS_GetBoard(byBoard);
                if (byBoard[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] != Common.SS_BLACK)
                {
                    m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = (byte)Common.SS_BLACK;
                    GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                }
                else
                    m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);
                GameEnd_ShowResult();
                DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                //DrawArea();
            }
        }
        void PlaceStoneOnPlay(int x = -1, int y = -1)
        {
            //AutoBoardZoomOut();

            if (IsOrderComputer())
            {
                //ASSERT((m_bShowHint == Constants.FALSE) && (m_nOtherSelecting == 3));
                if (m_nOtherSelecting != 3)
                    return;
            }
            else if (IsOrderHuman())
            {
                //ASSERT((m_nOtherSelecting == 0) || (m_nOtherSelecting == 1));
                m_nOtherSelecting = 0;
                StopHint();
            }
            else
            {
                //ASSERT(m_bShowHint == Constants.FALSE);
                m_nOtherSelecting = 0;
                return;
            }
            PlaceManMove(x, y);
        }

        void StopHint()
        {
            if (m_bShowHint)
            {
                if (GameEngineInterface.DoSS_IsThinking() == 1)
                {
                    GameEngineInterface.DoSS_StopThink();
                    if (Coroutine_GameTimerProc_TE_HINT != null)
                        StopCoroutine(Coroutine_GameTimerProc_TE_HINT); //KillTimer(TE_HINT);
                    GameEngineInterface.DoSS_SetPlayInfo(m_oldSet, 0/*Constants.FALSE*/);
                    ChangeCursor();
                }
                else
                {
                    GameEngineInterface.DoSS_StopThink();
                    if (Coroutine_GameTimerProc_TE_HINT != null)
                        StopCoroutine(Coroutine_GameTimerProc_TE_HINT); //KillTimer(TE_HINT);
                    m_nHintCount = 0;
                    //g_pSS_Interface->m_byBoard[g_pSS_Interface->m_nResultMove] = 0;
                    GameEngineInterface.DoSS_GetBoard(byBoard);
                    int resultMove = GameEngineInterface.DoSS_GetThinkedMove();
                    //byBoard[resultMove] = 0;
                    if (resultMove >= 0)
                    {
                        byBoard[(resultMove / 20 - 1) * 19 + (resultMove % 20 - 1)] = 0;
                    }
                    GameEngineInterface.DoSS_SetBoard(byBoard);
                }
                m_bShowHint = Constants.FALSE;
                GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                    .GetChild(m_HintMove.byHintPosY).GetChild(m_HintMove.byHintPosX).GetChild<Transform>("stone").gameObject;
                stone.SetActive(false);
            }
            m_HintMove.nHintColor = Common.SS_NONE;

            
        }

        void PlaceManMove(int nPosX, int nPosY, BOOL bStopOther = false, BOOL bConfirmPass = false)//살람이 돌 놓을때 호출
        {
            int nret;

            DWORD time = (m_Time == 0) ? 1 : m_Time;
            int nColor = GameEngineInterface.DoSS_GetTurn();

            MOVE move = new MOVE();
            move.x = (short)nPosX;
            move.y = (short)nPosY;
            move.nStoneColor = (BYTE)nColor;
            move.nStoneNum = (short)(m_nCurNum + 1);
            move.nTime = (int)time;
//            move.nDeadCount = 0;
           nret = GameEngineInterface.DoSS_PutStone(move, (m_nOtherSelecting == 3)?1:0);//엔진에 돌을 넣는다.
           if (nret == Common.SS_PASS)
           {

           }

            if ((nret != Common.SS_OK) && (nret != Common.SS_DANSU) && (nret != Common.SS_PASS))//이 세가지 상태일떄 돌 놀수 있다는것.
            {
                if (IsOrderComputer())
                    return;

                switch (nret)//놓지 못하는 문제들
                {
                    case -4:// Common.SS_PRESTONE://이미 돌이 있다.

//# ifdef _AUTO_GAME_MODE_
                        if (Common.g_bAutoGameTest)
                        {
                            
                            string szErr = "";
                            szErr = string.Format("Error(PlaceManMove) ,\n SS_PRESTONE(x = {0}, y = {1})\n", nPosX, nPosY);
                            //sprintf(szErr, "Error(PlaceManMove) ,\n SS_NOTPLACE(x = %d, y = %d)\n", nPosX, nPosY);
                            AutoError(szErr);

                            break;
                        }
//#endif
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                        MessageControl.OnShowWindow(IDS_PRESTONE, MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_PRESTONE, this);

                        break;
                    case -5:// Common.SS_PAEPOS://패, 반복해 먹는경우을 피할수 있다.

//# ifdef _AUTO_GAME_MODE_
                        if (Common.g_bAutoGameTest)
                        {
                            string szErr = "";
                            szErr = string.Format("Error(PlaceManMove) ,\n SS_PAEPOS(x = {0}, y = {1})\n", nPosX, nPosY);
                            //sprintf(szErr, "Error(PlaceManMove) ,\n SS_NOTPLACE(x = %d, y = %d)\n", nPosX, nPosY);
                            AutoError(szErr);
                            break;
                        }
//#endif
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                        MessageControl.OnShowWindow(IDS_CANNOT, MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_PRESTONE, this);

                        break;
                    case -2:// Common.SS_COUNTOVER://기보넘침
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);

//# ifdef _AUTO_GAME_MODE_
                            if (Common.g_bAutoGameTest)
                            {
                                AutoEndProc();
                                AutoRestart();
                                return;
                            }
//#endif
                            if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
                            {
                                MessageControl.OnShowWindow(IDS_GAMEABORT, MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_PRESTONE, this);
                            }
                            else
                            {
                                MessageControl.OnShowWindow(IDS_GAMEABORT1, MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_PRESTONE, this);
                                break;
                            }
                            OnPause();
                            break;
                        }
                    case -1:// Common.SS_NOTPLACE://놓지 못한다. 원인 없이

//# ifdef _AUTO_GAME_MODE_
                        if (Common.g_bAutoGameTest)
                        {
                            string szErr = "";
                            szErr = string.Format("Error(PlaceManMove) ,\n SS_NOTPLACE(x = {0}, y = {1})\n", nPosX, nPosY);
                            //sprintf(szErr, "Error(PlaceManMove) ,\n SS_NOTPLACE(x = %d, y = %d)\n", nPosX, nPosY);
                            AutoError(szErr);
                            break;
                        }
//#endif
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                        MessageControl.OnShowWindow(IDS_CANDIE, MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_PRESTONE, this);
                        break;
                }

                UpdateStatusBar(Constants.FALSE);
                return;
            }
            //놓은 경우 아래서 부터


            m_bShowHint = Constants.FALSE;
            //< lus pair game
            //m_bPairThink = Constants.FALSE;
            //>

            //if ((IsOrderComputer()) && (m_nOtherSelecting == 3))//다른 수를 놓는다. 콤퓨터 가 돌을 놓았는데 나는 다른데 콤퓨터돌을 놓게 하겠다.
            //{
            //    StopOtherSelectTimer(0);
            //    m_nOtherSelecting = 0;
            //}

            m_nCurNum++;// 현재 수번호
            AddLastStone(ref move, Constants.FALSE);//기보렬에 수 추가.

            SoundManager.ME.StopEM(0);
            SoundManager.ME.StopEM(1);
            if (nPosX != -1)
            {
                // Play EM
                if (!bStopOther)
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_STONE, 1);
                PlaySoundKifu(move.nStoneColor, move.x, move.y);
            }

            // Cursor Effect
            GameEngineInterface.DoSS_NextTurn();//엔진에 차례색을 바꾼다. 넘긴다.
                                                //PutStoneEffect(move);

            ChangeTurn_Proc();//수가 바꿨으니깐 대면 update

            if (GameEngineInterface.DoSS_GetStatus() != MBridge.SS_ST_PLAY)
                return;

            if (bConfirmPass)
                return;

            if (GameEngineInterface.DoSS_GetPassCount() == 2)//pass, pass이니깐 게임 끝난다.
            {
                if (Globals.g_UserInfo.GetGameMode() == GAME_MODE.MODE_KIFU_INPUT)
                {
                    StartCoroutine(ProcOnInputEnd());
                    return;
                }
                ProcGameOver(ENDING_TYPES.ENDING_NORMAL, -1);//땅평가 상태로 넘어갔다가 Gameover상태로, 기보replay로 등등
                return;
            }
            //<製品履歴書PS3銀星囲碁2_評価 No.322
            if (GameEngineInterface.DoSS_GetKifuSize() >= MBridge.MAX_KIBO_COUNT - 1)//기보 넘침으로 끝났다.
            {
                m_nOtherSelecting = 0;
                SoundManager.ME.StopEM(0);
                SoundManager.ME.StopEM(1);
                SetStBarAnim(Constants.TRUE);
                GameEngineInterface.DoSS_NextTurn();
                ProcGameOver(ENDING_TYPES.ENDING_KIFUOVER, -1);
                return;
            }
            //>
            if (IsAbleShowArea())////실시간 땅평가
                GetArea();//돌을 놓ㅇ르때 마다 땅평가구한다.
            UpdateStatusBar(Constants.FALSE);
            DrawPutStoneAnim();
            DrawStone();// UpdateWindow();
            UpdateGameBtnStatus();//csc--돌을 그릴때 마다 단추들을 update한다.
            if (IsOrderComputer())
            {
                ComputerPlaceStone();//콤퓨터로 넘긴다.
            }
            //<
            //else
            //{
            //    if (IsPairGame() && g_pSS_Interface->SS_GetPairTurn() == Common.SS_PAIR_PARTNER)
            //        PairPlaceStone();
            //}
            //>
        }

        //        //        int DispMessage(char* s, UINT nType)
        //        //        {
        //        //            EndTimers();

        //        //            int ret = AfxMessageBox(s, (MB_TYPE)nType);

        //        //            RestartTimers();
        //        //            return ret;
        //        //        }

        //        //        void StopOtherSelectTimerEx()
        //        //        {
        //        //            if ((m_nOtherSelecting & 3) != 3)
        //        //                return;

        //        //            m_nOtherSelecting = 1;
        //        //            {
        //        //                KillTimer(TE_OTHER_SELECT);
        //        //                PlaceManMove(m_moveCandi[0].x, m_moveCandi[0].y, Constants.TRUE);
        //        //                return;
        //        //            }

        //        //        }

        void AddLastStone(ref MOVE move, BOOL bUpdate = true)
        {
            //(void)move;
            //(void)bUpdate;

            m_GameKifu.KifuUpdate();
            if (GameEngineInterface.DoSS_GetCurrentNum() >= 1)
                GameEngineInterface.DoSetModifiedFlag(1/*Constants.TRUE*/);
        }

        void SetArrowCursor()
        {
            ChangeCursorTo(IMG_CUR_ARROW);
        }

        void EndTimers()
        {
            int nStatus = GameEngineInterface.DoSS_GetStatus();

            if (nStatus == MBridge.SS_ST_PLAY)
            {
                if (Coroutine_GameTimerProc_TE_GAME != null)
                    StopCoroutine(Coroutine_GameTimerProc_TE_GAME); //KillTimer(TE_GAME);
            }
            else if (nStatus == MBridge.SS_ST_AUTOPLAY)
            {
                if (Coroutine_GameTimerProc_TE_AUTOPLAY != null)
                    StopCoroutine(Coroutine_GameTimerProc_TE_AUTOPLAY); //KillTimer(TE_AUTOPLAY);
            }
        }

        BOOL IsOrderHuman()
        {
            PLAY_SETTING set = new PLAY_SETTING();
            GameEngineInterface.DoSS_GetPlayInfo(ref set);

            int nTurn = GameEngineInterface.DoSS_GetTurn();
            if (((set.nWhitePlayer == MBridge.SS_MAN) && (nTurn == Common.SS_WHITE))
                || ((set.nBlackPlayer == MBridge.SS_MAN) && (nTurn == Common.SS_BLACK)))
                return Constants.TRUE;
            return Constants.FALSE;
        }

        void OnPause()
        {
            Stop();

            // Stop BGM
            SoundManager.ME.StopBGM();

            m_Time = 0;
            EndTimers();

            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_REPLAY);

            ChangeCursor();
            UpdateGameCtrls();//lus 20130531 UpdateGameMsg();
            //SetStatusBar(STB_REPLAY);

            PlayBGM_ByState();//PlayBGM(IDS_SND_EDIT);

            SetArrowCursor();
            UpdateWindow();
        }

        //        //        void StopOtherSelectTimer(int nRestore)
        //        //        {
        //        //            if ((m_nOtherSelecting & 3) != 3)
        //        //                return;

        //        //            if (nRestore == 1)
        //        //            {
        //        //                KillTimer(TE_OTHER_SELECT);
        //        //                PlaceManMove(m_moveCandi[0].x, m_moveCandi[0].y, Constants.TRUE);
        //        //                return;
        //        //            }
        //        //            else
        //        //            {
        //        //                KillTimer(TE_OTHER_SELECT);
        //        //            }

        //        //        }

        void StartHintTimer()
        {
            m_nHintCount = 0;
            
            if (Coroutine_GameTimerProc_TE_HINT != null)
                StopCoroutine(Coroutine_GameTimerProc_TE_HINT); //KillTimer(TE_HINT);
            Coroutine_GameTimerProc_TE_HINT = StartCoroutine(GameTimerProc_TE_HINT(TE_HINT, 0.5f)); //SetTimer(TE_HINT, 500);

            MOVE hmove = new MOVE();
            if (GameEngineInterface.DoSS_GetMove(MBridge.THINK_MAIN, ref hmove) != MBridge.SS_THINK_MOVE)
                return;
            if (hmove.x < 0)
                return;
            m_HintMove.byHintPosX = (BYTE)hmove.x;
            m_HintMove.byHintPosY = (BYTE)hmove.y;

            m_HintMove.nHintColor = GameEngineInterface.DoSS_GetTurn();
            //if (Globals.g_OptionInfo.GetStoneView() == WHITE_VIEW)
            //    m_HintMove.nHintColor = Common.SS_WHITE;
            //else if (Globals.g_OptionInfo.GetStoneView() == BLACK_VIEW)
            //    m_HintMove.nHintColor = Common.SS_BLACK;
        }



        //        //        BOOL g_bDrawIntrp = Constants.FALSE;
        //        //        BOOL Reopen()
        //        //        {
        //        //            PLAY_SETTING setPlay;
        //        //            g_pSS_Interface->SS_GetPlayInfo(&setPlay);

        //        //            int nstonenum = GetAllStoneNum();
        //        //            if (nstonenum < 0)
        //        //                return Constants.FALSE;

        //        //            int nCurNum = g_pSS_Interface->SS_GetCurrentNum();

        //        //            if (nstonenum > nCurNum)
        //        //            {
        //        //                EndTimers();
        //        //                int ret = AfxMessageBox(IDS_REOPEN, MB_YESNO, IDNO);
        //        //                RestartTimers();

        //        //                if (IsAppExit())
        //        //                    return Constants.FALSE;
        //        //                if (ret != IDYES)
        //        //                {
        //        //                    return Constants.FALSE;
        //        //                }
        //        //            }

        //        //            int nTurn = g_pSS_Interface->SS_GetTurn();

        //        //            if (nTurn == SS_NONE)
        //        //            {
        //        //                BOOL bEmptyBoard = g_pSS_Interface->SS_IsEmptyBoard();
        //        //                if (bEmptyBoard)
        //        //                    g_pSS_Interface->SS_SetTurn(Common.SS_BLACK);
        //        //                else
        //        //                {
        //        //                    PLAY_SETTING set;
        //        //                    g_pSS_Interface->SS_GetPlayInfo(&set);
        //        //                    set.nGomi = 0;
        //        //                    set.n1stMoveCorner = 0;
        //        //                    g_pSS_Interface->SS_SetPlayInfo(&set, Constants.FALSE);

        //        //                    int nResult = DispMessage(IDS_ASKORDER, MB_YESNO);
        //        //                    if (nResult == IDYES)
        //        //                        g_pSS_Interface->SS_SetTurn(Common.SS_BLACK);
        //        //                    else
        //        //                        g_pSS_Interface->SS_SetTurn(Common.SS_WHITE);
        //        //                }
        //        //            }

        //        //            m_Time = 0;

        //        //            nCurNum = g_pSS_Interface->SS_GetCurrentNum();

        //        //            if (nCurNum > nstonenum)
        //        //            {
        //        //                nCurNum = nstonenum;
        //        //                g_pSS_Interface->SS_Replay(nCurNum);

        //        //            }
        //        //            if (nCurNum < nstonenum)
        //        //            {
        //        //                g_pSS_Interface->SS_Replay(nCurNum);

        //        //            }

        //        //            g_pSS_Interface->SS_InitMoveKifu(MBridge.SS_DEL_KIFU);

        //        //            MOVE move, moveBefore;

        //        //            g_pSS_Interface->SS_GetKifuMove(nCurNum, &move);
        //        //            g_pSS_Interface->SS_GetKifuMove(nCurNum - 1, &moveBefore);

        //        //            if ((move.x == -1) &&
        //        //                (moveBefore.x == -1))
        //        //            {
        //        //                DelLastStone();
        //        //                DelLastStone();
        //        //            }
        //        //            //	}

        //        //            StartGameTimer();

        //        //            // Set Status
        //        //            /*g_pSS_Interface->*/
        //        //            SS_SetStatus(MBridge.SS_ST_PLAY);

        //        //            g_pSS_Interface->SS_ReplayJongsok();

        //        //            // Set Game Mode

        //        //            ChangeCursor();

        //        //            return Constants.TRUE;
        //        //        }

        int GetAllStoneNum()
        {
            int nTotalNum;
            nTotalNum = GameEngineInterface.DoSS_GetKifuSize();
            return nTotalNum;
        }

        void DelLastStone()
        {
            int nNum = GameEngineInterface.DoSS_GetKifuSize();

            MOVE move = new MOVE();
            GameEngineInterface.DoSS_GetKifuMove(nNum, ref move);
            GameEngineInterface.DoSS_Replay_Add(-1);
            GameEngineInterface.DoSS_InitMoveKifu(MBridge.SS_DEL_KIFU);
            m_nCurNum--;

        }

        void SleepWithUpdate(int nTime)
        {
            int k = 0;
            for(int m = 0;  m < 10; m++)
                for (int i = 0; i < 10000; i++)
                    for (int j = 0; j < 10000; j++)
                        k = 0;
            //u32 nStartTime = GetTickCount();
            //u32 nCurTime = GetTickCount();

            ////printf("SleepWithUpdate : %d, %d, %d\n",nCurTime, nStartTime, nCurTime - nStartTime);
            //while (nCurTime - nStartTime < nTime)
            //{
            //    if (IsAppExit())
            //        break;
            //    UpdateWindow();
            //    nCurTime = GetTickCount();
            //    //printf("SleepWithUpdate : %d, %d, %d\n",nCurTime, nStartTime, nCurTime - nStartTime);
            //}
        }

        void EndPlayTimer()
        {
            if (Coroutine_GameTimerProc_TE_AUTOPLAY != null)
                StopCoroutine(Coroutine_GameTimerProc_TE_AUTOPLAY);
        }

        void OnStepforward()
        {
            ProcStepforward();
        }

        void ProcStepforward()
        {
            int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();

            int nstonenum = GetAllStoneNum();
            if (nCurNum + 1 > nstonenum)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                return;
            }
            GoToNum(nCurNum + 1);

            //UpdateStatusBar();//필요가 없음

            UpdateMark();//필요가 없음
            UpdateWindow();//돌그리기와 같다.

            MOVE move = new MOVE();
            GameEngineInterface.DoSS_GetKifuMove((nCurNum + 1), ref move);

            if (move.x != -1)
            {
                // Play EM
                SoundManager.ME.PlayEM(SND_EFFECT.SE_STONE, 1);
            }
        }

        void OnStepback()
        {
            int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();
            if (nCurNum < 1)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                return;
            }

            GoToNum(nCurNum - 1);


            //UpdateStatusBar();//

            UpdateMark();
            UpdateWindow();
        }

        void OnAutoplay()
        {
            int nStatus = GameEngineInterface.DoSS_GetStatus();
            if (nStatus == MBridge.SS_ST_AUTOPLAY)
                return;
            int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();

            int nstonenum = GetAllStoneNum();
            if (nCurNum + 1 > nstonenum)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                return;
            }

            SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            //while (IsPlayEM())
            //{
            //    Sleep(10);
            //    UpdateWindow();
            //}
            m_nLastStatus = nStatus;
            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_AUTOPLAY);//인 경우에도 단추모임은 변하지 않는다.

            ChangeCursor();

            StartPlayTimer();
            OnStepforward();

            UpdateStatusBar(Constants.TRUE);  //Added by hrh 2010-0126
        }

        void ProcAutoplaystop()
        {
            EndPlayTimer();
            /*g_pSS_Interface->*/
            SS_SetStatus(m_nLastStatus);

            ChangeCursor();
        }

        void OnAutoplaystop()
        {
            ProcAutoplaystop();
            UpdateStatusBar(Constants.TRUE);  //Added by hrh 2010-0126
            UpdateGameBtnStatus();//csc--자동기보보기가 중지되면 단추상태를 갱신한다.

        }

        void OnGotofirst()
        {
            int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();
            if (nCurNum < 1)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                return;
            }
            GoToNum(0);
            //UpdateStatusBar();
            UpdateMark();
            UpdateWindow();
        }

        void GoToNum(int nNum)
        {
            GameEngineInterface.DoSS_Replay(nNum);
            SetHistoryCursorPos(nNum);
            UpdatePlayerInfo_Time();
            m_GameKifu.KifuUpdate();
        }

        void SetHistoryCursorPos(int nIndex)
        {
            //(void)nIndex;
        }

        void OnGotolast()
        {
            int nDeltaNum = GameEngineInterface.DoSS_GetCurrentNum();
            int nstonenum = GetAllStoneNum();

            if (nDeltaNum + 1 > nstonenum)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                return;
            }
            if (nstonenum < 0)
                return;

            nDeltaNum = nstonenum - nDeltaNum;
            GoToNum(nstonenum);
            if (nDeltaNum >= 10)
            {

            }


            //UpdateStatusBar();
            UpdateMark();
            UpdateWindow();
        }

        void OnRetract(BOOL bByUser = true)
        {
            //AutoBoardZoomOut();

            PLAY_SETTING setPlay = new PLAY_SETTING();
            GameEngineInterface.DoSS_GetPlayInfo(ref setPlay);

            int nStoneCounter = GameEngineInterface.DoSS_GetCurrentNum();
            int nColor = GameEngineInterface.DoSS_GetTurn();
            if (nStoneCounter <= 1)
            {
                if (nStoneCounter <= 0)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                    UpdateWindow();
                    return;
                }

                if (((setPlay.nWhitePlayer > MBridge.SS_MAN) && (nColor == Common.SS_BLACK))
                    || ((setPlay.nBlackPlayer > MBridge.SS_MAN) && (nColor == Common.SS_WHITE)))
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                    UpdateWindow();
                    return;
                }
            }
            Stop();

            m_Time = 0;
            if (bByUser)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }

            DelLastStone();

            if (nStoneCounter < 1)
            {
                m_bRetract = Constants.FALSE;

                if (IsAbleShowArea())
                    GetArea();
                //GameEngineInterface.DoSS_ReplayJongsok();
                ChangeCursor();
                m_Time = 0;
                UpdatePlayerInfo_Time();
                m_GameKifu.KifuUpdate();
                UpdateGameMsg();
                UpdateStatusBar(Constants.FALSE);
                ChangeTurn_Proc();
                UpdateWindow();
                return;
            }

            m_bRetract = Constants.TRUE;

            if (IsOrderComputer())
            {
                DelLastStone();
            }
            //g_pSS_Interface->SS_ReplayJongsok();

            if (IsAbleShowArea())
                GetArea();
            //ChangeCursor();
            m_Time = 0;
            UpdatePlayerInfo_Time();
            m_GameKifu.KifuUpdate();
            UpdateGameMsg();
            UpdateStatusBar(Constants.FALSE);
            ChangeTurn_Proc();
            UpdateWindow();

            nStoneCounter = GameEngineInterface.DoSS_GetCurrentNum();
            if (nStoneCounter < 1)
                m_bRetract = Constants.FALSE;
        }

        //        //        void OnOtherselect()
        //        //        {
        //        //            if ((m_nOtherSelecting & 1) == 0)
        //        //            {
        //        //                PlayEM(SE_NO);
        //        //                return;
        //        //            }

        //        //            if ((m_nOtherSelecting & 2) == 0)
        //        //            {
        //        //                if (m_nCandis <= 1)
        //        //                {
        //        //                    StopHint();
        //        //                    PlayEM(SE_SET);
        //        //                    SetMsgText("プレイヤーの\n手番です。\n別の手の候補手は\nありません。", Constants.FALSE);
        //        //                    return;
        //        //                }
        //        //                StartOtherSelectTimer();
        //        //            }
        //        //            else
        //        //            {
        //        //                StopOtherSelectTimerEx();
        //        //            }
        //        //        }

        //        //        void StartOtherSelectTimer()
        //        //        {
        //        //            if ((m_nOtherSelecting & 3) != 1)
        //        //            {
        //        //                PlayEM(SE_NO);
        //        //                return;
        //        //            }

        //        //            StopHint();
        //        //            PlayEM(SE_SET);
        //        //            DelLastStone();
        //        //            m_Time = 0;
        //        //            SetArrowCursor();

        //        //            m_nHintCount = 0;

        //        //            GetPJMark();
        //        //            // HJ-04/4/30 <<
        //        //            m_nOtherSelecting |= 2;
        //        //            // >> HJ-04/4/30

        //        //            UpdateGameMsg();
        //        //            SetTimer(TE_OTHER_SELECT, 500);
        //        //        }

        void OnHint()
        {
            //AutoBoardZoomOut();
            
            //g_bEnableTrophy = Constants.FALSE;
            m_HintMove.nHintColor = Common.SS_NONE;

            PLAY_SETTING newSet = new PLAY_SETTING();
            GameEngineInterface.DoSS_GetPlayInfo(ref m_oldSet);
            newSet = m_oldSet.getCloneObject();

            // 	// HJ-04/5/19 <<
            // 	// >> HJ-04/5/19
            newSet.nMasterEngine = MBridge.SS_ENGINE5_10;
//# ifdef _AUTO_GAME_MODE_	
            if (Common.g_bAutoGameTest)
            {
                newSet.nMasterEngine = MBridge.SS_ENGINE5_1 + Common.g_nWTestLevel;

            }
//#endif

            int nTurn = GameEngineInterface.DoSS_GetTurn();
            if (nTurn == Common.SS_BLACK)
            {
                newSet.nBlackPlayer = newSet.nMasterEngine;
                newSet.nWhitePlayer = MBridge.SS_MAN;
            }
            if (nTurn == Common.SS_WHITE)
            {
                newSet.nWhitePlayer = newSet.nMasterEngine;
                newSet.nBlackPlayer = MBridge.SS_MAN;
            }

            int nColor = 0, nScore = 0;
            GameEngineInterface.DoSS_GetAhead(ref nColor, ref nScore);

            GameEngineInterface.DoSS_SetPlayInfo(newSet, 0/*Constants.FALSE*/);
            m_bShowHint = Constants.TRUE;//this must be in front of Beginwait(), for setting cursor unchanged.

            GameEngineInterface.DoSS_SetAhead(nColor, nScore);
            m_GameMsg.SetMsgString("ヒント思考中", Constants.TRUE);
            UpdateStatusBar(Constants.TRUE);
            //UpdateWindow();//왜 호출하는지 잘 모르겠다야
            ComputerPlaceStone();
        }


        //        //        void OnConfirm()
        //        //        {
        //        //            AutoBoardZoomOut();

        //        //            m_GameMsg.SetMsgString("終局確認中", Constants.TRUE);
        //        //            UpdateStatusBar(Constants.TRUE);
        //        //            UpdateWindow();

        //        //            g_pSS_Interface->m_bThinkEngine = Constants.TRUE;
        //        //            g_pSS_Interface->SS_StartConfirm(this);
        //        //        }

        //        //        void OnReadMoveState()
        //        //        {
        //        //            if (m_pRule == NULL)
        //        //                return;

        //        //            int nTurn = g_pSS_Interface->SS_GetTurn();
        //        //            int nCurNum = g_pSS_Interface->SS_GetCurrentNum();
        //        //            g_pSS_Interface->SS_GetPlayInfo(m_pSetInfo);

        //        //            m_pRule->Initialize(m_pSetInfo, nTurn, nCurNum);

        //        //            g_pSS_Interface->SS_GetBoard(m_byReadIniBoard);
        //        //            m_pRule->SetBoard(m_byReadIniBoard);
        //        //            m_bReadState = Constants.TRUE;

        //        //            UpdateGameMsg();
        //        //            SetStatusBar(STB_YOMI);
        //        //        }

        //        //        void ProcKeyInRead(u16 key)
        //        //        {
        //        //            if (key & KEY_LEFT)
        //        //            {
        //        //                DecCursorX();
        //        //            }
        //        //            if (key & KEY_RIGHT)
        //        //            {
        //        //                IncCursorX();
        //        //            }
        //        //            if (key & KEY_UP)
        //        //            {
        //        //                DecCursorY();
        //        //            }
        //        //            if (key & KEY_DOWN)
        //        //            {
        //        //                IncCursorY();
        //        //            }

        //        //            switch (key)
        //        //            {
        //        //                case KEY_CIRCLE:
        //        //                    {
        //        //                        if ((m_ptCursor.x != -1) && (m_ptCursor.y != -1))
        //        //                        {
        //        //                            PlaceReadStone(m_ptCursor);
        //        //                            ChangeCursor();
        //        //                        }
        //        //                    }
        //        //                    break;
        //        //                case KEY_START:
        //        //                    {
        //        //                        PlayEM(SE_CANCEL);
        //        //                        OnReadStop();
        //        //                    }
        //        //                    break;
        //        //                case KEY_TRIANGLE:
        //        //                    {
        //        //                        PlayEM(SE_SET);
        //        //                        OnReadPass();
        //        //                    }
        //        //                    break;
        //        //                case KEY_L:
        //        //                    {
        //        //                        OnReadGotoPrev();
        //        //                    }
        //        //                    break;

        //        //                case KEY_R:
        //        //                    {
        //        //                        OnReadGotoNext();
        //        //                    }
        //        //                    break;

        //        //            }
        //        //        }

        //        //        int PlaceReadStone(INTPOINT ptPos)
        //        //        {
        //        //            int nTurn = m_pRule->GetTurn();

        //        //            int nRet = m_pRule->PlaceStone(ptPos.x, ptPos.y, nTurn);
        //        //            switch (nRet)
        //        //            {
        //        //                case SS_PRESTONE:
        //        //                    break;
        //        //                case SS_PAEPOS:
        //        //                    break;
        //        //                case SS_COUNTOVER:
        //        //                    break;
        //        //                case SS_NOTPLACE:
        //        //                    break;
        //        //                case SS_OK:
        //        //                case SS_PASS:
        //        //                default:
        //        //                    if (nRet != SS_PASS)
        //        //                        PlayEM(SE_STONE, 1);
        //        //                    m_pRule->NextTurn();
        //        //                    break;
        //        //            }
        //        //            UpdateStatusBar();
        //        //            return nRet;
        //        //        }

        //        //        void OnReadStop()
        //        //        {
        //        //            m_bReadState = Constants.FALSE;
        //        //            UpdateGameMsg();
        //        //            SetStatusBar(STB_PLAY);
        //        //        }

        //        //        void OnReadPass()
        //        //        {
        //        //            m_pRule->PassTurn();
        //        //            ChangeCursor();
        //        //        }

        //        //        void OnReadGotoFirst()
        //        //        {
        //        //            m_pRule->SetBoard(m_byReadIniBoard);

        //        //            m_pRule->ReadHistory(m_pRule->m_nBaseStoneNum);

        //        //            UpdateStatusBar();
        //        //            ChangeCursor();
        //        //        }

        //        //        void OnReadGotoPrev()
        //        //        {

        //        //            int nCurNum = m_pRule->GetCurrentNum();
        //        //            if (nCurNum <= m_pRule->m_nBaseStoneNum)
        //        //                return;
        //        //            m_pRule->SetBoard(m_byReadIniBoard);
        //        //            m_pRule->ReadHistory(nCurNum - 1);

        //        //            UpdateStatusBar();
        //        //            ChangeCursor();
        //        //        }

        //        //        void OnReadGotoNext()
        //        //        {
        //        //            int nCurNum = m_pRule->GetCurrentNum();
        //        //            int nStoneCount = m_pRule->GetStoneCount();

        //        //            if (nCurNum > nStoneCount - 1)
        //        //                return;

        //        //            m_pRule->SetBoard(m_byReadIniBoard);
        //        //            m_pRule->ReadHistory(nCurNum + 1);

        //        //            PlayEM(SE_STONE, 1);
        //        //            UpdateStatusBar();
        //        //            ChangeCursor();
        //        //        }

        //        //        void OnReadGotoLast()
        //        //        {
        //        //            m_pRule->SetBoard(m_byReadIniBoard);

        //        //            int nStoneCount = m_pRule->GetStoneCount();
        //        //            m_pRule->ReadHistory(nStoneCount);

        //        //            UpdateStatusBar();
        //        //            ChangeCursor();
        //        //        }


        //        //        void DrawResult()
        //        //        {
        //        //        }
        //        //        void DrawGameMsg()
        //        //        {
        //        //        }

        void DrawLastMark()
        {
            removeAllRectObj();

            int nStatus = GameEngineInterface.DoSS_GetStatus();

            if ((nStatus != MBridge.SS_ST_EDIT_TERR) && (nStatus != MBridge.SS_ST_EDIT) && (nStatus != MBridge.SS_ST_NIGIRI))
            {
                int nStoneMark = Globals.g_OptionInfo.GetStoneMark();
                // nStoneMark 0: Show all numbers (handled in DrawStoneNumber)
                // nStoneMark 1: Show only last number (handled in DrawStoneNumber, no rect mark)
                // nStoneMark 2-10: Show different texture variants
                if (nStoneMark >= 2 && nStoneMark <= 10)
                {
                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }


            if ((nStatus == MBridge.SS_ST_EDIT) || (nStatus == MBridge.SS_ST_EDIT_TERR))
                return;
            int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();
            if (nCurNum < 1)
                return;

            MOVE move = new MOVE();
            GameEngineInterface.DoSS_GetKifuMove(nCurNum, ref move);
            int x = move.x;
            int y = move.y;
            int nLastStoneColor = move.nStoneColor;

            if (m_bReadState)
            {
                //nCurNum = GameEngineInterface.DoSS_GetCurrentNum();//m_pRule->GetCurrentNum();
                //m_pRule->GetStonePos(nCurNum, x, y);
            }

            if ((x >= m_nBoardSize) || (y >= m_nBoardSize) ||
                (x < 0) || (y < 0))
                return;

            //m_picLastMark.Draw(m_fStoneX[x], m_fStoneY[y]);

            GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                        .GetChild(y).GetChild(x).gameObject;

            Transform obj = findRectObjInStone(stone, m_nBoardSize);
            GameObject rectObj = null;
            if (obj != null)
            {
                rectObj = obj.gameObject;
                rectObj.SetActive(true);
            }
            else
            {
                rectObj = addRectObjInStone(stone, m_nBoardSize);
            }

            // Set texture based on nStoneMark value and last stone color
            if (rectObj != null)
            {
                int nStoneMark = Globals.g_OptionInfo.GetStoneMark();
                string textureName = GetFinalMarkTextureName(nStoneMark, m_nBoardSize, nLastStoneColor);
                
                // Get UISprite reference first
                UISprite uiSprite = rectObj.GetComponent<UISprite>();
                
                if (!string.IsNullOrEmpty(textureName))
                {
                    // Load texture from G_1 folder (try without extension first, then with .png)
                    Texture texture = Resources.Load<Texture>("G_1/" + textureName);
                    if (texture == null)
                    {
                        texture = Resources.Load<Texture>("G_1/" + textureName + ".png");
                    }
                    
                    if (texture != null)
                    {
                        // Disable UISprite if it exists (since we're using custom textures)
                        if (uiSprite != null)
                        {
                            uiSprite.enabled = false;
                        }
                        
                        // Try to find UITexture in children first (the rect object might have a child with UITexture)
                        UITexture uiTexture = rectObj.GetComponentInChildren<UITexture>();
                        if (uiTexture == null)
                        {
                            // If not found, get or add UITexture component to the rect object itself
                            uiTexture = rectObj.GetComponent<UITexture>();
                            if (uiTexture == null)
                            {
                                uiTexture = rectObj.AddComponent<UITexture>();
                            }
                        }
                        
                        if (uiTexture != null)
                        {
                            uiTexture.mainTexture = texture;
                            uiTexture.enabled = true;
                            
                            // Copy size and depth from UISprite if it exists
                            if (uiSprite != null)
                            {
                                uiTexture.width = uiSprite.width;
                                uiTexture.height = uiSprite.height;
                                uiTexture.depth = uiSprite.depth;
                                uiTexture.pivot = uiSprite.pivot;
                            }
                            
                            uiTexture.MakePixelPerfect();
                            uiTexture.MarkAsChanged();
                        }
                    }
                    else
                    {
                        // If texture failed to load, keep UISprite enabled as fallback
                        if (uiSprite != null)
                        {
                            uiSprite.enabled = true;
                        }
                    }
                }
                else
                {
                    // If textureName is empty (nStoneMark 0 or 1), ensure UISprite is disabled
                    if (uiSprite != null)
                    {
                        uiSprite.enabled = false;
                    }
                }
            }

        }
        string GetFinalMarkTextureName(int nStoneMark, int boardSize, int nStoneColor)
        {
            // nStoneMark 1: Show only last number (handled in DrawStoneNumber, return empty)
            if (nStoneMark == 1)
            {
                return ""; // Will be handled by DrawStoneNumber showing only last number
            }

            // Build board size string
            string boardSizeStr = boardSize.ToString();
            if (boardSize < 10)
            {
                boardSizeStr = "0" + boardSizeStr;
            }

            // Determine color suffix based on last stone color
            string colorSuffix = "";
            bool isBlack = (nStoneColor == Common.SS_BLACK);

            // Build texture name based on nStoneMark value
            switch (nStoneMark)
            {
                case 2:
                    // Show _1w for black, _1b for white
                    colorSuffix = isBlack ? "1w" : "1b";
                    break;
                case 3:
                    // Show _1y for black, _1b for white
                    colorSuffix = isBlack ? "1y" : "1b";
                    break;
                case 4:
                    // Show _1r for both
                    colorSuffix = "1r";
                    break;
                case 5:
                    // Show _2w for black, _2b for white
                    colorSuffix = isBlack ? "2w" : "2b";
                    break;
                case 6:
                    // Show _2y for black, _2b for white
                    colorSuffix = isBlack ? "2y" : "2b";
                    break;
                case 7:
                    // Show _2r for both
                    colorSuffix = "2r";
                    break;
                case 8:
                    // Show _3w for black, _3b for white
                    colorSuffix = isBlack ? "3w" : "3b";
                    break;
                case 9:
                    // Show _3y for black, _3b for white
                    colorSuffix = isBlack ? "3y" : "3b";
                    break;
                case 10:
                    // Show _3r for both
                    colorSuffix = "3r";
                    break;
                default:
                    return ""; // Unknown nStoneMark value
            }

            return "G1_stoneFinalMark" + boardSizeStr + "_" + colorSuffix;
        }
        GameObject addRectObjInStone(GameObject stone, int BoardSize)
        {
            GameObject areaObj = null;
            if (BoardSize == 9)
            {
                areaObj = NGUITools.AddChild(stone, stoneRect9);
                areaObj.transform.localPosition = stoneRect9.transform.localPosition;
            }
            else if (BoardSize == 13)
            {
                areaObj = NGUITools.AddChild(stone, stoneRect13);
                areaObj.transform.localPosition = stoneRect13.transform.localPosition;

            }
            else if (BoardSize == 19)
            {
                areaObj = NGUITools.AddChild(stone, stoneRect19);
                areaObj.transform.localPosition = stoneRect19.transform.localPosition;

            }
            return areaObj;
        }
        void removeAllRectObj()
        {
            for (int x = 0; x < m_nBoardSize; x++)
            {
                for (int y = 0; y < m_nBoardSize; y++)
                {
                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                       .GetChild(y).GetChild(x).gameObject;
                    Transform obj = findRectObjInStone(stone, m_nBoardSize);
                    if (obj != null)
                    {
                        obj.gameObject.SetActive(false);
                        //DestroyImmediate(obj.gameObject);
                    }
                       
                }
            }
        }
        Transform findRectObjInStone(GameObject stone, int BoardSize)
        {
            Transform obj = null;
            if (BoardSize == 9)
                obj = stone.transform.Find("LastRect9(Clone)");
            else if (BoardSize == 13)
                obj = stone.transform.Find("LastRect13(Clone)");
            else if (BoardSize == 19)
                obj = stone.transform.Find("LastRect19(Clone)");
            return obj;
        }
        void DrawStoneNumber()
        {
            removeAllNumberObj();

            int nStatus = GameEngineInterface.DoSS_GetStatus();
            int nStoneMark = Globals.g_OptionInfo.GetStoneMark();
            
            if ((nStatus != MBridge.SS_ST_EDIT_TERR) && (nStatus != MBridge.SS_ST_EDIT) && (nStatus != MBridge.SS_ST_NIGIRI))
            {
                if (nStoneMark == 0)   // show all stone numbers.
                {

                }
                else if (nStoneMark == 1)  // show only last number
                {

                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }
            if ((nStatus == MBridge.SS_ST_EDIT) ||
                (nStatus == MBridge.SS_ST_EDIT_TERR) ||
                (nStatus == MBridge.SS_ST_NIGIRI)
                )
                return;

            int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();
            if (nCurNum < 1)
                return;

            STONE_VIEW nViewMode = Globals.g_OptionInfo.GetStoneView();
            if (nStatus == MBridge.SS_ST_NIGIRI)
                nViewMode = STONE_VIEW.NORMAL_VIEW;
            if (m_bPreviewState) // is now preview state.
                nViewMode = STONE_VIEW.NORMAL_VIEW;
            if (nViewMode == STONE_VIEW.BLINDE_VIEW)
                return;

            byte[] myBoard = new byte[361];
            GameEngineInterface.DoSS_GetBoard(myBoard);
            
            // Determine the range of numbers to display
            int startNumber = nCurNum;
            int endNumber = 1;
            
            // If nStoneMark is 1, only show the last number
            if (nStoneMark == 1)
            {
                startNumber = nCurNum;
                endNumber = nCurNum;  // Only show the last number
            }
            // If nStoneMark is 0, show all numbers (current behavior)
            else
            {
                startNumber = nCurNum;
                endNumber = 1;
            }

            for (int nNumber = startNumber; nNumber >= endNumber; nNumber--)
            {
                MOVE move = new MOVE();
                GameEngineInterface.DoSS_GetKifuMove(nNumber, ref move);
                int x = move.x;
                int y = move.y;
                int byColor = (byte)move.nStoneColor;
                if (x < 0)
                    continue;
                if (x < 0 || x >= m_nBoardSize ||
                    y < 0 || y >= m_nBoardSize)
                    continue;
                if (myBoard[y * 19 + x] == 0)
                    continue;

                switch (nViewMode)
                {
                    case STONE_VIEW.BLACK_VIEW:
                        byColor = Common.SS_BLACK;
                        break;
                    case STONE_VIEW.WHITE_VIEW:
                        byColor = Common.SS_WHITE;
                        break;
                }
                byColor = (Common.SS_BLACK + Common.SS_WHITE) - byColor;

                // drawing.
                DrawOneStoneNumber(x, y, byColor, nNumber);
                myBoard[y * 19 + x] = 0;
            }
        }
        void removeAllNumberObj()
        {
            for (int x = 0; x < m_nBoardSize; x++)
            {
                for (int y = 0; y < m_nBoardSize; y++)
                {
                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                       .GetChild(y).GetChild(x).gameObject;
                    Transform obj = findNumberObjInStone(stone, m_nBoardSize);
                    if (obj != null)
                    {
                        obj.gameObject.SetActive(false);
                        //DestroyImmediate(obj.gameObject);
                    }
                }
            }
        }
        Transform findNumberObjInStone(GameObject stone, int BoardSize)
        {
            Transform obj = null;
            if (BoardSize == 9)
                obj = stone.transform.Find("Number9(Clone)");
            else if (BoardSize == 13)
                obj = stone.transform.Find("Number13(Clone)");
            else if (BoardSize == 19)
                obj = stone.transform.Find("Number19(Clone)");
            return obj;
        }
        GameObject addNumberObjInStone(GameObject stone, int BoardSize)
        {
            GameObject areaObj = null;
            if (BoardSize == 9)
            {
                areaObj = NGUITools.AddChild(stone, stoneNumber9);
                areaObj.transform.localPosition = stoneNumber9.transform.localPosition;
            }
            else if (BoardSize == 13)
            {
                areaObj = NGUITools.AddChild(stone, stoneNumber13);
                areaObj.transform.localPosition = stoneNumber13.transform.localPosition;
            }
            else if (BoardSize == 19)
            {
                areaObj = NGUITools.AddChild(stone, stoneNumber19);
                areaObj.transform.localPosition = stoneNumber19.transform.localPosition;
            }

            return areaObj;
        }
        void DrawOneStoneNumber(int x, int y, int byColor, int wStoneNumber)
        {
            GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                        .GetChild(y).GetChild(x).gameObject;

            Transform obj = findNumberObjInStone(stone, m_nBoardSize);
            if (obj != null)
            {
                obj.gameObject.SetActive(true);
                //DestroyImmediate(obj.gameObject);
            }
            else
            {
                GameObject numberObj = addNumberObjInStone(stone, m_nBoardSize);
                obj = numberObj.transform;


            }
            obj.gameObject.GetComponent<UILabel>().text = wStoneNumber.ToString();
            if (byBoard[y * 19 + x] == Common.SS_BLACK)
            {
                obj.gameObject.GetComponent<UILabel>().color = Color.white;
            }
            else
            {
                obj.gameObject.GetComponent<UILabel>().color = Color.black;
            }


            //float fPosX = m_fBoardX[x];
            //float fPosY = m_fBoardY[y];
            //int nColor = (byColor == Common.SS_BLACK ? 0x0 : 0xFFFFFF);

            //// get number width
            //int n = 1;
            //if (wStoneNumber < 10) n = 1;
            //else if (wStoneNumber < 100) n = 2;
            //else n = 3;

            //// adjust stone number
            //if (wStoneNumber <= 0) wStoneNumber = 1;
            //if (wStoneNumber >= 1000) wStoneNumber = 999;

            //WORD wNumber = wStoneNumber;
            //int nCurNum = 0;

            //// get font width
            //float nSpaceWidth = 0.0;
            //switch (m_nBoardSize)
            //{
            //    case SIZE9:
            //        nSpaceWidth = 0.0;
            //        break;
            //    case SIZE13:
            //        nSpaceWidth = 0.0;
            //        break;
            //    default:
            //    case SIZE19:
            //        nSpaceWidth = 0.0;
            //        break;
            //}
            //;

            //float nTextWidth = 0.0;
            //for (int i = 0; i < n; i++)
            //{
            //    nCurNum = wNumber % 10;
            //    wNumber /= 10;

            //    nTextWidth += m_txtKifuLength[nCurNum];
            //}
            //nTextWidth += nSpaceWidth * (float)(n - 1);

            //// drawing
            //float fStartX = fPosX + nTextWidth / 2.0 + m_ntxtKifuMargin / 2.0;
            //nCurNum = 0;
            //wNumber = wStoneNumber;
            //for (int i = 0; i < n; i++)
            //{
            //    nCurNum = wNumber % 10;
            //    wNumber /= 10;

            //    m_txtKifuNum[m_nFontID][nCurNum].SetColor(nColor);
            //    m_txtKifuNum[m_nFontID][nCurNum].SetRect(fStartX - m_txtKifuLength[nCurNum] / 2.0, fPosY, -1, -1, ALIGN_CC);
            //    m_txtKifuNum[m_nFontID][nCurNum].Draw();

            //    fStartX -= m_txtKifuLength[nCurNum];
            //    fStartX -= nSpaceWidth;
            //}
        }

        void DrawArea()
        {
            int nStatus = GameEngineInterface.DoSS_GetStatus();
            removeArea();
            if ((nStatus == MBridge.SS_ST_EDIT_TERR) || (IsAbleShowArea()) ||
               ((nStatus == MBridge.SS_ST_GAMEOVER) && (m_bShowArea)))
            {
                if ((!m_bReadState) && (nStatus != MBridge.SS_ST_REPLAY) && (nStatus != MBridge.SS_ST_AUTOPLAY) && (nStatus != MBridge.SS_ST_NONE))
                {

                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }
            

            int i, j;
            int nPosX, nPosY;

            //DBOARD byBoard;
            GameEngineInterface.DoSS_GetBoard(byBoard);
            //if (Globals.g_OptionInfo.IsShowJoseki() == Constants.TRUE)
            //    GetPJMark();

            //int nWidth = m_szBox.w;

            //CIntRect BoardRect[19][19];
            //for (i = 0; i<m_nBoardSize; i++)
            //{
            //    for (j = 0; j<m_nBoardSize; j++)
            //    {
            //    	BoardRect[i][j].left = (int) m_fBoardX[j] - nWidth / 2;
            //    	BoardRect[i][j].top = (int) m_fBoardY[i] - nWidth / 2;

            //    	if ((i >= m_nBoardSize - 1) && (j >= m_nBoardSize - 1) )
            //    	{
            //    		BoardRect[i][j].right = BoardRect[i][j].left + nWidth;
            //    		BoardRect[i][j].bottom = BoardRect[i][j].top + nWidth;
            //    	}
            //    	else if (i >= m_nBoardSize - 1)
            //    	{
            //    		BoardRect[i][j].right = (int) m_fBoardX[j + 1] - nWidth / 2;
            //    		BoardRect[i][j].bottom = BoardRect[i][j].top + nWidth;
            //    	}
            //    	else if (j >= m_nBoardSize - 1)
            //    	{
            //    		BoardRect[i][j].right = BoardRect[i][j].left + nWidth;
            //    		BoardRect[i][j].bottom = (int) m_fBoardY[i + 1] - nWidth / 2;
            //    	}
            //    	else
            //    	{
            //    		BoardRect[i][j].right = (int) m_fBoardX[j + 1] - nWidth / 2;
            //    		BoardRect[i][j].bottom = (int) m_fBoardY[i + 1] - nWidth / 2;
            //    	}
            //    }
            //}

            for (i = 0; i < m_nBoardSize; i++)
            {
                for (j = 0; j < m_nBoardSize; j++)
                {
                    byte byStone = m_byArea[i * 19 + j];
                    if (byStone == 0)
                        continue;
                    if (byStone == byBoard[i * 19 + j])
                        continue;

                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                        .GetChild(i).GetChild(j).gameObject;

                    Transform obj = findAreaObjInStone(stone, m_nBoardSize);
                    if (obj != null)
                    {
                        obj.gameObject.SetActive(true);
                        //DestroyImmediate(obj.gameObject);
                        
                        // Ensure existing area objects have the correct size
                        UITexture uiTexture = obj.gameObject.GetComponent<UITexture>();
                        if (uiTexture != null)
                        {
                            if (m_nBoardSize == 13)
                            {
                                uiTexture.width = 75;
                                uiTexture.height = 75;
                                uiTexture.MarkAsChanged();
                            }
                            else if (m_nBoardSize == 19)
                            {
                                uiTexture.width = 53;
                                uiTexture.height = 53;
                                uiTexture.MarkAsChanged();
                            }
                        }
                    }
                    else
                    {
                        GameObject areaObj = addAreaObjInStone(stone, m_nBoardSize);
                        obj = areaObj.transform;
                    }

                    if (byStone == Common.SS_BLACK)
                    {
                        obj.gameObject.GetComponent<UITexture>().color = new Color(0, 0, 0, 0.5f);
                        //areaObj.GetComponent<UISprite>().spriteName = "black_rect";
                    }
                    else if (byStone == Common.SS_WHITE)
                    {
                        obj.gameObject.GetComponent<UITexture>().color = new Color(1, 1, 1, 0.5f);
                        //areaObj.GetComponent<UISprite>().spriteName = "white_rect";
                    }
                    //if (byStone == Common.SS_WHITE)
                    //{
                    //    m_WAreaMark.SetRect(BoardRect[i][j].left, BoardRect[i][j].top, BoardRect[i][j].Width(), BoardRect[i][j].Height());
                    //    m_WAreaMark.Draw();
                    //}
                    //else
                    //{
                    //    m_BAreaMark.SetRect(BoardRect[i][j].left, BoardRect[i][j].top, BoardRect[i][j].Width(), BoardRect[i][j].Height());
                    //    m_BAreaMark.Draw();
                    //}
                }
            }
        }
        GameObject addAreaObjInStone(GameObject stone, int BoardSize)
        {
            GameObject areaObj = null;
            if (BoardSize == 9)
            {
                areaObj = NGUITools.AddChild(stone, area9Obj);
                areaObj.transform.localPosition = area9Obj.transform.localPosition;
            }
            else if (BoardSize == 13)
            {
                areaObj = NGUITools.AddChild(stone, area13Obj);
                areaObj.transform.localPosition = area13Obj.transform.localPosition;
                
                // Set UITexture size to 75x75 (increased from 74x74)
                UITexture uiTexture = areaObj.GetComponent<UITexture>();
                if (uiTexture != null)
                {
                    uiTexture.width = 75;
                    uiTexture.height = 75;
                    uiTexture.MarkAsChanged();
                }
            }
            else if (BoardSize == 19)
            {
                areaObj = NGUITools.AddChild(stone, area19Obj);
                areaObj.transform.localPosition = area19Obj.transform.localPosition;
                
                // Set UITexture size to 53x53 (increased from 52x52)
                UITexture uiTexture = areaObj.GetComponent<UITexture>();
                if (uiTexture != null)
                {
                    uiTexture.width = 53;
                    uiTexture.height = 53;
                    uiTexture.MarkAsChanged();
                }
            }
            return areaObj;
        }
        void removeArea()
        {
            for (int x = 0; x < m_nBoardSize; x++)
            {
                for (int y = 0; y < m_nBoardSize; y++)
                {
                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                       .GetChild(y).GetChild(x).gameObject;
                    Transform obj = findAreaObjInStone(stone, m_nBoardSize);
                    if (obj != null)
                    {
                        obj.gameObject.SetActive(false);
                        //DestroyImmediate(obj.gameObject);
                    }
                }
            }
        }
        Transform findAreaObjInStone(GameObject stone, int BoardSize)
        {
            Transform obj = null;
            if (BoardSize == 9)
                obj = stone.transform.Find("area_stone9(Clone)");
            else if (BoardSize == 13)
                obj = stone.transform.Find("area_stone13(Clone)");
            else if (BoardSize == 19)
                obj = stone.transform.Find("area_stone19(Clone)");
            return obj;
        }
        void GetPJMark()
        {
            if (m_bShowHint)
                return;
            //< lus pair game
            //if (m_bPairThink)
            //    return;
            //>
            if (m_nOtherSelecting == 3)
                return;

            // Get P-J Mark status to [ g_pView->m_byMarkBoard ].
            int PCount = 0, JCount = 0;
            int[] pwPMoves = new int[80];
            int[] pwJMoves = new int[80];

            for(int i = 0; i < 80; i++)
            {
                pwPMoves[i] = 0;
                pwJMoves[i] = 0;
            }
            GameEngineInterface.DoSS_GetPJMoves(ref PCount, pwPMoves, ref JCount, pwJMoves);
            GetMarkBoard(PCount, pwPMoves, JCount, pwJMoves);
        }

        void GetMarkBoard(int PCount, int[] pwPMoves, int JCount, int[] pwJMoves)
        {
            int x, y;
            for (int i = 0; i < m_byMarkBoard.Length; i++)
                m_byMarkBoard[i] = 0;
            if (GameEngineInterface.DoSS_GetBoardSize() != Common.SIZE19)
                return;
            for (int i = 0; i < PCount; i++)
            {
                y = pwPMoves[i] >> 8;
                x = pwPMoves[i] & 0xff;
                m_byMarkBoard[y * 19 + x] = 2;
            }
            for (int i = 0; i < JCount; i++)
            {
                y = pwJMoves[i] >> 8;
                x = pwJMoves[i] & 0xff;
                m_byMarkBoard[y * 19 + x] |= 1;
            }
        }

        void DrawPJMark()
        {
            removeAllJonsokObj();

            int nStatus = GameEngineInterface.DoSS_GetStatus();

            if ((Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT) &&
               (nStatus != MBridge.SS_ST_EDIT) &&
               (Globals.g_OptionInfo.IsShowJoseki() == Constants.TRUE) &&
               (Globals.g_OptionInfo.GetStoneView() != STONE_VIEW.BLINDE_VIEW))
            {
                if (nStatus == MBridge.SS_ST_PLAY)
                {
                    //
                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }


            if (nStatus == MBridge.SS_ST_EDIT_TERR)
                return;

            if (m_nBoardSize != Common.SIZE19) return;

            int nTurn = GameEngineInterface.DoSS_GetTurn();
            if ((nTurn != Common.SS_WHITE) && (nTurn != Common.SS_BLACK))
                return;

            GetPJMark();

            BOOL bCurBlack = (nTurn == Common.SS_BLACK);

            //CGxtPicture* pImg = NULL;
            for (int y = 0; y < m_nBoardSize; y++)
            {
                for (int x = 0; x < m_nBoardSize; x++)
                {
                    int nImgID = 0;
                    byte byMark = m_byMarkBoard[y * 19 + x];
                    if ((byMark & 0x01) != 0 && bCurBlack) nImgID = 1;
                    if ((byMark & 0x01) != 0 && !bCurBlack) nImgID = 2;
                    if ((byMark & 0x02) != 0 && bCurBlack) nImgID = 1;
                    if ((byMark & 0x02) != 0 && !bCurBlack) nImgID = 2;
                    if (nImgID == 0)
                        continue;

                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                       .GetChild(y).GetChild(x).gameObject;
                    GameObject jonsokObj = NGUITools.AddChild(stone, jongsok19);
                    jonsokObj.transform.localPosition = jongsok19.transform.localPosition;
                    if (nImgID == 1)
                        jonsokObj.GetComponent<UITexture>().mainTexture = BoardObjTextures[12];// "G1_jousekiB";
                    else if (nImgID == 2)
                        jonsokObj.GetComponent<UITexture>().mainTexture = BoardObjTextures[13];// "G1_jousekiW";
                    //switch (nImgID)
                    //{
                    //    case 1:
                    //        pImg = &m_picBJMark;
                    //        break;
                    //    case 2:
                    //        pImg = &m_picWJMark;
                    //        break;

                    //    default:
                    //        pImg = NULL;
                    //        break;
                    //}


                    //if (pImg != NULL)
                    //    pImg->Draw(m_fStoneX[x], m_fStoneY[y]);
                }
            }
        }
        void removeAllJonsokObj()
        {
            if (m_nBoardSize != 19)
                return;
            for (int x = 0; x < m_nBoardSize; x++)
            {
                for (int y = 0; y < m_nBoardSize; y++)
                {
                    GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                       .GetChild(y).GetChild(x).gameObject;
                    Transform obj = null;
                    obj = stone.transform.Find("Jongsok19(Clone)");
                    if (obj != null)
                        DestroyImmediate(obj.gameObject);
                }
            }
        }

        //        //void ProcKeyInEdit(u16 key)
        //        //{

        //        //}

        //        //void OnExitFromBoardEdit_GameWindow()
        //        //{

        //        //}

        //        //void OnExitFromBoardEdit_EditWindow()
        //        //{

        //        //}

        //        //void PlaceEditStone()
        //        //{
        //        //    int x = m_ptCursor.x;
        //        //    int y = m_ptCursor.y;

        //        //    DBOARD byBoard;
        //        //    m_pEditEngine->GetBoard(byBoard);

        //        //    if (m_nEditMode == BEM_REMOVE)
        //        //    {
        //        //        if (byBoard[y][x] != 0)
        //        //        {
        //        //            byBoard[y][x] = 0;

        //        //            PlayEM(SE_CANCEL);
        //        //            m_pEditEngine->SetBoard(byBoard, m_nBoardSize);
        //        //        }
        //        //        return;
        //        //    }

        //        //    int nPreStone = 0;

        //        //    if (byBoard[y][x] != 0)
        //        //    {
        //        //        nPreStone = 1;

        //        //        byBoard[y][x] = 0;
        //        //        m_pEditEngine->SetBoard(byBoard, m_nBoardSize);
        //        //    }

        //        //    MOVE move;
        //        //    move.x = (short)x;
        //        //    move.y = (short)y;
        //        //    move.nTime = 0;
        //        //    move.nStoneColor = (u8)m_nCurEditStone;
        //        //    move.nStoneNum = 0;
        //        //    move.nDeadCount = 0;


        //        //    int nret = m_pEditEngine->PlaceStone(x, y, m_nCurEditStone);

        //        //    if (nret >= SS_OK)
        //        //    {
        //        //        // Play EM
        //        //        PlayEM(SE_STONE, 1);

        //        //        if (m_nEditMode == BEM_BLACKWHITE)
        //        //            m_nCurEditStone = 3 - m_nCurEditStone;
        //        //        ChangeCursor();
        //        //    }
        //        //    else if (nPreStone)
        //        //    {
        //        //    }
        //        //}

        //        //void OnBoardedit()
        //        //{
        //        //    m_nPreStatus = g_pSS_Interface->SS_GetStatus(); //Added by hrh 2009-1228

        //        //    EndTimers();

        //        //    DBOARD byBoard;
        //        //    g_pSS_Interface->SS_GetBoard(byBoard);
        //        //    m_pEditEngine->SetBoard(byBoard, m_nBoardSize);

        //        //    g_pSS_Interface->SS_OnEditBoard();

        //        //    m_bIsEdited = Constants.TRUE;


        //        //    m_nEditMode = BEM_BLACK;
        //        //    m_nCurEditStone = Common.SS_BLACK;

        //        //    m_Time = 0;

        //        //    ChangeCursor();
        //        //    UpdateGameMsg();
        //        //    SetStatusBar(STB_EDIT);
        //        //    UpdateWindow();
        //        //}

        //        //void OnBoardeditend(BOOL bAccept)
        //        //{
        //        //    if (bAccept)
        //        //    {
        //        //        DBOARD byBoard;
        //        //        m_pEditEngine->GetBoard(byBoard);
        //        //        g_pSS_Interface->SS_SetIniBoard(byBoard);
        //        //        g_pSS_Interface->SS_ExitEditBoard(SS_ACCEPT);
        //        //        m_nCurNum = 0;
        //        //        g_pSS_Interface->SS_SetTurn(Common.SS_BLACK);
        //        //        return;
        //        //    }
        //        //    else
        //        //    {
        //        //        g_pSS_Interface->SS_ExitEditBoard(SS_NOACCEPT);
        //        //    }
        //        //}

        //        //void ProcKeyInDisplayArea(u16 key)
        //        //{

        //        //}

        void ProcKeyInEditArea(KEYS key)
        {
            //if (IsExGameMode())
            //{
            //    if (key != KEY_CIRCLE)
            //        return;
            //}

            if (key == KEYS.LEFT)//key & KEY_LEFT)
            {
                DecCursorX();
            }
            if (key == KEYS.RIGHT)//key & KEY_RIGHT)
            {
                IncCursorX();
            }
            if (key == KEYS.UP)//key & KEY_UP)
            {
                DecCursorY();
            }
            if (key == KEYS.DOWN)//key & KEY_DOWN)
            {
                IncCursorY();
            }

        }

        //        //void ProcKeyInKEdit(u16 key)
        //        //{

        //        //}

        //        //void PlaceKEditStone(int nEdit)
        //        //{
        //        //    int x = m_ptCursor.x;
        //        //    int y = m_ptCursor.y;

        //        //    BOOL bRet;

        //        //    DBOARD byMark;
        //        //    g_pSS_Interface->SS_GetMarkBoard(byMark);

        //        //    if (nEdit < 0)
        //        //    {
        //        //        bRet = g_pSS_Interface->SS_PlaceKEdit(x, y, -1);
        //        //    }
        //        //    else if ((byMark[y][x] == nEdit + 1) && (nEdit < KEDIT_LT))
        //        //    {
        //        //        bRet = g_pSS_Interface->SS_PlaceKEdit(x, y, -1);
        //        //    }
        //        //    else if ((byMark[y][x] >= KEDIT_LT + 1) && (nEdit == KEDIT_LT))
        //        //    {
        //        //        int nLetter = byMark[y][x] - KEDIT_LT - 1;
        //        //        if (nLetter > 3)
        //        //            bRet = g_pSS_Interface->SS_PlaceKEdit(x, y, -1);
        //        //        else
        //        //            bRet = g_pSS_Interface->SS_PlaceKEdit(x, y, byMark[y][x]);
        //        //    }
        //        //    else
        //        //        bRet = g_pSS_Interface->SS_PlaceKEdit(x, y, nEdit);
        //        //    if (!bRet)
        //        //    {
        //        //        DispMessage(IDS_KEDIT_OVER, MB_OK);
        //        //        return;
        //        //    }

        //        //    UpdateMark();
        //        //}

        //        //void ProcKeyInReplay(u16 key)
        //        //{

        //        //}

        //        //void ProcKeyInKifuPreview(u16 key)
        //        //{

        //        //}

        //        //void ProcKeyInAutoPlay(u16 key)
        //        //{

        //        //}

        //        //void OnKifuEdit()
        //        //{
        //        //    m_bKifuEdit = Constants.TRUE;


        //        //    g_pSS_Interface->SS_StartKifuEdit();

        //        //    ChangeCursor();
        //        //}

        void OnKifuEditEnd(BOOL bAccept)
        {
            m_bKifuEdit = Constants.FALSE;
            GameEngineInterface.DoSS_EndKifuEdit(bAccept == true?1:0);

            if (bAccept)
                GameEngineInterface.DoSetModifiedFlag(1/*Constants.TRUE*/);

            ChangeCursor();//따져보아야 한다.
        }

        void OnMenu()//메뉴 뛰우는 함수
        {
            //AutoBoardZoomOut();

            SoundManager.ME.StopEM(0);
            SoundManager.ME.StopEM(1);
            //m_bStop5Beep = Constants.TRUE;

            int nState = GameEngineInterface.DoSS_GetStatus();
            GAME_MODE gameMode = Globals.g_UserInfo.GetGameMode();
            GAME_MENU_TYPE menuType = GAME_MENU_TYPE.GAME_MENU_PLAY;

            switch (nState)
            {
                case 4:// MBridge.SS_ST_PLAY:
                    if (((int)gameMode & (int)GAME_MODE.MODE_KIFU_INPUT) != 0)
                        menuType = GAME_MENU_TYPE.GAME_MENU_INPUT;//기보입력모드일때 메뉴
                    //else if (IsExGameMode())
                    //    menuType = GAME_MENU_EXPLAY;
                    else
                        menuType = GAME_MENU_TYPE.GAME_MENU_PLAY;//일반play일때 메뉴
                    break;
                case 1:// MBridge.SS_ST_REPLAY:
                case 40:// MBridge.SS_ST_AUTOPLAY:
                    if (((int)gameMode & (int)GAME_MODE.MODE_KIFU_INPUT) != 0)
                        menuType = GAME_MENU_TYPE.GAME_MENU_REINPUT;
                    //else if (IsExGameMode())
                    //    return;
                    else
                        menuType = GAME_MENU_TYPE.GAME_MENU_REPLAY;//일반 play에서 승패후 기보열람화면에서의 메뉴
                    break;
                default: break;
            }

            //SoundManager.ME.PlayEM(SND_EFFECT.SE_MENUOPEN);
            PopupMenus[(int)menuType].SetActive(true);
            PopupMenus[(int)menuType].GetComponent<PopupMenuManager>().showMenu(menuType);

            //int nRet = AfxPopupMenu_Game(&m_lytGameMenu, &m_t2gGameMenu, menuType, 0);
            ////nRet에 어느 메뉴 아이텀이 눌리웠는가를 돌려준다.
            //switch (menuType)
            //{
            //    case GAME_MENU_PLAY:
            //        OnMenuPlay(nRet);
            //        break;
            //    case GAME_MENU_REPLAY:
            //        OnMenuRePlay(nRet);
            //        break;
            //    case GAME_MENU_INPUT:
            //        OnMenuKifuInput(nRet);
            //        break;
            //    case GAME_MENU_REINPUT:
            //        OnMenuReInput(nRet);
            //        break;
            //    case GAME_MENU_EXPLAY:
            //        OnMenuExPlay(nRet);
            //        break;
            //}
        }
        public void PopupMenu_Callback(int result, GAME_MENU_TYPE menuType)
        {
            int nRet = result;
            switch (menuType)
            {
                case GAME_MENU_TYPE.GAME_MENU_PLAY:
                    StartCoroutine(OnMenuPlay(nRet));
                    break;
                case GAME_MENU_TYPE.GAME_MENU_REPLAY:
                    StartCoroutine(OnMenuRePlay(nRet));
                    break;
                case GAME_MENU_TYPE.GAME_MENU_INPUT:
                    StartCoroutine(OnMenuKifuInput(nRet));
                    break;
                case GAME_MENU_TYPE.GAME_MENU_REINPUT:
                    StartCoroutine(OnMenuReInput(nRet));
                    break;
                //case GAME_MENU_TYPE.GAME_MENU_EXPLAY:
                //    //OnMenuExPlay(nRet);
                //    break;
            }
        }
        IEnumerator OnMenuPlay(int nSel)
        {
            switch (nSel)
            {
                case (int)GAME_MENU_ITEMS.ID_MENU_CLOSE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                    //if (m_nOtherSelecting == 3)
                    //    StopOtherSelectTimerEx();
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_RESIGN:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                    if (GameEngineInterface.DoSS_IsThinking() == 1)
                        break;
                    StopHint();
                    MessageControl.OnShowWindow(IDS_ASK_TORYO, MESSAGE_TYPE.MSG_TYPE_YN, Common.MSG_ID_MENU_TORYO, this);

                    //if (AfxMessageBox(IDS_ASK_TORYO, MB_YESNO, IDNO) == IDYES)
                    //{
                    //    //if (IsAppExit())
                    //    //    return;
                    //    int nWho = 0;
                    //    if (!Globals.IsCpuGame())
                    //    {
                    //        nWho = MM_GetTurnPlayer();
                    //    }
                    //    ProcGameOver(ENDING_TYPES.ENDING_TORYO, nWho);   // Toryo, player1.
                    //}
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_SAVE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    //if (m_nOtherSelecting == 3)
                    //    StopOtherSelectTimerEx();
                    StartCoroutine(SaveKifuWnd());
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_OPTION:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    {
                        //if (m_nOtherSelecting == 3)
                        //    StopOtherSelectTimerEx();
                        if (m_HintMove.nHintColor != Common.SS_NONE)
                        {
                            if (Coroutine_GameTimerProc_TE_HINT != null)
                                StopCoroutine(Coroutine_GameTimerProc_TE_HINT); //KillTimer(TE_HINT);
                            m_nHintCount = 0;
                        }

                        int nBGBackType = Globals.g_OptionInfo.GetPlayBGType();
                        int nBGMBack = Globals.g_OptionInfo.GetPlayBGM();

                        //이부문에서 옵션창에서 돌아올떄까지 블럭 먹는다. ㅎㅎㅎ 이렇게 해도 일없겠는지..
                        //SwitchWindow(WND_OPTION);
                        Block_Window_Flag = MBridge.CALLBACK_BLOCK_START;
                        StartCoroutine(SwitchWindow(WND_LIST.WND_OPTION));
                        while (true)
                        {
                            yield return new WaitForSeconds(0.01f);
                            if (Block_Window_Flag == MBridge.CALLBACK_BLOCK_END)
                                break;
                        }

                        if (Globals.g_OptionInfo.GetPlayBGType() != nBGBackType)
                        {
                            if (Globals.g_OptionInfo.GetPlayBGType() == 0)
                                m_nBGIndex = (int)(Globals.GetTickCount() % 3);
                            else
                                m_nBGIndex = Globals.g_OptionInfo.GetPlayBGType() - 1;
                            if (m_nBGIndex < 0) m_nBGIndex = 0;
                            if (m_nBGIndex > 2) m_nBGIndex = 2;
                            BGObj.GetComponent<UITexture>().mainTexture = BGTextures[m_nBGIndex];
                        }

                        if (Globals.g_OptionInfo.GetPlayBGM() != nBGMBack)
                        {
                            m_nBgmType = Globals.g_OptionInfo.GetPlayBGM();
                            if (m_nBgmType < 0) m_nBgmType = 0;
                            if (m_nBgmType == 0)
                                m_nBgmType = (int)(Globals.GetTickCount() % 3 + 1);

                            SoundManager.ME.StopBGM();
                            if (m_nBgmType != 4)
                            {
                                PlayBGM_ByState();
                            }
                        }

                        if (m_HintMove.nHintColor != Common.SS_NONE)
                        {
                            if (Coroutine_GameTimerProc_TE_HINT != null)
                                StopCoroutine(Coroutine_GameTimerProc_TE_HINT); //KillTimer(TE_HINT);
                            Coroutine_GameTimerProc_TE_HINT = StartCoroutine(GameTimerProc_TE_HINT(TE_HINT, 0.5f)); //SetTimer(TE_HINT, 500);
                            m_nHintCount = 0;
                        }
                        UpdateWindow();//csc 보드판을 갱신한다.
                    }
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_2TITLE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    if (GameEngineInterface.DoSS_IsThinking() == 1)
                        break;
                    MessageControl.OnShowWindow(IDS_ASK_EXIT, MESSAGE_TYPE.MSG_TYPE_YN, Common.MSG_ID_MENU_EXIT, this);

                    //if (AfxMessageBox(IDS_ASK_EXIT, MB_YESNO, IDNO) == IDYES)
                    //    Destroy(WND_MAINMENU);
                    break;
                default:
                    break;
            }
        }
        IEnumerator OnMenuRePlay(int nSel)
        {
            int nState = GameEngineInterface.DoSS_GetStatus();
            if (nState == MBridge.SS_ST_AUTOPLAY)
                OnAutoplaystop();
            switch (nSel)
            {
                case (int)GAME_MENU_ITEMS.ID_MENU_CLOSE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);

                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_RESTART:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    if (m_bKifuEdit)
                        OnKifuEditEnd(Constants.TRUE);
                    StartCoroutine(ProcRestart_InReplay());
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_SAVE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    StartCoroutine(SaveKifuWnd());

                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_OPTION:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    {
                        int nBGBackType = Globals.g_OptionInfo.GetPlayBGType();
                        int nBGMBack = Globals.g_OptionInfo.GetPlayBGM();

                        //이부문에서 옵션창에서 돌아올떄까지 블럭 먹는다. ㅎㅎㅎ 이렇게 해도 일없겠는지...
                        //SwitchWindow(WND_OPTION);
                        Block_Window_Flag = MBridge.CALLBACK_BLOCK_START;
                        StartCoroutine(SwitchWindow(WND_LIST.WND_OPTION));
                        while (true)
                        {
                            yield return new WaitForSeconds(0.01f);
                            if (Block_Window_Flag == MBridge.CALLBACK_BLOCK_END)
                                break;
                        }

                        if (Globals.g_OptionInfo.GetPlayBGType() != nBGBackType)
                        {
                            if (Globals.g_OptionInfo.GetPlayBGType() == 0)
                                m_nBGIndex = (int)(Globals.GetTickCount() % 3);
                            else
                                m_nBGIndex = Globals.g_OptionInfo.GetPlayBGType() - 1;
                            if (m_nBGIndex < 0) m_nBGIndex = 0;
                            if (m_nBGIndex > 2) m_nBGIndex = 2;
                            BGObj.GetComponent<UITexture>().mainTexture = BGTextures[m_nBGIndex];

                        }

                        if (Globals.g_OptionInfo.GetPlayBGM() != nBGMBack)
                        {
                            m_nBgmType = Globals.g_OptionInfo.GetPlayBGM();
                            if (m_nBgmType < 0) m_nBgmType = 0;
                            if (m_nBgmType == 0)
                                m_nBgmType = (int)(Globals.GetTickCount() % 3 + 1);

                            SoundManager.ME.StopBGM();
                            if (m_nBgmType != 4)
                            {
                                PlayBGM_ByState();
                            }
                        }
                        UpdateWindow();//csc 보드판을 갱신한다.
                    }
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_2TITLE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    MessageControl.OnShowWindow(IDS_ASK_EXIT, MESSAGE_TYPE.MSG_TYPE_YN, Common.MSG_ID_MENU_EXIT, this);
                    //if (AfxMessageBox(IDS_ASK_EXIT, MB_YESNO, IDNO) == IDYES)
                    //    Destroy(WND_MAINMENU);
                    break;
                default:
                    break;
            }
        }
        IEnumerator OnMenuKifuInput(int nSel)
        {
            switch (nSel)
            {
                case (int)GAME_MENU_ITEMS.ID_MENU_CLOSE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);

                    Stop1();
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_INPUTEND:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    Stop1();
                    StartCoroutine(ProcOnInputEnd());
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_SAVE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    Stop1();
                    StartCoroutine(SaveKifuWnd());

                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_OPTION:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    {
                        Stop1();
                        int nBGBackType = Globals.g_OptionInfo.GetPlayBGType();
                        int nBGMBack = Globals.g_OptionInfo.GetPlayBGM();

                        //SwitchWindow(WND_OPTION);
                        //이부문에서 옵션창에서 돌아올떄까지 블럭 먹는다. ㅎㅎㅎ 이렇게 해도 일없겠는지...
                        //SwitchWindow(WND_OPTION);
                        Block_Window_Flag = MBridge.CALLBACK_BLOCK_START;
                        StartCoroutine(SwitchWindow(WND_LIST.WND_OPTION));
                        while (true)
                        {
                            yield return new WaitForSeconds(0.01f);
                            if (Block_Window_Flag == MBridge.CALLBACK_BLOCK_END)
                                break;
                        }

                        if (Globals.g_OptionInfo.GetPlayBGType() != nBGBackType)
                        {
                            if (Globals.g_OptionInfo.GetPlayBGType() == 0)
                                m_nBGIndex = (int)(Globals.GetTickCount() % 3);
                            else
                                m_nBGIndex = Globals.g_OptionInfo.GetPlayBGType() - 1;
                            if (m_nBGIndex < 0) m_nBGIndex = 0;
                            if (m_nBGIndex > 2) m_nBGIndex = 2;
                            BGObj.GetComponent<UITexture>().mainTexture = BGTextures[m_nBGIndex];

                        }

                        if (Globals.g_OptionInfo.GetPlayBGM() != nBGMBack)
                        {
                            m_nBgmType = Globals.g_OptionInfo.GetPlayBGM();
                            if (m_nBgmType < 0) m_nBgmType = 0;
                            if (m_nBgmType == 0)
                                m_nBgmType = (int)(Globals.GetTickCount() % 3 + 1);

                            SoundManager.ME.StopBGM();
                            if (m_nBgmType != 4)
                            {
                                PlayBGM_ByState();
                            }
                        }
                        UpdateWindow();//csc 보드판을 갱신한다.
                    }
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_2TITLE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    MessageControl.OnShowWindow(IDS_ASK_EXIT, MESSAGE_TYPE.MSG_TYPE_YN, Common.MSG_ID_MENU_EXIT, this);
                    //if (AfxMessageBox(IDS_ASK_EXIT, MB_YESNO, IDNO) == IDYES)
                    //    Destroy(WND_MAINMENU);
                    break;
                default:
                    break;
            }
        }
        IEnumerator OnMenuReInput(int nSel)
        {
            switch (nSel)
            {
                case (int)GAME_MENU_ITEMS.ID_MENU_CLOSE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);

                    Stop1();
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_REINPUT:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    if (m_bKifuEdit)
                        OnKifuEditEnd(Constants.TRUE);
                    StartCoroutine(ProcRestart_InReplay());
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_SAVE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    Stop1();
                    StartCoroutine(SaveKifuWnd());

                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_OPTION:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    {
                        Stop1();
                        int nBGBackType = Globals.g_OptionInfo.GetPlayBGType();
                        int nBGMBack = Globals.g_OptionInfo.GetPlayBGM();

                        //SwitchWindow(WND_OPTION);
                        //이부문에서 옵션창에서 돌아올떄까지 블럭 먹는다. ㅎㅎㅎ 이렇게 해도 일없겠는지...
                        //SwitchWindow(WND_OPTION);
                        Block_Window_Flag = MBridge.CALLBACK_BLOCK_START;
                        StartCoroutine(SwitchWindow(WND_LIST.WND_OPTION));
                        while (true)
                        {
                            yield return new WaitForSeconds(0.01f);
                            if (Block_Window_Flag == MBridge.CALLBACK_BLOCK_END)
                                break;
                        }


                        if (Globals.g_OptionInfo.GetPlayBGType() != nBGBackType)
                        {
                            if (Globals.g_OptionInfo.GetPlayBGType() == 0)
                                m_nBGIndex = (int)(Globals.GetTickCount() % 3);
                            else
                                m_nBGIndex = Globals.g_OptionInfo.GetPlayBGType() - 1;
                            if (m_nBGIndex < 0) m_nBGIndex = 0;
                            if (m_nBGIndex > 2) m_nBGIndex = 2;
                            BGObj.GetComponent<UITexture>().mainTexture = BGTextures[m_nBGIndex];

                        }

                        if (Globals.g_OptionInfo.GetPlayBGM() != nBGMBack)
                        {
                            m_nBgmType = Globals.g_OptionInfo.GetPlayBGM();
                            if (m_nBgmType < 0) m_nBgmType = 0;
                            if (m_nBgmType == 0)
                                m_nBgmType = (int)(Globals.GetTickCount() % 3 + 1);

                            SoundManager.ME.StopBGM();
                            if (m_nBgmType != 4)
                            {
                                PlayBGM_ByState();
                            }
                        }
                        UpdateWindow();//csc 보드판을 갱신한다.
                    }
                    break;
                case (int)GAME_MENU_ITEMS.ID_MENU_2TITLE:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                    MessageControl.OnShowWindow(IDS_ASK_EXIT, MESSAGE_TYPE.MSG_TYPE_YN, Common.MSG_ID_MENU_EXIT, this);
                    //if (AfxMessageBox(IDS_ASK_EXIT, MB_YESNO, IDNO) == IDYES)
                    //    Destroy(WND_MAINMENU);
                    break;
                default:
                    break;
            }
        }
        //        void OnMenuExPlay(int nSel)
        //        {
        //            //switch (nSel)
        //            //{
        //            //    case CGameMenu::ID_MENU_CLOSE:
        //            //        if (m_nOtherSelecting == 3)
        //            //            StopOtherSelectTimerEx();
        //            //        break;
        //            //    case CGameMenu::ID_MENU_RESIGN:
        //            //        if (g_pSS_Interface->SS_IsThinking())
        //            //            break;
        //            //        StopHint();
        //            //        if (AfxMessageBox(IDS_ASK_TORYO, MB_YESNO, IDNO) == IDYES)
        //            //        {
        //            //            if (IsAppExit())
        //            //                return;
        //            //            int nWho = 0;
        //            //            if (!Globals.IsCpuGame())
        //            //            {
        //            //                nWho = MM_GetTurnPlayer();
        //            //            }
        //            //            ProcGameOver(ENDING_TYPES.ENDING_TORYO, nWho);   // Toryo, player1.
        //            //        }
        //            //        break;
        //            //    case CGameMenu::ID_MENU_PAUSE:
        //            //        OnExGamePause();
        //            //        break;
        //            //    case CGameMenu::ID_MENU_OPTION:
        //            //        {
        //            //            if (m_nOtherSelecting == 3)
        //            //                StopOtherSelectTimerEx();
        //            //            if (m_HintMove.nHintColor != SS_NONE)
        //            //            {
        //            //                KillTimer(TE_HINT);
        //            //                m_nHintCount = 0;
        //            //            }

        //            //            int nBGBackType = Globals.g_OptionInfo.GetPlayBGType();
        //            //            int nBGMBack = Globals.g_OptionInfo.GetPlayBGM();
        //            //            SwitchWindow(WND_OPTION);

        //            //            if (Globals.g_OptionInfo.GetPlayBGType() != nBGBackType)
        //            //            {
        //            //                if (Globals.g_OptionInfo.GetPlayBGType() == 0)
        //            //                    m_nBGIndex = GetTickCount() % 3;
        //            //                else
        //            //                    m_nBGIndex = Globals.g_OptionInfo.GetPlayBGType() - 1;
        //            //            }

        //            //            if (Globals.g_OptionInfo.GetPlayBGM() != nBGMBack)
        //            //            {
        //            //                m_nBgmType = Globals.g_OptionInfo.GetPlayBGM();
        //            //                if (m_nBgmType < 0) m_nBgmType = 0;
        //            //                if (m_nBgmType == 0)
        //            //                    m_nBgmType = GetTickCount() % 6 + 1;

        //            //                StopBGM();
        //            //                if (m_nBgmType != 7)
        //            //                {
        //            //                    PlayBGM_ByState();
        //            //                }
        //            //            }

        //            //            if (m_HintMove.nHintColor != SS_NONE)
        //            //            {
        //            //                SetTimer(TE_HINT, 500);
        //            //                m_nHintCount = 0;
        //            //            }
        //            //        }
        //            //        break;
        //            //    case CGameMenu::ID_MENU_2TITLE:
        //            //        if (g_pSS_Interface->SS_IsThinking())
        //            //            break;
        //            //        if (AfxMessageBox(IDS_ASK_EXIT, MB_YESNO, IDNO) == IDYES)
        //            //            Destroy(WND_MAINMENU);
        //            //        break;
        //            //    default:
        //            //        break;
        //            //}
        //        }

        void ChangeCursorTo(int nID)
        {

            if (nID < 0 || nID > 2)
            {
                //    m_paneCursor.SetVisible(Constants.FALSE);
            }
            else
            {
                //    m_paneCursor.SetVisible(Constants.TRUE);
                string szTextureName;

                int nBoardSize = m_nBoardSize;
                //if (m_nBoardSize == 19)
                //    nBoardSize = 13;
                switch (nID)
                {
                    case 0:         //	Black stone's cursor
                                    //sprintf(szTextureName, "GK_cursor%dB.gxt", nBoardSize);
                        break;
                    case 1:         //	white stone's cursor
                                    //sprintf(szTextureName, "GK_cursor%dW.gxt", nBoardSize);
                        break;
                    case 2:         //	Board Edit cursor
                                    //sprintf(szTextureName, "GK_cursor%d.gxt", nBoardSize);
                        break;
                }
                //m_paneCursor.SetTexture(&m_t2gGame0, szTextureName);
            }

            m_nCursorID = nID;
            DrawCursor();
        }

        //        //void OnReopen()
        //        //{
        //        //    int nStBar = m_nStatusBar;
        //        //    if (!Reopen())
        //        //    {
        //        //        SetStatusBar(nStBar);
        //        //        return;
        //        //    }

        //        //    g_bEnableTrophy = Constants.FALSE;

        //        //    KillTimer(TE_GAME);
        //        //    StopBGM();
        //        //    m_GameKifu.Update();

        //        //    m_nStatusBar = STB_PLAY;
        //        //    SetStBarAnim(Constants.FALSE);

        //        //    SetMsgText("", Constants.FALSE);

        //        //    GetArea();
        //        //    {
        //        //        Animation(&m_t2gGame0, &m_lytGame0, "G1_AniS");

        //        //        {
        //        //            PlayEM(BGM_GAME_START, 1);

        //        //        }
        //        //        while (IsPlayEM(1))
        //        //        {
        //        //            Sleep(100);
        //        //            UpdateWindow();
        //        //        }
        //        //    }

        //        //    UpdateGameMsg();
        //        //    m_nCurNum = (short)g_pSS_Interface->SS_GetCurrentNum();

        //        //    m_Time = 0;
        //        //    UpdatePlayerInfo_Time();

        //        //    if (!IsOrderComputer())
        //        //        SetStBarAnim(Constants.TRUE);
        //        //    UpdateWindow();
        //        //    PlayBGM_ByState();

        //        //    StartGameTimer();
        //        //    if (g_pSS_Interface->SS_GetStatus() != MBridge.SS_ST_PLAY)
        //        //        return;
        //        //    if (IsOrderComputer())
        //        //        ComputerPlaceStone();
        //        //    //<
        //        //    else
        //        //    {
        //        //        if (IsPairGame() && g_pSS_Interface->SS_GetPairTurn() == Common.SS_PAIR_PARTNER)
        //        //            PairPlaceStone();
        //        //    }
        //        //    //>
        //        //}

        void DrawPutStoneAnim()
        {
            //if (m_ShowAnimState == ANIM_STATE.ANIM_NONE)
            //    return;
            //if (m_ShowAnimState == ANIM_STATE.ANIM_PUT_STONE)
            //{
                MOVE move = new MOVE();
                int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();
                //Debug.Log(nCurNum);
                if (nCurNum < 1)
                    return;
                GameEngineInterface.DoSS_GetKifuMove(nCurNum, ref move);

                if (move.x == -1 || move.y == -1)   // PASS
                    return;
                if (move.x < 0 || move.x >= m_nBoardSize ||
                    move.y < 0 || move.y >= m_nBoardSize)
                {
                    //ASSERT(Constants.FALSE);
                    return;
                }

                //char* pszPaneName;
                GameObject effectObj = stoneEffect9;
                switch (m_nBoardSize)
                {
                    case 9:
                        effectObj = stoneEffect9;
                        break;
                    case 13:
                        effectObj = stoneEffect13;
                        break;
                    case 19:
                        effectObj = stoneEffect19;
                        break;
                }
                for (int y = 0; y < m_nBoardSize; y++)
                {
                    for (int x = 0; x < m_nBoardSize; x++)
                    {
                        GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                            .GetChild(y).GetChild(x).gameObject;

                        if (y == move.y && x == move.x)
                        {
                            GameObject tempObj = NGUITools.AddChild(stone, effectObj);
                            tempObj.transform.localPosition = effectObj.transform.localPosition;
                            Destroy(tempObj, 0.35f);
                            return;
                        }
                    }
                }
                //m_lytGame0.GetPane(pszPaneName).Draw();
            //}
        }

        //        void DrawAnimStatePanes()
        //        {
        //            //if (m_ShowAnimState == ANIM_NONE)
        //            //    return;

        //            //if (m_ShowAnimState == ANIM_GAME_START)
        //            //{
        //            //    m_lytGame1.GetPane("effS").Draw();
        //            //}
        //            //else if (m_ShowAnimState == ANIM_GAME_END)
        //            //{
        //            //    GAME_RESULT gameResult = GetWinner_1P2P();
        //            //    //ASSERT(gameResult != GAME_RESULT.RESULT_NONE);

        //            //    if (gameResult == GAME_RESULT.RESULT_DRAW)          // Game Draw.
        //            //        m_lytGame1.GetPane("effD").Draw();
        //            //    else
        //            //    {
        //            //        if (Globals.IsCpuGame())
        //            //        {
        //            //            if (gameResult == GAME_RESULT.RESULT_WIN_1P)    // player won
        //            //            {
        //            //                m_lytGame1.GetPane("effV").Draw();
        //            //            }
        //            //            else                                // player lose
        //            //                m_lytGame1.GetPane("effL").Draw();
        //            //        }
        //            //        else if (Is2PGame())
        //            //        {
        //            //            if (gameResult == GAME_RESULT.RESULT_WIN_1P)    // player1 won
        //            //                m_lytGame1.GetPane("effV").Draw();
        //            //            else                                // player2 won
        //            //                m_lytGame1.GetPane("effV").Draw();
        //            //        }
        //            //    }
        //            //}
        //        }

        //        //void SetStatusBar(int nState)
        //        //{
        //        //    (void)nState;
        //        //    int nOldState = m_nStatusBar1;
        //        //    if ((nState != STB_REPLAY) && (nState != STB_EDIT))
        //        //    {
        //        //        m_nStatusBar1 = nState;
        //        //    }
        //        //    if ((m_nStatusBar != STB_REPLAY) && (m_nStatusBar != STB_EDIT))
        //        //        m_nStatusBar = nState;

        //        //    if ((nOldState == STB_PLAY) && (nState == STB_RESULT))
        //        //    {

        //        //    }
        //        //    if ((nOldState == STB_RESULT) && (nState == STB_AREA))
        //        //    {

        //        //    }
        //        //    if ((nOldState == STB_AREA) && (nState == STB_RESULT))
        //        //    {

        //        //    }
        //        //    if ((nOldState == STB_RESULT) && (nState == STB_PLAY))
        //        //    {

        //        //    }
        //        //    if ((nOldState == STB_PLAY) && (nState == STB_YOMI))
        //        //    {
        //        //        m_nStatusBar = nState;
        //        //        UpdateStatusBar(Constants.TRUE);


        //        //        return;
        //        //    }
        //        //    if ((nOldState == STB_YOMI) && (nState == STB_PLAY))
        //        //    {

        //        //    }
        //        //    m_nStatusBar = nState;
        //        //    UpdateStatusBar(Constants.TRUE);
        //        //}

        void DrawTitle()
        {
        }


        IEnumerator SwitchWindow(WND_LIST nextWnd)
        {
            EndTimers();

            CIgoYomiage.ME.YomiAgeSoundStop();

            BOOL bBgm = Globals.g_OptionInfo.IsPlayBGM();

            if (nextWnd != WND_LIST.WND_OPTION && nextWnd != WND_LIST.WND_KIFU_SAVE)
                SoundManager.ME.StopBGM();


            //int nRet = AfxGetWndMgr()->SwitchWindow(nextWnd);
            Block_Window_Flag = MBridge.CALLBACK_BLOCK_START;
            StartCoroutine(onDestoryAction(nextWnd, true));
            while (true)
            {
                yield return new WaitForSeconds(0.01f);
                if (Block_Window_Flag == MBridge.CALLBACK_BLOCK_END)
                    break;
            }


            if ((nextWnd == WND_LIST.WND_OPTION) && (Globals.g_OptionInfo.IsPlayBGM() != bBgm))
            {
                if (!bBgm)
                {
                    if (GameEngineInterface.DoSS_GetStatus() == MBridge.SS_ST_PLAY)
                        PlayBGM_ByState();
                    else
                        PlayBGM_ByState();
                }
                else
                    SoundManager.ME.StopBGM();
            }

            RestartTimers();
            //return nRet;
        }

        //        //void ClearMark()
        //        //{
        //        //    for (int x = 0; x < m_nBoardSize; x++)
        //        //    {
        //        //        for (int y = 0; y < m_nBoardSize; y++)
        //        //        {
        //        //            g_pSS_Interface->SS_PlaceKEdit(x, y, -1);
        //        //        }
        //        //    }
        //        //}

        //        //BOOL IsEnableMata()
        //        //{
        //        //    PLAY_SETTING setPlay;
        //        //    g_pSS_Interface->SS_GetPlayInfo(&setPlay);

        //        //    if (IsOrderComputer())
        //        //    {
        //        //        if (m_nOtherSelecting != 3)
        //        //            return Constants.TRUE;//return Constants.FALSE; //製品履歴書PS3銀星囲碁2_評価 No.321
        //        //    }

        //        //    int nStoneCounter = g_pSS_Interface->SS_GetCurrentNum();
        //        //    int nColor = g_pSS_Interface->SS_GetTurn();
        //        //    if (nStoneCounter <= 1)
        //        //    {
        //        //        if (nStoneCounter <= 0)
        //        //        {
        //        //            return Constants.FALSE;
        //        //        }

        //        //        if (((setPlay.nWhitePlayer > MBridge.SS_MAN) && (nColor == Common.SS_BLACK)) ||
        //        //            ((setPlay.nBlackPlayer > MBridge.SS_MAN) && (nColor == Common.SS_WHITE)))
        //        //        {
        //        //            return Constants.FALSE;
        //        //        }
        //        //    }
        //        //    return Constants.TRUE;
        //        //}

        void Stop()
        {
            StopHint();

            GameEngineInterface.DoSS_StopThink();
            {
                //if (m_nOtherSelecting == 3)
                //    StopOtherSelectTimer(1);

                m_nOtherSelecting = 0;
            }
        }

        void Stop1()
        {
            StopHint();
            GameEngineInterface.DoSS_StopThink();
            {
                //if (m_nOtherSelecting == 3)
                //    StopOtherSelectTimerEx();
            }
        }

        void UpdateCallSe()
        {
        }

        //        //void CallSE()
        //        //{
        //        //}

        //        //void SaveScore(int nLevel, int nResult)
        //        //{
        //        //}

        //        //BOOL CheckKeyPress()
        //        //{
        //        //    int nKeyFlags = EVT_KEY_ALL;
        //        //    if (nKeyFlags & KEY_TRIANGLE)
        //        //    {
        //        //        if (IsKeyPress(KEY_TRIANGLE))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    if (nKeyFlags & KEY_CIRCLE)
        //        //    {
        //        //        if (IsKeyPress(KEY_CIRCLE))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    if (nKeyFlags & KEY_CROSS)
        //        //    {
        //        //        if (IsKeyPress(KEY_CROSS))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    if (nKeyFlags & KEY_SQUARE)
        //        //    {
        //        //        if (IsKeyPress(KEY_SQUARE))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    if (nKeyFlags & KEY_UP)
        //        //    {
        //        //        if (IsKeyPress(KEY_UP))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    if (nKeyFlags & KEY_RIGHT)
        //        //    {
        //        //        if (IsKeyPress(KEY_RIGHT))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    if (nKeyFlags & KEY_DOWN)
        //        //    {
        //        //        if (IsKeyPress(KEY_DOWN))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    if (nKeyFlags & KEY_LEFT)
        //        //    {
        //        //        if (IsKeyPress(KEY_LEFT))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    if (nKeyFlags & KEY_SELECT)
        //        //    {
        //        //        if (IsKeyPress(KEY_SELECT))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    if (nKeyFlags & KEY_START)
        //        //    {
        //        //        if (IsKeyPress(KEY_START))
        //        //            return Constants.TRUE;
        //        //    }
        //        //    return Constants.FALSE;
        //        //}

        IEnumerator SaveKifuWnd() //Bool
        {
//# ifdef _AUTO_SCREEN_TEST_
//            if (g_bAutoScreenTest)
//                return Constants.TRUE;
//#endif
            int nRet = 0;
            EndTimers();
            Globals.g_UserInfo.SetNigiriResult(m_nNigiriResult);
            GameEngineInterface.DoSS_KifuModify(); // LUS 20180414
            Globals.g_ReplayGameDoc.importGameInterface();//Globals.g_ReplayGameDoc << g_pSS_Interface;

            Globals.g_kifuSaveSlot = -1;
            Block_Window_Flag = MBridge.CALLBACK_BLOCK_START;
            StartCoroutine(SwitchWindow(WND_LIST.WND_KIFU_SAVE));
            while (true)
            {
                yield return new WaitForSeconds(0.01f);
                if (Block_Window_Flag == MBridge.CALLBACK_BLOCK_END)
                    break;
            }

//            string strPath = "";// StandaloneFileBrowser.SaveFilePanel("棋譜保存", "", "kifu_local.dat", "dat");
//            string strInfoPath = "";
//            if(Globals.g_kifuSaveSlot != -1)
//            {
//                //string strNum = string.Format("{0,3:000}", Globals.g_kifuSaveSlot);
//                //strPath = Application.dataPath + "/Save/Kifu" + strNum + ".dat";
//                strPath = Application.dataPath + "/SaveKifu/Kifu" + Globals.g_kifuSaveSlot.ToString("D3") + ".dat";
//                strInfoPath = Application.dataPath + "/SaveKifu/Kifu" + Globals.g_kifuSaveSlot.ToString("D3") + "_info.dat";
//                Globals.g_kifuSaveSlot = -1;
//            }
//            if (!strPath.Equals(""))
//            {
////                GameEngineInterface.DoSS_KifuModify(); // LUS 20180414
//                if (!Globals.g_ReplayGameDoc.SaveKifu(strPath, strInfoPath))
//                {
//                    RestartTimers();
//                    yield break;// return Constants.FALSE;
//                }
//            }

            RestartTimers();
            yield break; //return Constants.TRUE;
        }
         BOOL SaveKifu() //Bool
        {
            //# ifdef _AUTO_SCREEN_TEST_
            //            if (g_bAutoScreenTest)
            //                return Constants.TRUE;
            //#endif
            int nRet = 0;
            EndTimers();
            Globals.g_UserInfo.SetNigiriResult(m_nNigiriResult);
            GameEngineInterface.DoSS_KifuModify(); // LUS 20180414
            Globals.g_ReplayGameDoc.importGameInterface();//Globals.g_ReplayGameDoc << g_pSS_Interface;

            string strPath = "";// = StandaloneFileBrowser.SaveFilePanel("棋譜保存", "", "kifu_local.dat", "dat");

            if (!strPath.Equals(""))
            {
                //                GameEngineInterface.DoSS_KifuModify(); // LUS 20180414
                if (!Globals.g_ReplayGameDoc.SaveKifu(900))
                {
                    RestartTimers();
                    return Constants.FALSE;
                }
            }

            RestartTimers();
            return Constants.TRUE;
        }
        void DrawHintStone()
        {
            if (!m_bShowHint)
                return;
            //< lus pair game
            //if (m_bPairThink)
            //    return;
            //>
            if (m_HintMove.nHintColor == Common.SS_NONE)
                return;
            if ((m_nHintCount % 2) == 0)
            {
                GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                    .GetChild(m_HintMove.byHintPosY).GetChild(m_HintMove.byHintPosX).GetChild<Transform>("stone").gameObject;
                stone.SetActive(false);
                //return;
            }
            else
            {
                GameObject stone = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid")
                    .GetChild(m_HintMove.byHintPosY).GetChild(m_HintMove.byHintPosX).GetChild<Transform>("stone").gameObject;
                stone.SetActive(true);
                setStoneImage(stone, m_HintMove.nHintColor, m_nBoardSize);
            }
            if (!isCurrentCursorEnable())
                DrawCursor();//csc add
            //DrawOneHintStone(m_HintMove.byHintPosX, m_HintMove.byHintPosY, (BYTE)m_HintMove.nHintColor);
        }
        void setStoneImage(GameObject stone, int color, int boardSize)
        {
            if (boardSize == 9)
            {
                if (color == Common.SS_BLACK)
                    stone.GetComponent<UITexture>().mainTexture = BoardObjTextures[0];// "G1_StoneB09";
                else if (color == Common.SS_WHITE)
                    stone.GetComponent<UITexture>().mainTexture = BoardObjTextures[3]; //"G1_StoneW09";
            }
            else if (boardSize == 13)
            {
                if (color == Common.SS_BLACK)
                    stone.GetComponent<UITexture>().mainTexture = BoardObjTextures[1]; // "G1_StoneB13"; 
                else if (color == Common.SS_WHITE)
                    stone.GetComponent<UITexture>().mainTexture = BoardObjTextures[4]; // "G1_StoneW13"; 
            }
            else if (boardSize == 19)
            {
                if (color == Common.SS_BLACK)
                    stone.GetComponent<UITexture>().mainTexture = BoardObjTextures[2]; // "G1_StoneB19"; 
                else if (color == Common.SS_WHITE)
                    stone.GetComponent<UITexture>().mainTexture = BoardObjTextures[5]; // "G1_StoneW19"; 
            }
        }
        //        void DrawCandiStone()
        //        {
        //            //if (m_nOtherSelecting != 3)
        //            //    return;
        //            //if ((m_nHintCount % 2) == 0)
        //            //    return;
        //            //int nHintStone = g_pSS_Interface->SS_GetTurn();
        //            //if (Globals.g_OptionInfo.GetStoneView() == WHITE_VIEW)
        //            //    nHintStone = Common.SS_WHITE;
        //            //else if (Globals.g_OptionInfo.GetStoneView() == BLACK_VIEW)
        //            //    nHintStone = Common.SS_BLACK;
        //            //for (int i = 0; i < m_nCandis; i++)
        //            //{
        //            //    int x = m_moveCandi[i].x;
        //            //    int y = m_moveCandi[i].y;
        //            //    DrawOneStone(x, y, nHintStone);
        //            //}
        //        }

//# ifdef _AUTO_GAME_MODE_	
        void ManAutoPlaceStone()
        {
            if (!Common.g_bAutoGameTest)
                return;

            OnHint();
        }

        void AutoEndProc()
        {
            if (!Common.g_bAutoGameTest)
                return;
            //Must Save Game Info
            //char fName[20];
            //sprintf(fName, "kifu%02d", g_nAutoSave++);
            Common.g_nAutoSave++;
        }

        int GetCheckSum(byte[] pData, int nSize)
        {
            //(void)pData;
            //(void)nSize;

            return 0;
        }

        void AutoRestart()
        {
            if (!Common.g_bAutoGameTest)
                return;
            //MEM1_TRACE_PRINTSTATE();

            PLAY_SETTING setInfo = new PLAY_SETTING();
            GameEngineInterface.DoSS_GetPlayInfo(ref setInfo);

            //if (!g_pSS_Interface)
            //{
            //    AfxMessageBox("Error! \n Must Power off! \nCMBridge New Fail\n", MB_OK);
            //    return;
            //}

            GameEngineInterface.DoSS_SetPlayInfo(setInfo, 1/*Constants.TRUE*/);
            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_PLAY);

            m_nCurNum = 0;
            m_Time = 0;
            UpdatePlayerInfo_Time();
            m_GameKifu.KifuUpdate();
            UpdateGameMsg();
            UpdateWindow();

            PlayBGM_ByState();

            {
                if (IsOrderComputer())
                {
                    ComputerPlaceStone();
                }
                else
                {
                    ManAutoPlaceStone();
                }
            }
        }

        void AutoError(string szErr)
        {
            if (!Common.g_bAutoGameTest)
                return;

            MessageControl.OnShowWindow(szErr, MESSAGE_TYPE.MSG_TYPE_OK, Common.MSG_ID_ATARI, this);
            //AfxMessageBox(szErr, MB_OK);
            SaveKifu();
            AutoEndProc();
            /*g_pSS_Interface->*/
            SS_SetStatus(MBridge.SS_ST_REPLAY);

            EndTimers();
            //SetStatusBar(STB_REPLAY);
            PlayBGM_ByState();
        }

//#endif


        //        BOOL IsExGameMode()
        //        {
        //            GAME_MODE nMode = GetGameMode();
        //            //if ((nMode == GAME_MODE.GAME_MODE_RATING) || (nMode == GAME_MODE.GAME_MODE_CHALLENGE) || (nMode == GAME_MODE.GAME_MODE_PAIR))
        //            //    return Constants.TRUE;
        //            return Constants.FALSE;
        //        }

        //        //void ExGameTrophyProc()
        //        //{
        //        //    if (Is2PGame())
        //        //        return;

        //        //    int nEndResult = 0;
        //        //    GAME_RESULT gameResult = GetWinner_1P2P();
        //        //    //ASSERT(gameResult != GAME_RESULT.RESULT_NONE);
        //        //    if (gameResult == GAME_RESULT.RESULT_DRAW)          // Game Draw.
        //        //        nEndResult = 2;
        //        //    else
        //        //    {
        //        //        if (Globals.IsCpuGame())
        //        //        {
        //        //            if (gameResult == GAME_RESULT.RESULT_WIN_1P)    // player won
        //        //                nEndResult = 0;
        //        //            else
        //        //                nEndResult = 1;// player lose
        //        //        }
        //        //        else if (Is2PGame())
        //        //            //ASSERT(Constants.FALSE);
        //        //    }


        //        //    int nMode = GetGameMode();
        //        //    if (nMode == GAME_MODE.GAME_MODE_RATING)
        //        //    {
        //        //        int nAddScore = 0;
        //        //        int nBeforeScore = 0;
        //        //        int nCurScore = 0;
        //        //        char szMsg[256];
        //        //        //m_nEndResult:0-win,1-lose,2-draw
        //        //        nBeforeScore = g_RatingInfo.GetCurPoint();
        //        //        BOOL bUp = g_RatingInfo.SetGameResult(nEndResult, nAddScore);
        //        //        nCurScore = g_RatingInfo.GetCurPoint();

        //        //        AutoSaveProc();

        //        //        if (nEndResult == 0)
        //        //        {
        //        //            if (bUp)
        //        //            {
        //        //                sprintf(szMsg, IDS_RATING_WIN1, nAddScore, nCurScore, g_RatingInfo.GetCurLevelTxt());
        //        //                //<lus Trophy 20120130
        //        //                UnlockTrophy(TROPHY_ID_RATING_LEVEL_UP);
        //        //                //>
        //        //            }
        //        //            else
        //        //            {
        //        //                if ((nCurScore == MAX_RATING_SCORE) ||
        //        //                    ((nCurScore == MAX_RATING_SCORE) && (nBeforeScore == nCurScore)))
        //        //                    sprintf(szMsg, IDS_RATING_WIN2, nAddScore, nCurScore);
        //        //                else
        //        //                    sprintf(szMsg, IDS_RATING_WIN0, nAddScore, nCurScore);
        //        //            }

        //        //            //<lus Trophy 20120130
        //        //            if (g_RatingInfo.m_nCurLevel >= 11)
        //        //                UnlockTrophy(TROPHY_ID_RATING_LEVEL_2D);
        //        //            //>
        //        //        }
        //        //        else if (nEndResult == 1)
        //        //        {
        //        //            if (bUp)
        //        //                sprintf(szMsg, IDS_RATING_LOSE1, -nAddScore, nCurScore, g_RatingInfo.GetCurLevelTxt());
        //        //            else
        //        //                sprintf(szMsg, IDS_RATING_LOSE0, -nAddScore, nCurScore);
        //        //        }
        //        //        else
        //        //            strcpy(szMsg, IDS_RATING_DRAW);


        //        //        AfxMessageBox(szMsg);
        //        //    }
        //        //    else if (nMode == GAME_MODE.GAME_MODE_CHALLENGE)
        //        //    {
        //        //        //m_nEndResult:0-win,1-lose,2-draw
        //        //        BOOL bUp = g_ChallengeInfo.SetGameResult(nEndResult);

        //        //        AutoSaveProc();

        //        //        char* szMsg;
        //        //        if (nEndResult != 0)
        //        //            szMsg = IDS_CHALLENGE_LOSE;
        //        //        else
        //        //        {
        //        //            char* szMsgUpList[] = { IDS_CHALLENGE_WIN1, IDS_CHALLENGE_WIN2, IDS_CHALLENGE_WIN3, IDS_CHALLENGE_WIN4, IDS_CHALLENGE_WIN5,
        //        //                                            IDS_CHALLENGE_WIN6, IDS_CHALLENGE_WIN7, IDS_CHALLENGE_WIN8, IDS_CHALLENGE_WIN9, IDS_CHALLENGE_WIN10};
        //        //            if (bUp)
        //        //            {
        //        //                szMsg = szMsgUpList[g_ChallengeInfo.m_nCurLevel];
        //        //            }
        //        //            else
        //        //                szMsg = IDS_CHALLENGE_WIN0;

        //        //            //<lus Trophy 20120130
        //        //            if (g_ChallengeInfo.m_nCurLevel >= 0)
        //        //                UnlockTrophy(TROPHY_ID_CHALL_LEV1);
        //        //            if (g_ChallengeInfo.m_nCurLevel >= 9)
        //        //                UnlockTrophy(TROPHY_ID_CHALL_LEV10);
        //        //            //>
        //        //        }

        //        //        AfxMessageBox(szMsg);
        //        //    }
        //        //    else if (nMode == GAME_MODE.GAME_MODE_PAIR)
        //        //    {
        //        //        int nColor;
        //        //        float fBScore = 0.0f, fWScore = 0.0f, fScore = 0.0f;

        //        //        if (g_pSS_Interface->SS_GetPassCount() >= 2)
        //        //        {
        //        //            nColor = g_pSS_Interface->SS_GetGameResult(fBScore, fWScore, fScore);
        //        //            if (g_pSS_Interface->m_nComColor == Common.SS_WHITE)
        //        //                fScore = (float)fBScore;
        //        //            else
        //        //                fScore = (float)fWScore;
        //        //        }
        //        //        else
        //        //            fScore = 0;

        //        //        int nAddScore = 0;
        //        //        char szMsg[256];
        //        //        //m_nEndResult:0-win,1-lose,2-draw
        //        //        int nBeforeScore = g_PairGameInfo.GetCurPoint();
        //        //        BOOL bUp = g_PairGameInfo.SetGameResult(nEndResult, Globals.g_playRule.GetCpuLevel(), abs(fScore));
        //        //        int nCurScore = g_PairGameInfo.GetCurPoint();
        //        //        int nNextLvScore = g_PairGameInfo.GetNextLvScore();
        //        //        int nGetScore = nCurScore - nBeforeScore;

        //        //        AutoSaveProc();

        //        //        if (nEndResult == 0)
        //        //        {
        //        //            if (bUp)
        //        //            {
        //        //                if (g_PairGameInfo.m_nCurLevel >= 11)
        //        //                    sprintf(szMsg, IDS_PAIR_RESULT2, nGetScore);
        //        //                else
        //        //                    sprintf(szMsg, IDS_PAIR_RESULT1, nGetScore, g_PairGameInfo.GetLevelTxt(g_PairGameInfo.GetCurLevel()));
        //        //            }
        //        //            else
        //        //            {
        //        //                if (g_PairGameInfo.m_nCurLevel >= 11)
        //        //                    sprintf(szMsg, IDS_PAIR_RESULT3, nGetScore);
        //        //                else
        //        //                    sprintf(szMsg, IDS_PAIR_RESULT0, nGetScore, nNextLvScore - nCurScore);
        //        //            }

        //        //            if (g_PairGameInfo.m_nCurLevel >= 1)
        //        //                UnlockTrophy(TROPHY_ID_PAIR_LEVEL_9KYU);
        //        //            if (g_PairGameInfo.m_nCurLevel >= 11)
        //        //                UnlockTrophy(TROPHY_ID_PAIR_LEVEL_2D);
        //        //        }
        //        //        else
        //        //        {
        //        //            if (bUp)
        //        //                sprintf(szMsg, IDS_PAIR_RESULT1, nGetScore, g_PairGameInfo.GetLevelTxt(g_PairGameInfo.GetCurLevel()));
        //        //            else
        //        //            {
        //        //                if (g_PairGameInfo.m_nCurLevel >= 11)
        //        //                    sprintf(szMsg, IDS_PAIR_RESULT3, nGetScore);
        //        //                else
        //        //                    sprintf(szMsg, IDS_PAIR_RESULT0, nGetScore, nNextLvScore - nCurScore);
        //        //            }
        //        //        }

        //        //        AfxMessageBox(szMsg);
        //        //    }
        //        //}

        //        //void ExGameEndProc()
        //        //{
        //        //    int nEndResult = 0;
        //        //    GAME_RESULT gameResult = GetWinner_1P2P();
        //        //    //ASSERT(gameResult != GAME_RESULT.RESULT_NONE);
        //        //    if (gameResult == GAME_RESULT.RESULT_DRAW)          // Game Draw.
        //        //        nEndResult = 2;
        //        //    else
        //        //    {
        //        //        if (Globals.IsCpuGame())
        //        //        {
        //        //            if (gameResult == GAME_RESULT.RESULT_WIN_1P)    // player won
        //        //                nEndResult = 0;
        //        //            else
        //        //                nEndResult = 1;// player lose
        //        //        }
        //        //        else if (Is2PGame())
        //        //            //ASSERT(Constants.FALSE);
        //        //    }

        //        //    PlayBGM_ByState();
        //        //    int nMode = GetGameMode();
        //        //    if (nMode == GAME_MODE.GAME_MODE_RATING)
        //        //    {
        //        //        while (AfxMessageBox(IDS_ASK_SAVEKIFU, MB_YESNO, IDYES) == IDYES)
        //        //        {
        //        //            if (SaveKifu())
        //        //                break;
        //        //        }
        //        //        StopBGM();

        //        //        if (g_pSS_Interface->SS_IsThinking())
        //        //            //ASSERT(Constants.FALSE);

        //        //            Destroy(WND_RATING);//DestroyWindow(WND_RATING);
        //        //    }
        //        //    else if (nMode == GAME_MODE.GAME_MODE_CHALLENGE)
        //        //    {
        //        //        while (AfxMessageBox(IDS_ASK_SAVEKIFU, MB_YESNO, IDYES) == IDYES)
        //        //        {
        //        //            if (SaveKifu())
        //        //                break;
        //        //        }
        //        //        StopBGM();

        //        //        if (g_pSS_Interface->SS_IsThinking())
        //        //            //ASSERT(Constants.FALSE);

        //        //            Destroy(WND_CHALLENGE);//DestroyWindow(WND_CHALLANGE);
        //        //    }
        //        //    else if (nMode == GAME_MODE.GAME_MODE_PAIR)
        //        //    {
        //        //        while (AfxMessageBox(IDS_ASK_SAVEKIFU, MB_YESNO, IDYES) == IDYES)
        //        //        {
        //        //            if (SaveKifu())
        //        //                break;
        //        //        }
        //        //        StopBGM();

        //        //        if (g_pSS_Interface->SS_IsThinking())
        //        //            //ASSERT(Constants.FALSE);

        //        //            Destroy(WND_PAIR);
        //        //    }
        //        //}


        //        //BOOL OnExGamePause()
        //        //{
        //        //    TYPE_PAUSE_DATA type = ID_PAUSE_RATING;
        //        //    switch (GetGameMode())
        //        //    {
        //        //        case GAME_MODE.GAME_MODE_RATING: type = ID_PAUSE_RATING; break;
        //        //        case GAME_MODE.GAME_MODE_CHALLENGE: type = ID_PAUSE_CHALLENGE; break;
        //        //        case GAME_MODE.GAME_MODE_PAIR: type = ID_PAUSE_PAIR; break;
        //        //        default:
        //        //            return Constants.FALSE;
        //        //    }

        //        //    //Auto Save Proc - Pause-Game-Data
        //        //    if (AfxMessageBox(IDS_PAUSEGAME, MB_YESNO, IDNO) != IDYES)
        //        //        return Constants.TRUE;

        //        //    Globals.g_UserInfo.SetNigiriResult(m_nNigiriResult);
        //        //    Globals.g_ReplayGameDoc << g_pSS_Interface;
        //        //    Globals.g_ReplayGameDoc.ImportGlobalInfos(Globals.g_playRule, Globals.g_UserInfo);

        //        //    Globals.g_ReplayGameDoc.ExportPauseData(type);
        //        //    AutoSaveProc();//ExGame pause

        //        //    StopBGM();
        //        //    Destroy(WND_MAINMENU);////DestroyWindow(WND_MAINMENU);
        //        //    return Constants.TRUE;
        //        //}

        //        //# ifdef _USER_GAME_WIN_
        //        //void TestGameWin(int nType)
        //        //{
        //        //# ifdef _AUTO_SCREEN_TEST_
        //        //    if (g_bAutoScreenTest || g_bAutoGameTest)
        //        //    {
        //        //        return;
        //        //    }
        //        //#endif
        //        //    g_nUserGameWin = nType + 1;

        //        //    StopEM(0);
        //        //    StopEM(1);
        //        //    StopHint();

        //        //    PlayEM(SE_SET);
        //        //    _SLEEP(300);
        //        //    PlaceStoneOnPlay(-1, -1);
        //        //}
        //        //#endif


        //        //void StartChallengeGame()
        //        //{
        //        //    char* szMsg[] = { IDS_CHALLENGE_TXT0,
        //        //                                                    IDS_CHALLENGE_TXT1,
        //        //                                                    IDS_CHALLENGE_TXT2,
        //        //                                                    IDS_CHALLENGE_TXT3,
        //        //                                                    IDS_CHALLENGE_TXT4,
        //        //                                                    IDS_CHALLENGE_TXT5,
        //        //                                                    IDS_CHALLENGE_TXT6,
        //        //                                                    IDS_CHALLENGE_TXT7,
        //        //                                                    IDS_CHALLENGE_TXT8,
        //        //                                                    IDS_CHALLENGE_TXT9};

        //        //    //< lus 20140408 PSVita「銀星囲碁」_質疑応答 No.139

        //        //    MOVE move;
        //        //    CheckKifu();
        //        //    for (int i = 0; i < g_pSS_Interface->SS_GetKifuSize(); i++)
        //        //    {
        //        //        g_pSS_Interface->SS_Replay_Add(1);
        //        //        if (i + 1 > g_pSS_Interface->SS_GetKifuSize())
        //        //            break;
        //        //        g_pSS_Interface->SS_GetKifuMove(i + 1, &move);
        //        //    }
        //        //    //>

        //        //    /*g_pSS_Interface->*/
        //        //    SS_SetStatus(MBridge.SS_ST_NONE);

        //        //    UpdateGameKifu();
        //        //    UpdateGameTitle();

        //        //    AfxMessageBox(szMsg[g_ChallengeInfo.m_nCurLevel], MB_CHALLENGE);

        //        //    StartGame();
        //        //    UpdateGameCtrls();
        //        //}

        //        //void StartRatingGame()
        //        //{
        //        //    char* szMsg[] = { IDS_RATING_TXT0,
        //        //                                                    IDS_RATING_TXT1 };

        //        //    /*g_pSS_Interface->*/
        //        //    SS_SetStatus(MBridge.SS_ST_NONE);
        //        //    UpdateGameTitle();

        //        //    if (Globals.g_playRule.GetFirstPlayer() == 0)
        //        //        AfxMessageBox(szMsg[0]);
        //        //    else if (Globals.g_playRule.GetFirstPlayer() == 1)
        //        //        AfxMessageBox(szMsg[1]);

        //        //    StartGame();
        //        //    UpdateGameCtrls();
        //        //}

        BOOL IsAbleShowArea()
        {
            //if (GetGameMode() == GAME_MODE.GAME_MODE_RATING)
            //    return Constants.FALSE;
            return Globals.g_OptionInfo.IsRealTerri();
        }

        //        //void TrophyProc()
        //        //{
        //        //    if (!g_bEnableTrophy)
        //        //        return;

        //        //    PLAY_SETTING set;
        //        //    g_pSS_Interface->SS_GetPlayInfo(&set);
        //        //    int nLevel = (set.nMasterEngine & 0xFF);

        //        //    if ((set.nBlackPlayer == MBridge.SS_MAN) && (set.nWhitePlayer == MBridge.SS_MAN))
        //        //        return;
        //        //    if ((nLevel <= 0) || (nLevel > MBridge.SS_LEVEL_2DAN))
        //        //        return;
        //        //    if (set.nBoardSize != SIZE19)
        //        //        return;

        //        //    if (nLevel >= SS_LEVEL_4KYU)
        //        //    {
        //        //        if (
        //        //            (set.nHandicap >= 9) &&
        //        //            ((set.nBlackPlayer >= MBridge.SS_COM) && (set.nWhitePlayer == MBridge.SS_MAN))
        //        //            )
        //        //        {
        //        //            if (!m_bRetract)
        //        //                UnlockTrophy(TROPHY_ID_4KYU_9HANDI_WIN);
        //        //        }

        //        //        if ((set.nHandicap == 0) && (set.nGomi == 65))
        //        //        {
        //        //            int nKifuSize = g_pSS_Interface->SS_GetKifuSize();
        //        //            MOVE move;

        //        //            if (set.nBlackPlayer == MBridge.SS_MAN)
        //        //            {
        //        //                if (nKifuSize > 1)
        //        //                {
        //        //                    g_pSS_Interface->SS_GetKifuMove(1, &move);
        //        //                    if ((move.x == 9 && move.y == 9) && (!m_bRetract))
        //        //                        UnlockTrophy(TROPHY_ID_4KYU_CENTER_WIN);
        //        //                }
        //        //            }
        //        //            else
        //        //            {
        //        //                //ASSERT(set.nWhitePlayer == MBridge.SS_MAN);
        //        //                if (nKifuSize > 2)
        //        //                {
        //        //                    g_pSS_Interface->SS_GetKifuMove(2, &move);
        //        //                    if ((move.x == 9 && move.y == 9) && (!m_bRetract))
        //        //                        UnlockTrophy(TROPHY_ID_4KYU_CENTER_WIN);
        //        //                }
        //        //            }
        //        //        }
        //        //    }
        //        //    if ((GetGameMode() != GAME_MODE.GAME_MODE_CHALLENGE) && (GetGameMode() != GAME_MODE.GAME_MODE_PAIR))
        //        //    {
        //        //        if (!m_bRetract)
        //        //        {
        //        //            if ((nLevel >= SS_LEVEL_1DAN) && (set.nHandicap == 0) && (set.nGomi == 65))
        //        //                UnlockTrophy(TROPHY_ID_1DAN_WIN);
        //        //            if ((nLevel >= SS_LEVEL_1DAN) && (set.nHandicap > 0) && (set.nWhitePlayer == MBridge.SS_MAN))
        //        //                UnlockTrophy(TROPHY_ID_1DAN_WIN);
        //        //        }
        //        //    }
        //        //}



        //        //< Button
        //        void DrawGuideButtons()
        //        {
        //            //switch (m_nBtnStatus)
        //            //{
        //            //    case GAME_BTN_STATUS.BTN_STU_GAME_PLAY:
        //            //        m_lytGame0.GetPane("menuBtn").Draw();
        //            //        m_lytGame0.GetPane("gbtnNormal").Draw();
        //            //        break;
        //            //    case GAME_BTN_STATUS.BTN_STU_KIFU_CONFIRM:
        //            //        m_lytGame0.GetPane("gbtnCheck").Draw();
        //            //        break;
        //            //    case GAME_BTN_STATUS.BTN_STU_KIFU_PLAY:
        //            //        m_lytGame0.GetPane("menuBtn").Draw();
        //            //        m_lytGame0.GetPane("gbtnPlay").Draw();
        //            //        break;
        //            //    case GAME_BTN_STATUS.BTN_STU_KIFU_INPUT:
        //            //        m_lytGame0.GetPane("menuBtn").Draw();
        //            //        m_lytGame0.GetPane("gbtnIn").Draw();
        //            //        break;
        //            //    case GAME_BTN_STATUS.BTN_STU_GAME_AREA:
        //            //        m_lytGame0.GetPane("gbtnJiai").Draw();
        //            //        break;
        //            //    case GAME_BTN_STATUS.BTN_STU_GAME_END:
        //            //        m_lytGame0.GetPane("gbtnEnd").Draw();
        //            //        break;
        //            //    case GAME_BTN_STATUS.BTN_STU_EXGAME_END:
        //            //        m_lytGame0.GetPane("gbtnNext").Draw();
        //            //        break;
        //            //}
        //            //return;
        //        }

        void UpdateGuideBar_OnPlay()
        {

        }

        void UpdateGuideBar_OnRePlay()
        {

        }

        void UpdateStatusBar(BOOL bRedraw)
        {

        }



        //        void CreateMenuButton()
        //        {
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].Create(this, GAME_BTN_LIST.ID_BTN_MENU, Constants.FALSE);
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].SetPanes(&m_lytGame0, "gbtnMenu", "gbtnMenu", "gbtnMenu", "gbtnMenu");
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].SetAnims(&m_lytGame0, &m_t2gGame0, "G0_gbtnMenu_n", "G0_gbtnMenu_n", "G0_gbtnMenu_d", "G0_gbtnMenu_s");
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].SetShortKey(KEY_START);
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].SetSeIndexes(-1, -1, SE_NO);
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].SetPreAnimCommand(Constants.TRUE);
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_MENU].SetRealTimeUpdateState(Constants.TRUE);
        //        }

        //        void CreateNormalButton()
        //        {
        //            //int nShortKeyArr[] =
        //            //{
        //            //                                KEY_CIRCLE,
        //            //                                KEY_CROSS,
        //            //                                KEY_TRIANGLE,
        //            //                                KEY_SQUARE,
        //            //                                KEY_R,
        //            //                                KEY_L,
        //            //                            };

        //            //for (int nBtnIndex = 0; nBtnIndex < 6; nBtnIndex++)
        //            //{
        //            //    int nBtnID = GAME_BTN_LIST.ID_BTN_GP_PUTSTONE + nBtnIndex;

        //            //    char pszNormAnim[100] = { 0 }, pszDisableAnim[100] = { 0 }, pszPressedAnim[100] = { 0 }, pszTouchPane[100] = { 0 };
        //            //    m_animBtn[nBtnID].Create(this, GAME_BTN_LIST.ID_BTN_GP_PUTSTONE + nBtnIndex, Constants.FALSE);

        //            //    sprintf(pszNormAnim, "G0_gbtnNormal%d_n", nBtnIndex + 1);
        //            //    sprintf(pszDisableAnim, "G0_gbtnNormal%d_d", nBtnIndex + 1);
        //            //    sprintf(pszPressedAnim, "G0_gbtnNormal%d_s", nBtnIndex + 1);
        //            //    sprintf(pszTouchPane, "gbtnNormal%d", nBtnIndex + 1);

        //            //    m_animBtn[nBtnID].SetPanes(&m_lytGame0, pszTouchPane, pszTouchPane, pszTouchPane, pszTouchPane);
        //            //    m_animBtn[nBtnID].SetAnims(&m_lytGame0, &m_t2gGame0, pszNormAnim, pszNormAnim, pszDisableAnim, pszPressedAnim);
        //            //    m_animBtn[nBtnID].SetShortKey(nShortKeyArr[nBtnIndex]);
        //            //    m_animBtn[nBtnID].SetSeIndexes(-1, -1, SE_NO);
        //            //    m_animBtn[nBtnID].SetPreAnimCommand(Constants.TRUE);
        //            //    m_animBtn[nBtnID].SetRealTimeUpdateState(Constants.TRUE);
        //            //}
        //        }

        //        void CreateKifuConfirmButton()
        //        {
        //            //int nShortKeyArr[] =
        //            //{
        //            //                                KEY_CIRCLE,
        //            //                                KEY_CROSS,
        //            //                            };

        //            //for (int nBtnIndex = 0; nBtnIndex < 2; nBtnIndex++)
        //            //{
        //            //    int nBtnID = GAME_BTN_LIST.ID_BTN_KC_DECISION + nBtnIndex;
        //            //    char pszNormAnim[100] = { 0 }, pszDisableAnim[100] = { 0 }, pszPressedAnim[100] = { 0 }, pszTouchPane[100] = { 0 };
        //            //    m_animBtn[nBtnID].Create(this, GAME_BTN_LIST.ID_BTN_KC_DECISION + nBtnIndex, Constants.FALSE);

        //            //    sprintf(pszNormAnim, "G0_gbtnCheck%d_n", nBtnIndex + 1);
        //            //    sprintf(pszDisableAnim, "G0_gbtnCheck%d_d", nBtnIndex + 1);
        //            //    sprintf(pszPressedAnim, "G0_gbtnCheck%d_s", nBtnIndex + 1);
        //            //    sprintf(pszTouchPane, "gbtnCheck%d", nBtnIndex + 1);

        //            //    m_animBtn[nBtnID].SetPanes(&m_lytGame0, pszTouchPane, pszTouchPane, pszTouchPane, pszTouchPane);
        //            //    m_animBtn[nBtnID].SetAnims(&m_lytGame0, &m_t2gGame0, pszNormAnim, pszNormAnim, pszDisableAnim, pszPressedAnim);
        //            //    m_animBtn[nBtnID].SetShortKey(nShortKeyArr[nBtnIndex]);
        //            //    m_animBtn[nBtnID].SetSeIndexes(-1, -1, SE_NO);
        //            //    m_animBtn[nBtnID].SetPreAnimCommand(Constants.TRUE);
        //            //    m_animBtn[nBtnID].SetRealTimeUpdateState(Constants.TRUE);
        //            //}
        //        }

        //        void CreateKifuPlayButton()
        //        {
        //            //int nShortKeyArr[] =
        //            //{
        //            //                                KEY_CIRCLE,
        //            //                                KEY_CROSS,
        //            //                                KEY_RIGHT,
        //            //                                KEY_LEFT,
        //            //                                KEY_DOWN,
        //            //                                KEY_UP,
        //            //                            };

        //            //for (int nBtnIndex = 0; nBtnIndex < 6; nBtnIndex++)
        //            //{
        //            //    int nBtnID = GAME_BTN_LIST.ID_BTN_KP_PLAY + nBtnIndex;
        //            //    char pszNormAnim[100] = { 0 }, pszDisableAnim[100] = { 0 }, pszPressedAnim[100] = { 0 }, pszTouchPane[100] = { 0 };
        //            //    m_animBtn[nBtnID].Create(this, GAME_BTN_LIST.ID_BTN_KP_PLAY + nBtnIndex, Constants.FALSE);

        //            //    sprintf(pszNormAnim, "G0_gbtnPlay%d_n", nBtnIndex + 1);
        //            //    sprintf(pszDisableAnim, "G0_gbtnPlay%d_d", nBtnIndex + 1);
        //            //    sprintf(pszPressedAnim, "G0_gbtnPlay%d_s", nBtnIndex + 1);
        //            //    sprintf(pszTouchPane, "gbtnPlay%d", nBtnIndex + 1);

        //            //    m_animBtn[nBtnID].SetPanes(&m_lytGame0, pszTouchPane, pszTouchPane, pszTouchPane, pszTouchPane);
        //            //    m_animBtn[nBtnID].SetAnims(&m_lytGame0, &m_t2gGame0, pszNormAnim, pszNormAnim, pszDisableAnim, pszPressedAnim);
        //            //    m_animBtn[nBtnID].SetShortKey(nShortKeyArr[nBtnIndex]);
        //            //    m_animBtn[nBtnID].SetSeIndexes(-1, -1, SE_NO);
        //            //    m_animBtn[nBtnID].SetPreAnimCommand(Constants.TRUE);
        //            //    m_animBtn[nBtnID].SetRealTimeUpdateState(Constants.TRUE);

        //            //    if ((nBtnID == GAME_BTN_LIST.ID_BTN_KP_NEXT) || (nBtnID == GAME_BTN_LIST.ID_BTN_KP_PREV))
        //            //        m_animBtn[nBtnID].SetContinueTouch(Constants.TRUE);
        //            //}
        //        }

        //        void CreateKifuInputButton()
        //        {
        //            //int nShortKeyArr[] =
        //            //{
        //            //                                KEY_CIRCLE,
        //            //                                KEY_CROSS,
        //            //                                KEY_TRIANGLE,
        //            //                                KEY_SQUARE,
        //            //                            };

        //            //for (int nBtnIndex = 0; nBtnIndex < 4; nBtnIndex++)
        //            //{
        //            //    int nBtnID = GAME_BTN_LIST.ID_BTN_KI_PUTSTONE + nBtnIndex;
        //            //    char pszNormAnim[100] = { 0 }, pszDisableAnim[100] = { 0 }, pszPressedAnim[100] = { 0 }, pszTouchPane[100] = { 0 };
        //            //    m_animBtn[nBtnID].Create(this, GAME_BTN_LIST.ID_BTN_KI_PUTSTONE + nBtnIndex, Constants.FALSE);

        //            //    sprintf(pszNormAnim, "G0_gbtnIn%d_n", nBtnIndex + 1);
        //            //    sprintf(pszDisableAnim, "G0_gbtnIn%d_d", nBtnIndex + 1);
        //            //    sprintf(pszPressedAnim, "G0_gbtnIn%d_s", nBtnIndex + 1);
        //            //    sprintf(pszTouchPane, "gbtnIn%d", nBtnIndex + 1);

        //            //    m_animBtn[nBtnID].SetPanes(&m_lytGame0, pszTouchPane, pszTouchPane, pszTouchPane, pszTouchPane);
        //            //    m_animBtn[nBtnID].SetAnims(&m_lytGame0, &m_t2gGame0, pszNormAnim, pszNormAnim, pszDisableAnim, pszPressedAnim);
        //            //    m_animBtn[nBtnID].SetShortKey(nShortKeyArr[nBtnIndex]);
        //            //    m_animBtn[nBtnID].SetSeIndexes(-1, -1, SE_NO);
        //            //    m_animBtn[nBtnID].SetPreAnimCommand(Constants.TRUE);
        //            //    m_animBtn[nBtnID].SetRealTimeUpdateState(Constants.TRUE);
        //            //}
        //        }

        //        void CreateGameAreaButton()
        //        {
        //            //int nShortKeyArr[] =
        //            //{
        //            //                                KEY_CIRCLE,
        //            //                                KEY_CROSS,
        //            //                                KEY_TRIANGLE,
        //            //                                KEY_SQUARE,
        //            //                            };

        //            //for (int nBtnIndex = 0; nBtnIndex < 4; nBtnIndex++)
        //            //{
        //            //    int nBtnID = GAME_BTN_LIST.ID_BTN_GA_NEXT + nBtnIndex;
        //            //    char pszNormAnim[100] = { 0 }, pszDisableAnim[100] = { 0 }, pszPressedAnim[100] = { 0 }, pszTouchPane[100] = { 0 };
        //            //    m_animBtn[nBtnID].Create(this, GAME_BTN_LIST.ID_BTN_GA_NEXT + nBtnIndex, Constants.FALSE);

        //            //    sprintf(pszNormAnim, "G0_gbtnJiai%d_n", nBtnIndex + 1);
        //            //    sprintf(pszDisableAnim, "G0_gbtnJiai%d_d", nBtnIndex + 1);
        //            //    sprintf(pszPressedAnim, "G0_gbtnJiai%d_s", nBtnIndex + 1);
        //            //    sprintf(pszTouchPane, "gbtnJiai%d", nBtnIndex + 1);

        //            //    m_animBtn[nBtnID].SetPanes(&m_lytGame0, pszTouchPane, pszTouchPane, pszTouchPane, pszTouchPane);
        //            //    m_animBtn[nBtnID].SetAnims(&m_lytGame0, &m_t2gGame0, pszNormAnim, pszNormAnim, pszDisableAnim, pszPressedAnim);
        //            //    m_animBtn[nBtnID].SetShortKey(nShortKeyArr[nBtnIndex]);
        //            //    m_animBtn[nBtnID].SetSeIndexes(-1, -1, SE_NO);
        //            //    m_animBtn[nBtnID].SetPreAnimCommand(Constants.TRUE);
        //            //    m_animBtn[nBtnID].SetRealTimeUpdateState(Constants.TRUE);
        //            //}
        //        }

        //        void CreateGameEndButton()
        //        {
        //            //int nShortKeyArr[] =
        //            //{
        //            //                                KEY_CIRCLE,
        //            //                                KEY_CROSS,
        //            //                                KEY_TRIANGLE,
        //            //                                KEY_SQUARE,
        //            //                            };

        //            //for (int nBtnIndex = 0; nBtnIndex < 4; nBtnIndex++)
        //            //{
        //            //    int nBtnID = GAME_BTN_LIST.ID_BTN_GE_SELECT + nBtnIndex;
        //            //    char pszNormAnim[100] = { 0 }, pszDisableAnim[100] = { 0 }, pszPressedAnim[100] = { 0 }, pszTouchPane[100] = { 0 };
        //            //    m_animBtn[nBtnID].Create(this, GAME_BTN_LIST.ID_BTN_GE_SELECT + nBtnIndex, Constants.FALSE);

        //            //    sprintf(pszNormAnim, "G0_gbtnEnd%d_n", nBtnIndex + 1);
        //            //    sprintf(pszDisableAnim, "G0_gbtnEnd%d_d", nBtnIndex + 1);
        //            //    sprintf(pszPressedAnim, "G0_gbtnEnd%d_s", nBtnIndex + 1);
        //            //    sprintf(pszTouchPane, "gbtnEnd%d", nBtnIndex + 1);

        //            //    m_animBtn[nBtnID].SetPanes(&m_lytGame0, pszTouchPane, pszTouchPane, pszTouchPane, pszTouchPane);
        //            //    m_animBtn[nBtnID].SetAnims(&m_lytGame0, &m_t2gGame0, pszNormAnim, pszNormAnim, pszDisableAnim, pszPressedAnim);
        //            //    m_animBtn[nBtnID].SetShortKey(nShortKeyArr[nBtnIndex]);
        //            //    m_animBtn[nBtnID].SetSeIndexes(-1, -1, SE_NO);
        //            //    m_animBtn[nBtnID].SetPreAnimCommand(Constants.TRUE);
        //            //    m_animBtn[nBtnID].SetRealTimeUpdateState(Constants.TRUE);
        //            //}
        //        }

        //        void CreateExGameEndButton()
        //        {
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_EGE_NEXT].Create(this, GAME_BTN_LIST.ID_BTN_EGE_NEXT, Constants.FALSE);
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_EGE_NEXT].SetPanes(&m_lytGame0, "gbtnNext1", "gbtnNext1", "gbtnNext1", "gbtnNext1");
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_EGE_NEXT].SetAnims(&m_lytGame0, &m_t2gGame0, "G0_gbtnNext1_n", "G0_gbtnNext1_n", "G0_gbtnNext1_d", "G0_gbtnNext1_s");
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_EGE_NEXT].SetShortKey(KEY_CIRCLE);
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_EGE_NEXT].SetSeIndexes(-1, -1, SE_NO);
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_EGE_NEXT].SetPreAnimCommand(Constants.TRUE);
        //            //m_animBtn[GAME_BTN_LIST.ID_BTN_EGE_NEXT].SetRealTimeUpdateState(Constants.TRUE);
        //        }

        //        void OnUpdateUIInterface()
        //        {
        //            UpdateGameBtnStatus();
        //        }






        
        void OnCommand_NormalGame(WORD nCmd)
        {
            //static int nType = 0;

            switch (nCmd)
            {
                case (WORD)GAME_BTN_LIST.ID_BTN_GP_MENU:
                    {
                        StopHint();
                        OnMenu();
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GP_PUTSTONE:
                    {
                        //# ifdef _AUTO_SCREEN_TEST_
                        //                        if (g_bAutoScreenTest)
                        //                        {
                        //                            if (g_pSS_Interface->SS_GetKifuSize() > 5)
                        //                            {
                        //                                OnMenu();
                        //                                return;
                        //                            }
                        //                        }
                        //#endif
                        if ((m_ptCursor.x != -1) && (m_ptCursor.y != -1))
                        {
                            StopHint();
                            // Place Stone
                            PlaceStoneOnPlay((int)m_ptCursor.x, (int)m_ptCursor.y);
                        }
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GP_RETRACT:
                    {
                        //if (IsExGameMode())
                        //    return;

                        Stop();//OnRetract에서 호출해서 필요없을것 같다.
                        OnRetract();
                        //UpdateGameBtnStatus();//csc--물리기한다음 단추상태검사.

                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GP_PASS:
                    {
                        SoundManager.ME.StopEM(0);
                        SoundManager.ME.StopEM(1);
                        StopHint();

                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        //_SLEEP(300);
                        //소리떄문에
                        PlaceStoneOnPlay(-1, -1); //Invoke("PlaceStoneOnPlay",0.3f);

                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GP_AREA:
                    {
                        //if (GetGameMode() == GAME_MODE.GAME_MODE_RATING)
                        //    return;

                        SoundManager.ME.StopEM(0);
                        SoundManager.ME.StopEM(1);

                        if (Globals.g_OptionInfo.IsRealTerri())
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                            //_SLEEP(300);
                            return;
                        }

                        StopHint();
                        //m_bStop5Beep = Constants.TRUE;

                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        //_SLEEP(300);
                        ProcOnArea();

                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GP_HINT:
                    {
                        //if (IsExGameMode())
                        //    return;

                        if (Globals.g_UserInfo.GetGameMode() == GAME_MODE.MODE_KIFU_INPUT)
                            return;
                        if (GameEngineInterface.DoSS_IsThinking() == 1)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                            return;
                        }
                        if ((m_nOtherSelecting & 3) == 3)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                            return;
                        }
                        StopHint();
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        OnHint();

                        break;
                    }
                //case (WORD)GAME_BTN_LIST.ID_BTN_GP_CONFIRMEND:
                //    {
                //        //if (Is2PGame())
                //        //    return;
                //        //if (Globals.g_UserInfo.GetGameMode() == GAME_MODE.MODE_KIFU_INPUT)
                //        //    return;
                //        //if (g_pSS_Interface->SS_IsThinking())
                //        //{
                //        //    PlayEM(SE_NO);
                //        //    return;
                //        //}
                //        //if ((m_nOtherSelecting & 3) == 3)
                //        //{
                //        //    PlayEM(SE_NO);
                //        //    return;
                //        //}
                //        //StopHint();
                //        //PlayEM(SE_SET);
                //        //OnConfirm();

                //        break;
                //    }
            }
        }

        IEnumerator OnCommand_KifuConfirm(WORD nCmd)
        {
            if (nCmd == (WORD)GAME_BTN_LIST.ID_BTN_KC_CANCEL)
            {
                //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                StartCoroutine(onDestoryAction(WND_LIST.WND_NOR_GAMEMENU));//Destroy(WND_NOR_GAMEMENU);//WND_MAINMENU
                yield break;
            }

            if (nCmd != (WORD)GAME_BTN_LIST.ID_BTN_KC_DECISION)
                yield break;


            GAME_MODE gameMode = Globals.g_UserInfo.GetGameMode();
            //if (!(gameMode & GAME_MODE.MODE_KIFU_REPLAY) && !Globals.IsContinueGame())
            if ((gameMode & GAME_MODE.MODE_KIFU_REPLAY) == 0 && !Globals.IsContinueGame())
            {
                //ASSERT(Constants.FALSE);
                yield break;

            }

            //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            if ((gameMode & GAME_MODE.MODE_KIFU_REPLAY) != 0)            // kifu replay mode.
            {
                m_bPreviewState = Constants.FALSE;    // goto normal kifu replay state.
                //SetStatusBar(STB_REPLAY);
                StartCoroutine(UpdateGameBtnMode());
                PlayBGM_ByState();
                UpdateGameCtrls();
            }
            else                                        // continue game mode.
            {
                //int nRet = AfxMessageBox(IDS_SELECT_REOPEN_RULESET, MB_ASK_CONT, 2);
                int nRet = 0;
                Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET = MBridge.CALLBACK_BLOCK_START;
                Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET_RETURN = 0;
                MessageControl.OnShowWindow(IDS_SELECT_REOPEN_RULESET,
                    MESSAGE_TYPE.MSG_TYPE_COS,
                    Common.MSG_ID_Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET,
                    this);
                while (true)
                {
                    yield return new WaitForSeconds(0.01f);
                    if (Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET == MBridge.CALLBACK_BLOCK_END)
                    {
                        nRet = Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET_RETURN;
                        break;
                    }

                }

                //if (IsAppExit())
                //    return;
                switch (nRet)
                {
                    case (int)MESSABE_COS_LIST.ID_SAME_RESTART:       // continue game.
                        m_bPreviewState = Constants.FALSE;
                        StartGame();
                        break;
                    case (int)MESSABE_COS_LIST.ID_DIFF_RESTART:       // continue with new setting.
                        {
                            Block_Window_Flag = MBridge.CALLBACK_BLOCK_START;
                            StartCoroutine(SwitchWindow(WND_LIST.WND_SELOPP));
                            while (true)
                            {
                                yield return new WaitForSeconds(0.01f);
                                if (Block_Window_Flag == MBridge.CALLBACK_BLOCK_END)
                                    break;
                            }
                            WND_LIST nRetSwitch = nPrevWnd;

                            //m_bSwitching = Constants.TRUE;

                            //int nRet = SwitchWindow(WND_SELOPP);
                            //m_bSwitching = Constants.FALSE;

                            // TODO : Implement here black in/out processing.

                            if (nRetSwitch != WND_LIST.WND_RULESET)
                            {
                                //delete OnShowWindow();
                                PlayBGM_ByState();
                                yield break;
                            }

                            m_bPreviewState = Constants.FALSE;
                            RuleSetting2Engine(Constants.FALSE);
                            UpdateGameCtrls();
                            //delete OnShowWindow();
                            StartGame();
                        }
                        break;
                    case (int)MESSABE_COS_LIST.IDCANCEL:
                        break;
                    default:
                        StartCoroutine(onDestoryAction(WND_LIST.WND_NOR_GAMEMENU));
                        //Destroy(WND_MAINMENU);
                        break;
                }
            }
        }


        void OnCommand_KifuPlay(WORD nCmd)
        {
            int nGameStatus = GameEngineInterface.DoSS_GetStatus();

            if (nGameStatus == MBridge.SS_ST_AUTOPLAY)
            {
                switch (nCmd)
                {
                    case (WORD)GAME_BTN_LIST.ID_BTN_KP_MENU:
                        {
                            OnAutoplaystop();
                            UpdateGameBtnStatus();
                            OnMenu();
                            break;
                        }
                    case (WORD)GAME_BTN_LIST.ID_BTN_KP_STOP:
                        {
                            //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                            OnAutoplaystop();
                            break;
                        }
                }
            }
            else if (nGameStatus == MBridge.SS_ST_REPLAY)
            {
                switch (nCmd)
                {
                    case (WORD)GAME_BTN_LIST.ID_BTN_KP_MENU:
                        {
                            OnMenu();
                            break;
                        }
                    case (WORD)GAME_BTN_LIST.ID_BTN_KP_PLAY:
                        {
                            OnAutoplay();
                            break;
                        }
                    case (WORD)GAME_BTN_LIST.ID_BTN_KP_NEXT:
                        {
                            OnStepforward();
                            break;
                        }
                    case (WORD)GAME_BTN_LIST.ID_BTN_KP_PREV:
                        {
                            OnStepback();
                            break;
                        }
                    case (WORD)GAME_BTN_LIST.ID_BTN_KP_END:
                        {
                            OnGotolast();
                            break;
                        }
                    case (WORD)GAME_BTN_LIST.ID_BTN_KP_BEGIN:
                        {
                            OnGotofirst();
                            break;
                        }
                }
            }
        }

        void OnCommand_KifuInput(WORD nCmd)
        {
            switch (nCmd)
            {
                case (WORD)GAME_BTN_LIST.ID_BTN_KI_MENU:
                    {
                        StopHint();
                        OnMenu();
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_KI_PUTSTONE:
                    {
                        //# ifdef _AUTO_SCREEN_TEST_
                        //                        if (g_bAutoScreenTest)
                        //                        {
                        //                            if (g_pSS_Interface->SS_GetKifuSize() > 5)
                        //                            {
                        //                                OnMenu();
                        //                                return;
                        //                            }
                        //                        }
                        //#endif
                        if ((m_ptCursor.x != -1) && (m_ptCursor.y != -1))
                        {
                            StopHint();
                            // Place Stone
                            PlaceStoneOnPlay((int)m_ptCursor.x, (int)m_ptCursor.y);
                        }
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_KI_RETRACT:
                    {
                        //if (IsExGameMode())
                        //    return;

                        Stop();
                        OnRetract();
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_KI_PASS:
                    {
                        SoundManager.ME.StopEM(0);
                        SoundManager.ME.StopEM(1);
                        //StopHint();

                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        //_SLEEP(300);
                        //소리떄문에
                        PlaceStoneOnPlay(-1, -1); //Invoke("PlaceStoneOnPlay", 0.3f);

                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_KI_AREA:
                    {
                        SoundManager.ME.StopEM(0);
                        SoundManager.ME.StopEM(1);

                        if (Globals.g_OptionInfo.IsRealTerri())
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                            //_SLEEP(300);
                            return;
                        }

                        StopHint();
                        //m_bStop5Beep = Constants.TRUE;

                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        //_SLEEP(300);
                        ProcOnArea();

                        break;
                    }
            }
        }

        void OnCommand_GameArea(WORD nCmd)
        {
            switch (nCmd)
            {
                case (WORD)GAME_BTN_LIST.ID_BTN_GA_NEXT:
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        ProcOnAreaEditEnd(Constants.TRUE);
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GA_DEL:
                    {
                        //updateAreaBtns(GAME_BTN_LIST.ID_BTN_GA_DEL);
                        //후에 ps4나 switch에서 리용할것.
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                        m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                        GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                        GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);//아래 두행은 UpdateGameMsg에도 있다.
                        GameEnd_ShowResult();
                        DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                                    //DrawArea();
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GA_WHITE:
                    {
                        //updateAreaBtns(GAME_BTN_LIST.ID_BTN_GA_WHITE);
                        //후에 ps4나 switch에서 리용할것.
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        //DBOARD byBoard;
                        GameEngineInterface.DoSS_GetBoard(byBoard);
                        if (byBoard[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] != Common.SS_WHITE)
                        {
                            m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = (byte)Common.SS_WHITE;
                            GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                        }
                        else
                            m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;

                        GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);
                        GameEnd_ShowResult();
                        DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                                    //DrawArea();
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GA_BLACK:
                    {
                        //updateAreaBtns(GAME_BTN_LIST.ID_BTN_GA_BLACK);
                        //후에 ps4나 switch에서 리용할것.
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        //DBOARD byBoard;
                        GameEngineInterface.DoSS_GetBoard(byBoard);
                        if (byBoard[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] != Common.SS_BLACK)
                        {
                            m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = (byte)Common.SS_BLACK;
                            GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                        }
                        else
                            m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                        GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);
                        GameEnd_ShowResult();
                        DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                                    //DrawArea();
                        break;
                    }
            }
        }


        void OnCommand_GameEnd(WORD nCmd)
        {
            switch (nCmd)
            {
                case (WORD)GAME_BTN_LIST.ID_BTN_GE_SELECT:
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        ProcOnAreaEditEnd(Constants.TRUE);
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GE_DEL:
                    {
                        //updateAreaBtns(GAME_BTN_LIST.ID_BTN_GE_DEL);
                        //후에 ps4나 switch에서 리용할것.
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                        m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                        GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                        GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);//아래 두행은 UpdateGameMsg에도 있다.
                        GameEnd_ShowResult();
                        DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                                    //DrawArea();
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GE_WHITE:
                    {
                        //updateAreaBtns(GAME_BTN_LIST.ID_BTN_GE_WHITE);
                        //후에 ps4나 switch에서 리용할것.
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        //DBOARD byBoard;
                        GameEngineInterface.DoSS_GetBoard(byBoard);
                        if (byBoard[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] != Common.SS_WHITE)
                        {
                            m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = (byte)Common.SS_WHITE;
                            GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                        }
                        else
                            m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                        GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);
                        GameEnd_ShowResult();
                        DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                                    //DrawArea();
                        break;
                    }
                case (WORD)GAME_BTN_LIST.ID_BTN_GE_BLACK:
                    {
                        //updateAreaBtns(GAME_BTN_LIST.ID_BTN_GE_BLACK);
                        //후에 ps4나 switch에서 리용할것.
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        //DBOARD byBoard;
                        GameEngineInterface.DoSS_GetBoard(byBoard);
                        if (byBoard[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] != Common.SS_BLACK)
                        {
                            m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = (byte)Common.SS_BLACK;
                            GameEngineInterface.DoSS_SetViewAreaBoard(m_byArea);
                        }
                        else
                            m_byArea[(int)m_ptCursor.y * 19 + (int)m_ptCursor.x] = 0;
                        GetGameResult(ENDING_TYPES.ENDING_NORMAL, -1);
                        GameEnd_ShowResult();
                        DrawStone();//csc--땅평가 화면에서 마크를 없애고 땅을 그려준다.
                                    //DrawArea();
                        break;
                    }
            }
        }


        //        void OnCommand_ExGameEnd(WORD nCmd)
        //        {
        //            //switch (nCmd)
        //            //{
        //            //    case GAME_BTN_LIST.ID_BTN_EGE_NEXT:
        //            //        {
        //            //            PlayEM(SE_SET);
        //            //            ProcOnAreaEditEnd(Constants.TRUE);
        //            //            break;
        //            //        }
        //            //}
        //        }

        //        ////< lus pair game
        //        //void StartPairGame()
        //        //{
        //        //    char* szMsg[] = { IDS_PAIR_TXT0, IDS_PAIR_TXT1 };

        //        //    /*g_pSS_Interface->*/
        //        //    SS_SetStatus(MBridge.SS_ST_NONE);
        //        //    UpdateGameTitle();

        //        //    if (Globals.g_playRule.GetFirstPlayerInPair() == 0)
        //        //    {
        //        //        int nFirstInPair = g_PairGameInfo.GetFirstPlayerInPair(Globals.g_playRule.GetFirstPlayerInPair());
        //        //        Globals.g_playRule.SetFirstPlayerInPair(nFirstInPair + 1);
        //        //        if (nFirstInPair == 0)
        //        //            AfxMessageBox(szMsg[0]);
        //        //        else
        //        //            AfxMessageBox(szMsg[1]);
        //        //    }

        //        //    StartGame();

        //        //    UpdateGameTitle();
        //        //    UpdateGameInfo();
        //        //    UpdateGameMsg();
        //        //    UpdateGameKifu();
        //        //}

        //        //void PairPlaceStone()
        //        //{
        //        //    SetStBarAnim(Constants.FALSE);

        //        //    g_pSS_Interface->m_bThinkEngine = Constants.TRUE;
        //        //    int nComColor = (BYTE)g_pSS_Interface->m_nComColor;


        //        //    PLAY_SETTING newSet;
        //        //    g_pSS_Interface->SS_GetPlayInfo(&m_oldSet);
        //        //    newSet = m_oldSet;

        //        //    newSet.nMasterEngine = MBridge.SS_ENGINE5_1 + g_PairGameInfo.GetCurLevel();

        //        //    int nTurn = g_pSS_Interface->SS_GetTurn();
        //        //    if (nTurn == Common.SS_BLACK)
        //        //    {
        //        //        newSet.nBlackPlayer = newSet.nMasterEngine;
        //        //        newSet.nWhitePlayer = MBridge.SS_MAN;
        //        //    }
        //        //    if (nTurn == Common.SS_WHITE)
        //        //    {
        //        //        newSet.nWhitePlayer = newSet.nMasterEngine;
        //        //        newSet.nBlackPlayer = MBridge.SS_MAN;
        //        //    }

        //        //    int nColor, nScore;
        //        //    g_pSS_Interface->SS_GetAhead(nColor, nScore);

        //        //    g_pSS_Interface->SS_SetPlayInfo(&newSet, Constants.FALSE);
        //        //    m_bPairThink = Constants.TRUE;//this must be in front of Beginwait(), for setting cursor unchanged.

        //        //    g_pSS_Interface->SS_SetAhead(nColor, nScore);
        //        //    m_GameMsg.SetMsgString("パートナーの\n手番です。\n思考中", Constants.TRUE);
        //        //    UpdateStatusBar(Constants.TRUE);
        //        //    UpdateWindow();

        //        //    g_pSS_Interface->SS_StartThink(this);
        //        //}
        //        //    };
        //        //}

        public void OnClick_MessageControl(int callbackID, int btnIndex)
        {
            //OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_START);
            switch (callbackID)
            {
                case 114:// Common.MSG_ID_PRESTONE:
                    break;
                case 201://Common.MSG_ID_MENU_TORYO:
                    switch (btnIndex)
                    {
                        case 0://Yes
                            {
                                //if (IsAppExit())
                                //    return;
                                int nWho = 0;
                                if (!Globals.IsCpuGame())
                                {
                                    nWho = MM_GetTurnPlayer();
                                }
                                ProcGameOver(ENDING_TYPES.ENDING_TORYO, nWho);   // Toryo, player1.
                            }
                            break;
                        case 1://No
                            break;
                    }
                    break;
                case 204://Common.MSG_ID_MENU_EXIT:
                    switch (btnIndex)
                    {
                        case 0://Yes
                            {
                                changeAppletMode(Applet_MODE.One_Mode);
                                StartCoroutine(onDestoryAction(WND_LIST.WND_NOR_GAMEMENU));
                                //Destroy(WND_MAINMENU);
                            }
                            break;
                        case 1://No
                            break;
                    }
                    break;
                case 301://Common.MSG_ID_Block_ProcRestart_InReplay_IDS_REOPEN:
                    Block_ProcRestart_InReplay_IDS_REOPEN = MBridge.CALLBACK_BLOCK_END;
                    Block_ProcRestart_InReplay_IDS_REOPEN_RETURN = btnIndex;//0 : Yes,  1 : No
                    break;
                case 302://Common.MSG_ID_Block_ProcRestart_InReplay_IDS_REOPEN1:
                    Block_ProcRestart_InReplay_IDS_REOPEN1 = MBridge.CALLBACK_BLOCK_END;
                    Block_ProcRestart_InReplay_IDS_REOPEN1_RETURN = btnIndex;//0 : Yes,  1 : No
                    break;
                case 303://Common.MSG_ID_Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET,
                    Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET = MBridge.CALLBACK_BLOCK_END;
                    Block_ProcRestart_InReplay_IDS_SELECT_REOPEN_RULESET_RETURN = btnIndex;//cancel 0 , Other 1, sim 2
                    break;
                case 311://Common.MSG_ID_Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT,
                    Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT = MBridge.CALLBACK_BLOCK_END;
                    Block_ProcOnInputEnd_IDS_EXIT_KIFU_INPUT_RETURN = btnIndex;//0 : Yes,  1 : No
                    break;
                case 312://Common.MSG_ID_Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU,
                    Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU = MBridge.CALLBACK_BLOCK_END;
                    Block_ProcOnInputEnd_IDS_ASK_SAVEKIFU_RETURN = btnIndex;//0 : Yes,  1 : No
                    break;
                case 321://Common.MSG_ID_Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET,
                    Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET = MBridge.CALLBACK_BLOCK_END;
                    Block_OnCommand_KifuConfirm_IDS_SELECT_REOPEN_RULESET_RETURN = btnIndex;//cancel 0 , Other 1, sim 2
                    break;
            }
        }
        private void Update()
        {
            if (Globals.g_KeyEnable || Block_Window_Flag == MBridge.CALLBACK_BLOCK_START || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;
            CheckKeyEvent();
        }
        void onKeyPressing(KEYS key)
        {
            //switch (nGameStatus)
            //{
            //    case 4:// MBridge.SS_ST_PLAY:
            //        break;
            //    case 2:// MBridge.SS_ST_EDIT_TERR:
            //        break;
            //}
            int nGameStatus = GameEngineInterface.DoSS_GetStatus();


            //기보열람떄 련속적으로 한수뒤로앞으로를 하기 위하여
            switch (m_nBtnStatus)//게임상태
            {
                case GAME_BTN_STATUS.BTN_STU_KIFU_PLAY://게임 승패결정후 땅평가한후 기보열람
                    {
                        if (key == KEYS.LEFT)
                        {
                            float timePressed = Time.time - KeyLeft_PressTime;
                            if (timePressed > 0.4f)
                            {
                                KeyLeft_PressTime = Time.time;
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_PREV, 0.4f));
                            }
                        }
                        else if (key == KEYS.RIGHT)
                        {
                            float timePressed = Time.time - KeyRight_PressTime;
                            if (timePressed > 0.4f)
                            {
                                KeyRight_PressTime = Time.time;
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_NEXT, 0.4f));
                            }
                        }
                        break;
                    }
            }


            //게임노는 화면에서 유표이동하기위하여
            if (nGameStatus != 4 && nGameStatus != 2)
            {
                isKeyLeft = false;
                isKeyRight = false;
                //isKeyUP = false;
                //isKeyDown = false;
                return;
            }

            if (GameEngineInterface.DoSS_IsThinking() == 1 || !isCurrentCursorEnable())
            {
                isKeyLeft = false;
                isKeyRight = false;
                //isKeyUP = false;
                //isKeyDown = false;
                return;
            }

            if(!(key == KEYS.LEFT || key == KEYS.RIGHT || key == KEYS.UP || key == KEYS.DOWN))
            {
                upholdState = HoldBtnState.none;
                return;
            }
            if (upholdState == HoldBtnState.none)
            {
                if (key == KEYS.LEFT)
                    DecCursorX();
                else if (key == KEYS.RIGHT)
                    IncCursorX();
                else if (key == KEYS.UP)
                    DecCursorY();
                else if (key == KEYS.DOWN)
                    IncCursorY();
                MicroClickBtn = Time.time;
                upholdState = HoldBtnState.first;
            }
            else if (upholdState == HoldBtnState.first)
            {
                float timePressed = Time.time - MicroClickBtn;
                if (timePressed > 0.5f)
                {
                    if (key == KEYS.LEFT)
                        DecCursorX();
                    else if (key == KEYS.RIGHT)
                        IncCursorX();
                    else if (key == KEYS.UP)
                        DecCursorY();
                    else if (key == KEYS.DOWN)
                        IncCursorY();
                    MicroClickBtn = Time.time;
                    upholdState = HoldBtnState.firstafter;

                }
            }
            else if (upholdState == HoldBtnState.firstafter)
            {
                float timePressed = Time.time - MicroClickBtn;
                if (timePressed > 0.1f)
                {
                    if (key == KEYS.LEFT)
                        DecCursorX();
                    else if (key == KEYS.RIGHT)
                        IncCursorX();
                    else if (key == KEYS.UP)
                        DecCursorY();
                    else if (key == KEYS.DOWN)
                        IncCursorY();
                    MicroClickBtn = Time.time;
                }
            }














            //if (key == KEYS.UP)
            ////|| InputManager.Instance.IsHold(BTN.PD_L_UP)
            ////|| InputManager.Instance.IsHold(BTN.PD_R_UP))
            //{
            //    if (canClickBtn)
            //    {
            //        DecCursorY();
            //        canClickBtn = false;

            //        if (upholdState == HoldBtnState.none)
            //        {
            //            upholdState = HoldBtnState.first;
            //        }
            //        else
            //        {
            //            if (upholdState == HoldBtnState.first)
            //            {
            //                upholdState = HoldBtnState.firstafter;
            //            }
            //        }
            //    }
            //}
            ////else
            ////{
            ////    upholdState = HoldBtnState.none;
            ////}
            //else if (key == KEYS.DOWN)
            ////|| InputManager.Instance.IsHold(BTN.PD_L_DOWN)
            ////|| InputManager.Instance.IsHold(BTN.PD_R_DOWN))
            //{
            //    if (canClickBtn)
            //    {
            //        IncCursorY();
            //        canClickBtn = false;

            //        if (upholdState == HoldBtnState.none)
            //        {
            //            upholdState = HoldBtnState.first;
            //        }
            //        else
            //        {
            //            if (upholdState == HoldBtnState.first)
            //            {
            //                upholdState = HoldBtnState.firstafter;
            //            }
            //        }
            //    }
            //}
            ////else
            ////{
            ////    upholdState = HoldBtnState.none;
            ////}
            //else if (key == KEYS.LEFT)
            ////|| InputManager.Instance.IsHold(BTN.PD_L_LEFT)
            ////|| InputManager.Instance.IsHold(BTN.PD_R_LEFT))
            //{
            //    if (canClickBtn)
            //    {
            //        DecCursorX();
            //        canClickBtn = false;

            //        if (upholdState == HoldBtnState.none)
            //        {
            //            upholdState = HoldBtnState.first;
            //        }
            //        else
            //        {
            //            if (upholdState == HoldBtnState.first)
            //            {
            //                upholdState = HoldBtnState.firstafter;
            //            }
            //        }
            //    }
            //}
            ////else
            ////{
            ////    upholdState = HoldBtnState.none;
            ////}
            //else if (key == KEYS.RIGHT)
            ////|| InputManager.Instance.IsHold(BTN.PD_L_RIGHT)
            ////|| InputManager.Instance.IsHold(BTN.PD_R_RIGHT))
            //{
            //    if (canClickBtn)
            //    {
            //        IncCursorX();
            //        canClickBtn = false;

            //        if (upholdState == HoldBtnState.none)
            //        {
            //            upholdState = HoldBtnState.first;
            //        }
            //        else
            //        {
            //            if (upholdState == HoldBtnState.first)
            //            {
            //                upholdState = HoldBtnState.firstafter;
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    canClickBtn = true;
            //    MicroClickBtn = 0f;
            //    upholdState = HoldBtnState.none;
            //}


            //if (canClickBtn == false)
            //{
            //    if (upholdState == HoldBtnState.first || downholdState == HoldBtnState.first)
            //    {
            //        MicroClickBtn += 0.05f;
            //    }
            //    else
            //    {
            //        if (upholdState == HoldBtnState.firstafter || downholdState == HoldBtnState.firstafter)
            //        {
            //            MicroClickBtn += 0.05f;
            //        }
            //        else
            //        {
            //            if (upholdState == HoldBtnState.none || downholdState == HoldBtnState.none)
            //            {
            //                MicroClickBtn += 0.01f;
            //            }
            //        }
            //    }

            //    if (MicroClickBtn >= 1)
            //    {
            //        MicroClickBtn = 0f;
            //        canClickBtn = true;
            //    }
            //}
        }
        public override void OnKeyPress(KEYS key, int nController)
        {
            

            upholdState = HoldBtnState.none;
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;
            //if (Globals.applet_Mode == Applet_MODE.Two_Mode)
            //{
            //    if (nController == 1)
            //    {
            //        if (GameEngineInterface.DoSS_GetTurn() == Common.SS_BLACK)
            //            procKeyButtons(key);
            //    }
            //    else if (nController == 2)
            //    {
            //        if (GameEngineInterface.DoSS_GetTurn() == Common.SS_WHITE)
            //            procKeyButtons(key);
            //    }
            //}
            //else
            //{
            procKeyButtons(key);
            //}

        }
        void procKeyButtons(KEYS dwKey)
        {
            
            switch (m_nBtnStatus)//게임상태
            {
                case GAME_BTN_STATUS.BTN_STU_GAME_PLAY://게임놀떄
                    {
                        if (GameEngineInterface.DoSS_IsThinking() == 1 || !isCurrentCursorEnable())
                        {
                            return;
                        }
                        switch (dwKey)
                        {
                            case KEYS.PLUS:
                            case KEYS.MINUS:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_MENUOPEN);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_MENU, 0.4f));
                                break;
                            case KEYS.A:
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_PUTSTONE, 0.1f));
                                break;
                            case KEYS.B:
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_RETRACT, 0.4f, false));
                                break;
                            case KEYS.X:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_PASS, 0.4f));
                                break;
                            case KEYS.Y:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_AREA, 0.4f));
                                break;
                            case KEYS.R:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GP_HINT, 0.4f));
                                break;
                        }
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_KIFU_CONFIRM://게임 메뉴로부터 대국재개로 들어왔을떄 메뉴
                    {
                        switch (dwKey)
                        {
                            case KEYS.A:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KC_DECISION, 0.4f));
                                break;
                            case KEYS.B:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KC_CANCEL, 0.4f));
                                break;
                        }
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_KIFU_PLAY://게임 승패결정후 땅평가한후 기보열람
                    {
                        switch (dwKey)
                        {
                            case KEYS.PLUS:
                            case KEYS.MINUS:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_MENUOPEN);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_MENU, 0.4f));
                                break;
                            case KEYS.UP:
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_BEGIN, 0.4f));
                                break;
                            //case KEYS.LEFT:
                            //    StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_PREV, 0.4f));
                            //    break;
                            //case KEYS.RIGHT:
                            //    StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_NEXT, 0.4f));
                            //    break;
                            case KEYS.DOWN:
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_END, 0.4f));
                                break;
                            case KEYS.A:
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_PLAY, 0.4f));
                                break;
                            case KEYS.B:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KP_STOP, 0.4f));
                                break;
                        }
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_KIFU_INPUT:
                    {
                        switch (dwKey)
                        {
                            case KEYS.PLUS:
                            case KEYS.MINUS:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_MENUOPEN);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_MENU, 0.4f));
                                break;
                            case KEYS.A:
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_PUTSTONE, 0.1f));
                                break;
                            case KEYS.B:
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_RETRACT, 0.4f, false));
                                break;
                            case KEYS.X:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_PASS, 0.4f));
                                break;
                            case KEYS.Y:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_KI_AREA, 0.4f));
                                break;

                        }
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_GAME_AREA://게임도중 땅평가할떄
                    {
                        switch (dwKey)
                        {
                            case KEYS.A:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_NEXT, 0.4f));
                                break;
                            case KEYS.B:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_DEL, 0.4f));
                                break;
                            case KEYS.X:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_WHITE, 0.4f));
                                break;
                            case KEYS.Y:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_BLACK, 0.4f));
                                break;
                                //case KEYS.PLUS:
                                //    StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GA_NEXT, 0.4f));
                                //    break;
                        }
                        break;
                    }
                case GAME_BTN_STATUS.BTN_STU_GAME_END://게임 승패결정후 땅평가할떄
                    {
                        switch (dwKey)
                        {
                            case KEYS.A:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GE_SELECT, 0.4f));
                                break;
                            case KEYS.B:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GE_DEL, 0.4f));
                                break;
                            case KEYS.X:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GE_WHITE, 0.4f));
                                break;
                            case KEYS.Y:
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                                StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GE_BLACK, 0.4f));
                                break;
                                //case KEYS.PLUS:
                                //    StartCoroutine(Call_OnCommand((WORD)GAME_BTN_LIST.ID_BTN_GE_SELECT, 0.4f));
                                //    break;
                        }
                        break;
                    }
                    //case GAME_BTN_STATUS.BTN_STU_EXGAME_END:
                    //    {
                    //        //OnCommand_ExGameEnd(nCmd);
                    //        break;
                    //    }
            }
        }
        public override void OnKeyHold(KEYS key, int nController)
        {
            //if (Globals.applet_Mode == Applet_MODE.Two_Mode)
            //{
            //    if (nController == 1)
            //    {
            //        if (GameEngineInterface.DoSS_GetTurn() == Common.SS_BLACK)
            //            onKeyPressing(key);
            //    }
            //    else if (nController == 2)
            //    {
            //        if (GameEngineInterface.DoSS_GetTurn() == Common.SS_WHITE)
            //            onKeyPressing(key);
            //    }
            //}
            //else
            //{
                onKeyPressing(key);
            //}

        }

        /// <summary>
        /// Setup mouse click handlers for all game panel buttons
        /// </summary>
        void SetupButtons()
        {
            Debug.Log("GamePanelManager: SetupButtons called");

            if (SideBtns == null)
            {
                Debug.LogError("GamePanelManager: SideBtns array is null!");
                return;
            }

            if (SideBtns.Length == 0)
            {
                Debug.LogWarning("GamePanelManager: SideBtns array is empty!");
                return;
            }

            Debug.Log($"GamePanelManager: Setting up {SideBtns.Length} buttons");

            // Setup all game buttons
            for (int i = 0; i < (int)GAME_BTN_LIST.ID_BTN_COUNT && i < SideBtns.Length; i++)
            {
                if (SideBtns[i] == null)
                {
                    Debug.LogWarning($"GamePanelManager: SideBtns[{i}] is null, skipping...");
                    continue;
                }

                // Make sure button is active
                if (!SideBtns[i].activeSelf)
                {
                    Debug.LogWarning($"GamePanelManager: SideBtns[{i}] is inactive, activating...");
                    SideBtns[i].SetActive(true);
                }

                int buttonIndex = i; // Capture for closure
                GAME_BTN_LIST btnType = (GAME_BTN_LIST)buttonIndex;

                // Ensure the GameObject has a collider
                EnsureGameObjectHasCollider(SideBtns[i]);

                // Setup UIEventListener
                UIEventListener listener = UIEventListener.Get(SideBtns[i]);
                if (listener == null)
                {
                    listener = SideBtns[i].AddComponent<UIEventListener>();
                    Debug.Log($"GamePanelManager: Created UIEventListener for button {i} ({btnType})");
                }
                else
                {
                    Debug.Log($"GamePanelManager: Found existing UIEventListener for button {i} ({btnType})");
                }

                if (listener != null)
                {
                    // Map button index to the appropriate onClick method
                    listener.onClick = (go) => {
                        Debug.Log($"GamePanelManager: Mouse clicked on button {buttonIndex} ({btnType})");
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            // Call the appropriate onClick method based on button type
                            switch (btnType)
                            {
                                case GAME_BTN_LIST.ID_BTN_GP_MENU:
                                    onClick_ID_BTN_GP_MENU(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_PUTSTONE:
                                    onClick_ID_BTN_GP_PUTSTONE(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_RETRACT:
                                    onClick_ID_BTN_GP_RETRACT(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_PASS:
                                    onClick_ID_BTN_GP_PASS(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_AREA:
                                    onClick_ID_BTN_GP_AREA(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_HINT:
                                    onClick_ID_BTN_GP_HINT(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KC_DECISION:
                                    onClick_ID_BTN_KC_DECISION(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KC_CANCEL:
                                    onClick_ID_BTN_KC_CANCEL(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_MENU:
                                    onClick_ID_BTN_KP_MENU(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_PLAY:
                                    onClick_ID_BTN_KP_PLAY(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_STOP:
                                    onClick_ID_BTN_KP_STOP(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_NEXT:
                                    onClick_ID_BTN_KP_NEXT(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_PREV:
                                    onClick_ID_BTN_KP_PREV(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_END:
                                    onClick_ID_BTN_KP_END(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_BEGIN:
                                    onClick_ID_BTN_KP_BEGIN(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_MENU:
                                    onClick_ID_BTN_KI_MENU(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_PUTSTONE:
                                    onClick_ID_BTN_KI_PUTSTONE(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_RETRACT:
                                    onClick_ID_BTN_KI_RETRACT(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_PASS:
                                    onClick_ID_BTN_KI_PASS(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_AREA:
                                    onClick_ID_BTN_KI_AREA(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GA_NEXT:
                                    onClick_ID_BTN_GA_NEXT(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GA_DEL:
                                    onClick_ID_BTN_GA_DEL(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GA_WHITE:
                                    onClick_ID_BTN_GA_WHITE(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GA_BLACK:
                                    onClick_ID_BTN_GA_BLACK(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GE_SELECT:
                                    onClick_ID_BTN_GE_SELECT(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GE_DEL:
                                    onClick_ID_BTN_GE_DEL(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GE_WHITE:
                                    onClick_ID_BTN_GE_WHITE(go);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GE_BLACK:
                                    onClick_ID_BTN_GE_BLACK(go);
                                    break;
                            }
                        }
                        else
                        {
                            Debug.Log($"GamePanelManager: Click ignored - screen touch not enabled");
                        }
                    };
                }

                // Also setup UIButton's EventDelegate if it exists (for redundancy)
                UIButton uiButton = SideBtns[i].GetComponent<UIButton>();
                if (uiButton == null)
                {
                    uiButton = SideBtns[i].GetComponentInChildren<UIButton>();
                }

                if (uiButton != null)
                {
                    EnsureButtonHasCollider(uiButton);
                    // Add our handler to UIButton's onClick as well (don't clear, just add)
                    EventDelegate onClickDelegate = new EventDelegate(() => {
                        Debug.Log($"GamePanelManager: UIButton clicked on button {buttonIndex} ({btnType})");
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            // Call the appropriate onClick method based on button type
                            switch (btnType)
                            {
                                case GAME_BTN_LIST.ID_BTN_GP_MENU:
                                    onClick_ID_BTN_GP_MENU(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_PUTSTONE:
                                    onClick_ID_BTN_GP_PUTSTONE(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_RETRACT:
                                    onClick_ID_BTN_GP_RETRACT(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_PASS:
                                    onClick_ID_BTN_GP_PASS(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_AREA:
                                    onClick_ID_BTN_GP_AREA(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GP_HINT:
                                    onClick_ID_BTN_GP_HINT(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KC_DECISION:
                                    onClick_ID_BTN_KC_DECISION(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KC_CANCEL:
                                    onClick_ID_BTN_KC_CANCEL(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_MENU:
                                    onClick_ID_BTN_KP_MENU(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_PLAY:
                                    onClick_ID_BTN_KP_PLAY(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_STOP:
                                    onClick_ID_BTN_KP_STOP(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_NEXT:
                                    onClick_ID_BTN_KP_NEXT(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_PREV:
                                    onClick_ID_BTN_KP_PREV(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_END:
                                    onClick_ID_BTN_KP_END(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KP_BEGIN:
                                    onClick_ID_BTN_KP_BEGIN(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_MENU:
                                    onClick_ID_BTN_KI_MENU(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_PUTSTONE:
                                    onClick_ID_BTN_KI_PUTSTONE(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_RETRACT:
                                    onClick_ID_BTN_KI_RETRACT(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_PASS:
                                    onClick_ID_BTN_KI_PASS(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_KI_AREA:
                                    onClick_ID_BTN_KI_AREA(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GA_NEXT:
                                    onClick_ID_BTN_GA_NEXT(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GA_DEL:
                                    onClick_ID_BTN_GA_DEL(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GA_WHITE:
                                    onClick_ID_BTN_GA_WHITE(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GA_BLACK:
                                    onClick_ID_BTN_GA_BLACK(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GE_SELECT:
                                    onClick_ID_BTN_GE_SELECT(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GE_DEL:
                                    onClick_ID_BTN_GE_DEL(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GE_WHITE:
                                    onClick_ID_BTN_GE_WHITE(SideBtns[buttonIndex]);
                                    break;
                                case GAME_BTN_LIST.ID_BTN_GE_BLACK:
                                    onClick_ID_BTN_GE_BLACK(SideBtns[buttonIndex]);
                                    break;
                            }
                        }
                    });
                    uiButton.onClick.Add(onClickDelegate);
                    Debug.Log($"GamePanelManager: Added UIButton onClick delegate for button {i} ({btnType})");
                }

                // Ensure colliders are enabled
                Collider col = SideBtns[i].GetComponent<Collider>();
                Collider2D col2D = SideBtns[i].GetComponent<Collider2D>();
                if (col != null) col.enabled = true;
                else if (col2D != null) col2D.enabled = true;
            }
        }

        /// <summary>
        /// Setup mouse click handlers for all stones on the board
        /// </summary>
        void SetupStones()
        {
            Debug.Log("GamePanelManager: SetupStones called");

            if (CurrentBoardObj == null)
            {
                Debug.LogWarning("GamePanelManager: CurrentBoardObj is null, cannot setup stones");
                return;
            }

            Debug.Log($"GamePanelManager: CurrentBoardObj name: {CurrentBoardObj.name}, active: {CurrentBoardObj.activeSelf}");

            // Try to find Grid using standard Unity methods
            Transform bgTransform = CurrentBoardObj.transform.Find("bg");
            if (bgTransform == null)
            {
                Debug.LogWarning("GamePanelManager: bg transform not found");
                return;
            }
            
            Transform gridTransform = bgTransform.Find("Grid");
            if (gridTransform == null)
            {
                Debug.LogWarning("GamePanelManager: Grid transform not found, trying alternative method");
                // Try alternative: direct child search
                gridTransform = CurrentBoardObj.transform.GetChild<Transform>("bg/Grid");
                if (gridTransform == null)
                {
                    Debug.LogError("GamePanelManager: Grid transform not found using any method");
                    return;
                }
            }
            
            Debug.Log($"GamePanelManager: Grid found, childCount: {gridTransform.childCount}, boardSize: {m_nBoardSize}");

            // Setup mouse handlers for all board cell positions (not just stones, but the cells themselves)
            int setupCount = 0;
            for (int y = 0; y < m_nBoardSize; y++)
            {
                if (y >= gridTransform.childCount)
                {
                    Debug.LogWarning($"GamePanelManager: Row {y} doesn't exist (grid has {gridTransform.childCount} children)");
                    break;
                }
                
                Transform rowTransform = gridTransform.GetChild(y);
                if (rowTransform == null)
                {
                    Debug.LogWarning($"GamePanelManager: Row {y} transform is null");
                    continue;
                }

                for (int x = 0; x < m_nBoardSize; x++)
                {
                    if (x >= rowTransform.childCount)
                    {
                        Debug.LogWarning($"GamePanelManager: Cell ({x}, {y}) doesn't exist (row has {rowTransform.childCount} children)");
                        break;
                    }
                    
                    Transform cellTransform = rowTransform.GetChild(x);
                    if (cellTransform == null)
                    {
                        Debug.LogWarning($"GamePanelManager: Cell ({x}, {y}) transform is null");
                        continue;
                    }

                    GameObject cellObj = cellTransform.gameObject;
                    if (cellObj == null) continue;

                    // Also get the stone object if it exists
                    Transform stoneTransform = cellTransform.GetChild<Transform>("stone");
                    GameObject stoneObj = stoneTransform != null ? stoneTransform.gameObject : null;

                    // Setup click handler on the cell itself (this will work even when stone is inactive)
                    EnsureGameObjectHasCollider(cellObj);

                    // Setup UIEventListener on the cell
                    UIEventListener cellListener = UIEventListener.Get(cellObj);
                    if (cellListener == null)
                    {
                        cellListener = cellObj.AddComponent<UIEventListener>();
                    }

                    if (cellListener != null)
                    {
                        // Capture coordinates for closure
                        int cellX = x;
                        int cellY = y;
                        GameObject stone = stoneObj;
                        cellListener.onClick = (go) => {
                            Debug.Log($"GamePanelManager: Mouse clicked on cell at ({cellX}, {cellY})");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                // Call onClickStone with coordinates directly instead of relying on GameObject names
                                onClickStoneAtPosition(cellX, cellY);
                            }
                            else
                            {
                                Debug.Log($"GamePanelManager: Cell click ignored - screen touch not enabled");
                            }
                        };
                    }

                    // Also setup on stone if it exists (for redundancy)
                    if (stoneObj != null)
                    {
                        EnsureGameObjectHasCollider(stoneObj);

                        UIEventListener stoneListener = UIEventListener.Get(stoneObj);
                        if (stoneListener == null)
                        {
                            stoneListener = stoneObj.AddComponent<UIEventListener>();
                        }

                        if (stoneListener != null)
                        {
                            // Capture coordinates for closure
                            int stoneX = x;
                            int stoneY = y;
                            stoneListener.onClick = (go) => {
                                Debug.Log($"GamePanelManager: Mouse clicked on stone at ({stoneX}, {stoneY})");
                                if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                                {
                                    // Call onClickStone with coordinates directly instead of relying on GameObject names
                                    onClickStoneAtPosition(stoneX, stoneY);
                                }
                                else
                                {
                                    Debug.Log($"GamePanelManager: Stone click ignored - screen touch not enabled");
                                }
                            };
                        }
                    }

                    // Ensure colliders are enabled
                    Collider col = cellObj.GetComponent<Collider>();
                    Collider2D col2D = cellObj.GetComponent<Collider2D>();
                    if (col != null) col.enabled = true;
                    else if (col2D != null) col2D.enabled = true;
                    
                    setupCount++;
                }
            }
            
            Debug.Log($"GamePanelManager: SetupStones completed, set up {setupCount} cells");
        }

        /// <summary>
        /// Helper method to ensure GameObject has the correct collider type for mouse clicks
        /// </summary>
        void EnsureGameObjectHasCollider(GameObject go)
        {
            if (go == null) return;

            UICamera uiCam = UICamera.FindCameraForLayer(go.layer);
            bool needs2DCollider = false;
            if (uiCam != null)
            {
                needs2DCollider = (uiCam.eventType == UICamera.EventType.UI_2D || uiCam.eventType == UICamera.EventType.World_2D);
            }

            Collider col = go.GetComponent<Collider>();
            Collider2D col2D = go.GetComponent<Collider2D>();

            bool needsReplacement = false;
            if (needs2DCollider && col != null && col2D == null)
            {
                DestroyImmediate(col);
                col = null;
                needsReplacement = true;
            }
            else if (!needs2DCollider && col2D != null && col == null)
            {
                DestroyImmediate(col2D);
                col2D = null;
                needsReplacement = true;
            }

            if (col == null && col2D == null || needsReplacement)
            {
                NGUITools.AddWidgetCollider(go);
                NGUITools.UpdateWidgetCollider(go);
            }
            else
            {
                NGUITools.UpdateWidgetCollider(go);
            }

            col = go.GetComponent<Collider>();
            col2D = go.GetComponent<Collider2D>();
            if (col != null) col.enabled = true;
            else if (col2D != null) col2D.enabled = true;
        }

        /// <summary>
        /// Helper method to ensure UIButton has the correct collider type for mouse clicks
        /// </summary>
        void EnsureButtonHasCollider(UIButton button)
        {
            if (button == null) return;

            UICamera uiCam = UICamera.FindCameraForLayer(button.gameObject.layer);
            bool needs2DCollider = false;
            if (uiCam != null)
            {
                needs2DCollider = (uiCam.eventType == UICamera.EventType.UI_2D || uiCam.eventType == UICamera.EventType.World_2D);
            }

            Collider col = button.GetComponent<Collider>();
            Collider2D col2D = button.GetComponent<Collider2D>();

            bool needsReplacement = false;
            if (needs2DCollider && col != null && col2D == null)
            {
                DestroyImmediate(col);
                col = null;
                needsReplacement = true;
            }
            else if (!needs2DCollider && col2D != null && col == null)
            {
                DestroyImmediate(col2D);
                col2D = null;
                needsReplacement = true;
            }

            if (col == null && col2D == null || needsReplacement)
            {
                NGUITools.AddWidgetCollider(button.gameObject);
                NGUITools.UpdateWidgetCollider(button.gameObject);
            }
            else
            {
                NGUITools.UpdateWidgetCollider(button.gameObject);
            }

            col = button.GetComponent<Collider>();
            col2D = button.GetComponent<Collider2D>();
            if (col != null) col.enabled = true;
            else if (col2D != null) col2D.enabled = true;
        }

    }
}