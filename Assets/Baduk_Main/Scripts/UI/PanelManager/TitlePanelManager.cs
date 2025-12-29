using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    public enum TITLE_BTN_LIST
    {
        IDC_BTN_GAME = 0,
        IDC_BTN_GAME2,
        IDC_BTN_OPTION,
        IDC_BTN_SCHOOL,
        IDC_BTN_DRILL,
        IDC_BTN_COUNT,
    };
    public enum HoldBtnState
    {
        none = 0,
        first,
        firstafter,
    }
    public class TitlePanelManager : KeyEventHandler, MessageControlEvent
    {
        public static string IDS_LOAD_MSG = "データを書き込んでいます。電源を切らずにお待ちください。";

        public GameObject UIManager;

        public GameObject COMN_nullBlack;
        public GameObject B1_titleLogo_1;
        public GameObject[] Buttons;

        public static TITLE_BTN_LIST nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME;
        public WND_LIST nPrevWnd = WND_LIST.WND_NONE;

        bool bBackReq = false;
        TITLE_BTN_LIST? hoveredButton = null; // Track which button is currently hovered (null if none)

        public void Start()
        {
            //UnityEditor.PlayerSettings.MTRendering = false;
            if (Globals.applet_Mode != Applet_MODE.One_Mode)
            {
                bool bol_value = ControllerAppletScript.ShowControllerSupportApplet(1);
                if (bol_value == true)
                    Globals.applet_Mode = Applet_MODE.One_Mode;
                else
                    Globals.applet_Mode = Applet_MODE.Two_Mode;
            }
            SetControllerMode((int)Globals.applet_Mode);
            
            // Fix UICamera settings for mouse clicks

            onStartWindow(nPrevWnd);
        }
        public void onStartWindow(WND_LIST prevWndID, bool isBackReq = false)
        {
            nPrevWnd = prevWndID;
            bBackReq = isBackReq;
            gameObject.SetActive(true);

            // Safety checks for required components
            if (UIManager == null)
            {
                Debug.LogError("TitlePanelManager: UIManager is not assigned!");
                return;
            }
            if (B1_titleLogo_1 == null)
            {
                Debug.LogError("TitlePanelManager: B1_titleLogo_1 is not assigned!");
                return;
            }
            if (COMN_nullBlack == null)
            {
                Debug.LogError("TitlePanelManager: COMN_nullBlack is not assigned!");
                return;
            }
            if (Buttons == null || Buttons.Length < (int)TITLE_BTN_LIST.IDC_BTN_COUNT)
            {
                Debug.LogError($"TitlePanelManager: Buttons array is null or too small! Expected {(int)TITLE_BTN_LIST.IDC_BTN_COUNT} buttons, but got {(Buttons == null ? 0 : Buttons.Length)}");
                return;
            }

            // Ensure controller mode is set when window starts (important for input to work)
            // This ensures input works even if Start() was called before the panel was active
            if (Globals.applet_Mode != Applet_MODE.One_Mode)
            {
                try
                {
                    bool bol_value = ControllerAppletScript.ShowControllerSupportApplet(1);
                    if (bol_value == true)
                        Globals.applet_Mode = Applet_MODE.One_Mode;
                    else
                        Globals.applet_Mode = Applet_MODE.Two_Mode;
                }
                catch (System.Exception)
                {
                    // Fallback if controller initialization fails (e.g., in editor)
                    Globals.applet_Mode = Applet_MODE.One_Mode;
                }
            }
            SetControllerMode((int)Globals.applet_Mode);

            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
            //화면의 시작animation들을 실행시킨다.
            B1_titleLogo_1.GetComponent<Animator>().Play("B_1_FadeIn_01");
            COMN_nullBlack.GetComponent<Animator>().Play("FadeIn_01");
            for (int i = 0; i < (int)TITLE_BTN_LIST.IDC_BTN_COUNT; i++)
            {
                if (Buttons[i] != null)
                {
                    Buttons[i].GetComponent<Animator>().enabled = true;
                    Buttons[i].GetComponent<Animator>().Play("B_1_FadeIn_02");//fadeIn means appear  20ms
                }
                else
                {
                    Debug.LogWarning($"TitlePanelManager: Buttons[{i}] is null!");
                }
            }

            // Setup mouse click handlers for all buttons immediately
            SetupButtons();

            if (Globals.g_ReplayGameDoc.IsExistUserData())
            {
                Globals.g_ReplayGameDoc.AutoLoadUserData();
            }
            else
            {
                Globals.g_ReplayGameDoc.AutoSaveUserData();
                MessageControl.OnShowWindow(TitlePanelManager.IDS_LOAD_MSG, MESSAGE_TYPE.MSG_TYPE_LOAD, 1001, this);
            }
            Invoke("onAfterStartAction", 0.5f);
        }
        public void onAfterStartAction()
        {
            //시작animation이 끝난후 처리를 한다.
            SoundManager.ME.SetEnableBGM(true);
            SoundManager.ME.PlayBGM(SND_EFFECT.BGM_OPEN);
            refreshFocusButton();
            
            // Ensure buttons are set up after animations complete
            SetupButtons();
        }
        //------------end process------------
        public void onDestoryAction()
        {
            StopAllCoroutines();
            //화면의 끝날때animation들을 실행시킨다.
            COMN_nullBlack.GetComponent<Animator>().Play("FadeOut_01");//disappear효과
            Invoke("onAfterDestoryAction", 0.3f);
        }
        public void onAfterDestoryAction()
        {
            gameObject.SetActive(false);
            //끝내기animation이 끝난후 처리를 한다.
            switch (nSelectedMenu)
            {
                case TITLE_BTN_LIST.IDC_BTN_GAME:
                    UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_TITLE, WND_LIST.WND_NOR_GAMEMENU, false);
                    break;
                case TITLE_BTN_LIST.IDC_BTN_GAME2:
                    UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_TITLE, WND_LIST.WND_NOR_GAMEMENU, false);
                    break;
                case TITLE_BTN_LIST.IDC_BTN_OPTION:
                    UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_TITLE, WND_LIST.WND_OPTION, false);
                    break;
                case TITLE_BTN_LIST.IDC_BTN_SCHOOL:
                    UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("logo");
                    break;
                case TITLE_BTN_LIST.IDC_BTN_DRILL:
                    UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("BadukDrill");
                    break;

            }
        }
        public void onCommand(TITLE_BTN_LIST nCmd)
        {
            //단추를 눌렀을떄 처리들
            nSelectedMenu = nCmd;
            switch (nSelectedMenu)
            {
                case TITLE_BTN_LIST.IDC_BTN_GAME:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                    onDestoryAction();
                    break;
                case TITLE_BTN_LIST.IDC_BTN_GAME2:
                    onDestoryAction();
                    break;
                case TITLE_BTN_LIST.IDC_BTN_OPTION:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                    onDestoryAction();
                    break;
                case TITLE_BTN_LIST.IDC_BTN_SCHOOL:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                    onDestoryAction();
                    break;
                case TITLE_BTN_LIST.IDC_BTN_DRILL:
                    onDestoryAction();
                    break;
            }
        }
        //------------buttons process------------
        public void onClickGameBtn()
        {
            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME;
            onCommand(nSelectedMenu);
        }

        public void onClickGame2Btn()
        {
            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME2;
            onCommand(nSelectedMenu);
        }

        public void onClickOptionBtn()
        {
            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_OPTION;
            onCommand(nSelectedMenu);
        }

        public void onClickSchoolBtn()
        {
            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_SCHOOL;
            onCommand(nSelectedMenu);

        }

        public void onClickDRILLBtn()
        {
            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_DRILL;
            onCommand(nSelectedMenu);
        }

        public void refreshFocusButton()
        {
            // Determine which button should have the selected animation
            // Priority: hovered button > keyboard-selected button
            TITLE_BTN_LIST buttonToHighlight = hoveredButton ?? nSelectedMenu;
            
            for (int i = 0; i < (int)TITLE_BTN_LIST.IDC_BTN_COUNT; i++)
            {
                Buttons[i].GetComponent<Animator>().enabled = true;
                if (i == (int)buttonToHighlight)
                {
                    Buttons[i].GetComponent<Animator>().Play("MenuBtn_01_1");//sel loop
                }
                else
                {
                Buttons[i].GetComponent<Animator>().Play("MenuBtn_01_4");//focus
                }
            }
        }

        private void Update()
        {
            CheckKeyEvent();


        }

        public override void OnKeyPress(KEYS key, int nController)
        {
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;

            switch (key)
            {
                case KEYS.LEFT:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_OPTION)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME2;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_GAME)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_OPTION;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_SCHOOL)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_DRILL;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_GAME2)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_DRILL)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_SCHOOL;
                        refreshFocusButton();
                    }
                    break;
                case KEYS.RIGHT:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_OPTION)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_GAME)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME2;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_SCHOOL)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_DRILL;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_GAME2)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_OPTION;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_DRILL)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_SCHOOL;
                        refreshFocusButton();
                    }
                    break;
                case KEYS.UP:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_OPTION)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_GAME)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_SCHOOL;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_SCHOOL)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_GAME2)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_DRILL;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_DRILL)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME2;
                        refreshFocusButton();
                    }
                    break;
                case KEYS.DOWN:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_OPTION)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_SCHOOL;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_GAME)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_SCHOOL;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_SCHOOL)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_GAME2)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_DRILL;
                        else if (nSelectedMenu == TITLE_BTN_LIST.IDC_BTN_DRILL)
                            nSelectedMenu = TITLE_BTN_LIST.IDC_BTN_GAME2;
                        refreshFocusButton();
                    }
                    break;
                case KEYS.A:
                    {
                        UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        Buttons[(int)nSelectedMenu].GetComponent<Animator>().enabled = true;
                        Buttons[(int)nSelectedMenu].GetComponent<Animator>().Play("MenuBtn_01_2");//click
                        onCommand(nSelectedMenu);
                    }
                    break;
                case KEYS.X:
