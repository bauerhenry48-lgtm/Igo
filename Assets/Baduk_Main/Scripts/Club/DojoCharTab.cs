using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DojoCharTab : KeyEventHandler
{
    public static DojoCharTab Instance;
    public bool isEnableKey = false;
    public static int selectedMenuBtnNum = 0;
    public int m_nDojoCharSelect = 0;

    public enum DojoChar_BTN_LIST
    {
        IDC_BTN_CHAR_1,
        IDC_BTN_CHAR_2,
        IDC_BTN_CHAR_3,
        IDC_BTN_CHAR_4,
        IDC_BTN_CHAR_5,
        IDC_BTN_CHAR_6,
        IDC_BTN_CHAR_7,
        IDC_BTN_CHAR_8,
    };

    public GameObject[] m_aBtnMenu_Easy = new GameObject[8];//마지막오브젝트는 focus애니를 위한 오브젝트이다.
    public GameObject[] m_aBtnMenu_Normal = new GameObject[9];//마지막오브젝트는 focus애니를 위한 오브젝트이다.
    public GameObject chracterObj;
    public GameObject ChtPrm;
    public GameObject E2_chSn;
    public GameObject easyRoot;
    public GameObject normalRoot;

    GameObject m_pBtnMenu;
    int m_nSelCount;

    public static string[] g_ChSn = new string[] { "E2_chSn01_b", "E2_chSn02_b", "E2_chSn03_b", "E2_chSn04_b", "E2_chSn05_b", "E2_chSn06_b", "E2_chSn07_b", "E2_chSn08_b", "E2_chSn09_b" };

    public static string[] g_Msch = new string[] { "E2_Msch_01", "E2_Msch_02", "E2_Msch_03", "E2_Msch_04", "E2_Msch_05", "E2_Msch_06", "E2_Msch_07", "E2_Msch_08", "E2_Msch_09" };
    public static string[,] g_Senpou = new string[4, 8]{
        { "横歩取り", "美濃囲い", "矢倉", "三間飛車",  "相掛かり",   "向かい飛車", "四間飛車", "" },
        { "角換わり", "三間飛車", "",     "",         "",           "",          "" ,        ""  },

        { "美濃囲い",          "矢倉",    "三間飛車",    "相掛かり",   "向かい飛車",   "四間飛車",     "居飛車", "全戦法" },
        { "ゴキゲン中飛車",    "居飛車",   "カニカニ銀",  "居飛車",     "中飛車",      "藤井システム",  "",       "" }
    };

    private void Awake()
    {
        Instance = this;
        if (transform.GetComponent<AnimationSolver>() == null)
            gameObject.AddComponent<AnimationSolver>();
    }

    // Use this for initialization
    void Start()
    {
        if (transform.GetComponent<AnimationSolver>() == null)
            gameObject.AddComponent<AnimationSolver>();
        if (ChtPrm.GetComponent<AnimationSolver>() == null)
            ChtPrm.AddComponent<AnimationSolver>();
        if (E2_chSn.GetComponent<AnimationSolver>() == null)
            E2_chSn.AddComponent<AnimationSolver>();
        if (m_aBtnMenu_Easy[7].GetComponent<AnimationSolver>() == null)
        {
            m_aBtnMenu_Easy[7].AddComponent<AnimationSolver>();
            m_aBtnMenu_Easy[7].GetComponent<AnimationSolver>().SetFocus1();
        }
        if (m_aBtnMenu_Normal[8].GetComponent<AnimationSolver>() == null)
        {
            m_aBtnMenu_Normal[8].AddComponent<AnimationSolver>();
            m_aBtnMenu_Normal[8].GetComponent<AnimationSolver>().SetFocus1();
        }
    }

    public void OnInitWindow()
    {
        //		CreateButton();
        transform.GetComponent<UIWidget>().alpha = 0;
    }

    public void Initialize()
    {
        if (Global.IsContinueGame())
        {
            m_nDojoCharSelect = 0;
        }

        if (selectedMenuBtnNum == 0)
        { //easy mode
            easyRoot.GetComponent<UIWidget>().alpha = 1;
            normalRoot.GetComponent<UIWidget>().alpha = 0;
        }
        else
        {// normal mode
            easyRoot.GetComponent<UIWidget>().alpha = 0;
            normalRoot.GetComponent<UIWidget>().alpha = 1;
        }

        normalRoot.GetComponent<UIWidget>().alpha = 1;
        SetFocus();
        ShowSelectedPlayerInfo();
        ShowMyInfo();

        transform.GetComponent<UIWidget>().alpha = 0;
        
        //< LUS 20210103 No.754
        transform.GetComponent<AnimationSolver>().SetInit(0, Vector3.one);
        ChtPrm.GetComponent<AnimationSolver>().SetInit(1, Vector3.one * 0.8f);
        E2_chSn.GetComponent<AnimationSolver>().SetInit(1, Vector3.one * 0.8f);
        //>
    }

    public void SetFocus()
    {
        if (selectedMenuBtnNum == 0)
        {
            if (m_nDojoCharSelect > 6)
                m_nDojoCharSelect = 6;
            m_aBtnMenu_Easy[7].transform.position = m_aBtnMenu_Easy[m_nDojoCharSelect].transform.position;
        }
        else
        {
            m_aBtnMenu_Normal[8].transform.position = m_aBtnMenu_Normal[m_nDojoCharSelect].transform.position;
        }
    }

    public void ShowSelectedPlayerInfo()
    {
        //easy mode
        if (selectedMenuBtnNum == 0)
        {
            if (m_nDojoCharSelect > 6)
                m_nDojoCharSelect = 6;
            chracterObj.GetComponent<UITexture>().mainTexture = Resources.Load("UI/E1/" + g_ChSn[m_nDojoCharSelect]) as Texture;

            ChtPrm.transform.Find("ChtPrm_1/Ch_Name").GetComponent<UITexture>().mainTexture = Resources.Load("UI/E1/" + g_Msch[m_nDojoCharSelect]) as Texture;
            for (int i = 1; i < 8; i++)
            {
                if (i <= m_nDojoCharSelect)
                    ChtPrm.transform.Find("ChtPrm_1/ChtPrmStar_" + i.ToString()).GetComponent<UITexture>().enabled = true;
                else
                    ChtPrm.transform.Find("ChtPrm_1/ChtPrmStar_" + i.ToString()).GetComponent<UITexture>().enabled = false;
            }
            ChtPrm.transform.Find("ChtPrm_1/ChtPrmSt_text_1").GetComponent<UILabel>().text = g_Senpou[0, m_nDojoCharSelect];
            ChtPrm.transform.Find("ChtPrm_1/ChtPrmSt_text_2").GetComponent<UILabel>().text = g_Senpou[1, m_nDojoCharSelect];
        }
        else
        {
            //normal mode
            chracterObj.GetComponent<UITexture>().mainTexture = Resources.Load("UI/E1/" + g_ChSn[m_nDojoCharSelect + 1]) as Texture;

            ChtPrm.transform.Find("ChtPrm_1/Ch_Name").GetComponent<UITexture>().mainTexture = Resources.Load("UI/E1/" + g_Msch[m_nDojoCharSelect + 1]) as Texture;
            for (int i = 1; i < 8; i++)
            {
                if (i <= (m_nDojoCharSelect))
                    ChtPrm.transform.Find("ChtPrm_1/ChtPrmStar_" + i.ToString()).GetComponent<UITexture>().enabled = true;
                else
                    ChtPrm.transform.Find("ChtPrm_1/ChtPrmStar_" + i.ToString()).GetComponent<UITexture>().enabled = false;
            }
            ChtPrm.transform.Find("ChtPrm_1/ChtPrmSt_text_1").GetComponent<UILabel>().text = g_Senpou[2, m_nDojoCharSelect];
            ChtPrm.transform.Find("ChtPrm_1/ChtPrmSt_text_2").GetComponent<UILabel>().text = g_Senpou[3, m_nDojoCharSelect];
        }
    }

    public void ShowMyInfo()
    {
        // hint
        int nWT = Global.g_userInfo.GetDojoWinType(m_nDojoCharSelect);
        if ((nWT & 2) != 0)
        {
            ChtPrm.transform.Find("ChtPrm_2/ChtStp_hint_on").GetComponent<UITexture>().enabled = true;
            ChtPrm.transform.Find("ChtPrm_2/ChtStp_hint_off").GetComponent<UITexture>().enabled = false;
        }
        else
        {
            ChtPrm.transform.Find("ChtPrm_2/ChtStp_hint_on").GetComponent<UITexture>().enabled = false;
            ChtPrm.transform.Find("ChtPrm_2/ChtStp_hint_off").GetComponent<UITexture>().enabled = true;
        }

        if ((nWT & 1) != 0)
        {
            ChtPrm.transform.Find("ChtPrm_2/ChtStp_wait_on").GetComponent<UITexture>().enabled = true;
            ChtPrm.transform.Find("ChtPrm_2/ChtStp_wait_off").GetComponent<UITexture>().enabled = false;
        }
        else
        {
            ChtPrm.transform.Find("ChtPrm_2/ChtStp_wait_on").GetComponent<UITexture>().enabled = false;
            ChtPrm.transform.Find("ChtPrm_2/ChtStp_wait_off").GetComponent<UITexture>().enabled = true;
        }

        // win/lose/draw
        ChtPrm.transform.Find("ChtPrm_2/ChtScoreWin_text").GetComponent<UILabel>().text = string.Format("{0:D4}", Global.g_userInfo.GetDojoWin(m_nDojoCharSelect));
        ChtPrm.transform.Find("ChtPrm_2/ChtScoreLose_text").GetComponent<UILabel>().text = string.Format("{0:D4}", Global.g_userInfo.GetDojoLose(m_nDojoCharSelect));
        ChtPrm.transform.Find("ChtPrm_2/ChtScoreDw_text").GetComponent<UILabel>().text = string.Format("{0:D4}", Global.g_userInfo.GetDojoDraw(m_nDojoCharSelect));
    }

    public void OnShowWindow()
    {
        Initialize();
        FadeInAnim(selectedMenuBtnNum);
        StartCoroutine(ChangeLockState());
    }

    IEnumerator ChangeLockState()
    {
        yield return new WaitForSeconds(1.0f);
        isEnableKey = true;
    }

    public void MyDestroy()
    {
        isEnableKey = false;
        FadeOutAnim();
        HidePanel(0.33f);
    }


    public void SetBtnInitStatus()
    {
        //UpdateBtnFocus();
    }

    void FadeInAnim(int tabIndex)
    {
        if (tabIndex == 0)
        {
            easyRoot.GetComponent<UIWidget>().alpha = 1;
            normalRoot.GetComponent<UIWidget>().alpha = 0;
        }
        else
        {
            easyRoot.GetComponent<UIWidget>().alpha = 0;
            normalRoot.GetComponent<UIWidget>().alpha = 1;
        }

        transform.GetComponent<AnimationSolver>().FadeIn(0.5f, 0.5f, 0, 1);
        ChtPrm.GetComponent<AnimationSolver>().FadeIn(0, 1, 1, 1, Vector3.one * 0.8f, Vector3.one);
        E2_chSn.GetComponent<AnimationSolver>().FadeIn(0, 1, 1, 1, Vector3.one * 0.8f, Vector3.one);
    }

    void FadeOutAnim()
    {
        transform.GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 0);
        ChtPrm.GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 1, Vector3.one, Vector3.one * 0.8f); // LUS 20210103 No.754 // 0.9f
        E2_chSn.GetComponent<AnimationSolver>().FadeIn(0, 0.33f, 1, 1, Vector3.one, Vector3.one * 0.8f); // LUS 20210103 No.754 // 0.9f
    }

    IEnumerator HidePanel(float delay)
    {
        yield return new WaitForSeconds(delay);
        transform.GetComponent<UIWidget>().alpha = 0;
    }

    public bool IsLockedCharacter(int nChara)
    {
        int nDojoLocked = Global.g_userInfo.GetDojoLocked();
        if (nDojoLocked < 2) nDojoLocked = 2;
        if (nChara >= nDojoLocked)
        {
            return true;
        }
        return false;
    }

    public void OnCommand(string objName)
    {
        if (!isEnableKey)
            return;

        SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_SET);

        if (objName.Equals("chSnAlice_Easy") && m_nDojoCharSelect != 0)
        {
            m_nDojoCharSelect = 0;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnKoto_Easy") && m_nDojoCharSelect != 1)
        {
            m_nDojoCharSelect = 1;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnJk_Easy") && m_nDojoCharSelect != 2)
        {
            m_nDojoCharSelect = 2;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnAlf_Easy") && m_nDojoCharSelect != 3)
        {
            m_nDojoCharSelect = 3;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnOl_Easy") && m_nDojoCharSelect != 4)
        {
            m_nDojoCharSelect = 4;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnOji_Easy") && m_nDojoCharSelect != 5)
        {
            m_nDojoCharSelect = 5;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnGi_Easy") && m_nDojoCharSelect != 6)
        {
            m_nDojoCharSelect = 6;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnKoto_Normal") && m_nDojoCharSelect != 0)
        {
            m_nDojoCharSelect = 0;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnJk_Normal") && m_nDojoCharSelect != 1)
        {
            m_nDojoCharSelect = 1;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnAlf_Normal") && m_nDojoCharSelect != 2)
        {
            m_nDojoCharSelect = 2;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnOl_Normal") && m_nDojoCharSelect != 3)
        {
            m_nDojoCharSelect = 3;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnOji_Normal") && m_nDojoCharSelect != 4)
        {
            m_nDojoCharSelect = 4;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnGi_Normal") && m_nDojoCharSelect != 5)
        {
            m_nDojoCharSelect = 5;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnKamen_Normal") && m_nDojoCharSelect != 6)
        {
            m_nDojoCharSelect = 6;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }
        else if (objName.Equals("chSnFuji_Normal") && m_nDojoCharSelect != 7)
        {
            m_nDojoCharSelect = 7;
            SetFocus();
            ShowSelectedPlayerInfo();
            ShowMyInfo();
            return;
        }

        switch (objName)
        {
            case "chSnAlice_Easy":
                m_nDojoCharSelect = 0;
                DojoRuleTab.rule_dojo.nCpuLevel = 0;
                break;
            case "chSnKoto_Easy":
                m_nDojoCharSelect = 1;
                DojoRuleTab.rule_dojo.nCpuLevel = 3;
                break;
            case "chSnJk_Easy":
                m_nDojoCharSelect = 2;
                DojoRuleTab.rule_dojo.nCpuLevel = 4;
                break;
            case "chSnAlf_Easy":
                m_nDojoCharSelect = 3;
                DojoRuleTab.rule_dojo.nCpuLevel = 5;
                break;
            case "chSnOl_Easy":
                m_nDojoCharSelect = 4;
                DojoRuleTab.rule_dojo.nCpuLevel = 6;
                break;
            case "chSnOji_Easy":
                m_nDojoCharSelect = 5;
                DojoRuleTab.rule_dojo.nCpuLevel = 7;
                break;
            case "chSnGi_Easy":
                m_nDojoCharSelect = 6;
                DojoRuleTab.rule_dojo.nCpuLevel = 8;
                break;
            case "chSnKoto_Normal":
                m_nDojoCharSelect = 0;
                DojoRuleTab.rule_dojo.nCpuLevel = 9;
                break;
            case "chSnJk_Normal":
                m_nDojoCharSelect = 1;
                DojoRuleTab.rule_dojo.nCpuLevel = 10;
                break;
            case "chSnAlf_Normal":
                m_nDojoCharSelect = 2;
                DojoRuleTab.rule_dojo.nCpuLevel = 11;
                break;
            case "chSnOl_Normal":
                m_nDojoCharSelect = 3;
                DojoRuleTab.rule_dojo.nCpuLevel = 12;
                break;
            case "chSnOji_Normal":
                m_nDojoCharSelect = 4;
                DojoRuleTab.rule_dojo.nCpuLevel = 13;
                break;
            case "chSnGi_Normal":
                m_nDojoCharSelect = 5;
                DojoRuleTab.rule_dojo.nCpuLevel = 14;
                break;
            case "chSnKamen_Normal":
                m_nDojoCharSelect = 6;
                DojoRuleTab.rule_dojo.nCpuLevel = 15;
                break;
            case "chSnFuji_Normal":
                m_nDojoCharSelect = 7;
                DojoRuleTab.rule_dojo.nCpuLevel = 16;
                break;
        }

        SetFocus();
        ShowSelectedPlayerInfo();
        ShowMyInfo();
        Global.g_userInfo.SetDojoChara(m_nDojoCharSelect);

        //transform.parent.GetComponent<DojoSettingWnd>().ChangeWnd(DojoSettingWnd.Dojo_List.Dojo_Rule);
        //isEnableKey = false;
    }

    int getCharaFromCpuLevel(int nLevel)
    {
        int nChara = 0;
        for (int i = 0; i < Global.MAX_DOJO_CHARA; i++)
        {
            if (Global.DOJO_LEVELS[i] == nLevel)
            {
                nChara = i;
                break;
            }
        }
        //switch(nLevel)
        //{
        //    case 1: nChara = 0; break;
        //    case 3: nChara = 1; break;
        //    case 6: nChara = 2; break;
        //    case 9: nChara = 3; break;
        //    case 12: nChara = 4; break;
        //    case 13: nChara = 5; break;
        //    case 14: nChara = 6; break;
        //    case 15: nChara = 7; break;
        //    default: nChara = 0; break;
        //}
        return nChara;
    }

    // Update is called once per frame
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
        switch (key)
        {
            case KEYS.LEFT:
            case KEYS.ALT_LEFT:
                {
                    if (m_nDojoCharSelect <= 0)
                        m_nDojoCharSelect = 0;
                    else
                        m_nDojoCharSelect--;
                    Global.g_userInfo.SetDojoChara(m_nDojoCharSelect);

                    SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CURSOR);

                    SetFocus();
                    ShowSelectedPlayerInfo();
                    ShowMyInfo();
                }
                break;

            case KEYS.RIGHT:
            case KEYS.ALT_RIGHT:
                {
                    if (m_nDojoCharSelect >= 6 && selectedMenuBtnNum == 0)
                        m_nDojoCharSelect = 6;
                    else if (m_nDojoCharSelect >= 7 && selectedMenuBtnNum == 1)
                        m_nDojoCharSelect = 7;
                    else
                        m_nDojoCharSelect++;
                    Global.g_userInfo.SetDojoChara(m_nDojoCharSelect);

                    SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CURSOR);

                    SetFocus();
                    ShowSelectedPlayerInfo();
                    ShowMyInfo();
                }
                break;
        }
    }
}