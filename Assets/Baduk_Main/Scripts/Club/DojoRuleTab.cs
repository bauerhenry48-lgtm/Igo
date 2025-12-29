using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DojoRuleTab : KeyEventHandler
{
    public static DojoRuleTab Instance;

    public bool isEnableKey = false;

    public GameObject[] pageRootObj;
    public GameObject[] itemObj;
    public GameObject[] pageIndexerObj;
    public GameObject leftArrow;
    public GameObject rightArrow;

    string[] focusText1 = new string[]{
        "D4_FocusElementText_01_01", "D4_FocusElementText_02_01","D4_FocusElementText_03_01","D4_FocusElementText_04_01","D4_FocusElementText_05_01",
        "D4_FocusElementText_06_01", "D4_FocusElementText_07_01","D4_FocusElementText_08_01","D4_FocusElementText_09_01","D4_FocusElementText_10_01"};

    string[] focusText2 = new string[]{
        "D4_FocusElementText_01_01", "D4_FocusElementText_02_02","D4_FocusElementText_03_01","D4_FocusElementText_04_02","D4_FocusElementText_05_02",
        "D4_FocusElementText_06_02", "D4_FocusElementText_07_02","D4_FocusElementText_08_02","D4_FocusElementText_09_02","D4_FocusElementText_10_01"};


    [HideInInspector] public int nCpuLevel = 0;
    [HideInInspector] public int nFirstPlayer = 2;
    [HideInInspector] public int nTeaihatsu = 0;
    [HideInInspector] public int n1PHaveTime = 0;
    [HideInInspector] public int n1PBoyomi = 0;
    [HideInInspector] public int n1PTimeCount = 0;
    [HideInInspector] public int n2PHaveTime = 17;
    [HideInInspector] public int n2PBoyomi = 7;
    [HideInInspector] public int n2PTimeCount = 11;

    int tmpParam1 = 0;
    int tmpParam2 = 2;
    int tmpParam3 = 0;
    int tmpParam4 = 0;
    int tmpParam5 = 3;
    int tmpParam6 = 10;
    int tmpParam7 = 0;
    int tmpParam8 = 3;
    int tmpParam9 = 10;

    int curSelectedItemIdx = 2;//첫번째 페지에 2번째 아이템부터 현시가 되므로
    public int curActivePageNum = 0;
    //
    //	public int currentPageNum = 1;
    //	public int currentSelectedItemIdx = 1;
    //	public int[] selectedIndivItemParamsIndex = new int[9];
    //	public bool[] indivItemActiveStatus = new bool[9];
    //	public int[] defaultIndivItemParamsIndex = new int[9]{-1, 2, 0, 0, 0, 0, 17, 7, 11};
    //	public bool[] defaultIndivItemActiveStatus = new bool[]{false, true, false, true, false, false, true, false, false};
    public static Global.StRuleSetInfo rule_dojo;

    private void Awake()
    {
        Instance = this;
        if (transform.GetComponent<AnimationSolver>() == null)
            gameObject.AddComponent<AnimationSolver>();
    }

    void Start()
    {
        if (transform.GetComponent<AnimationSolver>() == null)
            gameObject.AddComponent<AnimationSolver>();
    }

    void Init()
    {
        curActivePageNum = 0;
        curSelectedItemIdx = 1;//첫번째 페지에 2번째 아이템부터 현시가 되므로
        SetParamTex1();
        SetParamTex2();
        SetParamTex3();
        SetParamTex4();
        SetParamTex5();
        SetParamTex6();
        SetParamTex7();
        SetParamTex8();
        SetParamTex9();
        ChangePageIndexAnimation();
        ChangePage();
        transform.localScale = Vector3.one * 0.875f;
        transform.GetComponent<UIWidget>().alpha = 0;
        ChangeFoucsTexture(curSelectedItemIdx - 1);
    }


    public void GetparamsFromRuleSetInfo()
    {
        rule_dojo = Global.g_ruleSetInfo.ruleset_dojo;
        nCpuLevel = rule_dojo.nCpuLevel;
        nFirstPlayer = rule_dojo.nFirstPlayer;
        nTeaihatsu = rule_dojo.nTeaihatsu;
        n1PHaveTime = rule_dojo.n1PHaveTime;
        n1PBoyomi = rule_dojo.n1PBoyomi;
        n1PTimeCount = rule_dojo.n1PTimeCount;
        n2PHaveTime = rule_dojo.n2PHaveTime;
        n2PBoyomi = rule_dojo.n2PBoyomi;
        n2PTimeCount = rule_dojo.n2PTimeCount;
    }

    public void SetparamsToRuleSetInfo()
    {
        rule_dojo = Global.g_ruleSetInfo.ruleset_dojo;
        //rule_dojo.nCpuLevel = nCpuLevel;
        rule_dojo.nFirstPlayer = nFirstPlayer;
        rule_dojo.nTeaihatsu = nTeaihatsu;
        rule_dojo.n1PHaveTime = n1PHaveTime;
        rule_dojo.n1PBoyomi = n1PBoyomi;
        rule_dojo.n1PTimeCount = n1PTimeCount;
        rule_dojo.n2PHaveTime = n2PHaveTime;
        rule_dojo.n2PBoyomi = n2PBoyomi;
        rule_dojo.n2PTimeCount = n2PTimeCount;
    }

    #region Control All pages

    //3번 item이 手合割가 平手이면 9가지 항목들의 이름을  setParamTitle1[1]로 아니면 2로 변환한다.
    public void SetParamTitle(int kind)
    {
        if (kind == 1)
        {
            for (int i = 0; i < 9; i++)
            {
                itemObj[i].transform.Find("SetParamSet_1").GetComponent<UITexture>().mainTexture = Resources.Load("UI/D1/" + RuleConfig.ruleSetTitle_1[i]) as Texture;
            }
        }
        else if (kind == 2)
        {
            for (int i = 0; i < 9; i++)
            {
                itemObj[i].transform.Find("SetParamSet_1").GetComponent<UITexture>().mainTexture = Resources.Load("UI/D1/" + RuleConfig.ruleSetTitle_2[i]) as Texture;
            }
        }
    }

    //3번째 항목을 활성화 시킨다.
    public void Active3(bool flag)
    {
        //		if (flag) {
        //			Debug.Log ("Active");
        //		} else {
        //			Debug.Log ("Deactive");
        //		}
        itemObj[2].GetComponent<IndivSetItemAction>().HighLight(flag);
    }

    //5,6번째 항목을 활성화 시킨다.
    public void Active56(bool flag)
    {
        itemObj[4].GetComponent<IndivSetItemAction>().HighLight(flag);
        itemObj[5].GetComponent<IndivSetItemAction>().HighLight(flag);
    }

    //8,9번째 항목을 활성화 시킨다.
    public void Active89(bool flag)
    {
        itemObj[7].GetComponent<IndivSetItemAction>().HighLight(flag);
        itemObj[8].GetComponent<IndivSetItemAction>().HighLight(flag);
    }

    //첫번째 아이템에 관하여 왼쪽 혹은 오른쪽 단추를 눌렀을때
    public void OnChange1(int direction)
    {
        if (direction == 0)
        { // left
            nCpuLevel--;
            if (nCpuLevel < 0)
                nCpuLevel = 17;
        }
        else if (direction == 1)
        { // right
            nCpuLevel++;
            if (nCpuLevel > 17)
                nCpuLevel = 0;
        }
        tmpParam1 = nCpuLevel;
        SetParamTex1();
    }

    void SetParamTex1()
    {
        SetTexture(1, nCpuLevel);
    }

    //두번째 아이템에 관하여 왼쪽 혹은 오른쪽 단추를 눌렀을때
    bool state2 = true;
    public void OnChange2(int direction)
    {
        if (direction == 0)
        { // left
            nFirstPlayer--;
            if (nFirstPlayer < 0)
                nFirstPlayer = 2;

            if (nTeaihatsu != 0 && nFirstPlayer == 2)
                nFirstPlayer = 1;
        }
        else if (direction == 1)
        { // right
            nFirstPlayer++;
            if (nFirstPlayer > 2)
                nFirstPlayer = 0;

            if (nTeaihatsu != 0 && nFirstPlayer == 2)
                nFirstPlayer = 0;
        }
        tmpParam2 = nFirstPlayer;
        SetParamTex2();
    }

    void SetParamTex2()
    {
        if (nFirstPlayer == 2)
        {
            Active3(false);
        }
        else
        {
            Active3(true);
        }
        SetTexture(2, nFirstPlayer);
    }

    //세번째 아이템에 관하여 왼쪽 혹은 오른쪽 단추를 눌렀을때
    public void OnChange3(int direction)
    {
        if (direction == 0)
        { // left
            nTeaihatsu--;
            if (nTeaihatsu < 0)
                nTeaihatsu = 7;
        }
        else if (direction == 1)
        { // right
            nTeaihatsu++;
            if (nTeaihatsu > 7)
                nTeaihatsu = 0;
        }
        tmpParam3 = nTeaihatsu;
        SetParamTex3();
    }

    void SetParamTex3()
    {
        if (nTeaihatsu == 0)
        {
            SetParamTitle(1);
            if (n2PHaveTime == 17)
            {
                SetTexture(7, 17);
                SetTexture(8, 7);
                n2PBoyomi = 7;
                SetTexture(9, 11);
                n2PTimeCount = 11;
            }
        }
        else
        {
            SetParamTitle(2);
            if (n2PHaveTime == 17)
            {
                SetTexture(7, 18);
                SetTexture(8, 8);
                n2PBoyomi = 7;
                SetTexture(9, 12);
                n2PTimeCount = 11;
            }
        }

        if (nFirstPlayer == 2)//furicoma
            Active3(false);
        else
            Active3(true);

        SetTexture(3, nTeaihatsu);
    }

    //네번째 아이템에 관하여 왼쪽 혹은 오른쪽 단추를 눌렀을때
    bool state4 = true;
    public void OnChange4(int direction)
    {
        if (direction == 0)
        { // left
            n1PHaveTime--;
            if (n1PHaveTime < 0)
                n1PHaveTime = 16;
        }
        else if (direction == 1)
        { // right
            n1PHaveTime++;
            if (n1PHaveTime > 16)
                n1PHaveTime = 0;
        }

        SetParamTex4();
    }

    void SetParamTex4()
    {
        if (n1PHaveTime == 0)
        {   //같이 변하기
            state4 = true;
            Active56(false);
            SetTexture(4, 0);
            SetTexture(5, 0);
            if (n1PBoyomi != 0)
                tmpParam5 = n1PBoyomi;
            n1PBoyomi = 0;
            SetTexture(6, 0);
            if (n1PTimeCount != 0)
                tmpParam6 = n1PTimeCount;
            n1PTimeCount = 0;
        }
        else if ((n1PHaveTime == 1 || n1PHaveTime == 16) && state4 == true)
        {
            state4 = false;
            Active56(true);
            SetTexture(4, n1PHaveTime);
            SetTexture(5, tmpParam5);
            n1PBoyomi = tmpParam5;
            SetTexture(6, tmpParam6);
            n1PTimeCount = tmpParam6;
        }
        else
        {
            state4 = false;
            Active56(true);
            SetTexture(4, n1PHaveTime);
            SetTexture(5, n1PBoyomi);
            SetTexture(6, n1PTimeCount);
        }
    }

    //다섯번째 아이템에 관하여 왼쪽 혹은 오른쪽 단추를 눌렀을때
    public void OnChange5(int direction)
    {
        if (direction == 0)
        { // left
            n1PBoyomi--;
            if (n1PBoyomi < 1)
                n1PBoyomi = 6;
        }
        else if (direction == 1)
        { // right
            n1PBoyomi++;
            if (n1PBoyomi > 6)
                n1PBoyomi = 1;
        }
        tmpParam5 = n1PBoyomi;
        SetParamTex5();
    }

    void SetParamTex5()
    {
        SetTexture(5, n1PBoyomi);
    }

    //여섯번째 아이템에 관하여 왼쪽 혹은 오른쪽 단추를 눌렀을때
    public void OnChange6(int direction)
    {
        if (direction == 0)
        { // left
            n1PTimeCount--;
            if (n1PTimeCount < 0)
                n1PTimeCount = 10;
        }
        else if (direction == 1)
        { // right
            n1PTimeCount++;
            if (n1PTimeCount > 10)
                n1PTimeCount = 0;
        }
        tmpParam6 = n1PTimeCount;
        SetParamTex6();
    }

    void SetParamTex6()
    {
        SetTexture(6, n1PTimeCount);
    }

    //일곱번째 아이템에 관하여 왼쪽 혹은 오른쪽 단추를 눌렀을때
    bool state7 = true;
    public void OnChange7(int direction)
    {
        if (direction == 0)
        { // left
            n2PHaveTime--;
            if (n2PHaveTime < 0)
                n2PHaveTime = 17;
        }
        else if (direction == 1)
        { // right
            n2PHaveTime++;
            if (n2PHaveTime > 17)
                n2PHaveTime = 0;
        }

        SetParamTex7();
    }

    void SetParamTex7()
    {
        if (n2PHaveTime == 0)
        {   //같이 변하기
            state7 = true;
            Active89(false);
            SetTexture(7, 0);
            SetTexture(8, 0);
            if (n2PBoyomi != 7)
            {
                if (n2PBoyomi == 0)
                    tmpParam8 = 3;
                else
                    tmpParam8 = n2PBoyomi;
            }
            n2PBoyomi = 0;
            SetTexture(9, 0);
            if (n2PTimeCount != 11)
            {
                if (n2PTimeCount == 0)
                    tmpParam9 = 10;
                else
                    tmpParam9 = n2PTimeCount;
            }
            n2PTimeCount = 0;
        }
        else if (n2PHaveTime == 17)
        {
            state7 = true;
            Active89(false);

            if (nTeaihatsu == 0)
            {
                SetTexture(7, 17);
                SetTexture(8, 7);
                if (n2PBoyomi != 7) // LUS 20210103 No.751 // if (n2PBoyomi != 0)
                {
                    n2PBoyomi = 7;
                }
                SetTexture(9, 11);
                if (n2PTimeCount != 11) // LUS 20210103 No.751 // if (n2PTimeCount != 0)
                {
                    n2PTimeCount = 11;
                }
            }
            else
            {
                SetTexture(7, 18);
                SetTexture(8, 8);
                if (n2PBoyomi != 7) // LUS 20210103 No.751 // if (n2PBoyomi != 0)
                    n2PBoyomi = 7;
                SetTexture(9, 12);
                if (n2PTimeCount != 11) // LUS 20210103 No.751 // if (n2PTimeCount != 0)
                    n2PTimeCount = 11;
            }
        }
        else if ((n2PHaveTime == 1 || n2PHaveTime == 16) && state7 == true)
        {
            state7 = false;
            Active89(true);
            SetTexture(7, n2PHaveTime);
            SetTexture(8, tmpParam8);
            n2PBoyomi = tmpParam8;
            SetTexture(9, tmpParam9);
            n2PTimeCount = tmpParam9;
        }
        else
        {
            state7 = false;
            Active89(true);
            SetTexture(7, n2PHaveTime);
            SetTexture(8, n2PBoyomi);
            SetTexture(9, n2PTimeCount);
        }
    }

    //여덟번째 아이템에 관하여 왼쪽 혹은 오른쪽 단추를 눌렀을때
    public void OnChange8(int direction)
    {
        if (direction == 0)
        { // left
            n2PBoyomi--;
            if (n2PBoyomi < 1)
                n2PBoyomi = 6;
        }
        else if (direction == 1)
        { // right
            n2PBoyomi++;
            if (n2PBoyomi > 6)
                n2PBoyomi = 1;
        }
        tmpParam8 = n2PBoyomi;
        SetParamTex8();
    }

    void SetParamTex8()
    {
        SetTexture(8, n2PBoyomi);
    }

    //아홉번째 아이템에 관하여 왼쪽 혹은 오른쪽 단추를 눌렀을때
    public void OnChange9(int direction)
    {
        if (direction == 0)
        { // left
            n2PTimeCount--;
            if (n2PTimeCount < 0)
                n2PTimeCount = 10;
        }
        else if (direction == 1)
        { // right
            n2PTimeCount++;
            if (n2PTimeCount > 10)
                n2PTimeCount = 0;
        }
        tmpParam9 = n2PTimeCount;
        SetParamTex9();
    }

    void SetParamTex9()
    {
        SetTexture(9, n2PTimeCount);
    }

    //해당 선택된 항목의 parameter값을 바꾸어 현시
    Texture tex;
    public void SetTexture(int parentIdx, int childIdx)
    {
        int div = (parentIdx - 1) / 3;
        switch (parentIdx)
        {
            case 1:
                tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_1[childIdx]) as Texture;
                break;
            case 2:
                tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_2[childIdx]) as Texture;
                break;
            case 3:
                tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_3[childIdx]) as Texture;
                break;
            case 4:
                tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_4[childIdx]) as Texture;
                break;
            case 5:
                tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_5[childIdx]) as Texture;
                break;
            case 6:
                tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_6[childIdx]) as Texture;
                break;
            case 7:
                if (childIdx > 16)
                    tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_7[childIdx - 17]) as Texture;
                else
                    tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_4[childIdx]) as Texture;
                break;
            case 8:
                if (childIdx > 6)
                    tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_7[childIdx - 7]) as Texture;
                else
                    tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_5[childIdx]) as Texture;
                break;
            case 9:
                if (childIdx > 10)
                    tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_7[childIdx - 11]) as Texture;
                else
                    tex = Resources.Load("UI/D1/" + RuleConfig.ruleSetContent_6[childIdx]) as Texture;
                break;
        }
        itemObj[parentIdx - 1].transform.Find("SetParamParam_1").GetComponent<UITexture>().mainTexture = tex;
    }

    //큰 방향건을 눌렀을때
    public void OnClickedBigArrow(int direction)
    {
        if (direction == 0)
        { //left
            curActivePageNum--;
            if (curActivePageNum < 0)
                curActivePageNum = 2;
        }
        else
        {           //right
            curActivePageNum++;
            if (curActivePageNum > 2)
                curActivePageNum = 0;
        }

        ChangePageIndexAnimation();
        ChangePage();
    }

    //페지번호를 클릭했을때
    public void OnClickPageIndex(int idx)
    {
        curActivePageNum = idx;

        ChangePageIndexAnimation();
        ChangePage();
    }

    //페지번호 변환 애니메이션
    void ChangePageIndexAnimation()
    {
        for (int i = 0; i < 3; i++)
        {
            if (i == curActivePageNum)
            {
                pageIndexerObj[i].GetComponent<PageIndexerController>().Selected();
            }
            else
            {
                pageIndexerObj[i].GetComponent<PageIndexerController>().Deselected();
            }
        }
    }

    //페지 절환
    void ChangePage()
    {
        for (int i = 0; i < 3; i++)
        {
            if (i == curActivePageNum)
            {
                pageRootObj[i].GetComponent<SetParamRootAction>().ActiveRoot(1);

                if (curActivePageNum == 0)
                    curSelectedItemIdx = curActivePageNum * 3 + 2;
                else
                    curSelectedItemIdx = curActivePageNum * 3 + 1;

                if (nTeaihatsu == 0 && n2PHaveTime == 17)
                {
                    SetTexture(7, 17);
                    SetTexture(8, 7);
                    n2PBoyomi = 7;
                    SetTexture(9, 11);
                    n2PTimeCount = 11;
                }
                else if (n2PHaveTime == 17)
                {
                    SetTexture(7, 18);
                    SetTexture(8, 8);
                    n2PBoyomi = 7;
                    SetTexture(9, 12);
                    n2PTimeCount = 11;
                }
            }
            else
            {
                pageRootObj[i].GetComponent<SetParamRootAction>().ActiveRoot(0);
            }
        }
    }
    //
    //	//9개의 아이템중 하나를 선택했을때 focusTexture의 변환
    public void ChangeFoucsTexture(int focusIndex)
    {
        if (nTeaihatsu == 0)
            transform.parent.GetComponent<DojoSettingWnd>().SetFocusTexture_Rule(focusText1[focusIndex]);
        else
            transform.parent.GetComponent<DojoSettingWnd>().SetFocusTexture_Rule(focusText1[focusIndex]);
    }

    public void SetCurrentSelectedItemIdx(int idx)
    {
        curSelectedItemIdx = idx;
    }

    #endregion

    public void OnInitWindow()
    {
        GetparamsFromRuleSetInfo();
        Init();
    }

    public void Initialize1()
    {
    }

    public void Initialize2()
    {
    }

    public void OnShowWindow()
    {
        //m_pParentWnd->FadeInAnim(1);
        FadeInAnim();
        Initialize2();
        StartCoroutine(ChangeLockState());
        Global.g_ruleSetInfo = Game.GameEngine.m_sysData.m_InfoRule;
        GetparamsFromRuleSetInfo();
        Init();
    }

    IEnumerator ChangeLockState()
    {
        yield return new WaitForSeconds(1.0f);
        isEnableKey = true;
    }


    void FadeInAnim()
    {
        transform.GetComponent<AnimationSolver>().FadeIn(0.5f, 0.5f, 0, 1, Vector3.one * 0.875f, Vector3.one);
    }

    void FadeOutAnim()
    {
        if (!gameObject.activeSelf)
            return;
        transform.GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0, Vector3.one, Vector3.one * 0.9f);
    }

    public void MyDestroy()
    {
        isEnableKey = false;
        FadeOutAnim();
        HidePanel(0.33f);
    }

    IEnumerator HidePanel(float delay)
    {
        yield return new WaitForSeconds(delay);
        transform.GetComponent<UIWidget>().alpha = 0;
        transform.GetChild(0).GetComponent<UIWidget>().alpha = 0;
    }


    void OnCommand(int nCommand)
    {
        //		switch (nCommand)
        //		{
        //		case IDC_DBTN_KEY_L:
        //			{
        //				int nOldTab = g_RuleSetInfo.GetTabIndex();
        //				if (!g_RuleSetInfo.PrevTab())
        //					return;
        //				int nNewTab = g_RuleSetInfo.GetTabIndex();
        //
        //				AfxGetSnd()->PlaySE(WSD_SE_SYOGI_CURSOR);
        //
        //				TabChangeAnim(nOldTab, nNewTab);
        //				UpdateTab();
        //				break;
        //			}
        //		case IDC_DBTN_KEY_R:
        //			{
        //				int nOldTab = g_RuleSetInfo.GetTabIndex();
        //				if (!g_RuleSetInfo.NextTab())
        //					return;
        //				int nNewTab = g_RuleSetInfo.GetTabIndex();
        //
        //				AfxGetSnd()->PlaySE(WSD_SE_SYOGI_CURSOR);
        //
        //				TabChangeAnim(nOldTab, nNewTab);
        //				UpdateTab();
        //				break;
        //			}
        //		}
    }

    void Update()
    {
        if (isEnableKey == false)
            return;

        CheckKeyEvent();
    }

    public override void OnKeyHold(KEYS key, int nController)
    {
    }

    public override void OnKeyPress(KEYS key, int nController)
    {
        switch (key)
        {
            case KEYS.LEFT:
            case KEYS.ALT_LEFT:
                {
                    SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CURSOR);
                    PressedLRButton(true);
                }
                break;

            case KEYS.RIGHT:
            case KEYS.ALT_RIGHT:
                {
                    SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CURSOR);
                    PressedLRButton(false);
                }
                break;

            case KEYS.UP:
            case KEYS.ALT_UP:
                {
                    SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CURSOR);
                    curSelectedItemIdx--;
                    if (curActivePageNum == 0)
                    {//첫페지에는 아이템이 1번과 2번이 있으므로
                        if (curSelectedItemIdx <= 1)
                            curSelectedItemIdx = 3;
                    }
                    else
                    {
                        if (curSelectedItemIdx <= curActivePageNum * 3)
                            curSelectedItemIdx += 3;
                    }
                    GameObject obj = transform.Find("Root" + curActivePageNum.ToString() + "/" + "SetParam_" + curSelectedItemIdx.ToString()).gameObject;
                    transform.Find("Root" + curActivePageNum.ToString()).GetComponent<SetParamRootAction>().SelectSetParm(obj);
                }
                break;

            case KEYS.DOWN:
            case KEYS.ALT_DOWN:
                {
                    SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CURSOR);
                    curSelectedItemIdx++;

                    if (curActivePageNum == 0)
                    {//첫페지에는 아이템이 1번과 2번이 있으므로
                        if (curSelectedItemIdx > 3)
                            curSelectedItemIdx = 2;
                    }
                    else
                    {
                        if (curSelectedItemIdx > (curActivePageNum + 1) * 3)
                            curSelectedItemIdx -= 3;
                    }
                    GameObject obj = transform.Find("Root" + curActivePageNum.ToString() + "/" + "SetParam_" + curSelectedItemIdx.ToString()).gameObject;
                    transform.Find("Root" + curActivePageNum.ToString()).GetComponent<SetParamRootAction>().SelectSetParm(obj);
                }
                break;

            case KEYS.R:
                {
                    transform.Find("PageArrowR").GetComponent<BigArrowButton>().PressedArrowRight();
                }
                break;

            case KEYS.L:
                {
                    transform.Find("PageArrowL").GetComponent<BigArrowButton>().PressedArrowLeft();
                }
                break;
        }
    }

    void PressedLRButton(bool isLeft)
    {
        int direct;
        if (isLeft == true)
            direct = 0;
        else
            direct = 1;

        if (itemObj[curSelectedItemIdx - 1].transform.GetComponent<IndivSetItemAction>().ishighLight == false)
            return;

        switch (curSelectedItemIdx)
        {
            case 1:
                OnChange1(direct);
                break;
            case 2:
                OnChange2(direct);
                break;
            case 3:
                OnChange3(direct);
                break;
            case 4:
                OnChange4(direct);
                break;
            case 5:
                OnChange5(direct);
                break;
            case 6:
                OnChange6(direct);
                break;
            case 7:
                OnChange7(direct);
                break;
            case 8:
                OnChange8(direct);
                break;
            case 9:
                OnChange9(direct);
                break;
        }
    }
}
