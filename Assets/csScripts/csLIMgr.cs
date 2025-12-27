using UnityEngine;
using System.Collections;
using IgoGame;
public class csLIMgr : MonoBehaviour {
    public GameObject MainMenu;
    public GameObject LI;
    public GameObject Problem;
    public GameObject Yose;
    public GameObject Yose2;
	public GameObject guideObj;

    Texture txTitle;
    Texture txBtn;
    Texture txBtnFocus;
    Texture[] txNum = new Texture[10];
    Texture txCheck;
    Texture txScrollDown;
    Texture txScrollUp;

    Rect rcTitle;
    Rect rcBtn;
    Rect rcNum1, rcNum2, rcNum3;
    Rect rcScroll;
    Rect rcCheck;

    float scaleW, scaleH;
    int probSize;
    int nChoice = 0, nFirstNum = 0;
    float scrollY, scrollStep;
    float pressTime, responseTime;
    int depth = 1;

    //FirstSun
    Texture txBtnPrev;
    Texture txMainBtn;
    Texture txMainBtnFocus;
    bool isPrevBtnDown = false;
    
    // Mouse hover and click tracking
    int hoveredProblemIndex = -1; // -1 means no problem button is hovered
    int clickedProblemIndex = -1; // -1 means no problem button is clicked
    bool isPrevBtnHovered = false;
    bool isPrevBtnClicked = false;
    float clickTime = 0f; // Time when button was clicked

    // Use this for initialization
    void Start () {
        
        OnActive();
    }
    public void OnActive()
    {
        //csGlobal.SetStatus(csGlobal.LI1_ProbList);
        InitializeGame();
        LoadResources();
    }
    // Update is called once per frame
    void Update()
    {
        if (csGlobal.isWaitingProb2Li == true)
        {
            csGlobal.colorOut.a = ((Time.time - csGlobal.lastTime)) / (csGlobal.inverval_SceneJump);
            return;
        }
        if (csGlobal.isWaitingOut == true)
        {
            csGlobal.colorOut.a = (csGlobal.inverval_SceneJump - (Time.time - csGlobal.lastTime)) / (csGlobal.inverval_SceneJump);
            return;
        }
        if (csGlobal.isWaitingIn == true)
        {
            csGlobal.colorOut.a = (Time.time - csGlobal.lastTime) / (csGlobal.inverval_SceneJump);
            return;
        }
        if (csGlobal.isWaitingLi2B2 == true)
        {
            csGlobal.colorOut.a = (csGlobal.inverval_SceneJump - (Time.time - csGlobal.lastTime)) / (csGlobal.inverval_SceneJump);
            return;
        }
        if (csGlobal.isWaitingLi2B2In == true)
        {
            csGlobal.colorOut.a = (Time.time - csGlobal.lastTime) / (csGlobal.inverval_SceneJump);
            return;
        }

		ProcessGuide();
    }

