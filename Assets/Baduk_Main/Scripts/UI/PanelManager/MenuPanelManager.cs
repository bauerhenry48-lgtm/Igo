using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using SFB;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public enum GAMEMENU_BTN_LIST
    {
        IDC_BTN_GAME_NEW = 0,
        IDC_BTN_KIFU_PLAY,
        IDC_BTN_GAME_CONU,
        IDC_BTN_KIFU_INPUT,
        IDC_BTN_COUNT,
        IDC_BTN_CROSS,//back
        IDC_BTN_CIRCLE,//ok
        
    };
    
    public class MenuPanelManager : KeyEventHandler
    {
        public GameObject UIManager;
        public GameObject COMN_nullBlack;
        public GameObject MainPanelUI;
        public GameObject CenterUI;


        [Header("Title UI")]
        public GameObject TopTitlePart;

        [Header("FocusComment UI")]
        public GameObject CommentPart;
        public GameObject commentObj;
        public int m_nPreCommentNum = -1;
        string[] commentContent = new string[(int)GAMEMENU_BTN_LIST.IDC_BTN_COUNT]
                    {
                                "C1_Comment_1",
                                "C1_Comment_3",
                                "C1_Comment_2",
                                "C1_Comment_4",
                    };
        [Header("Bottom Buttons")]
        public GameObject BottomBtnPart;
        public GameObject[] m_btnMenu;

        public GAMEMENU_BTN_LIST nSelectedMenu = GAMEMENU_BTN_LIST.IDC_BTN_GAME_NEW;
        public WND_LIST nPrevWnd = WND_LIST.WND_NONE;
        bool bBackReq;
        
        // Mouse click delay tracking
        GAMEMENU_BTN_LIST? clickedButton = null; // null means no button is clicked
        float clickTime = 0f; // Time when button was clicked

        public static GAMEMENU_BTN_LIST selectedKifuType;//기보열람창으로 갈때 어느 단추에 의하여 갔는가를 판정하기 위하여
        public MenuPanelManager()
        {
            m_nPreCommentNum = -1;
        }
        void panelFadeIn()//show
        {
            MainPanelUI.GetComponent<TweenAlpha>().from = 0;
            MainPanelUI.GetComponent<TweenAlpha>().to = 1;
            MainPanelUI.GetComponent<TweenAlpha>().delay = 0.33f;
            MainPanelUI.GetComponent<TweenAlpha>().duration = 0.67f;
            MainPanelUI.GetComponent<TweenAlpha>().ResetToBeginning();
            MainPanelUI.GetComponent<TweenAlpha>().PlayForward();
        }
        void panelFadeOut()//show
        {
            MainPanelUI.GetComponent<TweenAlpha>().from = 1;
            MainPanelUI.GetComponent<TweenAlpha>().to = 0;
            MainPanelUI.GetComponent<TweenAlpha>().duration = 0.33f;
            MainPanelUI.GetComponent<TweenAlpha>().ResetToBeginning();
            MainPanelUI.GetComponent<TweenAlpha>().PlayForward();
        }

        public void onStartWindow(WND_LIST prevWndID, bool isBackReq = false)
        {
            SetControllerMode((int)Globals.applet_Mode);

            nPrevWnd = prevWndID;
            bBackReq = isBackReq;
            gameObject.SetActive(true);
            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
            OnShowWindow();
            //화면의 시작animation들을 실행시킨다.
            //
            COMN_nullBlack.GetComponent<Animator>().Play("FadeIn_01");//20ms
            panelFadeIn();

            TopTitlePart.GetComponent<Animator>().Play("COMN_FadeIn_01_1");//60ms  옆으로 옮기는 action
            CommentPart.GetComponent<Animator>().Play("COMN_FadeIn_01_3");//60ms  옆으로 옮기는 action
            BottomBtnPart.GetComponent<Animator>().Play("COMN_FadeIn_01_4");//60ms  시작에 버튼을 우로 옮겨준다.
            CenterUI.GetComponent<Animator>().Play("C_1_FadeInBtn_01");//60ms

            //comment
            m_nPreCommentNum = (int)nSelectedMenu;
            Texture tex = Resources.Load("C_1/" + commentContent[(int)nSelectedMenu]) as Texture;
            commentObj.GetComponent<UITexture>().mainTexture = tex;
            
            // Setup mouse click handlers for all buttons
            SetupButtons();
            
            Invoke("onAfterStartAction", 1.0f);
        }
        public void onAfterStartAction()
        {

            //시작animation이 끝난후 처리를 한다.
            SoundManager.ME.SetEnableBGM(true);
            SoundManager.ME.PlayBGM(SND_EFFECT.BGM_SET);
            UpdateBtnFocus();

        }
        IEnumerator onDestoryAction(WND_LIST nextWnd)
        {
            //화면의 끝날때animation들을 실행시킨다.
            COMN_nullBlack.GetComponent<Animator>().Play("FadeOut_01");//20ms disappear효과
            TopTitlePart.GetComponent<Animator>().Play("COMN_FadeOut_01_1");//20ms  옆으로 옮기는 action
            CenterUI.GetComponent<Animator>().Play("C_1_FadeOutBtn_01");//60ms
            panelFadeOut();


            yield return new WaitForSeconds(0.4f);
            StopAllCoroutines();
            gameObject.SetActive(false);
            UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_NOR_GAMEMENU, nextWnd);
            //끝내기animation이 끝난후 처리를 한다.
        }
        //public void onAfterDestoryAction()
        //{
        //    gameObject.SetActive(false);
        //    //끝내기animation이 끝난후 처리를 한다.
        //    switch (nSelectedMenu)
        //    {
        //        case GAMEMENU_BTN_LIST.IDC_BTN_GAME_NEW:
        //            UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_NOR_GAMEMENU, WND_LIST.WND_SELOPP);
        //            break;
        //        case GAMEMENU_BTN_LIST.IDC_BTN_KIFU_PLAY:
        //            break;
        //        case GAMEMENU_BTN_LIST.IDC_BTN_GAME_CONU:
        //            break;
        //        case GAMEMENU_BTN_LIST.IDC_BTN_KIFU_INPUT:
        //            break;
        //        case GAMEMENU_BTN_LIST.IDC_BTN_CROSS:
        //            break;
        //        case GAMEMENU_BTN_LIST.IDC_BTN_CIRCLE:
        //            break;
        //    }
        //}
        
        void OnShowWindow()
        {
            //UpdateBtnFocus();
        }
        public void onClickNewGameBtn()
        {
            nSelectedMenu = GAMEMENU_BTN_LIST.IDC_BTN_GAME_NEW;
            onCommand(nSelectedMenu);
        }
        public void onClickKifuPlayBtn()
        {
            nSelectedMenu = GAMEMENU_BTN_LIST.IDC_BTN_KIFU_PLAY;
            onCommand(nSelectedMenu);

        }
        public void onClickGameContinueBtn()
        {
            nSelectedMenu = GAMEMENU_BTN_LIST.IDC_BTN_GAME_CONU;
            onCommand(nSelectedMenu);
        }
        public void onClickKifuInputBtn()
        {
            nSelectedMenu = GAMEMENU_BTN_LIST.IDC_BTN_KIFU_INPUT;
            onCommand(nSelectedMenu);
        }
        public void onClickBackBtn()
        {
            onCommand(GAMEMENU_BTN_LIST.IDC_BTN_CROSS);
        }
        public void onClickOKBtn()
        {
            onCommand(GAMEMENU_BTN_LIST.IDC_BTN_CIRCLE);
        }


        private void Update()
        {
            for (int i = 0; i < (int)GAMEMENU_BTN_LIST.IDC_BTN_COUNT; i++)
            {
                if (i != (int)nSelectedMenu)
                {
                    AnimatorClipInfo[] m_CurrentClipInfo = m_btnMenu[i].GetComponent<Animator>().GetCurrentAnimatorClipInfo(0);
                    if(m_CurrentClipInfo[0].clip.name == "MenuBtn_01_1")
                        m_btnMenu[i].GetComponent<Animator>().Play("MenuBtn_01_4");
                }
            }

            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;

            CheckKeyEvent();
            
            // Check if 0.1 seconds have passed since click to execute button function
            if (clickTime > 0f && Time.time - clickTime >= 0.1f)
            {
                ExecuteDelayedButtonAction();
                clickTime = 0f; // Reset click time
            }

            //if (Input.GetKeyDown(csKeyCode.KEY_LEFT))
            //    OnKeyDown((DWORD)KEY_CODE.KEY_LEFT);
            //if (Input.GetKeyDown(csKeyCode.KEY_RIGHT))
            //    OnKeyDown((DWORD)KEY_CODE.KEY_RIGHT);
            //if (Input.GetKeyDown(csKeyCode.KEY_UP))
            //    OnKeyDown((DWORD)KEY_CODE.KEY_UP);
            //if (Input.GetKeyDown(csKeyCode.KEY_DOWN))
            //    OnKeyDown((DWORD)KEY_CODE.KEY_DOWN);
            //if (Input.GetKeyDown(csKeyCode.KEY_CIRCLE) || Input.GetKeyDown(csKeyCode.KEY_RETURN))
            //{
            //    SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            //    onCommand(GAMEMENU_BTN_LIST.IDC_BTN_CIRCLE);
            //}
            //if (Input.GetKeyDown(csKeyCode.KEY_CROSS))
            //{
            //    SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            //    onCommand(GAMEMENU_BTN_LIST.IDC_BTN_CROSS);
            //}
        }
        //Coroutine Coroutine_KeyProc = null;

        public void OnKeyDown(KEYS dwKey)
        {
            switch (dwKey)
            {
                case KEYS.LEFT:
                case KEYS.RIGHT:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        nSelectedMenu = ((int)nSelectedMenu % 2) == 1 ? (nSelectedMenu - 1) : (nSelectedMenu + 1);
                        UpdateBtnFocus();
                    }
                    break;
                case KEYS.UP:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        nSelectedMenu -= 2;
                        if (nSelectedMenu < 0)
                            nSelectedMenu = nSelectedMenu + (int)GAMEMENU_BTN_LIST.IDC_BTN_COUNT;
                        UpdateBtnFocus();
                    }
                    break;
                case KEYS.DOWN:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        nSelectedMenu += 2;
                        if (nSelectedMenu >= GAMEMENU_BTN_LIST.IDC_BTN_COUNT)
                            nSelectedMenu = nSelectedMenu - (int)GAMEMENU_BTN_LIST.IDC_BTN_COUNT;
                        UpdateBtnFocus();
                    }
                    break;
                
            }
        }
        //public void OnKeyPress(DWORD dwKey)
        //{
        //    switch (dwKey)
        //    {
        //        case (DWORD)KEY_CODE.KEY_UP:
        //        case (DWORD)KEY_CODE.KEY_DOWN:
        //        case (DWORD)KEY_CODE.KEY_LEFT:
        //        case (DWORD)KEY_CODE.KEY_RIGHT:
        //            OnKeyDown(dwKey);
        //            break;
        //    }
        //}
        public void onCommand(GAMEMENU_BTN_LIST command)
        {
            //단추를 눌렀을떄 처리들
            switch (command)
            {
                case GAMEMENU_BTN_LIST.IDC_BTN_GAME_NEW:
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                        //g_nGameMenuSelect = (int)GAMEMENU_BTN_LIST.IDC_BTN_GAME_NEW;
                        Globals.g_UserInfo.SetGameMode(GAME_MODE.GAME_MODE_NEW);
                        StartCoroutine(onDestoryAction(WND_LIST.WND_SELOPP));
                    }
                    break;
                case GAMEMENU_BTN_LIST.IDC_BTN_KIFU_PLAY:
                    {
                        selectedKifuType = GAMEMENU_BTN_LIST.IDC_BTN_KIFU_PLAY;
                        StartCoroutine(onDestoryAction(WND_LIST.WND_KIFU_ARRAY));


                        ////SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                        ////g_nGameMenuSelect = (int)GAMEMENU_BTN_LIST.IDC_BTN_KIFU_PLAY;

                        ////if (Globals.g_ReplayGameDoc.LoadKifu() == Constants.FALSE)
                        ////    return;
                        //string[] openedFile = StandaloneFileBrowser.OpenFilePanel("Open File", "", "dat", false);
                        //if (openedFile.Length == 0)
                        //{
                        //    return;
                        //}
                        //if (openedFile.Length != 0)
                        //{
                        //    if (Globals.g_ReplayGameDoc.LoadKifu(openedFile[0]) == Constants.FALSE)
                        //        return;
                        //}

                        //if (Globals.IsCpuGame())
                        //    Globals.g_UserInfo.SetGameMode((GAME_MODE)(GAME_MODE.MODE_KIFU_REPLAY | GAME_MODE.GAME_MODE_CPU));
                        //else if (Globals.Is2PGame())
                        //    Globals.g_UserInfo.SetGameMode((GAME_MODE)(GAME_MODE.MODE_KIFU_REPLAY | GAME_MODE.GAME_MODE_2P));
                        //else
                        //{
                        //    return;
                        //}
                        //StartCoroutine(onDestoryAction(WND_LIST.WND_GAME));// WND_KIFU_ARRAY));
                    }
                    break;
                case GAMEMENU_BTN_LIST.IDC_BTN_GAME_CONU:
                    {
                        selectedKifuType = GAMEMENU_BTN_LIST.IDC_BTN_GAME_CONU;
                        StartCoroutine(onDestoryAction(WND_LIST.WND_KIFU_ARRAY));

                        ////SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                        ////g_nGameMenuSelect = (int)GAMEMENU_BTN_LIST.IDC_BTN_GAME_CONU;
                        //string[] openedFile = StandaloneFileBrowser.OpenFilePanel("Open File", "", "dat", false);
                        //if (openedFile.Length == 0)
                        //{
                        //    return;
                        //}
                        //if (openedFile.Length != 0)
                        //{
                        //    if (Globals.g_ReplayGameDoc.LoadKifu(openedFile[0]) == Constants.FALSE)
                        //        return;
                        //}
                        //GAME_MODE gameMode = Globals.g_UserInfo.GetGameMode();
                        //if (Globals.IsCpuGame())
                        //    Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_CPU_CONT);
                        //else if (Globals.Is2PGame() || gameMode == GAME_MODE.MODE_KIFU_INPUT)
                        //    Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_2P_CONT);
                        //else
                        //{
                        //    return;
                        //}
                        //StartCoroutine(onDestoryAction(WND_LIST.WND_GAME));
                    }
                    break;

                case GAMEMENU_BTN_LIST.IDC_BTN_KIFU_INPUT:
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                        //g_nGameMenuSelect = (int)GAMEMENU_BTN_LIST.IDC_BTN_KIFU_INPUT;
                        Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_KIFU_INPUT);
                        StartCoroutine(onDestoryAction(WND_LIST.WND_RULESET));
                    }
                    break;

                case GAMEMENU_BTN_LIST.IDC_BTN_CROSS:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);

                    StartCoroutine(onDestoryAction(WND_LIST.WND_TITLE));
                    break;

                case GAMEMENU_BTN_LIST.IDC_BTN_CIRCLE:
                    if (nSelectedMenu < GAMEMENU_BTN_LIST.IDC_BTN_GAME_NEW || nSelectedMenu >= GAMEMENU_BTN_LIST.IDC_BTN_COUNT)
                        nSelectedMenu = GAMEMENU_BTN_LIST.IDC_BTN_GAME_NEW;
                    onCommand(nSelectedMenu);
                    break;
            }
        }
        
        void UpdateBtnFocus()
        {
            if (nSelectedMenu < 0 || nSelectedMenu >= GAMEMENU_BTN_LIST.IDC_BTN_COUNT)
                nSelectedMenu = GAMEMENU_BTN_LIST.IDC_BTN_GAME_NEW;
            for (int i = 0; i < (int)GAMEMENU_BTN_LIST.IDC_BTN_COUNT; i++)
            {
                m_btnMenu[i].GetComponent<Animator>().enabled = true;
                if ( i == (int)nSelectedMenu)
                    m_btnMenu[(int)nSelectedMenu].GetComponent<Animator>().Play("MenuBtn_01_1");//sel loop
                else
                    m_btnMenu[i].GetComponent<Animator>().Play("MenuBtn_01_4");//focus
            }
            if (gameObject.activeSelf == true)
                StartCoroutine(UpdateComment());
        }
        IEnumerator UpdateComment()
        {
            if (m_nPreCommentNum == (int)nSelectedMenu)
                yield break;
            commentObj.GetComponent<Animator>().Play("FocusInfo_01");//5ms 
            yield return new WaitForSeconds(0.083f);
            Texture tex = Resources.Load("C_1/" + commentContent[(int)nSelectedMenu]) as Texture;
            commentObj.GetComponent<UITexture>().mainTexture = tex;
            commentObj.GetComponent<Animator>().Play("FocusInfo_02");//5ms 
            m_nPreCommentNum = (int)nSelectedMenu;
        }

        public override void OnKeyPress(KEYS key, int nController)
        {
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;

            switch (key)
            {
                case KEYS.LEFT:
                    {
                        OnKeyDown(KEYS.LEFT);
                    }
                    break;
                case KEYS.RIGHT:
                    {
                        OnKeyDown(KEYS.RIGHT);
                    }
                    break;
                case KEYS.UP:
                    {
                        OnKeyDown(KEYS.UP);
                    }
                    break;
                case KEYS.DOWN:
                    {
                        OnKeyDown(KEYS.DOWN);
                    }
                    break;
                case KEYS.A:
                    {
                        UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        onCommand(GAMEMENU_BTN_LIST.IDC_BTN_CIRCLE);
                    }
                    break;
                case KEYS.B:
                    {
                        UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                        onCommand(GAMEMENU_BTN_LIST.IDC_BTN_CROSS);
                    }
                    break;
            }
        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }

        /// <summary>
        /// Setup mouse click handlers for all menu buttons
        /// </summary>
        void SetupButtons()
        {
            Debug.Log("MenuPanelManager: SetupButtons called");

            if (m_btnMenu == null)
            {
                Debug.LogError("MenuPanelManager: m_btnMenu array is null!");
                return;
            }

            // Setup main menu buttons (New Game, Kifu Play, Game Continue, Kifu Input)
            for (int i = 0; i < (int)GAMEMENU_BTN_LIST.IDC_BTN_COUNT && i < m_btnMenu.Length; i++)
            {
                if (m_btnMenu[i] == null)
                {
                    Debug.LogWarning($"MenuPanelManager: m_btnMenu[{i}] is null, skipping...");
                    continue;
                }

                int buttonIndex = i; // Capture for closure
                GAMEMENU_BTN_LIST btnType = (GAMEMENU_BTN_LIST)buttonIndex;

                // Ensure the GameObject has a collider
                EnsureGameObjectHasCollider(m_btnMenu[i]);

                // Setup UIEventListener
                UIEventListener listener = UIEventListener.Get(m_btnMenu[i]);
                if (listener == null)
                {
                    listener = m_btnMenu[i].AddComponent<UIEventListener>();
                    Debug.Log($"MenuPanelManager: Created UIEventListener for button {i} ({btnType})");
                }
                else
                {
                    Debug.Log($"MenuPanelManager: Found existing UIEventListener for button {i} ({btnType})");
                }

                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log($"MenuPanelManager: Mouse clicked on button {buttonIndex} ({btnType})");
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            // Set click state for delayed execution
                            clickedButton = btnType;
                            clickTime = Time.time;
                            nSelectedMenu = btnType;
                            UpdateBtnFocus(); // Update visual immediately
                        }
                        else
                        {
                            Debug.Log($"MenuPanelManager: Click ignored - screen touch not enabled");
                        }
                    };

                    listener.onHover = (go, isOver) => {
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch() && isOver)
                        {
                            Debug.Log($"MenuPanelManager: Mouse hovered over button {buttonIndex} ({btnType})");
                            nSelectedMenu = btnType;
                            UpdateBtnFocus();
                        }
                    };
                }

                // Also setup UIButton's EventDelegate if it exists
                UIButton uiButton = m_btnMenu[i].GetComponent<UIButton>();
                if (uiButton == null)
                {
                    uiButton = m_btnMenu[i].GetComponentInChildren<UIButton>();
                }

                if (uiButton != null)
                {
                    EnsureButtonHasCollider(uiButton);
                    uiButton.onClick.Clear();
                    EventDelegate onClickDelegate = new EventDelegate(() => {
                        Debug.Log($"MenuPanelManager: UIButton clicked on button {buttonIndex} ({btnType})");
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            // Set click state for delayed execution
                            clickedButton = btnType;
                            clickTime = Time.time;
                            nSelectedMenu = btnType;
                            UpdateBtnFocus(); // Update visual immediately
                        }
                    });
                    uiButton.onClick.Add(onClickDelegate);
                }

                // Ensure colliders are enabled
                Collider col = m_btnMenu[i].GetComponent<Collider>();
                Collider2D col2D = m_btnMenu[i].GetComponent<Collider2D>();
                if (col != null) col.enabled = true;
                else if (col2D != null) col2D.enabled = true;
            }

            // Setup bottom buttons (Back and OK)
            if (BottomBtnPart != null)
            {
                // Find Back button (usually the first child or by name)
                Transform backBtnTransform = BottomBtnPart.transform.Find("BackBtn");
                if (backBtnTransform == null && BottomBtnPart.transform.childCount > 0)
                {
                    // Try first child if no "BackBtn" found
                    backBtnTransform = BottomBtnPart.transform.GetChild(0);
                }
                
                if (backBtnTransform != null)
                {
                    GameObject backBtn = backBtnTransform.gameObject;
                    EnsureGameObjectHasCollider(backBtn);
                    UIEventListener backListener = UIEventListener.Get(backBtn);
                    if (backListener == null)
                    {
                        backListener = backBtn.AddComponent<UIEventListener>();
                    }
                    if (backListener != null)
                    {
                        backListener.onClick = (go) => {
                            Debug.Log("MenuPanelManager: Mouse clicked on Back button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                // Set click state for delayed execution
                                clickedButton = GAMEMENU_BTN_LIST.IDC_BTN_CROSS;
                                clickTime = Time.time;
                            }
                        };
                    }
                    // Also setup UIButton if exists
                    UIButton backUIButton = backBtn.GetComponent<UIButton>();
                    if (backUIButton == null)
                    {
                        backUIButton = backBtn.GetComponentInChildren<UIButton>();
                    }
                    if (backUIButton != null)
                    {
                        EnsureButtonHasCollider(backUIButton);
                        backUIButton.onClick.Clear();
                        EventDelegate backDelegate = new EventDelegate(() => {
                            Debug.Log("MenuPanelManager: UIButton clicked on Back button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                // Set click state for delayed execution
                                clickedButton = GAMEMENU_BTN_LIST.IDC_BTN_CROSS;
                                clickTime = Time.time;
                            }
                        });
                        backUIButton.onClick.Add(backDelegate);
                    }
                    Debug.Log("MenuPanelManager: Set up Back button");
                }
                else
                {
                    Debug.LogWarning("MenuPanelManager: Could not find Back button in BottomBtnPart");
                }

                // Find OK button (usually the second child or by name)
                Transform okBtnTransform = BottomBtnPart.transform.Find("OKBtn");
                if (okBtnTransform == null && BottomBtnPart.transform.childCount > 1)
                {
                    // Try second child if no "OKBtn" found
                    okBtnTransform = BottomBtnPart.transform.GetChild(1);
                }
                
                if (okBtnTransform != null)
                {
                    GameObject okBtn = okBtnTransform.gameObject;
                    EnsureGameObjectHasCollider(okBtn);
                    UIEventListener okListener = UIEventListener.Get(okBtn);
                    if (okListener == null)
                    {
                        okListener = okBtn.AddComponent<UIEventListener>();
                    }
                    if (okListener != null)
                    {
                        okListener.onClick = (go) => {
                            Debug.Log("MenuPanelManager: Mouse clicked on OK button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                // Set click state for delayed execution
                                clickedButton = GAMEMENU_BTN_LIST.IDC_BTN_CIRCLE;
                                clickTime = Time.time;
                            }
                        };
                    }
                    // Also setup UIButton if exists
                    UIButton okUIButton = okBtn.GetComponent<UIButton>();
                    if (okUIButton == null)
                    {
                        okUIButton = okBtn.GetComponentInChildren<UIButton>();
                    }
                    if (okUIButton != null)
                    {
                        EnsureButtonHasCollider(okUIButton);
                        okUIButton.onClick.Clear();
                        EventDelegate okDelegate = new EventDelegate(() => {
                            Debug.Log("MenuPanelManager: UIButton clicked on OK button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                // Set click state for delayed execution
                                clickedButton = GAMEMENU_BTN_LIST.IDC_BTN_CIRCLE;
                                clickTime = Time.time;
                            }
                        });
                        okUIButton.onClick.Add(okDelegate);
                    }
                    Debug.Log("MenuPanelManager: Set up OK button");
                }
                else
                {
                    Debug.LogWarning("MenuPanelManager: Could not find OK button in BottomBtnPart");
                }
            }
            else
            {
                Debug.LogWarning("MenuPanelManager: BottomBtnPart is null, cannot set up bottom buttons");
            }

            Debug.Log($"MenuPanelManager: SetupButtons completed - set up {m_btnMenu.Length} center buttons and bottom buttons");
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
            EnsureGameObjectHasCollider(button.gameObject);
        }
        
        /// <summary>
        /// Execute button action after 0.1 second delay
        /// </summary>
        void ExecuteDelayedButtonAction()
        {
            if (clickedButton == null)
                return;
                
            GAMEMENU_BTN_LIST button = clickedButton.Value;
            clickedButton = null;
            
            UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
            SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            onCommand(button);
        }
    }
}