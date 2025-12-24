using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using IgoGame;
public class csYose2 : MonoBehaviour {
    public GameObject BgAudioSource;
    public AudioClip BgAudioClip;

    public GameObject MainMenu;
    public GameObject LI;
    public GameObject dialog;
    public GameObject guideObj;

    Texture txBoard;

    Texture txMesWnd;
    Texture txChara;
    Texture txCharaCorrect;
    Texture txCharaIncorrect;
    Texture txHistory;
    Texture txSucess;
    Texture txFailure;
    Texture txBStone;
    Texture txWStone;
    Texture txCursor;
    Texture txAnswerWnd;
    Texture[] txNumber = new Texture[10];
    Texture[] txBNumber = new Texture[42];
    Texture[] txWNumber = new Texture[42];
    Texture[] txSymbol = new Texture[5]; 
    Texture txSymbol_tri;
    Texture[] txAnswer = new Texture[2];
    Texture txUpArrow;
    Texture txDownArrow;
    Texture[] txUpArrowState = new Texture[3];
    Texture[] txDownArrowState = new Texture[3];
    Texture[] txReturnArrowState = new Texture[3];
    Texture[] txNextArrowState = new Texture[3];
    Texture txReturnArrow;
    Texture txNextArrow;
    Texture txKifu;
    Rect rcDraw;
    GUIStyle style;
    //for game
    bool isInit;
    int nCurProbSize;
    int nBoardSize;
    int nCurProb;
    int m_nStatus;

	const int MAX_YOSE2_PROBLEM = 30;

    const int Problem_Display = 1;
    const int Problem_Solve = 2;
    const int Problem_Correct = 3;
    const int Problem_Incorrect = 4;
    const int Problem_Answer = 5;
    const int Problem_SpecialIncorrect = 6;
	const int Problem_AutoPlay_Ans = 7;

	int nTargetKind;
	int[] tempArray = new int[10];
	int tempArrayCount;

	bool bIsFirstBlack = true;
    int nWStones;
    int nBStones;
    int[] blackStone = new int[50];
    int[] whiteStone = new int[50];
    int symbol_tri;
    bool isSymbol_tri = false;
    int[] CorrectAnswer = new int[20];
    int nCorrectAnswer;
	int[] symbolsABCD = new int[20];
	int nSymbolABCDStones;
    int[] SpecialIncorrectAnswer = new int[20];
    int nSpecialIncorrectAnswer;
    int[] MyAnswer = new int[20];
    int m_nMyAnswer;
    int nAnswerIndex;
    int cursorX, cursorY;

	int m_nSolveStatus;
    const int ReadyStatus = 0;
    const int Correct = 1;
    const int SpecialIncorrect = 2;
    const int Incorrect = 3;

    byte[,] m_byBoard = new byte[19, 19];
    const int
        BLACK_STONE = 1,
        WHITE_STONE = 2,
        SYMBOL_A = 3,
        SYMBOL_B = 4,
        SYMBOL_C = 5,
        SYMBOL_D = 6,
        SYMBOL_E = 7,
        SYMBOL_TRIANGLE = 8;
    bool hasIncorMethod;
    
    // string sFailure;
    string sProblem;
    string sAnswer;
    string sSpecialIncorrect;
    
    float lastTime;
    //for delete stone
    int[] arrDelOrder = new int[10];
    int[,] arrDelPos = new int[10, 20];
    int nArrDelOrder;
    int[] arrDelPosCount = new int[20];
    float pressTime, responseTime;

	const float TIMER_INTERVAL_CHANGE_TURN = 0.5f;
	float timerlastTime_ChangeTurn;
	int m_nTimerChangeTurn;

	const float TIMER_INTERVAL_ANI_RESULT = 0.5f;
	float timerlastTime_AniResult;
	int m_nAniResult;

	const float TIMER_INTERVAL_VIEW_CORRECT_ANSWER = 0.5f;
	float timerlastTime_ViewCorrectAnswer;
	int m_nTimerViewCorrectAnswer;

	const float TIMER_INTERVAL_AUTO_ANSWER = 0.5f;
	float timerlastTime_AutoAns;
	int m_nTimerAutoAns;

	private bool m_bTimerEnable;
	private bool m_bKeyEnable;
	private bool m_bAutoPlayAns;

	bool isTimer = false;

    //FirstSun
    Texture txBtnMenu;
    Texture txBtnMenuFocus;
    Texture txBtnPrevMove;
    Texture txBtnNextMove;
    Texture txBtnAnswer;
    Texture txBtnUndo;
    //Texture txBtnBack;
    //Texture txBtnMovOn;
    Texture txMainBtn;
    Texture txMainBtnFocus;
    bool isMenuBtnDown = false;
    bool isPrevMoveBtnDown = false;
    bool isNextMoveBtnDown = false;
    bool isAnswerBtnDown = false;
    bool isUndoBtnDown = false;
    //bool isBackBtnDown = false;
    //bool isMovOnBtnDown = false;

    // Use this for initialization
    void Start () {
       // OnActive();
	}
	
	// Update is called once per frame
	void Update () {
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

        if (csGlobal.nStatus != csGlobal.TR1_Yose2_Pass)
        {
            if (dialog.activeSelf == true)
                return;

			if (isTimer == true)
			{
				if (Time.time - timerlastTime_ChangeTurn > TIMER_INTERVAL_CHANGE_TURN)
				{
					timerlastTime_ChangeTurn = Time.time;
					OnTimer_ChangeTurn ();
				}

				if (Time.time - timerlastTime_AniResult > TIMER_INTERVAL_ANI_RESULT)
				{
					timerlastTime_AniResult = Time.time;
					OnTimer_AniResult ();
				}

				if (Time.time - timerlastTime_ViewCorrectAnswer > TIMER_INTERVAL_VIEW_CORRECT_ANSWER)
				{
					timerlastTime_ViewCorrectAnswer = Time.time;
					OnTimer_ViewCorrectAnswer ();
				}

				if (Time.time - timerlastTime_AutoAns > TIMER_INTERVAL_AUTO_ANSWER)
				{
					timerlastTime_AutoAns = Time.time;
					OnTimer_AutoAnswer ();
				}
			}

            ProcessGuide();
        }
        else
        {
			if (!m_bKeyEnable)
				return;
            if (InputManager.Instance.IsTrigger(BTN.A))
            {
                csGlobal.GoBackStatus();
            }
            if (Input.GetMouseButtonUp(0))//first sun
            {
                csGlobal.GoBackStatus();
            }
        }
        
	}

