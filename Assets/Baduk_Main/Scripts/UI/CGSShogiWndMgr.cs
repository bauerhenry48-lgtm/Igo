using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Text;

namespace IgoGame {
    public enum WND_LIST
    {
        WND_NONE = -1,
        WND_GLOBALLOAD = 1,
        WND_LOGO,
        WND_SPLASH,
        WND_TITLE,
        WND_MAINMENU,
        WND_NOR_GAMEMENU,
        WND_SELOPP,
        WND_GAMESET,
        WND_RULESET,
        WND_OPTION,
        WND_RATING,
        WND_CHALLENGE,
        WND_PAIR,
        WND_KIFU_REPLAY,
        WND_KIFU_ARRAY,
        WND_KIFU_SAVE,
        WND_GAME,
        WND_CLUB,
        WND_TEST
    };
    public class CGSShogiWndMgr : MonoBehaviour, MessageControlEvent
    {
      
        public GameObject splashPanel;
        public GameObject titlePanel;
        public GameObject optionPanel;
        public GameObject menuPanel;
        public GameObject playerSelPanel;
        public GameObject rulePanel;
        public GameObject gamePanel;
        public GameObject kifuReadPanel;
        public GameObject kifuSavePanel;
        public GameObject clubPanel;
        public GameObject loadingPanel;
        //
        public GameObject touchBlockPanel;
        //int lastWidth = Screen.width;
        //bool isReseting = false;
        //float ratio = 1;
        void Start()
        {
            //ratio = (float)9 / 16;
            CreateIgoEngine();
            
            // Show splash screen on scene start
            if (splashPanel != null)
            {
                // Wait a frame to ensure everything is initialized
                StartCoroutine(ShowSplashOnStart());
            }
            else
            {
                // If no splash panel, go directly to title
                if (titlePanel != null)
                {
                    SwitchWindow(WND_LIST.WND_NONE, WND_LIST.WND_TITLE, false);
                }
            }
        }
        
        IEnumerator ShowSplashOnStart()
        {
            // Wait one frame to ensure all components are initialized
            yield return null;
            
            // Show splash panel
            SwitchWindow(WND_LIST.WND_NONE, WND_LIST.WND_SPLASH, false);
        }
        private void OnDestroy()
        {
            //DeleteIgoEngine();
            Application.wantsToQuit -= OnWantsToQuit;
        }
        public void SwitchWindow(WND_LIST nPrevWndID, WND_LIST nNextWndId, bool isBackReq = false)
        {
            //loadingPanel.GetComponent<LoadingPanelManager>().ShowLoadingWindow(nPrevWndID, nNextWndId , isBackReq);
            ShowNextWindow(nPrevWndID, nNextWndId, isBackReq);

        }
        public void ShowNextWindow(WND_LIST nPrevWndID, WND_LIST nNextWndId, bool isBackReq = false)
        {
            // Hide all panels first
            HideAllPanels();
            
            switch (nNextWndId)
            {
                case WND_LIST.WND_SPLASH:
                    if (splashPanel != null)
                        splashPanel.GetComponent<SplashPanelManager>().onStartWindow(nPrevWndID, isBackReq);
                    break;
                case WND_LIST.WND_TITLE:
                    if (titlePanel != null)
                        titlePanel.GetComponent<TitlePanelManager>().onStartWindow(nPrevWndID, isBackReq);
                    break;
                case WND_LIST.WND_OPTION:
                    if (optionPanel != null)
                        optionPanel.GetComponent<OptionPanelManager>().onStartWindow(nPrevWndID, isBackReq);
                    break;
                case WND_LIST.WND_NOR_GAMEMENU:
                    if (menuPanel != null)
                        menuPanel.GetComponent<MenuPanelManager>().onStartWindow(nPrevWndID, isBackReq);
                    break;
                case WND_LIST.WND_SELOPP:
                    if (playerSelPanel != null)
                        playerSelPanel.GetComponent<PlayerSelPanelManager >().onStartWindow(nPrevWndID, isBackReq);
                    break;
                case WND_LIST.WND_RULESET:
                    if (rulePanel != null)
                        rulePanel.GetComponent<RulePanelManager>().onStartWindow(nPrevWndID, isBackReq);
                    break;
                case WND_LIST.WND_GAME:
                    if (gamePanel != null)
                        gamePanel.GetComponent<GamePanelManager>().onStartWindow(nPrevWndID, isBackReq);
                    break;
                case WND_LIST.WND_KIFU_ARRAY:
                    if (kifuReadPanel != null)
                        kifuReadPanel.GetComponent<KifuReadPanelManager>().onStartWindow(nPrevWndID, isBackReq);
                    break;
                case WND_LIST.WND_KIFU_SAVE:
                    if (kifuSavePanel != null)
                        kifuSavePanel.GetComponent<KifuSavePanelManager>().onStartWindow(nPrevWndID, isBackReq);
                    break;
                case WND_LIST.WND_CLUB:
                    if (clubPanel != null)
                        clubPanel.GetComponent<ClubPanelManager>().onStartWindow(nPrevWndID, isBackReq);
                    break;
            }
        }
        
