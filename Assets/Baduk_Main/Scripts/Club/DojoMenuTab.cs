using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DojoMenuTab : KeyEventHandler, MessageControlEvent {
	public bool isEnableKey = false;
	public GameObject[] m_btnMenu;
	public GameObject menuBtnRoot;
	const string IDS_MSG_PAUSE_DOJO = "中断データがあります。対局を再開しますか？\n（再開後、中断データは破棄されます）\n（新規対局を行うには中断している対局を終わらせる必要があります）";
	public const string IDS_ASK_FORMAT_DOJO = "将棋道場の記録を初期化します。よろしいですか？\n（この処理は元に戻せませんのでご注意ください）";
    public GameObject dojoRuleTab;
    int g_nDojoMenuSelect = 0;

	string[] focusText = new string[2] {"E1_FocusElementText_01", "E1_FocusElementText_02"};

    public bool blockTouch = false;
	bool buttonPressed = false;

	private void Awake()
    {
    }

    // Use this for initialization
    void Start () {
		if (menuBtnRoot == null)
			menuBtnRoot = transform.Find ("MenuBtn").gameObject;
		if (menuBtnRoot.GetComponent<AnimationSolver> () == null)
			menuBtnRoot.AddComponent<AnimationSolver> ();

		for (int i = 0; i < 2; i++) {
			if (m_btnMenu [i].transform.GetChild (0).GetComponent<AnimationSolver> () == null)
				m_btnMenu [i].transform.GetChild (0).gameObject.AddComponent<AnimationSolver> ();
		}

	}

	public void OnInitWindow(){
		//		CreateButton ();
		buttonPressed = false;
	}

	public void Initialize(){
		SetBtnInitStatus ();
		UpdateComment ();
		UpdateBtnFocus ();

		buttonPressed = false;
	}

	public void OnShowWindow(){
		Initialize ();

		transform.GetComponent<UIWidget> ().alpha = 1;
//		transform.GetChild(0).GetComponent<UIWidget> ().alpha = 1;
		FadeInAnim ();
		StartCoroutine (ChangeLockState());
        blockTouch = false;
	}

	IEnumerator ChangeLockState(){
		yield return new WaitForSeconds (1.0f);
		isEnableKey = true;
	}


	void OnUpdateWindow(){
//		UpdateAnimation ();
	}
		
	public void UpdateBtnFocus(){
		if (g_nDojoMenuSelect < 0 || g_nDojoMenuSelect >= 2)
			g_nDojoMenuSelect = 0;

		for (int i = 0; i < 2; i++) {
			if(i == g_nDojoMenuSelect)
				m_btnMenu [i].transform.GetChild (0).GetComponent<AnimationSolver> ().SetFocus ();
			else
				m_btnMenu [i].transform.GetChild (0).GetComponent<AnimationSolver> ().LooseFocus ();
		}
	}

	public void LooseBtnFocus(){
		m_btnMenu [g_nDojoMenuSelect].transform.GetChild (0).GetComponent<AnimationSolver> ().LooseFocus ();
	}

	public void UpdateComment(){
		// Change texture
		transform.parent.GetComponent<DojoSettingWnd>().SetFocusTexture_Mode(focusText[g_nDojoMenuSelect]);
	}

	public void SetBtnInitStatus(){
		UpdateBtnFocus ();
	}

	public void MyDestroy() {
		isEnableKey = false;
        FadeOutAnim ();
		HidePanel (0.33f);
	}

	IEnumerator HidePanel(float delay){
		yield return new WaitForSeconds (delay);
        blockTouch = false;
        transform.GetComponent<UIWidget> ().alpha = 0;
		transform.GetChild(0).GetComponent<UIWidget> ().alpha = 0;
	}

	void FadeInAnim(){
		menuBtnRoot.GetComponent<AnimationSolver> ().FadeIn (0.5f, 0.5f, 0, 1, Vector3.one * 0.9f, Vector3.one);
	}

	void FadeOutAnim(){
		menuBtnRoot.GetComponent<AnimationSolver>().FadeIn(0f, 0.33f, Vector3.zero, Vector3.zero, 1, 0, Vector3.one, Vector3.one * 0.9f);
	}
	/*
	public bool CheckPauseData()
	{
		int bRet = Game.GameEngine.IsPauseData(1);
		if (bRet == 1)
		{
			isEnableKey = false;
			DojoSettingWnd.Instance.EnableKey(false);
			MessageControl.OnShowWindow(IDS_MSG_PAUSE_DOJO, 0, 1001, this);
			return true;
		}
		return false;
	}
	*/
	int bRet;
	public void OnCommand(string nCommand)
	{
		if (!isEnableKey)
			return;

		if (blockTouch)
            return;

		if (buttonPressed)
			return;
		buttonPressed = true;

		int nPreMenuSelect = g_nDojoMenuSelect;
		switch (nCommand)
		{
		    case "MenuBtn_easy":
                {
                    SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_SET);
                    m_btnMenu[0].transform.GetChild(0).GetComponent<AnimationSolver> ().On_Click ();
				    g_nDojoMenuSelect = 0;
				    UpdateBtnFocus();
					if (nPreMenuSelect != g_nDojoMenuSelect)
						UpdateComment ();

				    bRet = Game.GameEngine.IsPauseData(1);

				    if (bRet == 1)
				    {
                        blockTouch = true;
						isEnableKey = false;
						DojoSettingWnd.Instance.EnableKey(false);
						DojoCharTab.selectedMenuBtnNum = g_nDojoMenuSelect; // LUS 20220106 No.45, 46
						MessageControl.OnShowWindow (IDS_MSG_PAUSE_DOJO, 0, 1001,this);
					    m_btnMenu[g_nDojoMenuSelect].transform.GetChild (0).GetComponent<AnimationSolver> ().LooseFocus ();
				    }
				    else {
					    Global.g_userInfo.SetGameMode(Global.GAME_MODE.GAME_MODE_DOJO);
					    Global.g_userInfo.SetDojoLevel(0);

					    DojoCharTab.selectedMenuBtnNum = g_nDojoMenuSelect; // selected easy mode;
					    transform.parent.GetComponent<DojoSettingWnd>().ChangeWnd(DojoSettingWnd.Dojo_List.Dojo_Char);
					    isEnableKey = false;
				    }
			    }
			    break;

		    case "MenuBtn_normal":
                {
                    SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_SET);
                    m_btnMenu[1].transform.GetChild(0).GetComponent<AnimationSolver> ().On_Click ();
				    g_nDojoMenuSelect = 1;
				    UpdateBtnFocus();
					if (nPreMenuSelect != g_nDojoMenuSelect)
						UpdateComment ();

				    bRet = Game.GameEngine.IsPauseData(2);

				    if (bRet == 1)
                    {
                        blockTouch = true;
						isEnableKey = false;
						DojoSettingWnd.Instance.EnableKey(false);
						DojoCharTab.selectedMenuBtnNum = g_nDojoMenuSelect; // LUS 20220106 No.45, 46
						MessageControl.OnShowWindow (IDS_MSG_PAUSE_DOJO, 0,1002,this);
					    LooseBtnFocus ();
				    }
				    else {
					    Global.g_userInfo.SetGameMode(Global.GAME_MODE.GAME_MODE_DOJO);
					    Global.g_userInfo.SetDojoLevel(1);

					    DojoCharTab.selectedMenuBtnNum = g_nDojoMenuSelect; // selected normal mode;
					    transform.parent.GetComponent<DojoSettingWnd>().ChangeWnd(DojoSettingWnd.Dojo_List.Dojo_Char);
					    isEnableKey = false;
				    }
			    }
			    break;
                //
                //		case "btnB":
                //			{
                //				m_pParentWnd->SetKeyLock();
                //				MyDestroy(DOJOWND_MAIN);
                //			}		
                //			break;
                //
                //		case "btnFormat":
                //			m_pParentWnd->SetKeyLock();
                //			if (AfxMessageBox(IDS_ASK_FORMAT_DOJO, MB_YESNO, IDNO) == IDYES) {
                //				g_ReplayGameDoc.ErasePauseData(1);
                //				g_ReplayGameDoc.ErasePauseData(2);
                //
                //				CGameSettingWnd::AutoSaveProc(m_pParentWnd);
                //			}
                //			m_pParentWnd->SetKeyLock(FALSE);
                //			break;
        }
        Game.GameEngine.isContinueGame = false;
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
					SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CURSOR);
					if (g_nDojoMenuSelect <= 0)
					{
						g_nDojoMenuSelect = 0;
						return;
					}
					g_nDojoMenuSelect--;
					UpdateBtnFocus();
					UpdateComment();
				}
				break;

			case KEYS.RIGHT:
			case KEYS.ALT_RIGHT:
				{
					SoundManager.m_pYomiSound.PlaySE(Game.GameEngine.WSD_SE_SYOGI_CURSOR);
					if (g_nDojoMenuSelect >= 1)
					{
						g_nDojoMenuSelect = 1;
						return;
					}
					g_nDojoMenuSelect++;
					UpdateBtnFocus();
					UpdateComment();
				}
				break;
			case KEYS.A:
			case KEYS.ALT_A:
				{
					if (g_nDojoMenuSelect == 0)
					{
						OnCommand("MenuBtn_easy");
					}
					else if (g_nDojoMenuSelect == 1)
					{
						OnCommand("MenuBtn_normal");
					}
				}
				break;
		}
	}

	public void OnClick_MessageControl(int panelID,int btnIndex){
		switch (panelID) {
		    case 1001:
			    switch (btnIndex)
                {
			        case 0:
				        bRet = Game.GameEngine.ImportPauseData (1);
				        Game.GameEngine.ExportGlobalInfos ();

                        // Stop background music
                        SoundManager.m_pYomiSound.StopBGM();

                        Global.g_userInfo.SetGameMode((Global.GAME_MODE)((int)Global.GAME_MODE.GAME_MODE_DOJO | (int)Global.GAME_MODE.GAME_MODE_CONT));
                        Global.g_userInfo.SetDojoLevel(0);
                        int chara = Global.g_playRule.GetCpuLevel() == 0 ? 0 : Global.g_playRule.GetCpuLevel() - 2;
                        Global.g_userInfo.SetDojoChara(chara);


                        ShogiSaveData.g_shogiSaveData.SaveSysData();
                        
                        OptionTab.ME.UpdateUIToSettingValue(true);
                        PlayerInfoRootControl.ME.UpdateValueToSetting();
                        
                        DojoSettingWnd.Instance.MyDestroy(0, (int)ShogiWndMgr.APP_WND_ID.APP_WND_GAME);
						// ShogiWndMgr.Instance.SwitchWindow(0, (int)ShogiWndMgr.APP_WND_ID.APP_WND_GAME);
						//GameRes.g_GameRes.StartCoroutine(GameRes.g_GameRes.CloseGameObjectWithoutWatch(DojoSettingWnd.Instance.gameObject)); // LUS 20211021 del No.461, 462
						break;
			        case 1:
				        UpdateBtnFocus ();
                        blockTouch = false;
						buttonPressed = false;
						isEnableKey = true;
						DojoSettingWnd.Instance.EnableKey(true);
						break;
			    }
			    break;
		    case 1002:
			    switch (btnIndex) {
			        case 0:
                        bRet = Game.GameEngine.ImportPauseData(2);
                        Game.GameEngine.ExportGlobalInfos();

                        // Stop background music
                        SoundManager.m_pYomiSound.StopBGM();

                        Global.g_userInfo.SetGameMode((Global.GAME_MODE)((int)Global.GAME_MODE.GAME_MODE_DOJO | (int)Global.GAME_MODE.GAME_MODE_CONT));
                        Global.g_userInfo.SetDojoLevel(1);
                        Global.g_userInfo.SetDojoChara(Global.g_playRule.GetCpuLevel() - 9);


                        ShogiSaveData.g_shogiSaveData.SaveSysData();

                        OptionTab.ME.UpdateUIToSettingValue(true);
                        PlayerInfoRootControl.ME.UpdateValueToSetting();

                        DojoSettingWnd.Instance.MyDestroy(0, (int)ShogiWndMgr.APP_WND_ID.APP_WND_GAME);
                        // ShogiWndMgr.Instance.SwitchWindow(0, (int)ShogiWndMgr.APP_WND_ID.APP_WND_GAME);
                        //GameRes.g_GameRes.StartCoroutine(GameRes.g_GameRes.CloseGameObjectWithoutWatch(DojoSettingWnd.Instance.gameObject)); // LUS 20211021 del No.461, 462
                        break;
			        case 1:
				        UpdateBtnFocus ();
                        blockTouch = false;
						buttonPressed = false;
						isEnableKey = true;
						DojoSettingWnd.Instance.EnableKey(true);
				        break;
			    }
			    break;
		}
	}
}