    public void OnActive()
    {
		csGlobal.SetStatus(csGlobal.TR1_Yose2_DisplayProb);
        isInit = true;

		nCurProbSize = MAX_YOSE2_PROBLEM;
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
        nCorrectAnswer = 0;
        nSpecialIncorrectAnswer = 0;
        m_nMyAnswer = 0;
        nBoardSize = 13;
        // sFailure = "残念、不正解です。";
        cursorX = 0;
        cursorY = 0;
        m_nSolveStatus = ReadyStatus;

		KillTimer_ChangeTurn ();
		KillTimer_AniResult ();
		KillTimer_ViewCorrectAnswer ();
		KillTimer_AutoAnswer ();
		m_bKeyEnable = true;
		m_bAutoPlayAns = false;
    }
    void OnLoadResources()
    {
		txBoard = Resources.Load<Texture>("PNG/board/COMN_board19trim");//No.234 // txBoard = Resources.Load<Texture>("PNG/board/COMN_board13");

        txMesWnd = Resources.Load<Texture>("PNG/COMN/COMN_txt_window");
        txChara = Resources.Load<Texture>("PNG/COMN/COMN_chara_normal_1");
        txCharaCorrect = Resources.Load<Texture>("PNG/COMN/COMN_chara_correct");
        txCharaIncorrect = Resources.Load<Texture>("PNG/COMN/COMN_chara_incorrect");
        txHistory = Resources.Load<Texture>("PNG/TR-1/TR1_clear");
        txBStone = Resources.Load<Texture>("PNG/13Road/bstone13");
        txWStone = Resources.Load<Texture>("PNG/13Road/wstone13");
        txCursor = Resources.Load<Texture>("PNG/TR-1/TR1_boardcursor");
        txAnswerWnd = Resources.Load<Texture>("PNG/TR-1/TR1_window_s");
        txSucess = Resources.Load<Texture>("PNG/TR-1/TR1_correct");
        txFailure = Resources.Load<Texture>("PNG/TR-1/TR1_incorrect");
        
        txSymbol_tri = Resources.Load<Texture>("PNG/13Road/COMN_stone13TextB_08");
        int i;
        for (i = 0; i < 2; i++ )
        {
            txSymbol[i]= Resources.Load<Texture>("PNG/13Road/COMN_stone13TextW_0" + (i + 4));
            txSymbol[i + 2] = Resources.Load<Texture>("PNG/13Road/COMN_stone13TextW_" + (i + 10));
        }
        for (i = 0; i < 10; i++)
        {
            txNumber[i] = Resources.Load<Texture>("PNG/LI-1/LI1_number_" + i);
        }
        for (i = 0; i < 2; i++)
        {
            txAnswer[i] = Resources.Load<Texture>("PNG/TR-1/TR1_answer" + (i + 1));
        }
        for (i = 0; i < 3; i++)
        {
            txUpArrowState[i] = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_up_" + (i + 1));
            txDownArrowState[i] = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_down_" + (i + 1));
            txReturnArrowState[i] = Resources.Load<Texture>("PNG/TR-1/TR1_btn_retrun_" + (i + 1));
            txNextArrowState[i] = Resources.Load<Texture>("PNG/TR-1/TR1_btn_next_" + (i + 1));

        }
        for (i = 1; i <= 41; i++ )
        {
            string num;
			num = string.Format ("{0:00}", i);
            txBNumber[i] = Resources.Load<Texture>("PNG/13Road/COMN_stone13NumB_" + num);
            txWNumber[i] = Resources.Load<Texture>("PNG/13Road/COMN_stone13NumW_" + num);
        }
        txKifu = Resources.Load<Texture>("PNG/EX-1/TR1_kihuguide");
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
        txBtnPrevMove = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Return-one-hand");
        txBtnNextMove = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Move-one-step");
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

		lastTime = Time.time;
		isTimer = true;
		m_bTimerEnable = true;
		m_bKeyEnable = true;
		m_bAutoPlayAns = false;
    }
    void OnGUI()
    {
        GUI.color = csGlobal.colorOut;
        
        if (csGlobal.isWaitingReturnLi2Prob)
            GUI.color = Color.white;
        else
            GUI.color = csGlobal.colorOut;
        if (csGlobal.isWaitingProb2Li)
            GUI.color = Color.white;
        // csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground);
        if (txBoard != null)
        {
            MyDrawTexture(0, 0, txBoard);
        }
        GUI.depth = 2;
        
        //MyDrawTexture(648 - 20, 176, txChara);//632 csc remove
        //switch (m_nStatus)
        //{
        //    case Problem_Correct:
        //        MyDrawTexture(648 , 175, txCharaCorrect);//632
        //        break;
        //    case Problem_Incorrect:
        //    case Problem_SpecialIncorrect:
        //        MyDrawTexture(648 , 175, txCharaIncorrect);//632
        //        break;
        //    default:
        //        MyDrawTexture(648 , 175, txChara);//632
        //        break;
        //}

        //csGlobal.DrawTextByFont(568, 18, 300, 80, 25, 0, "中級編 2-4\n ヨセ②(ヨセ問題)");
        csGlobal.DrawTextByFont(562, 7, 200, 50, 25, 0, "中級編 2-4");
        csGlobal.DrawTextByFont(587, 34, 200, 50, 25, 0, "ヨセ②(ヨセ問題)");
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
		if (csCommon.instance.m_byProblem[2].data[ 1, 4, csCommon.instance.m_nCurProb + 1] > 0)
        {

            MyDrawTexture(603, 184, txHistory);
            //m_HistoryView.draw(655, 331);
        }
        DrawStones();
        Vector2 pt;
        switch (m_nStatus)
        {
            case Problem_Display:
                MyDrawTexture(0, 360 - 3, txMesWnd);
                
                style = GUI.skin.label;
                style.fontSize = (int)(25 * csGlobal.scaleW);
                csGlobal.DrawTextInTxtWindow(1, sProblem);//csGlobal.DrawTextByFont(70, 374, 450, 500, 25, 0, sProblem);
                //GUI.Label(new Rect(41 * csGlobal.scaleW + csGlobal.left, 364 * csGlobal.scaleH + csGlobal.upper, 611 * csGlobal.scaleW, 500 * csGlobal.scaleH), sProblem);
                break;
            case Problem_Solve:
				DrawSolve();
                
                pt = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, cursorX, cursorY);
                MyDrawTexture(pt.x - txCursor.width / 2 / 2 , pt.y - txCursor.height / 2 / 2, txCursor);//csc scale
                break;
            case Problem_Incorrect:
                DrawSolve();
                
                MyDrawTexture(43, 42, txFailure);
                //MyDrawTexture(0, 360, txMesWnd);
                style = GUI.skin.label;
                style.fontSize = (int)(25 * csGlobal.scaleW);
                //csGlobal.DrawTextInTxtWindow(1, sFailure);//csGlobal.DrawTextByFont(70, 374, 450, 500, 25, 0, sFailure);
                //GUI.Label(new Rect(41 * csGlobal.scaleW + csGlobal.left, 364 * csGlobal.scaleH + csGlobal.upper, 611 * csGlobal.scaleW, 500 * csGlobal.scaleH), sFailure, style);
                break;
			case Problem_Correct:
				DrawSolve ();
                
                MyDrawTexture (43, 42, txSucess);
				if (m_nTimerViewCorrectAnswer == -1) {
					MyDrawTexture(0, 360 - 3, txMesWnd);
					style = GUI.skin.label;
					style.fontSize = (int)(25 * csGlobal.scaleW);
					csGlobal.DrawTextInTxtWindow(1, sAnswer);//csGlobal.DrawTextByFont(70, 374, 450, 500, 25, 0, sAnswer);
					//GUI.Label(new Rect(41 * csGlobal.scaleW + csGlobal.left, 364 * csGlobal.scaleH + csGlobal.upper, 611 * csGlobal.scaleW, 500 * csGlobal.scaleH), sAnswer);
				}
                break;
            case Problem_Answer:
                //animation
                //MyDrawTexture(566, 291, txKifu);//csc remove
                
                DrawAnswerMove ();
                break;
            case Problem_SpecialIncorrect:
                DrawSolve();
               
                MyDrawTexture(43, 42, txFailure);
                //MyDrawTexture(0, 360, txMesWnd);
                style = GUI.skin.label;
                style.fontSize = (int)(25 * csGlobal.scaleW);
                //csGlobal.DrawTextInTxtWindow(1, sFailure);//csGlobal.DrawTextByFont(70, 374, 450, 500, 25, 0, sFailure);
                //GUI.Label(new Rect(41 * csGlobal.scaleW + csGlobal.left, 364 * csGlobal.scaleH + csGlobal.upper, 611 * csGlobal.scaleW, 500 * csGlobal.scaleH), sSpecialIncorrect, style);
                break;
			case Problem_AutoPlay_Ans:
				DrawAnswerMove ();
                
				if ( (m_nTimerAutoAns == -1) && (m_nTimerViewCorrectAnswer == -1) ){
					MyDrawTexture(0, 360 - 3, txMesWnd);
					style = GUI.skin.label;
					style.fontSize = (int)(25 * csGlobal.scaleW);
					csGlobal.DrawTextInTxtWindow(1, sAnswer);//csGlobal.DrawTextByFont(70, 374, 450, 500, 25, 0, sAnswer);
					//GUI.Label(new Rect(41 * csGlobal.scaleW + csGlobal.left, 364 * csGlobal.scaleH + csGlobal.upper, 611 * csGlobal.scaleW, 500 * csGlobal.scaleH), sAnswer);
				}
				break;
        }

        switch (m_nStatus)
        {
            case Problem_Correct:
                MyDrawTexture(648, 175, txCharaCorrect);//632
                break;
            case Problem_Incorrect:
            case Problem_SpecialIncorrect:
                MyDrawTexture(648, 175, txCharaIncorrect);//632
                break;
            default:
                MyDrawTexture(648, 175, txChara);//632
                break;
        }

