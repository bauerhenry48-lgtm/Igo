using UnityEngine;
using System.Collections;
using IgoGame;
public class csOptionDlg : MonoBehaviour {
	public GameObject guideObj;

    Texture txBackground;
    Texture txWindow;
    Texture txConfirm;
    Texture txBtnBGM;
    Texture txBtnSE;
    Texture txBtnFocus;
    Texture txBtnSelectedOn;
    Texture txBtnSelectedOff;
    Texture txBtnOn;
    Texture txBtnOff;
    Texture txConfirm9;
    Texture txYes;
    Texture txBtnYesFocus;
    Rect rcBg;
    Rect rcWin;
    Rect rcConfirm;
    Rect rcBtnBGM;
    Rect rcBtnSE;
    //Rect rcBtnFocus;
    Rect rcBtnBGMOn;
    Rect rcBtnBGMOff;
    Rect rcBtnSEOn;
    Rect rcBtnSEOff;

    bool isSelectedBGM = true;
    bool isBGMOn = true, isSEOn = true;
    bool isPressSpace = false;

    //csc
    Texture txBtnClose;
    Texture txBtnCloseFocuse;
    Texture txBtnOK;
    Texture txBtn1;
    Texture txBtnFocus1;
    bool isOKBtnDown = false;
    bool isYesBtnDown = false;
    bool isCloseBtnDown = false;

