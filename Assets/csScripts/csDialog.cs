using UnityEngine;
using System.Collections;
using IgoGame;
public class csDialog : MonoBehaviour {
    public static GameObject eventReceiver;
    public static int nDlgType;
    public static int nResultChoice = -1;
    Texture txBackground;
    Texture txWindow;
    Texture txConfirm;
    Texture txBtnChoice1;
    Texture txBtnChoice2;
    Texture txBtnChoice3;
    Texture txBtnFocus;
    Texture txBtn;
    Texture txCheck2;
    Rect rcBg;
    Rect rcWin;
    Rect rcConfirm;
    Rect rcBtnChoice1;
    Rect rcBtnChoice2;
    Rect rcBtnChoice3;
    Rect rcDraw;
    int nChoice = 0;
    float pressTime, responseTime;
    int nStatus;
    bool isPressSpace = false;

    //FirstSun
    Texture txBtnClose;
    Texture txBtnCloseFocuse;
    Texture txMainBtn;
    Texture txMainBtnFocus;
    bool isCloseBtnDown = false;
    
    // Mouse hover and click tracking
    int hoveredChoiceIndex = -1; // -1 means no button is hovered
    int clickedChoiceIndex = -1; // -1 means no button is clicked
    float clickTime = 0f; // Time when button was clicked

    public GameObject guideObj;//csc add
    public bool isAutoSaving = false;
    // Use this for initialization
    void Start () {
        InitializeGame();
        LoadResources();
	}

