using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using IgoGame;
public class csTitle : KeyEventHandler
{
    public GameObject BgAudioSource;
    public AudioClip BgAudioClip;
    public GameObject optionDlg = null;
    public GameObject MainMenu;
    public GameObject B3;

    Texture txRoom;
    Texture txChara;
    Texture txCopyright;
    Texture txCharaEye1;
    Texture txCharaEye2;
    Texture txBtnInRoom;
    Texture txBtnBeginner;
    Texture txBtnMiddle;
    Texture txBtnOption;
    Texture txBtn;
    Texture txBtnFocus;
    Texture txBtn_c;
    Texture txBtnFocus_c;
    Texture txBeginner;
    Texture[] txBeginnerState = new Texture[2];
    Texture txDxBtn;
    Texture txDxBtnFocus;
    bool isDxBtnDown = false;
    
    // Mouse hover and click tracking
    int hoveredButtonIndex = -1; // -1 means no button is hovered, 0-3 for main buttons
    int clickedButtonIndex = -1; // -1 means no button is clicked
    float clickTime = 0f; // Time when button was clicked

    Rect rcRoom;
    Rect rcChara;
    Rect rcCopyright;
    Rect rcCharaEye;
    Rect rcBtnInRoom;
    Rect rcBtnBeginner;
    Rect rcBtnMiddle;
    Rect rcBtnOption;

    Color color;

    float lastTime;
    float width, height;
    int nChoice = 0;
    float pressTime;
    float responseTime;
    bool isPressB3 = false;
    public bool isWaitingIn;
    //when go to baduk scene
    public GameObject guideObj;//csc add
    public bool isAutoSaving = false;
    Texture2D m_textureGuideBar;
    Texture2D m_textureGuideLoading;
    Texture2D m_textureGuideBStone;
    Texture2D m_textureGuideWStone;
    Rect rcDraw;
    int m_nTimer_Load = 0;
    float s_width, s_height;
    float s_scale;
    float s_left, s_upper;

    void Awake() {
		
    }
	// Use this for initialization
	void Start () {
        csGlobal.SetStatus(csGlobal.B1_TitleScene);
        InitializeGame();
        LoadResources();
    }
    public void LoadResources()
    {
        txRoom = Resources.Load<Texture>("PNG/B-1/B1_title_a");
        txChara = Resources.Load<Texture>("PNG/B-1/B1_chara_0");
        txCharaEye1 = Resources.Load<Texture>("PNG/B-1/B1_chara_1");
        txCharaEye2 = Resources.Load<Texture>("PNG/B-1/B1_chara_2");
        txCopyright = Resources.Load<Texture>("PNG/B-1/B1_copyright");
        txBtn = Resources.Load<Texture>("PNG/B-1/B1_btn");
        txBtnFocus = Resources.Load<Texture>("PNG/B-1/B1_btn_cursor");
        txBtnInRoom = Resources.Load<Texture>("PNG/B-1/B1_btn_lv1");
        txBtnBeginner = Resources.Load<Texture>("PNG/B-1/B1_btn_lv2");
        txBtnMiddle = Resources.Load<Texture>("PNG/B-1/B1_btn_lv3");
        txBtnOption = Resources.Load<Texture>("PNG/B-1/B1_btn_option");
        txBtn_c = Resources.Load<Texture>("PNG/B-1/B1_btn_c");
        txBtnFocus_c = Resources.Load<Texture>("PNG/B-1/B1_btn_cursor_c");
        txDxBtn = Resources.Load<Texture>("PNG/B-1/B1_btn_DX");
        txDxBtnFocus = Resources.Load<Texture>("PNG/B-1/B1_btn_DX_cursor");

        int i;
        for (i = 0; i < 2; i++ )
        {
            txBeginnerState[i] = Resources.Load<Texture>("PNG/B-1/b1_bginner_" + (i + 1));
        }
        txBeginner = txBeginnerState[0];

        rcRoom = new Rect(68 * csGlobal.scaleW, 29 * csGlobal.scaleH, txRoom.width * csGlobal.scaleW, txRoom.height * csGlobal.scaleH);
        rcChara = new Rect(655 * csGlobal.scaleW, 33 * csGlobal.scaleH, txChara.width * csGlobal.scaleW, txChara.height * csGlobal.scaleH);
        rcCharaEye = new Rect(737 * csGlobal.scaleW, 149 * csGlobal.scaleH, txCharaEye2.width * csGlobal.scaleW, txCharaEye1.height * csGlobal.scaleH);
        rcCopyright = new Rect(389 * csGlobal.scaleW, 502 * csGlobal.scaleH, txCopyright.width * csGlobal.scaleW, txCopyright.height * csGlobal.scaleH);
        rcBtnInRoom = new Rect(141 * csGlobal.scaleW, 327 * csGlobal.scaleH, txBtnInRoom.width * csGlobal.scaleW, txBtnInRoom.height * csGlobal.scaleH);
        rcBtnBeginner = new Rect(361* csGlobal.scaleW, 327 * csGlobal.scaleH, txBtnBeginner.width * csGlobal.scaleW, txBtnBeginner.height * csGlobal.scaleH);
        rcBtnMiddle = new Rect(141 * csGlobal.scaleW, 395 * csGlobal.scaleH, txBtnMiddle.width * csGlobal.scaleW, txBtnMiddle.height * csGlobal.scaleH);
        rcBtnOption = new Rect(361 * csGlobal.scaleW, 395 * csGlobal.scaleH, txBtnOption.width * csGlobal.scaleW, txBtnOption.height * csGlobal.scaleH);

        m_textureGuideBar = Resources.Load<Texture2D>("PNG/guide/guide_25_p");
        m_textureGuideLoading = Resources.Load<Texture2D>("PNG/guide/guide_load");
        m_textureGuideBStone = Resources.Load<Texture2D>("PNG/guide/guide_saveload_b");
        m_textureGuideWStone = Resources.Load<Texture2D>("PNG/guide/guide_saveload_w");
    }
    public void InitializeGame()
    {
        lastTime = Time.time;
        nChoice = 0;
        color = Color.white;
    }

