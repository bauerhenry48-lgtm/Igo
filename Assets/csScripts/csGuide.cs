using UnityEngine;
using System.Collections;
using IgoGame;
public class csGuide : MonoBehaviour {
    Texture2D[] m_textureGuide = new Texture2D[36];
    Texture2D[] m_textureGuideOrder = new Texture2D[10];
	float[] arWidth = new float[10];
    bool[] m_bShowGuideItem = new bool[10];
    int m_nOriStatus = -1;

    public bool m_bGuideHide = false;
    Color guideHideColor;
    //template
    Rect rcDraw;

	// Save / Load
	Texture2D m_textureGuideSaving;
	Texture2D m_textureGuideLoading;
	Texture2D m_textureGuideBStone;
	Texture2D m_textureGuideWStone;

    //for trophy
	Texture[] m_textureTrophy = new Texture[15];
	const float GUIDE_TROPHY_X = 637;
	const float GUIDE_TROPHY_Y = 302;
	Color trophyColor;

	float m_fGuidePosY;
    const float GUIDE_SHOW_POS_Y = 493;// 489;//csc 493->

    const float GUIDE_HIDE_POS_Y = 520;// 510;//csc 520->


    public bool isWaiting = false;

	// timer
	bool isTimer = true;

	float TIMER_INTERVAL_SAVE = 0.2f;
	float timerlastTime_Save;
	int   m_nTimer_Save;

	float TIMER_INTERVAL_LOAD = 0.2f;
	float timerlastTime_Load;
	int   m_nTimer_Load;

	int	 m_nTrophyState = 100;

	public bool isLoadingStatus = false;

	// Use this for initialization

	void Awake () {
	}


	void Start () {
		LoadResources();
		InitializeVariables();

		m_fGuidePosY = GUIDE_SHOW_POS_Y;
        rcDraw = new Rect();
        m_bGuideHide = false;

	}

    //FirstSun
    private void OnMouseUp(Vector2 pos)
    {
        if (csGlobal.isMouseInTexture(pos, 0, m_fGuidePosY, m_textureGuide[24]))
        {
            PressSelectButton();
        }
       
    }
    //FirstSun
    private void OnMouseDown(Vector2 pos)
    {
       // Debug.Log("Mouse Guide");
    }

    // Update is called once per frame
    void Update()
    {
        //FirstSun
        //if (Input.GetMouseButtonDown(0))
        //    OnMouseDown(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        //if (Input.GetMouseButtonUp(0))
        //    OnMouseUp(new Vector2(Input.mousePosition.x, Input.mousePosition.y));

        if (csGlobal.nStatus == csGlobal.B1_TitleScene) {
			GetTrophyState ();
		}

        if (isWaiting == true)
        {
            if (m_bGuideHide == false)
            {
				m_fGuidePosY -= 2;                trophyColor.a += 0.05f;
				if (m_fGuidePosY < GUIDE_SHOW_POS_Y)
                {
					m_fGuidePosY = GUIDE_SHOW_POS_Y;
                    trophyColor.a = 1;
                    //isWaiting = false;
                }
                
            }
            else
            {
				m_fGuidePosY += 2;
                trophyColor.a -= 0.05f;
				if (m_fGuidePosY > GUIDE_HIDE_POS_Y)
                {
					m_fGuidePosY = GUIDE_HIDE_POS_Y;
                    trophyColor.a = 0;
                    //isWaiting = false;
                }
                
            }
        }

		if (isTimer == true)
		{
			if (Time.time - timerlastTime_Save > TIMER_INTERVAL_SAVE)
			{
				timerlastTime_Save = Time.time;
				OnTimer_Save ();
			}

			if (Time.time - timerlastTime_Load > TIMER_INTERVAL_LOAD)
			{
				timerlastTime_Load = Time.time;
				OnTimer_Load ();
			}
		}

        processGuide();
        
	}

