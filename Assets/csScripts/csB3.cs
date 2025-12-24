using UnityEngine;
using System.Collections;
using IgoGame;
public class csB3 : MonoBehaviour {
    public GameObject BgAudioSource;
    public AudioClip BgAudioClip;

    public GameObject m_objTitle;
	public GameObject guideObj;

	const int MANUAL_PAGE_COUNT = 14;//15
	Texture[] txManual = new Texture[MANUAL_PAGE_COUNT];
    int nManualPage;

    //csc
    Texture txBtnNext;
    Texture txBtnPrev;
    Texture txBtnTitle;
    Texture txBtn;
    Texture txBtnFocus;
    bool isNextBtnDown = false;
    bool isPrevBtnDown = false;
    bool isTitleBtnDown = false;
    // Use this for initialization
    void Start () {
        OnActive();
	}
    //FirstSun
    private void OnMouseUp(Vector2 pos)
    {
        if (isPrevBtnDown && csGlobal.isMouseInTexture(pos, 674, 500, txBtn))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.B3_Beginner:
                    {
                        csGlobal.SoundEffect(csGlobal.SOUND_CANCEL);
                        nManualPage--;
                        if (nManualPage <= 0)
                            nManualPage = 0;
                        break;
                    }
            }
        }
        else if (isNextBtnDown && csGlobal.isMouseInTexture(pos, 811, 500, txBtn))
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.B3_Beginner:
                    {
                        csGlobal.SoundEffect(csGlobal.SOUND_SET);
                        if (nManualPage == MANUAL_PAGE_COUNT)
                        {
                            return;
                        }

                        nManualPage++;
                        if (nManualPage == MANUAL_PAGE_COUNT)
                        {
                            nManualPage = MANUAL_PAGE_COUNT - 1;
                            csGlobal.SetTrophy(csGlobal.TROPHY_TITLE);
                            if (csGlobal.m_bFormat == true)
                            {
                                csGlobal.m_bFormat = false;

                                csGlobal.AutoSaveGameData();
                                StartCoroutine(B3Ex2Main());
                                //
                            }
                            else
                                GotoTitle();
                        }
                        break;
                    }
            }
        }
        else if (isTitleBtnDown && csGlobal.isMouseInTexture(pos, 17, 500, txBtn))
        {
            if (csGlobal.m_bFormat != true)
            {
                csGlobal.SoundEffect(csGlobal.SOUND_SET);
                switch (csGlobal.nStatus)
                {
                    case csGlobal.B3_Beginner:
                        GotoTitle();
                        break;
                }
            }
        }
        else 
        {
            switch (csGlobal.nStatus)
            {
                case csGlobal.B3_Beginner:
                    {
                        csGlobal.SoundEffect(csGlobal.SOUND_SET);
                        if (nManualPage == MANUAL_PAGE_COUNT)
                        {
                            return;
                        }

                        nManualPage++;
                        if (nManualPage == MANUAL_PAGE_COUNT)
                        {
                            nManualPage = MANUAL_PAGE_COUNT - 1;
                            csGlobal.SetTrophy(csGlobal.TROPHY_TITLE);
                            if (csGlobal.m_bFormat == true)
                            {
                                csGlobal.m_bFormat = false;

                                csGlobal.AutoSaveGameData();
                                StartCoroutine(B3Ex2Main());
                                //
                            }
                            else
                                GotoTitle();
                        }
                        break;
                    }
            }
        }

        isPrevBtnDown = false;
        isNextBtnDown = false;
        isTitleBtnDown = false;
    }
    //FirstSun
    private void OnMouseDown(Vector2 pos)
    {
        if (csGlobal.isMouseInTexture(pos, 674, 500, txBtn))
            isPrevBtnDown = true;
        else if (csGlobal.isMouseInTexture(pos, 811, 500, txBtn))
            isNextBtnDown = true;
        else if (csGlobal.isMouseInTexture(pos, 17, 500, txBtn))
            isTitleBtnDown = true;
    }

    // Update is called once per frame
    void Update () {
        // Play BGM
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
			csGlobal.colorIn.a = (Time.time - csGlobal.lastTime) / (csGlobal.inverval_SceneJump);
			return;
		}
		if (csGlobal.isWaitingIn == true)
		{
			csGlobal.colorOut.a = (Time.time - csGlobal.lastTime) / (csGlobal.inverval_SceneJump);
			return;
		}
		ProcessGuide();
	}

	void OnGUI()
	{
		GUI.depth = 1;
		if (csGlobal.isWaitingOut || csGlobal.isWaitingIn)
			GUI.color = csGlobal.colorOut;
		else
			GUI.color = Color.white;
        if (nManualPage < MANUAL_PAGE_COUNT && nManualPage >= 0)
        {
            //Debug.Log(csGlobal.scaleW+":"+ csGlobal.scaleH);
            //Rect rcDraw = new Rect();
            //rcDraw.x = 0 * csGlobal.scaleH + csGlobal.left;
            //rcDraw.y = 0 * csGlobal.scaleH + csGlobal.upper;
            //rcDraw.width = txManual[nManualPage].width * csGlobal.scaleH / 2.0f;//csc scale
            //rcDraw.height = txManual[nManualPage].height * csGlobal.scaleH / 2.0f;//csc scale
            //Debug.Log(rcDraw.ToString());

            csGlobal.MyDrawTexture(0, 0, txManual[nManualPage]);//csc change 0->4
        }

        //csc add
        //if (isPrevBtnDown)
        //    csGlobal.MyDrawTexture(674, 500, txBtnFocus);
        //else
        //    csGlobal.MyDrawTexture(674, 500, txBtn);
        //csGlobal.MyDrawTexture(674, 500, txBtnPrev);

        //if (isNextBtnDown)
        //    csGlobal.MyDrawTexture(811, 500, txBtnFocus);
        //else
        //    csGlobal.MyDrawTexture(811, 500, txBtn);
        //csGlobal.MyDrawTexture(811, 500, txBtnNext);

        //if (csGlobal.m_bFormat != true)
        //{
        //    if (isTitleBtnDown)
        //        csGlobal.MyDrawTexture(17, 500, txBtnFocus);
        //    else
        //        csGlobal.MyDrawTexture(17, 500, txBtn);
        //    csGlobal.MyDrawTexture(17, 500, txBtnTitle);
        //}
    }
 
    public void OnActive()
    {
        LoadResources();
        InitializeGame();
    }
	void LoadResources()
	{
		int i;
		for (i = 0; i < MANUAL_PAGE_COUNT; i++ )
		{
			txManual[i] = Resources.Load<Texture>("PNG/B-3/B3_beginner_" + (i + 1));
		}
        txBtn = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn");
        txBtnFocus = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_cursor");
        txBtnPrev = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Return");
        txBtnNext = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_move-on");
        txBtnTitle = Resources.Load<Texture>("PNG/COMN/Windows/COMN_btn_Title");

    }
	void InitializeGame()
	{
		nManualPage = 0;
	}
		
    public IEnumerator B3Ex2Main()
    {
		csGlobal.lastTime = Time.time;
		csGlobal.isWaitingOut = true;
		yield return new WaitForSeconds(csGlobal.inverval_SceneJump);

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
        //gameObject.SetActive(false);
		/////////

		csGlobal.SetStatus(csGlobal.B1_TitleScene);
		gameObject.SetActive(false);

		csGlobal.colorOut.a = 0;
		csGlobal.isWaitingOut = false;
		m_objTitle.SetActive(true);

		csGlobal.lastTime = Time.time;
		csGlobal.isWaitingIn = true;
		yield return new WaitForSeconds(csGlobal.inverval_SceneJump);
		csGlobal.isWaitingIn = false;
		csGlobal.colorOut.a = 1;
    }
    
    void GotoTitle()
    {
		csGlobal.GotoScene(gameObject, m_objTitle);
    }
    void ProcessGuide()
    {
		if (csSaveData.instance.getIsAutoSaving ())
			return;

        //FirstSun
        //if (Input.GetMouseButtonDown(0))
        //    OnMouseDown(new Vector2(Input.mousePosition.x, Input.mousePosition.y));
        //if (Input.GetMouseButtonUp(0))
        //    OnMouseUp(new Vector2(Input.mousePosition.x, Input.mousePosition.y));

        if (InputManager.Instance.IsTrigger(BTN.A))
        {
            switch (csGlobal.nStatus)
            {
			case csGlobal.B3_Beginner:
				{
					csGlobal.SoundEffect (csGlobal.SOUND_SET);
					if (nManualPage == MANUAL_PAGE_COUNT) {
						return;
					}
                        
					nManualPage++;
					if (nManualPage == MANUAL_PAGE_COUNT) {
						nManualPage = MANUAL_PAGE_COUNT - 1;
						csGlobal.SetTrophy(csGlobal.TROPHY_TITLE);
						if (csGlobal.m_bFormat == true) {
							csGlobal.m_bFormat = false;

							csGlobal.AutoSaveGameData ();
							StartCoroutine (B3Ex2Main ());
							//
						} else
							GotoTitle ();
					}
					break;
				}
            }
        }

        if (InputManager.Instance.IsTrigger(BTN.B))
        {
            switch (csGlobal.nStatus)
            {
			case csGlobal.B3_Beginner:
				{
					csGlobal.SoundEffect (csGlobal.SOUND_CANCEL);
					nManualPage--;
					if (nManualPage <= 0)
						nManualPage = 0;
					break;
				}
            }
        }

        if (InputManager.Instance.IsTrigger(BTN.START))
        {
			if (csGlobal.m_bFormat != true) {
				switch (csGlobal.nStatus)
				{
				case csGlobal.B3_Beginner:
					GotoTitle();
					break;
				}
			}
           
        }
    }
}
