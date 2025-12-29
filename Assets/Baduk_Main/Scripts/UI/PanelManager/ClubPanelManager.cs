using System.Collections;
using UnityEngine;

namespace IgoGame
{
    /// <summary>
    /// Adapter class to bridge DojoSettingWnd (Club feature) with the current project's window management system
    /// </summary>
    public class ClubPanelManager : KeyEventHandler, MessageControlEvent
    {
        public GameObject UIManager;
        public DojoSettingWnd clubWindow; // Reference to the DojoSettingWnd component
        
        private WND_LIST nPrevWnd = WND_LIST.WND_NONE;
        private bool bBackReq = false;

        void Awake()
        {
            // Get or add DojoSettingWnd component
            if (clubWindow == null)
            {
                clubWindow = GetComponent<DojoSettingWnd>();
                if (clubWindow == null)
                {
                    clubWindow = gameObject.AddComponent<DojoSettingWnd>();
                    Debug.LogWarning("ClubPanelManager: DojoSettingWnd component not found, added automatically. Please configure it in the Inspector.");
                }
            }
        }

        void Update()
        {
            // Delegate key events to DojoSettingWnd
            if (clubWindow != null && clubWindow.IsEnableKey())
            {
                CheckKeyEvent();
            }
        }

        public void onStartWindow(WND_LIST prevWndID, bool isBackReq = false)
        {
            nPrevWnd = prevWndID;
            bBackReq = isBackReq;
            
            if (clubWindow == null)
            {
                Debug.LogError("ClubPanelManager: clubWindow is null! Please assign DojoSettingWnd component in Inspector.");
                return;
            }

            gameObject.SetActive(true);
            
            // Call DojoSettingWnd's OnShowWindow method
            if (clubWindow != null)
            {
                clubWindow.OnShowWindow();
            }
        }

        public void onDestoryAction()
        {
            if (clubWindow == null) return;

            // Call DojoSettingWnd's MyDestroy method to go back to Title
            // Parameters: nTaskID = 1 (Title), nNextWnd = WND_TITLE
            clubWindow.MyDestroy(1, (int)WND_LIST.WND_TITLE);
        }

        public void OnClick_MessageControl(int callbackID, int btnIndex)
        {
            if (clubWindow != null)
            {
                clubWindow.OnClick_MessageControl(callbackID, btnIndex);
            }
        }

        // Required by KeyEventHandler
        public override void OnKeyPress(KEYS key, int nController)
        {
            if (clubWindow != null)
            {
                clubWindow.OnKeyPress(key, nController);
            }
        }

        public override void OnKeyHold(KEYS key, int nController)
        {
            if (clubWindow != null)
            {
                clubWindow.OnKeyHold(key, nController);
            }
        }
    }
}

