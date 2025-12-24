using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    public enum MESSAGE_TYPE
    {
        MSG_TYPE_YN = 0,
        MSG_TYPE_OK,
        MSG_TYPE_COS,//close, other, simulate
        MSG_TYPE_NIGIRI,//KISU, GUSU
        MSG_TYPE_LOAD,
        MSG_TYPE_CNT
    };
    public enum MESSABE_YN_LIST{
        IDYES = 0,
        IDNO = 1,
    };
    //enum{
    //    IDNO = 0,
    //    IDYES,
    //};

    //enum{
    //    IDODD = 0,
    //    IDEVEN,
    //};

    public enum MESSABE_COS_LIST
    {
        IDCANCEL = 0,
        ID_DIFF_RESTART,
        ID_SAME_RESTART
    };
    /////////////////////////////////////////
    //enum {
    //    ID_EDIT_OK = 0,
    //    ID_EDIT_CANCEL,
    //    ID_EDIT_BACK
    //};
    //enum{
    //    IDBLACK = 0,
    //    IDWHITE,
    //};
    //enum{
    //    IDOK = 0,
    //    IDSTOP,
    //};


    public class MessageControl : KeyEventHandler
    {
        public static MessageControl ME;
        public GameObject UIManager;

        //int g_nbtnIndex = 0;
        MESSAGE_TYPE g_bRootIndex;

        public GameObject MainPanelUI;
        public GameObject msgBG;
        public GameObject msgText;
        public GameObject[] btn_root;
        public GameObject[] btns0;//yes no
        public GameObject[] btns1;//ok
        public GameObject[] btns2;//close, open with other setting, open with same setting
        public GameObject[] btns3;//kisu, gusu
        public GameObject loadObj;//Load
        public int idx = 0;

        static private int nCallBackID = -1;
        static private MessageControlEvent targetMsgEvent;

        int nSelectedMenu = 1;
        int nBtnCnt = 1;
        bool message_KeyEnable = false;
        void Awake()
        {
            ME = this;
        }
        public static void OnShowWindow(string msgText, MESSAGE_TYPE msgType, int callBackID = -1, MessageControlEvent targetmsgevent = null)
        {
            ME.g_bRootIndex = msgType;
            nCallBackID = callBackID;
            targetMsgEvent = targetmsgevent;
            ME.OnInitWindow(msgText);

        }
        void OnInitWindow(string str)
        {

            SetControllerMode((int)Globals.applet_Mode);

            msgText.GetComponent<UILabel>().text = str;
            for (int i = 0; i < btn_root.Length; i++)
                btn_root[i].SetActive(false);
            if (loadObj != null)
            {
                loadObj.SetActive(false);
                if (g_bRootIndex == MESSAGE_TYPE.MSG_TYPE_LOAD)
                    loadObj.SetActive(true);
                else
                    btn_root[(int)g_bRootIndex].SetActive(true);
            }
            else if (g_bRootIndex != MESSAGE_TYPE.MSG_TYPE_LOAD)
            {
                btn_root[(int)g_bRootIndex].SetActive(true);
            }
            
            transform.GetComponent<UIPanel>().alpha = 1;
            if(UIManager != null)//바둑교실이 아닌 경우
                UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
            Globals.g_KeyEnable = true;
            ///시작 애니매션 진행
            panelFadeIn();
            if (msgBG != null)
            {
                Animator bgAnimator = msgBG.GetComponent<Animator>();
                if (bgAnimator != null)
                {
                    bgAnimator.Play("MSG_FadeInBtn_01_2");
                }
            }
            if (g_bRootIndex == MESSAGE_TYPE.MSG_TYPE_LOAD)
            {
                StartCoroutine(HideLoadPanel());
                return;
            }
            else
            {
                GameObject btnObj = btn_root[(int)g_bRootIndex];
                if (btnObj != null && btnObj.activeInHierarchy)
                {
                    Animator animator = btnObj.GetComponent<Animator>();
                    if (animator != null)
                    {
                        animator.Play("MSG_FadeInBtn_01_3");
                    }
                }
            }


           

            if (g_bRootIndex == MESSAGE_TYPE.MSG_TYPE_YN)
                nBtnCnt = 2;
            else if (g_bRootIndex == MESSAGE_TYPE.MSG_TYPE_OK)
                nBtnCnt = 1;
            else if (g_bRootIndex == MESSAGE_TYPE.MSG_TYPE_NIGIRI)
                nBtnCnt = 2;
            else if (g_bRootIndex == MESSAGE_TYPE.MSG_TYPE_COS)
                nBtnCnt = 3;
            nSelectedMenu = 1;
            
            // Setup mouse click handlers for buttons
            SetupButtons();
            
            Invoke("refreshFocusButton", 0.2f);
        }
        public void OnClickButton(MessageControlClick btn)
        {
            //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            StartCoroutine(HidePanel(btn));
        }
        IEnumerator HideLoadPanel()
        {
            yield return new WaitForSeconds(2.0f);
            panelFadeOut();
            msgBG.GetComponent<Animator>().Play("MSG_FadeOutBtn_01_2");
            yield return new WaitForSeconds(0.2f);

            transform.GetComponent<UIPanel>().alpha = 0;
            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();

            targetMsgEvent.OnClick_MessageControl(nCallBackID, 12012);
            Globals.g_KeyEnable = false;
            message_KeyEnable = false;
        }
        IEnumerator HidePanel(MessageControlClick btn)
        {
            if (UIManager != null)//바둑교실이 아닌 경우
            {
                //마감 애니매션
                panelFadeOut();
                msgBG.GetComponent<Animator>().Play("MSG_FadeOutBtn_01_2");
                yield return new WaitForSeconds(0.2f);

                transform.GetComponent<UIPanel>().alpha = 0;
                Globals.g_KeyEnable = false;
                UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
                message_KeyEnable = false;
                targetMsgEvent.OnClick_MessageControl(nCallBackID, btn.btnIndex);
            }
            else//바둑교실인 경우  끄기 동작만 이므로
            {
                transform.GetComponent<UIPanel>().alpha = 0;
                targetMsgEvent.OnClick_MessageControl(nCallBackID, btn.btnIndex);
            }
                                  
            
        }

        void panelFadeIn()//show
        {
            MainPanelUI.GetComponent<TweenAlpha>().from = 0;
            MainPanelUI.GetComponent<TweenAlpha>().to = 1;
            MainPanelUI.GetComponent<TweenAlpha>().duration = 0.166f;
            MainPanelUI.GetComponent<TweenAlpha>().ResetToBeginning();
            MainPanelUI.GetComponent<TweenAlpha>().PlayForward();
        }
        void panelFadeOut()//show
        {
            MainPanelUI.GetComponent<TweenAlpha>().from = 1;
            MainPanelUI.GetComponent<TweenAlpha>().to = 0;
            MainPanelUI.GetComponent<TweenAlpha>().duration = 0.166f;
            MainPanelUI.GetComponent<TweenAlpha>().ResetToBeginning();
            MainPanelUI.GetComponent<TweenAlpha>().PlayForward();
        }

        public void refreshFocusButton()
        {
            for (int i = 0; i < nBtnCnt; i++)
            {
                btn_root[(int)g_bRootIndex].transform.GetChild(i).gameObject.GetComponent<Animator>().enabled = true;
                btn_root[(int)g_bRootIndex].transform.GetChild(i).gameObject.GetComponent<Animator>().Play("MenuBtn_01_4");//focus
            }
            //Debug.Log(nSelectedMenu);
            btn_root[(int)g_bRootIndex].transform.GetChild(nSelectedMenu - 1).gameObject.GetComponent<Animator>().Play("MenuBtn_01_1");//sel loop
            message_KeyEnable = true;
        }
        private void Update()
        {
            if (g_bRootIndex == MESSAGE_TYPE.MSG_TYPE_LOAD)
                return;
            CheckKeyEvent();
            
        }
        void keyProc(KEYS key)
        {
            if (!message_KeyEnable)
                return;
            if (key == KEYS.LEFT)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                nSelectedMenu--;
                if (nSelectedMenu < 1)
                    nSelectedMenu = nBtnCnt;
                refreshFocusButton();
            }
            if (key == KEYS.RIGHT)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                nSelectedMenu++;
                if (nSelectedMenu > nBtnCnt)
                    nSelectedMenu = 1;
                refreshFocusButton();
            }
            if (key == KEYS.A)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                MessageControlClick btn = btn_root[(int)g_bRootIndex].transform.GetChild(nSelectedMenu - 1).gameObject.GetComponent<MessageControlClick>();
                StartCoroutine(HidePanel(btn));


                //onCommand(nSelectedMenu);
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
        /// Setup mouse click handlers for all message dialog buttons
        /// </summary>
        void SetupButtons()
        {
            Debug.Log("MessageControl: SetupButtons called");

            if (btn_root == null || g_bRootIndex < 0 || (int)g_bRootIndex >= btn_root.Length)
                return;

            GameObject activeBtnRoot = btn_root[(int)g_bRootIndex];
            if (activeBtnRoot == null || !activeBtnRoot.activeInHierarchy)
                return;

            // Setup buttons for the active message type
            for (int i = 0; i < nBtnCnt; i++)
            {
                if (i >= activeBtnRoot.transform.childCount)
                    continue;

                GameObject btnObj = activeBtnRoot.transform.GetChild(i).gameObject;
                if (btnObj == null)
                    continue;

                MessageControlClick msgClick = btnObj.GetComponent<MessageControlClick>();
                if (msgClick == null)
                    continue;

                EnsureGameObjectHasCollider(btnObj);
                UIEventListener listener = UIEventListener.Get(btnObj);
                if (listener != null)
                {
                    MessageControlClick capturedClick = msgClick; // Capture for closure
                    listener.onClick = (go) => {
                        Debug.Log($"MessageControl: Mouse clicked on button {capturedClick.btnIndex}");
                        OnClickButton(capturedClick);
                    };
                }
            }

            Debug.Log("MessageControl: SetupButtons completed");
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
    }
}