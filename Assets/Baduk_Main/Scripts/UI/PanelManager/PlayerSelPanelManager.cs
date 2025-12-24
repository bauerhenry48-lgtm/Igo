using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public enum SELOPP_BTN_LIST
    {
        IDC_BTN_COM = 0,
        IDC_BTN_HUMAN,
        IDC_BTN_COUNT,//
        IDC_BTN_CROSS,
        IDC_BTN_CIRCLE
    };
    
    public class PlayerSelPanelManager : KeyEventHandler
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
        string[] commentContent = new string[(int)SELOPP_BTN_LIST.IDC_BTN_COUNT]
                    {
                                "C2_Comment_1",
                                "C2_Comment_2",
                    };

        [Header("Bottom Buttons")]
        public GameObject BottomBtnPart;
        public GameObject[] m_btnMenu;


        public SELOPP_BTN_LIST nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_COM;
        public WND_LIST nPrevWnd = WND_LIST.WND_NONE;
        public bool isPrevWinBackReq = true;

        public PlayerSelPanelManager()
        {
            m_nPreCommentNum = -1;
        }
        public void onStartWindow(WND_LIST prevWndID, bool isBackReq = false)
        {
            SetControllerMode((int)Globals.applet_Mode);

            nPrevWnd = prevWndID;
            isPrevWinBackReq = isBackReq;
            gameObject.SetActive(true);
            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
            OnInitWindow();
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
            Texture tex = Resources.Load("C_2/" + commentContent[(int)nSelectedMenu]) as Texture;
            commentObj.GetComponent<UITexture>().mainTexture = tex;

            // Setup mouse click handlers for all buttons
            SetupButtons();

            Invoke("onAfterStartAction", 1.0f);

        }
        public void onAfterStartAction()
        {
            SoundManager.ME.SetEnableBGM(true);
            SoundManager.ME.PlayBGM(SND_EFFECT.BGM_SET);
            //시작animation이 끝난후 처리를 한다.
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
            UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_SELOPP, nextWnd);
            //끝내기animation이 끝난후 처리를 한다.
        }
        public void OnInitWindow()
        {
            if (Globals.IsContinueGame())
            {
                if (Globals.IsCpuGame())
                    nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_COM;
                else
                    nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_HUMAN;
            }
            OnShowWindow();
        }
        void OnShowWindow()
        {
            //UpdateBtnFocus();
        }

        public void onClickComBtn()
        {
            nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_COM;
            onCommand(nSelectedMenu);
        }
        public void onClickHumanBtn()
        {
            nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_HUMAN;
            onCommand(nSelectedMenu);

        }
        public void onClickBackBtn()
        {
            //nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_CROSS;
            onCommand(SELOPP_BTN_LIST.IDC_BTN_CROSS);
        }
        public void onClickOKBtn()
        {
            //nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_CIRCLE;
            onCommand(SELOPP_BTN_LIST.IDC_BTN_CIRCLE);
        }


        private void Update()
        {
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;
            CheckKeyEvent();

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
            //    onCommand(SELOPP_BTN_LIST.IDC_BTN_CIRCLE);
            //}
            //if (Input.GetKeyDown(csKeyCode.KEY_CROSS))
            //{
            //    SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            //    onCommand(SELOPP_BTN_LIST.IDC_BTN_CROSS);
            //}
        }

        public void OnKeyDown(KEYS dwKey)
        {
            switch (dwKey)
            {
                case KEYS.LEFT:
                case KEYS.RIGHT:
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    nSelectedMenu = ((int)nSelectedMenu % 2) == 1 ? SELOPP_BTN_LIST.IDC_BTN_COM : SELOPP_BTN_LIST.IDC_BTN_HUMAN;
                    UpdateBtnFocus();
                    break;
            }
        }
        //public virtual void OnKeyPress(DWORD dwKey)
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
        public void onCommand(SELOPP_BTN_LIST command)
        {
            //단추를 눌렀을떄 처리들
            //nSelectedMenu = command;
            switch (command)
            {
                case SELOPP_BTN_LIST.IDC_BTN_COM:
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        if (Globals.IsNewGame())
                        {
                            //g_nSelOppSelect = (int)SELOPP_BTN_LIST.IDC_BTN_COM;
                            Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_CPU_NEW);
                            StartCoroutine(onDestoryAction(WND_LIST.WND_RULESET));
                        }
                        else if (Globals.IsContinueGame())
                        {
                            //g_nSelOppSelect = (int)SELOPP_BTN_LIST.IDC_BTN_COM;
                            Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_CPU_CONT);
                            StartCoroutine(onDestoryAction(WND_LIST.WND_RULESET));
                        }
                    }
                    break;
                case SELOPP_BTN_LIST.IDC_BTN_HUMAN:
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        if (Globals.IsNewGame())
                        {
                            //g_nSelOppSelect = (int)SELOPP_BTN_LIST.IDC_BTN_HUMAN;
                            Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_2P_NEW);
                            StartCoroutine(onDestoryAction(WND_LIST.WND_RULESET));
                        }
                        else if (Globals.IsContinueGame())
                        {
                            //g_nSelOppSelect = (int)SELOPP_BTN_LIST.IDC_BTN_HUMAN;
                            Globals.g_UserInfo.SetGameMode(GAME_MODE.MODE_2P_CONT);
                            StartCoroutine(onDestoryAction(WND_LIST.WND_RULESET));
                        }
                    }
                    break;
                case SELOPP_BTN_LIST.IDC_BTN_CROSS:
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                    if (isPrevWinBackReq)//게임화면에서 왔을떄 곧장 뒤로 누를떄
                    {
                        StartCoroutine(onDestoryAction(nPrevWnd));
                    }
                    else
                    {//게임화면에서 게임 재개를 눌러 와서 rule창에 갔다가 뒤로 하고 또 뒤로 하면 false가 되서 게임화면으로 안가므로.
                        if(UIManager.GetComponent<CGSShogiWndMgr>().gamePanel.activeSelf == true)
                            StartCoroutine(onDestoryAction(WND_LIST.WND_GAME));
                        else
                            StartCoroutine(onDestoryAction(WND_LIST.WND_NOR_GAMEMENU));
                    }
                    //Destroy(bSwitched ? -1 : WND_NOR_GAMEMENU);
                    break;
                case SELOPP_BTN_LIST.IDC_BTN_CIRCLE:
                    if (nSelectedMenu < SELOPP_BTN_LIST.IDC_BTN_COM || nSelectedMenu >= SELOPP_BTN_LIST.IDC_BTN_CROSS)
                        nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_COM;
                    onCommand(nSelectedMenu);
                    break;
            }
        }
        void UpdateBtnFocus()
        {
            if (nSelectedMenu < 0 || nSelectedMenu >= SELOPP_BTN_LIST.IDC_BTN_COUNT)
                nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_COM;

            for (int i = 0; i < (int)SELOPP_BTN_LIST.IDC_BTN_COUNT; i++)
            {
                m_btnMenu[i].GetComponent<Animator>().enabled = true;
                if (i == (int)nSelectedMenu)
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
            Texture tex = Resources.Load("C_2/" + commentContent[(int)nSelectedMenu]) as Texture;
            commentObj.GetComponent<UITexture>().mainTexture = tex;
            commentObj.GetComponent<Animator>().Play("FocusInfo_02");//5ms 
            m_nPreCommentNum = (int)nSelectedMenu;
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
                        onCommand(SELOPP_BTN_LIST.IDC_BTN_CIRCLE);
                    }
                    break;
                case KEYS.B:
                    {
                        UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                        onCommand(SELOPP_BTN_LIST.IDC_BTN_CROSS);
                    }
                    break;
            }
        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }

        /// <summary>
        /// Setup mouse click handlers for all player selection buttons
        /// </summary>
        void SetupButtons()
        {
            Debug.Log("PlayerSelPanelManager: SetupButtons called");

            if (m_btnMenu == null)
            {
                Debug.LogError("PlayerSelPanelManager: m_btnMenu array is null!");
                return;
            }

            // Setup main menu buttons (COM, HUMAN)
            for (int i = 0; i < (int)SELOPP_BTN_LIST.IDC_BTN_COUNT && i < m_btnMenu.Length; i++)
            {
                if (m_btnMenu[i] == null)
                {
                    Debug.LogWarning($"PlayerSelPanelManager: m_btnMenu[{i}] is null, skipping...");
                    continue;
                }

                int buttonIndex = i;
                SELOPP_BTN_LIST btnType = (SELOPP_BTN_LIST)buttonIndex;

                EnsureGameObjectHasCollider(m_btnMenu[i]);

                UIEventListener listener = UIEventListener.Get(m_btnMenu[i]);
                if (listener == null)
                {
                    listener = m_btnMenu[i].AddComponent<UIEventListener>();
                    Debug.Log($"PlayerSelPanelManager: Created UIEventListener for button {i} ({btnType})");
                }

                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log($"PlayerSelPanelManager: Mouse clicked on button {buttonIndex} ({btnType})");
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            nSelectedMenu = btnType;
                            onCommand(btnType);
                        }
                    };

                    listener.onHover = (go, isOver) => {
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch() && isOver)
                        {
                            Debug.Log($"PlayerSelPanelManager: Mouse hovered over button {buttonIndex} ({btnType})");
                            nSelectedMenu = btnType;
                            UpdateBtnFocus();
                        }
                    };
                }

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
                        Debug.Log($"PlayerSelPanelManager: UIButton clicked on button {buttonIndex} ({btnType})");
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            nSelectedMenu = btnType;
                            onCommand(btnType);
                        }
                    });
                    uiButton.onClick.Add(onClickDelegate);
                }

                Collider col = m_btnMenu[i].GetComponent<Collider>();
                Collider2D col2D = m_btnMenu[i].GetComponent<Collider2D>();
                if (col != null) col.enabled = true;
                else if (col2D != null) col2D.enabled = true;
            }

            // Setup bottom buttons (Back and OK)
            if (BottomBtnPart != null)
            {
                Transform backBtnTransform = BottomBtnPart.transform.Find("BackBtn");
                if (backBtnTransform == null && BottomBtnPart.transform.childCount > 0)
                {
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
                            Debug.Log("PlayerSelPanelManager: Mouse clicked on Back button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickBackBtn();
                            }
                        };
                    }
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
                            Debug.Log("PlayerSelPanelManager: UIButton clicked on Back button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickBackBtn();
                            }
                        });
                        backUIButton.onClick.Add(backDelegate);
                    }
                    Debug.Log("PlayerSelPanelManager: Set up Back button");
                }

                Transform okBtnTransform = BottomBtnPart.transform.Find("OKBtn");
                if (okBtnTransform == null && BottomBtnPart.transform.childCount > 1)
                {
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
                            Debug.Log("PlayerSelPanelManager: Mouse clicked on OK button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickOKBtn();
                            }
                        };
                    }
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
                            Debug.Log("PlayerSelPanelManager: UIButton clicked on OK button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickOKBtn();
                            }
                        });
                        okUIButton.onClick.Add(okDelegate);
                    }
                    Debug.Log("PlayerSelPanelManager: Set up OK button");
                }
            }

            Debug.Log($"PlayerSelPanelManager: SetupButtons completed");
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
    }
}