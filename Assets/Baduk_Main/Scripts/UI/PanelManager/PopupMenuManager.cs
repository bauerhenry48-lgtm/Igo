using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    public class PopupMenuManager : KeyEventHandler
    {
        public GameObject UIManager;

        GAME_MENU_TYPE CurrentMenuType;

        int nSelectedMenu = 0;
        int nBtnCnt = 5;
        bool popup_KeyEnable = false;

        public void showMenu(GAME_MENU_TYPE menuType)
        {
            SetControllerMode((int)Globals.applet_Mode);

            Globals.g_KeyEnable = true;
            popup_KeyEnable = true;

            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
            CurrentMenuType = menuType;
            gameObject.GetComponent<TweenAlpha>().from = 0;
            gameObject.GetComponent<TweenAlpha>().to = 1;
            gameObject.GetComponent<TweenAlpha>().duration = 0.25f;
            gameObject.GetComponent<TweenAlpha>().ResetToBeginning();
            gameObject.GetComponent<TweenAlpha>().PlayForward();

            Invoke("refreshFocusButton", 0.25f);
            
            // Setup mouse click handlers after animation completes
            Invoke("SetupButtons", 0.25f);

        }
        IEnumerator hideMenu(GAME_MENU_ITEMS menuID)
        {
            popup_KeyEnable = false;

            gameObject.GetComponent<TweenAlpha>().from = 1;
            gameObject.GetComponent<TweenAlpha>().to = 0;
            gameObject.GetComponent<TweenAlpha>().duration = 0.33f;
            gameObject.GetComponent<TweenAlpha>().ResetToBeginning();
            gameObject.GetComponent<TweenAlpha>().PlayForward();

            yield return new WaitForSeconds(0.33f);
            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
            Globals.g_KeyEnable = false;
            GamePanelManager.ME.PopupMenu_Callback((int)menuID, CurrentMenuType);
            gameObject.SetActive(false);
        }
        //G_1_M(GAME_MENU_PLAY)------------G_2_M(GAME_MENU_REPLAY)
        public void onClick_ID_MENU_CLOSE()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_CLOSE));
        }
        public void onClick_ID_MENU_RESIGN()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_RESIGN));
        }
        public void onClick_ID_MENU_SAVE()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_SAVE));
        }
        public void onClick_ID_MENU_OPTION()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_OPTION));
        }
        public void onClick_ID_MENU_2TITLE()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_2TITLE));
        }
        //---G_3_M(GAME_MENU_INPUT)
        public void onClick_ID_MENU_INPUTEND()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_INPUTEND));
        }
        //---G_3_M(GAME_MENU_REINPUT)
        public void onClick_ID_MENU_REINPUT()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_REINPUT));
        }

        public void refreshFocusButton()
        {
            for (int i = 0; i < nBtnCnt; i++)
            {
                gameObject.transform.GetChild(i + 2).gameObject.GetComponent<Animator>().enabled = true;
                gameObject.transform.GetChild(i + 2).gameObject.GetComponent<Animator>().Play("MenuBtn_01_4");//focus
            }
            gameObject.transform.GetChild(nSelectedMenu + 2).gameObject.GetComponent<Animator>().Play("MenuBtn_01_1");//sel loop
        }
        private void Update()
        {
            CheckKeyEvent();
            //keyProc();
        }
        void keyProc(KEYS key)
        {
            if (!popup_KeyEnable)
                return;
            if (key == KEYS.UP)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                nSelectedMenu--;
                if (nSelectedMenu < 0)
                    nSelectedMenu = nBtnCnt - 1;
                refreshFocusButton();
            }
            if (key == KEYS.DOWN)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                nSelectedMenu++;
                if (nSelectedMenu >= nBtnCnt)
                    nSelectedMenu = 0;
                refreshFocusButton();
            }
            if (key == KEYS.B) {
                onClick_ID_MENU_CLOSE();
            }
            if (key == KEYS.A)
            {
                
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                if(CurrentMenuType == GAME_MENU_TYPE.GAME_MENU_PLAY)
                {
                    if(nSelectedMenu == 0)
                        onClick_ID_MENU_CLOSE();
                    else if (nSelectedMenu == 1)
                        onClick_ID_MENU_RESIGN();
                    else if (nSelectedMenu == 2)
                        onClick_ID_MENU_SAVE();
                    else if (nSelectedMenu == 3)
                        onClick_ID_MENU_OPTION();
                    else if (nSelectedMenu == 4)
                        onClick_ID_MENU_2TITLE();
                }
                else if (CurrentMenuType == GAME_MENU_TYPE.GAME_MENU_REPLAY)
                {
                    if (nSelectedMenu == 0)
                        onClick_ID_MENU_CLOSE();
                    else if (nSelectedMenu == 1)
                        onClick_ID_MENU_RESIGN();
                    else if (nSelectedMenu == 2)
                        onClick_ID_MENU_SAVE();
                    else if (nSelectedMenu == 3)
                        onClick_ID_MENU_OPTION();
                    else if (nSelectedMenu == 4)
                        onClick_ID_MENU_2TITLE();
                }
                else if (CurrentMenuType == GAME_MENU_TYPE.GAME_MENU_INPUT)
                {
                    if (nSelectedMenu == 0)
                        onClick_ID_MENU_CLOSE();
                    else if (nSelectedMenu == 1)
                        onClick_ID_MENU_INPUTEND();
                    else if (nSelectedMenu == 2)
                        onClick_ID_MENU_SAVE();
                    else if (nSelectedMenu == 3)
                        onClick_ID_MENU_OPTION();
                    else if (nSelectedMenu == 4)
                        onClick_ID_MENU_2TITLE();
                }
                else if (CurrentMenuType == GAME_MENU_TYPE.GAME_MENU_REINPUT)
                {
                    if (nSelectedMenu == 0)
                        onClick_ID_MENU_CLOSE();
                    else if (nSelectedMenu == 1)
                        onClick_ID_MENU_REINPUT();
                    else if (nSelectedMenu == 2)
                        onClick_ID_MENU_SAVE();
                    else if (nSelectedMenu == 3)
                        onClick_ID_MENU_OPTION();
                    else if (nSelectedMenu == 4)
                        onClick_ID_MENU_2TITLE();
                }
                //gameObject.transform.GetChild(nSelectedMenu + 2).gameObject.GetComponent<UIPlayAnimation>().PlayForward();
            }
        }
        public override void OnKeyPress(KEYS key, int nController)
        {
            keyProc(key);
        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }

        /// <summary>
        /// Setup mouse click handlers for all popup menu buttons
        /// </summary>
        void SetupButtons()
        {
            Debug.Log("PopupMenuManager: SetupButtons called");

            if (gameObject == null)
            {
                Debug.LogError("PopupMenuManager: gameObject is null!");
                return;
            }

            // Setup all menu buttons (buttons are at indices 2, 3, 4, 5, 6)
            for (int i = 0; i < nBtnCnt; i++)
            {
                int buttonIndex = i + 2; // Buttons start at index 2
                if (buttonIndex >= gameObject.transform.childCount)
                {
                    Debug.LogWarning($"PopupMenuManager: Button index {buttonIndex} exceeds child count {gameObject.transform.childCount}");
                    continue;
                }

                Transform buttonTransform = gameObject.transform.GetChild(buttonIndex);
                if (buttonTransform == null)
                {
                    Debug.LogWarning($"PopupMenuManager: Button transform at index {buttonIndex} is null");
                    continue;
                }

                GameObject buttonObj = buttonTransform.gameObject;
                if (buttonObj == null)
                {
                    Debug.LogWarning($"PopupMenuManager: Button GameObject at index {buttonIndex} is null");
                    continue;
                }

                // Make sure button is active
                if (!buttonObj.activeSelf)
                {
                    buttonObj.SetActive(true);
                }

                int menuIndex = i; // Capture for closure
                GAME_MENU_TYPE menuType = CurrentMenuType; // Capture current menu type

                // Ensure the GameObject has a collider
                EnsureGameObjectHasCollider(buttonObj);

                // Setup UIEventListener
                UIEventListener listener = UIEventListener.Get(buttonObj);
                if (listener == null)
                {
                    listener = buttonObj.AddComponent<UIEventListener>();
                    Debug.Log($"PopupMenuManager: Created UIEventListener for button {menuIndex}");
                }

                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log($"PopupMenuManager: Mouse clicked on button {menuIndex} (menu type: {menuType})");
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            // Update selected menu and refresh focus
                            nSelectedMenu = menuIndex;
                            refreshFocusButton();
                            
                            // Call the appropriate onClick method based on menu type and index
                            if (menuType == GAME_MENU_TYPE.GAME_MENU_PLAY)
                            {
                                if (menuIndex == 0)
                                    onClick_ID_MENU_CLOSE();
                                else if (menuIndex == 1)
                                    onClick_ID_MENU_RESIGN();
                                else if (menuIndex == 2)
                                    onClick_ID_MENU_SAVE();
                                else if (menuIndex == 3)
                                    onClick_ID_MENU_OPTION();
                                else if (menuIndex == 4)
                                    onClick_ID_MENU_2TITLE();
                            }
                            else if (menuType == GAME_MENU_TYPE.GAME_MENU_REPLAY)
                            {
                                if (menuIndex == 0)
                                    onClick_ID_MENU_CLOSE();
                                else if (menuIndex == 1)
                                    onClick_ID_MENU_RESIGN();
                                else if (menuIndex == 2)
                                    onClick_ID_MENU_SAVE();
                                else if (menuIndex == 3)
                                    onClick_ID_MENU_OPTION();
                                else if (menuIndex == 4)
                                    onClick_ID_MENU_2TITLE();
                            }
                            else if (menuType == GAME_MENU_TYPE.GAME_MENU_INPUT)
                            {
                                if (menuIndex == 0)
                                    onClick_ID_MENU_CLOSE();
                                else if (menuIndex == 1)
                                    onClick_ID_MENU_INPUTEND();
                                else if (menuIndex == 2)
                                    onClick_ID_MENU_SAVE();
                                else if (menuIndex == 3)
                                    onClick_ID_MENU_OPTION();
                                else if (menuIndex == 4)
                                    onClick_ID_MENU_2TITLE();
                            }
                            else if (menuType == GAME_MENU_TYPE.GAME_MENU_REINPUT)
                            {
                                if (menuIndex == 0)
                                    onClick_ID_MENU_CLOSE();
                                else if (menuIndex == 1)
                                    onClick_ID_MENU_REINPUT();
                                else if (menuIndex == 2)
                                    onClick_ID_MENU_SAVE();
                                else if (menuIndex == 3)
                                    onClick_ID_MENU_OPTION();
                                else if (menuIndex == 4)
                                    onClick_ID_MENU_2TITLE();
                            }
                        }
                        else
                        {
                            Debug.Log($"PopupMenuManager: Click ignored - screen touch not enabled");
                        }
                    };

                    listener.onHover = (go, isOver) => {
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch() && isOver)
                        {
                            Debug.Log($"PopupMenuManager: Mouse hovered over button {menuIndex}");
                            nSelectedMenu = menuIndex;
                            refreshFocusButton();
                        }
                    };
                }

                // Also setup UIButton's EventDelegate if it exists
                UIButton uiButton = buttonObj.GetComponent<UIButton>();
                if (uiButton == null)
                {
                    uiButton = buttonObj.GetComponentInChildren<UIButton>();
                }

                if (uiButton != null)
                {
                    EnsureButtonHasCollider(uiButton);
                    // Add our handler to UIButton's onClick as well
                    EventDelegate onClickDelegate = new EventDelegate(() => {
                        Debug.Log($"PopupMenuManager: UIButton clicked on button {menuIndex}");
                        if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                        {
                            nSelectedMenu = menuIndex;
                            refreshFocusButton();
                            
                            // Call the appropriate onClick method (same logic as above)
                            if (menuType == GAME_MENU_TYPE.GAME_MENU_PLAY)
                            {
                                if (menuIndex == 0) onClick_ID_MENU_CLOSE();
                                else if (menuIndex == 1) onClick_ID_MENU_RESIGN();
                                else if (menuIndex == 2) onClick_ID_MENU_SAVE();
                                else if (menuIndex == 3) onClick_ID_MENU_OPTION();
                                else if (menuIndex == 4) onClick_ID_MENU_2TITLE();
                            }
                            else if (menuType == GAME_MENU_TYPE.GAME_MENU_REPLAY)
                            {
                                if (menuIndex == 0) onClick_ID_MENU_CLOSE();
                                else if (menuIndex == 1) onClick_ID_MENU_RESIGN();
                                else if (menuIndex == 2) onClick_ID_MENU_SAVE();
                                else if (menuIndex == 3) onClick_ID_MENU_OPTION();
                                else if (menuIndex == 4) onClick_ID_MENU_2TITLE();
                            }
                            else if (menuType == GAME_MENU_TYPE.GAME_MENU_INPUT)
                            {
                                if (menuIndex == 0) onClick_ID_MENU_CLOSE();
                                else if (menuIndex == 1) onClick_ID_MENU_INPUTEND();
                                else if (menuIndex == 2) onClick_ID_MENU_SAVE();
                                else if (menuIndex == 3) onClick_ID_MENU_OPTION();
                                else if (menuIndex == 4) onClick_ID_MENU_2TITLE();
                            }
                            else if (menuType == GAME_MENU_TYPE.GAME_MENU_REINPUT)
                            {
                                if (menuIndex == 0) onClick_ID_MENU_CLOSE();
                                else if (menuIndex == 1) onClick_ID_MENU_REINPUT();
                                else if (menuIndex == 2) onClick_ID_MENU_SAVE();
                                else if (menuIndex == 3) onClick_ID_MENU_OPTION();
                                else if (menuIndex == 4) onClick_ID_MENU_2TITLE();
                            }
                        }
                    });
                    uiButton.onClick.Add(onClickDelegate);
                }

                // Ensure colliders are enabled
                Collider col = buttonObj.GetComponent<Collider>();
                Collider2D col2D = buttonObj.GetComponent<Collider2D>();
                if (col != null) col.enabled = true;
                else if (col2D != null) col2D.enabled = true;
            }

            Debug.Log($"PopupMenuManager: SetupButtons completed for {nBtnCnt} buttons");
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