    // Use this for initialization
    void Start () {
        LoadResources();
        InitializeGame();
	}
    private void OnEnable()
    {
        isPressSpace = false;//csc add

    }
    //FirstSun
    private void OnMouseUp(Vector2 pos)
    {
        if (csGlobal.nStatus == csGlobal.B1_Option)
        {
            if (csGlobal.isMouseInTexture(pos, 432, 269, txBtnSelectedOn))
            {
                isBGMOn = true;
                csGlobal.m_bBGM = isBGMOn;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            }
            else if (csGlobal.isMouseInTexture(pos, 577, 269, txBtnOff))
            {
                isBGMOn = false;
                csGlobal.m_bBGM = isBGMOn;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            }
            else if (csGlobal.isMouseInTexture(pos, 432, 341, txBtnSelectedOn))
            {
                isSEOn = true;
                csGlobal.m_bSE = isSEOn;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            }
            else if (csGlobal.isMouseInTexture(pos, 577, 341, txBtnOff))
            {
                isSEOn = false;
                csGlobal.m_bSE = isSEOn;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            }

            if (isOKBtnDown && csGlobal.isMouseInTexture(pos, 415, 408, txBtn1))
            {
                isPressSpace = true;
                csGlobal.SetStatus(csGlobal.TR1_Yose2_Pass);
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
            }
            if ((isCloseBtnDown && csGlobal.isMouseInTexture(pos, 800, 60, txBtnClose))|| !csGlobal.isMouseInTexture(pos, 131, 65, txWindow))
            {
                csGlobal.m_bSE = csGlobal.m_bOriSE;
                csGlobal.m_bBGM = csGlobal.m_bOriBGM;
                isBGMOn = csGlobal.m_bBGM;
                isSEOn = csGlobal.m_bSE;
                csGlobal.SetStatus(csGlobal.B1_TitleScene);// csGlobal.GoBackStatus();
                csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
                gameObject.SetActive(false);
            }
        }
        else if (csGlobal.nStatus == csGlobal.TR1_Yose2_Pass)
        {
            if (isYesBtnDown && csGlobal.isMouseInTexture(pos, 372, 292, txBtnYesFocus))
            {
                //isPressSpace = false;//csc remove
                // csGlobal.SetStatus(csGlobal.B1_TitleScene);
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                csGlobal.m_bSE = isSEOn;
                csGlobal.m_bBGM = isBGMOn;
                // gameObject.SetActive(false);

                csGlobal.AutoSaveGameData();
                StartCoroutine("FormatAutoSaving");
            }
        }
        isOKBtnDown = false;
        isYesBtnDown = false;
        isCloseBtnDown = false;
        //if (isBGMOn == true)
        //{
        //    csGlobal.MyDrawTexture(432, 269, txBtnSelectedOn); //GUI.DrawTexture(rcBtnBGMOn, txBtnSelectedOn);
        //    csGlobal.MyDrawTexture(577, 269, txBtnOff); //GUI.DrawTexture(rcBtnBGMOff, txBtnOff);
        //}
        //if (isSEOn == true)
        //{
        //    csGlobal.MyDrawTexture(432, 341, txBtnSelectedOn); //GUI.DrawTexture(rcBtnSEOn, txBtnSelectedOn);
        //    csGlobal.MyDrawTexture(577, 341, txBtnOff); //GUI.DrawTexture(rcBtnSEOff, txBtnOff);
        //}
    }
    //FirstSun
    private void OnMouseDown(Vector2 pos)
    {

        if (isPressSpace == true)
        {
            if (csGlobal.isMouseInTexture(pos, 372, 292, txBtnYesFocus))
            {
                isYesBtnDown = true;
            }
        }
        else if (csGlobal.isMouseInTexture(pos, 415, 408, txBtn1))
        {
            isOKBtnDown = true;
        }
        else if (csGlobal.isMouseInTexture(pos, 800, 60, txBtnClose))
        {
            isCloseBtnDown = true;
        }
    }
    // Update is called once per frame
    void Update()
    { 
        if (csSaveData.instance.getIsAutoSaving ())
			return;

        //FirstSun
        //if (Input.GetMouseButtonDown(0))
        //    OnMouseDown(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        //if (Input.GetMouseButtonUp(0))
        //    OnMouseUp(new Vector2(Input.mousePosition.x, Input.mousePosition.y));

        if (csGlobal.nStatus == csGlobal.B1_Option) {
            if (InputManager.Instance.IsTrigger(BTN.UP) || InputManager.Instance.IsTrigger(BTN.DOWN)
                || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
                || InputManager.Instance.IsTrigger(BTN.PD_R_UP)
                || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
                || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
            {
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                isSelectedBGM = !isSelectedBGM;
            }

            if (InputManager.Instance.IsTrigger(BTN.LEFT) || InputManager.Instance.IsTrigger(BTN.RIGHT)
                || InputManager.Instance.IsTrigger(BTN.PD_L_LEFT)
                || InputManager.Instance.IsTrigger(BTN.PD_R_LEFT)
                || InputManager.Instance.IsTrigger(BTN.PD_L_RIGHT)
                || InputManager.Instance.IsTrigger(BTN.PD_R_RIGHT))
            {
                if (isSelectedBGM)
                {
                    isBGMOn = !isBGMOn;
                    csGlobal.m_bBGM = isBGMOn;
                }
                else
                {
                    isSEOn = !isSEOn;
                    csGlobal.m_bSE = isSEOn;
                }
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            }

            if (InputManager.Instance.IsTrigger(BTN.B))
            {
                csGlobal.m_bSE = csGlobal.m_bOriSE;
                csGlobal.m_bBGM = csGlobal.m_bOriBGM;
                isBGMOn = csGlobal.m_bBGM;
                isSEOn = csGlobal.m_bSE;
				csGlobal.SetStatus(csGlobal.B1_TitleScene);// csGlobal.GoBackStatus();
                csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
                gameObject.SetActive(false);

            }

            if (InputManager.Instance.IsTrigger(BTN.A))
            {
                isPressSpace = true;
                csGlobal.SetStatus(csGlobal.TR1_Yose2_Pass);
                csGlobal.SoundEffect(csGlobal.SOUND_SET);

				return;
				/*
                csGlobal.GoBackStatus();
                csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
                csGlobal.m_bSE = isSEOn;
                csGlobal.m_bBGM = isBGMOn;
                gameObject.SetActive(false);
                */
            }
        }
        if (csGlobal.nStatus == csGlobal.TR1_Yose2_Pass)
        {
            if (InputManager.Instance.IsTrigger(BTN.A))
            {
                //isPressSpace = false;
                // csGlobal.SetStatus(csGlobal.B1_TitleScene);
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                csGlobal.m_bSE = isSEOn;
                csGlobal.m_bBGM = isBGMOn;
				// gameObject.SetActive(false);

				csGlobal.AutoSaveGameData();
				StartCoroutine("FormatAutoSaving");
            }
        }
	}

    void OnGUI()
    {

        GUI.depth = 1;
        csGlobal.MyDrawTexture(0, 0, txBackground);// GUI.DrawTexture(rcBg, txBackground);
        csGlobal.MyDrawTexture(131, 65, txWindow);//GUI.DrawTexture(rcWin, txWindow);

        if (isPressSpace == true)
        {
            csGlobal.MyDrawTexture(179, 132, txConfirm9);
            csGlobal.MyDrawTexture(372, 292, txBtnYesFocus);
            csGlobal.MyDrawTexture(372, 292, txYes);
            return;
        }
        csGlobal.MyDrawTexture(179, 132, txConfirm);//GUI.DrawTexture(rcConfirm, txConfirm);
        if (isSelectedBGM == true)
            csGlobal.MyDrawTexture(216, 253, txBtnFocus);//GUI.DrawTexture(rcBtnBGM, txBtnFocus);
        else
            csGlobal.MyDrawTexture(216, 326, txBtnFocus);//GUI.DrawTexture(rcBtnSE, txBtnFocus);

        csGlobal.MyDrawTexture(216, 253, txBtnBGM);//GUI.DrawTexture(rcBtnBGM, txBtnBGM);
        csGlobal.MyDrawTexture(216, 326, txBtnSE);//GUI.DrawTexture(rcBtnSE, txBtnSE);
        if (isBGMOn == true)
        {
            csGlobal.MyDrawTexture(432, 269, txBtnSelectedOn); //GUI.DrawTexture(rcBtnBGMOn, txBtnSelectedOn);
            csGlobal.MyDrawTexture(577, 269, txBtnOff); //GUI.DrawTexture(rcBtnBGMOff, txBtnOff);
        }
        else
        {
            csGlobal.MyDrawTexture(432, 269, txBtnOn); //GUI.DrawTexture(rcBtnBGMOn, txBtnOn);
            csGlobal.MyDrawTexture(577, 269, txBtnSelectedOff); //GUI.DrawTexture(rcBtnBGMOff, txBtnSelectedOff);
        }
        if (isSEOn == true)
        {
            csGlobal.MyDrawTexture(432, 341, txBtnSelectedOn); //GUI.DrawTexture(rcBtnSEOn, txBtnSelectedOn);
            csGlobal.MyDrawTexture(577, 341, txBtnOff); //GUI.DrawTexture(rcBtnSEOff, txBtnOff);
        }
        else
        {
            csGlobal.MyDrawTexture(432, 341, txBtnOn); //GUI.DrawTexture(rcBtnSEOn, txBtnOn);
            csGlobal.MyDrawTexture(577, 341, txBtnSelectedOff); //GUI.DrawTexture(rcBtnSEOff, txBtnSelectedOff);
        }
        //csc add
        //if (isOKBtnDown)
        //    csGlobal.MyDrawTexture(415, 408, txBtnFocus1);
        //else
        //    csGlobal.MyDrawTexture(415, 408, txBtn1);
        //csGlobal.MyDrawTexture(415, 408, txBtnOK);

        //if (isCloseBtnDown)
        //    csGlobal.MyDrawTexture(800, 60, txBtnCloseFocuse);
        //else
        //    csGlobal.MyDrawTexture(800, 60, txBtnClose);
    }

    void LoadResources()
    {
        txBackground = Resources.Load<Texture>("PNG/menu/menu_window_2");
        txWindow = Resources.Load<Texture>("PNG/menu/menu_window_1");
        txConfirm = Resources.Load<Texture>("PNG/menu/menu_confirm_6");
        txBtnBGM = Resources.Load<Texture>("PNG/menu/menu_option_bgm");
        txBtnSE = Resources.Load<Texture>("PNG/menu/menu_option_se");
        txBtnFocus = Resources.Load<Texture>("PNG/menu/menu_btn_focus");
        txBtnOn = Resources.Load<Texture>("PNG/menu/menu_option_on_1");
        txBtnOff = Resources.Load<Texture>("PNG/menu/menu_option_off_1");
        txBtnSelectedOn = Resources.Load<Texture>("PNG/menu/menu_option_on_2");
        txBtnSelectedOff = Resources.Load<Texture>("PNG/menu/menu_option_off_2");
        txConfirm9 = Resources.Load<Texture>("PNG/menu/menu_confirm_9");
        txYes = Resources.Load<Texture>("PNG/menu/menu_btn_choice_6");
        txBtnYesFocus = Resources.Load<Texture>("PNG/menu/menu_btn_2");
        rcBg        = new Rect(csGlobal.scaleW * 0,     csGlobal.scaleH * 0,    csGlobal.scaleW * txBackground.width,   csGlobal.scaleH * txBackground.height);
        rcWin       = new Rect(csGlobal.scaleW * 131,   csGlobal.scaleH * 65,   csGlobal.scaleW * txWindow.width,   csGlobal.scaleH * txWindow.height);
        rcConfirm   = new Rect(csGlobal.scaleW * 179, csGlobal.scaleH * 132, csGlobal.scaleW * txConfirm.width, csGlobal.scaleH * txConfirm.height);
        rcBtnBGM = new Rect(csGlobal.scaleW * 216, csGlobal.scaleH * 253, csGlobal.scaleW * txBtnBGM.width, csGlobal.scaleH * txBtnBGM.height);
        rcBtnSE = new Rect(csGlobal.scaleW * 216, csGlobal.scaleH * 326, csGlobal.scaleW * txBtnSE.width, csGlobal.scaleH * txBtnSE.height);
        rcBtnBGMOn = new Rect(csGlobal.scaleW * 432, csGlobal.scaleH * 269, csGlobal.scaleW * txBtnOn.width, csGlobal.scaleH * txBtnOn.height);
        rcBtnBGMOff = new Rect(csGlobal.scaleW * 577, csGlobal.scaleH * 269, csGlobal.scaleW * txBtnOff.width, csGlobal.scaleH * txBtnOff.height);
        rcBtnSEOn = new Rect(csGlobal.scaleW * 432, csGlobal.scaleH * 341, csGlobal.scaleW * txBtnOn.width, csGlobal.scaleH * txBtnOn.height);
        rcBtnSEOff = new Rect(csGlobal.scaleW * 577, csGlobal.scaleH * 341, csGlobal.scaleW * txBtnOn.width, csGlobal.scaleH * txBtnOn.height);

        txBtn1 = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn");
        txBtnFocus1 = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_cursor");
        txBtnOK = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_OK");
        txBtnClose = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Cancel");
        txBtnCloseFocuse = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Cancel_cursor");

    }

    void InitializeGame()
    {
        isSelectedBGM = true;
        isBGMOn = csGlobal.m_bBGM;
        isSEOn = csGlobal.m_bSE;
    }

	public IEnumerator FormatAutoSaving()
	{
		//save
		csGlobal.SetStatus(csGlobal.Being_Save);
		csGuide guide = guideObj.GetComponent<csGuide>();
		guide.SetTimer_Save ();
		bool oldVisible = guide.IsVisible();
		guide.MakeVisible(true);
		do
		{
			yield return new WaitForSeconds(0.5f);
		}
		while( csSaveData.instance.getIsAutoSaving() );

		guide.PressSelectButton();
		yield return new WaitForSeconds(0.5f);

		guide.MakeVisible(oldVisible);
		csGlobal.SetStatus(csGlobal.B1_TitleScene);

		gameObject.SetActive(false);
	}
}