	void OnGUI()
	{

		GUI.depth = -1;
		GUI.color = Color.white;

		if (m_nOriStatus != csGlobal.nStatus)
		{
			m_nOriStatus = csGlobal.nStatus;
			//m_bGuideHide = false;
			InitShowGuideItem();
		}
        MyDrawButton(0, m_fGuidePosY, m_textureGuide[24]);//csc remove  for window //csc remove
        //csc add
        if (isLoadingStatus || csGlobal.nStatus == csGlobal.Being_Save
            || csGlobal.nStatus == csGlobal.Being_Load)
            MyDrawButton(0, m_fGuidePosY, m_textureGuide[24]);//csc remove  for window


		if (m_bGuideHide == false)
		{
			//MyDrawButton(0, GUIDE_SHOW_POS_Y, m_textureGuide[24]);
			DrawGuide();

			if (csGlobal.nStatus == csGlobal.B1_TitleScene)
			{
				if (csGlobal.TROPHY_TITLE >= m_nTrophyState && m_nTrophyState >= csGlobal.TROPHY_ALL)
				{
					GUI.color = csGlobal.colorOut;//Color.white;
					if (isWaiting == true)
					{
						if (trophyColor.a < 0)
							trophyColor.a = 0;
						if (trophyColor.a > 1)
							trophyColor.a = 1;
						GUI.color = trophyColor;
					}
					//else
					if (csGlobal.isWaitingIn) {
						GUI.color = csGlobal.colorOut;
					}
					//MyDrawTexture(GUIDE_TROPHY_X, GUIDE_TROPHY_Y, m_textureTrophy[m_nTrophyState]);//csc remove
				}
			}
		}
		else
		{
			DrawGuide();
			if (csGlobal.nStatus == csGlobal.B1_TitleScene)
			{

				if (csGlobal.TROPHY_TITLE >= m_nTrophyState && m_nTrophyState >= csGlobal.TROPHY_ALL)
				{
					GUI.color = csGlobal.colorOut;//Color.white;
					if (isWaiting == true)
					{
						if (trophyColor.a < 0)
							trophyColor.a = 0;
						if (trophyColor.a > 1)
							trophyColor.a = 1;
						GUI.color = trophyColor;
						if (csGlobal.isWaitingIn) {
							GUI.color = csGlobal.colorOut;
						}
						//MyDrawTexture(GUIDE_TROPHY_X, GUIDE_TROPHY_Y, m_textureTrophy[m_nTrophyState]);//csc remove
					}
					//else


				}
			}
		}

		if (csSaveData.instance.IsVisibleListWnd ())
			csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground_Black);
	}

	void LoadResources()
	{
		int i = 0;
		string num;
		// Load guide texture
		for (i = 1; i <= 36; i++ )//csc change 35->36
		{
			num = string.Format ("{0:00}", i);
			m_textureGuide[i - 1] = Resources.Load<Texture2D>("PNG/guide/guide_" + num);
		}

		// Load trophy texture
		for (i = 0; i < 15; i++)
		{
			num = string.Format ("{0:000}", i);
			m_textureTrophy[i] = Resources.Load<Texture>("PNG/trophy/TROP" + num);
		}

		m_textureGuideSaving = Resources.Load<Texture2D>("PNG/guide/guide_save");
		m_textureGuideLoading = Resources.Load<Texture2D>("PNG/guide/guide_load");
		m_textureGuideBStone = Resources.Load<Texture2D>("PNG/guide/guide_saveload_b");
		m_textureGuideWStone = Resources.Load<Texture2D>("PNG/guide/guide_saveload_w");
	}

	void InitializeVariables()
	{
		InitShowGuideItem();
		guideHideColor = new Color(1, 1, 1, 0.4f);
		trophyColor = Color.white;
		//isWaiting = false;

		isTimer = true;
		KillTimer_Save ();
	}

	void processGuide()
    {
        if (InputManager.Instance.IsTrigger(BTN.SELECT))//switch minus
        {
            PressSelectButton();
        }
    }
    
    public void InitShowGuideItem()
    {
        for (int i = 0; i < 10; i++)
        {
			m_bShowGuideItem[i] = true;
        }
    }
    
	public void SetHideGuideItem(int index)
	{
		m_bShowGuideItem[index] = false;
	}
    
    public void MakeVisible(bool visible)
    {
        //isVisibleGuide = visible;
        if (visible == true)
        {
            m_bGuideHide = false;
            isWaiting = false;
			m_fGuidePosY = GUIDE_SHOW_POS_Y;
        }
        else
        {
            m_bGuideHide = true;
            isWaiting = false;
			m_fGuidePosY = GUIDE_HIDE_POS_Y;
        }
    }
    public bool IsVisible()
    {
        return !m_bGuideHide;
    }
    void MyDrawTexture2D(float x, float y, Texture2D tx, bool bActive)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleW + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW / 2;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleW / 2;//csc scale
        if (bActive == true)
        {
            GUI.color = Color.white;
            GUI.DrawTexture(rcDraw, tx);
        }
        else
        {   
			GUI.color = guideHideColor;
            GUI.DrawTexture(rcDraw, tx);
        }
    }
    void MyDrawTexture(float x, float y, Texture tx)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW;
        rcDraw.height = tx.height * csGlobal.scaleH;
        GUI.DrawTexture(rcDraw, tx);
    }
    void MyDrawButton(float x, float y, Texture2D tx)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW / 2;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleH / 2;//csc scale
        
        //GUI.skin.button.margin = new RectOffset(0, 0, 0, 0);
        //GUI.skin.button.imagePosition = ImagePosition.ImageOnly;
        //GUI.backgroundColor = Color.clear;
        GUI.skin.button.normal.background = tx;
        GUI.skin.button.hover.background = tx;
        GUI.skin.button.active.background = tx;
        if (GUI.Button(rcDraw, ""))
        {
			//  No.241 // PressSelectButton();
        }
    }
    public void PressSelectButton()
    {
        if (isWaiting)
            return;
        StartCoroutine(Waiting(m_bGuideHide));
    }
    IEnumerator Waiting(bool isSelect)
    {
        isWaiting = true;
        
        if (isSelect == true)
        {
			m_fGuidePosY = GUIDE_HIDE_POS_Y;
            trophyColor.a = 0;
        }
        else
        {
			m_fGuidePosY = GUIDE_SHOW_POS_Y;
            trophyColor.a = 1;
        }
        m_bGuideHide = !m_bGuideHide;
        yield return new WaitForSeconds(0.5f);
        isWaiting = false;
        //m_bGuideHide = !m_bGuideHide;
    }
    void DrawGuide()
    {   
		if (isLoadingStatus) {
			DrawGuideBeingSaveLoad ();
			return;
		}

        switch (csGlobal.nStatus)
        {
            //csc removes  for window
            case csGlobal.B1_TitleScene:
                //Debug.Log("csGlobal.B1_TitleScene");
                m_textureGuideOrder[0] = m_textureGuide[0];
                m_textureGuideOrder[1] = m_textureGuide[2];
                m_textureGuideOrder[2] = m_textureGuide[28];
                m_textureGuideOrder[3] = m_textureGuide[35];//csc add
                arWidth[0] = 1;
                arWidth[1] = 63;
                arWidth[2] = 127;
                arWidth[3] = 301;
                DrawOrderTexture(m_textureGuideOrder, 4, arWidth);//csc change 3->4
                break;
            case csGlobal.B1_Option:
                //Debug.Log("csGlobal.B1_Option");
                m_textureGuideOrder[0] = m_textureGuide[0];
                m_textureGuideOrder[1] = m_textureGuide[1];
                m_textureGuideOrder[2] = m_textureGuide[2];
                arWidth[0] = 1;
                arWidth[1] = 63;
                arWidth[2] = 126;
                DrawOrderTexture(m_textureGuideOrder, 3, arWidth);
                break;
            case csGlobal.B3_Beginner:
                //Debug.Log("csGlobal.B3_Beginner");
                if (csGlobal.m_bFormat_B3_Beginner == true)
                {
                    m_textureGuideOrder[0] = m_textureGuide[8];
                    m_textureGuideOrder[1] = m_textureGuide[1];
                    arWidth[0] = 1;
                    arWidth[1] = 65;
                    DrawOrderTexture(m_textureGuideOrder, 2, arWidth);
                }
                else
                {
                    m_textureGuideOrder[0] = m_textureGuide[8];
                    m_textureGuideOrder[1] = m_textureGuide[1];
                    m_textureGuideOrder[2] = m_textureGuide[29];
                    arWidth[0] = 1;
                    arWidth[1] = 65;
                    arWidth[2] = 128;
                    DrawOrderTexture(m_textureGuideOrder, 3, arWidth);
                }
                break;
            case csGlobal.B2_MainMenu:
                //Debug.Log("csGlobal.B2_MainMenu");
                m_textureGuideOrder[0] = m_textureGuide[3];
                m_textureGuideOrder[1] = m_textureGuide[0];
                m_textureGuideOrder[2] = m_textureGuide[4];
                m_textureGuideOrder[3] = m_textureGuide[2];
                m_textureGuideOrder[4] = m_textureGuide[5];
                m_textureGuideOrder[5] = m_textureGuide[6];
                arWidth[0] = 1;
                arWidth[1] = 78;
                arWidth[2] = 140;
                arWidth[3] = 251;
                arWidth[4] = 315;
                arWidth[5] = 443;
                DrawOrderTexture(m_textureGuideOrder, 6, arWidth);
                break;
            case csGlobal.B2_SelectExProb:
                //Debug.Log("csGlobal.B2_SelectExProb");
                m_textureGuideOrder[0] = m_textureGuide[0];
                m_textureGuideOrder[1] = m_textureGuide[1];
                m_textureGuideOrder[2] = m_textureGuide[2];
                arWidth[0] = 1;
                arWidth[1] = 63;
                arWidth[2] = 126;
                DrawOrderTexture(m_textureGuideOrder, 3, arWidth);
                break;
            case csGlobal.B2_Format:
                //Debug.Log("csGlobal.B2_Format");
                m_textureGuideOrder[0] = m_textureGuide[0];
                m_textureGuideOrder[1] = m_textureGuide[1];
                m_textureGuideOrder[2] = m_textureGuide[2];
                arWidth[0] = 1;
                arWidth[1] = 63;
                arWidth[2] = 126;
                DrawOrderTexture(m_textureGuideOrder, 3, arWidth);
                break;
            case csGlobal.LI1_ProbList:
                //Debug.Log("csGlobal.LI1_ProbList");
                m_textureGuideOrder[0] = m_textureGuide[0];
                m_textureGuideOrder[1] = m_textureGuide[1];
                m_textureGuideOrder[2] = m_textureGuide[2];
                m_textureGuideOrder[3] = m_textureGuide[5];
                m_textureGuideOrder[4] = m_textureGuide[6];
                arWidth[0] = 1;
                arWidth[1] = 63;
                arWidth[2] = 126;
                arWidth[3] = 190;
                arWidth[4] = 318;
                DrawOrderTexture(m_textureGuideOrder, 5, arWidth);
                break;
            case csGlobal.EX1_ExplainScene:
                //Debug.Log("csGlobal.EX1_ExplainScene");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[1];
                m_textureGuideOrder[2] = m_textureGuide[8];
                m_textureGuideOrder[3] = m_textureGuide[9];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 159;
                arWidth[3] = 223;
                DrawOrderTexture(m_textureGuideOrder, 4, arWidth);
                break;
            case csGlobal.EX1_Kifu:
                //Debug.Log("csGlobal.EX1_Kifu");
                m_textureGuideOrder[0] = m_textureGuide[10];
                m_textureGuideOrder[1] = m_textureGuide[11];
                m_textureGuideOrder[2] = m_textureGuide[12];
                m_textureGuideOrder[3] = m_textureGuide[13];
                m_textureGuideOrder[4] = m_textureGuide[7];
                m_textureGuideOrder[5] = m_textureGuide[1];
                m_textureGuideOrder[6] = m_textureGuide[8];

                arWidth[0] = 1;
                arWidth[1] = 108;
                arWidth[2] = 199;
                arWidth[3] = 291;
                arWidth[4] = 400;
                arWidth[5] = 495;
                arWidth[6] = 558;
                DrawOrderTexture(m_textureGuideOrder, 7, arWidth);
                break;
            case csGlobal.EX1_Menu:
                //Debug.Log("csGlobal.EX1_Menu");
                m_textureGuideOrder[0] = m_textureGuide[0];
                m_textureGuideOrder[1] = m_textureGuide[1];
                m_textureGuideOrder[2] = m_textureGuide[2];
                arWidth[0] = 1;
                arWidth[1] = 63;
                arWidth[2] = 126;
                DrawOrderTexture(m_textureGuideOrder, 3, arWidth);
                break;
            case csGlobal.TR1_DisplayProb:
                //Debug.Log("csGlobal.TR1_DisplayProb");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[15];
                m_textureGuideOrder[3] = m_textureGuide[16];
                m_textureGuideOrder[4] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 268;
                arWidth[4] = 380;
                DrawOrderTexture(m_textureGuideOrder, 5, arWidth);
                break;
            case csGlobal.TR1_SolveProb:
                //Debug.Log("csGlobal.TR1_SolveProb");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[0];
                m_textureGuideOrder[2] = m_textureGuide[14];
                m_textureGuideOrder[3] = m_textureGuide[18];
                m_textureGuideOrder[4] = m_textureGuide[2];
                m_textureGuideOrder[5] = m_textureGuide[16];
                m_textureGuideOrder[6] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 156;
                arWidth[3] = 266;
                arWidth[4] = 391;
                arWidth[5] = 455;
                arWidth[6] = 567;
                DrawOrderTexture(m_textureGuideOrder, 7, arWidth);
                break;
            case csGlobal.TR1_Correct:
                //Debug.Log("csGlobal.TR1_Correct");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[19];
                m_textureGuideOrder[3] = m_textureGuide[20];
                m_textureGuideOrder[4] = m_textureGuide[16];
                m_textureGuideOrder[5] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 316;
                arWidth[4] = 428;
                arWidth[5] = 540;
                DrawOrderTexture(m_textureGuideOrder, 6, arWidth);
                break;
            case csGlobal.TR1_Incorrect:
                //Debug.Log("csGlobal.TR1_Incorrect");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[33]; // No.235
                m_textureGuideOrder[3] = m_textureGuide[22];
                m_textureGuideOrder[4] = m_textureGuide[16];
                m_textureGuideOrder[5] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 342;
                arWidth[4] = 453;
                arWidth[5] = 565;
                DrawOrderTexture(m_textureGuideOrder, 6, arWidth);
                break;
            case csGlobal.TR1_AnswerProb:
                //Debug.Log("csGlobal.TR1_AnswerProb");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[21];
                m_textureGuideOrder[3] = m_textureGuide[16];
                m_textureGuideOrder[4] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 316;
                arWidth[4] = 428;
                DrawOrderTexture(m_textureGuideOrder, 5, arWidth);
                break;
            case csGlobal.TR1_Menu:
                //Debug.Log("csGlobal.TR1_Menu");
                m_textureGuideOrder[0] = m_textureGuide[0];
                m_textureGuideOrder[1] = m_textureGuide[1];
                m_textureGuideOrder[2] = m_textureGuide[2];
                arWidth[0] = 1;
                arWidth[1] = 63;
                arWidth[2] = 126;
                DrawOrderTexture(m_textureGuideOrder, 3, arWidth);
                break;
            case csGlobal.TR1_ProbList:
                //Debug.Log("csGlobal.TR1_ProbList");
                m_textureGuideOrder[0] = m_textureGuide[0];
                m_textureGuideOrder[1] = m_textureGuide[1];
                m_textureGuideOrder[2] = m_textureGuide[2];
                m_textureGuideOrder[3] = m_textureGuide[5];
                m_textureGuideOrder[4] = m_textureGuide[6];
                arWidth[0] = 1;
                arWidth[1] = 63;
                arWidth[2] = 126;
                arWidth[3] = 190;
                arWidth[4] = 318;
                DrawOrderTexture(m_textureGuideOrder, 5, arWidth);
                break;
            case csGlobal.TR1_Save:
                //Debug.Log("csGlobal.TR1_Save");
                m_textureGuideOrder[0] = m_textureGuide[0];
                m_textureGuideOrder[1] = m_textureGuide[1];
                m_textureGuideOrder[2] = m_textureGuide[2];
                arWidth[0] = 1;
                arWidth[1] = 63;
                arWidth[2] = 126;
                DrawOrderTexture(m_textureGuideOrder, 3, arWidth);
                break;
            case csGlobal.TR1_Yose1_DisplayProb:
                //Debug.Log("csGlobal.TR1_Yose1_DisplayProb");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[15];
                m_textureGuideOrder[3] = m_textureGuide[16];
                m_textureGuideOrder[4] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 268;
                arWidth[4] = 380;
                DrawOrderTexture(m_textureGuideOrder, 5, arWidth);
                break;
            case csGlobal.TR1_Yose1_Solve:
                //Debug.Log("csGlobal.TR1_Yose1_Solve");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[0];
                m_textureGuideOrder[2] = m_textureGuide[14];
                m_textureGuideOrder[3] = m_textureGuide[18];
                m_textureGuideOrder[4] = m_textureGuide[2];
                m_textureGuideOrder[5] = m_textureGuide[16];
                m_textureGuideOrder[6] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 156;
                arWidth[3] = 266;
                arWidth[4] = 391;
                arWidth[5] = 455;
                arWidth[6] = 567;
                DrawOrderTexture(m_textureGuideOrder, 7, arWidth);
                break;
            case csGlobal.TR1_Yose1_Incorrect_0:
            case csGlobal.TR1_Yose1_Incorrect_0_Answer:
                //Debug.Log("csGlobal.TR1_Yose1_Incorrect_0|TR1_Yose1_Incorrect_0_Answer");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[33];
                m_textureGuideOrder[3] = m_textureGuide[22];
                m_textureGuideOrder[4] = m_textureGuide[16];
                m_textureGuideOrder[5] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 342;
                arWidth[4] = 453;
                arWidth[5] = 565;
                DrawOrderTexture(m_textureGuideOrder, 6, arWidth);
                break;
            case csGlobal.TR1_Yose1_Incorrect_1:
                //Debug.Log("csGlobal.TR1_Yose1_Incorrect_1");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[33];
                m_textureGuideOrder[3] = m_textureGuide[22];
                m_textureGuideOrder[4] = m_textureGuide[16];
                m_textureGuideOrder[5] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 342;
                arWidth[4] = 453;
                arWidth[5] = 565;
                DrawOrderTexture(m_textureGuideOrder, 6, arWidth);
                break;
            case csGlobal.TR1_Yose1_Incorrect_1_Answer:
                //Debug.Log("csGlobal.TR1_Yose1_Incorrect_1_Answer");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[33];
                m_textureGuideOrder[3] = m_textureGuide[27];
                m_textureGuideOrder[4] = m_textureGuide[16];
                m_textureGuideOrder[5] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 342;
                arWidth[4] = 453;
                arWidth[5] = 565;
                DrawOrderTexture(m_textureGuideOrder, 6, arWidth);
                break;
            case csGlobal.TR1_Yose1_Incorrect_2:
                //Debug.Log("csGlobal.TR1_Yose1_Incorrect_2");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[33];
                m_textureGuideOrder[3] = m_textureGuide[22];
                m_textureGuideOrder[4] = m_textureGuide[16];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 342;
                arWidth[4] = 453;
                DrawOrderTexture(m_textureGuideOrder, 5, arWidth);
                break;
            case csGlobal.TR1_Yose1_Incorrect_2_Answer:
                //Debug.Log("csGlobal.TR1_Yose1_Incorrect_2_Answer");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[33];
                m_textureGuideOrder[3] = m_textureGuide[27];
                m_textureGuideOrder[4] = m_textureGuide[16];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 342;
                arWidth[4] = 453;
                DrawOrderTexture(m_textureGuideOrder, 5, arWidth);
                break;
            case csGlobal.TR1_Yose1_Correct_0:
                //Debug.Log("csGlobal.TR1_Yose1_Correct_0");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[19];
                m_textureGuideOrder[3] = m_textureGuide[20];
                m_textureGuideOrder[4] = m_textureGuide[16];
                m_textureGuideOrder[5] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 316;
                arWidth[4] = 428;
                arWidth[5] = 540;
                DrawOrderTexture(m_textureGuideOrder, 6, arWidth);
                break;
            case csGlobal.TR1_Yose1_Correct_1:
                //Debug.Log("csGlobal.TR1_Yose1_Correct_1");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[27];
                m_textureGuideOrder[3] = m_textureGuide[19];
                m_textureGuideOrder[4] = m_textureGuide[20];
                m_textureGuideOrder[5] = m_textureGuide[16];
                m_textureGuideOrder[6] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 302;
                arWidth[4] = 412;
                arWidth[5] = 524;
                arWidth[6] = 636;
                DrawOrderTexture(m_textureGuideOrder, 7, arWidth);
                break;
            case csGlobal.TR1_Yose1_Correct_2:
                //Debug.Log("csGlobal.TR1_Yose1_Correct_2");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[27];
                m_textureGuideOrder[3] = m_textureGuide[19];
                m_textureGuideOrder[4] = m_textureGuide[16];
                m_textureGuideOrder[5] = m_textureGuide[csGlobal.m_pyon + 30];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 302;
                arWidth[4] = 412;
                arWidth[5] = 524;
                DrawOrderTexture(m_textureGuideOrder, 6, arWidth);
                break;
            case csGlobal.TR1_Yose2_DisplayProb:
                //Debug.Log("csGlobal.TR1_Yose2_DisplayProb");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[15];
                m_textureGuideOrder[3] = m_textureGuide[16];
                m_textureGuideOrder[4] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 268;
                arWidth[4] = 380;
                DrawOrderTexture(m_textureGuideOrder, 5, arWidth);
                break;
            case csGlobal.TR1_Yose2_Solve:
                //Debug.Log("csGlobal.TR1_Yose2_Solve");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[0];
                m_textureGuideOrder[2] = m_textureGuide[14];
                m_textureGuideOrder[3] = m_textureGuide[18];
                m_textureGuideOrder[4] = m_textureGuide[2];
                m_textureGuideOrder[5] = m_textureGuide[16];
                m_textureGuideOrder[6] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 156;
                arWidth[3] = 266;
                arWidth[4] = 391;
                arWidth[5] = 455;
                arWidth[6] = 567;
                DrawOrderTexture(m_textureGuideOrder, 7, arWidth);
                break;
            case csGlobal.TR1_Yose2_Incorrect:
                //Debug.Log("csGlobal.TR1_Yose2_Incorrect");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[22];
                m_textureGuideOrder[3] = m_textureGuide[34];
                m_textureGuideOrder[4] = m_textureGuide[19];
                m_textureGuideOrder[5] = m_textureGuide[16];
                m_textureGuideOrder[6] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 317;
                arWidth[4] = 413;
                arWidth[5] = 523;
                arWidth[6] = 635;
                DrawOrderTexture(m_textureGuideOrder, 7, arWidth);
                break;
            case csGlobal.TR1_Yose2_Answer:
                //Debug.Log("csGlobal.TR1_Yose2_Answer");
                m_textureGuideOrder[0] = m_textureGuide[10];
                m_textureGuideOrder[1] = m_textureGuide[11];
                m_textureGuideOrder[2] = m_textureGuide[12];
                m_textureGuideOrder[3] = m_textureGuide[13];
                m_textureGuideOrder[4] = m_textureGuide[7];
                m_textureGuideOrder[5] = m_textureGuide[14];
                m_textureGuideOrder[6] = m_textureGuide[19];
                m_textureGuideOrder[7] = m_textureGuide[16];
                m_textureGuideOrder[8] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 108;
                arWidth[2] = 199;
                arWidth[3] = 291;
                arWidth[4] = 400;
                arWidth[5] = 495;
                arWidth[6] = 605;
                arWidth[7] = 715;
                arWidth[8] = 827;
                DrawOrderTexture(m_textureGuideOrder, 9, arWidth);
                break;
            case csGlobal.TR1_Yose2_Correct:
                //Debug.Log("csGlobal.TR1_Yose2_Correct");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[20];
                m_textureGuideOrder[3] = m_textureGuide[19];
                m_textureGuideOrder[4] = m_textureGuide[16];
                m_textureGuideOrder[5] = m_textureGuide[17];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 318;
                arWidth[4] = 428;
                arWidth[5] = 540;
                DrawOrderTexture(m_textureGuideOrder, 6, arWidth);
                break;
            case csGlobal.TR1_Yose2_Pass:
                //Debug.Log("csGlobal.TR1_Yose2_Pass");
                m_textureGuideOrder[0] = m_textureGuide[2];
                arWidth[0] = 1;
                DrawOrderTexture(m_textureGuideOrder, 1, arWidth);
                break;







            case csGlobal.Being_Save:
                //Debug.Log("csGlobal.Being_Save");
                DrawGuideBeingSaveLoad();
                break;
			case csGlobal.Being_Load:
                //Debug.Log("csGlobal.Being_Load");
                DrawGuideBeingSaveLoad();
				break;









            case csGlobal.ClearLastProb:
                //Debug.Log("csGlobal.ClearLastProb");
                m_textureGuideOrder[0] = m_textureGuide[7];
                m_textureGuideOrder[1] = m_textureGuide[14];
                m_textureGuideOrder[2] = m_textureGuide[19];
                m_textureGuideOrder[3] = m_textureGuide[16];
                m_textureGuideOrder[4] = m_textureGuide[csGlobal.m_pyon + 30];
                arWidth[0] = 1;
                arWidth[1] = 96;
                arWidth[2] = 206;
                arWidth[3] = 316;
                arWidth[4] = 428;
                DrawOrderTexture(m_textureGuideOrder, 5, arWidth);
                break;
        }
    }
    void DrawGuideBeingSaveLoad()
    {
		float py = m_fGuidePosY + 515 - GUIDE_SHOW_POS_Y;//csc 517

		int nTimer = 0;

		if ((isLoadingStatus) || (csGlobal.nStatus == csGlobal.Being_Load)) {
			MyDrawTexture2D (424, py, m_textureGuideLoading, true);
			nTimer = m_nTimer_Load;
		} else if (csGlobal.nStatus == csGlobal.Being_Save) {
			MyDrawTexture2D (424, py, m_textureGuideSaving, true);
			nTimer = m_nTimer_Save;
		}

		if (nTimer % 6 == 0) {
			MyDrawTexture2D(383, py, m_textureGuideWStone, true);
			MyDrawTexture2D(550, py, m_textureGuideWStone, true);

			MyDrawTexture2D(356, py, m_textureGuideWStone, true);
			MyDrawTexture2D(577, py, m_textureGuideWStone, true);

			MyDrawTexture2D(329, py, m_textureGuideWStone, true);
			MyDrawTexture2D(604, py, m_textureGuideWStone, true);
		}
		else if (nTimer % 6 == 1) {
			MyDrawTexture2D(383, py, m_textureGuideBStone, true);
			MyDrawTexture2D(550, py, m_textureGuideBStone, true);

			MyDrawTexture2D(356, py, m_textureGuideWStone, true);
			MyDrawTexture2D(577, py, m_textureGuideWStone, true);

			MyDrawTexture2D(329, py, m_textureGuideWStone, true);
			MyDrawTexture2D(604, py, m_textureGuideWStone, true);
		}
		else if (nTimer % 6 == 2) {
			MyDrawTexture2D(383, py, m_textureGuideBStone, true);
			MyDrawTexture2D(550, py, m_textureGuideBStone, true);

			MyDrawTexture2D(356, py, m_textureGuideBStone, true);
			MyDrawTexture2D(577, py, m_textureGuideBStone, true);

			MyDrawTexture2D(329, py, m_textureGuideWStone, true);
			MyDrawTexture2D(604, py, m_textureGuideWStone, true);
		}
		else if (nTimer % 6 == 3) {
			MyDrawTexture2D(383, py, m_textureGuideBStone, true);
			MyDrawTexture2D(550, py, m_textureGuideBStone, true);

			MyDrawTexture2D(356, py, m_textureGuideBStone, true);
			MyDrawTexture2D(577, py, m_textureGuideBStone, true);

			MyDrawTexture2D(329, py, m_textureGuideBStone, true);
			MyDrawTexture2D(604, py, m_textureGuideBStone, true);
		}
		else if (nTimer % 6 == 4) {
			MyDrawTexture2D(383, py, m_textureGuideWStone, true);
			MyDrawTexture2D(550, py, m_textureGuideWStone, true);

			MyDrawTexture2D(356, py, m_textureGuideBStone, true);
			MyDrawTexture2D(577, py, m_textureGuideBStone, true);

			MyDrawTexture2D(329, py, m_textureGuideBStone, true);
			MyDrawTexture2D(604, py, m_textureGuideBStone, true);
		}
		else {
			MyDrawTexture2D(383, py, m_textureGuideWStone, true);
			MyDrawTexture2D(550, py, m_textureGuideWStone, true);

			MyDrawTexture2D(356, py, m_textureGuideWStone, true);
			MyDrawTexture2D(577, py, m_textureGuideWStone, true);

			MyDrawTexture2D(329, py, m_textureGuideBStone, true);
			MyDrawTexture2D(604, py, m_textureGuideBStone, true);
		}
    }
    void DrawOrderTexture(Texture2D[] tx, int nTx, float[] ar)
    {
        if (nTx < 1)
            return;
		float py = m_fGuidePosY + ( GUIDE_HIDE_POS_Y - GUIDE_SHOW_POS_Y ) - 4;
		MyDrawTexture2D(1, py, tx[0], m_bShowGuideItem[0]);
        
        float oldX;
        oldX = 9;
        for (int i = 1; i < nTx; i++ )
        {
            float x;
			x = ar[i];
			MyDrawTexture2D(x, py, tx[i], m_bShowGuideItem[i]);
            oldX = x;
        }
    }

	public void SetTimer_Save()
	{
		m_nTimer_Save = 0;
		timerlastTime_Save = Time.time;
	}

	public void KillTimer_Save()
	{
		m_nTimer_Save = -1;
		timerlastTime_Save = Time.time;
	}

	void OnTimer_Save()
	{
		if (m_nTimer_Save >= 0) {
			if (csGlobal.nStatus != csGlobal.Being_Save)
				KillTimer_Save ();
			else
				m_nTimer_Save = (m_nTimer_Save + 1) % 6;
		}
	}

	public void SetTimer_Load()
	{
		m_nTimer_Load = 0;
		timerlastTime_Load = Time.time;
	}

	public void KillTimer_Load()
	{
		m_nTimer_Load = -1;
		timerlastTime_Load = Time.time;
	}

	void OnTimer_Load()
	{
		if (m_nTimer_Load >= 0) {
			if ( (isLoadingStatus) || (csGlobal.nStatus == csGlobal.Being_Load) )
				m_nTimer_Load = (m_nTimer_Load + 1) % 6;
			else
				KillTimer_Load ();

		}
	}

	void GetTrophyState()
	{
		m_nTrophyState = 100;
		#if UNITY_EDITOR || UNITY_STANDALONE
		m_nTrophyState = csGlobal.g_nTrophyState;
		#elif UNITY_PSP2	

		for (int i = csGlobal.TROPHY_TITLE; i >= csGlobal.TROPHY_ALL; i--) {
			if (csTrophy.instance.isUnlocked (i)) {
				m_nTrophyState = i;
			}
		}

		#endif
	}
}