        void HideAllPanels()
        {
            if (splashPanel != null) splashPanel.SetActive(false);
            if (titlePanel != null) titlePanel.SetActive(false);
            if (optionPanel != null) optionPanel.SetActive(false);
            if (menuPanel != null) menuPanel.SetActive(false);
            if (playerSelPanel != null) playerSelPanel.SetActive(false);
            if (rulePanel != null) rulePanel.SetActive(false);
            if (gamePanel != null) gamePanel.SetActive(false);
            if (kifuReadPanel != null) kifuReadPanel.SetActive(false);
            if (kifuSavePanel != null) kifuSavePanel.SetActive(false);
            if (clubPanel != null) clubPanel.SetActive(false);
        }
        public void enableScreenTouch()
        {
            touchBlockPanel.GetComponent<UIPanel>().alpha = 0;
        }
        public void diableScreenTouch()
        {
            touchBlockPanel.GetComponent<UIPanel>().alpha = 1;
        }
        public bool isEnableScreenTouch()
        {
            if (touchBlockPanel.GetComponent<UIPanel>().alpha == 0)
                return true;
            return false;
        }
        

        private void CreateIgoEngine()
        {
            if (GameEngineInterface.isFirstEngine == true)
            {
                /*
                string path = Application.dataPath + "/StreamingAssets";
                var japaneseEncoding = System.Text.Encoding.GetEncoding(932);
                byte[] array = japaneseEncoding.GetBytes(path); // Encoding.Unicode.GetBytes(path);
                //Debug.Log("CreateIgoEngine:" + path);
                GameEngineInterface.DoConstructEngine(array);
                */
                string path = Application.dataPath + "/StreamingAssets";
                byte[] array = System.Text.Encoding.UTF8.GetBytes(path);
                GameEngineInterface.DoConstructEngine(array);
            }
        }
        bool isAvailableQuit = false;
        
        void Awake()
        {
            Application.wantsToQuit += OnWantsToQuit;
        }
        
        bool OnWantsToQuit()
        {
            if (isAvailableQuit == false)
            {
                MessageControl.OnShowWindow("終了しますか？", MESSAGE_TYPE.MSG_TYPE_YN, 1001, this);
                return false; // Prevent quit
            }
            return true; // Allow quit
        }
        public void OnClick_MessageControl(int callbackID, int btnIndex)
        {
            //OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_START);
            switch (callbackID)
            {
                case 1001:
                    switch (btnIndex)
                    {
                        case 0://yes
                            isAvailableQuit = true;
                            Application.Quit();
                            break;
                        case 1://no
                            //SetFocus();
                            //isEnableKey = true;
                            break;
                        case 2:
                            break;
                    }
                    break;

            }
        }


    }
}