    //FirstSun
    private void OnMouseUp(Vector2 pos)
    {
        if (csGlobal.isMouseInTexture(pos, 141, 327, txBtn))
        {
            nChoice = 0;
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            OnClickButton();
        }
        else if (csGlobal.isMouseInTexture(pos, 361, 327, txBtn))
        {
            nChoice = 1;
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            OnClickButton();
        }
        else if (csGlobal.isMouseInTexture(pos, 141, 395, txBtn))
        {
            nChoice = 2;
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            OnClickButton();
        }
        else if (csGlobal.isMouseInTexture(pos, 361, 395, txBtn))
        {
            nChoice = 3;
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            OnClickButton();
        }
        else if(isDxBtnDown && csGlobal.isMouseInTexture(pos, 10, 10, txDxBtn))
        {
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");
        }
        //F2 key beginner
        if (csGlobal.isMouseInTexture(pos, 12, 414, txBeginner))
        {
            txBeginner = txBeginnerState[1];
            isPressB3 = true;
            lastTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
        }
        else
        {
            txBeginner = txBeginnerState[0];
        }
        isDxBtnDown = false;

    }
    private void UpdateMouseHover(Vector2 mousePos)
    {
        // Reset hover state
        hoveredButtonIndex = -1;
        
        // Check main buttons (4 buttons)
        if (csGlobal.isMouseInTexture(mousePos, 141, 327, txBtn) || 
            csGlobal.isMouseInTexture(mousePos, 141, 327, txBtnFocus))
        {
            hoveredButtonIndex = 0;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 361, 327, txBtn) || 
                 csGlobal.isMouseInTexture(mousePos, 361, 327, txBtnFocus))
        {
            hoveredButtonIndex = 1;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 141, 395, txBtn) || 
                 csGlobal.isMouseInTexture(mousePos, 141, 395, txBtnFocus))
        {
            hoveredButtonIndex = 2;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 361, 395, txBtn) || 
                 csGlobal.isMouseInTexture(mousePos, 361, 395, txBtnFocus))
        {
            hoveredButtonIndex = 3;
        }
    }
    
    private void HandleMouseDown(Vector2 pos)
    {
        clickedButtonIndex = -1;
        
        // Check main buttons
        if (csGlobal.isMouseInTexture(pos, 141, 327, txBtn) || 
            csGlobal.isMouseInTexture(pos, 141, 327, txBtnFocus))
        {
            clickedButtonIndex = 0;
            clickTime = Time.time;
            return;
        }
        else if (csGlobal.isMouseInTexture(pos, 361, 327, txBtn) || 
                 csGlobal.isMouseInTexture(pos, 361, 327, txBtnFocus))
        {
            clickedButtonIndex = 1;
            clickTime = Time.time;
            return;
        }
        else if (csGlobal.isMouseInTexture(pos, 141, 395, txBtn) || 
                 csGlobal.isMouseInTexture(pos, 141, 395, txBtnFocus))
        {
            clickedButtonIndex = 2;
            clickTime = Time.time;
            return;
        }
        else if (csGlobal.isMouseInTexture(pos, 361, 395, txBtn) || 
                 csGlobal.isMouseInTexture(pos, 361, 395, txBtnFocus))
        {
            clickedButtonIndex = 3;
            clickTime = Time.time;
            return;
        }
        
        // Beginner button (immediate, no delay)
        if (csGlobal.isMouseInTexture(pos, 12, 410, txBeginner))
        {
            txBeginner = txBeginnerState[1];
        }
        // DX button (immediate, no delay)
        else if(csGlobal.isMouseInTexture(pos, 10, 10, txDxBtn))
        {
            isDxBtnDown = true;
        }
    }
    
    private void HandleMouseUp(Vector2 pos)
    {
        // Cancel click if mouse released outside button
        if (clickedButtonIndex >= 0)
        {
            bool stillOverButton = false;
            if (clickedButtonIndex == 0)
                stillOverButton = csGlobal.isMouseInTexture(pos, 141, 327, txBtn) || 
                                 csGlobal.isMouseInTexture(pos, 141, 327, txBtnFocus);
            else if (clickedButtonIndex == 1)
                stillOverButton = csGlobal.isMouseInTexture(pos, 361, 327, txBtn) || 
                                 csGlobal.isMouseInTexture(pos, 361, 327, txBtnFocus);
            else if (clickedButtonIndex == 2)
                stillOverButton = csGlobal.isMouseInTexture(pos, 141, 395, txBtn) || 
                                 csGlobal.isMouseInTexture(pos, 141, 395, txBtnFocus);
            else if (clickedButtonIndex == 3)
                stillOverButton = csGlobal.isMouseInTexture(pos, 361, 395, txBtn) || 
                                 csGlobal.isMouseInTexture(pos, 361, 395, txBtnFocus);
            
            if (!stillOverButton)
            {
                clickedButtonIndex = -1;
                clickTime = 0f;
            }
        }
        
        // Handle DX button (immediate)
        if(isDxBtnDown && csGlobal.isMouseInTexture(pos, 10, 10, txDxBtn))
        {
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");
        }
        // Handle beginner button (immediate)
        if (csGlobal.isMouseInTexture(pos, 12, 414, txBeginner))
        {
            txBeginner = txBeginnerState[1];
            isPressB3 = true;
            lastTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
        }
        else
        {
            txBeginner = txBeginnerState[0];
        }
        isDxBtnDown = false;
    }
    
    private void ExecuteDelayedButtonAction()
    {
        if (clickedButtonIndex < 0)
            return;
            
        int choice = clickedButtonIndex;
        clickedButtonIndex = -1;
        nChoice = choice;
        csGlobal.SoundEffect(csGlobal.SOUND_SET);
        OnClickButton();
    }
    
    //FirstSun
    private void OnMouseDown(Vector2 pos)
    {
        //Debug.Log("Mouse Title");

        if (csGlobal.isMouseInTexture(pos, 141, 327, txBtn))
            nChoice = 0;
        else if (csGlobal.isMouseInTexture(pos, 361, 327, txBtn))
            nChoice = 1;
        else if (csGlobal.isMouseInTexture(pos, 141, 395, txBtn))
            nChoice = 2;
        else if (csGlobal.isMouseInTexture(pos, 361, 395, txBtn))
            nChoice = 3;
        else if (csGlobal.isMouseInTexture(pos, 12, 410, txBeginner))
        {
            txBeginner = txBeginnerState[1];
        }else if(csGlobal.isMouseInTexture(pos, 10, 10, txDxBtn))
        {
            isDxBtnDown = true;
        }
    }
    // Update is called once per frame

    void Update () {

        if (isAutoSaving)
        {
            return;
        }

        width = Screen.width;
		height = Screen.height;
		csGlobal.scaleW = width / 960;  // width / 1920;
        csGlobal.scaleH = height / 540;  // height / 1080;  544
        if (csGlobal.scaleW < csGlobal.scaleH)
		{
			csGlobal.scaleH = csGlobal.scaleW;
			csGlobal.left = 0;
            csGlobal.upper = (height - 540 * csGlobal.scaleW) / 2;//544
            //csGlobal.upper = (height - 1080 * csGlobal.scaleW) / 2;
        }
		else
		{
            
			csGlobal.scaleW = csGlobal.scaleH;
			csGlobal.upper = 0;
			csGlobal.left = (width - 960 * csGlobal.scaleH) / 2;
            //csGlobal.left = (width - 1920 * csGlobal.scaleH) / 2;
        }


        if (csGlobal.m_bBGM == true)
        {
            
            if (BgAudioSource.GetComponent<AudioSource>().clip != BgAudioClip)
            {
                BgAudioSource.GetComponent<AudioSource>().clip = BgAudioClip;
                BgAudioSource.GetComponent<AudioSource>().Play();
            }
            else if (BgAudioSource.GetComponent<AudioSource>().isPlaying == false)
                BgAudioSource.GetComponent<AudioSource>().Play();

            //if (transform.GetComponent<AudioSource>().isPlaying == false)
            //    transform.GetComponent<AudioSource>().Play();
        }
        else
        {
            BgAudioSource.GetComponent<AudioSource>().Stop();

            //transform.GetComponent<AudioSource>().Stop();
        }
        if (csGlobal.isWaitingOut == true)
        {
            csGlobal.colorOut.a = (csGlobal.inverval_SceneJump - (Time.time - csGlobal.lastTime)) / (csGlobal.inverval_SceneJump);
            return;
        }
        if (csGlobal.isWaitingIn == true)
        {
            csGlobal.colorOut.a = (Time.time - csGlobal.lastTime) / (csGlobal.inverval_SceneJump);
			if (csGlobal.colorOut.a > 1) {
				csGlobal.colorOut.a = 1.0f;
				csGlobal.isWaitingIn = false;
			}
            return;
        }
        if (optionDlg.activeSelf == false)
        {
#if TEST_MODE
            if (Input.GetKeyDown(csKeyCode.KEY_L1))
            {
                responseTime = Time.time;

            }
            if (Input.GetKey(csKeyCode.KEY_L1))
            {
                if (Time.time - responseTime < 1 || Time.time - responseTime > 1.5)
                    return;
                responseTime = Time.time;
                AllCheckProblemAnsTheme();
            }

            if (Input.GetKeyDown(csKeyCode.KEY_R1))
            {
                responseTime = Time.time;
            }
            if (Input.GetKey(csKeyCode.KEY_R1))
            {
                if (Time.time - responseTime < 1 || Time.time - responseTime > 2)
                    return;
                responseTime = Time.time;
                csGlobal.ResetProblemHistory();
                csGlobal.ResetThemeHistory();
            }
			if (Input.GetKeyDown(csKeyCode.KEY_SQUARE))
			{
				SetSaveDataForCheckTrophy ();
			}
#endif
            //CheckKeyEvent();
            //FirstSun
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


            if (InputManager.Instance.IsTrigger(BTN.RIGHT)
                || InputManager.Instance.IsTrigger(BTN.PD_L_RIGHT)
                || InputManager.Instance.IsTrigger(BTN.PD_R_RIGHT))
            {
                pressTime = Time.time;
                responseTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                nChoice++;
                if (nChoice == 4)
                    nChoice = 0;
            }
            if (InputManager.Instance.IsHold(BTN.RIGHT) 
                || InputManager.Instance.IsHold(BTN.PD_L_RIGHT)
                || InputManager.Instance.IsHold(BTN.PD_R_RIGHT))
            {
                if (Time.time - pressTime < csGlobal.downReadyInterval)
                    return;
                if (Time.time - responseTime < csGlobal.responseInterval)
                    return;
                responseTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                nChoice++;
                if (nChoice == 4)
                    nChoice = 0;
            }

            if (InputManager.Instance.IsTrigger(BTN.LEFT)
                || InputManager.Instance.IsTrigger(BTN.PD_L_LEFT)
                || InputManager.Instance.IsTrigger(BTN.PD_R_LEFT))
            {
                pressTime = Time.time;
                responseTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                nChoice--;
                if (nChoice == -1)
                    nChoice = 3;
            }
            if (InputManager.Instance.IsHold(BTN.LEFT)
                || InputManager.Instance.IsHold(BTN.PD_L_LEFT)
                || InputManager.Instance.IsHold(BTN.PD_R_LEFT))
            {
                if (Time.time - pressTime < csGlobal.downReadyInterval)
                    return;
                if (Time.time - responseTime < csGlobal.responseInterval)
                    return;
                responseTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                nChoice--;
                if (nChoice == -1)
                    nChoice = 3;
            }
            if (InputManager.Instance.IsTrigger(BTN.UP) || InputManager.Instance.IsTrigger(BTN.DOWN) 
                || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
                || InputManager.Instance.IsTrigger(BTN.PD_R_UP)
                || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
                || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
            {
                pressTime = Time.time;
                responseTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                nChoice += 2;
                if (nChoice > 3)
                    nChoice -= 4;
            }
            if (InputManager.Instance.IsHold(BTN.UP) || InputManager.Instance.IsHold(BTN.DOWN) 
                || InputManager.Instance.IsHold(BTN.PD_L_UP)
                || InputManager.Instance.IsHold(BTN.PD_R_UP)
                || InputManager.Instance.IsHold(BTN.PD_L_DOWN)
                || InputManager.Instance.IsHold(BTN.PD_R_DOWN))
            {
                if (Time.time - pressTime < csGlobal.downReadyInterval)
                    return;
                if (Time.time - responseTime < csGlobal.responseInterval)
                    return;
                responseTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                nChoice += 2;
                if (nChoice > 3)
                    nChoice -= 4;
            }
            if (InputManager.Instance.IsTrigger(BTN.A))
            {
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                OnClickButton();
            }
            if (InputManager.Instance.IsTrigger(BTN.X))
            {
                txBeginner = txBeginnerState[1];
                isPressB3 = true;
                lastTime = Time.time;
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
            }
            if (InputManager.Instance.IsTrigger(BTN.B))
            {
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                StartCoroutine("DisplayLoadingScreen");//csc add

                //UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");
            }
            /*
			if (Input.GetKeyDown(csKeyCode.KEY_SQUARE))
			{
				csGlobal.ListDeleteGameData();
			}
			*/
            if (isPressB3 == true)
            {
                
                if (Time.time - lastTime > 0.2f)
                {
                    txBeginner = txBeginnerState[0];
                }
                if (Time.time - lastTime > 0.3f){
                    lastTime = Time.time;
                    isPressB3 = false;
                    GotoB3();
                }
            }
        }
    }
    void GotoB3()
    {
        csGlobal.SetStatus(csGlobal.B3_Beginner);
		csGlobal.SetFormatStatus_B3_Beginner (csGlobal.m_bFormat);
        csGlobal.GotoScene(gameObject, B3);
    }
    void OnClickButton()
    {
		// csGlobal.SetTrophy(csGlobal.TROPHY_WELCOME);
        switch (nChoice)
        {
            case 3:
                csGlobal.SetStatus(csGlobal.B1_Option);
                csGlobal.m_bOriBGM = csGlobal.m_bBGM;
                csGlobal.m_bOriSE = csGlobal.m_bSE;
                optionDlg.SetActive(true);
                break;
            default:
                GotoMainMenu();
                
                break;
        }
    }
    void GotoMainMenu()
    {
        csGlobal.m_pyon = nChoice;
        MainMenu.GetComponent<csMenuScroll>().InitializeGame();
        csGlobal.GotoScene(gameObject, MainMenu);

    }
    void OnGUI()
    {
        if (isAutoSaving)
        {
            DrawGuideLoading();

            return;
        }
        GUI.depth = 2;

        GUI.color = csGlobal.colorOut;
        
        // csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground);
        csGlobal.MyDrawTexture(68, 29, txRoom);//GUI.DrawTexture(rcRoom, txRoom);
        csGlobal.MyDrawTexture(655, 37, txChara);//GUI.DrawTexture(rcChara, txChara);//csc change33
        csGlobal.MyDrawTexture(389, 498, txCopyright);// GUI.DrawTexture(rcCopyright, txCopyright);
        csGlobal.MyDrawTexture(12, 410, txBeginner);
        // Draw buttons with hover/click support
        // Priority: Click (normal) > Hover (focus) > Keyboard selection (focus) > Normal
        for (int i = 0; i < 4; i++)
        {
            bool isCompleted = csGlobal.IsCompletedPyon(i);
            Texture normalTex = isCompleted ? txBtn_c : txBtn;
            Texture focusTex = isCompleted ? txBtnFocus_c : txBtnFocus;
            
            int x = (i % 2 == 0) ? 141 : 361;
            int y = (i < 2) ? 327 : 395;
            
            // Determine which texture to use
            if (clickedButtonIndex == i)
            {
                // Show normal texture when clicked
                csGlobal.MyDrawTexture(x, y, normalTex);
            }
            else if (hoveredButtonIndex == i || (nChoice == i && hoveredButtonIndex < 0))
            {
                // Show focus texture when hovered or keyboard selected (if not hovered)
                csGlobal.MyDrawTexture(x, y, focusTex);
            }
            else
            {
                // Show normal texture otherwise
                csGlobal.MyDrawTexture(x, y, normalTex);
            }
        }

        csGlobal.MyDrawTexture(141, 327, txBtnInRoom);//GUI.DrawTexture(rcBtnInRoom, txBtnInRoom);
        csGlobal.MyDrawTexture(361, 327, txBtnBeginner);//GUI.DrawTexture(rcBtnBeginner, txBtnBeginner);
        csGlobal.MyDrawTexture(141, 395, txBtnMiddle);//GUI.DrawTexture(rcBtnMiddle, txBtnMiddle);
        csGlobal.MyDrawTexture(361, 395, txBtnOption);//GUI.DrawTexture(rcBtnOption, txBtnOption);

        int eye = Time.frameCount % 240;
        if (eye < 100)
        {

        }
        else if (eye < 110)
        {
            //csGlobal.MyDrawTexture(737, 149, txCharaEye1);//GUI.DrawTexture(rcCharaEye, txCharaEye1);
        }
        else if (eye < 230)
        {
            
        }
        else
        {
            csGlobal.MyDrawTexture(737, 152, txCharaEye2);//GUI.DrawTexture(rcCharaEye, txCharaEye2);//csc change 149
        }
        if (isDxBtnDown)
            csGlobal.MyDrawTexture(10, 10, txDxBtnFocus);
        else
            csGlobal.MyDrawTexture(10, 10, txDxBtn);

    }

#if TEST_MODE
	void AllCheckProblemAnsTheme()
	{
		int i, j, k, l;
		for (j = 0; j < csCommon.JANG_MAX; j++)
		{
			for (k = 0; k < csCommon.KWON_MAX; k++)
			{
				for (l = 0; l < csCommon.PYON_MAX; l++)
				{
					csCommon.instance.m_byTheme[l, k, j] = 1;
				}
			}
		}
		for (i = 0; i < 200; i++)
			for (j = 0; j < csCommon.JANG_MAX; j++)
				for (k = 0; k < csCommon.KWON_MAX; k++)
					for (l = 0; l < csCommon.PYON_MAX; l++)
						csCommon.instance.m_byProblem[l].data[ k, j, i] = 1;

		csGlobal.CheckTrophyInfo();
	}

	void SetSaveDataForCheckTrophy()
	{
		int i, j, k, l;
		for (j = 0; j < csCommon.JANG_MAX; j++)
		{
			for (k = 0; k < csCommon.KWON_MAX; k++)
			{
				for (l = 0; l < csCommon.PYON_MAX; l++)
				{
					csCommon.instance.m_byTheme[l, k, j] = 1;
				}
			}
		}
		for (i = 0; i < 200; i++)
			for (j = 0; j < csCommon.JANG_MAX; j++)
				for (k = 0; k < csCommon.KWON_MAX; k++)
					for (l = 0; l < csCommon.PYON_MAX; l++)
						csCommon.instance.m_byProblem[l].data[ k, j, i] = 1;

		// 入門編
		// 1-1
		csCommon.instance.m_byTheme[0, 0, 0] = 0;
		// 1-2
		csCommon.instance.m_byTheme[0, 1, 0] = 0;
		// 1-3
		csCommon.instance.m_byTheme[0, 2, 0] = 0;
		// 1-4
		csCommon.instance.m_byTheme[0, 3, 0] = 0;
		// 1-5
		csCommon.instance.m_byTheme[0, 4, 0] = 0;
		// 1-6
		csCommon.instance.m_byProblem[0].data[ 5, 0, 0] = 0;
		csCommon.instance.m_byProblem[0].data[ 5, 0, 1] = 0;

		// 初級編
		// 1-1
		csCommon.instance.m_byTheme[1, 0, 0] = 0;
		// 1-2
		csCommon.instance.m_byTheme[1, 1, 0] = 0;
		// 1-3
		csCommon.instance.m_byTheme[1, 2, 0] = 0;
		// 1-4
		csCommon.instance.m_byTheme[1, 3, 0] = 0;

		// 中級編
		// 1-1
		csCommon.instance.m_byTheme[2, 0, 0] = 0;
		// 2-1
		csCommon.instance.m_byProblem[2].data[ 1, 0, 0] = 0;
		csCommon.instance.m_byProblem[2].data[ 1, 0, 1] = 0;

		csGlobal.AutoSaveGameData ();
	}
#endif
    public override void OnKeyPress(KEYS key, int nController)
    {
        switch (key)
        {
            case KEYS.LEFT:
                {
                    
                }
                break;
            case KEYS.RIGHT:
                {
                    
                }
                break;
            case KEYS.A:
                {
                    
                }
                break;
        }
    }
    public override void OnKeyHold(KEYS key, int nController)
    {

    }
    IEnumerator DisplayLoadingScreen()
    {
        m_nTimer_Load = 0;
        //if(guideObj.GetComponent<csGuide>().m_bGuideHide == false)
        //    guideObj.GetComponent<csGuide>().PressSelectButton();
        guideObj.SetActive(false);

        yield return new WaitForSeconds(0.01f);

        AsyncOperation async = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");

        isAutoSaving = true;
        while (!async.isDone)
        {
            m_nTimer_Load++;
            m_nTimer_Load = m_nTimer_Load % 6;
            yield return new WaitForSeconds(0.3f);
        }
        isAutoSaving = false;
    }
    void DrawGuideLoading()
    {
        MyDrawTexture2D(0, 493, m_textureGuideBar, true);//for window
        MyDrawTexture2D(424, 517, m_textureGuideLoading, true);//csc 517->515
        int nYpos = 515;//csc add
        if (m_nTimer_Load % 6 == 0)
        {
            MyDrawTexture2D(383, nYpos, m_textureGuideWStone, true);
            MyDrawTexture2D(550, nYpos, m_textureGuideWStone, true);

            MyDrawTexture2D(356, nYpos, m_textureGuideWStone, true);
            MyDrawTexture2D(577, nYpos, m_textureGuideWStone, true);

            MyDrawTexture2D(329, nYpos, m_textureGuideWStone, true);
            MyDrawTexture2D(604, nYpos, m_textureGuideWStone, true);
        }
        else if (m_nTimer_Load % 6 == 1)
        {
            MyDrawTexture2D(383, nYpos, m_textureGuideBStone, true);
            MyDrawTexture2D(550, nYpos, m_textureGuideBStone, true);

            MyDrawTexture2D(356, nYpos, m_textureGuideWStone, true);
            MyDrawTexture2D(577, nYpos, m_textureGuideWStone, true);

            MyDrawTexture2D(329, nYpos, m_textureGuideWStone, true);
            MyDrawTexture2D(604, nYpos, m_textureGuideWStone, true);
        }
        else if (m_nTimer_Load % 6 == 2)
        {
            MyDrawTexture2D(383, nYpos, m_textureGuideBStone, true);
            MyDrawTexture2D(550, nYpos, m_textureGuideBStone, true);

            MyDrawTexture2D(356, nYpos, m_textureGuideBStone, true);
            MyDrawTexture2D(577, nYpos, m_textureGuideBStone, true);

            MyDrawTexture2D(329, nYpos, m_textureGuideWStone, true);
            MyDrawTexture2D(604, nYpos, m_textureGuideWStone, true);
        }
        else if (m_nTimer_Load % 6 == 3)
        {
            MyDrawTexture2D(383, nYpos, m_textureGuideBStone, true);
            MyDrawTexture2D(550, nYpos, m_textureGuideBStone, true);

            MyDrawTexture2D(356, nYpos, m_textureGuideBStone, true);
            MyDrawTexture2D(577, nYpos, m_textureGuideBStone, true);

            MyDrawTexture2D(329, nYpos, m_textureGuideBStone, true);
            MyDrawTexture2D(604, nYpos, m_textureGuideBStone, true);
        }
        else if (m_nTimer_Load % 6 == 4)
        {
            MyDrawTexture2D(383, nYpos, m_textureGuideWStone, true);
            MyDrawTexture2D(550, nYpos, m_textureGuideWStone, true);

            MyDrawTexture2D(356, nYpos, m_textureGuideBStone, true);
            MyDrawTexture2D(577, nYpos, m_textureGuideBStone, true);

            MyDrawTexture2D(329, nYpos, m_textureGuideBStone, true);
            MyDrawTexture2D(604, nYpos, m_textureGuideBStone, true);
        }
        else
        {
            MyDrawTexture2D(383, nYpos, m_textureGuideWStone, true);
            MyDrawTexture2D(550, nYpos, m_textureGuideWStone, true);

            MyDrawTexture2D(356, nYpos, m_textureGuideWStone, true);
            MyDrawTexture2D(577, nYpos, m_textureGuideWStone, true);

            MyDrawTexture2D(329, nYpos, m_textureGuideBStone, true);
            MyDrawTexture2D(604, nYpos, m_textureGuideBStone, true);
        }
    }

    void MyDrawTexture2D(float x, float y, Texture2D tx, bool bActive)
    {
        float scaleX, scaleY;

        s_width = Screen.width;
        s_height = Screen.height;

        scaleX = s_width / 960;
        scaleY = s_height / 540;
        if (scaleX < scaleY)
        {
            s_scale = scaleX;
            s_left = 0;
            s_upper = (s_height - 540 * s_scale) / 2;
        }
        else
        {
            s_scale = scaleY;
            s_upper = 0;
            s_left = (s_width - 960 * s_scale) / 2;
        }

        rcDraw.x = x * s_scale + s_left;
        rcDraw.y = y * s_scale + s_upper;
        rcDraw.width = tx.width * s_scale / 2;//csc scale
        rcDraw.height = tx.height * s_scale / 2;//csc scale

        GUI.color = Color.white;
        GUI.DrawTexture(rcDraw, tx);
    }

}
