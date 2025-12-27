using UnityEngine;
using System.Collections;
using IgoGame;
public class csMenuScroll : MonoBehaviour {
    public GameObject BgAudioSource;
    public AudioClip BgAudioClip;

    public GameObject dlgBranch;
    public GameObject Title;
    public GameObject LI;
    public GameObject Explain;
	public GameObject guideObj;

    Texture txTitleLv;
    Texture txListFocus;
    Texture txBtn;
    Texture txBtnExplain;
    Texture txBtnProblem;
    Texture[] txB2Level = new Texture[50];
    Texture txCheck;
    Texture txScrollDown;
    Texture txScrollUp;

    Rect rcTitleLv;
    Rect rcScrollBar;
    Rect rcListFocus;
    Rect rcBtn;
    Rect rcBtnExplain;
    Rect rcBtnProblem;
    Rect rcB2Level;
    Rect rcCheck;

    Color color = Color.white;
    
    int lvCount;
    int nChoice;
    int nFirstNum;
    bool[] hasProblem = new bool[50];
    bool[] hasExplain = new bool[50];
    string[] pos = new string[50];
    float scrollY, scrollStep;
    int kwon, jang;

    int status;
    const int   Status_None = 1,
                Status_Dialog_Format = 2,
                Status_Dialog_Branch = 3;

    float pressTime;
    float responseTime;
	// Use this for initialization
	void Start () {
        InitializeGame();
        OnActive();
    }
    public void OnActive()
    {
        csGlobal.SetStatus(csGlobal.B2_MainMenu);
        //InitializeGame();
        LoadResources();
        
    }
    // Update is called once per frame

    //FirstSun
    Texture txBtnInitial;
    Texture txBtnTitle;
    Texture txMainBtn;
    Texture txMainBtnFocus;
    bool isInitialBtnDown = false;
    bool isTitleBtnDown = false;


    bool isScrollUpBtnDown = false;
    bool isScrollDownBtnDown = false;
    bool isScrollBtnDown = false;
    bool isScrollItemDown = false;

    Vector2 oldMousePos;
    
