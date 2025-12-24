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
    public enum RULESET_KEY_BTN_LIST
    {
        IDC_BTN_KEY_L = 20,
        IDC_BTN_KEY_R,
        IDC_BTN_KEY_GAME_START,
        IDC_BTN_KEY_SELECT,
        IDC_BTN_KEY_CROSS
    };

    public enum CHANGE_VALUE_TYPE
    {
        L_BTN_CHANGE = 0,
        R_BTN_CHANGE,
        NON_BTN_CHANGE,
    };

    public enum ITEM_TOUCH
    {
        ITEM_NONE = -1,
        ITEM_PANE = 0,
        ITEM_LBTN,
        ITEM_RBTN,
    };
    public class RulePanelManager : KeyEventHandler
    {

        public GameObject UIManager;
        public GameObject COMN_nullBlack;
        public GameObject MainPanelUI;
        public GameObject CenterUI;

        [Header("Title UI")]
        public GameObject TopTitlePart;

        [Header("Bottom Buttons")]
        public GameObject BottomBtnPart;

        [Header("FocusComment UI")]
        public GameObject CommentPart;
        public GameObject commentObj;

        public GameObject[] RuleKind;
        public GameObject[] Tabs;
        public GameObject[] Settings;
        public GameObject[] PageTabs;
        string[][] opContent = new string[(int)RuleSetInfo_Values.RULE_SETTING_COUNT][]
            {
                new string[] { "C3_txtB01", "C3_txtB48", "C3_txtB49", "C3_txtB50", "C3_txtB51", "C3_txtB52", "C3_txtB53", "C3_txtB54", "C3_txtB55", "C3_txtB56", "C3_txtB57", "C3_txtB58" },
                new string[] { "C3_txtB06", "C3_txtB07" , "C3_txtB05","C3_txtB08", "C3_txtB09" , "C3_txtB05"},
                new string[] { "C3_txtB10", "C3_txtB11", "C3_txtB12", "C3_txtB13", "C3_txtB14", "C3_txtB15", "C3_txtB16", "C3_txtB17", "C3_txtB18", "C3_txtB19"},
                new string[] { "C3_txtB20", "C3_txtB21", "C3_txtB22", "C3_txtB23", "C3_txtB24", "C3_txtB25", "C3_txtB26", "C3_txtB27", "C3_txtB28", "C3_txtB29"
                                    , "C3_txtB30", "C3_txtB31", "C3_txtB32", "C3_txtB33", "C3_txtB34", "C3_txtB35", "C3_txtB36", "C3_txtB37", "C3_txtB38", "C3_txtB39"},
                new string[] { "C3_txtB40", "C3_txtB43" , "C3_txtB41"},
                new string[] { "C3_txtB44", "C3_txtB45", "C3_txtB46" },
            };
        string[][] opDisableContent = new string[(int)RuleSetInfo_Values.RULE_SETTING_COUNT][]
            {
                null,
                null,
                new string[] { "C3_txtB10", "C3_txtB11", "C3_txtB12", "C3_txtB13", "C3_txtB14",
                    "C3_txtB15", "C3_txtB16", "C3_txtB17", "C3_txtB18", "C3_txtB19"},
                new string[] { "C3_txtB20"},
                new string[] { "C3_txtB40", "C3_txtB43" , "C3_txtB41"},
                new string[] { "C3_txtB44", "C3_txtB45", "C3_txtB46" },
            };
        //string[][] opDisableContent = new string[(int)RuleSetInfo_Values.RULE_SETTING_COUNT][]
        //    {
        //        null,
        //        null,
        //        new string[] { "C3_txtB10b", "C3_txtB11b", "C3_txtB12b", "C3_txtB13b", "C3_txtB14b",
        //            "C3_txtB15b", "C3_txtB16b", "C3_txtB17b", "C3_txtB18b", "C3_txtB19b"},
        //        new string[] { "C3_txtB20b"},
        //        new string[] { "C3_txtB40b", "C3_txtB43b" , "C3_txtB41b"},
        //        new string[] { "C3_txtB44b", "C3_txtB45b", "C3_txtB46b" },
        //    };
        string[] commentContent = new string[(int)RuleSetInfo_Values.RULE_SETTING_COUNT]
            {
                "C3_Comment_01",
                "C3_Comment_02",
                "C3_Comment_03",
                "C3_Comment_04",
                "C3_Comment_05",
                "C3_Comment_06"
            };

        private RuleSetInfo m_rule;//원본값들을 보관하고 있다고 back누르면 돌려준다.
        private int m_nPreCommentNum;
        public static int RULE_OPTION_ITEM_COUNT = 3;
        public WND_LIST nPrevWnd = WND_LIST.WND_NONE;

        //public static int OPTION_ANIM_NUM = 7;
        //public static int ANIM_NAME_LEN = 100;
        //private BOOL m_bSwitching; // TRUE:Now SwitchWindow Proc, FALSE:Now Main Run Proc
        bool bBackReq;

//# ifdef _AUTO_GAME_MODE_
        [Header("Auto UI")]
        int m_nTestLSet;
        public GameObject AutoPart;
        public UILabel m_textBlackLevel;
        public UILabel m_textGoteLevel;
//#endif
        public RulePanelManager()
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
            OnLoadResource();


            //화면의 시작animation들을 실행시킨다.
            COMN_nullBlack.GetComponent<Animator>().Play("FadeIn_01");//20ms
            panelFadeIn();//60ms
            TopTitlePart.GetComponent<Animator>().Play("COMN_FadeIn_01_1");//60ms  옆으로 옮기는 action
            CommentPart.GetComponent<Animator>().Play("COMN_FadeIn_01_3");//60ms  옆으로 옮기는 action
            BottomBtnPart.GetComponent<Animator>().Play("COMN_FadeIn_01_4");//60ms  시작에 버튼을 우로 옮겨준다.
            CenterUI.GetComponent<Animator>().Play("C_1_FadeInBtn_01");//60ms
            
            // Setup mouse click handlers for all buttons
            SetupButtons();
        }
        public void onAfterStartAction()
        {
            SoundManager.ME.SetEnableBGM(true);
            SoundManager.ME.PlayBGM(SND_EFFECT.BGM_SET);
            //시작animation이 끝난후 처리를 한다.
        }
        IEnumerator onDestoryAction(WND_LIST nextWnd, bool isBackReq = true)
        {
            if ((nextWnd != WND_LIST.WND_NOR_GAMEMENU) && (nextWnd != WND_LIST.WND_SELOPP)/* && (nWnd != WND_PAIR)*/)
            {
                SoundManager.ME.StopBGM();
            }

            //화면의 끝날때animation들을 실행시킨다.
            COMN_nullBlack.GetComponent<Animator>().Play("FadeOut_01");//20ms disappear효과
            panelFadeOut();
            TopTitlePart.GetComponent<Animator>().Play("COMN_FadeOut_01_1");//20ms  옆으로 옮기는 action
            CenterUI.GetComponent<Animator>().Play("C_1_FadeOutBtn_01");//60ms



            yield return new WaitForSeconds(0.4f);
            StopAllCoroutines();
            gameObject.SetActive(false);
            UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_RULESET, nextWnd , isBackReq);
            //끝내기animation이 끝난후 처리를 한다.
        }
       
        public void OnLoadResource()
        {
            //m_bSwitching = (GetParent() != NULL);

            GAME_MODE nMode = Globals.g_UserInfo.GetGameMode();
            
            if ((int)(nMode & GAME_MODE.GAME_MODE_CONT) != 0)
            {
                RuleSetInfo ruleinfo = Globals.g_playRule.GetRuleSetInfo();
                Globals.g_RuleSetInfo.SetRuleSetInfo(ruleinfo);
            }
            OnInitWindow();


//# ifdef _AUTO_GAME_MODE_
            m_nTestLSet = 0;
            //m_textBlackLevel.Init("20", NULL);
            //m_textBlackLevel.GetFont()->SetVSpace(2);
            //m_textBlackLevel.GetFont()->SetHSpace(2);
            //m_textBlackLevel.SetColor(0xFFFFFF);
            //m_textBlackLevel.SetAlpha(0xFF);
            //m_textBlackLevel.SetAlign(ALIGN_LT);
            //m_textBlackLevel.SetRect(40, 60);


            //m_textGoteLevel.Init("20", NULL);
            //m_textGoteLevel.GetFont()->SetVSpace(2);
            //m_textGoteLevel.GetFont()->SetHSpace(2);
            //m_textGoteLevel.SetColor(0xFFFFFF);
            //m_textGoteLevel.SetAlpha(0xFF);
            //m_textGoteLevel.SetAlign(ALIGN_LT);
            //m_textGoteLevel.SetRect(40, 80);
//#endif
        }
        public void OnInitWindow()
        {
            m_rule = Globals.g_RuleSetInfo.GetRuleSetInfo().getCloneObject();
            Globals.g_RuleSetInfo.SelectTab(0);
            Globals.g_RuleSetInfo.SelectFocus(0);

            GAME_MODE gameMode = Globals.g_UserInfo.GetGameMode();  // backup infos.
            if (gameMode == GAME_MODE.MODE_KIFU_INPUT)
            {
                Globals.g_RuleSetInfo.SetBlackPlayer(0); // first player is 1P
                Globals.g_RuleSetInfo.SetCpuLevel(0);
                Globals.g_RuleSetInfo.SetFirstMove(0);
                //Globals.g_RuleSetInfo.SetFirstPlayerInPair(1);
            }
            else if (Globals.IsCpuGame())
            {
            }
            else if (Globals.Is2PGame())
            {
                Globals.g_RuleSetInfo.SetCpuLevel(11);
                Globals.g_RuleSetInfo.SetFirstMove(0);
                //Globals.g_RuleSetInfo.SetFirstPlayerInPair(1);
            }
            else
            {
                //MyDestroy(WND_MAINMENU);
            }

            if (Globals.IsContinueGame())
            {
                RuleSetInfo ruleinfo = Globals.g_playRule.GetRuleSetInfo();
                Globals.g_RuleSetInfo.SetRuleSetInfo(ruleinfo);
            }

            Globals.g_RuleSetInfo.AdjustValue();
            UpdatePane();

            UpdateTab();
            TabShowAnim(Globals.g_RuleSetInfo.GetGameMode() * 2);
        }
        void TabShowAnim(int tabIndex)//선택된 태브를 현시할때 animation들
        {
            Tabs[tabIndex].SetActive(true);

            if(PageTabs[tabIndex] != null)
            {
                PageTabs[tabIndex].GetComponent<Animator>().Play("PageNum_01");//8ms
                for(int i = 0; i < 4; i++)
                {
                    if(i != tabIndex)
                        PageTabs[i].GetComponent<Animator>().Play("PageNum_02");//8ms
                }
            }
            

            //--------태브의 첫 항목을 활성화 시키기 위하여--------------
            //Globals.RULE_OPID_ARRAY에서는 매 방식의 태브 설정이 0부터 시작이므로 다시 덜어준다.
            tabIndex = tabIndex - Globals.g_RuleSetInfo.GetGameMode() * 2;
            //Settings에서 매 방식의 시작항목
            int step = Globals.g_RuleSetInfo.GetGameMode() * (int)RuleSetInfo_Values.RULE_SETTING_COUNT;
            //개개 방식에서 어느 태브에 몇번째가 무슨 setting인가를 받는다.
            //nSettingIndex는 Settings배렬에서 방식에따라 항목을 지정할수 있다.  
            int nSettingIndex = Globals.RULE_OPID_ARRAY[Globals.g_RuleSetInfo.GetGameMode()][tabIndex, 0];

            onClickOptionItem(Settings[step + nSettingIndex]);
        }
        private void UpdateTab()
        {
            StartCoroutine(UpdateOptionState(Constants.FALSE));
            if (gameObject.activeSelf == true)
                StartCoroutine(UpdateComment());
        }
        IEnumerator UpdateComment(BOOL bAnimFlag = Constants.TRUE)
        {
            int nSettingIndex = Globals.g_RuleSetInfo.GetSettingIndex();
            if (m_nPreCommentNum == nSettingIndex)
                yield break;

            commentObj.GetComponent<Animator>().Play("FocusInfo_01");//5ms 
            yield return new WaitForSeconds(0.083f);
            Texture tex = Resources.Load("C_3/" + commentContent[nSettingIndex]) as Texture;
            commentObj.GetComponent<UITexture>().mainTexture = tex;
            commentObj.GetComponent<Animator>().Play("FocusInfo_02");//5ms 
            m_nPreCommentNum = nSettingIndex;
        }
        IEnumerator UpdateOptionState(BOOL bAnimFlag = Constants.TRUE)
        {
            OPTION_STATE[] OptionState = new OPTION_STATE[RULE_OPTION_ITEM_COUNT];//보이는 3개만
            for (int i = 0; i < RULE_OPTION_ITEM_COUNT; i++)
            {
                OptionState[i] = new OPTION_STATE();
                if (i < Globals.RULE_TAB_ITEM_NUM[Globals.g_RuleSetInfo.GetGameMode()][Globals.g_RuleSetInfo.GetTabIndex()])
                {
                    int nSettingIndex = Globals.RULE_OPID_ARRAY[Globals.g_RuleSetInfo.GetGameMode()][Globals.g_RuleSetInfo.GetTabIndex(), i];
                    if (Globals.g_RuleSetInfo.IsActive(nSettingIndex))//IsVisible
                        OptionState[i].bEnable = Constants.TRUE;
                    else
                        OptionState[i].bEnable = Constants.FALSE;

                    OptionState[i].bVisible = Constants.TRUE;
                }
                else
                    OptionState[i].bVisible = Constants.FALSE;


                if (i == Globals.g_RuleSetInfo.GetFocusIndex())
                    OptionState[i].bFocus = Constants.TRUE;
                else
                    OptionState[i].bFocus = Constants.FALSE;
            }

            for (int i = 0; i < RULE_OPTION_ITEM_COUNT; i++)
            {
                if(OptionState[i].bVisible == Constants.TRUE)
                {
                    //개개 방식에서 어느 태브에 몇번째가 무슨 setting인가를 받는다.
                    //nSettingIndex는 Settings배렬에서 방식에따라 항목을 지정할수 있다.  
                    int nSettingIndex = Globals.RULE_OPID_ARRAY[Globals.g_RuleSetInfo.GetGameMode()][Globals.g_RuleSetInfo.GetTabIndex(), i];
                    int nValue = Globals.g_RuleSetInfo.GetValue(nSettingIndex);
                    int step = Globals.g_RuleSetInfo.GetGameMode() * (int)RuleSetInfo_Values.RULE_SETTING_COUNT;

                    if (OptionState[i].bEnable == true)
                    {
                        Texture tex = Resources.Load("C_3/" + opContent[nSettingIndex][nValue]) as Texture;
                        if(Globals.g_RuleSetInfo.GetGameMode() == (int)RULE_MODE.RULESET_2P)
                        {//콤대 사람하고 ,사람대 사람인경우 선수선택항목의 값들이 달라서
                            if(nSettingIndex == (int)RuleSetInfo_Values.RULE_SETTING_PLAYER)
                            {
                                tex = Resources.Load("C_3/" + opContent[nSettingIndex][nValue + 3]) as Texture;
                            }
                        }

                        if (OptionState[i].bFocus == Constants.TRUE && bAnimFlag == Constants.TRUE)
                        {
                            Settings[step + nSettingIndex].transform.GetChild<Transform>("Content")
                              .gameObject.GetComponent<Animator>().Play("SetParam_04");//5ms
                            yield return new WaitForSeconds(0.083f);

                            Settings[step + nSettingIndex].transform.GetChild<Transform>("Content").gameObject.GetComponent<UITexture>().mainTexture = tex;

                            Settings[step + nSettingIndex].transform.GetChild<Transform>("Content")
                                .gameObject.GetComponent<Animator>().Play("SetParam_05");//4ms

                            yield return new WaitForSeconds(0.083f);//left, right 방향단추 animation이 다 끝난다음뭔가 다음것을 진행하게 하기 위해서이다.

                        }
                        else
                        {
                            Settings[step + nSettingIndex].transform.GetChild<Transform>("Content").gameObject.GetComponent<UITexture>().mainTexture = tex;
                        }

                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Description").gameObject.GetComponent<Animator>().Play("SetParam_07");//0ms
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("LeftArrow").gameObject.GetComponent<Animator>().Play("SetParam_07");//0ms
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("RightArrow").gameObject.GetComponent<Animator>().Play("SetParam_07");//0ms
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Content").gameObject.GetComponent<Animator>().Play("SetParam_07");//0ms
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Bg").gameObject.GetComponent<Animator>().Play("SetParam_07");//0ms

                        //왜 이렇게 해야 하는지 나도 잘 모르겠음 . 어쨌든 color가 제대로 안된다.
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Description").gameObject.SetActive(false);
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("LeftArrow").gameObject.SetActive(false);
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("RightArrow").gameObject.SetActive(false);
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Content").gameObject.SetActive(false);
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Bg").gameObject.SetActive(false);

                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Description").gameObject.SetActive(true);
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("LeftArrow").gameObject.SetActive(true);
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("RightArrow").gameObject.SetActive(true);
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Content").gameObject.SetActive(true);
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Bg").gameObject.SetActive(true);
                    }
                    else
                    {
                        Texture tex = Resources.Load("C_3/" + opDisableContent[nSettingIndex][nValue]) as Texture;
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Content").gameObject.GetComponent<UITexture>().mainTexture = tex;

                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Description").gameObject.GetComponent<Animator>().Play("SetParam_06");//0ms
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("LeftArrow").gameObject.GetComponent<Animator>().Play("SetParam_06");//0ms
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("RightArrow").gameObject.GetComponent<Animator>().Play("SetParam_06");//0ms
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Content").gameObject.GetComponent<Animator>().Play("SetParam_06");//0ms
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("Bg").gameObject.GetComponent<Animator>().Play("SetParam_06");//0ms
                    }
                }
            }
        }
        public void onClickTab1()
        {
            onClickTab(0);
        }
        public void onClickTab2()
        {
            onClickTab(1);
        }
        public void onClickTab(int nTouchTabIndex)
        {//원본의 OnTouchDown에서 태브부분
            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            int nOldTab = Globals.g_RuleSetInfo.GetTabIndex();
            if (Globals.g_RuleSetInfo.SelectTab(nTouchTabIndex))
            {
                int nNewTab = Globals.g_RuleSetInfo.GetTabIndex();
                if (nOldTab == nNewTab)
                    return;
                TabChangeAnim(nOldTab, nNewTab);
                UpdateTab();
            }
        }
        void TabChangeAnim(int nOldTab, int nNewTab)
        {
            if (nOldTab == nNewTab)
                return;

            int step = Globals.g_RuleSetInfo.GetGameMode() * 2;
            Tabs[step + nOldTab].SetActive(false);
            TabShowAnim(step + nNewTab);
            return;
        }
        private void UpdatePane()
        {
            if (Globals.g_RuleSetInfo.GetGameMode() == (int)RULE_MODE.RULESET_CPU)
            {
                RuleKind[(int)RULE_MODE.RULESET_CPU].SetActive(true);
                RuleKind[(int)RULE_MODE.RULESET_2P].SetActive(false);
                RuleKind[(int)RULE_MODE.RULESET_KIFU_INPUT].SetActive(false);
                Tabs[0].SetActive(true);
                Tabs[1].SetActive(false);
                
            }
            else if (Globals.g_RuleSetInfo.GetGameMode() == (int)RULE_MODE.RULESET_2P)
            {
                RuleKind[(int)RULE_MODE.RULESET_CPU].SetActive(false);
                RuleKind[(int)RULE_MODE.RULESET_2P].SetActive(true);
                RuleKind[(int)RULE_MODE.RULESET_KIFU_INPUT].SetActive(false);
                Tabs[2].SetActive(true);
                Tabs[3].SetActive(false);
            }
            else if (Globals.g_RuleSetInfo.GetGameMode() == (int)RULE_MODE.RULESET_KIFU_INPUT)
            {
                RuleKind[(int)RULE_MODE.RULESET_CPU].SetActive(false);
                RuleKind[(int)RULE_MODE.RULESET_2P].SetActive(false);
                RuleKind[(int)RULE_MODE.RULESET_KIFU_INPUT].SetActive(true);
                Tabs[4].SetActive(true);
            }

        }
        public void onClickOptionItem(GameObject optionItem)
        {//원본의 OnTouchDown에서 focus부문
            int nTouchItemNum = int.Parse(optionItem.name.Substring(optionItem.name.Length - 1)) - 1;
            if (nTouchItemNum >= 0 && nTouchItemNum < RULE_OPTION_ITEM_COUNT)
            {
                if (Globals.g_RuleSetInfo.SelectFocus(nTouchItemNum))
                {
                    UpdateFocus();
                }
            }
        }
        private void UpdateFocus()
        {
            OPTION_STATE[] OptionState = new OPTION_STATE[RULE_OPTION_ITEM_COUNT];
            int nNewTab = Globals.g_RuleSetInfo.GetTabIndex();
            int step = Globals.g_RuleSetInfo.GetGameMode() * (int)RuleSetInfo_Values.RULE_SETTING_COUNT;

            for (int i = 0; i < RULE_OPTION_ITEM_COUNT; i++)
            {
                if (i < Globals.RULE_TAB_ITEM_NUM[Globals.g_RuleSetInfo.GetGameMode()][Globals.g_RuleSetInfo.GetTabIndex()])
                {
                    //개개 방식에서 어느 태브에 몇번째가 무슨 setting인가를 받는다.
                    //nSettingIndex는 Settings배렬에서 방식에따라 항목을 지정할수 있다.  
                    int nSettingIndex = Globals.RULE_OPID_ARRAY[Globals.g_RuleSetInfo.GetGameMode()][nNewTab, i];
                    OptionState[i] = new OPTION_STATE();
                    if (i == Globals.g_RuleSetInfo.GetFocusIndex())
                    {
                        OptionState[i].bFocus = Constants.TRUE;
                        if (Globals.g_RuleSetInfo.IsActive(nSettingIndex))//IsVisible
                        {
                            //OptionState[i].bEnable = Constants.TRUE;
                            Settings[step + nSettingIndex].transform.GetChild<Transform>("Bg")
                            .gameObject.GetComponent<Animator>().Play("SetParam_01_1");
                        }
                        FocusItemAnim(Settings[step + nSettingIndex]);
                    }
                    else
                    {
                        OptionState[i].bFocus = Constants.FALSE;
                        if (Globals.g_RuleSetInfo.IsActive(nSettingIndex))//IsVisible
                        {
                            //OptionState[i].bEnable = Constants.TRUE;
                            Settings[step + nSettingIndex].transform.GetChild<Transform>("Bg")
                                .gameObject.GetComponent<Animator>().Play("SetParam_07");
                        }
                        LoseFocusItemAnim(Settings[step + nSettingIndex]);
                    }
                }
            }
            //PlayEM(SE_CURSOR);
            StartCoroutine(UpdateComment());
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
        public void onClickLeftTab()
        {
            OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_L);
        }
        public void onClickRightTab()
        {
            OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_R);
        }
        public void onClickOptionValueLeft(GameObject optionItem)
        {//원본의 OnTouchDown에서 option타치의 left부문
            onClickOptionItem(optionItem);//선택되였다는  효과를 위해
            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            int nTouchItemNum = int.Parse(optionItem.name.Substring(optionItem.name.Length - 1)) - 1;
            if (nTouchItemNum >= 0 && nTouchItemNum < RULE_OPTION_ITEM_COUNT)
            {
                if (Globals.g_RuleSetInfo.SelectFocus(nTouchItemNum))
                {
                    if (!Globals.g_RuleSetInfo.PrevValue())
                        return;
                    optionItem.transform.GetChild<Transform>("LeftArrow")
                       .gameObject.GetComponent<Animator>().Play("SetParam_03_1", -1, 0);//10ms
                    UpdateValue(CHANGE_VALUE_TYPE.L_BTN_CHANGE);
                }
            }
        }
        public void onClickOptionValueRight(GameObject optionItem)
        {//원본의 OnTouchDown에서 option타치의 right부문
            onClickOptionItem(optionItem);//선택되였다는  효과를 위해
            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            int nTouchItemNum = int.Parse(optionItem.name.Substring(optionItem.name.Length - 1)) - 1;
            if (nTouchItemNum >= 0 && nTouchItemNum < RULE_OPTION_ITEM_COUNT)
            {
                if (Globals.g_RuleSetInfo.SelectFocus(nTouchItemNum))
                {
                    if (!Globals.g_RuleSetInfo.NextValue())
                        return;
                    optionItem.transform.GetChild<Transform>("RightArrow")
                        .gameObject.GetComponent<Animator>().Play("SetParam_03_2", -1, 0);//10ms
                    UpdateValue(CHANGE_VALUE_TYPE.R_BTN_CHANGE);
                }
            }
        }
        private void UpdateValue(CHANGE_VALUE_TYPE nChangeType)
        {
            StartCoroutine(UpdateOptionState());
        }
        private BOOL IsSameRule()
        {
            RuleSetInfo ruleInfo = Globals.g_RuleSetInfo.GetRuleSetInfo();

            if (m_rule.isSameObject(ruleInfo))
                return Constants.TRUE;
            //if (memcmp(&m_rule, &ruleInfo, sizeof(RuleSetInfo)) == 0)
            //    return Constants.TRUE;
            return Constants.FALSE;
        }
        public void onClickBackBtn()
        {
            OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_CROSS);
        }
        public void onClickOKbtn()
        {
            if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
                OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_GAME_START);
            else
                OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_SELECT);
        }












        void updateAutoUI()
        {
//# ifdef _AUTO_GAME_MODE_
            if (m_nTestLSet != 0)
            {
                AutoPart.SetActive(true);
                m_textBlackLevel.text = "黒 Test Level = " + Common.g_nBTestLevel;
                m_textGoteLevel.text = "白 Test Level = " + Common.g_nWTestLevel;
            }
            else
            {
                AutoPart.SetActive(false);
            }
//#endif
        }


        private void Update()
        {
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;
            CheckKeyEvent();

            //# ifdef _AUTO_GAME_MODE_
            //if (m_nTestLSet != 0)
            //{
            //    if (InputManager.Instance.IsTrigger(BTN.START))//plus
            //    {
            //        Common.g_bAutoGameTest = true;
            //        Globals.g_playRule = Globals.g_RuleSetInfo.getCloneObject();
            //        Globals.g_playRule.SetCpuLevel(Common.g_nBTestLevel);
            //        Globals.g_playRule.SetBlackPlayer(1);
            //        StartCoroutine(onDestoryAction(WND_LIST.WND_GAME));
            //    }
            //}
            
            //if (InputManager.Instance.IsTrigger(BTN.UP))
            //{
            //    if (m_nTestLSet == 0)
            //    {
                    
            //    }
            //    else if (m_nTestLSet == 1)
            //    {
            //        Common.g_nBTestLevel--;
            //        if (Common.g_nBTestLevel < 0)
            //            Common.g_nBTestLevel = 11;
            //        updateAutoUI();
            //        return;
            //    }
            //    else if (m_nTestLSet == 2)
            //    {
            //        Common.g_nWTestLevel--;
            //        if (Common.g_nWTestLevel < 0)
            //            Common.g_nWTestLevel = 11;
            //        updateAutoUI();
            //        return;
            //    }
            //}
            //if (InputManager.Instance.IsTrigger(BTN.DOWN))
            //{
            //    if (m_nTestLSet == 0)
            //    {
                    
            //    }
            //    else if (m_nTestLSet == 1)
            //    {
            //        Common.g_nBTestLevel++;
            //        if (Common.g_nBTestLevel > 11)
            //            Common.g_nBTestLevel = 0;
            //        updateAutoUI();
            //        return;
            //    }
            //    else if (m_nTestLSet == 2)
            //    {
            //        Common.g_nWTestLevel++;
            //        if (Common.g_nWTestLevel > 11)
            //            Common.g_nWTestLevel = 0;
            //        updateAutoUI();
            //        return;
            //    }
            //}
            //if (InputManager.Instance.IsTrigger(BTN.X))
            //{
            //    if (!Common.g_bAutoScreenTest)
            //    {
            //        if (m_nTestLSet == 1)
            //            m_nTestLSet = 0;
            //        else
            //            m_nTestLSet = 1;
            //        updateAutoUI();
            //        return;
            //    }
            //}
            //if (InputManager.Instance.IsTrigger(BTN.Y))
            //{
            //    if (!Common.g_bAutoScreenTest)
            //    {
            //        if (m_nTestLSet == 2)
            //            m_nTestLSet = 0;
            //        else
            //            m_nTestLSet = 2;
            //        updateAutoUI();
            //        return;
            //    }
            //}
            
        }
        public void OnKeyDown(KEYS key)
        {
            switch (key)
            {
                case KEYS.LEFT:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        if (!Globals.g_RuleSetInfo.PrevValue())
                            return;
                        int step = Globals.g_RuleSetInfo.GetGameMode() * (int)RuleSetInfo_Values.RULE_SETTING_COUNT;
                        int nSettingIndex = Globals.RULE_OPID_ARRAY[Globals.g_RuleSetInfo.GetGameMode()][Globals.g_RuleSetInfo.GetTabIndex(), Globals.g_RuleSetInfo.GetFocusIndex()];
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("LeftArrow")
                           .gameObject.GetComponent<Animator>().Play("SetParam_03_1", -1, 0);//10ms
                        UpdateValue(CHANGE_VALUE_TYPE.L_BTN_CHANGE);
                        break;
                    }
                case KEYS.RIGHT:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        if (!Globals.g_RuleSetInfo.NextValue())
                            return;
                        int step = Globals.g_RuleSetInfo.GetGameMode() * (int)RuleSetInfo_Values.RULE_SETTING_COUNT;
                        int nSettingIndex = Globals.RULE_OPID_ARRAY[Globals.g_RuleSetInfo.GetGameMode()][Globals.g_RuleSetInfo.GetTabIndex(), Globals.g_RuleSetInfo.GetFocusIndex()];
                        Settings[step + nSettingIndex].transform.GetChild<Transform>("RightArrow")
                            .gameObject.GetComponent<Animator>().Play("SetParam_03_2", -1, 0);//10ms
                        UpdateValue(CHANGE_VALUE_TYPE.R_BTN_CHANGE);
                        break;
                    }
                case KEYS.UP:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        if (!Globals.g_RuleSetInfo.PrevFocus())
                            return;
                        UpdateFocus();
                        break;
                    }
                case KEYS.DOWN:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        if (!Globals.g_RuleSetInfo.NextFocus())
                            return;
                        UpdateFocus();
                        break;
                    }
                case KEYS.B:
                    {
                        UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);

                        OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_CROSS);
                        break;
                    }
                case KEYS.A:
                    {
                        UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);

                        if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
                            OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_GAME_START);
                        else
                            OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_SELECT);
                        break;
                    }
                case KEYS.L:
                    {
                        if (Globals.g_RuleSetInfo.GetGameMode() == (int)RULE_MODE.RULESET_CPU)
                        {
                            RuleKind[(int)RULE_MODE.RULESET_CPU].transform.GetChild<Transform>("LeftBtn")
                                .gameObject.GetComponent<Animator>().Play("COMN_btnE_01_2");
                            OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_L);

                        }
                        else if (Globals.g_RuleSetInfo.GetGameMode() == (int)RULE_MODE.RULESET_2P)
                        {
                            RuleKind[(int)RULE_MODE.RULESET_2P].transform.GetChild<Transform>("LeftBtn")
                                .gameObject.GetComponent<Animator>().Play("COMN_btnE_01_2");
                            OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_L);

                        }
                        break;
                    }
                case KEYS.R:
                    {
                        if (Globals.g_RuleSetInfo.GetGameMode() == (int)RULE_MODE.RULESET_CPU)
                        {
                            RuleKind[(int)RULE_MODE.RULESET_CPU].transform.GetChild<Transform>("RightBtn")
                                .gameObject.GetComponent<Animator>().Play("COMN_btnE_01_1");
                            OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_R);

                        }
                        else if (Globals.g_RuleSetInfo.GetGameMode() == (int)RULE_MODE.RULESET_2P)
                        {
                            RuleKind[(int)RULE_MODE.RULESET_2P].transform.GetChild<Transform>("RightBtn")
                                .gameObject.GetComponent<Animator>().Play("COMN_btnE_01_1");
                            OnCommand(RULESET_KEY_BTN_LIST.IDC_BTN_KEY_R);

                        }
                        break;
                    }
            }
        }
        //public void OnKeyPress(DWORD key)
        //{
        //    OnKeyDown(key);
        //}
        //public void OnTouchDown( const CPoint &touch )
        //{
        //    int nTouchTabIndex = GetTabTouchInfo(touch);
        //    if (nTouchTabIndex >= 0)
        //    {
        //        int nOldTab = g_RuleSetInfo.GetTabIndex();
        //        if (g_RuleSetInfo.SelectTab(nTouchTabIndex))
        //        {
        //            int nNewTab = g_RuleSetInfo.GetTabIndex();
        //            TabChangeAnim(nOldTab, nNewTab);
        //            PlayEM(SE_CURSOR);
        //            UpdateTab();
        //        }
        //        return;
        //    }

        //    OPTION_TOUCH_INFO stTouchInfo;
        //    if (m_optionGrp.GetTouchInfo(touch, &stTouchInfo))
        //    {
        //        if (stTouchInfo.nTouchItemNum >= 0 && stTouchInfo.nTouchItemNum<RULE_OPTION_ITEM_COUNT)
        //        {
        //            if (g_RuleSetInfo.SelectFocus(stTouchInfo.nTouchItemNum))
        //            {
        //                if (stTouchInfo.nItemTouch == ITEM_LBTN)
        //                {
        //                    if (!g_RuleSetInfo.PrevValue())
        //                        return;
        //                    UpdateValue(L_BTN_CHANGE);
        //                }
        //                else if (stTouchInfo.nItemTouch == ITEM_RBTN)
        //                {
        //                    if (!g_RuleSetInfo.NextValue())
        //                        return;
        //                    UpdateValue(R_BTN_CHANGE);
        //                }
        //                else
        //                {
        //                    UpdateFocus();//UpdateOptionState();
        //                }
        //                UpdateComment();
        //            }
        //        }
        //    }
        //}

        public void OnCommand(RULESET_KEY_BTN_LIST nCmd)
        {
            switch (nCmd)
            {
                case RULESET_KEY_BTN_LIST.IDC_BTN_KEY_GAME_START:
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        if (Globals.g_UserInfo.GetGameMode() == GAME_MODE.MODE_KIFU_INPUT)
                        {
                            //ASSERT(FALSE);
                            return;
                        }

                        Globals.g_playRule = Globals.g_RuleSetInfo.getCloneObject();

                        //if (IsPairGame())
                        //{
                        //    Globals.g_playRule.SetBlackPlayer(2);
                        //    Globals.g_playRule.SetTeai(0);
                        //    Globals.g_playRule.SetTeai(0);
                        //    Globals.g_playRule.SetKomi(13);
                        //    Globals.g_playRule.SetBoardSize(2);
                        //    Globals.g_playRule.SetFirstMove(0);
                        //}
                        //else
                        //{
                        //    Globals.g_playRule.SetFirstPlayerInPair(1);
                        //}

                        if (!IsSameRule())
                            Globals.AutoSaveProc();

                        StartCoroutine(onDestoryAction(WND_LIST.WND_GAME));
                        //if (!m_bSwitching)
                        //    MyDestroy(WND_GAME);
                        //else
                        //    MyDestroy(-WND_GAME);
                        break;
                    }
                case RULESET_KEY_BTN_LIST.IDC_BTN_KEY_SELECT:
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
                        {
                            //ASSERT(FALSE);
                            return;
                        }

                        Globals.g_playRule = Globals.g_RuleSetInfo.getCloneObject();
                        if (!IsSameRule())
                            Globals.AutoSaveProc();

                        StartCoroutine(onDestoryAction(WND_LIST.WND_GAME));
                        //if (!m_bSwitching)
                        //    MyDestroy(WND_GAME);
                        //else
                        //    MyDestroy(-WND_GAME);

                        break;
                    }
                case RULESET_KEY_BTN_LIST.IDC_BTN_KEY_CROSS:
                    {
                        //SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                        Globals.g_RuleSetInfo.SetRuleSetInfo(m_rule); // modoru setting.

                        StartCoroutine(onDestoryAction(nPrevWnd, false));
                        //if (IsPairGame())
                        //    MyDestroy(WND_PAIR);
                        //else if (g_UserInfo.GetGameMode() == MODE_KIFU_INPUT)
                        //    MyDestroy(WND_NOR_GAMEMENU);
                        //else
                        //    MyDestroy(WND_SELOPP);

                        break;
                    }
                case RULESET_KEY_BTN_LIST.IDC_BTN_KEY_L:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        int nOldTab = Globals.g_RuleSetInfo.GetTabIndex();
                        if (!Globals.g_RuleSetInfo.PrevTab())
                            return;
                        int nNewTab = Globals.g_RuleSetInfo.GetTabIndex();
                        //PlayEM(SE_CURSOR);
                        TabChangeAnim(nOldTab, nNewTab);
                        UpdateTab();
                        break;
                    }
                case RULESET_KEY_BTN_LIST.IDC_BTN_KEY_R:
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        int nOldTab = Globals.g_RuleSetInfo.GetTabIndex();
                        if (!Globals.g_RuleSetInfo.NextTab())
                            return;
                        int nNewTab = Globals.g_RuleSetInfo.GetTabIndex();
                        //PlayEM(SE_CURSOR);
                        TabChangeAnim(nOldTab, nNewTab);
                        UpdateTab();
                        break;
                    }
            }
        }
        private void CreateButton()
        {
            //if (Globals.g_RuleSetInfo.GetGameMode() == RULE_MODE.RULESET_CPU)
            //{

            //}
            //if (Globals.g_UserInfo.GetGameMode() != GAME_MODE.MODE_KIFU_INPUT)
            //{

            //}
            //else
            //{

            //}
            return;
        }
        private void MyDestroy(int nWnd)
        {
            //if (g_UserInfo.GetGameMode() == MODE_KIFU_INPUT)
            //    Animation(&m_t2g, &m_lyt, "C3_OutAni_2");
            //else
            //    Animation(&m_t2g, &m_lyt, "C3_OutAni_1");
            //if ((nWnd != WND_NOR_GAMEMENU) && (nWnd != WND_SELOPP) && (nWnd != WND_PAIR))
            //{
            //    StopBGM();
            //}
            //DestroyWindow(nWnd);
        }
        private void GetLabelText(string pszTextGxtName, int nSettingIndex)
        {
            //  char* pszLabelGxtName[] =
            //          {
            //      "C3_mtexComset.gxt",
            //      "C3_mtexSente.gxt",
            //      "C3_mtexTeaiwari.gxt",
            //      "C3_mtexKomi.gxt",
            //      "C3_mtexGoban.gxt",
            //      "C3_mtexComsyote.gxt",
            ///*"C3_mtexTaimen.gxt",*/
            //"C3_mtexPairset.gxt",
            //      "C3_mtexPaircomset.gxt"
            //  };

            //  if (IsPairGame() && (nSettingIndex == 0))
            //      nSettingIndex = 7;

            //  strcpy(pszTextGxtName, pszLabelGxtName[nSettingIndex]);
            //  return;
        }
        private void GetValueText(string pszTextGxtName, int nIndex, int Value)
        {
            //   char* pszTxtValue[RULE_SETTING_COUNT][20] =
            //        {
            //         {"C3_ptexBeginner.gxt", "C3_ptex9k.gxt", "C3_ptex8k.gxt", "C3_ptex7k.gxt", "C3_ptex6k.gxt", "C3_ptex5k.gxt", "C3_ptex4k.gxt", "C3_ptex3k.gxt", "C3_ptex2k.gxt", "C3_ptex1k.gxt", "C3_ptex1d.gxt", "C3_ptex2d.gxt" },
            //         {"C3_ptexPlayer.gxt", "C3_ptexCom.gxt", "C3_ptexNigiri.gxt"},
            //         {"C3_ptexTagai.gxt", "C3_ptexJyosen.gxt", "C3_ptex2si.gxt", "C3_ptex3si.gxt", "C3_ptex4si.gxt", "C3_ptex5si.gxt", "C3_ptex6si.gxt", "C3_ptex7si.gxt", "C3_ptex8si.gxt", "C3_ptex9si.gxt"}, 
            //         {"C3_ptexNo.gxt", "C3_ptexHanmoku.gxt", "C3_ptes1moku.gxt", "C3_ptex1mokuhan.gxt", "C3_ptes2moku.gxt", "C3_ptex2mokuhan.gxt", "C3_ptes3moku.gxt", "C3_ptex3mokuhan.gxt", "C3_ptes4moku.gxt", "C3_ptex4mokuhan.gxt", "C3_ptes5moku.gxt", "C3_ptex5mokuhan.gxt", "C3_ptes6moku.gxt", "C3_ptex6mokuhan.gxt", "C3_ptex7moku.gxt", "C3_ptex7mokuhan.gxt", "C3_ptex8moku.gxt", "C3_ptex8mokuhan.gxt", "C3_ptex9moku.gxt", "C3_ptex9mokuhan.gxt"},
            //         {"C3_ptex9ro.gxt", "C3_ptex13ro.gxt", "C3_ptex19ro.gxt"},
            //         {"C3_ptexSetno.gxt", "C3_ptexRtop.gxt", "C3_ptexLtop.gxt"},
            //         {"C3_ptexRandom.gxt", "C3_ptexPlayer.gxt", "C3_ptexPartner.gxt"}
            //        };
            //char* pszTxtValue_Disable[RULE_SETTING_COUNT][20] =
            //{
            // {"C3_ptexBeginner.gxt", "C3_ptex9k.gxt", "C3_ptex8k.gxt", "C3_ptex7k.gxt", "C3_ptex6k.gxt", "C3_ptex5k.gxt", "C3_ptex4k.gxt", "C3_ptex3k.gxt", "C3_ptex2k.gxt", "C3_ptex1k.gxt", "C3_ptex1d.gxt", "C3_ptex2d.gxt" },
            // {"C3_ptexPlayer.gxt", "C3_ptexCom.gxt", "C3_ptexNigiri.gxt"},
            // {"C3_ptexTagai_d.gxt", "C3_ptexJyosen_d.gxt", "C3_ptex2si_d.gxt", "C3_ptex3si_d.gxt", "C3_ptex4si_d.gxt", "C3_ptex5si_d.gxt", "C3_ptex6si_d.gxt", "C3_ptex7si_d.gxt", "C3_ptex8si_d.gxt", "C3_ptex9si_d.gxt"}, 
            // {"C3_ptexNo_d.gxt", "C3_ptexHanmoku.gxt", "C3_ptes1moku.gxt", "C3_ptex1mokuhan.gxt", "C3_ptes2moku.gxt", "C3_ptex2mokuhan.gxt", "C3_ptes3moku.gxt", "C3_ptex3mokuhan.gxt", "C3_ptes4moku.gxt", "C3_ptex4mokuhan.gxt", "C3_ptes5moku.gxt", "C3_ptex5mokuhan.gxt", "C3_ptes6moku.gxt", "C3_ptex6mokuhan.gxt", "C3_ptex7moku.gxt", "C3_ptex7mokuhan.gxt", "C3_ptex8moku.gxt", "C3_ptex8mokuhan.gxt", "C3_ptex9moku.gxt", "C3_ptex9mokuhan.gxt"},
            // {"C3_ptex9ro_d.gxt", "C3_ptex13ro_d.gxt", "C3_ptex19ro_d.gxt"},
            // {"C3_ptexSetno_d.gxt", "C3_ptexRtop_d.gxt", "C3_ptexLtop_d.gxt"},
            // {"C3_ptexRandom.gxt", "C3_ptexPlayer.gxt", "C3_ptexPartner.gxt"}
            //};

            //int nSettingIndex = RULE_OPID_ARRAY[g_RuleSetInfo.GetGameMode()][g_RuleSetInfo.GetTabIndex()][nIndex];

            //if ((nSettingIndex == RULE_SETTING_PLAYER) && (g_RuleSetInfo.GetGameMode() == RULESET_2P) )
            //{
            // if (g_RuleSetInfo.GetValue(nSettingIndex) == 0)

            //           sprintf(pszTextGxtName, "C3_ptexPlayer1.gxt");
            // else if (g_RuleSetInfo.GetValue(nSettingIndex) == 1)

            //           sprintf(pszTextGxtName, "C3_ptexPlayer2.gxt");
            // else

            //           sprintf(pszTextGxtName, "C3_ptexNigiri.gxt");
            //}
            //else
            //{
            // if (g_RuleSetInfo.IsActive(nSettingIndex))

            //           sprintf(pszTextGxtName, pszTxtValue[nSettingIndex][g_RuleSetInfo.GetValue(nSettingIndex)]);
            // else

            //           sprintf(pszTextGxtName, pszTxtValue_Disable[nSettingIndex][g_RuleSetInfo.GetValue(nSettingIndex)]);
            //}
        }
        public override void OnKeyPress(KEYS key, int nController)
        {
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;

            //# ifdef _AUTO_GAME_MODE_
            if (m_nTestLSet != 0)
            {
                if (Input.GetKeyDown(csKeyCode.KEY_SELECT))
                {
                    //# ifdef _AUTO_SCREEN_TEST_
                    //                    if (g_bAutoScreenTest == TRUE)
                    //                        return;
                    //#endif
                    Common.g_bAutoGameTest = true;
                    Globals.g_playRule = Globals.g_RuleSetInfo.getCloneObject();
                    Globals.g_playRule.SetCpuLevel(Common.g_nBTestLevel);
                    Globals.g_playRule.SetBlackPlayer(1);
                    StartCoroutine(onDestoryAction(WND_LIST.WND_GAME));
                }
            }
            //#endif
            //# ifdef _AUTO_GAME_MODE_
            //                case KEY_LEFT:
            //                    if (!g_RuleSetInfo.PrevValue())
            //                        return;
            //                    //		PlayEM( SE_CURSOR );
            //                    UpdateValue(L_BTN_CHANGE);
            //                    break;
            //                case KEY_RIGHT:
            //                    if (!g_RuleSetInfo.NextValue())
            //                        return;
            //                    //		PlayEM( SE_CURSOR );
            //                    UpdateValue(R_BTN_CHANGE);
            //                    break;
            if (Input.GetKeyDown(csKeyCode.KEY_UP))
            {
                if (m_nTestLSet == 0)
                {
                    //if (!Globals.g_RuleSetInfo.PrevFocus())
                    //    return;
                    ////			PlayEM( SE_CURSOR );
                    //UpdateFocus();
                }
                else if (m_nTestLSet == 1)
                {
                    Common.g_nBTestLevel--;
                    if (Common.g_nBTestLevel < 0)
                        Common.g_nBTestLevel = 11;
                    updateAutoUI();
                    return;
                }
                else if (m_nTestLSet == 2)
                {
                    Common.g_nWTestLevel--;
                    if (Common.g_nWTestLevel < 0)
                        Common.g_nWTestLevel = 11;
                    updateAutoUI();
                    return;
                }
            }
            if (Input.GetKeyDown(csKeyCode.KEY_DOWN))
            {
                if (m_nTestLSet == 0)
                {
                    //if (!Globals.g_RuleSetInfo.NextFocus())
                    //    return;
                    ////			PlayEM( SE_CURSOR );
                    //UpdateFocus();
                }
                else if (m_nTestLSet == 1)
                {
                    Common.g_nBTestLevel++;
                    if (Common.g_nBTestLevel > 11)
                        Common.g_nBTestLevel = 0;
                    updateAutoUI();
                    return;
                }
                else if (m_nTestLSet == 2)
                {
                    Common.g_nWTestLevel++;
                    if (Common.g_nWTestLevel > 11)
                        Common.g_nWTestLevel = 0;
                    updateAutoUI();
                    return;
                }
            }
            if (Input.GetKeyDown(csKeyCode.KEY_TRIANGLE))
            {
                if (!Common.g_bAutoScreenTest)
                {
                    if (m_nTestLSet == 1)
                        m_nTestLSet = 0;
                    else
                        m_nTestLSet = 1;
                    updateAutoUI();
                    return;
                }
            }
            if (Input.GetKeyDown(csKeyCode.KEY_SQUARE))
            {
                if (!Common.g_bAutoScreenTest)
                {
                    if (m_nTestLSet == 2)
                        m_nTestLSet = 0;
                    else
                        m_nTestLSet = 2;
                    updateAutoUI();
                    return;
                }
            }


            OnKeyDown(key);
           
        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }

        /// <summary>
        /// Setup mouse click handlers for all rule panel buttons
        /// </summary>
        void SetupButtons()
        {
            Debug.Log("RulePanelManager: SetupButtons called");

            // Setup page tab buttons
            if (PageTabs != null)
            {
                for (int i = 0; i < PageTabs.Length; i++)
                {
                    if (PageTabs[i] == null) continue;

                    int tabIndex = i;
                    EnsureGameObjectHasCollider(PageTabs[i]);
                    UIEventListener listener = UIEventListener.Get(PageTabs[i]);
                    if (listener == null)
                    {
                        listener = PageTabs[i].AddComponent<UIEventListener>();
                    }
                    if (listener != null)
                    {
                        listener.onClick = (go) => {
                            Debug.Log($"RulePanelManager: Mouse clicked on page tab {tabIndex}");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                // Calculate the actual tab index within the current game mode
                                int step = Globals.g_RuleSetInfo.GetGameMode() * 2;
                                int actualTabIndex = tabIndex - step;
                                if (actualTabIndex >= 0 && actualTabIndex < 2)
                                {
                                    onClickTab(actualTabIndex);
                                }
                            }
                        };
                    }
                }
            }

            // Setup Settings (option items)
            if (Settings != null)
            {
                for (int i = 0; i < Settings.Length; i++)
                {
                    if (Settings[i] == null) continue;

                    GameObject settingItem = Settings[i];
                    EnsureGameObjectHasCollider(settingItem);
                    UIEventListener listener = UIEventListener.Get(settingItem);
                    if (listener == null)
                    {
                        listener = settingItem.AddComponent<UIEventListener>();
                    }
                    if (listener != null)
                    {
                        GameObject item = settingItem;
                        listener.onClick = (go) => {
                            Debug.Log($"RulePanelManager: Mouse clicked on option item {item.name}");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickOptionItem(item);
                            }
                        };
                    }

                    // Setup left/right arrow buttons
                    Transform leftArrow = settingItem.transform.Find("LeftArrow");
                    if (leftArrow != null)
                    {
                        EnsureGameObjectHasCollider(leftArrow.gameObject);
                        UIEventListener leftListener = UIEventListener.Get(leftArrow.gameObject);
                        if (leftListener == null)
                        {
                            leftListener = leftArrow.gameObject.AddComponent<UIEventListener>();
                        }
                        if (leftListener != null)
                        {
                            GameObject item = settingItem;
                            leftListener.onClick = (go) => {
                                Debug.Log($"RulePanelManager: Mouse clicked on Left Arrow for {item.name}");
                                if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                                {
                                    onClickOptionValueLeft(item);
                                }
                            };
                        }
                    }

                    Transform rightArrow = settingItem.transform.Find("RightArrow");
                    if (rightArrow != null)
                    {
                        EnsureGameObjectHasCollider(rightArrow.gameObject);
                        UIEventListener rightListener = UIEventListener.Get(rightArrow.gameObject);
                        if (rightListener == null)
                        {
                            rightListener = rightArrow.gameObject.AddComponent<UIEventListener>();
                        }
                        if (rightListener != null)
                        {
                            GameObject item = settingItem;
                            rightListener.onClick = (go) => {
                                Debug.Log($"RulePanelManager: Mouse clicked on Right Arrow for {item.name}");
                                if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                                {
                                    onClickOptionValueRight(item);
                                }
                            };
                        }
                    }
                }
            }

            // Setup Left/Right tab buttons in RuleKind
            if (RuleKind != null)
            {
                for (int i = 0; i < RuleKind.Length; i++)
                {
                    if (RuleKind[i] == null) continue;

                    Transform leftBtn = RuleKind[i].transform.Find("LeftBtn");
                    if (leftBtn != null)
                    {
                        EnsureGameObjectHasCollider(leftBtn.gameObject);
                        UIEventListener leftListener = UIEventListener.Get(leftBtn.gameObject);
                        if (leftListener == null)
                        {
                            leftListener = leftBtn.gameObject.AddComponent<UIEventListener>();
                        }
                        if (leftListener != null)
                        {
                            leftListener.onClick = (go) => {
                                Debug.Log($"RulePanelManager: Mouse clicked on Left Tab button for RuleKind {i}");
                                if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                                {
                                    onClickLeftTab();
                                }
                            };
                        }
                    }

                    Transform rightBtn = RuleKind[i].transform.Find("RightBtn");
                    if (rightBtn != null)
                    {
                        EnsureGameObjectHasCollider(rightBtn.gameObject);
                        UIEventListener rightListener = UIEventListener.Get(rightBtn.gameObject);
                        if (rightListener == null)
                        {
                            rightListener = rightBtn.gameObject.AddComponent<UIEventListener>();
                        }
                        if (rightListener != null)
                        {
                            rightListener.onClick = (go) => {
                                Debug.Log($"RulePanelManager: Mouse clicked on Right Tab button for RuleKind {i}");
                                if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                                {
                                    onClickRightTab();
                                }
                            };
                        }
                    }
                }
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
                            Debug.Log("RulePanelManager: Mouse clicked on Back button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickBackBtn();
                            }
                        };
                    }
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
                            Debug.Log("RulePanelManager: Mouse clicked on OK button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickOKbtn();
                            }
                        };
                    }
                }
            }

            Debug.Log("RulePanelManager: SetupButtons completed");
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