using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using IgoGame;
public class csYose : MonoBehaviour {

    public GameObject BgAudioSource;
    public AudioClip BgAudioClip;

    public GameObject txtTitle;
    public GameObject txtCaption;
    public GameObject MainMenu;
    public GameObject LI;
    public GameObject dialog;
    public GameObject guideObj;

    Texture txBoard;

    Texture txMesWnd;
    Texture[] txChara = new Texture[3];
    Texture txCharacter;
    Texture txHistory;
    Texture txSucess;
    Texture txFailure;
    Texture txResult;
    Texture txBStone;
    Texture txWStone;
    Texture txAnswerWnd;
    Texture[] txNumber = new Texture[10];
    Texture[] txAnswer = new Texture[3];
    Texture txUpArrow;
    Texture txDownArrow;
    Texture[] txUpArrowState = new Texture[3];
    Texture[] txDownArrowState= new Texture[3];
    Texture[] txReturnArrowState = new Texture[3];
    Texture[] txNextArrowState = new Texture[3];
    Texture txReturnArrow;
    Texture txNextArrow;
    Texture[] txWNumber = new Texture[42];
    Texture[] txBNumber = new Texture[42];
	Texture[] txSymbol = new Texture[2];
    //template
    Rect rcDraw;

    GUIStyle style;

	int nTargetKind;
	int[] tempArray = new int[10];
	int tempArrayCount;

    int nBStones;
    int nWStones;
	int nProblemStones;
	int nSymbolABCDStones;
    int nSolveStones;
    // int Target;
    int[] blackStone = new int[50];
    int[] whiteStone = new int[50];
	int[] problemStone = new int[50];
	int[] symbolsABCD = new int[50];
    int[] solveStone = new int[50];
	bool bFirstStoneInProblem;
    bool isQuestion;
    int Answer;
    int Solve;
    bool isInit = false;

    int nAnswerNum;
    bool bFirstStoneInAnswer;
    int nAnswerKind;
    int nStatus;
    
    const int Problem_Display = 1;
    const int Problem_Solve = 2;
    const int Problem_Correct = 3;
    const int Problem_Incorrect = 4;
    const int Problem_Answer = 5;
    const int Problem_Answer2 = 6;

	const int MAX_YOSE_PROBLEM = 30;
	const int YOSE_SIMPLE_PROBLEM = 3;

    const int ABCD = 1;
    const int NUM = 2;

    int nYoseType;
    int nCurProb;
    int nCurProbSize;
    int nBoardSize;

    string sProblem;
    // string sFailure;
    float pressTime, responseTime;

	private bool m_bTimerEnable;
	private bool m_bKeyEnable;

	bool isTimer = true;

	const float TIMER_INTERVAL_VIEW_CORRECT_ANSWER = 1.0f;
	float timerlastTime_ViewCorrectAnswer;
	int m_nTimer_ViewCorrectAnswer;

	int m_nShowSelect;
	const float TIMER_INTERVAL_ANIM_ANSWER = 0.1f;
	float timerlastTime_AnimAnswer;
	int m_nTimer_AnimAnswer;

    //FirstSun
    Texture txBtnMenu;
    Texture txBtnMenuFocus;
    //Texture txBtnPrevMove;
    //Texture txBtnNextMove;
    Texture txBtnAnswer;
    Texture txBtnUndo;
    //Texture txBtnBack;
    //Texture txBtnMovOn;
    Texture txMainBtn;
    Texture txMainBtnFocus;
    bool isMenuBtnDown = false;
    //bool isPrevMoveBtnDown = false;
    //bool isNextMoveBtnDown = false;
    bool isAnswerBtnDown = false;
    bool isUndoBtnDown = false;
    //bool isBackBtnDown = false;
    //bool isMovOnBtnDown = false;
    // Use this for initialization
    void Start () {
        
	}

