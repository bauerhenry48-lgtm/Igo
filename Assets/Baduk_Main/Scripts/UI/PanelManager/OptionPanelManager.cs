using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OYC.TransformUtil;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public class OPTION_STATE
    {
        public BOOL bVisible;
        public BOOL bEnable;
        public BOOL bFocus;
        public OPTION_STATE()
        {
            bVisible = Constants.TRUE;
            bEnable = Constants.TRUE;
            bFocus = Constants.TRUE;
        }
    };
    public enum OPPTION_KEY_BTN_LIST
    {
        IDC_BTN_KEY_L = 0,
        IDC_BTN_KEY_R,
        IDC_BTN_KEY_CIRCLE,
        IDC_BTN_KEY_CROSS,
        IDC_BTN_KEY_START,
    };

    public class OptionPanelManager : KeyEventHandler, MessageControlEvent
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

        [Header("Bottom Buttons")]
        public GameObject BottomBtnPart;
        public GameObject[] BottomBtns;
        public Texture[] BottomBtnTextures;

        [Header("Buttons")]
        public GameObject LeftTabBtn;
        public GameObject RightTabBtn;

        [Header("Page Buttons")]
        public GameObject pageBtn1;
        public GameObject pageBtn2;
        public GameObject pageBtn3;
        public GameObject pageBtn4;

        [Header("Others")]
        public GameObject[] Tabs;
        public GameObject[] Settings;
        public int m_nPreCommentNum;
        public WND_LIST nPrevWnd = WND_LIST.WND_NONE;
        bool bBackReq;

        OptionSetInfo m_Option;//Globals의 g_OptionInfo의 m_option과 같다.( static g_OptionInfo의 m_option는 창조시 표준값으로 초기화된다.)
        //back를 눌렀을때 이전값으로 초기화할떄 쓴다.
        public static int OPTION_ITEM_COUNT = 4;
        string[][] opContent = new string[(int)OptionSetInfo_Values.OP_MAX][]
            {
                new string[] { "OP1_txtB08", "OP1_txtB09", "OP1_txtB10", "OP1_txtB11", "OP1_txtB02" },
                new string[] { "OP1_txtB01", "OP1_txtB02" },
                new string[] { "OP1_txtB08", "OP1_txtB09", "OP1_txtB10", "OP1_txtB11" },
                new string[] { "OP1_txtB01", "OP1_txtB02" },
                new string[] { "OP1_txtB01", "OP1_txtB02" },
                new string[] { "OP1_txtB04", "OP1_txtB14", "OP1_txtB15", "OP1_txtB16", "OP1_txtB17", "OP1_txtB18", "OP1_txtB19", "OP1_txtB20", "OP1_txtB21", "OP1_txtB22", "OP1_txtB23"},
                new string[] { "OP1_txtB05", "OP1_txtB06", "OP1_txtB07" },
                new string[] { "OP1_txtB01", "OP1_txtB02" },
                new string[] { "OP1_txtB01", "OP1_txtB02" },
                new string[] { "OP1_txtB12", "OP1_txtB13", "OP1_txtB02"}
            };
        string[] commentContent = new string[(int)OptionSetInfo_Values.OP_MAX]
            {
                "OP1_Comment_01",
                "OP1_Comment_02",
                "OP1_Comment_03",
                "OP1_Comment_04",
                "OP1_Comment_05",
                "OP1_Comment_06",
                "OP1_Comment_07",
                "OP1_Comment_08",
                "OP1_Comment_09",
                "OP1_Comment_10",
            };
        public static string IDS_INIT_OPTIONS = "すべてのゲーム環境設定を初期状態に戻します。\nよろしいですか？\n（この処理は元に戻せませんのでご注意ください）";



        //-----------------
        //BOOL m_bSwitching; // TRUE:Now SwitchWindow Proc, FALSE:Now Main Run Proc

        public OptionPanelManager()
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
            updateBtnTextures();

            nPrevWnd = prevWndID;
            bBackReq = isBackReq;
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

            // Setup mouse click handlers for all buttons
            SetupButtons();

            //Invoke("onAfterStartAction", 1.0f);
        }
        public void onAfterStartAction()
        {
            //시작animation이 끝난후 처리를 한다.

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
            UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_OPTION, nextWnd);
            //끝내기animation이 끝난후 처리를 한다.
        }
        public void OnInitWindow()
        {
            m_Option = Globals.g_OptionInfo.GetOptionSetInfo().getCloneObject();
            Globals.g_OptionInfo.SelectTab(0);
            Globals.g_OptionInfo.SelectFocus(0);

            UpdateTab();
            StartCoroutine(TabShowAnim(0));
            Tabs[1].SetActive(false);
            Tabs[2].SetActive(false);
        }

        //---bottom buttons process
        public void onClickBackBtn()
        {
            OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_CROSS);
            //UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_OPTION, WND_LIST.WND_TITLE);
        }
        public void onClickResetBtn()
        {
            OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_START);
        }
        public void onClickOKbtn()
        {
            OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_CIRCLE);
            //UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_OPTION, WND_LIST.WND_TITLE);
        }
        //---button process
        public void onClickTab1()
        {
            onClickTab(0);
        }
        public void onClickTab2()
        {
            onClickTab(1);

        }
        public void onClickTab3()
        {
            onClickTab(2);
        }
        public void onClickTab(int nTouchTabIndex)
        {//원본의 OnTouchDown에서 태브부분
            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            int nOldTab = Globals.g_OptionInfo.GetTabIndex();
            if (Globals.g_OptionInfo.SelectTab(nTouchTabIndex))
            {
                int nNewTab = Globals.g_OptionInfo.GetTabIndex();
                if (nOldTab == nNewTab)
                    return;
                TabChangeAnim(nOldTab, nNewTab);
                UpdateTab();
            }
        }
        public void onClickLeftTab()
        {
            LeftTabBtn.GetComponent<Animator>().Play("COMN_btnE_01_2");
            OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_L);
        }
        public void onClickRightTab()
        {
            RightTabBtn.GetComponent<Animator>().Play("COMN_btnE_01_1");
            OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_R);
        }
        void UpdateTab()
        {//선택된 tab에서 해당한 option item의 해당한 값들을 설정(보여주기 위하여)
            int i = 0;
            int nTabIndex = Globals.g_OptionInfo.GetTabIndex();
            if (nTabIndex < 0 || nTabIndex >= Globals.OPP_TAB_ITEM_NUM.Length)
                return;
                
            for (i = 0; i < OPTION_ITEM_COUNT; i++)
            {
                if (i < Globals.OPP_TAB_ITEM_NUM[nTabIndex])
                {
                    if (i < 0 || i >= Globals.OPP_OPID_ARRAY[nTabIndex].Length)
                        continue;
                        
                    int nSettingIndex = Globals.OPP_OPID_ARRAY[nTabIndex][i];
                    
                    // Bounds check for nSettingIndex
                    if (nSettingIndex < 0 || nSettingIndex >= (int)OptionSetInfo_Values.OP_MAX)
                        continue;
                    
                    // Bounds check for Settings array
                    if (nSettingIndex < 0 || nSettingIndex >= Settings.Length || Settings[nSettingIndex] == null)
                        continue;
                    
                    int nValue = Globals.g_OptionInfo.GetVal(nSettingIndex);
                    
                    // Bounds check for opContent arrays
                    if (nSettingIndex < 0 || nSettingIndex >= opContent.Length)
                        continue;
                    
                    if (nValue < 0 || nValue >= opContent[nSettingIndex].Length)
                        continue;
                    
                    Texture tex = Resources.Load("OP_1/" + opContent[nSettingIndex][nValue]) as Texture;
                    if (tex == null)
                    {
                        Debug.LogWarning($"OptionPanelManager: Failed to load texture 'OP_1/{opContent[nSettingIndex][nValue]}' for setting index {nSettingIndex}, value {nValue}");
                        continue;
                    }
                    Transform contentTransform = Settings[nSettingIndex].transform.GetChild<Transform>("Content");
                    if (contentTransform != null)
                    {
                        UITexture uiTexture = contentTransform.gameObject.GetComponent<UITexture>();
                        if (uiTexture != null)
                            uiTexture.mainTexture = tex;
                    }
                }
            }
            //UpdateOptionState();
            if (gameObject.activeSelf == true)
                StartCoroutine(UpdateComment());
        }
        IEnumerator UpdateComment()
        {
            int nSettingIndex = Globals.g_OptionInfo.GetSettingIndex();

            if (m_nPreCommentNum == nSettingIndex)
                yield break;

            // Bounds check for nSettingIndex
            if (nSettingIndex < 0 || nSettingIndex >= (int)OptionSetInfo_Values.OP_MAX)
                yield break;
            
            // Bounds check for commentContent array
            if (nSettingIndex < 0 || nSettingIndex >= commentContent.Length)
                yield break;

            if (commentObj != null)
            {
                Animator animator = commentObj.GetComponent<Animator>();
                if (animator != null)
                    animator.Play("FocusInfo_01");//5ms 
            }
            yield return new WaitForSeconds(0.083f);
            Texture tex = Resources.Load("OP_1/" + commentContent[nSettingIndex]) as Texture;
            if (tex == null)
            {
                Debug.LogWarning($"OptionPanelManager: Failed to load comment texture 'OP_1/{commentContent[nSettingIndex]}' for setting index {nSettingIndex}");
                yield break;
            }
            if (commentObj != null)
            {
                UITexture uiTexture = commentObj.GetComponent<UITexture>();
                if (uiTexture != null)
                    uiTexture.mainTexture = tex;
                
                Animator animator2 = commentObj.GetComponent<Animator>();
                if (animator2 != null)
                    animator2.Play("FocusInfo_02");//5ms 
            }
            m_nPreCommentNum = nSettingIndex;
        }
        void TabChangeAnim(int nOldTab, int nNewTab)
        {
            if (nOldTab == nNewTab)
            {
                return;
            }
            // Bounds check for Tabs array
            if (Tabs != null && nOldTab >= 0 && nOldTab < Tabs.Length && Tabs[nOldTab] != null)
                Tabs[nOldTab].SetActive(false);
            StartCoroutine(TabShowAnim(nNewTab));
            return;
        }
        IEnumerator TabShowAnim(int tabIndex)//선택된 태브를 현시할때 animation들
        {
            if (tabIndex == 0)
            {
                pageBtn1.GetComponent<Animator>().Play("PageNum_01");//8ms  
                pageBtn2.GetComponent<Animator>().Play("PageNum_02");//8ms  
                pageBtn3.GetComponent<Animator>().Play("PageNum_02");//8ms
                pageBtn4.GetComponent<Animator>().Play("PageNum_02");//8ms
            }
            else if (tabIndex == 1)
            {
                pageBtn1.GetComponent<Animator>().Play("PageNum_02");//8ms  
                pageBtn2.GetComponent<Animator>().Play("PageNum_01");//8ms  
                pageBtn3.GetComponent<Animator>().Play("PageNum_02");//8ms  
                pageBtn4.GetComponent<Animator>().Play("PageNum_02");//8ms
            }
            else if (tabIndex == 2)
            {
                pageBtn1.GetComponent<Animator>().Play("PageNum_02");//8ms  
                pageBtn2.GetComponent<Animator>().Play("PageNum_02");//8ms  
                pageBtn3.GetComponent<Animator>().Play("PageNum_01");//8ms  
                pageBtn4.GetComponent<Animator>().Play("PageNum_02");//8ms
            }
            else if (tabIndex == 3)
            {
                pageBtn1.GetComponent<Animator>().Play("PageNum_02");//8ms  
                pageBtn2.GetComponent<Animator>().Play("PageNum_02");//8ms  
                pageBtn3.GetComponent<Animator>().Play("PageNum_02");//8ms  
                pageBtn4.GetComponent<Animator>().Play("PageNum_01");//8ms
            }
            // Bounds check for Tabs array
            if (Tabs != null && tabIndex >= 0 && tabIndex < Tabs.Length && Tabs[tabIndex] != null)
                Tabs[tabIndex].SetActive(true);
            
            // Bounds check for tab index
            if (tabIndex >= 0 && tabIndex < Globals.OPP_TAB_ITEM_NUM.Length && Globals.OPP_TAB_ITEM_NUM[tabIndex] > 0)
            {
                // Bounds check for OPP_OPID_ARRAY
                if (tabIndex >= 0 && tabIndex < Globals.OPP_OPID_ARRAY.Length && 
                    Globals.OPP_OPID_ARRAY[tabIndex].Length > 0)
                {
                    int nSettingIndex = Globals.OPP_OPID_ARRAY[tabIndex][0];
                    
                    // Bounds check for Settings array
                    if (nSettingIndex >= 0 && nSettingIndex < Settings.Length && Settings[nSettingIndex] != null)
                        onClickOptionItem(Settings[nSettingIndex]);
                }
            }
            yield return new WaitForSeconds(1.0f);
        }

        //void UpdateOptionState()
        //{//현재 선택된 Tab에서 optionitem들을 설정한다.(enable인가, visable인가 focus인가 등등
        //    OPTION_STATE[] OptionState = new OPTION_STATE[OPTION_ITEM_COUNT];
        //    int i = 0;
        //    for (i = 0; i < OPTION_ITEM_COUNT; i++)
        //    {
        //        OptionState[i] = new OPTION_STATE();
        //        if (i < Globals.OPP_TAB_ITEM_NUM[Globals.g_OptionInfo.GetTabIndex()])
        //        {
        //            int nSettingIndex = Globals.OPP_OPID_ARRAY[Globals.g_OptionInfo.GetTabIndex()][i];
        //            if (Globals.g_OptionInfo.IsActive(nSettingIndex))
        //                OptionState[i].bEnable = Constants.TRUE;
        //            else
        //                OptionState[i].bEnable = Constants.FALSE;

        //            OptionState[i].bVisible = Constants.TRUE;
        //        }
        //        else
        //            OptionState[i].bVisible = Constants.FALSE;


        //        if (i == Globals.g_OptionInfo.GetFocusIndex())
        //            OptionState[i].bFocus = Constants.TRUE;
        //        else
        //            OptionState[i].bFocus = Constants.FALSE;
        //    }
        //}
        //---------items process
        public void onClickOptionItem(GameObject optionItem)
        {//원본의 OnTouchDown에서 focus부문

            //SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

            int nTouchItemNum = int.Parse(optionItem.name.Substring(optionItem.name.Length - 1)) - 1;
            if (nTouchItemNum >= 0 && nTouchItemNum < OPTION_ITEM_COUNT)
            {
                if (Globals.g_OptionInfo.SelectFocus(nTouchItemNum))
                {
                    UpdateFocus();
                }
            }
        }
        void FocusItemAnim(GameObject item)
        {
            if (item.transform.localScale.x == 0.95f)
            {

                item.GetComponent<TweenScale>().from = new Vector3(0.95f, 0.95f, 0.95f);
                item.GetComponent<TweenScale>().to = new Vector3(1, 1, 1);
                item.GetComponent<TweenScale>().duration = 0.1f;
                item.GetComponent<TweenScale>().ResetToBeginning();
                item.GetComponent<TweenScale>().PlayForward();
            }
        }
        void LoseFocusItemAnim(GameObject item)
        {
            if (item.transform.localScale.x == 1)
            {
                item.GetComponent<TweenScale>().from = new Vector3(1, 1, 1);
                item.GetComponent<TweenScale>().to = new Vector3(0.95f, 0.95f, 0.95f);
                item.GetComponent<TweenScale>().duration = 0.1f;
                item.GetComponent<TweenScale>().ResetToBeginning();
                item.GetComponent<TweenScale>().PlayForward();
            }
        }
        void UpdateFocus()
        {
            OPTION_STATE[] OptionState = new OPTION_STATE[OPTION_ITEM_COUNT];
            int nNewTab = Globals.g_OptionInfo.GetTabIndex();
            
            // Bounds check for tab index
            if (nNewTab < 0 || nNewTab >= Globals.OPP_TAB_ITEM_NUM.Length)
                return;
            
            for (int i = 0; i < OPTION_ITEM_COUNT; i++)
            {
                OptionState[i] = new OPTION_STATE();
                if (i < Globals.OPP_TAB_ITEM_NUM[nNewTab])
                {
                    // Bounds check for array access
                    if (i < 0 || i >= Globals.OPP_OPID_ARRAY[nNewTab].Length)
                        continue;
                    
                    int nSettingIndex = Globals.OPP_OPID_ARRAY[nNewTab][i];
                    
                    // Bounds check for nSettingIndex
                    if (nSettingIndex < 0 || nSettingIndex >= (int)OptionSetInfo_Values.OP_MAX)
                        continue;
                    
                    // Bounds check for Settings array
                    if (nSettingIndex < 0 || nSettingIndex >= Settings.Length || Settings[nSettingIndex] == null)
                        continue;
                    
                    if (i == Globals.g_OptionInfo.GetFocusIndex())
                    {
                        OptionState[i].bFocus = Constants.TRUE;
                        Transform bgTransform = Settings[nSettingIndex].transform.GetChild<Transform>("Bg");
                        if (bgTransform != null)
                        {
                            Animator animator = bgTransform.gameObject.GetComponent<Animator>();
                            if (animator != null)
                                animator.Play("SetParam_01_1");
                        }
                        FocusItemAnim(Settings[nSettingIndex]);
                    }
                    else
                    {
                        OptionState[i].bFocus = Constants.FALSE;
                        Transform bgTransform = Settings[nSettingIndex].transform.GetChild<Transform>("Bg");
                        if (bgTransform != null)
                        {
                            Animator animator = bgTransform.gameObject.GetComponent<Animator>();
                            if (animator != null)
                                animator.Play("SetParam_07");
                        }
                        LoseFocusItemAnim(Settings[nSettingIndex]);
                    }
                }

            }
            //PlayEM(SE_CURSOR);
            StartCoroutine(UpdateComment());
        }
        public void onClickOptionValueLeft(GameObject optionItem)
        {//원본의 OnTouchDown에서 option타치의 left부문
            onClickOptionItem(optionItem);//선택되였다는  효과를 위해
            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

            int nTouchItemNum = int.Parse(optionItem.name.Substring(optionItem.name.Length - 1)) - 1;
            if (nTouchItemNum >= 0 && nTouchItemNum < OPTION_ITEM_COUNT)
            {
                if (Globals.g_OptionInfo.SelectFocus(nTouchItemNum))
                {
                    if (!Globals.g_OptionInfo.PrevValue())
                        return;
                    optionItem.transform.GetChild<Transform>("LeftArrow")
                       .gameObject.GetComponent<Animator>().Play("SetParam_03_1", -1, 0);//10ms
                    StartCoroutine(UpdateValue(CHANGE_VALUE_TYPE.L_BTN_CHANGE));
                }
            }

        }
        public void onClickOptionValueRight(GameObject optionItem)
        {//원본의 OnTouchDown에서 option타치의 right부문
            onClickOptionItem(optionItem);//선택되였다는  효과를 위해
            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

            int nTouchItemNum = int.Parse(optionItem.name.Substring(optionItem.name.Length - 1)) - 1;
            if (nTouchItemNum >= 0 && nTouchItemNum < OPTION_ITEM_COUNT)
            {
                if (Globals.g_OptionInfo.SelectFocus(nTouchItemNum))
                {
                    if (!Globals.g_OptionInfo.NextValue())
                        return;
                    optionItem.transform.GetChild<Transform>("RightArrow")
                        .gameObject.GetComponent<Animator>().Play("SetParam_03_2", -1, 0);//10ms
                    StartCoroutine(UpdateValue(CHANGE_VALUE_TYPE.R_BTN_CHANGE));
                }
            }


        }
        IEnumerator UpdateValue(CHANGE_VALUE_TYPE nChangeType)
        {//키나 타치에 의해 값이 변경된결 현시한다.
            for (int index = (int)OptionSetInfo_Values.OP_BGM; index < (int)OptionSetInfo_Values.OP_MAX; index++)
            {
                // Bounds check for index
                if (index < 0 || index >= (int)OptionSetInfo_Values.OP_MAX)
                    continue;
                
                // Bounds check for Settings array
                if (index < 0 || index >= Settings.Length || Settings[index] == null)
                    continue;
                
                // Bounds check for opContent array
                if (index < 0 || index >= opContent.Length)
                    continue;
                
                CHANGE_VALUE_TYPE nType = nChangeType;
                int nOptionIndex = Globals.g_OptionInfo.GetOptionNum_InTab(index);//현재 태브에서 몇번재 항목인가?없으면 -1
                if (nOptionIndex < 0)
                    continue;

                if (nOptionIndex == Globals.g_OptionInfo.GetFocusIndex())
                {
                    int nValue = Globals.g_OptionInfo.GetVal(index);
                    
                    // Bounds check for nValue
                    if (nValue < 0 || nValue >= opContent[index].Length)
                        continue;
                    
                    Transform contentTransform = Settings[index].transform.GetChild<Transform>("Content");
                    if (contentTransform != null)
                    {
                        Animator animator = contentTransform.gameObject.GetComponent<Animator>();
                        if (animator != null)
                            animator.Play("SetParam_04");//5ms
                    }
                    yield return new WaitForSeconds(0.083f);
                    Texture tex = Resources.Load("OP_1/" + opContent[index][nValue]) as Texture;
                    if (tex == null)
                    {
                        Debug.LogWarning($"OptionPanelManager: Failed to load texture 'OP_1/{opContent[index][nValue]}' for index {index}, value {nValue}");
                        continue;
                    }
                    if (contentTransform != null)
                    {
                        UITexture uiTexture = contentTransform.gameObject.GetComponent<UITexture>();
                        if (uiTexture != null)
                            uiTexture.mainTexture = tex;
                        
                        Animator animator2 = contentTransform.gameObject.GetComponent<Animator>();
                        if (animator2 != null)
                            animator2.Play("SetParam_05");//4ms
                    }
                }
                else
                {
                    int nValue = Globals.g_OptionInfo.GetVal(index);
                    
                    // Bounds check for nValue
                    if (nValue < 0 || nValue >= opContent[index].Length)
                        continue;
                    
                    Texture tex = Resources.Load("OP_1/" + opContent[index][nValue]) as Texture;
                    if (tex == null)
                    {
                        Debug.LogWarning($"OptionPanelManager: Failed to load texture 'OP_1/{opContent[index][nValue]}' for index {index}, value {nValue}");
                        continue;
                    }
                    Transform contentTransform = Settings[index].transform.GetChild<Transform>("Content");
                    if (contentTransform != null)
                    {
                        UITexture uiTexture = contentTransform.gameObject.GetComponent<UITexture>();
                        if (uiTexture != null)
                            uiTexture.mainTexture = tex;
                    }

                }

            }
            //if (nChangeType != NON_BTN_CHANGE)
            //    PlayEM(SE_CURSOR);
        }
        //--------------------


        private void Update()
        {
            CheckKeyEvent();

        }
        public void OnKeyDown(KEYS key)
        {
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;

            switch (key)
            {
                case KEYS.LEFT:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

                        if (!Globals.g_OptionInfo.PrevValue())
                            return;
                        int nNewTab = Globals.g_OptionInfo.GetTabIndex();
                        int nFocus = Globals.g_OptionInfo.GetFocusIndex();
                        
                        // Bounds check for tab index
                        if (nNewTab < 0 || nNewTab >= Globals.OPP_OPID_ARRAY.Length)
                            break;
                        
                        // Bounds check for focus index
                        if (nFocus < 0 || nFocus >= Globals.OPP_OPID_ARRAY[nNewTab].Length)
                            break;
                        
                        int nSettingIndex = Globals.OPP_OPID_ARRAY[nNewTab][nFocus];
                        
                        // Bounds check for setting index and Settings array
                        if (nSettingIndex < 0 || nSettingIndex >= Settings.Length || Settings[nSettingIndex] == null)
                            break;
                        
                        Transform leftArrow = Settings[nSettingIndex].transform.GetChild<Transform>("LeftArrow");
                        if (leftArrow != null)
                        {
                            Animator animator = leftArrow.gameObject.GetComponent<Animator>();
                            if (animator != null)
                                animator.Play("SetParam_03_1", -1, 0);//10ms
                        }
                        StartCoroutine(UpdateValue(CHANGE_VALUE_TYPE.L_BTN_CHANGE));
                        break;
                    }
                case KEYS.RIGHT:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

                        if (!Globals.g_OptionInfo.NextValue())
                            return;
                        int nNewTab = Globals.g_OptionInfo.GetTabIndex();
                        int nFocus = Globals.g_OptionInfo.GetFocusIndex();
                        
                        // Bounds check for tab index
                        if (nNewTab < 0 || nNewTab >= Globals.OPP_OPID_ARRAY.Length)
                            break;
                        
                        // Bounds check for focus index
                        if (nFocus < 0 || nFocus >= Globals.OPP_OPID_ARRAY[nNewTab].Length)
                            break;
                        
                        int nSettingIndex = Globals.OPP_OPID_ARRAY[nNewTab][nFocus];
                        
                        // Bounds check for setting index and Settings array
                        if (nSettingIndex < 0 || nSettingIndex >= Settings.Length || Settings[nSettingIndex] == null)
                            break;
                        
                        Transform rightArrow = Settings[nSettingIndex].transform.GetChild<Transform>("RightArrow");
                        if (rightArrow != null)
                        {
                            Animator animator = rightArrow.gameObject.GetComponent<Animator>();
                            if (animator != null)
                                animator.Play("SetParam_03_2", -1, 0);//10ms
                        }
                        StartCoroutine(UpdateValue(CHANGE_VALUE_TYPE.R_BTN_CHANGE));
                        break;
                    }
                case KEYS.UP:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

                        if (!Globals.g_OptionInfo.PrevFocus())
                            return;
                        UpdateFocus();
                        break;
                    }
                case KEYS.DOWN:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

                        if (!Globals.g_OptionInfo.NextFocus())
                            return;
                        UpdateFocus();
                        break;
                    }
                case KEYS.B:
                    {
                        UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                        OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_CROSS);
                        break;
                    }
                case KEYS.A:
                    {
                        UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_CIRCLE);
                        break;
                    }
                case KEYS.L:
                    {
                        onClickLeftTab();
                        //OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_L);
                        break;
                    }
                case KEYS.R:
                    {
                        onClickRightTab();
                        //OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_R);
                        break;
                    }
                case KEYS.Y:
                    {
                        UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_START);
                        break;
                    }
            }
        }
        void OnCommand(OPPTION_KEY_BTN_LIST nCmd)
        {
            //BOOL bSwitched = (GetParent() != NULL);

            switch (nCmd)
            {
                case OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_START://reset
                    //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                    MessageControl.OnShowWindow(OptionPanelManager.IDS_INIT_OPTIONS, MESSAGE_TYPE.MSG_TYPE_YN, 1001, this);
                    break;
                case OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_CIRCLE://ok
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        Globals.AutoSaveProc();
                        StartCoroutine(onDestoryAction(nPrevWnd));//WND_LIST.WND_TITLE
                        break;
                    }
                case OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_CROSS://back
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                        Globals.g_OptionInfo.SetOptionSetInfo(ref m_Option); // modoru setting.
                        StartCoroutine(onDestoryAction(nPrevWnd));//WND_LIST.WND_TITLE
                        break;
                    }
                case OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_L:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        int nOldTab = Globals.g_OptionInfo.GetTabIndex();
                        if (!Globals.g_OptionInfo.PrevTab())
                            return;
                        int nNewTab = Globals.g_OptionInfo.GetTabIndex();
                        UpdateTab();
                        TabChangeAnim(nOldTab, nNewTab);
                        break;
                    }
                case OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_R:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        int nOldTab = Globals.g_OptionInfo.GetTabIndex();
                        if (!Globals.g_OptionInfo.NextTab())
                            return;
                        int nNewTab = Globals.g_OptionInfo.GetTabIndex();
                        UpdateTab();
                        TabChangeAnim(nOldTab, nNewTab);
                        break;
                    }
            }
        }
        //---------------------------
        public void OnClick_MessageControl(int callbackID, int btnIndex)
        {
            //OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_START);
            switch (callbackID)
            {
                case 1001:
                    switch (btnIndex)
                    {
                        case 0://yes
                               //if (AfxMessageBox(IDS_INIT_OPTIONS, MB_YESNO, IDNO) == IDYES)
                               //{
                            Globals.g_OptionInfo.Init();
                            Globals.AutoSaveProc();
                            StartCoroutine(UpdateValue(CHANGE_VALUE_TYPE.NON_BTN_CHANGE));
                            //}
                            break;
                        case 1://no
                            //SetFocus();
                            //isEnableKey = true;
                            break;
                        case 2:
                            break;
                    }
                    break;
                case 1002:
                    switch (btnIndex)
                    {
                        case 0:
                            //GoToMainMenu();
                            break;
                        case 1:
                            break;
                        case 2:
                            break;
                    }
                    break;
            }
        }
        public override void OnKeyPress(KEYS key, int nController)
        {
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;

            OnKeyDown(key);

        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }
        void updateBtnTextures()
        {
            for (int i = 0; i < (int)BottomBtns.Length; i++)
            {
                if (Globals.applet_Mode == Applet_MODE.One_Mode)
                    BottomBtns[i].GetComponent<UITexture>().mainTexture = BottomBtnTextures[i];
                else
                    BottomBtns[i].GetComponent<UITexture>().mainTexture = BottomBtnTextures[BottomBtns.Length + i];
            }
        }

        /// <summary>
        /// Setup mouse click handlers for all option panel buttons
        /// </summary>
        void SetupButtons()
        {
            Debug.Log("OptionPanelManager: SetupButtons called");

            // Setup bottom buttons (Back, Reset, OK)
            if (BottomBtns != null)
            {
                for (int i = 0; i < BottomBtns.Length; i++)
                {
                    if (BottomBtns[i] == null) continue;

                    int btnIndex = i;
                    GameObject btn = BottomBtns[i];

                    EnsureGameObjectHasCollider(btn);
                    UIEventListener listener = UIEventListener.Get(btn);
                    if (listener != null)
                    {
                        // Map button index to action
                        if (btnIndex == 0) // Back button
                        {
                            listener.onClick = (go) => {
                                Debug.Log("OptionPanelManager: Mouse clicked on Back button");
                                onClickBackBtn();
                            };
                        }
                        else if (btnIndex == 1) // Reset button
                        {
                            listener.onClick = (go) => {
                                Debug.Log("OptionPanelManager: Mouse clicked on Reset button");
                                onClickResetBtn();
                            };
                        }
                        else if (btnIndex == 2) // OK button
                        {
                            listener.onClick = (go) => {
                                Debug.Log("OptionPanelManager: Mouse clicked on OK button");
                                onClickOKbtn();
                            };
                        }
                    }
                }
            }

            // Setup tab buttons
            if (LeftTabBtn != null)
            {
                EnsureGameObjectHasCollider(LeftTabBtn);
                UIEventListener listener = UIEventListener.Get(LeftTabBtn);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("OptionPanelManager: Mouse clicked on Left Tab button");
                        onClickLeftTab();
                    };
                }
            }

            if (RightTabBtn != null)
            {
                EnsureGameObjectHasCollider(RightTabBtn);
                UIEventListener listener = UIEventListener.Get(RightTabBtn);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("OptionPanelManager: Mouse clicked on Right Tab button");
                        onClickRightTab();
                    };
                }
            }

            // Setup page buttons
            if (pageBtn1 != null)
            {
                EnsureGameObjectHasCollider(pageBtn1);
                UIEventListener listener = UIEventListener.Get(pageBtn1);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("OptionPanelManager: Mouse clicked on Page 1 button");
                        onClickTab1();
                    };
                }
            }

            if (pageBtn2 != null)
            {
                EnsureGameObjectHasCollider(pageBtn2);
                UIEventListener listener = UIEventListener.Get(pageBtn2);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("OptionPanelManager: Mouse clicked on Page 2 button");
                        onClickTab2();
                    };
                }
            }

            if (pageBtn3 != null)
            {
                EnsureGameObjectHasCollider(pageBtn3);
                UIEventListener listener = UIEventListener.Get(pageBtn3);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("OptionPanelManager: Mouse clicked on Page 3 button");
                        onClickTab3();
                    };
                }
            }

            if (pageBtn4 != null)
            {
                EnsureGameObjectHasCollider(pageBtn4);
                UIEventListener listener = UIEventListener.Get(pageBtn4);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("OptionPanelManager: Mouse clicked on Page 4 button");
                        onClickTab(3);
                    };
                }
            }

            // Setup option items (Settings array)
            if (Settings != null)
            {
                for (int i = 0; i < Settings.Length; i++)
                {
                    if (Settings[i] == null) continue;

                    GameObject settingItem = Settings[i];
                    EnsureGameObjectHasCollider(settingItem);
                    UIEventListener listener = UIEventListener.Get(settingItem);
                    if (listener != null)
                    {
                        GameObject item = settingItem; // Capture for closure
                        listener.onClick = (go) => {
                            Debug.Log($"OptionPanelManager: Mouse clicked on option item {item.name}");
                            onClickOptionItem(item);
                        };
                    }

                    // Setup left/right arrow buttons for each setting item
                    Transform leftArrow = settingItem.transform.Find("LeftArrow");
                    if (leftArrow != null)
                    {
                        EnsureGameObjectHasCollider(leftArrow.gameObject);
                        UIEventListener leftListener = UIEventListener.Get(leftArrow.gameObject);
                        if (leftListener != null)
                        {
                            GameObject item = settingItem;
                            leftListener.onClick = (go) => {
                                Debug.Log($"OptionPanelManager: Mouse clicked on Left Arrow for {item.name}");
                                onClickOptionValueLeft(item);
                            };
                        }
                    }

                    Transform rightArrow = settingItem.transform.Find("RightArrow");
                    if (rightArrow != null)
                    {
                        EnsureGameObjectHasCollider(rightArrow.gameObject);
                        UIEventListener rightListener = UIEventListener.Get(rightArrow.gameObject);
                        if (rightListener != null)
                        {
                            GameObject item = settingItem;
                            rightListener.onClick = (go) => {
                                Debug.Log($"OptionPanelManager: Mouse clicked on Right Arrow for {item.name}");
                                onClickOptionValueRight(item);
                            };
                        }
                    }
                }
            }

            Debug.Log("OptionPanelManager: SetupButtons completed");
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