	void ProcessGuide()
	{
		if (csSaveData.instance.getIsAutoSaving ())
			return;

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

        if (InputManager.Instance.IsTrigger(BTN.DOWN)
            || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
            || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
		{
			pressTime = Time.time;
			responseTime = Time.time;
			csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
			nChoice += 10;
			if (nChoice >= 50)
			{

				if (nFirstNum + 50 < probSize)
				{
					nChoice = nChoice % 50;

					nFirstNum += 50;
					if (nChoice + nFirstNum + 1 >= probSize)
						nChoice = probSize - nFirstNum - 1;
				}


			}
			if ((nFirstNum + nChoice) / 10 == ((probSize - 1) / 10 + 1))
				nChoice -= 10;
			else if (nFirstNum + nChoice + 1 > probSize)
				nChoice = probSize - nFirstNum - 1;
			txScrollDown = csGlobal.instance.txScrollDown2;
		}
		if (Input.GetKeyUp(csKeyCode.KEY_DOWN))
			txScrollDown = csGlobal.instance.txScrollDown1;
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
			nChoice += 10;
			if (nChoice >= 50)
			{

				if (nFirstNum + 50 < probSize)
				{
					nChoice = nChoice % 50;
					nFirstNum += 50;
					if (nChoice + nFirstNum + 1 >= probSize)
						nChoice = probSize - nFirstNum - 1;
				}

			}
			if ((nFirstNum + nChoice) / 10 == ((probSize - 1) / 10 + 1))
				nChoice -= 10;
			else if (nFirstNum + nChoice + 1 > probSize)
				nChoice = probSize - nFirstNum - 1;
		}
		if (InputManager.Instance.IsTrigger(BTN.UP)
            || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
            || InputManager.Instance.IsTrigger(BTN.PD_R_UP))
		{
			pressTime = Time.time;
			responseTime = Time.time;
			csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
			nChoice -= 10;
			if (nChoice < 0)
			{
				if (nFirstNum - 50 >= 0)
				{
					nChoice = (nChoice + 50) % 50;
					nFirstNum -= 50;
				}
				else
					nChoice += 10;
			}
			txScrollUp = csGlobal.instance.txScrollUp2;
		}
		if (Input.GetKeyUp(csKeyCode.KEY_UP))
			txScrollUp = csGlobal.instance.txScrollUp1;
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
			nChoice -= 10;
			if (nChoice < 0)
			{
				if (nFirstNum - 50 >= 0)
				{
					nChoice = (nChoice + 50) % 50;
					nFirstNum -= 50;
				}
				else
					nChoice += 10;
			}
		}
		if (InputManager.Instance.IsTrigger(BTN.RIGHT)
            || InputManager.Instance.IsTrigger(BTN.PD_L_RIGHT)
            || InputManager.Instance.IsTrigger(BTN.PD_R_RIGHT))
		{
			pressTime = Time.time;
			responseTime = Time.time;
			csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
			nChoice++;
			if (nChoice == 50)
			{
				nChoice = 0;
				if (nFirstNum + 50 < probSize)
					nFirstNum += 50;
			}
			else if (nChoice + nFirstNum + 1 > probSize)
			{
				nChoice = 0;
				nFirstNum = 0;
			}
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
			if (nChoice == 50)
			{
				nChoice = 0;
				if (nFirstNum + 50 < probSize)
					nFirstNum += 50;
			}
			else if (nChoice + nFirstNum + 1 > probSize)
			{
				nChoice = 0;
				nFirstNum = 0;
			}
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
			{
				if (nFirstNum >= 50)
				{
					nFirstNum -= 50;
					nChoice = 49;
				}
				else
				{
					nFirstNum = 50 * ((csCommon.instance.m_nCurProbSize - 1) / 50);
					nChoice = (csCommon.instance.m_nCurProbSize - 1) % 50;


				}
			}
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
			{
				if (nFirstNum >= 50)
				{
					nFirstNum -= 50;
					nChoice = 49;
				}
				else
				{
					nFirstNum = 50 * ((probSize - 1) / 50);
					nChoice = (probSize - 1) % 50;
				}
			}
		}
		if (InputManager.Instance.IsTrigger(BTN.L))
		{
			pressTime = Time.time;
			responseTime = Time.time;
			csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
			nFirstNum -= 50;
			nChoice = 0;
			if (nFirstNum < 0)
			{
				nFirstNum = 0;
			}
			txScrollUp = csGlobal.instance.txScrollUp2;
		}
		if (Input.GetKeyUp(csKeyCode.KEY_L1))
			txScrollUp = csGlobal.instance.txScrollUp1;
		if (InputManager.Instance.IsHold(BTN.L))
		{
			if (Time.time - pressTime < csGlobal.downReadyInterval)
				return;
			if (Time.time - responseTime < csGlobal.responseInterval)
				return;
			responseTime = Time.time;
			csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
			nFirstNum -= 50;
			nChoice = 0;
			if (nFirstNum < 0)
			{
				nFirstNum = 0;
			}
		}
		if (InputManager.Instance.IsTrigger(BTN.R))
		{
			pressTime = Time.time;
			responseTime = Time.time;
			csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
			nFirstNum += 50;

			if (nFirstNum >= probSize)
				nFirstNum -= 50;
			nChoice = 49;
			if (nFirstNum + nChoice >= probSize)
				nChoice = (probSize - 1) % 50;
			txScrollDown = csGlobal.instance.txScrollDown2;
		}
		if (Input.GetKeyUp(csKeyCode.KEY_R1))
			txScrollDown = csGlobal.instance.txScrollDown1;
		if (InputManager.Instance.IsHold(BTN.R))
		{
			if (Time.time - pressTime < csGlobal.downReadyInterval)
				return;
			if (Time.time - responseTime < csGlobal.responseInterval)
				return;
			responseTime = Time.time;
			csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
			nFirstNum += 50;
			if (nFirstNum >= probSize)
				nFirstNum -= 50;
			nChoice = 49;
			if (nFirstNum + nChoice >= probSize)
				nChoice = (probSize - 1) % 50;
		}
		if (InputManager.Instance.IsTrigger(BTN.A))
		{
			csGlobal.SoundEffect(csGlobal.SOUND_SET);
			//csGlobal.SetStatus(csGlobal.TR1_DisplayProb);
			GotoProblem(nFirstNum + nChoice);
		}
		if (InputManager.Instance.IsTrigger(BTN.B))
		{


			//csGlobal.GoBackStatus();
			if (csGlobal.nOldStatus == csGlobal.B2_MainMenu)
				//csGlobal.SetStatus()
			{
				GotoMainMenu();
				csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
			}
			else
			{
				GoBackProblem();
				csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);//SOUND_WINDOWS
            }
		}
		#if TEST_MODE
		if (Input.GetKeyDown(csKeyCode.KEY_TRIANGLE))
		{
			responseTime = Time.time;
		}
		if (Input.GetKey(csKeyCode.KEY_TRIANGLE))
		{
			if (Time.time - responseTime < 1)
				return;
			responseTime = Time.time;
			CheckProblemForJang();
		}
		#endif
	}

#if TEST_MODE
    void CheckProblemForJang()
    {
        for (int i = 0; i < 200; i++ )
        {
			csCommon.instance.m_byProblem[csGlobal.m_pyon].data[csGlobal.m_kwon, csGlobal.m_jang, i] = 1;
        }

		csGlobal.CheckTrophyInfo();
    }