        if (csGlobal.nStatus == csGlobal.TR1_Yose2_Pass)
        {
            MyDrawTexture(0, 0, csGlobal.instance.txMenuWindow2);
            MyDrawTexture(131, 65, csGlobal.instance.txMenuWindow1);
            csGlobal.MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[6]);
            csGlobal.MyDrawTexture(372, 292, csGlobal.instance.txMenuBtn2);
            csGlobal.MyDrawTexture(372, 292, csGlobal.instance.txMenuBtnChoice[5]);
        }

        // if (csSaveData.instance.IsVisibleListWnd ())
        // 	csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground_Black);

        //csc add
        //if (isMenuBtnDown)
        //    csGlobal.MyDrawTexture(889, 13, txBtnMenuFocus);
        //else
        //    csGlobal.MyDrawTexture(889, 13, txBtnMenu);
        ////csGlobal.MyDrawTexture(800, 20, txBtnMenu);


        //if (m_nStatus == Problem_Answer)
        //{
        //    //
        //    if (nAnswerIndex > 1)
        //    {
        //        if (isPrevMoveBtnDown)
        //            csGlobal.MyDrawTexture(17, 492, txMainBtnFocus);
        //        else
        //            csGlobal.MyDrawTexture(17, 492, txMainBtn);
        //        csGlobal.MyDrawTexture(17, 492, txBtnPrevMove);
        //    }

        //    //
        //    if (nAnswerIndex < nCorrectAnswer)
        //    {
        //        if (isNextMoveBtnDown)
        //            csGlobal.MyDrawTexture(154, 492, txMainBtnFocus);
        //        else
        //            csGlobal.MyDrawTexture(154, 492, txMainBtn);
        //        csGlobal.MyDrawTexture(154, 492, txBtnNextMove);
        //    }
                
        //}
        //if(m_nStatus == Problem_AutoPlay_Ans
        //    || m_nStatus == Problem_Incorrect
        //    || m_nStatus == Problem_SpecialIncorrect
        //    || m_nStatus == Problem_Answer)
        //{
        //    //
        //    if (isAnswerBtnDown)
        //        csGlobal.MyDrawTexture(674, 492, txMainBtnFocus);
        //    else
        //        csGlobal.MyDrawTexture(674, 492, txMainBtn);
        //    csGlobal.MyDrawTexture(674, 492, txBtnAnswer);
        //}

        //if (m_nStatus == Problem_Solve 
        //    || m_nStatus == Problem_Correct
        //    || m_nStatus == Problem_Incorrect
        //    || m_nStatus == Problem_SpecialIncorrect
        //    || m_nStatus == Problem_Answer
        //    || m_nStatus == Problem_AutoPlay_Ans)
        //{
        //    //
        //    if (isUndoBtnDown)
        //        csGlobal.MyDrawTexture(811, 492, txMainBtnFocus);
        //    else
        //        csGlobal.MyDrawTexture(811, 492, txMainBtn);
        //    csGlobal.MyDrawTexture(811, 492, txBtnUndo);
        //}

        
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
    void DrawStones()
    {
        int i, j;
        
        for (i = 0; i < nBoardSize; i++ )
        {
            for (j = 0; j < nBoardSize; j++)
            {
                if (m_byBoard[j, i] == WHITE_STONE)
                {
                    DrawStone(i, j, txWStone);
                }
                if (m_byBoard[j, i] == BLACK_STONE)
                {
                    DrawStone(i, j, txBStone);
                }
                if (m_byBoard[j, i] >= SYMBOL_A && m_byBoard[j, i] <= SYMBOL_E)
                    DrawStone(i, j, txSymbol[m_byBoard[j, i] - SYMBOL_A]);
                
            }
        }
        if (isSymbol_tri == true)
        {
            int x = symbol_tri % 20;
            int y = symbol_tri / 20;
            x = 18 - x;
            y = 18 - y;
            MyDrawStone(x, y, SYMBOL_TRIANGLE);
        }
    }
    void DrawStone(int i, int j, Texture tx)
    {
        Vector2 pt;
        pt = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, i, j);
        DrawTextureAtPoint(pt, tx);//MyDrawTexture(pt.x, pt.y, tx);
    }
    void DrawProblem()
    {
        int i, x, y;
        Vector2 pt;
        for (i = 0; i < nBStones; i++)
        {
            //draw black stones
            if (blackStone[i] == 999)
                break;
            x = blackStone[i] % 20;
            y = blackStone[i] / 20;
            pt = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, x, y);
            DrawStone(pt, txBStone);
        }
        for (i = 0; i < nWStones; i++)
        {
            //draw white stones
            if (whiteStone[i] == 999)
                break;
            x = whiteStone[i] % 20;
            y = whiteStone[i] / 20;
            pt = ConvertPos_Logic2Real(nBoardSize, x, y);
            DrawStone(pt, txWStone);
        }
    }
    void DrawIncorrectSolve()
    {
        int i, j;
        for (i = 0; i < nBoardSize; i++ )
        {
            for (j = 0; j < nBoardSize; j++ )
            {
                MyDrawStone(i, j, m_byBoard[j, i]);
            }
        }
    }
    void MyDrawStone(int i, int j, byte type)
    {
        Vector2 pt;
        pt = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, i, j);
        if (type == BLACK_STONE)
        {
            DrawTextureAtPoint(pt, txBStone);
            //MyDrawTexture(pt.x, pt.y, txBStone);
        }

        if (type == WHITE_STONE)
        {
            DrawTextureAtPoint(pt, txWStone);
            //MyDrawTexture(pt.x, pt.y, txWStone);
        }

        if (type >= SYMBOL_A && type <= SYMBOL_E)
            DrawTextureAtPoint(pt, txSymbol[type - SYMBOL_A]);//MyDrawTexture(pt.x, pt.y, txSymbol);

        if (type == SYMBOL_TRIANGLE)
            DrawTextureAtPoint(pt, txSymbol_tri);//MyDrawTexture(pt.x, pt.y, txSymbol_tri);
    }
    void DrawSolve() {
        
        Vector2 pt;
        int i, x, y;
        //pt = ConvertPos_Logic2Real(nBoardSize, cursorX, cursorY);
        //MyDrawTexture(pt.x - 6, pt.y - 6, txCursor);
        for (i = 0; i < m_nMyAnswer; i++)
        {
            if (MyAnswer[i] == 979)
                continue;
            x = MyAnswer[i] % 20;
            y = MyAnswer[i] / 20;

            if (m_byBoard[y, x] == 0)
                continue;
            pt = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, x, y);
            if (m_byBoard[y, x] >= SYMBOL_A && m_byBoard[y, x] <= SYMBOL_E)
            {
                DrawTextureAtPoint(pt, txSymbol[m_byBoard[y, x] - SYMBOL_A]);
                continue;
            }
            
            if (i % 2 == 0)
            {
                DrawTextureAtPoint(pt, txBStone);
                DrawTextureAtPoint(pt, txWNumber[i + 1]);
            }
            else
            {
                DrawTextureAtPoint(pt, txWStone);
                DrawTextureAtPoint(pt, txBNumber[i + 1]);
            }
        }

		if (m_nStatus == Problem_Correct) {
			int index = 0;
			if (m_nMyAnswer == nCorrectAnswer) {
				for (i = 0; i < nSymbolABCDStones; i++)
				{
					if (symbolsABCD[i] == 999)
						break;

					x = symbolsABCD[i] % 20;
					y = symbolsABCD[i] / 20;
					pt = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, x, y);
					MyDrawTexture(pt.x - txSymbol[index].width / 2 / 2, pt.y - txSymbol[index].height / 2 / 2 , txSymbol[index]);//csc scale
					index++;
				}
			}
		}
        
    }
    void DrawStone(Vector2 pt, Texture tx)
    {
        DrawTextureAtPoint(pt, tx);
    }
    void LoadYoseProblem()
    {
        string sPath;
		sPath = "Data/problem/yose/" + (nCurProb + 1) + ".bytes";

		string[] strData = csData.readStringsFromFile(sPath);
        int nReadIndex = 0; int nReadLen = strData.Length;

		if (strData[nReadIndex] == "﻿B")
			bIsFirstBlack = true;
		else
			bIsFirstBlack = false;
        nReadIndex++;

        sProblem = strData[nReadIndex]; nReadIndex++;
        sProblem = sProblem.Replace("@", "");
        
		nBStones = 0;
		nWStones = 0;
		nCorrectAnswer = 0;
		nSymbolABCDStones = 0;

        ReadIntFromString(strData[nReadIndex], ref blackStone, ref nBStones); nReadIndex++;
        ReadIntFromString(strData[nReadIndex], ref whiteStone, ref nWStones); nReadIndex++;
        
        tempArrayCount = 0;
        ReadIntFromString(strData[nReadIndex], ref tempArray, ref tempArrayCount); nReadIndex++;
        
        if (tempArray[0] <= 2)
        {
            if (tempArray[0] == 1)
                hasIncorMethod = false;
            else
                hasIncorMethod = true;

            isSymbol_tri = false;
        }
        else
        {
            symbol_tri = tempArray[0];
            isSymbol_tri = true;
            ReadIntFromString(strData[nReadIndex], ref tempArray, ref tempArrayCount); nReadIndex++;
            if (tempArray[0] == 1)
                hasIncorMethod = false;
            else
                hasIncorMethod = true;
        }

		tempArrayCount = 0;
		ReadIntFromString(strData[nReadIndex], ref tempArray, ref tempArrayCount); nReadIndex++;

		nTargetKind = 0;
		int n = 0;
		for (int i = 0; i < tempArrayCount; i++) {
			if (tempArray [i] == 888) {
				nTargetKind = 1;
				n = -1;
			}
			if ((nTargetKind == 1) && (n >= 0)) {
				symbolsABCD [nSymbolABCDStones] = tempArray [i];
				nSymbolABCDStones++;
			} else if ((nTargetKind != 1) && (n >= 0)) {
				if (tempArray [i] != 999) {
					CorrectAnswer[nCorrectAnswer] = tempArray [i];
					nCorrectAnswer++;
				}
			}

			n++;

			if (n >= 20)
				break;
		}

		sAnswer = strData[nReadIndex]; nReadIndex++;
        sAnswer = sAnswer.Replace("@@", "");

        if (hasIncorMethod == true)
        {
            ReadIntFromString(strData[nReadIndex], ref SpecialIncorrectAnswer, ref nSpecialIncorrectAnswer); nReadIndex++;
            sSpecialIncorrect = strData[nReadIndex]; nReadIndex++;
            sSpecialIncorrect = sSpecialIncorrect.Replace("@@", "");
        }
        m_nStatus = Problem_Display;
		csGlobal.SetStatus(csGlobal.TR1_Yose2_DisplayProb);
        m_nSolveStatus = ReadyStatus;
		ChangeRotate180();
        Engine_OriginalSetBoard();
    }
    void ChangeRotate180()
    {
		int x, y, i;
        for (i = 0; i < nBStones; i++ )
        {
            if (blackStone[i] == 999)
                break;
            x = blackStone[i] % 20;
            y = blackStone[i] / 20;
            x = 18 - x;
            y = 18 - y;
            blackStone[i] = x + y * 20;
        }
        for (i = 0; i < nWStones; i++)
        {
            if (whiteStone[i] == 999)
                break;
            x = whiteStone[i] % 20;
            y = whiteStone[i] / 20;
            x = 18 - x;
            y = 18 - y;
            whiteStone[i] = x + y * 20;
        }
        for (i = 0; i < nCorrectAnswer; i++)
        {
            if (CorrectAnswer[i] == 999)
                break;
            if (CorrectAnswer[i] == 979)
                continue;
            
            x = CorrectAnswer[i] % 20;
            y = CorrectAnswer[i] / 20;
            x = 18 - x;
            y = 18 - y;
            CorrectAnswer[i] = x + y * 20;
        }
		for (i = 0; i < nSymbolABCDStones; i++)
		{
			if (symbolsABCD[i] == 999)
				break;
			x = symbolsABCD[i] % 20;
			y = symbolsABCD[i] / 20;
			x = 18 - x;
			y = 18 - y;
			symbolsABCD[i] = x + y * 20;
		}
        for (i = 0; i < nSpecialIncorrectAnswer; i++)
        {
            if (SpecialIncorrectAnswer[i] == 999)
                break;
            if (SpecialIncorrectAnswer[i] == 777)
                continue;
            x = SpecialIncorrectAnswer[i] % 20;
            y = SpecialIncorrectAnswer[i] / 20;
            x = 18 - x;
            y = 18 - y;
            SpecialIncorrectAnswer[i] = x + y * 20;
        }
    }
    void ReadIntFromString(string src, ref int[] dest, ref int length)
    {
        string[] separator = { "," };
        string[] strData = src.Split(separator, System.StringSplitOptions.RemoveEmptyEntries);
        int len = strData.Length;
        int i;
        for (i = 0; i < len; i++)
        {
            dest[i] = System.Convert.ToInt32(strData[i]);
            if (dest[i] == 999)
            {
                break;
            }
        }
        length = i;
    }
    void MyDrawTexture(float x, float y, Texture tx)
    {
        if (tx == null)
        {
            Debug.LogWarning("csYose2.MyDrawTexture: Texture is null, skipping draw");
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
            Debug.LogWarning("csYose2.MyDrawTexture2: Texture is null, skipping draw");
            return;
        }
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = tx.width * csGlobal.scaleW;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleH;//csc scale
        GUI.DrawTexture(rcDraw, tx);
    }
    void DrawTextureAtPoint(Vector2 pt, Texture tx)
    {
        if (tx == null)
        {
            Debug.LogWarning("csYose2.DrawTextureAtPoint: Texture is null, skipping draw");
            return;
        }
        rcDraw.x = (pt.x - tx.width / 2 / 2) * csGlobal.scaleW + csGlobal.left;//csc scale
        rcDraw.y = (pt.y - tx.height / 2 / 2) * csGlobal.scaleH + csGlobal.upper;//csc scale
        rcDraw.width = tx.width * csGlobal.scaleW / 2;//csc scale
        rcDraw.height = tx.height * csGlobal.scaleH / 2;//csc scale
        GUI.DrawTexture(rcDraw, tx);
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
                    ret.x = 0 + x * 41;
                    ret.y = 0 + y * 41;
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
//         csGuide guideScript = MainMenu.GetComponent<csGuide>();
//         guideScript.MakeVisible(true);
        csGlobal.lastTime = Time.time;
        csGlobal.isWaitingIn = true;
        yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
        csGlobal.isWaitingIn = false;
        csGlobal.colorOut.a = 1;
    }
    void GotoProbList()
    {
		csGuide guideScript = guideObj.GetComponent<csGuide>();
        // guideScript.MakeVisible(false);
        csGlobal.SoundEffect(csGlobal.SOUND_SET);//SOUND_WINDOWS
        csGlobal.GotoScene(gameObject, LI);
    }
    void OnDecision()
    {
        MyAnswer[m_nMyAnswer] = cursorY * 20 + cursorX;
		if (!Engine_SetBoard (m_nMyAnswer + 1, false, 0)) {
			// csGlobal.SoundEffect(csGlobal.SOUND_NO);
			return;
		}
        Engine_FindDeadStones(cursorX, cursorY, 2 - m_nMyAnswer % 2);
		csGlobal.SoundEffect(csGlobal.SOUND_STONE);
        //결정
        
		int nSolveStatus = m_nSolveStatus;
		int nMyAnswer = m_nMyAnswer;
        //case special incorrect method
		if (nSolveStatus == ReadyStatus)
        {
			if (nMyAnswer == 0)
            {
                if (MyAnswer[0] == CorrectAnswer[0])
					nSolveStatus = Correct;
                else if (hasIncorMethod == true)
                {
                    if (MyAnswer[0] == SpecialIncorrectAnswer[0])
						nSolveStatus = SpecialIncorrect;
                    else
						nSolveStatus = Incorrect;
                }
                else
					nSolveStatus = Incorrect;
                
            }
        }
		switch (nSolveStatus)
        {
			case Incorrect:
			{
				SetTimer_AniResult ();

				m_nMyAnswer++;
				m_bKeyEnable = false;
				return;
			}
			case Correct:
			{
				if (nMyAnswer > nCorrectAnswer)
					SetTimer_AniResult ();
				else if (MyAnswer [nMyAnswer] != CorrectAnswer [nMyAnswer])
					SetTimer_AniResult ();
				else if (nMyAnswer == nCorrectAnswer - 1)
					SetTimer_AniResult ();
				else
					SetTimer_ChangeTurn ();

				m_nMyAnswer++;
				m_bKeyEnable = false;
				return;
			}
		case SpecialIncorrect:
			if (nMyAnswer > nSpecialIncorrectAnswer) {
				SetTimer_AniResult ();
			} else if (MyAnswer [nMyAnswer] != SpecialIncorrectAnswer [nMyAnswer]) {
				SetTimer_AniResult ();
			} else if (nMyAnswer == nSpecialIncorrectAnswer - 1) {
				SetTimer_AniResult ();
			} else {
				SetTimer_ChangeTurn ();
			}

			m_nMyAnswer++;
			m_bKeyEnable = false;
			return;
        }
    }
    void Engine_FindDeadStones(int x, int y, int nColor)
    {
        
        if ((y > 0) && (m_byBoard[y - 1, x] == nColor))
            Engine_TestStoneB(x, y - 1);
        if ((x > 0) && (m_byBoard[y, x - 1] == nColor))
            Engine_TestStoneB(x - 1, y);
        if ((y < nBoardSize - 1) && (m_byBoard[y + 1, x] == nColor))
            Engine_TestStoneB(x, y + 1);
        if ((x < nBoardSize - 1) && (m_byBoard[y, x + 1] == nColor))
            Engine_TestStoneB(x + 1, y);

    }
    
    void Engine_TestStoneB(int x, int y)
    {
        byte[,] byTemp = new byte[19, 19];
        int nTemp, x1, y1;
        byte nColor = m_byBoard[y, x];

        for (y1 = 0; y1 < 19; y1++)
        {
            for (x1 = 0; x1 < 19; x1++)
                byTemp[y1, x1] = 0;
        }
        byTemp[y, x] = 1;

        do
        {
            nTemp = 0;
            for (y1 = 0; y1 < nBoardSize; y1++)
                for (x1 = 0; x1 < nBoardSize; x1++)
                {
                    if (byTemp[y1, x1] != 0 || (m_byBoard[y1, x1] != nColor))
                        continue;
                    if (((x1 > 0) && (byTemp[y1, x1 - 1] != 0))
                       || ((y1 > 0) && (byTemp[y1 - 1, x1] != 0))
                       || ((x1 < nBoardSize - 1) && (byTemp[y1, x1 + 1] != 0))
                       || ((y1 < nBoardSize - 1) && (byTemp[y1 + 1, x1] != 0)))
                    {
                        byTemp[y1, x1] = 1;
                        nTemp++;
                    }
                }
        } while (nTemp != 0);

        nTemp = 0;
        for (y1 = 0; y1 < nBoardSize; y1++)
        {
            for (x1 = 0; x1 < nBoardSize; x1++)
            {
                if (m_byBoard[y1, x1] != 0)
                    continue;
                if (((x1 > 0) && (byTemp[y1, x1 - 1] != 0))
                   || ((y1 > 0) && (byTemp[y1 - 1, x1] != 0))
                   || ((x1 < nBoardSize - 1) && (byTemp[y1, x1 + 1] != 0))
                   || ((y1 < nBoardSize - 1) && (byTemp[y1 + 1, x1] != 0)))
                    break;
            }
            if (x1 < nBoardSize)
                break;
        }
        if (y1 < nBoardSize)
            return;

        for (y1 = 0; y1 < nBoardSize; y1++)
        {
            for (x1 = 0; x1 < nBoardSize; x1++)
            {
                if (byTemp[y1, x1] == 0)
                    continue;
                m_byBoard[y1, x1] = 0;
            }
        }
    }
    bool Engine_SetBoard(int nStoneSize, bool special, int n)
    {
        int nXPos, nYPos;
        nXPos = MyAnswer[nStoneSize - 1] % 20;
        nYPos = MyAnswer[nStoneSize - 1] / 20;
		if (special == false) {
			if ((m_byBoard [nYPos, nXPos] == BLACK_STONE) || (m_byBoard [nYPos, nXPos] == WHITE_STONE))
				return false;
			m_byBoard [nYPos, nXPos] = (byte)((nStoneSize - 1) % 2 + 1);
		}
        else
            m_byBoard[nYPos, nXPos] = (byte)(SYMBOL_A + n);
        return true;
    }
    void Engine_OriginalSetBoard()
    {
        int nXPos, nYPos, i, j;

        for (i = 0; i < nBoardSize; i++)
            for (j = 0; j < nBoardSize; j++)
                m_byBoard[i, j] = 0;
        
        for (i = 0; i < nBStones; i++)
        {
            if (blackStone[i] == 999)
                break;
            nXPos = blackStone[i] % 20;
            nYPos = blackStone[i] / 20;
            m_byBoard[nYPos, nXPos] = BLACK_STONE;
        }

        for (i = 0; i < nWStones; i++)
        {
            if (whiteStone[i] == 999)
                break;
            nXPos = whiteStone[i] % 20;
            nYPos = whiteStone[i] / 20;
            m_byBoard[nYPos, nXPos] = WHITE_STONE;
        }

        m_nMyAnswer = 0;
    }

	void Problem_Set() {
		KillTimer_ChangeTurn ();
		KillTimer_AniResult ();
		KillTimer_ViewCorrectAnswer ();
		KillTimer_AutoAnswer ();
		m_bKeyEnable = true;
		m_bAutoPlayAns = false;

		//< Cursor No.401
		if ( (cursorX < 0) || (cursorX > nBoardSize - 1) ||
			 (cursorY < 0) || (cursorY > nBoardSize - 1) )
		{
			cursorX = 0;
			cursorY = 0;
		}
		//>
	}

    void NextProblem()
    {
        if (nCurProb >= nCurProbSize - 1)
            return;
        nCurProb++;
        csGlobal.SoundEffect(csGlobal.SOUND_UP);
        csCommon.instance.m_nCurProb = nCurProb;
        LoadYoseProblem();
		Problem_Set ();
        m_nStatus = Problem_Display;
		csGlobal.SetStatus(csGlobal.TR1_Yose2_DisplayProb);
    }
    void GotoNextProblem()
    {
        if (nCurProb >= nCurProbSize - 1)
            return;
        nCurProb++;
        csGlobal.SoundEffect(csGlobal.SOUND_SET);
        csCommon.instance.m_nCurProb = nCurProb;
        LoadYoseProblem();
		Problem_Set ();
        m_nStatus = Problem_Display;
		csGlobal.SetStatus(csGlobal.TR1_Yose2_DisplayProb);
    }
    void PrevProblem()
    {
        if (nCurProb <= 0)
            return;
        nCurProb--;
        csGlobal.SoundEffect(csGlobal.SOUND_UP);//csc change
        csCommon.instance.m_nCurProb = nCurProb;
        LoadYoseProblem();
		Problem_Set ();
		m_nStatus = Problem_Display;
		csGlobal.SetStatus(csGlobal.TR1_Yose2_DisplayProb);
    }
    void TryAgainProblem()
    {
        LoadYoseProblem();
		Problem_Set ();
		m_nStatus = Problem_Display;
		csGlobal.SetStatus(csGlobal.TR1_Yose2_DisplayProb);
    }

    void SolveProblem()
    {
        LoadYoseProblem();
		nAnswerIndex = nCorrectAnswer;
		AnswerReplay ();
        //Engine_OriginalSetBoard();
        m_nStatus = Problem_Answer;
        csGlobal.SetStatus(csGlobal.TR1_Yose2_Answer);
		/*
        if (nCorrectAnswer >= 1)
            csGlobal.SoundEffect(csGlobal.SOUND_STONE);
        nAnswerIndex = 1;
        */
        lastTime = Time.time;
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
            csDialog.eventReceiver = gameObject;
            csGlobal.SetStatus(csGlobal.TR1_Save);
            dialog.SetActive(true);
        }
    }
    IEnumerator showTR1_SaveDlg()
    {
        yield return new WaitForSeconds(0.001f);
        csDialog.nDlgType = csGlobal.PRSAVE;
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
    void ProcessGuide()
    {
		if (csSaveData.instance.getIsAutoSaving ())
			return;
        
        if (m_bAutoPlayAns)
			return;
        if (dialog.activeSelf == true)
            return;
        //FirstSun
        //if (Input.GetMouseButtonDown(0))
        //    OnMouseDown(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        //if (Input.GetMouseButtonUp(0))
        //    OnMouseUp(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        //OnMouseMove(new Vector2(Input.mousePosition.x, Input.mousePosition.y));


        //Arrow Button
        if (InputManager.Instance.IsTrigger(BTN.LEFT)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_LEFT)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_LEFT))
		{

			switch (m_nStatus)
			{
			case Problem_Solve:
				pressTime = Time.time;
				responseTime = Time.time;
				cursorX--;
				if (cursorX < 0)
				{
					cursorX = 0;
					return;
				}
				csGlobal.SoundEffect(csGlobal.SOUND_CURSOR2);
				break;
			case Problem_Answer:
				nAnswerIndex--;
				if (nAnswerIndex < 1) {
					nAnswerIndex = 1;
					csGlobal.SoundEffect (csGlobal.SOUND_NO);
					return;

				}
				AnswerReplay ();
				csGlobal.SoundEffect(csGlobal.SOUND_SLIDE);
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
			switch (m_nStatus)
			{
			case Problem_Solve:
				cursorX--;
				if (cursorX < 0)
				{
					cursorX = 0;
					return;
				}
				csGlobal.SoundEffect(csGlobal.SOUND_CURSOR2);
				break;
			default:
				break;
			}
		}
		if (InputManager.Instance.IsTrigger(BTN.RIGHT)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_RIGHT)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_RIGHT))
		{

			switch (m_nStatus) {
			case Problem_Solve:
				pressTime = Time.time;
				responseTime = Time.time;
				cursorX++;
				if (cursorX > nBoardSize - 1) {
					cursorX = nBoardSize - 1;
					return;
				}
				csGlobal.SoundEffect (csGlobal.SOUND_CURSOR2);
				break;
			case Problem_Answer:
				nAnswerIndex++;

				if (nAnswerIndex > nCorrectAnswer) {
					nAnswerIndex = nCorrectAnswer;
					csGlobal.SoundEffect (csGlobal.SOUND_NO);
					return;
				}
				AnswerReplay ();
				if (CorrectAnswer [nAnswerIndex - 1] != 979)
					csGlobal.SoundEffect (csGlobal.SOUND_STONE);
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
			switch (m_nStatus)
			{
			case Problem_Solve:
				cursorX++;
				if (cursorX > nBoardSize - 1)
				{
					cursorX = nBoardSize - 1;
					return;
				}
				csGlobal.SoundEffect(csGlobal.SOUND_CURSOR2);
				break;
			default:
				break;
			}

		}
		if (InputManager.Instance.IsTrigger(BTN.UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_UP))
		{

			switch (m_nStatus)
			{
			case Problem_Solve:
				pressTime = Time.time;
				responseTime = Time.time;
				cursorY--;
				if (cursorY < 0)
				{
					cursorY = 0;
					return;
				}
				csGlobal.SoundEffect(csGlobal.SOUND_CURSOR2);
				break;
			case Problem_Answer:
				if (nAnswerIndex == 1)
				{
					csGlobal.SoundEffect(csGlobal.SOUND_NO);
					return;
				}
				nAnswerIndex = 1;
				AnswerReplay ();
				csGlobal.SoundEffect(csGlobal.SOUND_SLIDE);
				break;
			default:
				break;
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
			switch (m_nStatus)
			{
			case Problem_Solve:
				cursorY--;
				if (cursorY < 0)
				{
					cursorY = 0;
					return;
				}
				csGlobal.SoundEffect(csGlobal.SOUND_CURSOR2);
				break;
			default:
				break;
			}
		}
		if (InputManager.Instance.IsTrigger(BTN.DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
		{

			switch (m_nStatus)
			{
			case Problem_Solve:
				pressTime = Time.time;
				responseTime = Time.time;
				cursorY++;
				if (cursorY > nBoardSize - 1)
				{
					cursorY = nBoardSize - 1;
					return;
				}
				csGlobal.SoundEffect(csGlobal.SOUND_CURSOR2);
				break;
			case Problem_Answer:
				if (nAnswerIndex != nCorrectAnswer)
				{
					nAnswerIndex = nCorrectAnswer;
					AnswerReplay ();
					csGlobal.SoundEffect(csGlobal.SOUND_STONE);
				}
				else
				{
					csGlobal.SoundEffect(csGlobal.SOUND_NO);
				}
				break;
			default:
				break;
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
			switch (m_nStatus)
			{
			case Problem_Solve:
				cursorY++;
				if (cursorY > nBoardSize - 1)
				{
					cursorY = nBoardSize - 1;
					return;
				}
				csGlobal.SoundEffect(csGlobal.SOUND_CURSOR2);
				break;
			default:
				break;
			}
		}

		if (!m_bKeyEnable)
			return;
		
        //start button
        if (InputManager.Instance.IsTrigger(BTN.START))
        {
            switch (m_nStatus)
            {
                default:
                    GotoMenu();
                    break;
            }
        }
        //rectangle button
        if (InputManager.Instance.IsTrigger(BTN.Y))
        {
            switch (m_nStatus)
            {
                default:
                    GotoProbList();
                    break;
            }
        }
        //circle button
        if (InputManager.Instance.IsTrigger(BTN.A))
        {
            if (csGlobal.nStatus == csGlobal.ClearLastProb)
            {
                GotoMainMenu();
                return;
            }
            switch (m_nStatus)
            {
                case Problem_Display:
                    m_nStatus = Problem_Solve;
					csGlobal.SetStatus(csGlobal.TR1_Yose2_Solve);
                    break;
                case Problem_Solve:
                    OnDecision();
                    break;
                case Problem_Correct:
                    GotoNextProblem();
                    //csGlobal.SoundEffect(csGlobal.SOUND_SET);
                    //NextProblem();
                    break;
                case Problem_Incorrect:
					SolveProblem ();
                    break;
                case Problem_Answer:
                    // TryAgainProblem();
                    break;
                case Problem_SpecialIncorrect:
					SolveProblem ();
                    break;
				case Problem_AutoPlay_Ans:
					SolveProblem ();
					break;
                default:
                    break;
            }
        }
        //* button
        if (InputManager.Instance.IsTrigger(BTN.B))
        {
            switch (m_nStatus)
            {
                case Problem_Solve:
                    //               m_nStatus = Problem_Display;
                    //csGlobal.SetStatus(csGlobal.TR1_Yose2_DisplayProb);
                    m_nStatus = Problem_Incorrect;//csc add
                    TryAgainProblem();//csc add
                    break;
                case Problem_Correct:
                    TryAgainProblem();
                    break;
                case Problem_Incorrect:
                    TryAgainProblem();
                    break;
                case Problem_SpecialIncorrect:
                    TryAgainProblem();
                    break;
                case Problem_Answer:
                    TryAgainProblem();
                    break;
				case Problem_AutoPlay_Ans:
					TryAgainProblem ();
					break;
                default:
                    break;
            }
        }
        //triangle button
        if (InputManager.Instance.IsTrigger(BTN.X))
        {
            switch (m_nStatus)
            {
				case Problem_AutoPlay_Ans:
				case Problem_Incorrect:
				case Problem_SpecialIncorrect:
					InitAutoPlayAns ();
					SetTimer_AutoAnswer ();
					m_bAutoPlayAns = true;
					m_bKeyEnable = false;
                    // SolveProblem();
                    break;
                default:
                    break;
            }
        }
        //L button
        if (InputManager.Instance.IsTrigger(BTN.L))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (m_nStatus)
            {
                default:
                    //csGlobal.SoundEffect(csGlobal.SOUND_DOWN);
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
            switch (m_nStatus)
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
            switch (m_nStatus)
            {
                default:
                    PrevProblem();
                    break;
            }
        }
        //R button
        if (InputManager.Instance.IsTrigger(BTN.R))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            switch (m_nStatus)
            {
                default:
                    //csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    NextProblem();
					if (nCurProb + 1 == MAX_YOSE2_PROBLEM)
                        txNextArrow = txNextArrowState[2];
                    else
                        txNextArrow = txNextArrowState[1];
                    txReturnArrow = txReturnArrowState[0];
                    break;
            }
        }
        if (Input.GetKeyUp(csKeyCode.KEY_R1))
        {
            switch (m_nStatus)
            {
                default:
					if (nCurProb + 1 == MAX_YOSE2_PROBLEM)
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
            switch (m_nStatus)
            {
                default:
                    //csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    NextProblem();
                    break;
            }
        }
        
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

	void ChangeTurn()
	{
		int i = 0;
		if (m_bTimerEnable == false)
		{
			return;
		}


		m_nMyAnswer--;

		//case special incorrect method
		if (m_nSolveStatus == ReadyStatus)
		{
			if (m_nMyAnswer == 0)
			{
				if (MyAnswer[0] == CorrectAnswer[0])
					m_nSolveStatus = Correct;
				else if (hasIncorMethod == true)
				{
					if (MyAnswer[0] == SpecialIncorrectAnswer[0])
						m_nSolveStatus = SpecialIncorrect;
					else
						m_nSolveStatus = Incorrect;
				}
				else
					m_nSolveStatus = Incorrect;

			}
		}
		switch (m_nSolveStatus)
		{
		case Incorrect:
			m_nStatus = Problem_Incorrect;
			csGlobal.SetStatus(csGlobal.TR1_Yose2_Incorrect);
			csGlobal.SoundEffect(csGlobal.SOUND_NO);
			break;
		case Correct:

			if (m_nMyAnswer > nCorrectAnswer)
			{
				m_nStatus = Problem_Incorrect;
				csGlobal.SetStatus(csGlobal.TR1_Yose2_Incorrect);
				csGlobal.SoundEffect(csGlobal.SOUND_NO);
			}
			else if (MyAnswer[m_nMyAnswer] != CorrectAnswer[m_nMyAnswer])
			{
				m_nStatus = Problem_Incorrect;
				csGlobal.SetStatus(csGlobal.TR1_Yose2_Incorrect);
				csGlobal.SoundEffect(csGlobal.SOUND_NO);
			}
			else if (m_nMyAnswer == nCorrectAnswer - 1)
			{
				/*
				if (nSymbolABCDStones > 0) {
					for (i = 0; i < nSymbolABCDStones; i++) {
						MyAnswer[m_nMyAnswer + 1] = symbolsABCD[i];
						Engine_SetBoard(m_nMyAnswer + 2, true, i);
						m_nMyAnswer++;
					}
				}
				*/

				m_nStatus = Problem_Correct;
				SetTimer_ViewCorrectAnswer ();
				m_bKeyEnable = false;
				if (nCurProb + 1 == MAX_YOSE2_PROBLEM)
				{
					csGlobal.SetStatus(csGlobal.ClearLastProb);
				}
				else
					csGlobal.SetStatus(csGlobal.TR1_Yose2_Correct);
				csGlobal.SoundEffect(csGlobal.SOUND_OK);
				csGlobal.SetCheckProblem();
			}
			else
			{
				//콤퓨터가 자체로 놓게 하자
				m_nMyAnswer++;
				// csGlobal.SoundEffect(csGlobal.SOUND_STONE); // No.260 Del
				if (CorrectAnswer[m_nMyAnswer] == 979)
				{
					MyAnswer[m_nMyAnswer] = CorrectAnswer[m_nMyAnswer];
					m_nMyAnswer++;
					csGlobal.SetStatus(csGlobal.TR1_Yose2_Pass);
					return;
				}

				MyAnswer[m_nMyAnswer] = CorrectAnswer[m_nMyAnswer];

				int x, y;
				x = CorrectAnswer[m_nMyAnswer] % 20;
				y = CorrectAnswer[m_nMyAnswer] / 20;
				Engine_SetBoard(m_nMyAnswer + 1, false, 0);
				Engine_FindDeadStones(x, y, 2 - m_nMyAnswer % 2);
				csGlobal.SoundEffect(csGlobal.SOUND_STONE); // No.260 Add
				if (m_nMyAnswer == nCorrectAnswer - 1)
				{
					/*
					if (nSymbolABCDStones > 0) {
						for (i = 0; i < nSymbolABCDStones; i++) {
							MyAnswer[m_nMyAnswer + 1] = symbolsABCD[i];
							Engine_SetBoard(m_nMyAnswer + 2, true, i);
							m_nMyAnswer++;
						}
					}
					*/

					m_nStatus = Problem_Correct;
					SetTimer_ViewCorrectAnswer ();
					m_bKeyEnable = false;
					if (nCurProb + 1 == MAX_YOSE2_PROBLEM)
					{
						csGlobal.SetStatus(csGlobal.ClearLastProb);
					}
					else
						csGlobal.SetStatus(csGlobal.TR1_Yose2_Correct);
					csGlobal.SoundEffect(csGlobal.SOUND_OK);
					csGlobal.SetCheckProblem();
				}
			}
			break;
		case SpecialIncorrect:
			if (m_nMyAnswer > nSpecialIncorrectAnswer)
			{
				m_nStatus = Problem_Incorrect;
				csGlobal.SetStatus(csGlobal.TR1_Yose2_Incorrect);
				csGlobal.SoundEffect(csGlobal.SOUND_NO);
			}
			else if (MyAnswer[m_nMyAnswer] != SpecialIncorrectAnswer[m_nMyAnswer])
			{
				m_nStatus = Problem_Incorrect;
				csGlobal.SetStatus(csGlobal.TR1_Yose2_Incorrect);
				csGlobal.SoundEffect(csGlobal.SOUND_NO);
			}
			else if (m_nMyAnswer == nSpecialIncorrectAnswer - 1)
			{
				m_nStatus = Problem_SpecialIncorrect;
				csGlobal.SetStatus(csGlobal.TR1_Yose2_Incorrect);
				csGlobal.SoundEffect(csGlobal.SOUND_NO);
			}
			else
			{
				//콤퓨터가 자체로 놓게 하자
				// csGlobal.SoundEffect(csGlobal.SOUND_STONE); // No.325~328 Del
				if (SpecialIncorrectAnswer[m_nMyAnswer + 1] == 777)
				{
					m_nMyAnswer++;
					m_nStatus = Problem_SpecialIncorrect;
					csGlobal.SetStatus(csGlobal.TR1_Yose2_Incorrect);
					csGlobal.SoundEffect(csGlobal.SOUND_NO);
					return;
				}
				m_nMyAnswer++;
				MyAnswer[m_nMyAnswer] = SpecialIncorrectAnswer[m_nMyAnswer];
				int x, y;
				x = SpecialIncorrectAnswer[m_nMyAnswer] % 20;
				y = SpecialIncorrectAnswer[m_nMyAnswer] / 20;
				Engine_SetBoard(m_nMyAnswer + 1, false, 0);
				Engine_FindDeadStones(x, y, 2 - m_nMyAnswer % 2);
				csGlobal.SoundEffect(csGlobal.SOUND_STONE); // No.325~328 Add
				if (m_nMyAnswer >= nSpecialIncorrectAnswer - 2)
				{
					m_nStatus = Problem_SpecialIncorrect;
					csGlobal.SetStatus(csGlobal.TR1_Yose2_Incorrect);
					csGlobal.SoundEffect(csGlobal.SOUND_NO);
				}
			}
			break;
		}
		m_nMyAnswer ++;

	}
		
	void ForwardAnswer()
	{
		nAnswerIndex++;

		if (nAnswerIndex > nCorrectAnswer)
		{
			nAnswerIndex = nCorrectAnswer;

			KillTimer_AutoAnswer ();
			m_bAutoPlayAns = false;

			KillTimer_ViewCorrectAnswer ();
			m_bKeyEnable = true;
			return;
		}
		AnswerReplay ();
		if (CorrectAnswer[nAnswerIndex - 1] != 979)
			csGlobal.SoundEffect(csGlobal.SOUND_STONE);
		return;
	}

	void AnswerReplay() {
		int i = 0, x = 0, y = 0, nColor;
		Engine_OriginalSetBoard();

		for (i = 0; i < nAnswerIndex; i++) {
			if (CorrectAnswer [i] == 999)
				break;
			if (CorrectAnswer [i] == 979)
				continue;
			
			if (bIsFirstBlack)
				nColor = 1 + i % 2;
			else
				nColor = 2 - i % 2;

			x = CorrectAnswer[i] % 20;
			y = CorrectAnswer[i] / 20;

			if ((m_byBoard [y, x] == BLACK_STONE) || (m_byBoard [y, x] == WHITE_STONE))
				continue;

			m_byBoard [y, x] = (byte)nColor;
			Engine_FindDeadStones(x, y, 3 - nColor);
		}
	}

	void InitAutoPlayAns()
	{
		LoadYoseProblem ();

		nAnswerIndex = 0;
		AnswerReplay ();

		m_nStatus = Problem_AutoPlay_Ans;
		m_nSolveStatus = Incorrect;
		csGlobal.SetStatus(csGlobal.TR1_Yose2_Incorrect);
	}

	void DrawAnswerMove()
	{
		if (nAnswerIndex >= nCorrectAnswer)
		{
			nAnswerIndex = nCorrectAnswer;
		}

		int i, x, y, nColor;
		Vector2 pt;
		int index = 0;
		for (i = 0; i < nAnswerIndex; i++)
		{
			if (CorrectAnswer [i] == 979) {
				continue;
			}

			x = CorrectAnswer[i] % 20;
			y = CorrectAnswer[i] / 20;
			pt = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, x, y);

			if (bIsFirstBlack)
				nColor = 1 + i % 2;
			else
				nColor = 2 - i % 2;
			
			if ((m_byBoard [y, x] == BLACK_STONE) || (m_byBoard [y, x] == WHITE_STONE)) {
				if (nColor == BLACK_STONE)
				{
					DrawTextureAtPoint(pt, txBStone);
					DrawTextureAtPoint(pt, txWNumber[i + 1]);
				}
				else
				{
					DrawTextureAtPoint(pt, txWStone);
					DrawTextureAtPoint(pt, txBNumber[i + 1]);
				}
			}
		}

		if (nAnswerIndex == nCorrectAnswer) {
			for (i = 0; i < nSymbolABCDStones; i++)
			{
				if (symbolsABCD[i] == 999)
					break;

				x = symbolsABCD[i] % 20;
				y = symbolsABCD[i] / 20;
				pt = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, x, y);
				MyDrawTexture(pt.x - txSymbol[index].width / 2 / 2, pt.y - txSymbol[index].height / 2 / 2, txSymbol[index]);//csc scale
                index++;
			}
		}


		if ( (nAnswerIndex > 0) && (CorrectAnswer[nAnswerIndex - 1] == 979) )
		{
			MyDrawTexture(0, 0, csGlobal.instance.txMenuWindow2);
			MyDrawTexture(131, 65, csGlobal.instance.txMenuWindow1);
			csGlobal.MyDrawTexture(179, 132, csGlobal.instance.txMenuConfirm[6]);
		}

	}

	void SetTimer_ChangeTurn()
	{
		m_nTimerChangeTurn = 0;
		timerlastTime_ChangeTurn = Time.time;
	}

	void KillTimer_ChangeTurn()
	{
		m_nTimerChangeTurn = -1;
		timerlastTime_ChangeTurn = Time.time;
	}

	void OnTimer_ChangeTurn()
	{
		if (m_bTimerEnable == false)  return;

		if (m_nTimerChangeTurn >= 0) {
			KillTimer_ChangeTurn ();
			m_bKeyEnable = true;
			ChangeTurn ();
		}
	}

	void SetTimer_AniResult()
	{
		m_nAniResult = 0;
		timerlastTime_AniResult = Time.time;
	}

	void KillTimer_AniResult()
	{
		m_nAniResult = -1;
		timerlastTime_AniResult = Time.time;
	}

	void OnTimer_AniResult()
	{
		if (m_bTimerEnable == false)  return;

		if (m_nAniResult >= 0) {
			KillTimer_AniResult ();
			m_bKeyEnable = true;
			ChangeTurn ();
		}
	}

	void SetTimer_ViewCorrectAnswer()
	{
		m_nTimerViewCorrectAnswer = 0;
		timerlastTime_ViewCorrectAnswer = Time.time;
	}

	void KillTimer_ViewCorrectAnswer()
	{
		m_nTimerViewCorrectAnswer = -1;
		timerlastTime_ViewCorrectAnswer = Time.time;
	}

	void OnTimer_ViewCorrectAnswer()
	{
		if (m_bTimerEnable == false)  return;

		if (m_nTimerViewCorrectAnswer >= 0) {
			KillTimer_ViewCorrectAnswer ();
			m_bKeyEnable = true;
		}
	}

	void SetTimer_AutoAnswer()
	{
		m_nTimerAutoAns = 0;
		timerlastTime_AutoAns = Time.time;
	}

	void KillTimer_AutoAnswer()
	{
		m_nTimerAutoAns = -1;
		timerlastTime_AutoAns = Time.time;
	}

	void OnTimer_AutoAnswer()
	{
		if (m_bTimerEnable == false)  return;

		if (m_nTimerAutoAns >= 0) {
			ForwardAnswer();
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
        isPrevMoveBtnDown = false;
        isNextMoveBtnDown = false;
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
        //menu
        if (csGlobal.isMouseInTexture(mousePos, 889, 13, txBtnMenu))
        {
            isMenuBtnDown = true;
            return;
        }
        //prev, next
        if (m_nStatus == Problem_Answer)
        {
            //
            if (csGlobal.isMouseInTexture(mousePos, 17, 492, txMainBtn))
            {
                isPrevMoveBtnDown = true;
                return;
            }
            //
            if (csGlobal.isMouseInTexture(mousePos, 154, 492, txMainBtn))
            {
                isNextMoveBtnDown = true;
                return;
            }
        }
        //answer
        if (m_nStatus == Problem_AutoPlay_Ans
             || m_nStatus == Problem_Incorrect
             || m_nStatus == Problem_SpecialIncorrect
             || m_nStatus == Problem_Answer)
        {
            //
            if (csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtn))
            {
                isAnswerBtnDown = true;
                return;
            }
        }
        //undo
        if (m_nStatus == Problem_Solve
            || m_nStatus == Problem_Correct
            || m_nStatus == Problem_Incorrect
            || m_nStatus == Problem_SpecialIncorrect
            || m_nStatus == Problem_Answer
            || m_nStatus == Problem_AutoPlay_Ans)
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

        if (csGlobal.isMouseInTexture(mousePos, 849, 89, txNextArrow))
        {
            isNextBtnDown = true;
            pressTime = Time.time;
            responseTime = Time.time;
            switch (m_nStatus)
            {
                default:
                    //csGlobal.SoundEffect(csGlobal.SOUND_UP);
                    NextProblem();
                    if (nCurProb + 1 == MAX_YOSE2_PROBLEM)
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
            switch (m_nStatus)
            {
                default:
                    //csGlobal.SoundEffect(csGlobal.SOUND_DOWN);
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
        else if (csGlobal.isMouseInTexture(mousePos, 0, 0, txBoard))
        {
            isBoardDown = true;
            for (int i = 0; i < nBoardSize; i++)
            {
                for (int j = 0; j < nBoardSize; j++)
                {
                    Vector2 rect = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, i, j);
                    if (csGlobal.isMouseInTexture(mousePos, rect.x - txCursor.width / 2 / 2, rect.y - txCursor.height / 2 / 2, txCursor))//csc scale
                    {
                        cursorX = i;
                        cursorY = j;
                    }
                }
            }
            return;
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
            switch (m_nStatus)
            {
                default:
                    //csGlobal.SoundEffect(csGlobal.SOUND_UP);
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
            switch (m_nStatus)
            {
                default:
                    PrevProblem();
                    break;
            }
            return;
        }
        else if (isBoardDown && csGlobal.isMouseInTexture(mousePos, 0, 0, txBoard))
        {
            for (int i = 0; i < nBoardSize; i++)
            {
                for (int j = 0; j < nBoardSize; j++)
                {
                    Vector2 rect = csGlobal.ConvertCursorOfPos_Logic2Real(nBoardSize, i, j);
                    if (csGlobal.isMouseInTexture(mousePos, rect.x - txCursor.width / 2 / 2, rect.y - txCursor.height / 2 / 2, txCursor))//csc scale
                    {
                        cursorX = i;
                        cursorY = j;
                    }
                }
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

            switch (m_nStatus)
            {
                default:
                    GotoMenu();
                    break;
            }
            return;
        }
        if (m_nStatus == Problem_Answer)
        {
            //
            if (isPrevMoveBtnDown && csGlobal.isMouseInTexture(mousePos, 17, 492, txMainBtn))
            {
                resetMainBtnFlag();
                nAnswerIndex--;
                if (nAnswerIndex < 1)
                {
                    nAnswerIndex = 1;
                    csGlobal.SoundEffect(csGlobal.SOUND_NO);
                    return;

                }
                AnswerReplay();
                csGlobal.SoundEffect(csGlobal.SOUND_SLIDE);
                return;
            }
            //
            if (isNextMoveBtnDown && csGlobal.isMouseInTexture(mousePos, 154, 492, txMainBtn))
            {
                resetMainBtnFlag();
                nAnswerIndex++;
                if (nAnswerIndex > nCorrectAnswer)
                {
                    nAnswerIndex = nCorrectAnswer;
                    csGlobal.SoundEffect(csGlobal.SOUND_NO);
                    return;
                }
                AnswerReplay();
                if (CorrectAnswer[nAnswerIndex - 1] != 979)
                    csGlobal.SoundEffect(csGlobal.SOUND_STONE);
                return;
            }
        }
        if (m_nStatus == Problem_AutoPlay_Ans
             || m_nStatus == Problem_Incorrect
             || m_nStatus == Problem_SpecialIncorrect
             || m_nStatus == Problem_Answer)
        {
            //
            if (isAnswerBtnDown && csGlobal.isMouseInTexture(mousePos, 674, 492, txMainBtn))
            {
                resetMainBtnFlag();
                switch (m_nStatus)
                {
                    case Problem_AutoPlay_Ans:
                    case Problem_Incorrect:
                    case Problem_SpecialIncorrect:
                    case Problem_Answer:
                        InitAutoPlayAns();
                        SetTimer_AutoAnswer();
                        m_bAutoPlayAns = true;
                        m_bKeyEnable = false;
                        // SolveProblem();
                        break;
                    default:
                        break;
                }
                return;
            }
        }

        if (m_nStatus == Problem_Solve
            || m_nStatus == Problem_Correct
            || m_nStatus == Problem_Incorrect
            || m_nStatus == Problem_SpecialIncorrect
            || m_nStatus == Problem_Answer
            || m_nStatus == Problem_AutoPlay_Ans)
        {
            if (isUndoBtnDown && csGlobal.isMouseInTexture(mousePos, 811, 492, txMainBtn))
            {
                resetMainBtnFlag();
                switch (m_nStatus)
                {
                    case Problem_Solve:
                        //m_nStatus = Problem_Display;
                        //csGlobal.SetStatus(csGlobal.TR1_Yose2_DisplayProb);
                        m_nStatus = Problem_Incorrect;//csc add
                        TryAgainProblem();//csc add
                        break;
                    case Problem_Correct:
                        TryAgainProblem();
                        break;
                    case Problem_Incorrect:
                        TryAgainProblem();
                        break;
                    case Problem_SpecialIncorrect:
                        TryAgainProblem();
                        break;
                    case Problem_Answer:
                        TryAgainProblem();
                        break;
                    case Problem_AutoPlay_Ans:
                        TryAgainProblem();
                        break;
                    default:
                        break;
                }
                return;
            }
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
            switch (m_nStatus)
            {
                default:
                    if (nCurProb + 1 == MAX_YOSE2_PROBLEM)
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
            switch (m_nStatus)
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
        else
        {

            if (csGlobal.nStatus == csGlobal.ClearLastProb)
            {
                GotoMainMenu();
                return;
            }
            switch (m_nStatus)
            {
                case Problem_Display:
                    m_nStatus = Problem_Solve;
                    csGlobal.SetStatus(csGlobal.TR1_Yose2_Solve);
                    break;
                case Problem_Solve:
                    if (isBoardDown && csGlobal.isMouseInTexture(mousePos, 0, 0, txBoard))//first sun
                    {
                        resetMainBtnFlag();
                        OnDecision();
                    }
                    break;
                case Problem_Correct:
                    GotoNextProblem();
                    //csGlobal.SoundEffect(csGlobal.SOUND_SET);
                    //NextProblem();
                    break;
                case Problem_Incorrect:
                    SolveProblem();
                    break;
                case Problem_Answer:
                    // TryAgainProblem();
                    break;
                case Problem_SpecialIncorrect:
                    SolveProblem();
                    break;
                case Problem_AutoPlay_Ans:
                    SolveProblem();
                    break;
                default:
                    break;
            }
        }

        resetMainBtnFlag();
    }
}