    // Update is called once per frame
    void Update()
    {
        //< No.270	
        csGuide guide = guideObj.GetComponent<csGuide>();
		if (guide.isLoadingStatus) {
			guide.isLoadingStatus = false;
			guide.KillTimer_Load ();
		}
        //>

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

        if (csGlobal.isWaitingProb2Li == true)
        {
            csGlobal.colorOut.a = 1.0f;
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
        if (csGlobal.nStatus == csGlobal.LI1_ProbList)
            return;

        if (dialog.activeSelf == true)
            return;

		if (isTimer == true)
		{
			if (Time.time - timerlastTime_ViewCorrectAnswer > TIMER_INTERVAL_VIEW_CORRECT_ANSWER)
			{
				timerlastTime_ViewCorrectAnswer = Time.time;
				OnTimer_ViewCorrectAnswer ();
			}

			if (Time.time - timerlastTime_AnimAnswer > TIMER_INTERVAL_ANIM_ANSWER)
			{
				timerlastTime_AnimAnswer = Time.time;
				OnTimer_AnimAnswer ();
			}
		}

		if (!m_bKeyEnable)
			return;
		
        ProcessGuide();
        //txtTitle.GetComponent<Text>().text = "中級編 1-5\n ヨセ①(ヨセ問題)";
        
        if (isInit == true)
            return;
        
            
	}

    public void OnActive()
    {
		csGlobal.SetStatus(csGlobal.TR1_Yose1_DisplayProb);
        isInit = true;
        if (csGlobal.m_pyon == 2 && csGlobal.m_kwon == 0 && csGlobal.m_jang == 4)
            nYoseType = 1;
        else if (csGlobal.m_pyon == 2 && csGlobal.m_kwon == 1 && csGlobal.m_jang == 4)
            nYoseType = 2;
        else
            return;

        nCurProbSize = 30;
        csCommon.instance.m_nCurProbSize = nCurProbSize;
        InitializeGame();
        OnLoadResources();
        OnShowWindow();
        isInit = false;
    }
    void InitializeGame()
    {
        nWStones = 0;
        nBStones = 0;
        nBoardSize = 13;
        Answer = 1;
        // sFailure = "残念、不正解です。";
        nStatus = Problem_Display;
		csGlobal.SetStatus (csGlobal.TR1_Yose1_DisplayProb);

		m_bTimerEnable = true;
		m_bKeyEnable = true;
		isTimer = true;
		timerlastTime_ViewCorrectAnswer = Time.time;

		KillTimer_ViewCorrectAnswer ();
		KillTimer_AnimAnswer ();
		m_nShowSelect = 1;
    }
    void OnLoadResources()
    {
        int i;
		txBoard = Resources.Load<Texture>("PNG/board/COMN_board19trim");//No.234 // txBoard = Resources.Load<Texture>("PNG/board/COMN_board13");

        txMesWnd = Resources.Load<Texture>("PNG/COMN/COMN_txt_window");
        txChara[0] = Resources.Load<Texture>("PNG/COMN/COMN_chara_normal_1");
        txChara[1] = Resources.Load<Texture>("PNG/COMN/COMN_chara_correct");
        txChara[2] = Resources.Load<Texture>("PNG/COMN/COMN_chara_incorrect");
        txHistory = Resources.Load<Texture>("PNG/TR-1/TR1_clear");
        txBStone = Resources.Load<Texture>("PNG/13Road/bstone13");
        txWStone = Resources.Load<Texture>("PNG/13Road/wstone13");
        txAnswerWnd = Resources.Load<Texture>("PNG/TR-1/TR1_window_s");
        txSucess = Resources.Load<Texture>("PNG/TR-1/TR1_correct");
        txFailure = Resources.Load<Texture>("PNG/TR-1/TR1_incorrect");
        
        txCharacter = txChara[0];
        for (i = 0; i < 10; i++ )
        {
            txNumber[i] = Resources.Load<Texture>("PNG/LI-1/LI1_number_" + i);
        }
        for (i = 0; i < 2; i++ )
        {
            txAnswer[i] = Resources.Load<Texture>("PNG/TR-1/TR1_answer" + (i + 1));
        }
        txAnswer[2] = Resources.Load<Texture>("PNG/TR-1/TR1_answer0");
        for (i = 0; i < 3; i++ )
        {
            txUpArrowState[i] = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_up_" + (i + 1));
            txDownArrowState[i] = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_down_" + (i + 1));
            txReturnArrowState[i] = Resources.Load<Texture>("PNG/TR-1/TR1_btn_retrun_" + (i + 1));
            txNextArrowState[i] = Resources.Load<Texture>("PNG/TR-1/TR1_btn_next_" + (i + 1));
        }
        for (i = 1; i <= 41; i++)
        {
            string num;
			num = string.Format ("{0:00}", i);
            txBNumber[i] = Resources.Load<Texture>("PNG/13Road/COMN_stone13NumB_" + num);
			txWNumber[i] = Resources.Load<Texture>("PNG/13Road/COMN_stone13NumW_" + num);
        }

		txSymbol[0] = Resources.Load<Texture>("PNG/13Road/COMN_stone13TextB_04");
		txSymbol[1] = Resources.Load<Texture>("PNG/13Road/COMN_stone13TextB_05");

        txUpArrow = txUpArrowState[0];
        txDownArrow = txDownArrowState[0];
        txReturnArrow = txReturnArrowState[0];
        txNextArrow = txNextArrowState[0];
        rcDraw = new Rect();

        //csc
        txMainBtn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn");
        txMainBtnFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_cursor");
        txBtnMenu = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_menu1");
        txBtnMenuFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_menu_cursor1");
        //txBtnPrevMove = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Return-one-hand");
        //txBtnNextMove = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Move-one-step");
        txBtnAnswer = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_answer");
        txBtnUndo = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Undoing");
        //txBtnBack = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Return");
        //txBtnMovOn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_move-on");
    }
    void OnShowWindow()
    {
        nCurProb = csCommon.instance.m_nCurProb;
        LoadYoseProblem(); 
		Problem_Set ();
    }
    void DrawTextByFont(float x, float y, float width, float height, int nFont, int position, string str)
    {
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = width * csGlobal.scaleW;
        rcDraw.height = height * csGlobal.scaleH;
        style = GUI.skin.label;
        style.fontSize = (int)(nFont * csGlobal.scaleW);
        if (position == 0)
            style.alignment = TextAnchor.UpperLeft;
        else if (position == 1)
            style.alignment = TextAnchor.MiddleCenter;
        else if (position == 2)
            style.alignment = TextAnchor.UpperCenter;
        else
            style.alignment = TextAnchor.UpperLeft;
        GUI.Label(rcDraw, str, style);
    }
    void LoadYoseProblem()
    {
        
        string sPath;
        if (nYoseType == 1)
            sPath = "Data/problem/gonode/";
        else
            sPath = "Data/problem/yose/";

        sPath = sPath + (nCurProb + 1);

        if (nYoseType == 1)
        {
			sPath += ".bytes";

            //read file buffer
			string[] strData = csData.readStringsFromFile(sPath);

			nBStones = 0;
			nWStones = 0;
			nProblemStones = 0;
			nSymbolABCDStones = 0;

			if (strData[0] == "﻿B")
				bFirstStoneInProblem = true;
			else
				bFirstStoneInProblem = false;
			
            sProblem = strData[1];
            sProblem = sProblem.Replace("@", "");

            ReadIntFromString(strData[2], ref blackStone, ref nBStones);
            ReadIntFromString(strData[3], ref whiteStone, ref nWStones);
            
			tempArrayCount = 0;
            ReadIntFromString(strData[4], ref tempArray, ref tempArrayCount);
            nTargetKind = 0;

			int n = 0;
			for (int i = 0; i < tempArrayCount; i++) {
				if (tempArray [i] == 888) {
					nTargetKind = ABCD;
					n = -1;
				}
				if ((nTargetKind == ABCD) && (n >= 0)) {
					symbolsABCD [nSymbolABCDStones] = tempArray [i];
					nSymbolABCDStones++;
				} else if ((nTargetKind != ABCD) && (n >= 0)) {
					if (tempArray [i] != 999) {
						problemStone[nProblemStones] = tempArray [i];
						nProblemStones++;
					}
				}

				n++;

				if (n >= 50)
					break;
			}

            ReadIntFromString(strData[5], ref tempArray, ref tempArrayCount);
            Solve = tempArray[0];
            Answer = 1;
        }
    }
    void OnGUI()
    {
        GUI.depth = 2;
        GUI.color = csGlobal.colorOut;
        
        if (csGlobal.isWaitingReturnLi2Prob)
            GUI.color = Color.white;
        else
            GUI.color = csGlobal.colorOut;
        if (csGlobal.isWaitingProb2Li)
            GUI.color = Color.white;
        DrawBackground();
    }
    void DrawBackground()
    {
        // csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground);
        if (txBoard != null)
        {
            MyDrawTexture(0, 0, txBoard);
        }

        //switch (nStatus)
        //{
        //    case Problem_Correct:
        //        MyDrawTexture(648, 175, txChara[1]);//632
        //        break;
        //    case Problem_Incorrect:
        //        MyDrawTexture(648, 175, txChara[2]);//632
        //        break;
        //    default:
        //        MyDrawTexture(648, 175, txChara[0]);//632
        //        break;
        //}
        csGlobal.DrawTextByFont(562, 7, 300, 50, 25, 0, "中級編 1-5");
        csGlobal.DrawTextByFont(587, 34, 300, 50, 25, 0, "ヨセ①(ヨセ問題)");
        string strNum = "", strProbSize = "030";
        if (nCurProb + 1 < 10)
            strNum = "00" + (nCurProb + 1);
        else if (nCurProb + 1 < 100)
            strNum = "0" + (nCurProb + 1);
        else
            strNum = "" + (nCurProb + 1);

        if (nCurProb == nCurProbSize - 1)
            MyDrawTexture(849, 89, txNextArrowState[2]);
        else
            MyDrawTexture(849, 89, txNextArrow);

        if (nCurProb == 0)
            MyDrawTexture(602, 89, txReturnArrowState[2]);
        else
            MyDrawTexture(602, 89, txReturnArrow);
        csGlobal.DrawTextByFont(654, 91, 190, 40, 25, 0, "問題 (" + strNum + "/" + strProbSize + ")");
        //MyDrawTexture(593, 105, )
        //txtCaption.GetComponent<Text>().text = "問題 (" + strNum + "/" + (30) + ")";
		if (csCommon.instance.m_byProblem[2].data[ 0, 4, csCommon.instance.m_nCurProb + 1] > 0)
        {

            MyDrawTexture(603, 184, txHistory);
            //m_HistoryView.draw(655, 331);
        }
        int i, x, y;
        for (i = 0; i < nBStones; i++)
        {
            //draw black stones
            if (blackStone[i] == 999)
                break;
            x = blackStone[i] % 20;
            y = blackStone[i] / 20;
            DrawRotate180(x, y, nBoardSize, txBStone);
            //pt = ConvertPos_Logic2Real(nBoardSize, x, y);
            //DrawStone(pt, txBStone);
        }
        for (i = 0; i < nWStones; i++)
        {
            //draw white stones
            if (whiteStone[i] == 999)
                break;
            x = whiteStone[i] % 20;
            y = whiteStone[i] / 20;
            DrawRotate180(x, y, nBoardSize, txWStone);
            //pt = ConvertPos_Logic2Real(nBoardSize, x, y);
            //DrawStone(pt, txWStone);
        }
        
        switch (nStatus)
        {
			case Problem_Display:
				DrawProblem ();
                //MyDrawTexture(632, 147, txChara[0]);
                MyDrawTexture(0, 360 - 3, txMesWnd);
                style = GUI.skin.label;
                style.fontSize = (int)(25 * csGlobal.scaleW);
                style.alignment = TextAnchor.UpperLeft;
                csGlobal.DrawTextInTxtWindow(1, sProblem);//GUI.Label(new Rect(41 * csGlobal.scaleW + csGlobal.left, 364 * csGlobal.scaleH + csGlobal.upper, 611 * csGlobal.scaleW, 500 * csGlobal.scaleH), sProblem, style);
                switch (nStatus)
                {
                    case Problem_Correct:
                        MyDrawTexture(648, 175, txChara[1]);//632
                        break;
                    case Problem_Incorrect:
                        MyDrawTexture(648, 175, txChara[2]);//632
                        break;
                    default:
                        MyDrawTexture(648, 175, txChara[0]);//632
                        break;
                }

                break;
            case Problem_Solve:
				DrawProblem ();

                switch (nStatus)
                {
                    case Problem_Correct:
                        MyDrawTexture(648, 175, txChara[1]);//632
                        break;
                    case Problem_Incorrect:
                        MyDrawTexture(648, 175, txChara[2]);//632
                        break;
                    default:
                        MyDrawTexture(648, 175, txChara[0]);//632
                        break;
                }

                //MyDrawTexture(632, 147, txChara[0]);
                if (Answer <= 1)
                    MyDrawTexture(743, 450/*446*/, txDownArrowState[2]);
                else
                    MyDrawTexture(743, 450/*446*/, txDownArrow);
                if (Answer >= 99)
                    MyDrawTexture(743, 364/*368*/, txUpArrowState[2]);
                else
                    MyDrawTexture(743, 364/*368*/, txUpArrow);
                
                MyDrawTexture(639, 386, txAnswerWnd);
				if ((m_nShowSelect % 2) == 1) 
                	DrawNumber(639, 386, Answer);
                break;
            case Problem_Incorrect:
				DrawProblem ();

                switch (nStatus)
                {
                    case Problem_Correct:
                        MyDrawTexture(648, 175, txChara[1]);//632
                        break;
                    case Problem_Incorrect:
                        MyDrawTexture(648, 175, txChara[2]);//632
                        break;
                    default:
                        MyDrawTexture(648, 175, txChara[0]);//632
                        break;
                }

                // MyDrawTexture(632, 147, txChara[2]);

                style = GUI.skin.label;
                style.fontSize = (int)(25 * csGlobal.scaleW);
                style.alignment = TextAnchor.UpperLeft;
                
                if (Answer <= 1)
                    MyDrawTexture(743, 450/*446*/, txDownArrowState[2]);
                else
                    MyDrawTexture(743, 450/*446*/, txDownArrow);
                if (Answer >= 99)
                    MyDrawTexture(743, 364/*368*/, txUpArrowState[2]);
                else
                    MyDrawTexture(743, 364/*368*/, txUpArrow);

                MyDrawTexture(639, 386, txAnswerWnd);
                DrawNumber(639, 386, Answer);
                MyDrawTexture(43, 42, txFailure);
                //MyDrawTexture(0, 360, txMesWnd);
                //csGlobal.DrawTextInTxtWindow(1, sFailure);//GUI.Label(new Rect(41 * csGlobal.scaleW + csGlobal.left, 364 * csGlobal.scaleH + csGlobal.upper, 611 * csGlobal.scaleW, 500 * csGlobal.scaleH), sFailure, style);
                break;
            case Problem_Correct:
				DrawProblem ();

                switch (nStatus)
                {
                    case Problem_Correct:
                        MyDrawTexture(648, 175, txChara[1]);//632
                        break;
                    case Problem_Incorrect:
                        MyDrawTexture(648, 175, txChara[2]);//632
                        break;
                    default:
                        MyDrawTexture(648, 175, txChara[0]);//632
                        break;
                }

                //MyDrawTexture(632, 147, txChara[1]);

                if (Answer <= 1)
                    MyDrawTexture(743, 450/*446*/, txDownArrowState[2]);
                else
                    MyDrawTexture(743, 450/*446*/, txDownArrow);
                if (Answer >= 99)
                    MyDrawTexture(743, 364/*368*/, txUpArrowState[2]);
                else
                    MyDrawTexture(743, 364/*368*/, txUpArrow);
                
                MyDrawTexture(639, 386, txAnswerWnd);
                DrawNumber(639, 386, Answer);
                MyDrawTexture(43, 32, txSucess);
                break;
            case Problem_Answer:
            case Problem_Answer2:
                //MyDrawTexture(632, 147, txChara[0]);
                if (Answer <= 1)
                    MyDrawTexture(743, 450/*446*/, txDownArrowState[2]);
                else
                    MyDrawTexture(743, 450/*446*/, txDownArrow);
                if (Answer >= 99)
                    MyDrawTexture(743, 364/*368*/, txUpArrowState[2]);
                else
                    MyDrawTexture(743, 364/*368*/, txUpArrow);
                
                MyDrawTexture(639, 386, txAnswerWnd);
                DrawNumber(639, 386, Answer);
                MyDrawTexture(345, 265, txAnswerWnd);
                DrawNumber(345, 265, Solve);
				if (nCurProb < YOSE_SIMPLE_PROBLEM)
                    MyDrawTexture(302, 242, txAnswer[2]);
                else
                    MyDrawTexture(302, 242, txAnswer[nAnswerNum - 1]);
                MyDrawTexture(0, 360 - 3, txMesWnd);
                DrawAnswer();

                switch (nStatus)
                {
                    case Problem_Correct:
                        MyDrawTexture(648, 175, txChara[1]);//632
                        break;
                    case Problem_Incorrect:
                        MyDrawTexture(648, 175, txChara[2]);//632
                        break;
                    default:
                        MyDrawTexture(648, 175, txChara[0]);//632
                        break;
                }

                style = GUI.skin.label;
                style.fontSize = (int)(25 * csGlobal.scaleW);
                style.alignment = TextAnchor.UpperLeft;
                csGlobal.DrawTextInTxtWindow(1, sProblem);//GUI.Label(new Rect(41 * csGlobal.scaleW + csGlobal.left, 364 * csGlobal.scaleH + csGlobal.upper, 611 * csGlobal.scaleW, 500 * csGlobal.scaleH), sProblem, style);
                
                break;
        }
        
        // if (csSaveData.instance.IsVisibleListWnd ())
        // 	csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground_Black);
        //csc add
        //if (isMenuBtnDown)
        //    csGlobal.MyDrawTexture(889, 13, txBtnMenuFocus);
        //else
        //    csGlobal.MyDrawTexture(889, 13, txBtnMenu);
        ////csGlobal.MyDrawTexture(800, 20, txBtnMenu);

        //if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
        //        (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer) ||
        //        (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2))
        //{
        //    if (nStatus == Problem_Incorrect
        //        || nStatus == Problem_Correct
        //        || nStatus == Problem_Answer
        //        || nStatus == Problem_Answer2)
        //    {
        //        if (isAnswerBtnDown)
        //            csGlobal.MyDrawTexture(674, 492, txMainBtnFocus);
        //        else
        //            csGlobal.MyDrawTexture(674, 492, txMainBtn);
        //        csGlobal.MyDrawTexture(674, 492, txBtnAnswer);
        //    }
        //}

        //if (csGlobal.nStatus == csGlobal.TR1_Yose1_Solve
        //    || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) 
        //    || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer)
        //    || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) 
        //    || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) 
        //    || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) 
        //    || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer) 
        //    || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_0) 
        //    || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1) 
        //    || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2))
        //{
        //    //
        //    if (isUndoBtnDown)
        //        csGlobal.MyDrawTexture(811, 492, txMainBtnFocus);
        //    else
        //        csGlobal.MyDrawTexture(811, 492, txMainBtn);
        //    csGlobal.MyDrawTexture(811, 492, txBtnUndo);
        //}

       
        

        //////
        ////if (isPrevMoveBtnDown)
        ////    csGlobal.MyDrawTexture(25, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(25, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(25, 500, txBtnPrevMove);
        //////
        ////if (isNextMoveBtnDown)
        ////    csGlobal.MyDrawTexture(170, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(170, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(170, 500, txBtnNextMove);
        ////

        //////
        ////if (isBackBtnDown)
        ////    csGlobal.MyDrawTexture(650, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(650, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(650, 500, txBtnBack);
        //////
        ////if (isMovOnBtnDown)
        ////    csGlobal.MyDrawTexture(785, 500, txMainBtnFocus);
        ////else
        ////    csGlobal.MyDrawTexture(785, 500, txMainBtn);
        ////csGlobal.MyDrawTexture(785, 500, txBtnMovOn);

    }
    void DrawProblem()
	{
		if (nStatus == Problem_Answer || nStatus == Problem_Answer2)
			return;
		
		int i;
		int x, y;
		for (i = 0; i < nProblemStones; i++)
		{
			//draw black stones
			if (problemStone[i] == 999)
				break;
			
			x = problemStone[i] % 20;
			y = problemStone[i] / 20;
			if (bFirstStoneInProblem == true)
			{
				if (i % 2 == 0)
				{
					DrawRotate180(x, y, nBoardSize, txBStone);
					DrawRotate180(x, y, nBoardSize, txWNumber[i + 1]);
				}
				else
				{
					DrawRotate180(x, y, nBoardSize, txWStone);
					DrawRotate180(x, y, nBoardSize, txBNumber[i + 1]);
				}
			}
			else
			{
				if (i % 2 == 1)
				{
					DrawRotate180(x, y, nBoardSize, txBStone);
					DrawRotate180(x, y, nBoardSize, txWNumber[i + 1]);
				}
				else
				{
					DrawRotate180(x, y, nBoardSize, txWStone);
					DrawRotate180(x, y, nBoardSize, txBNumber[i + 1]);
				}
			}
		}

		for (i = 0; i < nSymbolABCDStones; i++)
		{
			if (symbolsABCD[i] == 999)
				break;

			if (i >= 2)
				break;

			x = symbolsABCD[i] % 20;
			y = symbolsABCD[i] / 20;

			DrawRotate180(x, y, nBoardSize, txSymbol[i]);
		}

	}
    void DrawAnswer()
    {
        int i;
        int x, y;
        for (i = 0; i < nSolveStones; i++)
        {
            //draw black stones
            if (solveStone[i] == 999)
                break;
            x = solveStone[i] % 20;
            y = solveStone[i] / 20;
            if (bFirstStoneInAnswer == true)
            {
                if (i % 2 == 0)
                {
                    DrawRotate180(x, y, nBoardSize, txBStone);
                    DrawRotate180(x, y, nBoardSize, txWNumber[i + 1]);
                }
                else
                {
                    DrawRotate180(x, y, nBoardSize, txWStone);
                    DrawRotate180(x, y, nBoardSize, txBNumber[i + 1]);
                }
            }
            else
            {
                if (i % 2 == 1)
                {
                    DrawRotate180(x, y, nBoardSize, txBStone);
                    DrawRotate180(x, y, nBoardSize, txWNumber[i + 1]);
                }
                else
                {
                    DrawRotate180(x, y, nBoardSize, txWStone);
                    DrawRotate180(x, y, nBoardSize, txBNumber[i + 1]);
                }
            }
            
            //pt = ConvertPos_Logic2Real(nBoardSize, x, y);
            //DrawStone(pt, txBStone);
        }

		for (i = 0; i < nSymbolABCDStones; i++)
		{
			if (symbolsABCD[i] == 999)
				break;

			if (i >= 2)
				break;

			x = symbolsABCD[i] % 20;
			y = symbolsABCD[i] / 20;

			DrawRotate180(x, y, nBoardSize, txSymbol[i]);
		}
    }
    void DrawRotate180(int x, int y, int nBoardSize, Texture tx)
    {
        x = 18 - x;
        y = 18 - y;
        Vector2 pt;
        pt = ConvertPos_Logic2Real(nBoardSize, x, y);
        DrawStone(pt, tx);
    }
    void DrawStone(Vector2 pt, Texture tx) {
        MyDrawTexture(pt.x, pt.y, tx);
    }
    void MyDrawTexture(float x, float y, Texture tx)
    {
        if (tx == null)
        {
            Debug.LogWarning("csYose.MyDrawTexture: Texture is null, skipping draw");
            return;
        }
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW / 2;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleH / 2;//csc scale
        GUI.DrawTexture(rcDraw, tx);
    }
    void MyDrawTexture2(float x, float y, Texture tx)
    {
        if (tx == null)
        {
            Debug.LogWarning("csYose.MyDrawTexture2: Texture is null, skipping draw");
            return;
        }
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleH;//csc scale
        GUI.DrawTexture(rcDraw, tx);
    }
    void ReadIntFromString(string src, ref int[] dest, ref int length)
    {
        string[] separator = { "," };
        string[] strData = src.Split(separator, System.StringSplitOptions.RemoveEmptyEntries);
        int len = strData.Length;
        for (int i = 0; i < len; i ++ )
        {
            dest[i] = System.Convert.ToInt32(strData[i]);
        }
        length = len;
    }
    Vector2 ConvertPos_Logic2Real(int nBoardSize, int x, int y)
    {
        Vector2 ret = Vector2.one;

        switch (nBoardSize)
        {
            case 19:
                {
                    ret.x = 10 + x * 27;
                    ret.y = 10 + y * 27;
                }
                break;
            case 13:
                {
                    //ret.x = 0 + x * 41;//csc remove
                    //ret.y = 0 + y * 41;//csc remove
                    ret.x = 0 + x * 40.5f;//csc add
                    ret.y = 0 + y * 40.5f;//csc add
                }
                break;
            case 9:
                {
                    ret.x = -8 + x * 60;
                    ret.y = -4 + y * 60;
                }
                break;
            case 6:
                {
                    ret.x = -15 + x * 90;
                    ret.y = -15 + y * 90;
                }
                break;
        }

        return ret;
    }
    void DrawNumber(float wndX, float wndY, int n)
    {
        if (n >= 100)
            return;
        string m_sSelect = "" + n;
        
        csGlobal.DrawTextByFont(wndX, wndY, txAnswerWnd.width / 2, txAnswerWnd.height / 2, 36, csGlobal.Text_MiddleCenter, m_sSelect);
    }
    void LoadYoseAnswer()
    {
        string sPath;
        if (nYoseType == 1)
            sPath = "Data/problem/gonode/";
        else
            sPath = "Data/problem/yose/";

        sPath = sPath + (nCurProb + 1);

        if (nYoseType == 1)
			sPath = sPath + "-" + nAnswerNum + ".bytes";

		nBStones = 0;
		nWStones = 0;
		nSolveStones = 0;
		nSymbolABCDStones = 0;

		string[] strData = csData.readStringsFromFile(sPath);
		if (strData[0] == "﻿B")
            bFirstStoneInAnswer = true;
        else
            bFirstStoneInAnswer = false;
        sProblem = strData[1];
        sProblem = sProblem.Replace("@", "");
        ReadIntFromString(strData[2], ref blackStone, ref nBStones);
        ReadIntFromString(strData[3], ref whiteStone, ref nWStones);
        ReadIntFromString(strData[4], ref solveStone, ref nSolveStones);

		ReadIntFromString(strData[6], ref symbolsABCD, ref nSymbolABCDStones);
        
    }
    
    void CheckAnswer()
    {
        if (Solve == Answer)
        {
            nStatus = Problem_Correct;
			if (nCurProb < YOSE_SIMPLE_PROBLEM)
				csGlobal.SetStatus(csGlobal.TR1_Yose1_Correct_0);
			else if (nCurProb + 1 < MAX_YOSE_PROBLEM)
				csGlobal.SetStatus(csGlobal.TR1_Yose1_Correct_1);
			else
				csGlobal.SetStatus(csGlobal.TR1_Yose1_Correct_2);

            csGlobal.SetCheckProblem();
            csGlobal.SoundEffect(csGlobal.SOUND_OK);
            txCharacter = txChara[1];

			SetTimer_ViewCorrectAnswer();
			m_bKeyEnable = false;
        }
        else
        {
            nStatus = Problem_Incorrect;
			if (nCurProb < YOSE_SIMPLE_PROBLEM)
				csGlobal.SetStatus(csGlobal.TR1_Yose1_Incorrect_0);
			else if (nCurProb + 1 < MAX_YOSE_PROBLEM)
				csGlobal.SetStatus(csGlobal.TR1_Yose1_Incorrect_1);
			else
				csGlobal.SetStatus(csGlobal.TR1_Yose1_Incorrect_2);
			
            csGlobal.SoundEffect(csGlobal.SOUND_NO);
            txCharacter = txChara[2];
        }
    }

	void Problem_Set() {
		KillTimer_ViewCorrectAnswer ();
		KillTimer_AnimAnswer ();
		m_nShowSelect = 1;
	}

    void NextProblem() {
		csGlobal.SetStatus(csGlobal.TR1_Yose1_DisplayProb);
        if (nCurProb >= nCurProbSize - 1)
            return;
        nCurProb++;
        csCommon.instance.m_nCurProb = nCurProb;
        LoadYoseProblem();
		Problem_Set ();
        nStatus = Problem_Display;
    }
    void TryAgainProblem()
    {
		csGlobal.SetStatus(csGlobal.TR1_Yose1_DisplayProb);
        LoadYoseProblem();
		Problem_Set ();
		nStatus = Problem_Display;
    }
    void GotoMainMenu()
    {
        //csGlobal.SetStatus(csGlobal.B2_MainMenu);
        //gameObject.SetActive(false);
        //objMainMenu.SetActive(true);
		csCommon.instance.m_nAryProb[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang] = (byte)csCommon.instance.m_nCurProb;

		csGlobal.AutoSaveGameData();
		StartCoroutine("WaitingProb2Main");
    }
    public IEnumerator WaitingProb2Main()
    {
        csGlobal.lastTime = Time.time;
        csGlobal.isWaitingOut = true;
        
        yield return new WaitForSeconds(csGlobal.inverval_SceneJump);

        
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
        csGlobal.SetStatus(csGlobal.B2_MainMenu);
        gameObject.SetActive(false);
        csGlobal.colorOut.a = 0;
        csGlobal.isWaitingOut = false;
        MainMenu.SetActive(true);
        //csGuide guideScript = MainMenu.GetComponent<csGuide>();
        //guideScript.IsVisible(true);
        csGlobal.lastTime = Time.time;
        csGlobal.isWaitingIn = true;
        yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
        csGlobal.isWaitingIn = false;
        csGlobal.colorOut.a = 1;
    }
    void GotoProbList()
    {
        csGlobal.SoundEffect(csGlobal.SOUND_SET);//SOUND_WINDOWS
        csGuide guideScript = guideObj.GetComponent<csGuide>();
        // guideScript.MakeVisible(false);
        csGlobal.GotoScene(gameObject, LI);
    }
    void SolveProblem1()
    {
        csGlobal.SoundEffect(csGlobal.SOUND_ANSWER);
        nAnswerNum = 1;
        nStatus = Problem_Answer;
        
        LoadYoseAnswer();

    }
    void SolveProblem2()
    {
        csGlobal.SoundEffect(csGlobal.SOUND_ANSWER);
        nAnswerNum = 2;
        nStatus = Problem_Answer2;
        
        LoadYoseAnswer();
    }
    void PrevProblem()
    {
		csGlobal.SetStatus(csGlobal.TR1_Yose1_DisplayProb);
        csCommon.instance.m_nCurProb = nCurProb;
        nStatus = Problem_Display;
        if (nCurProb <= 0)
            return;
        nCurProb--;
        csCommon.instance.m_nCurProb = nCurProb;
        LoadYoseProblem();
		Problem_Set ();
		nStatus = Problem_Display;
    }
    void GotoMenu()
    {
        csGlobal.SetStatus(csGlobal.TR1_Menu);
        csGlobal.SoundEffect(csGlobal.SOUND_MENUOPEN);
        csDialog.nDlgType = csGlobal.PRBRANCH;
        csDialog.eventReceiver = gameObject;
        dialog.SetActive(true);
    }
    void OnDestroyDialogBranch(int nChoice)
    {
        if (nChoice == 0)
        {
            GotoProbList();
        }
        else if (nChoice == 1)
        {
            GotoMainMenu();
        }
        else
        {

            //StartCoroutine(showTR1_SaveDlg());

            csDialog.nDlgType = csGlobal.PRSAVE;
            dialog.GetComponent<csDialog>().SetDefaultChoice(1);
            csDialog.eventReceiver = gameObject;
            csGlobal.SetStatus(csGlobal.TR1_Save);
            dialog.SetActive(true);
        }
    }
    IEnumerator showTR1_SaveDlg()
    {
        yield return new WaitForSeconds(0.001f);
        csDialog.nDlgType = csGlobal.PRSAVE;
        dialog.GetComponent<csDialog>().SetDefaultChoice(1);
        csDialog.eventReceiver = gameObject;
        csGlobal.SetStatus(csGlobal.TR1_Save);
        dialog.SetActive(true);
    }
    void OnDestroyDialogSave(int nChoice)
    {
		if (nChoice == 0)
		{
			csGlobal.ListSaveGameData ();
		}
		else
		{
		}
    }
    void pressAnyKey()
    {
        if (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2)
        {
            GotoMainMenu();
            return;
        }
        if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1))
        {
            NextProblem();
            return;
        }