    // Update is called once per frame
    void Update()
    {
        if (isAutoSaving)
            return;
        // Enable mouse input for hover and click
        UpdateMouseHover(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        if (Input.GetMouseButtonDown(0))
            HandleMouseDown(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        if (Input.GetMouseButtonUp(0))
            HandleMouseUp(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        
        // Check if 0.1 seconds have passed since click to execute button function
        if (clickTime > 0f && Time.time - clickTime >= 0.1f)
        {
            ExecuteDelayedButtonAction();
            clickTime = 0f; // Reset click time
        }

        if (csGlobal.nStatus != csGlobal.TR1_Yose2_Pass) { 
            if (InputManager.Instance.IsTrigger(BTN.DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
            {
                pressTime = Time.time;
                responseTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                if (nDlgType == csGlobal.BRANCH)
                {
                    nChoice++;
                    if (nChoice >= 2)
                        nChoice = nChoice % 2;
                }
                if (nDlgType == csGlobal.FORMAT)
                {
                    nChoice++;
                    if (nChoice >= 2)
                        nChoice = nChoice % 2;
                }
                if (nDlgType == csGlobal.EXBRANCH)
                {
                    nChoice++;
                    if (nChoice >= 2)
                        nChoice = nChoice % 2;
                }
                if (nDlgType == csGlobal.PRBRANCH)
                {
                    nChoice++;
                    if (nChoice == 3)
                        nChoice = 0;
                }
                if (nDlgType == csGlobal.PRSAVE)
                {
                    nChoice++;
                    if (nChoice >= 2)
                        nChoice = nChoice % 2;
                }
            }
            if (InputManager.Instance.IsHold(BTN.DOWN)
                    || InputManager.Instance.IsHold(BTN.PD_L_DOWN)
                    || InputManager.Instance.IsHold(BTN.PD_R_DOWN))
            {
                if (Time.time - pressTime < csGlobal.downReadyInterval)
                    return;
                if (Time.time - responseTime < csGlobal.responseInterval)
                    return;
                responseTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                if (nDlgType == csGlobal.BRANCH)
                {
                    nChoice++;
                    if (nChoice >= 2)
                        nChoice = nChoice % 2;
                }
                if (nDlgType == csGlobal.FORMAT)
                {
                    nChoice++;
                    if (nChoice >= 2)
                        nChoice = nChoice % 2;
                }
                if (nDlgType == csGlobal.EXBRANCH)
                {
                    nChoice++;
                    if (nChoice >= 2)
                        nChoice = nChoice % 2;
                }
                if (nDlgType == csGlobal.PRBRANCH)
                {
                    nChoice++;
                    if (nChoice == 3)
                        nChoice = 0;
                }
                if (nDlgType == csGlobal.PRSAVE)
                {
                    nChoice++;
                    if (nChoice >= 2)
                        nChoice = nChoice % 2;
                }
            }
            if (InputManager.Instance.IsTrigger(BTN.UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_UP))
            {
                responseTime = Time.time;
                pressTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                if (nDlgType == csGlobal.BRANCH)
                {
                    nChoice--;
                    if (nChoice < 0)
                        nChoice = 1;
                }
                if (nDlgType == csGlobal.FORMAT)
                {
                    nChoice--;
                    if (nChoice < 0)
                        nChoice = 1;
                }
                if (nDlgType == csGlobal.EXBRANCH)
                {
                    nChoice--;
                    if (nChoice < 0)
                        nChoice = 1;
                }
                if (nDlgType == csGlobal.PRSAVE)
                {
                    nChoice--;
                    if (nChoice < 0)
                        nChoice = 1;
                }
                if (nDlgType == csGlobal.PRBRANCH)
                {
                    nChoice--;
                    if (nChoice == -1)
                        nChoice = 2;
                }
            }
            if (InputManager.Instance.IsHold(BTN.UP)
                    || InputManager.Instance.IsHold(BTN.PD_L_UP)
                    || InputManager.Instance.IsHold(BTN.PD_R_UP))
            {
                if (Time.time - pressTime < csGlobal.downReadyInterval)
                    return;
                if (Time.time - responseTime < csGlobal.responseInterval)
                    return;
                responseTime = Time.time;   
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                if (nDlgType == csGlobal.BRANCH)
                {
                    nChoice--;
                    if (nChoice < 0)
                        nChoice = 1;
                }
                if (nDlgType == csGlobal.FORMAT)
                {
                    nChoice--;
                    if (nChoice < 0)
                        nChoice = 1;
                }
                if (nDlgType == csGlobal.EXBRANCH)
                {
                    nChoice--;
                    if (nChoice < 0)
                        nChoice = 1;
                }
                if (nDlgType == csGlobal.PRSAVE)
                {
                    nChoice--;
                    if (nChoice < 0)
                        nChoice = 1;
                }
                if (nDlgType == csGlobal.PRBRANCH)
                {
                    nChoice--;
                    if (nChoice == -1)
                        nChoice = 2;
                }
            }
            if (InputManager.Instance.IsTrigger(BTN.A))
            {
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                if (nDlgType == csGlobal.CONFIRM)//csc add
                {
                    csGlobal.SetStatus(nStatus);
                    //isPressSpace = false;
                    //nResultChoice = nChoice;
                    nChoice = 0;
                    gameObject.SetActive(false);
                }
                else if (nDlgType == csGlobal.FORMAT)
                {
					if (nChoice == 0) {
						/*
	                    isPressSpace = true;
	                    nStatus = csGlobal.nOldStatus;
	                    csGlobal.SetStatus(csGlobal.TR1_Yose2_Pass);
	                    */

						csGlobal.GoBackStatus();
						nResultChoice = nChoice;
						nChoice = 0;
						gameObject.SetActive (false);
						if (eventReceiver != null)
							eventReceiver.SendMessage ("OnDestroyDialogFormat", nResultChoice);
					} else {
						csGlobal.GoBackStatus();
						nResultChoice = nChoice;
						nChoice = 0;
						gameObject.SetActive(false);

						if (eventReceiver != null)
							eventReceiver.SendMessage("OnDestroyDialogFormat", nResultChoice);
					}
					return;
                }
                else if (nDlgType == csGlobal.PRSAVE)
                {
					if (nChoice == 0) {
						nStatus = csGlobal.nOldStatus;
						csGlobal.SetStatus (nStatus);
						isPressSpace = false;
						nResultChoice = nChoice;
						nChoice = 0;
						//gameObject.SetActive (false);//csc remove

						if (eventReceiver != null)
							eventReceiver.SendMessage ("OnDestroyDialogSave", nResultChoice);

                        StartCoroutine("FormatAutoSaving");
                        //csGlobal.SetStatus(csGlobal.TR1_Save);//csc add
                        //nDlgType = csGlobal.CONFIRM;//csc add
                        //gameObject.SetActive(true);//csc add
                        return;
					} else {
						csGlobal.GoBackStatus();
						nResultChoice = nChoice;
						nChoice = 0;
						gameObject.SetActive(false);

						if (eventReceiver != null)
							eventReceiver.SendMessage("OnDestroyDialogSave", nResultChoice);
					}

                }
                else if (nDlgType == csGlobal.PRBRANCH)
                {
					csGlobal.GoBackStatus();
					nResultChoice = nChoice;
					nChoice = 0;
					gameObject.SetActive(false);

                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogBranch", nResultChoice);
                }
                else
                {
					csGlobal.GoBackStatus();
					nResultChoice = nChoice;
					nChoice = 0;
					gameObject.SetActive(false);

                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialog", nResultChoice);
                }
            }
            if (InputManager.Instance.IsTrigger(BTN.B))
            {
                csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
                csGlobal.GoBackStatus();
                gameObject.SetActive(false);
                nChoice = 0;
            }
        }
        else
        {
            if (InputManager.Instance.IsTrigger(BTN.A))
            {
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                csGlobal.SetStatus(nStatus);
                isPressSpace = false;
                nResultChoice = nChoice;
                nChoice = 0;
                gameObject.SetActive(false);
                if (nDlgType == csGlobal.PRBRANCH)
                {
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogBranch", nResultChoice);
                }
                else if (nDlgType == csGlobal.PRSAVE)
                {
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogSave", nResultChoice);
                }
				else if (nDlgType == csGlobal.FORMAT)
                {
					nResultChoice = 1;
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogFormat", nResultChoice);
                }
                else
                {
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialog", nResultChoice);
                }
            }
        }
    }
    public void SetDefaultChoice(int nDefault)
    {
        nChoice = nDefault;
    }
    void LoadResources()
    {
        rcDraw = new Rect();
        txBackground = csGlobal.instance.txMenuWindow2;
        txWindow = csGlobal.instance.txMenuWindow1;
        txBtnFocus = csGlobal.instance.txMenuBtnFocus;
        txBtn = csGlobal.instance.txMenuBtn1;
        rcBg = new Rect(csGlobal.scaleW * 0, csGlobal.scaleH * 0, csGlobal.scaleW * txBackground.width, csGlobal.scaleH * txBackground.height);
        rcWin = new Rect(csGlobal.scaleW * 131, csGlobal.scaleH * 65, csGlobal.scaleW * txWindow.width, csGlobal.scaleH * txWindow.height);
        
        
        if (nDlgType == csGlobal.BRANCH)
        {
            txConfirm = Resources.Load<Texture>("PNG/menu/menu_confirm_1");
            txBtnChoice1 = Resources.Load<Texture>("PNG/menu/menu_btn_choice_8");
            txBtnChoice2 = Resources.Load<Texture>("PNG/menu/menu_btn_choice_9");
            txCheck2 = Resources.Load<Texture>("PNG/COMN/COMN_check_2");
            rcConfirm = new Rect(csGlobal.scaleW * 179, csGlobal.scaleH * 132, csGlobal.scaleW * txConfirm.width, csGlobal.scaleH * txConfirm.height);
            rcBtnChoice1 = new Rect(csGlobal.scaleW * 372, csGlobal.scaleH * 265, csGlobal.scaleW * txBtnChoice1.width, csGlobal.scaleH * txBtnChoice1.height);
            rcBtnChoice2 = new Rect(csGlobal.scaleW * 372, csGlobal.scaleH * 353, csGlobal.scaleW * txBtnChoice2.width, csGlobal.scaleH * txBtnChoice2.height);
        }
        if (nDlgType == csGlobal.FORMAT)
        {
            txConfirm = Resources.Load<Texture>("PNG/menu/menu_confirm_" + (csGlobal.m_pyon + 3));
            rcConfirm = new Rect(csGlobal.scaleW * 179, csGlobal.scaleH * 132, csGlobal.scaleW * txConfirm.width, csGlobal.scaleH * txConfirm.height);
            txBtnChoice1 = Resources.Load<Texture>("PNG/menu/menu_btn_choice_6");
            txBtnChoice2 = Resources.Load<Texture>("PNG/menu/menu_btn_choice_7");
            rcBtnChoice1 = new Rect(csGlobal.scaleW * 372, csGlobal.scaleH * 265, csGlobal.scaleW * txBtnChoice1.width, csGlobal.scaleH * txBtnChoice1.height);
            rcBtnChoice2 = new Rect(csGlobal.scaleW * 372, csGlobal.scaleH * 353, csGlobal.scaleW * txBtnChoice2.width, csGlobal.scaleH * txBtnChoice2.height);
        }
        if (nDlgType == csGlobal.EXBRANCH)
        {
            txConfirm = Resources.Load<Texture>("PNG/menu/menu_confirm_1");
            rcConfirm = new Rect(csGlobal.scaleW * 179, csGlobal.scaleH * 132, csGlobal.scaleW * txConfirm.width, csGlobal.scaleH * txConfirm.height);
            txBtnChoice1 = Resources.Load<Texture>("PNG/menu/menu_btn_choice_1");
            txBtnChoice2 = Resources.Load<Texture>("PNG/menu/menu_btn_choice_" + (csGlobal.m_pyon + 2));
            rcBtnChoice1 = new Rect(csGlobal.scaleW * 372, csGlobal.scaleH * 265, csGlobal.scaleW * txBtnChoice1.width, csGlobal.scaleH * txBtnChoice1.height);
            rcBtnChoice2 = new Rect(csGlobal.scaleW * 372, csGlobal.scaleH * 353, csGlobal.scaleW * txBtnChoice2.width, csGlobal.scaleH * txBtnChoice2.height);
        }
        if (nDlgType == csGlobal.PRBRANCH)
        {
            txConfirm = Resources.Load<Texture>("PNG/menu/menu_confirm_1");
            rcConfirm = new Rect(csGlobal.scaleW * 179, csGlobal.scaleH * 132, csGlobal.scaleW * txConfirm.width, csGlobal.scaleH * txConfirm.height);
            txBtnChoice1 = Resources.Load<Texture>("PNG/menu/menu_btn_choice_1");
            txBtnChoice2 = Resources.Load<Texture>("PNG/menu/menu_btn_choice_" + (csGlobal.m_pyon + 2));
            txBtnChoice3 = Resources.Load<Texture>("PNG/menu/menu_btn_choice_" + (csGlobal.m_pyon + 2));
            rcBtnChoice1 = new Rect(csGlobal.scaleW * 372, csGlobal.scaleH * 265, csGlobal.scaleW * txBtnChoice1.width, csGlobal.scaleH * txBtnChoice1.height);
            rcBtnChoice2 = new Rect(csGlobal.scaleW * 372, csGlobal.scaleH * 353, csGlobal.scaleW * txBtnChoice2.width, csGlobal.scaleH * txBtnChoice2.height);
        }
        //csc
        txMainBtn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn");
        txMainBtnFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_cursor");
        txBtnClose = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Cancel");
        txBtnCloseFocuse = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Cancel_cursor");
    }
    void InitializeGame()
    {
        nResultChoice = -1;
    }
    void MyDrawTexture(float x, float y, Texture tx)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW / 2;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleH / 2;//csc scale
        GUI.DrawTexture(rcDraw, tx);
    }
    void OnGUI()
    {
        if (isAutoSaving)
            return;
        //Debug.Log("Dlg type:  " + nDlgType);

        GUI.depth = 0;
        MyDrawTexture(0, 0, csGlobal.instance.txMenuWindow2);
        MyDrawTexture(131, 65, csGlobal.instance.txMenuWindow1);

        if (csGlobal.nStatus == csGlobal.TR1_Yose2_Pass)
        {
            //Debug.Log("Dlg type:   csGlobal.TR1_Yose2_Pass");

            if (nDlgType == csGlobal.PRSAVE)
                csGlobal.MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[7]);
            else if (nDlgType == csGlobal.FORMAT)
                csGlobal.MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[9]);
            // Click takes priority (show normal), then hover (show focus)
            if (clickedChoiceIndex == 0)
                csGlobal.MyDrawTexture(372, 292, csGlobal.instance.txMenuBtn1); // Normal when clicked
            else if (hoveredChoiceIndex == 0)
                csGlobal.MyDrawTexture(372, 292, csGlobal.instance.txMenuBtn2); // Focus when hovered
            else
                csGlobal.MyDrawTexture(372, 292, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
            
            // Draw text on top layer with gray color when hovered
            GUI.depth = -1; // Top layer (lower number = higher priority)
            if (nDlgType == csGlobal.PRSAVE || nDlgType == csGlobal.FORMAT || nDlgType == csGlobal.CONFIRM)
            {
                // Ensure text is visible - set color to white (or gray if hovered)
                if (hoveredChoiceIndex == 0)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray when hovered
                else
                    GUI.color = Color.white; // White when not hovered
                csGlobal.MyDrawTexture(372, 292, csGlobal.instance.txMenuBtnChoice[5]);
            }
            GUI.depth = 0; // Restore depth
            return;
        }
        if(nDlgType == csGlobal.CONFIRM)
        {
            csGlobal.MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[7]);
            // Don't change button image on hover
            if (clickedChoiceIndex == 0)
                csGlobal.MyDrawTexture(372, 292, csGlobal.instance.txMenuBtn1); // Normal when clicked
            else
                csGlobal.MyDrawTexture(372, 292, csGlobal.instance.txMenuBtn2);
            // Text will be drawn at the end with color change on hover
        }
        if (nDlgType == csGlobal.BRANCH)
        {
            //Debug.Log("Dlg type:   csGlobal.BRANCH");
            MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[0]);
            // Don't change button image on hover, only show focus for keyboard selection
            if (clickedChoiceIndex == 0)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1); // Normal when clicked
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            else if (clickedChoiceIndex == 1)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1); // Normal when clicked
            }
            else if (nChoice == 0)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            else if (nChoice == 1)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
            }
            else
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            // Text will be drawn at the end with color change on hover
			if (csCommon.instance.m_byProblem[csGlobal.m_pyon].data[csGlobal.m_kwon, csGlobal.m_jang, 0] == 1)
				MyDrawTexture(400, 379, csGlobal.instance.txCheck2);
            if (csCommon.instance.m_byTheme[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang] == 1)
				MyDrawTexture(400, 289, csGlobal.instance.txCheck2);
        }
        if (nDlgType == csGlobal.FORMAT)
        {
            //Debug.Log("Dlg type:  csGlobal.FORMAT");

            MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[2 + csGlobal.m_pyon]);
            // Don't change button image on hover, only show focus for keyboard selection
            if (clickedChoiceIndex == 0)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1); // Normal when clicked
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            else if (clickedChoiceIndex == 1)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1); // Normal when clicked
            }
            else if (nChoice == 0)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            else if (nChoice == 1)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
            }
            else
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            // Text will be drawn at the end with color change on hover
        }
        if (nDlgType == csGlobal.EXBRANCH)
        {
            //Debug.Log("Dlg type:   csGlobal.EXBRANCH");

            MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[0]);
            // Don't change button image on hover, only show focus for keyboard selection
            if (clickedChoiceIndex == 0)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1); // Normal when clicked
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            else if (clickedChoiceIndex == 1)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1); // Normal when clicked
            }
            else if (nChoice == 0)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            else if (nChoice == 1)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
            }
            else
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            // Text will be drawn at the end with color change on hover
        }
        if (nDlgType == csGlobal.PRBRANCH)
        {
            //Debug.Log("Dlg type:   csGlobal.PRBRANCH");

            MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[0]);
            // Don't change button image on hover, only show focus for keyboard selection
            if (clickedChoiceIndex == 0)
            {
                MyDrawTexture(372, 241, csGlobal.instance.txMenuBtn1); // Normal when clicked
                MyDrawTexture(372, 312, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 383, csGlobal.instance.txMenuBtn1);
            }
            else if (clickedChoiceIndex == 1)
            {
                MyDrawTexture(372, 241, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 312, csGlobal.instance.txMenuBtn1); // Normal when clicked
                MyDrawTexture(372, 383, csGlobal.instance.txMenuBtn1);
            }
            else if (clickedChoiceIndex == 2)
            {
                MyDrawTexture(372, 241, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 312, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 383, csGlobal.instance.txMenuBtn1); // Normal when clicked
            }
            else if (nChoice == 0)
            {
                MyDrawTexture(372, 241, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
                MyDrawTexture(372, 312, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 383, csGlobal.instance.txMenuBtn1);
            }
            else if (nChoice == 1)
            {
                MyDrawTexture(372, 241, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 312, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
                MyDrawTexture(372, 383, csGlobal.instance.txMenuBtn1);
            }
            else if (nChoice == 2)
            {
                MyDrawTexture(372, 241, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 312, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 383, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
            }
            else
            {
                MyDrawTexture(372, 241, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 312, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 383, csGlobal.instance.txMenuBtn1);
            }
            // Text will be drawn at the end with color change on hover
            
        }
        if (nDlgType == csGlobal.PRSAVE)
        {
            //Debug.Log("Dlg type:   csGlobal.PRSAVE");

            MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[1]);
            // Don't change button image on hover, only show focus for keyboard selection
            if (clickedChoiceIndex == 0)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1); // Normal when clicked
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            else if (clickedChoiceIndex == 1)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1); // Normal when clicked
            }
            else if (nChoice == 0)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            else if (nChoice == 1)
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn2); // Focus for keyboard selection
            }
            else
            {
                MyDrawTexture(372, 265, csGlobal.instance.txMenuBtn1);
                MyDrawTexture(372, 353, csGlobal.instance.txMenuBtn1);
            }
            // Text will be drawn at the end with color change on hover
        }
        //Debug.Log("nDlgType:" + nDlgType);
        //csc add
        //if (nDlgType == csGlobal.PRBRANCH || nDlgType == csGlobal.EXBRANCH || nDlgType == csGlobal.BRANCH
        //    || nDlgType == csGlobal.PRSAVE)
        //{
        //    if (isCloseBtnDown)
        //        csGlobal.MyDrawTexture(800, 60, txBtnCloseFocuse);
        //    else
        //        csGlobal.MyDrawTexture(800, 60, txBtnClose);
        //}
        
        // Draw text on top layer (higher depth) with gray color when hovered
        GUI.depth = -1; // Top layer (lower number = higher priority)
        Color originalTextColor = GUI.color;
        // Note: TR1_Yose2_Pass text is drawn earlier before the return statement
        if (csGlobal.nStatus != csGlobal.TR1_Yose2_Pass)
        {
            if (nDlgType == csGlobal.CONFIRM)
            {
                if (hoveredChoiceIndex == 0)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray when hovered
                else
                    GUI.color = Color.white; // White when not hovered
                csGlobal.MyDrawTexture(372, 292, csGlobal.instance.txMenuBtnChoice[5]);
            }
            else if (nDlgType == csGlobal.BRANCH)
            {
                // Button 0 (index 0)
                if (hoveredChoiceIndex == 0)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray when hovered
                else
                    GUI.color = Color.white; // White when not hovered
                csGlobal.MyDrawTexture(372, 265, csGlobal.instance.txMenuBtnChoice[7]);
                // Button 1 (index 1)
                if (hoveredChoiceIndex == 1)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray when hovered
                else
                    GUI.color = Color.white; // White when not hovered
                csGlobal.MyDrawTexture(372, 353, csGlobal.instance.txMenuBtnChoice[8]);
            }
            else if (nDlgType == csGlobal.FORMAT)
            {
                // Button 0 (index 0)
                if (hoveredChoiceIndex == 0)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray when hovered
                else
                    GUI.color = Color.white; // White when not hovered
                csGlobal.MyDrawTexture(372, 265, csGlobal.instance.txMenuBtnChoice[5]);
                // Button 1 (index 1)
                if (hoveredChoiceIndex == 1)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Gray when hovered
                else
                    GUI.color = Color.white; // White when not hovered
                csGlobal.MyDrawTexture(372, 353, csGlobal.instance.txMenuBtnChoice[6]);
            }
            else if (nDlgType == csGlobal.EXBRANCH)
            {
                // Button 0 (index 0)
                if (hoveredChoiceIndex == 0)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, originalTextColor.a); // Gray when hovered
                else
                    GUI.color = originalTextColor;
                csGlobal.MyDrawTexture(372, 265, csGlobal.instance.txMenuBtnChoice[0]);
                // Button 1 (index 1)
                if (hoveredChoiceIndex == 1)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, originalTextColor.a); // Gray when hovered
                else
                    GUI.color = originalTextColor;
                csGlobal.MyDrawTexture(372, 353, csGlobal.instance.txMenuBtnChoice[1 + csGlobal.m_pyon]);
            }
            else if (nDlgType == csGlobal.PRBRANCH)
            {
                // Button 0 (index 0)
                if (hoveredChoiceIndex == 0)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, originalTextColor.a); // Gray when hovered
                else
                    GUI.color = originalTextColor;
                csGlobal.MyDrawTexture(372, 241, csGlobal.instance.txMenuBtnChoice[9]);
                // Button 1 (index 1)
                if (hoveredChoiceIndex == 1)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, originalTextColor.a); // Gray when hovered
                else
                    GUI.color = originalTextColor;
                csGlobal.MyDrawTexture(372, 312, csGlobal.instance.txMenuBtnChoice[1 + csGlobal.m_pyon]);
                // Button 2 (index 2)
                if (hoveredChoiceIndex == 2)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, originalTextColor.a); // Gray when hovered
                else
                    GUI.color = originalTextColor;
                csGlobal.MyDrawTexture(372, 383, csGlobal.instance.txMenuBtnChoice[4]);
            }
            else if (nDlgType == csGlobal.PRSAVE)
            {
                // Button 0 (index 0)
                if (hoveredChoiceIndex == 0)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, originalTextColor.a); // Gray when hovered
                else
                    GUI.color = originalTextColor;
                csGlobal.MyDrawTexture(372, 265, csGlobal.instance.txMenuBtnChoice[5]);
                // Button 1 (index 1)
                if (hoveredChoiceIndex == 1)
                    GUI.color = new Color(0.5f, 0.5f, 0.5f, originalTextColor.a); // Gray when hovered
                else
                    GUI.color = originalTextColor;
                csGlobal.MyDrawTexture(372, 353, csGlobal.instance.txMenuBtnChoice[6]);
            }
        }
        GUI.color = originalTextColor;
        GUI.depth = 0; // Restore original depth
    }
    void OnClickButton()
    {
        //Debug.Log("Save");

        csGlobal.SoundEffect(csGlobal.SOUND_SET);
        if (nDlgType == csGlobal.FORMAT)
        {
            if (nChoice == 0)
            {
                csGlobal.GoBackStatus();
                nResultChoice = nChoice;
                nChoice = 0;
                gameObject.SetActive(false);
                if (eventReceiver != null)
                    eventReceiver.SendMessage("OnDestroyDialogFormat", nResultChoice);
            }
            else
            {
                csGlobal.GoBackStatus();
                nResultChoice = nChoice;
                nChoice = 0;
                gameObject.SetActive(false);

                if (eventReceiver != null)
                    eventReceiver.SendMessage("OnDestroyDialogFormat", nResultChoice);
            }
            return;
        }
        else if (nDlgType == csGlobal.PRSAVE)
        {
            if (nChoice == 0)
            {
                nStatus = csGlobal.nOldStatus;
                csGlobal.SetStatus(nStatus);
                isPressSpace = false;
                nResultChoice = nChoice;
                nChoice = 0;
                //gameObject.SetActive(false);//csc remove
                if (eventReceiver != null)
                    eventReceiver.SendMessage("OnDestroyDialogSave", nResultChoice);

                StartCoroutine("FormatAutoSaving");
               

                return;
            }
            else
            {
                csGlobal.GoBackStatus();
                nResultChoice = nChoice;
                nChoice = 0;
                gameObject.SetActive(false);

                if (eventReceiver != null)
                    eventReceiver.SendMessage("OnDestroyDialogSave", nResultChoice);
            }

        }
        else if (nDlgType == csGlobal.PRBRANCH)
        {
            csGlobal.GoBackStatus();
            nResultChoice = nChoice;
            nChoice = 0;
            gameObject.SetActive(false);
            if (eventReceiver != null)
                eventReceiver.SendMessage("OnDestroyDialogBranch", nResultChoice);
        }
        else
        {
            csGlobal.GoBackStatus();
            nResultChoice = nChoice;
            nChoice = 0;
            gameObject.SetActive(false);

            if (eventReceiver != null)
                eventReceiver.SendMessage("OnDestroyDialog", nResultChoice);
        }
    }
    public IEnumerator FormatAutoSaving()
    {
        isAutoSaving = true;
        //save
        csGlobal.SetStatus(csGlobal.Being_Save);
        csGuide guide = guideObj.GetComponent<csGuide>();
        guide.SetTimer_Save();
        bool oldVisible = guide.IsVisible();
        guide.MakeVisible(true);
        do
        {
            yield return new WaitForSeconds(0.5f);
        }
        while (csSaveData.instance.getIsAutoSaving());

        guide.PressSelectButton();
        yield return new WaitForSeconds(0.5f);

        guide.MakeVisible(oldVisible);

        csGlobal.SetStatus(csGlobal.TR1_Save);//csc add
        nDlgType = csGlobal.CONFIRM;//csc add
        gameObject.SetActive(true);//csc add

        isAutoSaving = false;
        //Debug.Log("isAutoSaving");
        //csGlobal.SetStatus(csGlobal.B2_MainMenu);

        //csGlobal.SetStatus(csGlobal.TR1_Yose2_Pass);
        //csDialog.nDlgType = csGlobal.FORMAT;
        //dlgBranch.GetComponent<csDialog>().SetDefaultChoice(0);
        //csDialog.eventReceiver = gameObject;
        //dlgBranch.SetActive(true);
    }
    private void UpdateMouseHover(Vector2 mousePos)
    {
        // Reset hover state
        hoveredChoiceIndex = -1;
        
        // Handle TR1_Yose2_Pass status (new confirm window after format)
        if (csGlobal.nStatus == csGlobal.TR1_Yose2_Pass)
        {
            if (nDlgType == csGlobal.PRSAVE || nDlgType == csGlobal.FORMAT || nDlgType == csGlobal.CONFIRM)
            {
                if (csGlobal.isMouseInTexture(mousePos, 372, 292, csGlobal.instance.txMenuBtn1))
                    hoveredChoiceIndex = 0;
            }
            return;
        }
            
        if (nDlgType == csGlobal.CONFIRM)
        {
            if (csGlobal.isMouseInTexture(mousePos, 372, 292, csGlobal.instance.txMenuBtn1))
                hoveredChoiceIndex = 0;
        }
        else if (nDlgType == csGlobal.BRANCH || nDlgType == csGlobal.FORMAT || nDlgType == csGlobal.EXBRANCH || nDlgType == csGlobal.PRSAVE)
        {
            if (csGlobal.isMouseInTexture(mousePos, 372, 265, csGlobal.instance.txMenuBtn1))
                hoveredChoiceIndex = 0;
            else if (csGlobal.isMouseInTexture(mousePos, 372, 353, csGlobal.instance.txMenuBtn1))
                hoveredChoiceIndex = 1;
        }
        else if (nDlgType == csGlobal.PRBRANCH)
        {
            if (csGlobal.isMouseInTexture(mousePos, 372, 241, csGlobal.instance.txMenuBtn1))
                hoveredChoiceIndex = 0;
            else if (csGlobal.isMouseInTexture(mousePos, 372, 312, csGlobal.instance.txMenuBtn1))
                hoveredChoiceIndex = 1;
            else if (csGlobal.isMouseInTexture(mousePos, 372, 383, csGlobal.instance.txMenuBtn1))
                hoveredChoiceIndex = 2;
        }
    }
    
    private void HandleMouseDown(Vector2 pos)
    {
        clickedChoiceIndex = -1;
        
        // Handle TR1_Yose2_Pass status (new confirm window after format)
        if (csGlobal.nStatus == csGlobal.TR1_Yose2_Pass)
        {
            if (nDlgType == csGlobal.PRSAVE || nDlgType == csGlobal.FORMAT || nDlgType == csGlobal.CONFIRM)
            {
                if (csGlobal.isMouseInTexture(pos, 372, 292, csGlobal.instance.txMenuBtn1))
                {
                    clickedChoiceIndex = 0;
                    clickTime = Time.time;
                    return;
                }
            }
            return;
        }
            
        if (nDlgType == csGlobal.CONFIRM)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 292, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 0;
                clickTime = Time.time;
                return;
            }
        }
        else if (nDlgType == csGlobal.BRANCH)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 0;
                clickTime = Time.time;
                return;
            }
            else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 1;
                clickTime = Time.time;
                return;
            }
        }
        else if (nDlgType == csGlobal.FORMAT)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 0;
                clickTime = Time.time;
                return;
            }
            else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 1;
                clickTime = Time.time;
                return;
            }
        }
        else if (nDlgType == csGlobal.EXBRANCH)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 0;
                clickTime = Time.time;
                return;
            }
            else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 1;
                clickTime = Time.time;
                return;
            }
        }
        else if (nDlgType == csGlobal.PRBRANCH)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 241, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 0;
                clickTime = Time.time;
                return;
            }
            else if (csGlobal.isMouseInTexture(pos, 372, 312, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 1;
                clickTime = Time.time;
                return;
            }
            else if (csGlobal.isMouseInTexture(pos, 372, 383, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 2;
                clickTime = Time.time;
                return;
            }
        }
        else if (nDlgType == csGlobal.PRSAVE)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 0;
                clickTime = Time.time;
                return;
            }
            else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
            {
                clickedChoiceIndex = 1;
                clickTime = Time.time;
                return;
            }
        }
        
        // Close button
        if (nDlgType == csGlobal.PRBRANCH || nDlgType == csGlobal.EXBRANCH || nDlgType == csGlobal.BRANCH
            || nDlgType == csGlobal.PRSAVE)
        {
            if (csGlobal.isMouseInTexture(pos, 800, 60, txBtnClose))
                isCloseBtnDown = true;
        }
    }
    
    private void HandleMouseUp(Vector2 pos)
    {
        // Cancel click if mouse released outside button
        if (clickedChoiceIndex >= 0)
        {
            bool stillOverButton = false;
            
            // Handle TR1_Yose2_Pass status (new confirm window after format)
            if (csGlobal.nStatus == csGlobal.TR1_Yose2_Pass)
            {
                if (nDlgType == csGlobal.PRSAVE || nDlgType == csGlobal.FORMAT || nDlgType == csGlobal.CONFIRM)
                {
                    stillOverButton = csGlobal.isMouseInTexture(pos, 372, 292, csGlobal.instance.txMenuBtn1);
                }
            }
            else if (nDlgType == csGlobal.CONFIRM)
            {
                stillOverButton = csGlobal.isMouseInTexture(pos, 372, 292, csGlobal.instance.txMenuBtn1);
            }
            else if (nDlgType == csGlobal.BRANCH || nDlgType == csGlobal.FORMAT || nDlgType == csGlobal.EXBRANCH || nDlgType == csGlobal.PRSAVE)
            {
                if (clickedChoiceIndex == 0)
                    stillOverButton = csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1);
                else if (clickedChoiceIndex == 1)
                    stillOverButton = csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1);
            }
            else if (nDlgType == csGlobal.PRBRANCH)
            {
                if (clickedChoiceIndex == 0)
                    stillOverButton = csGlobal.isMouseInTexture(pos, 372, 241, csGlobal.instance.txMenuBtn1);
                else if (clickedChoiceIndex == 1)
                    stillOverButton = csGlobal.isMouseInTexture(pos, 372, 312, csGlobal.instance.txMenuBtn1);
                else if (clickedChoiceIndex == 2)
                    stillOverButton = csGlobal.isMouseInTexture(pos, 372, 383, csGlobal.instance.txMenuBtn1);
            }
            
            if (!stillOverButton)
            {
                clickedChoiceIndex = -1;
                clickTime = 0f;
            }
        }
        
        // Handle close button (immediate, no delay)
        if ((isCloseBtnDown && csGlobal.isMouseInTexture(pos, 800, 60, txBtnClose)) || !csGlobal.isMouseInTexture(pos, 131, 65, txWindow))
        {
            if (csGlobal.nStatus != csGlobal.TR1_Yose2_Pass)
            {
                csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
                csGlobal.GoBackStatus();
                gameObject.SetActive(false);
                nChoice = 0;
            }
        }
        isCloseBtnDown = false;
    }
    
    private void ExecuteDelayedButtonAction()
    {
        if (clickedChoiceIndex < 0)
            return;
            
        // Handle TR1_Yose2_Pass status (new confirm window after format)
        if (csGlobal.nStatus == csGlobal.TR1_Yose2_Pass)
        {
            if (nDlgType == csGlobal.PRSAVE || nDlgType == csGlobal.FORMAT || nDlgType == csGlobal.CONFIRM)
            {
                int choice = clickedChoiceIndex;
                clickedChoiceIndex = -1;
                nChoice = choice;
                
                // Close the window (same as keyboard A button)
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                csGlobal.SetStatus(nStatus);
                isPressSpace = false;
                nResultChoice = nChoice;
                nChoice = 0;
                gameObject.SetActive(false);
                
                if (nDlgType == csGlobal.PRBRANCH)
                {
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogBranch", nResultChoice);
                }
                else if (nDlgType == csGlobal.PRSAVE)
                {
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogSave", nResultChoice);
                }
                else if (nDlgType == csGlobal.FORMAT)
                {
                    nResultChoice = 1;
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogFormat", nResultChoice);
                }
                else
                {
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialog", nResultChoice);
                }
                return;
            }
        }
            
        int choice2 = clickedChoiceIndex;
        clickedChoiceIndex = -1;
        nChoice = choice2;
        OnClickButton();
    }
    
    //FirstSun
    private void OnMouseUp(Vector2 pos)
    {
        //Debug.Log("csGlobal.nStatus: " + csGlobal.nStatus);
        //Debug.Log("nDlgType: " + nDlgType);
        if (csGlobal.nStatus != csGlobal.TR1_Yose2_Pass)
        {
            if (nDlgType == csGlobal.CONFIRM)//csc add
            {
                if (csGlobal.isMouseInTexture(pos, 372, 292, csGlobal.instance.txMenuBtn1))
                {
                    csGlobal.SoundEffect(csGlobal.SOUND_SET);
                    csGlobal.SetStatus(nStatus);
                    //isPressSpace = false;
                    //nResultChoice = nChoice;
                    //nChoice = 0;
                    //gameObject.SetActive(false);
                    //csGlobal.GoBackStatus();
                    gameObject.SetActive(false);
                    nChoice = 0;
                    return;
                }
                
            }
            else if (nDlgType == csGlobal.BRANCH)
            {
                if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 0;
                    OnClickButton();
                }
                else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 1;
                    OnClickButton();
                }
            }
            else if (nDlgType == csGlobal.PRBRANCH)
            {
                if (csGlobal.isMouseInTexture(pos, 372, 241, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 0;
                    OnClickButton();
                }
                else if (csGlobal.isMouseInTexture(pos, 372, 312, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 1;
                    OnClickButton();
                }
                else if (csGlobal.isMouseInTexture(pos, 372, 383, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 2;
                    OnClickButton();
                }
            }
            else if (nDlgType == csGlobal.PRSAVE)
            {
                if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 0;
                    OnClickButton();
                }
                else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 1;
                    OnClickButton();
                }
            }
            else if (nDlgType == csGlobal.EXBRANCH)
            {
                if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 0;
                    OnClickButton();
                }
                else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 1;
                    OnClickButton();
                }
            }
            else if (nDlgType == csGlobal.FORMAT)
            {
                if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 0;
                    OnClickButton();
                }
                else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
                {
                    nChoice = 1;
                    OnClickButton();
                }
            }
        }
        else
        {
            if (csGlobal.isMouseInTexture(pos, 372, 292, csGlobal.instance.txMenuBtn1))
            {
                //Debug.Log("Save1");
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                csGlobal.SetStatus(nStatus);
                isPressSpace = false;
                nResultChoice = nChoice;
                nChoice = 0;
                gameObject.SetActive(false);
               
                if (nDlgType == csGlobal.PRBRANCH)
                {
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogBranch", nResultChoice);
                }
                else if (nDlgType == csGlobal.PRSAVE)
                {
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogSave", nResultChoice);
                }
                else if (nDlgType == csGlobal.FORMAT)
                {
                    nResultChoice = 1;
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialogFormat", nResultChoice);
                }
                else
                {
                    if (eventReceiver != null)
                        eventReceiver.SendMessage("OnDestroyDialog", nResultChoice);
                }
            }
        }

        if (nDlgType == csGlobal.PRBRANCH || nDlgType == csGlobal.EXBRANCH || nDlgType == csGlobal.BRANCH
            || nDlgType == csGlobal.PRSAVE)
        {
            if ((isCloseBtnDown && csGlobal.isMouseInTexture(pos, 800, 60, txBtnClose)) || !csGlobal.isMouseInTexture(pos, 131, 65, txWindow))
            {
                if (csGlobal.nStatus != csGlobal.TR1_Yose2_Pass)
                {
                    csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
                    csGlobal.GoBackStatus();
                    gameObject.SetActive(false);
                    nChoice = 0;
                }
                else
                {

                }
            }
        }
        isCloseBtnDown = false;
    }
    //FirstSun
    private void OnMouseDown(Vector2 pos)
    {
        //Debug.Log("nDlgType:          " + nDlgType);
        //Debug.Log("csGlobal.nStatus:          " + csGlobal.nStatus);

        if (csGlobal.nStatus == csGlobal.TR1_Yose2_Pass)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 292, csGlobal.instance.txMenuBtn1))
            {
                //nChoice = 0;
            }
            return;
        }
        if (nDlgType == csGlobal.CONFIRM)//csc add
        {
            if (csGlobal.isMouseInTexture(pos, 372, 292, csGlobal.instance.txMenuBtn1))
            {
                //nChoice = 0;
            }
            return;
        }
        if (nDlgType == csGlobal.BRANCH)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
                nChoice = 0;
            else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
                nChoice = 1;
        }
        if (nDlgType == csGlobal.FORMAT)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
                nChoice = 0;
            else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
                nChoice = 1;
        }
        if (nDlgType == csGlobal.EXBRANCH)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
            {
                nChoice = 0;
            }
            else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
            {
                nChoice = 1;
            }
        }
        if (nDlgType == csGlobal.PRBRANCH)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 241, csGlobal.instance.txMenuBtn1))
            {
                nChoice = 0;
            }else if (csGlobal.isMouseInTexture(pos, 372, 312, csGlobal.instance.txMenuBtn1))
            {
                nChoice = 1;
            }else if (csGlobal.isMouseInTexture(pos, 372, 383, csGlobal.instance.txMenuBtn1))
            {
                nChoice = 2;
            }
        }
        if (nDlgType == csGlobal.PRSAVE)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 265, csGlobal.instance.txMenuBtn1))
            {
                nChoice = 0;
            }
            else if (csGlobal.isMouseInTexture(pos, 372, 353, csGlobal.instance.txMenuBtn1))
            {
                nChoice = 1;
            }
        }
        //Main Buttons
        if (nDlgType == csGlobal.PRBRANCH || nDlgType == csGlobal.EXBRANCH || nDlgType == csGlobal.BRANCH
            || nDlgType == csGlobal.PRSAVE)
        {
            if (csGlobal.isMouseInTexture(pos, 800, 60, txBtnClose))
                isCloseBtnDown = true;
        }
        
    }
}