    // Mouse hover and click tracking
    bool isInitialBtnHovered = false;
    bool isTitleBtnHovered = false;
    bool isInitialBtnClicked = false;
    bool isTitleBtnClicked = false;
    int hoveredListItemIndex = -1; // -1 means no list item is hovered
    int clickedListItemIndex = -1; // -1 means no list item is clicked
    float clickTime = 0f; // Time when button was clicked
    private void UpdateMouseHover(Vector2 mousePos)
    {
        // Reset hover states
        isInitialBtnHovered = false;
        isTitleBtnHovered = false;
        hoveredListItemIndex = -1;
        
        // Check main buttons
        if (csGlobal.isMouseInTexture(mousePos, 772, 486, txMainBtn) || 
            csGlobal.isMouseInTexture(mousePos, 772, 486, txMainBtnFocus))
        {
            isInitialBtnHovered = true;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn) || 
                 csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtnFocus))
        {
            isTitleBtnHovered = true;
        }
        
        // Check list items
        for (int i = 0; i < 5; i++)
        {
            rcListFocus.y = (97 + i * 74);
            if (csGlobal.isMouseInTexture(mousePos, 84, rcListFocus.y, txListFocus))
            {
                hoveredListItemIndex = i;
                break;
            }
        }
    }
    
    private void HandleMouseDown(Vector2 mousePos)
    {
        // Reset click states
        isInitialBtnClicked = false;
        isTitleBtnClicked = false;
        clickedListItemIndex = -1;
        
        // Check main buttons
        if (csGlobal.isMouseInTexture(mousePos, 772, 486, txMainBtn) || 
            csGlobal.isMouseInTexture(mousePos, 772, 486, txMainBtnFocus))
        {
            isInitialBtnDown = true;
            isInitialBtnClicked = true;
            clickTime = Time.time;
            return;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn) || 
                 csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtnFocus))
        {
            isTitleBtnDown = true;
            isTitleBtnClicked = true;
            clickTime = Time.time;
            return;
        }
        
        // Check list items
        for (int i = 0; i < 5; i++)
        {
            rcListFocus.y = (97 + i * 74);
            if (csGlobal.isMouseInTexture(mousePos, 84, rcListFocus.y, txListFocus))
            {
                clickedListItemIndex = i;
                clickTime = Time.time;
                return;
            }
        }
        
        // Handle scroll buttons (immediate, no delay)
        if (csGlobal.isMouseInTexture(mousePos, 849, 81, csGlobal.instance.txScrollUp3))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice--;
            if (nChoice == -1)
            {
                nChoice = 0;
                if (nFirstNum > 0)
                    nFirstNum--;
                else
                    return;
            }
            txScrollUp = csGlobal.instance.txScrollUp2;
            isScrollUpBtnDown = true;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 849, 439, csGlobal.instance.txScrollDown3))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice++;
            if (nChoice == 5)
            {
                nChoice = 4;
                if (nFirstNum + nChoice < lvCount - 1)
                    nFirstNum++;
                else
                    return;
            }
            txScrollDown = csGlobal.instance.txScrollDown2;
            isScrollDownBtnDown = true;
        }
        
        //scroll
        if (csGlobal.isMouseInTexture(mousePos, rcScrollBar.x, rcScrollBar.y, csGlobal.instance.txScrollBar1))
        {
            isScrollBtnDown = true;
        }
        
        oldMousePos = mousePos;
    }
    
    private void HandleMouseUp(Vector2 mousePos)
    {
        // Cancel click if mouse released outside button
        if (isInitialBtnDown && !csGlobal.isMouseInTexture(mousePos, 772, 486, txMainBtn) && 
            !csGlobal.isMouseInTexture(mousePos, 772, 486, txMainBtnFocus))
        {
            isInitialBtnClicked = false;
            isInitialBtnDown = false;
            clickTime = 0f;
        }
        if (isTitleBtnDown && !csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn) && 
            !csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtnFocus))
        {
            isTitleBtnClicked = false;
            isTitleBtnDown = false;
            clickTime = 0f;
        }
        if (clickedListItemIndex >= 0)
        {
            bool stillOverItem = false;
            for (int i = 0; i < 5; i++)
            {
                rcListFocus.y = (97 + i * 74);
                if (i == clickedListItemIndex && csGlobal.isMouseInTexture(mousePos, 84, rcListFocus.y, txListFocus))
                {
                    stillOverItem = true;
                    break;
                }
            }
            if (!stillOverItem)
            {
                clickedListItemIndex = -1;
                clickTime = 0f;
            }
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
        if(isScrollItemDown)
        {
            //item
            for (int i = 0; i < 5; i++)
            {
                rcListFocus.y = (97 + i * 74);
                if (csGlobal.isMouseInTexture(mousePos, 84, rcListFocus.y, txListFocus))
                {
                    nChoice = i;
                    // Will be handled by ExecuteDelayedButtonAction if clickedListItemIndex is set
                }
            }
        }
        isScrollUpBtnDown = false;
        isScrollDownBtnDown = false;
        isScrollBtnDown = false;
        isScrollItemDown = false;
    }
    
    private void ExecuteDelayedButtonAction()
    {
        if (isInitialBtnClicked)
        {
            isInitialBtnClicked = false;
            isInitialBtnDown = false;
            csGlobal.SetStatus(csGlobal.B2_Format);
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            csDialog.nDlgType = csGlobal.FORMAT;
            dlgBranch.GetComponent<csDialog>().SetDefaultChoice(1);
            csDialog.eventReceiver = gameObject;
            dlgBranch.SetActive(true);
            return;
        }
        
        if (isTitleBtnClicked)
        {
            isTitleBtnClicked = false;
            isTitleBtnDown = false;
            csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
            csGlobal.GotoScene(gameObject, Title);
            return;
        }
        
        if (clickedListItemIndex >= 0)
        {
            int itemIndex = clickedListItemIndex;
            clickedListItemIndex = -1;
            nChoice = itemIndex;
            
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            string strLevel = pos[nFirstNum + nChoice + 1];
            kwon = System.Convert.ToInt32(strLevel.Substring(0, 1)) - 1;
            jang = System.Convert.ToInt32(strLevel.Substring(2, 1)) - 1;
            if (hasExplain[nFirstNum + nChoice + 1])
            {
                if (hasProblem[nFirstNum + nChoice + 1])
                {
                    csGlobal.m_kwon = kwon;
                    csGlobal.m_jang = jang;
                    csGlobal.SetStatus(csGlobal.B2_SelectExProb);
                    csDialog.nDlgType = csGlobal.BRANCH;
                    csDialog.eventReceiver = this.gameObject;
                    dlgBranch.SetActive(true);
                }
                else
                {
                    GotoExplain();
                }
            }
            else if (hasProblem[nFirstNum + nChoice + 1])
            {
                GotoProblemList();
            }
            return;
        }
    }
    
    //FirstSun
    private void OnMouseUp(Vector2 mousePos)
    {
        if (isScrollUpBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 81, csGlobal.instance.txScrollUp3))
        {
            txScrollUp = csGlobal.instance.txScrollUp1;
        }
        else if (isScrollDownBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 439, csGlobal.instance.txScrollDown3))
        {
            txScrollDown = csGlobal.instance.txScrollDown1;
        }
        if(isScrollItemDown)
        {
            //item
            for (int i = 0; i < 5; i++)
            {
                rcListFocus.y = (97 + i * 74);
                if (csGlobal.isMouseInTexture(mousePos, 84, rcListFocus.y, txListFocus))
                {
                    nChoice = i;

                    csGlobal.SoundEffect(csGlobal.SOUND_SET);

                    string strLevel = pos[nFirstNum + nChoice + 1];
                    kwon = System.Convert.ToInt32(strLevel.Substring(0, 1)) - 1;
                    jang = System.Convert.ToInt32(strLevel.Substring(2, 1)) - 1;
                    if (hasExplain[nFirstNum + nChoice + 1])
                    {
                        if (hasProblem[nFirstNum + nChoice + 1])
                        {
                            csGlobal.m_kwon = kwon;
                            csGlobal.m_jang = jang;
                            csGlobal.SetStatus(csGlobal.B2_SelectExProb);
                            csDialog.nDlgType = csGlobal.BRANCH;
                            csDialog.eventReceiver = this.gameObject;
                            dlgBranch.SetActive(true);
                        }
                        else
                        {
                            GotoExplain();
                        }
                    }
                    else if (hasProblem[nFirstNum + nChoice + 1])
                    {
                        GotoProblemList();
                    }
                }
            }
        }
        isScrollUpBtnDown = false;
        isScrollDownBtnDown = false;
        isScrollBtnDown = false;
        isScrollItemDown = false;

        if (isInitialBtnDown && csGlobal.isMouseInTexture(mousePos, 772, 486, txMainBtn))
        {
            csGlobal.SetStatus(csGlobal.B2_Format);
            csGlobal.SoundEffect(csGlobal.SOUND_SET);
            csDialog.nDlgType = csGlobal.FORMAT;
            dlgBranch.GetComponent<csDialog>().SetDefaultChoice(1);
            csDialog.eventReceiver = gameObject;
            dlgBranch.SetActive(true);
        }
        else if (isTitleBtnDown && csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn))
        {
            csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
            csGlobal.GotoScene(gameObject, Title);
        }
        isInitialBtnDown = false;
        isTitleBtnDown = false;

    }
    private void OnMouseDown(Vector2 mousePos)
    {
        //Debug.Log("MenuScroll Option");
        
        if (csGlobal.isMouseInTexture(mousePos, 849, 81, csGlobal.instance.txScrollUp3))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice--;
            if (nChoice == -1)
            {
                nChoice = 0;
                if (nFirstNum > 0)
                    nFirstNum--;
                else
                    return;
            }
            txScrollUp = csGlobal.instance.txScrollUp2;
            isScrollUpBtnDown = true;
        }
        else if (csGlobal.isMouseInTexture(mousePos, 849, 439, csGlobal.instance.txScrollDown3))
        {
            pressTime = Time.time;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice++;
            if (nChoice == 5)
            {
                nChoice = 4;
                if (nFirstNum + nChoice < lvCount - 1)
                    nFirstNum++;
                else
                    return;
            }
            txScrollDown = csGlobal.instance.txScrollDown2;
            isScrollDownBtnDown = true;
        }
        //scroll
        if (csGlobal.isMouseInTexture(mousePos, rcScrollBar.x, rcScrollBar.y, csGlobal.instance.txScrollBar1))
        {
            isScrollBtnDown = true;
        }
        //item
        for (int i = 0; i < 5; i++)
        {
            rcListFocus.y = (97 + i * 74);
            if (csGlobal.isMouseInTexture(mousePos, 84, rcListFocus.y, txListFocus))
            {
                nChoice = i;
                isScrollItemDown = true;
            }
        }
        //Main Buttons
        if (csGlobal.isMouseInTexture(mousePos, 772, 486, txMainBtn))
            isInitialBtnDown = true;
        else if (csGlobal.isMouseInTexture(mousePos, 61, 486, txMainBtn))
            isTitleBtnDown = true;

        oldMousePos = mousePos;
    }
    private void OnMouseMove(Vector2 mousePos)
    {
        //up
        if (isScrollUpBtnDown &&  csGlobal.isMouseInTexture(mousePos, 849, 81, csGlobal.instance.txScrollUp3))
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
                nChoice = 0;
                if (nFirstNum > 0)
                    nFirstNum--;
                else
                    txScrollUp = csGlobal.instance.txScrollUp3;
            }
        }
        //down
        else if (isScrollDownBtnDown && csGlobal.isMouseInTexture(mousePos, 849, 439, csGlobal.instance.txScrollDown3))
        {
            if (Time.time - pressTime < csGlobal.downReadyInterval)
                return;
            if (Time.time - responseTime < csGlobal.responseInterval)
                return;
            responseTime = Time.time;
            csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice++;
            if (nChoice == 5)
            {
                nChoice = 4;
                if (nFirstNum + nChoice < lvCount - 1)
                    nFirstNum++;
            }
        }
        //scroll
        if (isScrollBtnDown)
        {
            float posY = csGlobal.convertScreenToGUI(mousePos).y / csGlobal.scaleH
                - csGlobal.convertScreenToGUI(oldMousePos).y / csGlobal.scaleH;
            if (!(rcScrollBar.y + posY <= (csGlobal.scrollMinY + 0.3) 
                || rcScrollBar.y + posY >= (csGlobal.scrollMaxY - 0.3 + scrollStep / 2)))
                rcScrollBar.y += posY;

            nChoice =(int) ((rcScrollBar.y - csGlobal.scrollMinY) / scrollStep);

            if (nChoice > 4)
            {
                nFirstNum = (nChoice - 4);
                nChoice = nChoice - nFirstNum;
            } else if (nChoice <= 4)
            {
                nFirstNum = 0;
            }
        }
        //item
        if (isScrollItemDown)
        {
            for (int i = 0; i < 5; i++)
            {
                rcListFocus.y = (97 + i * 74);
                if (csGlobal.isMouseInTexture(mousePos, 84, rcListFocus.y, txListFocus))
                {
                    nChoice = i;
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
            //Debug.Log("scroll up");
            pressTime = Time.time;
            responseTime = Time.time;
            //csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice--;
            if (nChoice == -1)
            {
                nChoice = 0;
                if (nFirstNum > 0)
                    nFirstNum--;
                else
                    return;
            }
            txScrollUp = csGlobal.instance.txScrollUp2;
            isScrollUpBtnDown = true;
        }
        else if (delta < 0f)//down
        {
            //Debug.Log("scroll down");
            pressTime = Time.time;
            responseTime = Time.time;
            //csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
            nChoice++;
            if (nChoice == 5)
            {
                nChoice = 4;
                if (nFirstNum + nChoice < lvCount - 1)
                    nFirstNum++;
                else
                    return;
            }
            txScrollDown = csGlobal.instance.txScrollDown2;
            isScrollDownBtnDown = true;
        }
        else if(pre_detal != delta && delta == 0)//means 0
        {
            isScrollUpBtnDown = false;
            isScrollDownBtnDown = false;
        }
        pre_detal = delta;
    }
    void Update()
    {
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
			if (csGlobal.colorOut.a < 0) {
				csGlobal.colorOut.a = 0.0f;
				// csGlobal.isWaitingOut = false;
			}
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
        if (csGlobal.isWaitingLi2B2 == true)
        {
            color.a = ((Time.time - csGlobal.lastTime)) / (csGlobal.inverval_SceneJump);
			if (color.a > 1) {
				color.a = 1.0f;
				csGlobal.isWaitingLi2B2 = false;
			}
            return;
        }
        
        if (csGlobal.nStatus == csGlobal.LI1_ProbList)
            return;
        
        // Disable mouse input in background when Initialize window (dlgBranch) is active
        bool isInitializeWindowActive = (dlgBranch != null && dlgBranch.activeSelf);
        
        if (!isInitializeWindowActive)
        {
            // Enable mouse input for hover and click only when Initialize window is not active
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
        }
        else
        {
            // Reset hover and click states when Initialize window is active
            isInitialBtnHovered = false;
            isTitleBtnHovered = false;
            hoveredListItemIndex = -1;
            isInitialBtnClicked = false;
            isTitleBtnClicked = false;
            clickedListItemIndex = -1;
            clickTime = 0f;
        }
        
        ProcessGuide();
    }
    public void OnDestroyDialog(int nResult)
    {   
        if (nResult == 0)
            GotoExplain();
        else
            GotoProblemList();
    }
    void GotoExplain()
    {   
        csGlobal.m_kwon = kwon;
        csGlobal.m_jang = jang;

		//< No.270	
		csGuide guide = guideObj.GetComponent<csGuide>();
		guide.isLoadingStatus = true;
		guide.SetTimer_Load ();
		//>

        csGlobal.GotoScene(gameObject, Explain);
    }
    void GotoProblemList()
    {   
        csGlobal.m_kwon = kwon;
        csGlobal.m_jang = jang;
        if (csGlobal.m_pyon == 2 && csGlobal.m_kwon == 1)
        {
            if (csGlobal.m_jang == 4)
                csGlobal.m_jang = 3;
            else if (csGlobal.m_jang == 3)
                csGlobal.m_jang = 4;
        }
        csCommon.instance.m_nCurProb = csCommon.instance.m_nAryProb[csGlobal.m_pyon, csGlobal.m_kwon, csGlobal.m_jang]; ;

        csGlobal.GotoScene(gameObject, LI);
    }
    void OnGUI()
    {
        GUI.depth = 2;
        GUI.color = Color.white;
        if (csGlobal.isWaitingLi2B2 || csGlobal.isWaitingLi2B2In)
            GUI.color = color;
        else if (csGlobal.isWaitingOut || csGlobal.isWaitingIn)
            GUI.color = csGlobal.colorOut;
        // csGlobal.MyDrawTexture(0, 0, csGlobal.instance.txBackground);
        if (csGlobal.nStatus == csGlobal.LI1_ProbList)
            return;
        
        csGlobal.MyDrawTexture(61, 19, csGlobal.instance.txListWindow);//GUI.DrawTexture(csGlobal.instance.rcListWindow, csGlobal.instance.txListWindow);
        csGlobal.MyDrawTexture(338, 27, txTitleLv);//GUI.DrawTexture(rcTitleLv, txTitleLv);

        //FirstSun
        if (isScrollBtnDown)
        {
            //if (scrollY <= (csGlobal.scrollMinY + 0.3))// || scrollY >= (csGlobal.scrollMaxY - 0.3)))
            //    rcScrollBar.y = csGlobal.convertScreenToGUI(Input.mousePosition).y / csGlobal.scaleH;
        }
        else
        {
            scrollY = (scrollStep * (nChoice + nFirstNum) + csGlobal.scrollMinY);
            rcScrollBar.y = scrollY;
        }

        csGlobal.MyDrawTexture(rcScrollBar.x, rcScrollBar.y - 3, csGlobal.instance.txScrollBar1);//csc change -3//GUI.DrawTexture(rcScrollBar, csGlobal.instance.txScrollBar1);
        if (scrollY <= (csGlobal.scrollMinY + 0.3))
            csGlobal.MyDrawTexture(849, 81, csGlobal.instance.txScrollUp3);//GUI.DrawTexture(csGlobal.instance.rcScrollUp, csGlobal.instance.txScrollUp3);
        else
            csGlobal.MyDrawTexture(849, 81, txScrollUp);//GUI.DrawTexture(csGlobal.instance.rcScrollUp, csGlobal.instance.txScrollUp1);
        if (scrollY >= (csGlobal.scrollMaxY - 0.3))
            csGlobal.MyDrawTexture(849, 439, csGlobal.instance.txScrollDown3);//GUI.DrawTexture(csGlobal.rcScrollDown, csGlobal.instance.txScrollDown3);
        else
            csGlobal.MyDrawTexture(849, 439, txScrollDown);//GUI.DrawTexture(csGlobal.rcScrollDown, csGlobal.instance.txScrollDown1);

        rcListFocus.y = (97 + nChoice * 74);
        csGlobal.MyDrawTexture(84, rcListFocus.y, txListFocus);//GUI.DrawTexture(rcListFocus, txListFocus);
        for (int i = 0; i < 5; i++)
        {

            int tempKwon, tempJang;
            string strLevel = pos[nFirstNum + i + 1];
            tempKwon = System.Convert.ToInt32(strLevel.Substring(0, 1)) - 1;
            tempJang = System.Convert.ToInt32(strLevel.Substring(2, 1)) - 1;

            if (hasExplain[nFirstNum + i + 1] == true)
            {
                rcBtnExplain.y = (109 + i * 74);
                csGlobal.MyDrawTexture(100, rcBtnExplain.y, txBtn);//GUI.DrawTexture(rcBtnExplain, txBtn);
                csGlobal.MyDrawTexture(100, rcBtnExplain.y, txBtnExplain);//GUI.DrawTexture(rcBtnExplain, txBtnExplain);
                //check
                if (csCommon.instance.m_byTheme[csGlobal.m_pyon, tempKwon, tempJang] == 1)
                {
                    //draw check
                    rcCheck.x = 103;
                    rcCheck.y = (123 + i * 74);
                    csGlobal.MyDrawTexture(rcCheck.x, rcCheck.y, txCheck);//GUI.DrawTexture(rcCheck, txCheck);
                }
            }
            if (hasProblem[nFirstNum + i + 1] == true)
            {
                rcBtnProblem.y = (109 + i * 74);
                csGlobal.MyDrawTexture(181, rcBtnProblem.y, txBtn);//GUI.DrawTexture(rcBtnProblem, txBtn);
                csGlobal.MyDrawTexture(181, rcBtnProblem.y, txBtnProblem);//GUI.DrawTexture(rcBtnProblem, txBtnProblem);
                //check
				if (csGlobal.m_pyon == 2 && tempKwon == 1) {
					if (tempJang == 4)
						tempJang = 3;
					else if (tempJang == 3)
						tempJang = 4;
				}

				if (csCommon.instance.m_byProblem[csGlobal.m_pyon].data[tempKwon, tempJang, 0] == 1)
                {
                    //draw check
                    rcCheck.x = 184 ;
                    rcCheck.y = (123 + i * 74);
                    csGlobal.MyDrawTexture(rcCheck.x, rcCheck.y, txCheck);//GUI.DrawTexture(rcCheck, txCheck);
                }
            }
        }

        //csc add - Main buttons with hover and click support
        // Initial button
        if (isInitialBtnClicked)
            csGlobal.MyDrawTexture(772, 486, txMainBtn); // Normal texture when clicked
        else if (isInitialBtnHovered)
            csGlobal.MyDrawTexture(772, 486, txMainBtnFocus); // Focus texture when hovered
        else
            csGlobal.MyDrawTexture(772, 486, txMainBtn); // Normal texture otherwise
        csGlobal.MyDrawTexture(772, 486, txBtnInitial);

        // Title button
        if (isTitleBtnClicked)
            csGlobal.MyDrawTexture(61, 486, txMainBtn); // Normal texture when clicked
        else if (isTitleBtnHovered)
            csGlobal.MyDrawTexture(61, 486, txMainBtnFocus); // Focus texture when hovered
        else
            csGlobal.MyDrawTexture(61, 486, txMainBtn); // Normal texture otherwise
        csGlobal.MyDrawTexture(61, 486, txBtnTitle);
        
        // Draw text on top layer (higher depth) so it's not hidden by other layers
        GUI.depth = 0; // Top layer
        Color originalTextColor = GUI.color;
        for (int i = 0; i < 5; i++)
        {
            rcB2Level.y = (109 + i * 74);
            // Change text color to gray when hovered
            if (hoveredListItemIndex == i)
            {
                GUI.color = new Color(0.5f, 0.5f, 0.5f, originalTextColor.a); // Gray color
            }
            else
            {
                GUI.color = originalTextColor;
            }
            csGlobal.MyDrawTexture(266, rcB2Level.y, txB2Level[nFirstNum + i]);
        }
        GUI.color = originalTextColor;
        GUI.depth = 2; // Restore original depth
    }
    void LoadResources()
    {
        txTitleLv = Resources.Load<Texture>("PNG/B-2(common)/B2_Title_lv" + (csGlobal.m_pyon + 1));
        rcTitleLv = new Rect(338, 27, txTitleLv.width * csGlobal.scaleW, txTitleLv.height* csGlobal.scaleH);
        txListFocus = Resources.Load<Texture>("PNG/B-2(common)/B2_btn_focus");
        rcListFocus = new Rect(84, 97, txListFocus.width * csGlobal.scaleW, txListFocus.height * csGlobal.scaleH);
        txBtnExplain = Resources.Load<Texture>("PNG/B-2(common)/B2_btn_explain_1");
        rcBtnExplain = new Rect(100 * csGlobal.scaleW, 0 * csGlobal.scaleH, txBtnExplain.width * csGlobal.scaleW, txBtnExplain.height * csGlobal.scaleH);
        txBtnProblem = Resources.Load<Texture>("PNG/B-2(common)/B2_btn_problem_1");
        rcBtnProblem = new Rect(181 * csGlobal.scaleW, 0 * csGlobal.scaleH, txBtnProblem.width * csGlobal.scaleW, txBtnProblem.height * csGlobal.scaleH);
        txBtn = Resources.Load<Texture>("PNG/B-2(common)/B2_btn");
        txCheck = Resources.Load<Texture>("PNG/COMN/COMN_check");
        rcCheck = new Rect(103 * csGlobal.scaleW, 123 * csGlobal.scaleH, txCheck.width * csGlobal.scaleW, txCheck.height * csGlobal.scaleH);
        //rect for scroll bar
        txScrollDown = csGlobal.instance.txScrollDown1;
        txScrollUp = csGlobal.instance.txScrollUp1;
        string path = "PNG/B-2";
        
        
        switch (csGlobal.m_pyon)
        {
            case 0:
                lvCount = 31;
                path = "PNG/B-2(inroom)/B2_lv1_";
                pos = csCommon.instance.statement1;
                hasExplain = csCommon.instance.shuiming1;
                hasProblem = csCommon.instance.wenti1;
                break;
            case 1:
                lvCount = 14;
                path = "PNG/B-2(beginner)/B2_lv2_";
                pos = csCommon.instance.statement2;
                hasExplain = csCommon.instance.shuiming2;
                hasProblem = csCommon.instance.wenti2;
                break;
            case 2:
                lvCount = 10;
                path = "PNG/B-2(middle)/B2_lv3_";
                pos = csCommon.instance.statement3;
                hasExplain = csCommon.instance.shuiming3;
                hasProblem = csCommon.instance.wenti3;
                break;
        }

        for (int i = 0; i < lvCount; i++)
            txB2Level[i] = Resources.Load<Texture>(path + pos[i + 1]);

        rcB2Level = new Rect(266 * csGlobal.scaleW, 0 * csGlobal.scaleH, txB2Level[0].width * csGlobal.scaleW, txB2Level[0].height * csGlobal.scaleH);

        scrollStep = (csGlobal.scrollMaxY - csGlobal.scrollMinY) / (lvCount - 1);
        if (nChoice + nFirstNum + 1 > lvCount)
        {
            nFirstNum = 0;
            nChoice = 0;
        }
        scrollY = (scrollStep * (nChoice + nFirstNum) + csGlobal.scrollMinY);
        rcScrollBar = new Rect(csGlobal.scrollX, scrollY, csGlobal.instance.txScrollBar1.width * csGlobal.scaleW, csGlobal.instance.txScrollBar1.height * csGlobal.scaleH);
        //csc add
        txMainBtn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn");
        txMainBtnFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_cursor");
        txBtnInitial = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Initialization");
        txBtnTitle = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Title");
    }
    public void InitializeGame()
    {
        nChoice = 0;
        nFirstNum = 0;
    }
    public void OnDestroyDialogFormat(int nResult)
    {
        csGlobal.SetStatus(csGlobal.B2_MainMenu);
        if (nResult == 0)
            OnFormat();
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
		csGlobal.SetStatus(csGlobal.B2_MainMenu);

		csGlobal.SetStatus(csGlobal.TR1_Yose2_Pass);
		csDialog.nDlgType = csGlobal.FORMAT;
		dlgBranch.GetComponent<csDialog>().SetDefaultChoice(0);
		csDialog.eventReceiver = gameObject;
		dlgBranch.SetActive(true);
	}

    void OnFormat()
    {
        csGlobal.ResetProblemHistoryForPyon(csGlobal.m_pyon);
        csGlobal.ResetThemeHistoryForPyon(csGlobal.m_pyon);
		// csGlobal.g_nTrophyState = csGlobal.TROPHY_TITLE;

		csGlobal.AutoSaveGameData();
		StartCoroutine("FormatAutoSaving");
    }
#if TEST_MODE
    void CheckExplainForPyon()
    {
		/*
        for (int j = 0; j < csCommon.JANG_MAX; j++)
        {
			for (int k = 0; k < csCommon.KWON_MAX; k++)
            {
                csCommon.instance.m_byTheme[csGlobal.m_pyon, k, j] = 1;
            }
        }*/

		string strLevel = pos[nFirstNum + nChoice + 1];
		int nTestKwon = System.Convert.ToInt32(strLevel.Substring(0, 1)) - 1;
		int nTestJang = System.Convert.ToInt32(strLevel.Substring(2, 1)) - 1;

		csCommon.instance.m_byTheme[csGlobal.m_pyon, nTestKwon, nTestJang] = 1;
		csGlobal.CheckTrophyInfo();

    }
	void CheckProblemForPyon()
	{
		/*
		for (int i = 0; i < 200; i++) {
			for (int j = 0; j < csCommon.JANG_MAX; j++) {
				for (int k = 0; k < csCommon.KWON_MAX; k++)
					csCommon.instance.m_byProblem [csGlobal.m_pyon].data [k, j, i] = 1;
			}
		}
		*/

		string strLevel = pos[nFirstNum + nChoice + 1];
		int nTestKwon = System.Convert.ToInt32(strLevel.Substring(0, 1)) - 1;
		int nTestJang = System.Convert.ToInt32(strLevel.Substring(2, 1)) - 1;

		if (csGlobal.m_pyon == 2 && nTestKwon == 1)
		{
			if (nTestJang == 4)
				nTestJang = 3;
			else if (nTestJang == 3)
				nTestJang = 4;
		}

		for (int i = 0; i < 200; i++) {
			csCommon.instance.m_byProblem [csGlobal.m_pyon].data [nTestKwon, nTestJang, i] = 1;
		}
		csGlobal.CheckTrophyInfo();
	}
#endif
    void ProcessGuide()
    {
		if (csSaveData.instance.getIsAutoSaving ())
			return;
		
        switch (csGlobal.nStatus)
        {
            case csGlobal.B2_MainMenu:
                //FirstSun
                //if (Input.GetMouseButtonDown(0))
                //    OnMouseDown(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
                //if (Input.GetMouseButtonUp(0))
                //    OnMouseUp(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
                //OnMouseMove(Input.mousePosition);
                //OnMouseWheel();
#if TEST_MODE
                if (Input.GetKeyDown(csKeyCode.KEY_TRIANGLE)) {
                    pressTime = Time.time;
                }
                if (Input.GetKey(csKeyCode.KEY_TRIANGLE)) {
                    if (Time.time - pressTime < 1)
                        return;
                    CheckExplainForPyon();
                    pressTime = Time.time;
                }
				if (Input.GetKeyDown(csKeyCode.KEY_SQUARE)) {
					pressTime = Time.time;
				}
				if (Input.GetKey(csKeyCode.KEY_SQUARE)) {
					if (Time.time - pressTime < 1)
						return;
					CheckProblemForPyon();
					pressTime = Time.time;
				}
#endif
                if (InputManager.Instance.IsTrigger(BTN.START))
                {   
                    csGlobal.SetStatus(csGlobal.B2_Format);
                    csGlobal.SoundEffect(csGlobal.SOUND_SET);
                    csDialog.nDlgType = csGlobal.FORMAT;
                    dlgBranch.GetComponent<csDialog>().SetDefaultChoice(1);
                    csDialog.eventReceiver = gameObject;
                    dlgBranch.SetActive(true);
                }
                if (InputManager.Instance.IsTrigger(BTN.B))
                {
                    //csGlobal.SetStatus(csGlobal.B1_TitleScene);
                    csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
                    csGlobal.GotoScene(gameObject, Title);
                    //gameObject.SetActive(false);
                    //Title.SetActive(true);
                }
                if (InputManager.Instance.IsTrigger(BTN.A))
                {
                    csGlobal.SoundEffect(csGlobal.SOUND_SET);
                    string strLevel = pos[nFirstNum + nChoice + 1];
                    kwon = System.Convert.ToInt32(strLevel.Substring(0, 1)) - 1;
                    jang = System.Convert.ToInt32(strLevel.Substring(2, 1)) - 1;
                    if (hasExplain[nFirstNum + nChoice + 1])
                    {
                        if (hasProblem[nFirstNum + nChoice + 1])
                        {
                            csGlobal.m_kwon = kwon;
                            csGlobal.m_jang = jang;
                            csGlobal.SetStatus(csGlobal.B2_SelectExProb);
                            csDialog.nDlgType = csGlobal.BRANCH;
                            csDialog.eventReceiver = this.gameObject;
                            dlgBranch.SetActive(true);
                        }
                        else
                        {
                            GotoExplain();
                        }
                    }
                    else if (hasProblem[nFirstNum + nChoice + 1])
                    {
                        GotoProblemList();
                    }
                }
                if (InputManager.Instance.IsTrigger(BTN.L))
                {
                    
                    pressTime = Time.time;
                    responseTime = Time.time;
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    if (nFirstNum - 5 >= 0)
                    {
                        nFirstNum -= 5;
                        nChoice = 0;
                    }
                    else if (nFirstNum - 5 < 0)
                    {
                        nFirstNum = 0;
                        nChoice = 0;
                        return;
                    }
                    else
                        return;

                    txScrollUp = csGlobal.instance.txScrollUp2;
                }
                if (Input.GetKeyUp(csKeyCode.KEY_L1))
                {
                    txScrollUp = csGlobal.instance.txScrollUp1;
                }
                if (InputManager.Instance.IsHold(BTN.L))
                {
                    if (Time.time - pressTime < csGlobal.downReadyInterval)
                        return;
                    if (Time.time - responseTime < csGlobal.responseInterval)
                        return;
                    responseTime = Time.time;
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    if (nFirstNum - 5 >= 0)
                    {
                        nFirstNum -= 5;
                        nChoice = 0;
                    }
                    else if (nFirstNum - 5 < 0)
                    {
                        nFirstNum = 0;
                        nChoice = 0;
                        return;
                    }
                }
                if (InputManager.Instance.IsTrigger(BTN.R))
                {
                    
                    pressTime = Time.time;
                    responseTime = Time.time;
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    if (nFirstNum + 5 < lvCount - 5)
                    {
                        nFirstNum += 5;
                        nChoice = 4;
                    }
                    else if (nFirstNum + 5 <= lvCount)
                    {
                        nFirstNum = lvCount - 5;
                        nChoice = 4;
                    }
                    else
                        return;
                    txScrollDown = csGlobal.instance.txScrollDown2;
                }
                if (Input.GetKeyUp(csKeyCode.KEY_R1))
                {
                    txScrollDown = csGlobal.instance.txScrollDown1;
                }
                if (InputManager.Instance.IsHold(BTN.R))
                {
                    if (Time.time - pressTime < csGlobal.downReadyInterval)
                        return;
                    if (Time.time - responseTime < csGlobal.responseInterval)
                        return;
                    responseTime = Time.time;
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    if (nFirstNum + 5 < lvCount - 5)
                    {
                        nFirstNum += 5;
                        nChoice = 4;
                    }
                    else if (nFirstNum + 5 <= lvCount)
                    {
                        nFirstNum = lvCount - 5;
                        nChoice = 4;
                    }
                }
                if (InputManager.Instance.IsTrigger(BTN.DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_DOWN)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_DOWN))
                {
                    
                    pressTime = Time.time;
                    responseTime = Time.time;
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    nChoice++;
                    if (nChoice == 5)
                    {
                        nChoice = 4;
                        if (nFirstNum + nChoice < lvCount - 1)
                            nFirstNum++;
                        else
                            return;
                    }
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
                    nChoice++;
                    if (nChoice == 5)
                    {
                        nChoice = 4;
                        if (nFirstNum + nChoice < lvCount - 1)
                            nFirstNum++;
                    }
                }
                if (InputManager.Instance.IsTrigger(BTN.UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_L_UP)
                    || InputManager.Instance.IsTrigger(BTN.PD_R_UP))
                {
                    
                    pressTime = Time.time;
                    responseTime = Time.time;
                    csGlobal.SoundEffect(csGlobal.SOUND_CURSOR);
                    nChoice--;
                    if (nChoice == -1)
                    {
                        nChoice = 0;
                        if (nFirstNum > 0)
                            nFirstNum--;
                        else
                            return;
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
                    nChoice--;
                    if (nChoice == -1)
                    {
                        nChoice = 0;
                        if (nFirstNum > 0)
                            nFirstNum--;
                        else
                            txScrollUp = csGlobal.instance.txScrollUp3;
                    }
                    
                }
                
                break;
            default:
                break;
        }
        
    }
}