#endif
    void LoadResources()
    {
        scaleH = csGlobal.scaleH;
        scaleW = csGlobal.scaleW;
        txTitle = Resources.Load<Texture>("PNG/LI-1/LI1_title");
        rcTitle = new Rect(338 * scaleW, 27 * scaleH, txTitle.width * scaleW, txTitle.height * scaleH);
        txBtn = Resources.Load<Texture>("PNG/LI-1/LI1_btn_number");
        txBtnFocus = Resources.Load<Texture>("PNG/LI-1/LI1_btn_number_cursor");
        rcBtn = new Rect(0 * scaleW, 0 * scaleH, txBtn.width * scaleW, txBtn.height * scaleH);
        for (int i = 0; i < 10; i++ )
        {
            txNum[i] = Resources.Load<Texture>("PNG/LI-1/LI1_number_" + i);
        }
        rcNum1 = new Rect(0, 0, txNum[0].width * scaleW, txNum[0].height * scaleH);
        rcNum2 = new Rect(0, 0, txNum[0].width * scaleW, txNum[0].height * scaleH);
        rcNum3 = new Rect(0, 0, txNum[0].width * scaleW, txNum[0].height * scaleH);

        if (probSize > 50)
        {
            scrollStep = (csGlobal.scrollMaxY - csGlobal.scrollMinY) / (int)((probSize - 1) / 10);
            scrollY = (scrollStep * (int)((nFirstNum + nChoice + 1) / 10) + csGlobal.scrollMinY);
            rcScroll = new Rect(csGlobal.scrollX, scrollY, csGlobal.instance.txScrollBar1.width, csGlobal.instance.txScrollBar1.height);
        }
        else
        {
            rcScroll = new Rect(csGlobal.scrollX, csGlobal.scrollMinY, csGlobal.instance.txScrollBar1.width * scaleW, csGlobal.instance.txScrollBar1.height * scaleH);
        }

        txCheck = Resources.Load<Texture>("PNG/COMN/COMN_check");
        rcCheck = new Rect(103 * scaleW, 123 * scaleH, txCheck.width * scaleW, txCheck.height * scaleH);
        txScrollDown = csGlobal.instance.txScrollDown1;
        txScrollUp = csGlobal.instance.txScrollUp1;
        //csc
        txMainBtn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn");
        txMainBtnFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_cursor");
        txBtnPrev = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Return");
    }
    void InitializeGame()
    {

        probSize = csCommon.instance.m_nAryProbSize[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang];

        nFirstNum = 0;
        
        depth = 1;
        csCommon.instance.m_nCurProbSize = probSize;
        
		if (csGlobal.nOldStatus >= csGlobal.TR1_DisplayProb && csGlobal.nOldStatus <= csGlobal.TR1_Save) {
			;
		} else if (csGlobal.nOldStatus >= csGlobal.TR1_Yose1_DisplayProb && csGlobal.nOldStatus <= csGlobal.TR1_Yose1_Correct_2) {
			;
		} else if (csGlobal.nOldStatus >= csGlobal.TR1_Yose2_DisplayProb && csGlobal.nOldStatus <= csGlobal.TR1_Yose2_Pass) {
			;
		} else {
			csCommon.instance.m_nCurProb = csCommon.instance.m_nAryProb[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang];
		}

		if (csCommon.instance.m_nCurProb < 0)
			csCommon.instance.m_nCurProb = 0;
		if (csCommon.instance.m_nCurProb >= csCommon.instance.m_nCurProbSize)
			csCommon.instance.m_nCurProb = csCommon.instance.m_nCurProbSize - 1;

        
        nFirstNum = 50 * (csCommon.instance.m_nCurProb / 50);
        nChoice = csCommon.instance.m_nCurProb % 50;
    }
    void GotoProblem(int curProb)
    {
        csCommon.instance.m_nCurProb = curProb;
        
        if (csGlobal.nOldStatus >= csGlobal.TR1_DisplayProb && csGlobal.nOldStatus <= csGlobal.TR1_Save)
        {
            GotoToProblem();
            
        }
		else if (csGlobal.nOldStatus >= csGlobal.TR1_Yose1_DisplayProb && csGlobal.nOldStatus <= csGlobal.TR1_Yose1_Correct_2)
        {
            GotoToProblem();
        }
		else if (csGlobal.nOldStatus >= csGlobal.TR1_Yose2_DisplayProb && csGlobal.nOldStatus <= csGlobal.TR1_Yose2_Pass)
        {
            GotoToProblem();
        }
        else { 
			//< No.270	
			csGuide guide = guideObj.GetComponent<csGuide>();
			guide.isLoadingStatus = true;
			guide.SetTimer_Load ();
			//>

            if (csGlobal.m_pyon == 2 && csGlobal.m_kwon == 0 && csGlobal.m_jang == 4)
            {
                MainMenu.SetActive(false);
                csGlobal.GotoScene(gameObject, Yose);
                return;
            }
            if (csGlobal.m_pyon == 2 && csGlobal.m_kwon == 1 && csGlobal.m_jang == 4)
            {
                MainMenu.SetActive(false);
                csGlobal.GotoScene(gameObject, Yose2);
                return;
            }
            MainMenu.SetActive(false);
            csGlobal.GotoScene(gameObject, Problem);
        }
    }
    void GotoToProblem()
    {
        //if (csGlobal.nStatus >= csGlobal.TR1_DisplayProb && csGlobal.nStatus <= csGlobal.TR1_Save)
        //{
            csGlobal.isWaitingOut = true;
            csGlobal.colorOut.a = 1.0f;
            csGlobal.lastTime = Time.time;
            csGlobal.isWaitingReturnLi2Prob = true;
            StartCoroutine(WaitingForProblem());
        //}

    }
    void GoBackProblem()
    {
        csGlobal.isWaitingOut = true;
        csGlobal.colorOut.a = 1.0f;
        csGlobal.lastTime = Time.time;
        csGlobal.isWaitingReturnLi2Prob = true;
        StartCoroutine(WaitingForBackProblem());
    }
    IEnumerator WaitingForBackProblem()
    {
        yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
		// csGuide guide = guideObj.GetComponent<csGuide>();
        csGlobal.GoBackStatus();
        csGlobal.isWaitingReturnLi2Prob = false;
		/*
        if (csGlobal.nStatus >= csGlobal.TR1_DisplayProb && csGlobal.nStatus <= csGlobal.TR1_Save)
        {   
            guide.MakeVisible(true);
        }
		if (csGlobal.nStatus >= csGlobal.TR1_Yose1_DisplayProb && csGlobal.nStatus <= csGlobal.TR1_Yose1_Correct_2)
        {
            guide.MakeVisible(true);
        }
		if (csGlobal.nStatus >= csGlobal.TR1_Yose2_DisplayProb && csGlobal.nStatus <= csGlobal.TR1_Yose2_Pass)
        {
            guide.MakeVisible(true);
        }
        */
        csGlobal.isWaitingOut = false;
        gameObject.SetActive(false);
        csGlobal.colorOut.a = 1;
    }
    IEnumerator WaitingForProblem()
    {

        yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
		// csGuide guide = guideObj.GetComponent<csGuide>();
        csGlobal.GoBackStatus();
        csGlobal.isWaitingReturnLi2Prob = false;
        if (csGlobal.nStatus >= csGlobal.TR1_DisplayProb && csGlobal.nStatus <= csGlobal.TR1_Save)
        {
            Problem.GetComponent<csProblemMgr>().OnActive();
            // guide.MakeVisible(true);
        }
		if (csGlobal.nStatus >= csGlobal.TR1_Yose1_DisplayProb && csGlobal.nStatus <= csGlobal.TR1_Yose1_Correct_2)
        {
            Yose.GetComponent<csYose>().OnActive();
			// guide.MakeVisible(true);
        }
		if (csGlobal.nStatus >= csGlobal.TR1_Yose2_DisplayProb && csGlobal.nStatus <= csGlobal.TR1_Yose2_Pass)
        {
            Yose2.GetComponent<csYose2>().OnActive();
			// guide.MakeVisible(true);
        }
        csGlobal.isWaitingOut = false;
        gameObject.SetActive(false);
        csGlobal.colorOut.a = 1;
        
    }
    void GotoMainMenu()
    {
        csGlobal.isWaitingLi2B2 = true;
        csGlobal.colorOut.a = 1.0f;
        csGlobal.lastTime = Time.time;
        StartCoroutine(Waiting());
        return;
    }

    IEnumerator Waiting()
    {
        yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
        
		// csGuide guide = guideObj.GetComponent<csGuide>();
        // guide.MakeVisible(true);
        
        csGlobal.lastTime = Time.time;
        depth = 100;
        //yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
        
        csGlobal.isWaitingLi2B2 = false;
        csGlobal.colorOut.a = 1.0f;
        if (csGlobal.nOldStatus == csGlobal.B2_MainMenu)
        {
            csGlobal.SetStatus(csGlobal.B2_MainMenu);
            csGlobal.lastTime = Time.time;
            csGlobal.colorOut.a = 0.0f;
            csGlobal.isWaitingLi2B2In = true;
            MainMenu.SetActive(true);
            yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
            csGlobal.isWaitingLi2B2In = false;
        }

        gameObject.SetActive(false);
        depth = 1;
    }
    
    void OnGUI()
    {
        GUI.depth = depth;
        GUI.color = csGlobal.colorOut;
        
        //csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground);
        csGlobal.MyDrawTexture(61, 19, csGlobal.instance.txListWindow);//GUI.DrawTexture(csGlobal.instance.rcListWindow, csGlobal.instance.txListWindow);
        csGlobal.MyDrawTexture(338, 27, txTitle);//GUI.DrawTexture(rcTitle, txTitle);

		// csGuide guide = guideObj.GetComponent<csGuide>();
		// guide.InitShowGuideItem();
        if (probSize > 50)
        {
            //FirstSun
            if (isScrollBtnDown)
            {

            }
            else
            {
                scrollY = (scrollStep * (int)((nFirstNum + nChoice) / 10) + csGlobal.scrollMinY);
                rcScroll.y = scrollY;
            }

            csGlobal.MyDrawTexture(rcScroll.x, rcScroll.y - 3, csGlobal.instance.txScrollBar1);//csc change -3//GUI.DrawTexture(rcScroll, csGlobal.instance.txScrollBar1);
            if (scrollY <= (csGlobal.scrollMinY + 0.3))
            {
                csGlobal.MyDrawTexture(849, 81, csGlobal.instance.txScrollUp3); //GUI.DrawTexture(csGlobal.instance.rcScrollUp, csGlobal.instance.txScrollUp3);
				// guide.SetHideGuideItem(3);
            }else
                csGlobal.MyDrawTexture(849, 81, txScrollUp);//GUI.DrawTexture(csGlobal.instance.rcScrollUp, csGlobal.instance.txScrollUp1);
            if (scrollY >= (csGlobal.scrollMaxY - 0.3))
            {
                csGlobal.MyDrawTexture(849, 439, csGlobal.instance.txScrollDown3); //GUI.DrawTexture(csGlobal.rcScrollDown, csGlobal.instance.txScrollDown3);
				// guide.SetHideGuideItem(4);
            }
            else
                csGlobal.MyDrawTexture(849, 439, txScrollDown);//GUI.DrawTexture(csGlobal.rcScrollDown, csGlobal.instance.txScrollDown1);
        }
        else
        {
            csGlobal.MyDrawTexture(849, 439, csGlobal.instance.txScrollDown3);//GGUI.DrawTexture(csGlobal.rcScrollDown, csGlobal.instance.txScrollDown3);
            csGlobal.MyDrawTexture(849, 81, csGlobal.instance.txScrollUp3);//GUI.DrawTexture(csGlobal.instance.rcScrollUp, csGlobal.instance.txScrollUp3);
            csGlobal.MyDrawTexture(rcScroll.x, rcScroll.y, csGlobal.instance.txScrollBar2);//GUI.DrawTexture(rcScroll, csGlobal.instance.txScrollBar2);
			// guide.SetHideGuideItem(4);
			// guide.SetHideGuideItem(3);
        }
        
        for (int i = 0; i < 50; i++)
        {
            if (i + nFirstNum >= probSize)
                break;
            int colNum, rowNum;
            colNum = i / 10;
            rowNum = i % 10;
            rcBtn.x = (103 + rowNum * 73);
            rcBtn.y = (101 + colNum * 73);

            // Priority: Click (normal) > Hover (focus) > Keyboard selection (focus) > Normal
            if (clickedProblemIndex == i)
            {
                // Show normal texture when clicked
                csGlobal.MyDrawTexture(rcBtn.x, rcBtn.y, txBtn);
            }
            else if (hoveredProblemIndex == i || (i == nChoice && hoveredProblemIndex < 0 && isShowSelItem == true))
            {
                // Show focus texture when hovered or keyboard selected (if not hovered)
                csGlobal.MyDrawTexture(rcBtn.x, rcBtn.y, txBtnFocus);
            }
            else
            {
                // Show normal texture otherwise
                csGlobal.MyDrawTexture(rcBtn.x, rcBtn.y, txBtn);
            }

            //draw check
			if (csCommon.instance.m_byProblem[csGlobal.m_pyon].data[csGlobal.m_kwon, csGlobal.m_jang, i + nFirstNum + 1] == 1)
            {
                rcCheck.x = (113 + rowNum * 73);
                rcCheck.y = (122 + colNum * 73);
                csGlobal.MyDrawTexture(rcCheck.x, rcCheck.y, txCheck);////GUI.DrawTexture(rcCheck, txCheck);
            }
            if (i + nFirstNum + 1 < 10)
            {//한자리수이면
                rcNum1.x = (135 + rowNum * 73);
                rcNum1.y = (115 + colNum * 73);
                csGlobal.MyDrawTexture(rcNum1.x, rcNum1.y, txNum[i + nFirstNum + 1]);//GUI.DrawTexture(rcNum1, txNum[i + nFirstNum + 1]);
            }
            else if (i + nFirstNum + 1 < 100)
            {//두자리수이면
                int n1, n10;
                n1 = (i + nFirstNum + 1) % 10;
                n10 = (i + nFirstNum + 1) / 10;
                rcNum1.x = (145 + rowNum * 73) ;
                rcNum1.y = (115 + colNum * 73);
                csGlobal.MyDrawTexture(rcNum1.x, rcNum1.y, txNum[n1]);//GUI.DrawTexture(rcNum1, txNum[n1]);
                rcNum2.x = (127 + rowNum * 73);
                rcNum2.y = (115 + colNum * 73);
                csGlobal.MyDrawTexture(rcNum2.x, rcNum2.y, txNum[n10]);//GUI.DrawTexture(rcNum2, txNum[n10]);
            }
            else if (i + nFirstNum + 1 < 1000)
            {//세자리수이면
                int n1, n10, n100;
                n1 = (i + nFirstNum + 1) % 10;
                n10 = (i + nFirstNum + 1) / 10;
                n100 = n10 / 10;
                n10 = n10 % 10;
                rcNum1.x = (153 + rowNum * 73);
                rcNum1.y = (115 + colNum * 73);
                csGlobal.MyDrawTexture(rcNum1.x, rcNum1.y, txNum[n1]);//GUI.DrawTexture(rcNum1, txNum[n1]);
                rcNum2.x = (134 + rowNum * 73);
                rcNum2.y = (115 + colNum * 73);
                csGlobal.MyDrawTexture(rcNum2.x, rcNum2.y, txNum[n10]);//GUI.DrawTexture(rcNum2, txNum[n10]);
                rcNum3.x = (117 + rowNum * 73);
                rcNum3.y = (115 + colNum * 73);
                csGlobal.MyDrawTexture(rcNum3.x, rcNum3.y, txNum[n100]);//GUI.DrawTexture(rcNum3, txNum[n100]);
            }
        }


        //csc add---------------- for selected item above,draw again once
        int colNum_, rowNum_;
        colNum_ = nChoice / 10;
        rowNum_ = nChoice % 10;
        rcBtn.x = (103 + rowNum_ * 73);
        rcBtn.y = (101 + colNum_ * 73);
        if (/*!isScrollBtnDown || */isShowSelItem == true)//firstsun add
            csGlobal.MyDrawTexture(rcBtn.x, rcBtn.y, txBtnFocus);//GUI.DrawTexture(rcBtn, txBtnFocus);
        else
            csGlobal.MyDrawTexture(rcBtn.x, rcBtn.y, txBtn);//GUI.DrawTexture(rcBtn, txBtn);
                                                            //draw check

        if (csCommon.instance.m_byProblem[csGlobal.m_pyon].data[csGlobal.m_kwon, csGlobal.m_jang, nChoice + nFirstNum + 1] == 1)
        {
            rcCheck.x = (113 + rowNum_ * 73);
            rcCheck.y = (122 + colNum_ * 73);
            csGlobal.MyDrawTexture(rcCheck.x, rcCheck.y, txCheck);////GUI.DrawTexture(rcCheck, txCheck);
        }
        if (nChoice + nFirstNum + 1 < 10)
        {//한자리수이면
            rcNum1.x = (135 + rowNum_ * 73);
            rcNum1.y = (115 + colNum_ * 73);
            csGlobal.MyDrawTexture(rcNum1.x, rcNum1.y, txNum[nChoice + nFirstNum + 1]);//GUI.DrawTexture(rcNum1, txNum[i + nFirstNum + 1]);
        }
        else if (nChoice + nFirstNum + 1 < 100)
        {//두자리수이면
            int n1, n10;
            n1 = (nChoice + nFirstNum + 1) % 10;
            n10 = (nChoice + nFirstNum + 1) / 10;
            rcNum1.x = (145 + rowNum_ * 73);
            rcNum1.y = (115 + colNum_ * 73);
            csGlobal.MyDrawTexture(rcNum1.x, rcNum1.y, txNum[n1]);//GUI.DrawTexture(rcNum1, txNum[n1]);
            rcNum2.x = (127 + rowNum_ * 73);
            rcNum2.y = (115 + colNum_ * 73);
            csGlobal.MyDrawTexture(rcNum2.x, rcNum2.y, txNum[n10]);//GUI.DrawTexture(rcNum2, txNum[n10]);
        }
        else if (nChoice + nFirstNum + 1 < 1000)
        {//세자리수이면
            int n1, n10, n100;
            n1 = (nChoice + nFirstNum + 1) % 10;
            n10 = (nChoice + nFirstNum + 1) / 10;
            n100 = n10 / 10;
            n10 = n10 % 10;
            rcNum1.x = (153 + rowNum_ * 73);
            rcNum1.y = (115 + colNum_ * 73);
            csGlobal.MyDrawTexture(rcNum1.x, rcNum1.y, txNum[n1]);//GUI.DrawTexture(rcNum1, txNum[n1]);
            rcNum2.x = (134 + rowNum_ * 73);
            rcNum2.y = (115 + colNum_ * 73);
            csGlobal.MyDrawTexture(rcNum2.x, rcNum2.y, txNum[n10]);//GUI.DrawTexture(rcNum2, txNum[n10]);
            rcNum3.x = (117 + rowNum_ * 73);
            rcNum3.y = (115 + colNum_ * 73);
            csGlobal.MyDrawTexture(rcNum3.x, rcNum3.y, txNum[n100]);//GUI.DrawTexture(rcNum3, txNum[n100]);
        }
        //---------------------



        //csc add - Previous button with hover and click support
        if (isPrevBtnClicked)
            csGlobal.MyDrawTexture(61, 486, txMainBtn); // Normal texture when clicked
        else if (isPrevBtnHovered)
            csGlobal.MyDrawTexture(61, 486, txMainBtnFocus); // Focus texture when hovered
        else
            csGlobal.MyDrawTexture(61, 486, txMainBtn); // Normal texture otherwise
        csGlobal.MyDrawTexture(61, 486, txBtnPrev);
    }

    //FirstSun
    bool isScrollUpBtnDown = false;
    bool isScrollDownBtnDown = false;
    bool isScrollBtnDown = false;
    bool isScrollItemDown = false;
    bool isShowSelItem = true;

    Vector2 oldMousePos;
    private void UpdateMouseHover(Vector2 mousePos)
    {
        // Reset hover states
        hoveredProblemIndex = -1;
        isPrevBtnHovered = false;
        
        // Check previous button
        if (csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn) || 
            csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtnFocus))
        {
            isPrevBtnHovered = true;
        }
        
        // Check problem buttons
        for (int i = 0; i < 50; i++)
        {
            if (i + nFirstNum >= probSize)
                break;
            int colNum, rowNum;
            colNum = i / 10;
            rowNum = i % 10;
            rcBtn.x = (103 + rowNum * 73);
            rcBtn.y = (101 + colNum * 73);
            
            if (csGlobal.isMouseInTexture(mousePos, rcBtn.x, rcBtn.y, txBtn) || 
                csGlobal.isMouseInTexture(mousePos, rcBtn.x, rcBtn.y, txBtnFocus))
            {
                hoveredProblemIndex = i;
                break;
            }
        }
    }
    
    private void HandleMouseDown(Vector2 mousePos)
    {
        clickedProblemIndex = -1;
        isPrevBtnClicked = false;
        
        // Check previous button
        if (csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn) || 
            csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtnFocus))
        {
            isPrevBtnDown = true;
            isPrevBtnClicked = true;
            clickTime = Time.time;
            return;
        }
        
        // Check problem buttons
        for (int i = 0; i < 50; i++)
        {
            if (i + nFirstNum >= probSize)
                break;
            int colNum, rowNum;
            colNum = i / 10;
            rowNum = i % 10;
            rcBtn.x = (103 + rowNum * 73);
            rcBtn.y = (101 + colNum * 73);
            
            if (csGlobal.isMouseInTexture(mousePos, rcBtn.x, rcBtn.y, txBtn) || 
                csGlobal.isMouseInTexture(mousePos, rcBtn.x, rcBtn.y, txBtnFocus))
            {
                clickedProblemIndex = i;
                clickTime = Time.time;
                nChoice = i;
                return;
            }
        }
        
        // Handle scroll buttons (immediate, no delay)
        if (csGlobal.isMouseInTexture(mousePos, 849, 81, csGlobal.instance.txScrollUp3))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice -= 10;
            if (nChoice < 0)
            {
                if (nFirstNum - 50 >= 0)
                {
                    nChoice = (nChoice + 50) % 50;
                    nFirstNum -= 50;
                }
                else
                    nChoice += 10;
            }
            txScrollUp = csGlobal.instance.txScrollUp2;
            isScrollUpBtnDown = true;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 849, 439, csGlobal.instance.txScrollDown3))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice += 10;
            if (nChoice >= 50)
            {
                if (nFirstNum + 50 < probSize)
                {
                    nChoice = nChoice % 50;
                    nFirstNum += 50;
                    if (nChoice + nFirstNum + 1 >= probSize)
                        nChoice = probSize - nFirstNum - 1;
                }
            }
            if ((nFirstNum + nChoice) / 10 == ((probSize - 1) / 10 + 1))
                nChoice -= 10;
            else if (nFirstNum + nChoice + 1 > probSize)
                nChoice = probSize - nFirstNum - 1;
            txScrollDown = csGlobal.instance.txScrollDown2;
            isScrollDownBtnDown = true;
        }
        
        //scroll
        if (csGlobal.isMouseInTexture(mousePos, rcScroll.x, rcScroll.y, csGlobal.instance.txScrollBar1))
        {
            if (probSize > 50)
                isScrollBtnDown = true;
        }
        
        oldMousePos = mousePos;
    }
    
    private void HandleMouseUp(Vector2 mousePos)
    {
        // Cancel click if mouse released outside button
        if (clickedProblemIndex >= 0)
        {
            bool stillOverButton = false;
            for (int i = 0; i < 50; i++)
            {
                if (i + nFirstNum >= probSize)
                    break;
                int colNum, rowNum;
                colNum = i / 10;
                rowNum = i % 10;
                rcBtn.x = (103 + rowNum * 73);
                rcBtn.y = (101 + colNum * 73);
                
                if (i == clickedProblemIndex && 
                    (csGlobal.isMouseInTexture(mousePos, rcBtn.x, rcBtn.y, txBtn) || 
                     csGlobal.isMouseInTexture(mousePos, rcBtn.x, rcBtn.y, txBtnFocus)))
                {
                    stillOverButton = true;
                    break;
                }
            }
            if (!stillOverButton)
            {
                clickedProblemIndex = -1;
                clickTime = 0f;
            }
        }
        
        if (isPrevBtnDown && !csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn) && 
            !csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtnFocus))
        {
            isPrevBtnClicked = false;
            isPrevBtnDown = false;
            clickTime = 0f;
        }
        
        // Handle scroll buttons (immediate)
        if (isScrollUpBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 81, csGlobal.instance.txScrollUp3))
        {
            txScrollUp = csGlobal.instance.txScrollUp1;
        }
        else if (isScrollDownBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 439, csGlobal.instance.txScrollDown3))
        {
            txScrollDown = csGlobal.instance.txScrollDown1;
        }
        
        isScrollUpBtnDown = false;
        isScrollDownBtnDown = false;
        isScrollBtnDown = false;
        isScrollItemDown = false;
    }
    
    private void ExecuteDelayedButtonAction()
    {
        if (isPrevBtnClicked)
        {
            isPrevBtnClicked = false;
            isPrevBtnDown = false;
            if (csGlobal.nOldStatus == csGlobal.B2_MainMenu)
            {
                GotoMainMenu();
                csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
            }
            else
            {
                GoBackProblem();
                csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
            }
            return;
        }
        
        if (clickedProblemIndex >= 0)
        {
            int index = clickedProblemIndex;
            clickedProblemIndex = -1;
            nChoice = index;
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            GotoProblem(nFirstNum + nChoice);
            return;
        }
    }
    
    //FirstSun
    private void OnMouseUp(Vector2 mousePos)
    {
        //up
        if (isScrollUpBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 81, csGlobal.instance.txScrollUp3))
        {
            txScrollUp = csGlobal.instance.txScrollUp1;
        }
        //down
        else if (isScrollDownBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 439, csGlobal.instance.txScrollDown3))
        {
            txScrollDown = csGlobal.instance.txScrollDown1;
        }
        
        //item
        if (isScrollItemDown)
        {
            isScrollItemDown = false;
            for (int i = 0; i < 50; i++)
            {
                if (i + nFirstNum >= probSize)
                    break;
                int colNum, rowNum;
                colNum = i / 10;
                rowNum = i % 10;
                rcBtn.x = (103 + rowNum * 73);
                rcBtn.y = (101 + colNum * 73);

                if (csGlobal.isMouseInTexture(mousePos, rcBtn.x, rcBtn.y, txBtn))
                {
                    nChoice = i;
                    isScrollItemDown = true;
                }
            }
            if (isScrollItemDown == true)
            {
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                GotoProblem(nFirstNum + nChoice);
            }
        }
        isScrollUpBtnDown = false;
        isScrollDownBtnDown = false;
        isScrollBtnDown = false;
        isScrollItemDown = false;

        if (isPrevBtnDown && csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn))
        {
            //csGlobal.GoBackStatus();
            if (csGlobal.nOldStatus == csGlobal.B2_MainMenu)
            //csGlobal.SetStatus()
            {
                GotoMainMenu();
                csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
            }
            else
            {
                GoBackProblem();
                csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);//SOUND_WINDOWS
            }
        }
        isPrevBtnDown = false;
    }
    private void OnMouseDown(Vector2 mousePos)
    {
        isShowSelItem = false;
        //up
        if (csGlobal.isMouseInTexture(mousePos, 849, 81, csGlobal.instance.txScrollUp3))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice -= 10;
            if (nChoice < 0)
            {
                if (nFirstNum - 50 >= 0)
                {
                    nChoice = (nChoice + 50) % 50;
                    nFirstNum -= 50;
                }
                else
                    nChoice += 10;
            }
            txScrollUp = csGlobal.instance.txScrollUp2;
            isScrollUpBtnDown = true;
        }
        //down
        else if (csGlobal.isMouseInTexture(mousePos, 849, 439, csGlobal.instance.txScrollDown3))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice += 10;
            if (nChoice >= 50)
            {
                if (nFirstNum + 50 < probSize)
                {
                    nChoice = nChoice % 50;

                    nFirstNum += 50;
                    if (nChoice + nFirstNum + 1 >= probSize)
                        nChoice = probSize - nFirstNum - 1;
                }
            }
            if ((nFirstNum + nChoice) / 10 == ((probSize - 1) / 10 + 1))
                nChoice -= 10;
            else if (nFirstNum + nChoice + 1 > probSize)
                nChoice = probSize - nFirstNum - 1;
            txScrollDown = csGlobal.instance.txScrollDown2;
            isScrollDownBtnDown = true;
        }
        //scroll
        else if (csGlobal.isMouseInTexture(mousePos, rcScroll.x, rcScroll.y, csGlobal.instance.txScrollBar1))
        {
            if (probSize > 50)
                isScrollBtnDown = true;
        }
        //Main Buttons
        else if (csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn))
        {
            isPrevBtnDown = true;
        }
        else
        {
            isShowSelItem = true;
        }
        //item
        for (int i = 0; i < 50; i++)
        {
            if (i + nFirstNum >= probSize)
                break;
            int colNum, rowNum;
            colNum = i / 10;
            rowNum = i % 10;
            rcBtn.x = (103 + rowNum * 73);
            rcBtn.y = (101 + colNum * 73);

            if (csGlobal.isMouseInTexture(mousePos, rcBtn.x, rcBtn.y, txBtn))
            {
                nChoice = i;
                isScrollItemDown = true;
                isShowSelItem = true;
            }
        }
        oldMousePos = mousePos;

       
    }
    private void OnMouseMove(Vector2 mousePos)
    {
        if (isScrollUpBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 81, csGlobal.instance.txScrollUp3))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice -= 10;
            if (nChoice < 0)
            {
                if (nFirstNum - 50 >= 0)
                {
                    nChoice = (nChoice + 50) % 50;
                    nFirstNum -= 50;
                }
                else
                    nChoice += 10;
            }
        }
        else if (isScrollDownBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 439, csGlobal.instance.txScrollDown3))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice += 10;
            if (nChoice >= 50)
            {

                if (nFirstNum + 50 < probSize)
                {
                    nChoice = nChoice % 50;
                    nFirstNum += 50;
                    if (nChoice + nFirstNum + 1 >= probSize)
                        nChoice = probSize - nFirstNum - 1;
                }

            }
            if ((nFirstNum + nChoice) / 10 == ((probSize - 1) / 10 + 1))
                nChoice -= 10;
            else if (nFirstNum + nChoice + 1 > probSize)
                nChoice = probSize - nFirstNum - 1;
        }
        //scroll
        if (isScrollBtnDown)
        {
            float posY = csGlobal.convertScreenToGUI(mousePos).y / csGlobal.scaleH
                - csGlobal.convertScreenToGUI(oldMousePos).y / csGlobal.scaleH;
            if (!(rcScroll.y + posY <= (csGlobal.scrollMinY + 0.3)
                || rcScroll.y + posY >= (csGlobal.scrollMaxY - 0.3 + scrollStep / 2)))
                rcScroll.y += posY;

            //scrollY = (scrollStep * (int)((nFirstNum + nChoice) / 10) + csGlobal.scrollMinY);
            
            nChoice = (int)((rcScroll.y - csGlobal.scrollMinY) / scrollStep * 10);

            if(nChoice >= probSize)
            {
                nChoice = probSize - 1;
            }
            nFirstNum = nChoice / 50 * 50;
            nChoice = nChoice - nFirstNum;
        }
        //item
        if (isScrollItemDown)
        {
            for (int i = 0; i < 50; i++)
            {
                if (i + nFirstNum >= probSize)
                    break;
                int colNum, rowNum;
                colNum = i / 10;
                rowNum = i % 10;
                rcBtn.x = (103 + rowNum * 73);
                rcBtn.y = (101 + colNum * 73);

                if (csGlobal.isMouseInTexture(mousePos, rcBtn.x, rcBtn.y, txBtn))
                {
                    nChoice = i;
                    isScrollItemDown = true;
                }

            }
        }
        oldMousePos = mousePos;
    }
    float pre_detal = 0;

    private void OnMouseWheel()
    {
        float delta = Input.GetAxis("Mouse ScrollWheel");
        if (delta > 0f)//up
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice -= 10;
            if (nChoice < 0)
            {
                if (nFirstNum - 50 >= 0)
                {
                    nChoice = (nChoice + 50) % 50;
                    nFirstNum -= 50;
                }
                else
                    nChoice += 10;
            }
            txScrollUp = csGlobal.instance.txScrollUp2;
            isScrollUpBtnDown = true;
            isShowSelItem = false;
        }
        else if (delta < 0f)//down
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice += 10;
            if (nChoice >= 50)
            {
                if (nFirstNum + 50 < probSize)
                {
                    nChoice = nChoice % 50;

                    nFirstNum += 50;
                    if (nChoice + nFirstNum + 1 >= probSize)
                        nChoice = probSize - nFirstNum - 1;
                }
            }
            if ((nFirstNum + nChoice) / 10 == ((probSize - 1) / 10 + 1))
                nChoice -= 10;
            else if (nFirstNum + nChoice + 1 > probSize)
                nChoice = probSize - nFirstNum - 1;
            txScrollDown = csGlobal.instance.txScrollDown2;
            isScrollDownBtnDown = true;
            isShowSelItem = false;
        }
        else if (pre_detal != delta && delta == 0)//means 0
        {
            isScrollUpBtnDown = false;
            isScrollDownBtnDown = false;
        }
        pre_detal = delta;
    }
}
