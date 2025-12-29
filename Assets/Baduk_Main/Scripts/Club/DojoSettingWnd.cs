using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DojoSettingWnd : KeyEventHandler, MessageControlEvent
{
    bool isEnableKey = false;
    const string AUTOSAVE_TITLE = "このアニメーションの表示中はオートセーブを行っています。\nデータが破損する可能性がありますので、\n電源を切らないようにしてください。";
    public static DojoSettingWnd Instance;
    public enum Dojo_List
    {
        Dojo_Gameset,
        Dojo_Char,
        Dojo_Rule,
    };

    public Dojo_List m_wndSelect;
    public Dojo_List m_wndTemp;

    public GameObject dojoMenuTab;
    public GameObject dojoCharTab;
    public GameObject dojoRuleTab;

    public GameObject m_btnFormat;
    public GameObject m_btnStart;
    public GameObject m_btnSelect;
    public GameObject m_btnB;

    public GameObject focusInfoObj;
    public GameObject[] dispTitles;
    public GameObject dispTitle_1;
    public GameObject focusInfoRoot;
    public GameObject fadeBlack;


    void Awake()
    {
        Instance = this;
        m_wndSelect = Dojo_List.Dojo_Gameset;

        if (m_btnFormat.GetComponent<AnimationSolver>() == null)
            m_btnFormat.AddComponent<AnimationSolver>();
        if (m_btnStart.GetComponent<AnimationSolver>() == null)
            m_btnStart.AddComponent<AnimationSolver>();
        if (m_btnSelect.GetComponent<AnimationSolver>() == null)
            m_btnSelect.AddComponent<AnimationSolver>();
        if (m_btnB.GetComponent<AnimationSolver>() == null)
            m_btnB.AddComponent<AnimationSolver>();
        if (focusInfoObj.GetComponent<AnimationSolver>() == null)
            focusInfoObj.AddComponent<AnimationSolver>();
        for (int i = 0; i < dispTitles.Length; i++)
        {
            if (dispTitles[i].GetComponent<AnimationSolver>() == null)
                dispTitles[i].AddComponent<AnimationSolver>();
        }

        if (dispTitle_1.GetComponent<AnimationSolver>() == null)
            dispTitle_1.AddComponent<AnimationSolver>();

        if (focusInfoRoot.GetComponent<AnimationSolver>() == null)
            focusInfoRoot.AddComponent<AnimationSolver>();
        if (fadeBlack.GetComponent<AnimationSolver>() == null)
            fadeBlack.AddComponent<AnimationSolver>();

        m_wndTemp = Dojo_List.Dojo_Gameset;

        StartCoroutine(HidePanel(0.33f));
    }

    private void Start()
    {
        OnInitWindow();
    }

    public void OnInitWindow()
    {
        //init cmd btns
        // LUS 20210115 No.780 FadeIn -> SetInit
        m_btnB.GetComponent<AnimationSolver>().SetInit(new Vector3(-700, -502, 0), 0);
        m_btnFormat.GetComponent<AnimationSolver>().SetInit(new Vector3(700, -482, 0), 0);
        m_btnStart.GetComponent<AnimationSolver>().SetInit(new Vector3(700, -482, 0), 0);
        m_btnSelect.GetComponent<AnimationSolver>().SetInit(new Vector3(700, -502, 0), 0);
        focusInfoRoot.GetComponent<AnimationSolver>().SetInit(new Vector3(-100, 0, 0), 0);
        dispTitle_1.GetComponent<AnimationSolver>().SetInit(new Vector3(100, 0, 0), 0);

        dojoMenuTab.GetComponent<DojoMenuTab>().OnInitWindow();
        dojoCharTab.GetComponent<DojoCharTab>().OnInitWindow();
        dojoRuleTab.GetComponent<DojoRuleTab>().OnInitWindow();
    }

    public void DestroyBeforeAnimation()
    {
        if (focusInfoRoot.GetComponent<TweenPosition>() != null)
            Destroy(focusInfoRoot.GetComponent<TweenPosition>());
        if (focusInfoRoot.GetComponent<TweenAlpha>() != null)
            Destroy(focusInfoRoot.GetComponent<TweenAlpha>());
        if (focusInfoRoot.GetComponent<TweenScale>() != null)
            Destroy(focusInfoRoot.GetComponent<TweenScale>());

        if (dispTitle_1.GetComponent<TweenPosition>() != null)
            Destroy(dispTitle_1.GetComponent<TweenPosition>());
        if (dispTitle_1.GetComponent<TweenAlpha>() != null)
            Destroy(dispTitle_1.GetComponent<TweenAlpha>());
        if (dispTitle_1.GetComponent<TweenScale>() != null)
            Destroy(dispTitle_1.GetComponent<TweenScale>());
        focusInfoRoot.GetComponent<UIWidget>().alpha = 0;
    }

    public void OnShowWindow()
    {
        dojoMenuTab.GetComponent<DojoMenuTab>().isEnableKey = false;
        dojoCharTab.GetComponent<DojoCharTab>().isEnableKey = false;
        dojoRuleTab.GetComponent<DojoRuleTab>().isEnableKey = false;

        SoundManager.m_pYomiSound.PlayBGM(Game.GameEngine.WSD_BGM_SETTING);
        SetTitle(m_wndSelect);
        SetBtnInitStatus(m_wndSelect);

        switch (m_wndSelect)
        {
            case Dojo_List.Dojo_Gameset:
                dojoMenuTab.GetComponent<DojoMenuTab>().OnShowWindow();
                break;
            case Dojo_List.Dojo_Char:
                dojoCharTab.GetComponent<DojoCharTab>().OnShowWindow();
                break;
            case Dojo_List.Dojo_Rule:
                dojoRuleTab.GetComponent<DojoRuleTab>().OnShowWindow();
                break;
        }

        transform.GetComponent<UIPanel>().alpha = 1;
        FadeInAnim(m_wndSelect);

        StartCoroutine(ChangeLockState());
    }

    IEnumerator ChangeLockState()
    {
        yield return new WaitForSeconds(1.0f);
        isEnableKey = true;
    }


    public bool isAutoSave()
    {
        return false;
    }

    public void SetBtnInitStatus(Dojo_List wndCurrent)
    {
        int nWnd = (int)wndCurrent;
        switch (nWnd)
        {
            case (int)Dojo_List.Dojo_Gameset:
                {
                    dojoMenuTab.GetComponent<DojoMenuTab>().UpdateComment();
                    dojoMenuTab.GetComponent<DojoMenuTab>().SetBtnInitStatus();
                }
                break;
            case (int)Dojo_List.Dojo_Char:
                {
                    dojoCharTab.GetComponent<DojoCharTab>().SetBtnInitStatus();
                }
                break;
            case (int)Dojo_List.Dojo_Rule:
                {
                    //				dojoRuleTab.GetComponent<DojoRuleTab>().UpdateComment();
                }
                break;
        }
    }

    public void SetTitle(Dojo_List wndList)
    {
        int nTitleIndex = 0;
        switch (wndList)
        {
            case Dojo_List.Dojo_Gameset:
                nTitleIndex = 1;
                break;
            case Dojo_List.Dojo_Char:
                nTitleIndex = 2;
                break;

            case Dojo_List.Dojo_Rule:
                nTitleIndex = 3;
                break;
        }

        for (int i = 1; i <= 3; i++)
        {
            if (i == nTitleIndex)
            {
                transform.Find("DispTitle/DispTitleText_" + (i + 1).ToString()).GetComponent<UITexture>().alpha = 1;
            }
            else
            {
                transform.Find("DispTitle/DispTitleText_" + (i + 1).ToString()).GetComponent<UITexture>().alpha = 0;
            }
        }
    }

    //FadeIn Dojo
    void FadeInAnim(Dojo_List curWndList)
    {
        dispTitle_1.GetComponent<AnimationSolver>().FadeIn(0.33f, 0.33f, new Vector3(100, 0, 0), new Vector3(0, 0, 0), 0, 1);
        if (curWndList != Dojo_List.Dojo_Char)
            focusInfoRoot.GetComponent<AnimationSolver>().FadeIn(0.33f, 0.33f, new Vector3(-100, 0, 0), new Vector3(0, 0, 0), 0, 1);

        switch (curWndList)
        {
            case Dojo_List.Dojo_Gameset:
                m_btnB.GetComponent<AnimationSolver>().FadeIn(0.5f, 0.4f, new Vector3(-700, -502, 0), new Vector3(-700, -482, 0), 0, 1);
                m_btnFormat.GetComponent<AnimationSolver>().FadeIn(0.5f, 0.4f, new Vector3(700, -502, 0), new Vector3(700, -482, 0), 0, 1);
                break;
            case Dojo_List.Dojo_Char:
                m_btnB.GetComponent<AnimationSolver>().FadeIn(0.5f, 0.4f, new Vector3(-700, -502, 0), new Vector3(-700, -482, 0), 0, 1);
                m_btnSelect.GetComponent<AnimationSolver>().FadeIn(0.5f, 0.4f, new Vector3(700, -502, 0), new Vector3(700, -482, 0), 0, 1);
                break;
            case Dojo_List.Dojo_Rule:
                m_btnB.GetComponent<AnimationSolver>().FadeIn(0.5f, 0.4f, new Vector3(-700, -502, 0), new Vector3(-700, -482, 0), 0, 1);
                m_btnStart.GetComponent<AnimationSolver>().FadeIn(0.5f, 0.4f, new Vector3(700, -502, 0), new Vector3(700, -482, 0), 0, 1);
                break;
        }
        //fadeBlack.GetComponent<AnimationSolver>().FadeIn(0, 0.5f, 1, 0); 2018.05.10
    }

    //FadeOut dojo
    void FadeOutAnim(Dojo_List curWndList, int nTaskID, int nNextWnd)
    {
        dispTitle_1.GetComponent<AnimationSolver>().FadeIn(0, 0.3f, new Vector3(0, 0, 0), new Vector3(0, 20, 0), 1, 0);
        float ffocusInfoRootAlpha = focusInfoRoot.GetComponent<UIWidget>().alpha;
        focusInfoRoot.GetComponent<AnimationSolver>().FadeIn(0, 0.3f, ffocusInfoRootAlpha, 0);
        switch (curWndList)
        {
            case Dojo_List.Dojo_Gameset:
                m_btnB.GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0);
                m_btnFormat.GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0);
                break;
            case Dojo_List.Dojo_Char:
                m_btnSelect.GetComponent<AnimationSolver>().FadeIn(0, 0.3f, 1, 0);
                m_btnB.GetComponent<AnimationSolver>().FadeIn(0, 0.3f, 1, 0);
                break;
            case Dojo_List.Dojo_Rule:
                m_btnB.GetComponent<AnimationSolver>().FadeIn(0, 0.3f, 1, 0);
                m_btnStart.GetComponent<AnimationSolver>().FadeIn(0, 0.3f, 1, 0);
                break;
        }
        //fadeBlack.GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 0, 1); 2018.05.10
        StartCoroutine(HidePanel(0.33f, nTaskID, nNextWnd));
        m_wndSelect = Dojo_List.Dojo_Gameset;
    }

    IEnumerator HidePanel(float delay, int nTaskID = -1, int nWnd = -1)
    {
        yield return new WaitForSeconds(delay);

        if (nTaskID >= 0 && nWnd >= 0)
        {
            if (ShogiWndMgr.Instance == null)
            {
                new ShogiWndMgr(); // Initialize if needed
            }
            ShogiWndMgr.Instance.SwitchWindow(nTaskID, nWnd);
            yield return new WaitForSeconds(0.2f);
        }

        DestroyBeforeAnimation();
        transform.GetComponent<UIPanel>().alpha = 0;
        gameObject.SetActive(false);
        GameRes.g_GameRes.EnableKey(true);
    }
    /*
    public IEnumerator MyDestroy_(float delay)
    {
        yield return new WaitForSeconds(delay);
        MyDestroy();
        //gameObject.GetComponent<UIPanel>().alpha = 1;
    }
    */
    public void MyDestroy(int nTaskID, int nNextWnd)
    {
        isEnableKey = false;
        switch (m_wndSelect)
        {
            case Dojo_List.Dojo_Gameset:
                dojoMenuTab.GetComponent<DojoMenuTab>().MyDestroy();
                break;
            case Dojo_List.Dojo_Char:
                dojoCharTab.GetComponent<DojoCharTab>().MyDestroy();
                break;
            case Dojo_List.Dojo_Rule:
                dojoRuleTab.GetComponent<DojoRuleTab>().MyDestroy();
                break;
        }

        FadeOutAnim(m_wndSelect, nTaskID, nNextWnd);
    }

    public void ChangeWnd(Dojo_List nNewWnd)
    {
        //		SetKeyLock();//lock key while play animation
        m_wndTemp = nNewWnd;
        ShowCmdButton(nNewWnd);
        ShowHideFocusTexture(nNewWnd);

        isEnableKey = false;
        dojoMenuTab.GetComponent<DojoMenuTab>().isEnableKey = false;
        dojoCharTab.GetComponent<DojoCharTab>().isEnableKey = false;
        dojoRuleTab.GetComponent<DojoRuleTab>().isEnableKey = false;

        switch (nNewWnd)
        {
            case Dojo_List.Dojo_Gameset:
                {
                    if (m_wndSelect == Dojo_List.Dojo_Char) // E2->E1
                    {
                        dojoCharTab.GetComponent<DojoCharTab>().MyDestroy();

                        // Show Title for E1
                        dispTitles[1].GetComponent<AnimationSolver>().FadeIn(0, 0.5f, 0, 1, Vector3.one * 0.9f, Vector3.one);
                        dispTitles[2].GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0, Vector3.one, Vector3.one * 0.9f);

                        dojoMenuTab.GetComponent<DojoMenuTab>().Initialize();
                        dojoMenuTab.GetComponent<DojoMenuTab>().OnShowWindow();
                        break;
                    }
                }
                break;
            case Dojo_List.Dojo_Char:
                {
                    if (m_wndSelect == Dojo_List.Dojo_Rule) // E3->E2
                    {
                        dojoRuleTab.GetComponent<DojoRuleTab>().MyDestroy();

                        //this->FadeOutAnim(0);
                        dojoCharTab.GetComponent<DojoCharTab>().Initialize();
                        dojoCharTab.GetComponent<DojoCharTab>().OnShowWindow();

                        dispTitles[2].GetComponent<AnimationSolver>().FadeIn(0, 0.5f, 0, 1, Vector3.one * 0.9f, Vector3.one);
                        dispTitles[3].GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0, Vector3.one, Vector3.one * 0.9f);
                        break;
                    }
                    else if (m_wndSelect == Dojo_List.Dojo_Gameset) // E1->E2
                    {
                        dojoMenuTab.GetComponent<DojoMenuTab>().MyDestroy();

                        //this->FadeOutAnim(2);
                        dojoCharTab.GetComponent<DojoCharTab>().Initialize();
                        dojoCharTab.GetComponent<DojoCharTab>().OnShowWindow();

                        dispTitles[2].GetComponent<AnimationSolver>().FadeIn(0, 0.5f, 0, 1, Vector3.one * 0.9f, Vector3.one);
                        dispTitles[1].GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0, Vector3.one, Vector3.one * 0.9f);
                        break;
                    }
                }
                break;

            case Dojo_List.Dojo_Rule:
                {
                    dojoRuleTab.GetComponent<DojoRuleTab>().Initialize1();
                    if (m_wndSelect == Dojo_List.Dojo_Char) // E2->E3
                    {
                        dojoCharTab.GetComponent<DojoCharTab>().MyDestroy();

                        // Show Title for E3
                        dojoRuleTab.GetComponent<DojoRuleTab>().OnShowWindow();

                        dispTitles[3].GetComponent<AnimationSolver>().FadeIn(0, 0.5f, 0, 1, Vector3.one * 0.9f, Vector3.one);
                        dispTitles[2].GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0, Vector3.one, Vector3.one * 0.9f);
                        //					dojoRuleTab.GetComponent<DojoRuleTab>().ShowArrowButton();
                        break;
                    }
                    dojoRuleTab.GetComponent<DojoRuleTab>().Initialize2();
                }
                break;


            default:
                //PRINT_EVENT("............ CDojoSettingWnd::ChangeWnd = default\n");
                //ASSERT(0);
                break;
        }

        m_wndSelect = nNewWnd;
        StartCoroutine(ChangeLockState());
    }

    public void ShowCmdButton(Dojo_List nextWnd)
    {
        //if (gameObject.activeSelf == false)
        //    return;
        switch (nextWnd)
        {
            case Dojo_List.Dojo_Gameset:
                ShowHideCmdButton(m_btnFormat, new Vector3(700, -502, 0), new Vector3(700, -482, 0), true);
                ShowHideCmdButton(m_btnStart, new Vector3(700, -482, 0), new Vector3(700, -482, 0), false);
                ShowHideCmdButton(m_btnB, new Vector3(-700, -502, 0), new Vector3(-700, -482, 0), true);
                ShowHideCmdButton(m_btnSelect, new Vector3(700, -502, 0), new Vector3(700, -482, 0), false);
                break;
            case Dojo_List.Dojo_Char:
                ShowHideCmdButton(m_btnFormat, new Vector3(700, -482, 0), new Vector3(700, -482, 0), false);
                ShowHideCmdButton(m_btnStart, new Vector3(700, -482, 0), new Vector3(700, -482, 0), false);
                ShowHideCmdButton(m_btnB, new Vector3(-700, -502, 0), new Vector3(-700, -482, 0), true);
                ShowHideCmdButton(m_btnSelect, new Vector3(700, -502, 0), new Vector3(700, -482, 0), true);
                break;
            case Dojo_List.Dojo_Rule:
                ShowHideCmdButton(m_btnFormat, new Vector3(700, -482, 0), new Vector3(700, -482, 0), false);
                ShowHideCmdButton(m_btnStart, new Vector3(700, -502, 0), new Vector3(700, -482, 0), true);
                ShowHideCmdButton(m_btnB, new Vector3(-700, -502, 0), new Vector3(-700, -482, 0), true);
                ShowHideCmdButton(m_btnSelect, new Vector3(700, -502, 0), new Vector3(700, -482, 0), false);
                break;
            default:
                break;
        }
    }

    //Show/Hide cmdButtons
    void ShowHideCmdButton(GameObject target, Vector3 startPos, Vector3 targetPos, bool shState)
    {
        if (shState == true && target.GetComponent<UITexture>().alpha == 1)
            return;
        if (shState == false && target.GetComponent<UITexture>().alpha == 0)
            return;

        if (shState == true)
        {
            target.GetComponent<AnimationSolver>().FadeIn(0.5f, 0.4f, startPos, targetPos, 0, 1);
        }
        else if (shState == false)
        {
            target.GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0);
        }
    }

    public void ShowHideFocusTexture(Dojo_List nextWnd)
    {
        switch (nextWnd)
        {
            case Dojo_List.Dojo_Gameset:
                if (focusInfoRoot.GetComponent<UIWidget>().alpha == 1)
                    break;
                focusInfoRoot.GetComponent<AnimationSolver>().FadeIn(0f, 0.33f, new Vector3(0, 0, 0), new Vector3(0, 0, 0), 0, 1);
                break;
            case Dojo_List.Dojo_Char:
                if (focusInfoRoot.GetComponent<UIWidget>().alpha == 0)
                    break;
                focusInfoRoot.GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0);
                break;
            case Dojo_List.Dojo_Rule:
                if (focusInfoRoot.GetComponent<UIWidget>().alpha == 1)
                    break;
                focusInfoRoot.GetComponent<AnimationSolver>().FadeIn(0f, 0.33f, new Vector3(0, 0, 0), new Vector3(0, 0, 0), 0, 1);
                break;
        }
    }

    public void SetFocusTexture_Mode(string focusTexName)
    {
        Texture focusTex;
        focusTex = Resources.Load("UI/E1/" + focusTexName) as Texture;
        focusInfoObj.GetComponent<AnimationSolver>().FadeIn(0, 5f / 60, new Vector3(0, -390, 0), new Vector3(16, -390, 0), 1, 0);
        StartCoroutine(ChangeFocusTexture(focusTex, 6f / 60));
        focusInfoObj.GetComponent<AnimationSolver>().FadeIn(6f / 60, 5f / 60, new Vector3(-16, -390, 0), new Vector3(0, -390, 0), 0, 1);
    }

    public void SetFocusTexture_Rule(string focusTexName)
    {
        Texture focusTex;
        focusTex = Resources.Load("UI/D1/" + focusTexName) as Texture;
        focusInfoObj.GetComponent<AnimationSolver>().FadeIn(0, 5f / 60, new Vector3(0, -390, 0), new Vector3(16, -390, 0), 1, 0);
        StartCoroutine(ChangeFocusTexture(focusTex, 6f / 60));
        focusInfoObj.GetComponent<AnimationSolver>().FadeIn(6f / 60, 5f / 60, new Vector3(-16, -390, 0), new Vector3(0, -390, 0), 0, 1);
    }

    IEnumerator ChangeFocusTexture(Texture tex, float t)
    {
        yield return new WaitForSeconds(t);
        focusInfoObj.GetComponent<UITexture>().mainTexture = tex;
    }
    /*
    bool IsLockedCharacter()
    {
        int nDojoLocked = Global.g_userInfo.GetDojoLocked();
        if (nDojoLocked < 2) nDojoLocked = 2;
        int nCurDojoChara = dojoCharTab.GetComponent<DojoCharTab>().m_nDojoCharSelect;
        if (nCurDojoChara >= nDojoLocked)
        {
            return true;
        }
        return false;
    }
    */
    public void OnCommand(string objName)
    {
        if (!isEnableKey)
            return;

        switch (objName)
        {
            case "btnB":
                SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CANCEL);
                if (m_wndSelect == Dojo_List.Dojo_Gameset)
                {//go to mainmenu
                    MyDestroy(1, (int)ShogiWndMgr.APP_WND_ID.APP_WND_MAINMENU);
                    // transform.parent.GetComponent<ShogiWndMgr>().SwitchWindow(1, (int)ShogiWndMgr.APP_WND_ID.APP_WND_MAINMENU);
                }
                else if (m_wndSelect == Dojo_List.Dojo_Char)
                {//go to mainmenu
                    ChangeWnd(Dojo_List.Dojo_Gameset);
                    // transform.parent.GetComponent<ShogiWndMgr>().SwitchWindow(1, (int)ShogiWndMgr.APP_WND_ID.APP_WND_MAINMENU);
                }
                else if (m_wndSelect == Dojo_List.Dojo_Rule)
                {//go to char
                    ChangeWnd(Dojo_List.Dojo_Char);
                }
                break;

            case "btnStart":
                // if (dojoCharTab.GetComponent<DojoCharTab>().CheckPauseData()) return;

                SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_SET);

                Global.g_userInfo.SetGameMode((Global.GAME_MODE)(Global.GAME_MODE.GAME_MODE_DOJO | Global.GAME_MODE.MODE_CPU_NEW));

                dojoRuleTab.GetComponent<DojoRuleTab>().SetparamsToRuleSetInfo();
                Global.g_playRule = DojoRuleTab.rule_dojo;
                Global.g_ruleSetInfo.ruleset_dojo = DojoRuleTab.rule_dojo;

                // 2018.05.05
                if (Global.g_userInfo.GetDojoLevel() == 0)
                {
                    switch (Global.g_userInfo.GetDojoChara())
                    {
                        case 0: Global.g_playRule.nCpuLevel = 0; break;
                        case 1: Global.g_playRule.nCpuLevel = 3; break;
                        case 2: Global.g_playRule.nCpuLevel = 4; break;
                        case 3: Global.g_playRule.nCpuLevel = 5; break;
                        case 4: Global.g_playRule.nCpuLevel = 6; break;
                        case 5: Global.g_playRule.nCpuLevel = 7; break;
                        case 6: Global.g_playRule.nCpuLevel = 8; break;
                        default: Debug.Assert(false); break;
                    }
                }
                else
                {
                    switch (Global.g_userInfo.GetDojoChara())
                    {
                        case 0: Global.g_playRule.nCpuLevel = 9; break;
                        case 1: Global.g_playRule.nCpuLevel = 10; break;
                        case 2: Global.g_playRule.nCpuLevel = 11; break;
                        case 3: Global.g_playRule.nCpuLevel = 12; break;
                        case 4: Global.g_playRule.nCpuLevel = 13; break;
                        case 5: Global.g_playRule.nCpuLevel = 14; break;
                        case 6: Global.g_playRule.nCpuLevel = 15; break;
                        case 7: Global.g_playRule.nCpuLevel = 16; break;
                        default: Debug.Assert(false); break;
                    }
                }

                dojoRuleTab.GetComponent<DojoRuleTab>().isEnableKey = false;
                ShogiSaveData.g_shogiSaveData.SaveSysData();

                OptionTab.ME.UpdateUIToSettingValue(true);
                PlayerInfoRootControl.ME.UpdateValueToSetting();

                gameObject.GetComponent<DojoSettingWnd>().MyDestroy(0, (int)ShogiWndMgr.APP_WND_ID.APP_WND_GAME);
                // ShogiWndMgr.Instance.SwitchWindow(0, (int)ShogiWndMgr.APP_WND_ID.APP_WND_GAME);

                break;

            case "btnFormat":
                if (m_wndSelect == Dojo_List.Dojo_Gameset)
                {
                    SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_SET);
                    dojoMenuTab.GetComponent<DojoMenuTab>().isEnableKey = false;
                    dojoMenuTab.GetComponent<DojoMenuTab>().LooseBtnFocus();
                    isEnableKey = false;
                    MessageControl.OnShowWindow(DojoMenuTab.IDS_ASK_FORMAT_DOJO, 0, 1001, this);
                }
                break;

            case "btnSelect":
                // if (dojoCharTab.GetComponent<DojoCharTab>().CheckPauseData()) return;

                SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_SET);

                dojoCharTab.GetComponent<DojoCharTab>().SetFocus();
                dojoCharTab.GetComponent<DojoCharTab>().ShowSelectedPlayerInfo();
                dojoCharTab.GetComponent<DojoCharTab>().ShowMyInfo();
                Global.g_userInfo.SetDojoChara(dojoCharTab.GetComponent<DojoCharTab>().m_nDojoCharSelect);
                ChangeWnd(Dojo_List.Dojo_Rule);
                break;
        }
    }

    public void EnableKey(bool enable)
    {
        isEnableKey = enable;
        switch (m_wndSelect)
        {
            case Dojo_List.Dojo_Gameset:
                dojoMenuTab.GetComponent<DojoMenuTab>().isEnableKey = enable;
                break;

            case Dojo_List.Dojo_Char:
                dojoCharTab.GetComponent<DojoCharTab>().isEnableKey = enable;
                break;

            case Dojo_List.Dojo_Rule:
                dojoRuleTab.GetComponent<DojoRuleTab>().isEnableKey = enable;
                break;
        }
    }

    public bool IsEnableKey()
    {
        return isEnableKey;
    }

    void Update()
    {
        if (MessageControl.ME.gameObject.GetComponent<UIPanel>().alpha == 1)
            return;

        if (isEnableKey == false)
            return;

        CheckKeyEvent();
    }

    public override void OnKeyHold(KEYS key, int nController)
    {
    }

    public override void OnKeyPress(KEYS key, int nController)
    {
        if (MessageControl.ME.gameObject.GetComponent<UIPanel>().alpha == 1)
            return;

        if (isEnableKey == false)
            return;

        switch (key)
        {
            case KEYS.B:
            case KEYS.ALT_B:
                {
                    m_btnB.GetComponent<AnimationSolver>().ClickCmdButton();
                    OnCommand("btnB");
                }
                break;

            case KEYS.A:
            case KEYS.ALT_A:
                {
                    if (m_wndSelect == Dojo_List.Dojo_Char)
                    {
                        m_btnSelect.GetComponent<AnimationSolver>().ClickCmdButton();
                        OnCommand("btnSelect");
                    }
                    if (m_wndSelect == Dojo_List.Dojo_Rule)
                    {
                        m_btnStart.GetComponent<AnimationSolver>().ClickCmdButton();
                        OnCommand("btnStart");
                    }
                }
                break;

            case KEYS.Y:
                {
                    if (m_wndSelect == Dojo_List.Dojo_Gameset)
                    {
                        m_btnFormat.GetComponent<AnimationSolver>().ClickCmdButton();
                        OnCommand("btnFormat");
                    }
                }
                break;
        }
    }

    public void PlayCursorAudio()
    {
        SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CURSOR);
    }
    public void OnClick_MessageControl(int panelID, int btnIndex)
    {
        switch (panelID)
        {
            case 1001:
                switch (btnIndex)
                {
                    case 0:
                        Global.g_userInfo.InitDojo();
                        Game.GameEngine.ErasePauseData(1);
                        Game.GameEngine.ErasePauseData(2);
                        ShogiSaveData.g_shogiSaveData.SaveSysData();

                        dojoMenuTab.GetComponent<DojoMenuTab>().isEnableKey = true;
                        dojoMenuTab.GetComponent<DojoMenuTab>().UpdateBtnFocus();
                        isEnableKey = true;
                        break;
                    case 1:
                        dojoMenuTab.GetComponent<DojoMenuTab>().isEnableKey = true;
                        dojoMenuTab.GetComponent<DojoMenuTab>().UpdateBtnFocus();
                        isEnableKey = true;
                        break;
                }
                break;
        }
    }
}