        if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
            (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer))
        {
            TryAgainProblem();
            return;
        }

        if (csGlobal.nStatus == csGlobal.TR1_Yose1_DisplayProb)
        {
            nStatus = Problem_Solve;
            csGlobal.SetStatus(csGlobal.TR1_Yose1_Solve);
            return;
        }

        if (csGlobal.nStatus == csGlobal.TR1_Yose1_Solve)
        {
            SetTimer_AnimAnswer();
            m_bKeyEnable = false;
            // CheckAnswer();
            return;
        }
    }
    void ProcessGuide()
    {
		if (csSaveData.instance.getIsAutoSaving ())
			return;
        if (dialog.activeSelf == true)
            return;
        //FirstSun
        //if (Input.GetMouseButtonDown(0))
        //    OnMouseDown(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        //if (Input.GetMouseButtonUp(0))
        //    OnMouseUp(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        //OnMouseMove(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
       if(Input.anyKeyDown)
        {
            //if (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2)
            //{
            //    GotoMainMenu();
            //    return;
            //}
            //if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1))
            //{
            //    NextProblem();
            //    return;
            //}

            //if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
            //    (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer))
            //{
            //    TryAgainProblem();
            //    return;
            //}

            //if (csGlobal.nStatus == csGlobal.TR1_Yose1_DisplayProb)
            //{
            //    nStatus = Problem_Solve;
            //    csGlobal.SetStatus(csGlobal.TR1_Yose1_Solve);
            //    return;
            //}

            //if (csGlobal.nStatus == csGlobal.TR1_Yose1_Solve)
            //{
            //    SetTimer_AnimAnswer();
            //    m_bKeyEnable = false;
            //    // CheckAnswer();
            //    return;
            //}
        }

        //start button
        if (InputManager.Instance.IsTrigger(BTN.START))//switch plus
        {
            switch (nStatus)
            {   
                default:
                    GotoMenu();
                    break;
            }
        }
        //rectangle button
        if (InputManager.Instance.IsTrigger(BTN.Y))
        {
            switch (nStatus)
            {
                default:
                    GotoProbList();
                    break;
            }
        }
        //circle button
        if (InputManager.Instance.IsTrigger(BTN.A))
        {
			if (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2)
            {
                GotoMainMenu();
                return;
            }
			if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1)) {
				NextProblem ();
				return;
			}

			if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
				(csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer)) {
				TryAgainProblem ();
				return;
			}

			if (csGlobal.nStatus == csGlobal.TR1_Yose1_DisplayProb) {
				nStatus = Problem_Solve;
				csGlobal.SetStatus (csGlobal.TR1_Yose1_Solve);
				return;
			}

			if (csGlobal.nStatus == csGlobal.TR1_Yose1_Solve) {
				SetTimer_AnimAnswer();
				m_bKeyEnable = false;
				// CheckAnswer();
				return;
			}
        }
        //* button
        if (InputManager.Instance.IsTrigger(BTN.B))
        {
			if (csGlobal.nStatus == csGlobal.TR1_Yose1_Solve) {
				nStatus = Problem_Display;
				csGlobal.SetStatus (csGlobal.TR1_Yose1_DisplayProb);
			}

			if ( (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer)){
				nStatus = Problem_Display;
				csGlobal.SetStatus (csGlobal.TR1_Yose1_DisplayProb);
				return;
			}
				
			if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
				(csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer) ||
				(csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2)) {
				TryAgainProblem ();
				return;
			}
        }
        //triangle button
        if (InputManager.Instance.IsTrigger(BTN.X))
        {
			if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
				(csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer) ||
			    (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2)) {

				switch (nStatus)
				{
				case Problem_Incorrect:
					SolveProblem1 ();
					if (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0)
						csGlobal.SetStatus( csGlobal.TR1_Yose1_Incorrect_0_Answer );
					else if (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1)
						csGlobal.SetStatus( csGlobal.TR1_Yose1_Incorrect_1_Answer );
					else if (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2)
						csGlobal.SetStatus( csGlobal.TR1_Yose1_Incorrect_2_Answer );
					break;
				case Problem_Correct:
					SolveProblem1();
					break;
				case Problem_Answer:
					SolveProblem2();
					break;
				case Problem_Answer2:
					SolveProblem1();
					break;
				default:
					break;
				}
			}
            
        }
        //L button
        if (InputManager.Instance.IsTrigger(BTN.L))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {   
                default:
                    csGlobal.SoundEffect(csGlobal.SOUND_UP);//csc change
                    PrevProblem();
                    if (nCurProb == 0)
                        txReturnArrow = txReturnArrowState[2];
                    else
                        txReturnArrow = txReturnArrowState[1];
                    txNextArrow = txNextArrowState[0];
                    break;
            }
        }
        if (Input.GetKeyUp(csKeyCode.KEY_L1))
        {
            switch (nStatus)
            {
                default:
                    if (nCurProb == 0)
                        txReturnArrow = txReturnArrowState[2];
                    else
                        txReturnArrow = txReturnArrowState[0];
                    break;
            }

        }
        if (InputManager.Instance.IsHold(BTN.L))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (nStatus)
            {
                default:
                    csGlobal.SoundEffect(csGlobal.SOUND_UP);//csc change
                    PrevProblem();
                    break;
            }
        }
        //R button
        if (InputManager.Instance.IsTrigger(BTN.R))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {   
                default:
                    csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    NextProblem();
					if (nCurProb + 1 == MAX_YOSE_PROBLEM)
                        txNextArrow = txNextArrowState[2];
                    else
                        txNextArrow = txNextArrowState[1];
                    txReturnArrow = txReturnArrowState[0];
                    break;
            }
        }
        if (Input.GetKeyUp(csKeyCode.KEY_R1))
        {
            switch (nStatus)
            {
                default:
					if (nCurProb + 1 == MAX_YOSE_PROBLEM)
                        txNextArrow = txNextArrowState[2];
                    else
                        txNextArrow = txNextArrowState[0];
                    break;
            }
        }
        if (InputManager.Instance.IsHold(BTN.R))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (nStatus)
            {
                default:
                    csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    NextProblem();
                    break;
            }
        }
        //Arrow Button
        if (InputManager.Instance.IsTrigger(BTN.LEFT)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_LEFT)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_LEFT))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {
				case Problem_Solve:
					if (Answer > 1) {
						Answer -= 10;
						if (Answer < 1)
						{
							Answer = 1;
							return;
						}
						csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);

					}
                    break;
                default:
                    break;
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
            switch (nStatus)
            {
				case Problem_Solve:
					if (Answer > 1) {
						Answer -= 10;
						if (Answer < 1) {
							Answer = 1;
							return;
						}
						csGlobal.SoundEffect (csGlobal.SOUND_CURSOR);
					}
                    break;
                default:
                    break;
            }
        }
        if (InputManager.Instance.IsTrigger(BTN.RIGHT)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_RIGHT)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_RIGHT))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {
				case Problem_Solve:
					if (Answer < 99) {
						Answer += 10;
						if (Answer > 99) {
							Answer = 99;
							return;
						}
						csGlobal.SoundEffect (csGlobal.SOUND_CURSOR);
					}
                    break;
                default:
                    break;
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
            switch (nStatus)
            {
				case Problem_Solve:
					if (Answer < 99) {
						Answer += 10;
						if (Answer > 99) {
							Answer = 99;
							return;
						}
						csGlobal.SoundEffect (csGlobal.SOUND_CURSOR);
					}
                    break;
                default:
                    break;
            }
            
        }
        if (InputManager.Instance.IsTrigger(BTN.DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {
                case Problem_Solve:
                    Answer--;
                    txUpArrow = txUpArrowState[0];
                    if (Answer < 1)
                    {
                        Answer = 1;
                        txDownArrow = txDownArrowState[2];
                        return;
                    }
                    else
                        txDownArrow = txDownArrowState[1];
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);

                    break;
                default:
                    break;
            }
        }
        if (Input.GetKeyUp(csKeyCode.KEY_DOWN))
        {
            if (Answer == 0)
                txDownArrow = txDownArrowState[2];
            else
                txDownArrow = txDownArrowState[0];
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
            switch (nStatus)
            {
                case Problem_Solve:
                    Answer--;
                    if (Answer < 1)
                    {
                        Answer = 1;
                        return;
                    }
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);

                    break;
                default:
                    break;
            }
        }
        if (InputManager.Instance.IsTrigger(BTN.UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_UP))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {
                case Problem_Solve:
                    
                    Answer++;
                    txDownArrow = txDownArrowState[0];
                    if (Answer > 99)
                    {
                        Answer = 99;
                        txUpArrow = txUpArrowState[2];
                        return;
                    }
                    else
                        txUpArrow = txUpArrowState[1];
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    break;
                default:
                    break;
            }
        }
        if (Input.GetKeyUp(csKeyCode.KEY_UP))
        {
            if (Answer == 99)
                txUpArrow = txUpArrowState[2];
            else
                txUpArrow = txUpArrowState[0];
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
            switch (nStatus)
            {
                case Problem_Solve:
                    Answer++;
                    if (Answer > 99)
                    {
                        Answer = 99;
                        return;
                    }
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    break;
                default:
                    break;
            }
        }
    }
    void OnSelUp(int n)
    {
        //Answer += n;
        if (Answer > 99)
            return;
        Answer += n;
        if (Answer > 99)
            Answer = 99;
        csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
    }

	void GoToCorrectAnswer (int nAnswerID) 
	{
		if (nAnswerID == 0)
			SolveProblem1();
		else if (nAnswerID == 1)
			SolveProblem2();
	}

	void SetTimer_ViewCorrectAnswer()
	{
		m_nTimer_ViewCorrectAnswer = 0;
		timerlastTime_ViewCorrectAnswer = Time.time;
	}

	void KillTimer_ViewCorrectAnswer()
	{
		m_nTimer_ViewCorrectAnswer = -1;
		timerlastTime_ViewCorrectAnswer = Time.time;
	}

	void OnTimer_ViewCorrectAnswer()
	{
		if (m_bTimerEnable == false)  return;

		if (m_nTimer_ViewCorrectAnswer >= 0) {
			KillTimer_ViewCorrectAnswer ();
			m_bKeyEnable = true;
			GoToCorrectAnswer (0);
		}
	}

	void SetTimer_AnimAnswer()
	{
		m_nTimer_AnimAnswer = 0;
		timerlastTime_AnimAnswer = Time.time;
	}

	void KillTimer_AnimAnswer()
	{
		m_nTimer_AnimAnswer = -1;
		timerlastTime_AnimAnswer = Time.time;
	}

	void OnTimer_AnimAnswer()
	{
		if (m_bTimerEnable == false)  return;

		if (m_nTimer_AnimAnswer >= 0) {

			m_nTimer_AnimAnswer++;
			m_nShowSelect++;

			if (m_nShowSelect >= 9) {
				m_nShowSelect = 9;
				KillTimer_AnimAnswer ();
				m_bKeyEnable = true;
				CheckAnswer ();
				return;
			}
		}
	}

    //FirstSun
    bool isNextBtnDown = false;
    bool isReturnBtnDown = false;
    bool isUpBtnDown = false;
    bool isDownBtnDown = false;
    bool isBoardDown = false;
    private void resetMainBtnFlag()
    {
        isMenuBtnDown = false;
        //isPrevMoveBtnDown = false;
        //isNextMoveBtnDown = false;
        isAnswerBtnDown = false;
        isUndoBtnDown = false;
        //isBackBtnDown = false;
        //isMovOnBtnDown = false;
        //
        isNextBtnDown = false;
        isReturnBtnDown = false;
        isUpBtnDown = false;
        isDownBtnDown = false;
        isBoardDown = false;
    }
    //FirstSun
    private void OnMouseDown(Vector2 mousePos)
    {
        //csc add
        if (csGlobal.isMouseInTexture(mousePos, 889, 13, txBtnMenu))
        {
            isMenuBtnDown = true;
            return;
        }
        if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
               (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer) ||
               (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2))
        {
            if (nStatus == Problem_Incorrect
                || nStatus == Problem_Correct
                || nStatus == Problem_Answer
                || nStatus == Problem_Answer2)
            {
                if (csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtn))
                {
                    isAnswerBtnDown = true;
                    return;
                }
            }
        }
        if (csGlobal.nStatus == csGlobal.TR1_Yose1_Solve
            || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0)
            || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer)
            || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1)
            || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2)
            || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer)
            || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer)
            || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_0)
            || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1)
            || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2))
        {
            //
            if (csGlobal.isMouseInTexture(mousePos, 811, 492, txMainBtn))
            {
                isUndoBtnDown = true;
                return;
            }
        }

           
        ////
        //if (csGlobal.isMouseInTexture(mousePos, 650, 500, txMainBtn))
        //    isBackBtnDown = true;
        ////
        //if (csGlobal.isMouseInTexture(mousePos, 785, 500, txMainBtn))
        //    isMovOnBtnDown = true;

        ////
        //if (csGlobal.isMouseInTexture(mousePos, 25, 500, txMainBtn))
        //    isPrevMoveBtnDown = true;
        ////
        //if (csGlobal.isMouseInTexture(mousePos, 170, 500, txMainBtn))
        //    isNextMoveBtnDown = true;
        //
        if (csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrow))
        {
            isNextBtnDown = true;

            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {
                default:
                    csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    NextProblem();
                    if (nCurProb + 1 == MAX_YOSE_PROBLEM)
                        txNextArrow = txNextArrowState[2];
                    else
                        txNextArrow = txNextArrowState[1];
                    txReturnArrow = txReturnArrowState[0];
                    break;
            }
            return;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrow))
        {
            isReturnBtnDown = true;

            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {
                default:
                    csGlobal.SoundEffect(csGlobal.SOUND_DOWN);
                    PrevProblem();
                    if (nCurProb == 0)
                        txReturnArrow = txReturnArrowState[2];
                    else
                        txReturnArrow = txReturnArrowState[1];
                    txNextArrow = txNextArrowState[0];
                    break;
            }
            return;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 743, 450, txDownArrow))
        {
            isDownBtnDown = true;

            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {
                case Problem_Solve:
                    Answer--;
                    txUpArrow = txUpArrowState[0];
                    if (Answer < 1)
                    {
                        Answer = 1;
                        txDownArrow = txDownArrowState[2];
                        return;
                    }
                    else
                        txDownArrow = txDownArrowState[1];
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);

                    break;
                default:
                    break;
            }
            return;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 743, 364, txUpArrow))
        {
            isUpBtnDown = true;

            pressTime = Time.time;
            responseTime = Time.time;
            switch (nStatus)
            {
                case Problem_Solve:

                    Answer++;
                    txDownArrow = txDownArrowState[0];
                    if (Answer > 99)
                    {
                        Answer = 99;
                        txUpArrow = txUpArrowState[2];
                        return;
                    }
                    else
                        txUpArrow = txUpArrowState[1];
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    break;
                default:
                    break;
            }
            return;
        }
        else
        {
            //Debug.Log(csGlobal.nStatus);

            if (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2)
            {
                GotoMainMenu();
                return;
            }
            if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1))
            {
                NextProblem();
                return;
            }

            if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
                (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer))
            {
                TryAgainProblem();
                return;
            }

            if (csGlobal.nStatus == csGlobal.TR1_Yose1_DisplayProb)
            {
                nStatus = Problem_Solve;
                csGlobal.SetStatus(csGlobal.TR1_Yose1_Solve);
                return;
            }

            if (csGlobal.nStatus == csGlobal.TR1_Yose1_Solve)
            {
                SetTimer_AnimAnswer();
                m_bKeyEnable = false;
                // CheckAnswer();
                return;
            }
        }
    }
    private void OnMouseMove(Vector2 mousePos)
    {
        if (isNextBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrow))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (nStatus)
            {
                default:
                    csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    NextProblem();
                    break;
            }
            return;
        }
        else if (isReturnBtnDown && csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrow))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (nStatus)
            {
                default:
                    csGlobal.SoundEffect(csGlobal.SOUND_DOWN);
                    PrevProblem();
                    break;
            }
            return;
        }
        if (isDownBtnDown && csGlobal.isMouseInTexture(mousePos, 743, 450, txDownArrow))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (nStatus)
            {
                case Problem_Solve:
                    Answer--;
                    if (Answer < 1)
                    {
                        Answer = 1;
                        return;
                    }
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);

                    break;
                default:
                    break;
            }
            return;
        }
        else if (isUpBtnDown && csGlobal.isMouseInTexture(mousePos, 743, 364, txUpArrow))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            switch (nStatus)
            {
                case Problem_Solve:
                    Answer++;
                    if (Answer > 99)
                    {
                        Answer = 99;
                        return;
                    }
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    break;
                default:
                    break;
            }
            return;
        }
    }
    private void OnMouseUp(Vector2 mousePos)
    {
        //csc add
        if (isMenuBtnDown && csGlobal.isMouseInTexture(mousePos, 889, 13, txBtnMenu))
        {
            resetMainBtnFlag();

            switch (nStatus)
            {
                default:
                    GotoMenu();
                    break;
            }
            return;
        }
        ////
        //if (isPrevMoveBtnDown && csGlobal.isMouseInTexture(mousePos, 25, 500, txMainBtn))
        //{
        //    resetMainBtnFlag();
        //    return;
        //}
        ////
        //if (isNextMoveBtnDown && csGlobal.isMouseInTexture(mousePos, 170, 500, txMainBtn))
        //{
        //    resetMainBtnFlag();
        //    return;
        //}
        //
        if (isAnswerBtnDown && csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtn))
        {
            resetMainBtnFlag();

            if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
                (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer) ||
                (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2))
            {

                switch (nStatus)
                {
                    case Problem_Incorrect:
                        SolveProblem1();
                        if (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0)
                            csGlobal.SetStatus(csGlobal.TR1_Yose1_Incorrect_0_Answer);
                        else if (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1)
                            csGlobal.SetStatus(csGlobal.TR1_Yose1_Incorrect_1_Answer);
                        else if (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2)
                            csGlobal.SetStatus(csGlobal.TR1_Yose1_Incorrect_2_Answer);
                        break;
                    case Problem_Correct:
                        SolveProblem1();
                        break;
                    case Problem_Answer:
                        SolveProblem2();
                        break;
                    case Problem_Answer2:
                        SolveProblem1();
                        break;
                    default:
                        break;
                }
            }

            return;
        }
        //
        if (isUndoBtnDown && csGlobal.isMouseInTexture(mousePos, 811, 492, txMainBtn))
        {
            resetMainBtnFlag();

            if (csGlobal.nStatus == csGlobal.TR1_Yose1_Solve)
            {
                nStatus = Problem_Display;
                csGlobal.SetStatus(csGlobal.TR1_Yose1_DisplayProb);
            }

            if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_0_Answer))
            {
                nStatus = Problem_Display;
                csGlobal.SetStatus(csGlobal.TR1_Yose1_DisplayProb);
                return;
            }

            if ((csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2) ||
                (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_1_Answer) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Incorrect_2_Answer) ||
                (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_0) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_1) || (csGlobal.nStatus == csGlobal.TR1_Yose1_Correct_2))
            {
                TryAgainProblem();
                return;
            }

            return;
        }
        ////
        //if (isBackBtnDown && csGlobal.isMouseInTexture(mousePos, 650, 500, txMainBtn))
        //{
        //    resetMainBtnFlag();
        //    return;
        //}
        ////
        //if (isMovOnBtnDown && csGlobal.isMouseInTexture(mousePos, 785, 500, txMainBtn))
        //{
        //    resetMainBtnFlag();
        //    return;
        //}

        if (isNextBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrow))
        {
            resetMainBtnFlag();
            switch (nStatus)
            {
                default:
                    if (nCurProb + 1 == MAX_YOSE_PROBLEM)
                        txNextArrow = txNextArrowState[2];
                    else
                        txNextArrow = txNextArrowState[0];
                    break;
            }
            return;
        }
        else if (isReturnBtnDown && csGlobal.isMouseInTexture(mousePos, 602, 89, txReturnArrow))
        {
            resetMainBtnFlag();
            switch (nStatus)
            {
                default:
                    if (nCurProb == 0)
                        txReturnArrow = txReturnArrowState[2];
                    else
                        txReturnArrow = txReturnArrowState[0];
                    break;
            }
            return;
        }
        if (isDownBtnDown && csGlobal.isMouseInTexture(mousePos, 743, 450, txDownArrow))
        {
            resetMainBtnFlag();
            if (Answer == 0)
                txDownArrow = txDownArrowState[2];
            else
                txDownArrow = txDownArrowState[0];
            return;
        }
        else if (isUpBtnDown && csGlobal.isMouseInTexture(mousePos, 743, 364, txUpArrow))
        {
            resetMainBtnFlag();
            if (Answer == 99)
                txUpArrow = txUpArrowState[2];
            else
                txUpArrow = txUpArrowState[0];
            return;
        }

        resetMainBtnFlag();
    }

}