#if UNITY_SWITCH
                    nn.offlineWeb.ShowHtmlPage("Manual/manualJapanese.htdocs/index.htm");
#else
                    // Offline web browser is only available on Nintendo Switch
                    Debug.Log("Manual feature is only available on Nintendo Switch platform.");
#endif
                    break;
            }
        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }

        public void OnClick_MessageControl(int callbackID, int btnIndex)
        {
        }

        /// <summary>
        /// Setup mouse click handlers for all title buttons
        /// </summary>
        void SetupButtons()
        {
            Debug.Log("TitlePanelManager: SetupButtons called");

            if (Buttons == null)
            {
                Debug.LogError("TitlePanelManager: Buttons array is null!");
                return;
            }

            // Setup each button in the Buttons array
            for (int i = 0; i < (int)TITLE_BTN_LIST.IDC_BTN_COUNT && i < Buttons.Length; i++)
            {
                if (Buttons[i] == null)
                {
                    Debug.LogWarning($"TitlePanelManager: Buttons[{i}] is null, skipping...");
                    continue;
                }

                int buttonIndex = i; // Capture for closure
                TITLE_BTN_LIST btnType = (TITLE_BTN_LIST)buttonIndex;

                // Always ensure the main GameObject has a collider first
                EnsureGameObjectHasCollider(Buttons[i]);
                
                // Verify collider exists and is enabled
                Collider col = Buttons[i].GetComponent<Collider>();
                Collider2D col2D = Buttons[i].GetComponent<Collider2D>();
                if (col == null && col2D == null)
                {
                    Debug.LogWarning($"TitlePanelManager: Button {i} ({btnType}) has no collider after EnsureGameObjectHasCollider!");
                }
                else
                {
                    Debug.Log($"TitlePanelManager: Button {i} ({btnType}) has collider - Type: {(col != null ? "3D" : "2D")}, Enabled: {(col != null ? col.enabled : col2D.enabled)}");
                }

                // Find UIButton component (might be on the GameObject or a child)
                UIButton uiButton = Buttons[i].GetComponent<UIButton>();
                if (uiButton == null)
                {
                    uiButton = Buttons[i].GetComponentInChildren<UIButton>();
                }

                // Setup UIEventListener on the main GameObject (this is the most reliable)
                UIEventListener listener = UIEventListener.Get(Buttons[i]);
                if (listener == null)
                {
                    // If listener doesn't exist, create it
                    listener = Buttons[i].AddComponent<UIEventListener>();
                    Debug.Log($"TitlePanelManager: Created UIEventListener for button {i} ({btnType})");
                }
                else
                {
                    Debug.Log($"TitlePanelManager: Found existing UIEventListener for button {i} ({btnType})");
                }
                
                if (listener != null)
                {
                    // Clear any existing handlers and set new ones
                    listener.onClick = (go) => {
                        Debug.Log($"TitlePanelManager: Mouse clicked on button {buttonIndex} ({btnType})");
                        // Only check if screen touch is enabled, not g_KeyEnable (which blocks keyboard, not mouse)
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            OnButtonClicked(btnType);
                        }
                        else
                        {
                            Debug.Log($"TitlePanelManager: Click ignored - screen touch not enabled");
                        }
                    };
                    
                    // Setup hover handlers for animation
                    listener.onHover = (go, isOver) => {
                        // Only check if screen touch is enabled for hover
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            OnButtonHover(btnType, isOver);
                        }
                    };
                }

                // Also setup UIButton's EventDelegate if it exists
                if (uiButton != null)
                {
                    EnsureButtonHasCollider(uiButton);
                    
                    // Clear existing delegates and add new one
                    uiButton.onClick.Clear();
                    EventDelegate onClickDelegate = new EventDelegate(() => {
                        Debug.Log($"TitlePanelManager: UIButton clicked on button {buttonIndex} ({btnType})");
                        // Only check if screen touch is enabled, not g_KeyEnable (which blocks keyboard, not mouse)
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            OnButtonClicked(btnType);
                        }
                        else
                        {
                            Debug.Log($"TitlePanelManager: Click ignored - screen touch not enabled");
                        }
                    });
                    uiButton.onClick.Add(onClickDelegate);
                }

                // Final check: ensure colliders are enabled
                col = Buttons[i].GetComponent<Collider>();
                col2D = Buttons[i].GetComponent<Collider2D>();
                if (col != null)
                {
                    col.enabled = true;
                    Debug.Log($"TitlePanelManager: Enabled 3D collider for button {i} ({btnType})");
                }
                else if (col2D != null)
                {
                    col2D.enabled = true;
                    Debug.Log($"TitlePanelManager: Enabled 2D collider for button {i} ({btnType})");
                }
            }

            Debug.Log($"TitlePanelManager: SetupButtons completed - set up {Buttons.Length} buttons");
        }

        /// <summary>
        /// Handle button click - calls the appropriate onClick method
        /// </summary>
        void OnButtonClicked(TITLE_BTN_LIST btnType)
        {
            switch (btnType)
            {
                case TITLE_BTN_LIST.IDC_BTN_GAME:
                    onClickGameBtn();
                    break;
                case TITLE_BTN_LIST.IDC_BTN_GAME2:
                    onClickGame2Btn();
                    break;
                case TITLE_BTN_LIST.IDC_BTN_OPTION:
                    onClickOptionBtn();
                    break;
                case TITLE_BTN_LIST.IDC_BTN_SCHOOL:
                    onClickSchoolBtn();
                    break;
                case TITLE_BTN_LIST.IDC_BTN_DRILL:
                    onClickDRILLBtn();
                    break;
            }
        }

        /// <summary>
        /// Handle button hover - plays animation when mouse hovers over button
        /// Only one button can have the selected animation at a time (hover takes priority over keyboard selection)
        /// </summary>
        void OnButtonHover(TITLE_BTN_LIST btnType, bool isOver)
        {
            int buttonIndex = (int)btnType;
            if (buttonIndex < 0 || buttonIndex >= Buttons.Length || Buttons[buttonIndex] == null)
                return;

            if (isOver)
            {
                // On hover: set this button as hovered and update animations
                hoveredButton = btnType;
                Debug.Log($"TitlePanelManager: Mouse hovered over button {buttonIndex} ({btnType})");
            }
            else
            {
                // On unhover: clear hover state
                if (hoveredButton == btnType)
                {
                    hoveredButton = null;
                    Debug.Log($"TitlePanelManager: Mouse unhovered from button {buttonIndex} ({btnType})");
                }
            }
            
            // Refresh all button animations to ensure only one has selected animation
            refreshFocusButton();
        }

        /// <summary>
        /// Helper method to ensure button has the correct collider type for mouse clicks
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

        /// <summary>
        /// Helper method to ensure GameObject has collider (when no UIButton component)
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
    }
}