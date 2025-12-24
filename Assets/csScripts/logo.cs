using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class logo : MonoBehaviour {

	const float FADEIN_STEP = 0.015f;
	const float FADEOUT_STEP = 0.03f;

	bool isFadeInFlag = true; // true : Fade In, false : Fade Out
	float fScreenAlpha = 0.0f;

	string[] strTextureName = { "PNG/A-1,A-2,A-3/A2_ssjlogo", "PNG/A-1,A-2,A-3/A3_unitylogo", "PNG/COMN/COMN_background" };
	Texture[] txLogo;
	Texture2D m_textureGuideBar;
	Texture2D m_textureGuideLoading;
	Texture2D m_textureGuideBStone;
	Texture2D m_textureGuideWStone;
	Rect rcDraw;

	const int LOGO_SSJ = 0;
	const int LOGO_UNITY = 1;
	const int LOGO_LOADSCENE = 2;
	const int LOGO_COUNT = 3;
	int nLogoID = 0;

	float TIMER_INTERVAL_LOAD = 0.2f;
	float timerlastTime_Load;
	int   m_nTimer_Load;

	int  m_nLoadAnimCount;

    float s_width, s_height;
    float s_scale;
    float s_left, s_upper;

	bool isSleeping = false;

    void Start () {
        // Initialize Trophy, Save Module
        //csTrophy.instance.Initialize ();
		csSaveData.instance.Initialize ();

        txLogo = new Texture[LOGO_COUNT];
		for (int i = 0; i < LOGO_COUNT; i++)
        {
			txLogo[i] = Resources.Load(strTextureName[i]) as Texture;
        }

		m_textureGuideBar = Resources.Load<Texture2D>("PNG/guide/guide_25_p");
		m_textureGuideLoading = Resources.Load<Texture2D>("PNG/guide/guide_load");
		m_textureGuideBStone = Resources.Load<Texture2D>("PNG/guide/guide_saveload_b");
		m_textureGuideWStone = Resources.Load<Texture2D>("PNG/guide/guide_saveload_w");

		isSleeping = false;
        nLogoID = LOGO_LOADSCENE;//LOGO_LOADSCENE;// LOGO_SSJ;//csc change
        SetTimer_Load();//csc add
        StartCoroutine("DisplayLoadingScreen");//csc add
    }
	
	// Update is called once per frame
	void Update () {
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


		if (nLogoID < LOGO_LOADSCENE) {
			if (isFadeInFlag) {
				fScreenAlpha += FADEIN_STEP;
				fScreenAlpha = Mathf.Clamp01 (fScreenAlpha);
				if (fScreenAlpha == 1.0f) {
					if (!isSleeping) {
						isSleeping = true;
						SleepForSeconds (0.8f);

					}
				}
			} else {
				fScreenAlpha -= FADEOUT_STEP;
				fScreenAlpha = Mathf.Clamp01 (fScreenAlpha);
				if (fScreenAlpha == 0.0f) {
					isFadeInFlag = true;
					nLogoID++;
					isSleeping = false;

					if (nLogoID == LOGO_LOADSCENE) {
						SetTimer_Load ();
						StartCoroutine( "DisplayLoadingScreen" );
					}
				}
			}
		} else if (nLogoID == LOGO_LOADSCENE){
			fScreenAlpha = 1.0f;

			if (Time.time - timerlastTime_Load > TIMER_INTERVAL_LOAD)
			{
				timerlastTime_Load = Time.time;
				OnTimer_Load ();
			}
			/*
			if (!isFadeInFlag) {
				isSleeping = false;
				isFadeInFlag = true;
				SceneManager.LoadSceneAsync ("COMN");
			}
			*/
		}

    }

	void OnGUI(){
		GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, fScreenAlpha);
		GUI.depth = -100;

		MyDrawTexture(txLogo[nLogoID]);

		if (nLogoID == LOGO_LOADSCENE) {
			DrawGuideLoading ();
		}
	}

	void DrawGuideLoading()
	{
        MyDrawTexture2D(0, 493, m_textureGuideBar, true);//for window
        MyDrawTexture2D(424, 517, m_textureGuideLoading, true);//csc 517->515
        int nYpos = 515;//csc add
        if (m_nTimer_Load % 6 == 0) {
			MyDrawTexture2D(383, nYpos, m_textureGuideWStone, true);
			MyDrawTexture2D(550, nYpos, m_textureGuideWStone, true);

			MyDrawTexture2D(356, nYpos, m_textureGuideWStone, true);
			MyDrawTexture2D(577, nYpos, m_textureGuideWStone, true);

			MyDrawTexture2D(329, nYpos, m_textureGuideWStone, true);
			MyDrawTexture2D(604, nYpos, m_textureGuideWStone, true);
		}
		else if (m_nTimer_Load % 6 == 1) {
			MyDrawTexture2D(383, nYpos, m_textureGuideBStone, true);
			MyDrawTexture2D(550, nYpos, m_textureGuideBStone, true);

			MyDrawTexture2D(356, nYpos, m_textureGuideWStone, true);
			MyDrawTexture2D(577, nYpos, m_textureGuideWStone, true);

			MyDrawTexture2D(329, nYpos, m_textureGuideWStone, true);
			MyDrawTexture2D(604, nYpos, m_textureGuideWStone, true);
		}
		else if (m_nTimer_Load % 6 == 2) {
			MyDrawTexture2D(383, nYpos, m_textureGuideBStone, true);
			MyDrawTexture2D(550, nYpos, m_textureGuideBStone, true);

			MyDrawTexture2D(356, nYpos, m_textureGuideBStone, true);
			MyDrawTexture2D(577, nYpos, m_textureGuideBStone, true);

			MyDrawTexture2D(329, nYpos, m_textureGuideWStone, true);
			MyDrawTexture2D(604, nYpos, m_textureGuideWStone, true);
		}
		else if (m_nTimer_Load % 6 == 3) {
			MyDrawTexture2D(383, nYpos, m_textureGuideBStone, true);
			MyDrawTexture2D(550, nYpos, m_textureGuideBStone, true);

			MyDrawTexture2D(356, nYpos, m_textureGuideBStone, true);
			MyDrawTexture2D(577, nYpos, m_textureGuideBStone, true);

			MyDrawTexture2D(329, nYpos, m_textureGuideBStone, true);
			MyDrawTexture2D(604, nYpos, m_textureGuideBStone, true);
		}
		else if (m_nTimer_Load % 6 == 4) {
			MyDrawTexture2D(383, nYpos, m_textureGuideWStone, true);
			MyDrawTexture2D(550, nYpos, m_textureGuideWStone, true);

			MyDrawTexture2D(356, nYpos, m_textureGuideBStone, true);
			MyDrawTexture2D(577, nYpos, m_textureGuideBStone, true);

			MyDrawTexture2D(329, nYpos, m_textureGuideBStone, true);
			MyDrawTexture2D(604, nYpos, m_textureGuideBStone, true);
		}
		else {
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
		rcDraw.x = x * s_scale + s_left;
		rcDraw.y = y * s_scale+ s_upper;
		rcDraw.width = tx.width * s_scale / 2;//csc scale
		rcDraw.height = tx.height * s_scale / 2;//csc scale

		GUI.color = Color.white;
		GUI.DrawTexture(rcDraw, tx);
	}

    void MyDrawTexture(Texture tx)
    {
		Rect rect = new Rect(s_left, s_upper, tx.width * s_scale / 2, tx.height * s_scale / 2);//csc scale
        GUI.DrawTexture(rect, tx);
    }

	public void SetTimer_Load()
	{
		m_nTimer_Load = 0;
		m_nLoadAnimCount = 0;
		timerlastTime_Load = Time.time;
	}

	void KillTimer_Load()
	{
		m_nTimer_Load = -1;
		m_nLoadAnimCount = 0;
		timerlastTime_Load = Time.time;
	}

	void OnTimer_Load()
	{
		if (m_nTimer_Load >= 0) {
			m_nTimer_Load = (m_nTimer_Load + 1) % 6;
			if (m_nTimer_Load == 0) {
				m_nLoadAnimCount++;
			} 
            //csc remove
			//if (m_nLoadAnimCount >= 2) {
			//	m_nTimer_Load = 0;
			//}
		}
	}

	void SleepForSeconds(float fTime)
	{   
		StartCoroutine( "MySleep", fTime );
	}

	IEnumerator MySleep(float fTime) {
		yield return new WaitForSeconds(fTime);
		isFadeInFlag = false;
	}

	IEnumerator DisplayLoadingScreen(){
		yield return new WaitForSeconds(0.3f);

		AsyncOperation async = SceneManager.LoadSceneAsync ("COMN");
		while (!async.isDone) {
            yield return null;
            //yield return new WaitForSeconds(0.3f);
        }
        //m_nTimer_Load = 0;//csc add
    }
}
