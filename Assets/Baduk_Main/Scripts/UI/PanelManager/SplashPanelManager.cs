using System.Collections;
using UnityEngine;

namespace IgoGame
{
    public class SplashPanelManager : KeyEventHandler
    {
        [Header("Splash Panel Settings")]
        public GameObject UIManager;
        public GameObject splashLogo; // The title logo GameObject with Animator
        
        private bool canProceed = false;
        private bool isTransitioning = false;
        private float minDisplayTime = 1.0f;
        private float displayStartTime;

        void Start()
        {
            // Initialize controller mode (required for KeyEventHandler)
            try
            {
                if (Globals.applet_Mode != Applet_MODE.One_Mode)
                {
                    bool bol_value = ControllerAppletScript.ShowControllerSupportApplet(1);
                    if (bol_value == true)
                        Globals.applet_Mode = Applet_MODE.One_Mode;
                    else
                        Globals.applet_Mode = Applet_MODE.Two_Mode;
                }
                SetControllerMode((int)Globals.applet_Mode);
            }
            catch (System.Exception)
            {
                SetControllerMode(1);
            }

            gameObject.SetActive(false);
        }

        public void onStartWindow(WND_LIST prevWndID, bool isBackReq = false)
        {
            gameObject.SetActive(true);
            canProceed = false;
            isTransitioning = false;
            displayStartTime = Time.time;

            // Find CGSShogiWndMgr
            CGSShogiWndMgr windowManager = null;
            
            if (UIManager != null)
            {
                windowManager = UIManager.GetComponent<CGSShogiWndMgr>();
            }
            
            if (windowManager == null)
            {
                windowManager = GameObject.FindFirstObjectByType<CGSShogiWndMgr>();
                if (windowManager != null)
                {
                    UIManager = windowManager.gameObject;
                }
                else
                {
                    Debug.LogError("SplashPanelManager: CGSShogiWndMgr not found in scene!");
                    return;
                }
            }

            windowManager.enableScreenTouch();

            // Play fade-in animation for logo
            // if (splashLogo != null)
            // {
            //     Animator logoAnimator = splashLogo.GetComponent<Animator>();
            //     if (logoAnimator != null && logoAnimator.enabled && logoAnimator.runtimeAnimatorController != null)
            //     {
            //         logoAnimator.Play("B_1_FadeIn_01");
            //     }
            // }
        }

        void Update()
        {
            if (isTransitioning) return;

            CheckKeyEvent();

            // Check if minimum display time has passed
            if (!canProceed && Time.time - displayStartTime >= minDisplayTime)
            {
                canProceed = true;
            }

            // Check for mouse click
            if (canProceed && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
            {
                ProceedToTitle();
            }
        }

        public override void OnKeyPress(KEYS key, int nController)
        {
            if (isTransitioning) return;

            if (key == KEYS.A && canProceed)
            {
                ProceedToTitle();
            }
        }

        public override void OnKeyHold(KEYS key, int nController)
        {
            // Not needed
        }

        void ProceedToTitle()
        {
            if (isTransitioning) return;
            isTransitioning = true;

            if (UIManager != null)
            {
                CGSShogiWndMgr windowManager = UIManager.GetComponent<CGSShogiWndMgr>();
                if (windowManager != null)
                {
                    windowManager.diableScreenTouch();
                }
            }

            // Play fade-out animation only if logo and animator exist and are valid
            // if (splashLogo != null)
            // {
            //     Animator logoAnimator = splashLogo.GetComponent<Animator>();
            //     if (logoAnimator != null && logoAnimator.enabled && 
            //         logoAnimator.isActiveAndEnabled && logoAnimator.runtimeAnimatorController != null)
            //     {
            //         logoAnimator.Play("FadeOut_01");
            //     }
            // }

            StartCoroutine(TransitionToTitle());
        }

        IEnumerator TransitionToTitle()
        {
            yield return new WaitForSeconds(0.3f);

            gameObject.SetActive(false);

            if (UIManager != null)
            {
                CGSShogiWndMgr windowManager = UIManager.GetComponent<CGSShogiWndMgr>();
                if (windowManager != null)
                {
                    windowManager.SwitchWindow(WND_LIST.WND_SPLASH, WND_LIST.WND_TITLE, false);
                }
            }
        }
    }
}

