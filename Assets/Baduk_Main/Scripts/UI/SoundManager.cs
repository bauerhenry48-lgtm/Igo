using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IgoGame
{
    public enum SND_EFFECT
    {
        SE_CANCEL = 0,
        SE_CURSOR,
        SE_SET,
        SE_MENUOPEN,
        SE_STONE,
        SE_NO,

        BGM_OPEN,
        BGM_SET,
        BGM_GAME1,
        BGM_GAME2,
        BGM_GAME3,
        BGM_GAME4,
        BGM_GAME5,
        BGM_GAME6,
        BGM_REPLAY,
        BGM_GAME_START,
        BGM_WIN,
        BGM_LOSE,
        BGM_MEDALGET,

        SND_RES_MAX,
    };
    public enum SOUND_STATE  // for Stream playing.
    {
        SND_STOPED = 0,
        SND_PLAYING,
    };
    public enum SND_TYPE
    {
        SND_TYPE_NONE = 0, SND_TYPE_VAG, SND_TYPE_AT9,
    };
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager ME;

        void Awake()
        {
            ME = this;
        }

        public static int SE_YOMIAGE_BLACK = (int)SND_EFFECT.SND_RES_MAX;
        public static int SE_YOMIAGE_WHITE = (int)SND_EFFECT.SND_RES_MAX + 1;

        public static int SE_YOMIAGE_START = (int)SND_EFFECT.SND_RES_MAX + 2;
        public static int SE_YOMIAGE_END = (int)SND_EFFECT.SND_RES_MAX + 363;

        public static int IDR_WAVE_STONE_SOUND = (int)SND_EFFECT.SE_STONE;	// koma sound
        public static int SE_GAME_CURSOR = (int)SND_EFFECT.SE_CURSOR;

        public static int MAX_VAG_PLAYER = 4;
        public static int MAX_SOUND_COUNT = 400;

        


        List<int> m_StreamIDs = new List<int>();
        SOUND_STATE m_nListPlayState;

        public AudioSource BgmAS;
        public AudioSource SoundEffectAS;
        public AudioSource StoneEffectAS;
        public AudioSource yomiageAS;
        public AudioClip[] yomiageAC;

        bool g_bEnableBGM = true;
        SND_EFFECT g_nCurBGM = SND_EFFECT.BGM_MEDALGET;//it means none
        private void Start()
        {
            Load();
        }
        //typedef std::queue<int>	SOUND_QUEUE;
        void Load()
        {
         //   static SND_RES_INFO resInfo[] = {
         //       { "app0:data/SOUND/EFFECT/SE_IGO_Cancel.vag", SND_TYPE_VAG },//SE_CANCEL,
        	//	{ "app0:data/SOUND/EFFECT/SE_IGO_Cursor.vag", SND_TYPE_VAG },//SE_CURSOR,
        	//	{ "app0:data/SOUND/EFFECT/SE_IGO_Set.vag", SND_TYPE_VAG },//SE_SET,
        	//	{ "app0:data/SOUND/EFFECT/SE_IGO_Menuopen.vag", SND_TYPE_VAG },//SE_MENUOPEN,
        	//	{ "app0:data/SOUND/EFFECT/SE_IGO_Stone.vag", SND_TYPE_VAG },//SE_STONE,
        	//	{ "app0:data/SOUND/EFFECT/SE_IGO_No.vag", SND_TYPE_VAG },//SE_NO,

        	//	{ "app0:data/SOUND/BGM/BGM_Opening.at9", SND_TYPE_AT9},//BGM_OPEN = 0,
        	//	{ "app0:data/SOUND/BGM/BGM_Select.at9", SND_TYPE_AT9},//BGM_SET,
        	//	{ "app0:data/SOUND/BGM/BGM_Game01.at9", SND_TYPE_AT9},		 //BGM_GAME1,
        	//	{ "app0:data/SOUND/BGM/BGM_Game02.at9", SND_TYPE_AT9},	 //BGM_GAME2,
        	//	{ "app0:data/SOUND/BGM/BGM_Game03.at9", SND_TYPE_AT9},//BGM_GAME3,
        	//	{ "app0:data/SOUND/BGM/BGM_Game04.at9", SND_TYPE_AT9},	 //BGM_GAME4,
        	//	{ "app0:data/SOUND/BGM/BGM_Game05.at9", SND_TYPE_AT9},	 //BGM_GAME5,
        	//	{ "app0:data/SOUND/BGM/BGM_Game06.at9", SND_TYPE_AT9},//BGM_GAME6,
        	//	{ "app0:data/SOUND/BGM/BGM_Replay.at9", SND_TYPE_AT9},	 //BGM_REPLAY,
        	//	{ "app0:data/SOUND/BGM/BGM_GameStart.at9", SND_TYPE_AT9},	 //BGM_GAME_START,
        	//	{ "app0:data/SOUND/BGM/BGM_Win.at9", SND_TYPE_AT9},	 //BGM_WIN,
        	//	{ "app0:data/SOUND/BGM/BGM_Lose.at9", SND_TYPE_AT9},	 //BGM_LOSE,
        	//	{ "app0:data/SOUND/BGM/BGM_MedalGet.at9", SND_TYPE_AT9},	 //BGM_MEDALGET,
        	//};

         //   int i = 0;
         //   for (i = 0; i < sizeof(resInfo) / sizeof(SND_RES_INFO); i++)
         //   {
         //       LoadResource(&resInfo[i], i);
         //   }


         //   SND_RES_INFO resStoneColor;

         //   sprintf(resStoneColor.pszFilePath, "app0:data/SOUND/YOMIAGE4/kuro.vag");
         //   resStoneColor.type = SND_TYPE_VAG;
         //   LoadResource(&resStoneColor, SE_YOMIAGE_BLACK);

         //   sprintf(resStoneColor.pszFilePath, "app0:data/SOUND/YOMIAGE4/shiro.vag");
         //   resStoneColor.type = SND_TYPE_VAG;
         //   LoadResource(&resStoneColor, SE_YOMIAGE_WHITE);


         //   SND_RES_INFO resYomiInfo;
         //   int nYomiageID = SE_YOMIAGE_START;
         //   for (int nY = 0; nY < 19; nY++)
         //   {
         //       for (int nX = 0; nX < 19; nX++)
         //       {
         //           sprintf(resYomiInfo.pszFilePath, "app0:data/SOUND/YOMIAGE%d/%02d_%02d.vag", (nX / 5 + 1), nX + 1, nY + 1);
         //           resYomiInfo.type = SND_TYPE_VAG;
         //           LoadResource(&resYomiInfo, nYomiageID);

         //           nYomiageID++;
         //       }
         //   }

            m_nListPlayState = SOUND_STATE.SND_STOPED;
         //   m_mutex.Init("TimerListener Mutex");
        }

        //    void SoundManager::Unload()
        //    {
        //        m_mutex.Dest();
        //    }

        void OnYomiageCallBack(int nId)//OnSePlayCallBack
        {
            //if (nId != MAX_VAG_PLAYER - 1)
            //    return;

            //CMutex __mutex(m_mutex);

            //while (true)
            //{
                if (m_StreamIDs.Count == 0)
                {
                    m_nListPlayState = SOUND_STATE.SND_STOPED;
                    return;
                }
                else
                {
                    int nListSndIndex = m_StreamIDs[0];
                    m_StreamIDs.RemoveAt(0);

                    StartCoroutine(PlayYomiageEM(nListSndIndex, MAX_VAG_PLAYER - 1));

                    //if (PlayEM(nListSndIndex, MAX_VAG_PLAYER - 1))
                    //    break;
                    //else
                    //{
                    //    m_nListPlayState = SOUND_STATE.SND_STOPED;
                    //}
                }
            //}
        }

        public void PlayStrmAsync(List<int> pList, int count)
        {
            //if (pList == NULL)
            //    return;

            /* disabled by hrh 2009-0902
            while (!m_StreamIDs.empty())
            {
                m_StreamIDs.pop();
            }
            */

            //CMutex __mutex(m_mutex);

            for (int i = 0; i < count; i++)
            {
                m_StreamIDs.Add(pList[i]);
            }

            if (m_nListPlayState == SOUND_STATE.SND_STOPED)
            {
                //while (true)
                //{
                    if (m_StreamIDs.Count == 0)
                    {
                        m_nListPlayState = SOUND_STATE.SND_STOPED;
                        return;
                    }
                    m_nListPlayState = SOUND_STATE.SND_PLAYING;

                    int nListSndIndex = m_StreamIDs[0];//front
                    m_StreamIDs.RemoveAt(0);//pop

                    //if (PlayEM(nListSndIndex,  MAX_VAG_PLAYER - 1))
                    //    break;
                    StartCoroutine(PlayYomiageEM(nListSndIndex, MAX_VAG_PLAYER - 1));
                //}
            }

            return;
        }

        IEnumerator PlayYomiageEM(int nListSndIndex, int nCh)
        {
            yomiageAS.clip = yomiageAC[nListSndIndex];
            yomiageAS.Play();
            yield return new WaitUntil(() => yomiageAS.isPlaying == false);
            OnYomiageCallBack(0);
            yield break;
        }
        public void StopStrm()
        {
            //CMutex __mutex(m_mutex);

            //StopEM(-1, MAX_VAG_PLAYER - 1);

            //while (!m_StreamIDs.empty())
            //{
            //    m_StreamIDs.pop();
            //}
            StopCoroutine("PlayYomiageEM");
            SoundManager.ME.yomiageAS.Stop();

            m_StreamIDs.Clear();
            m_nListPlayState = SOUND_STATE.SND_STOPED;

        }

        public void PlayBGM(SND_EFFECT id, bool bLoop = true)
        {
            if (!g_bEnableBGM)
                return;
            if (id == g_nCurBGM)
                return;
            BgmAS.loop = bLoop;
            BgmAS.clip = yomiageAC[(int)id];
            BgmAS.Play();
            g_nCurBGM = id;
        }
        
        public void SetEnableBGM(bool flag)
        {
            g_bEnableBGM = flag;
            if (!g_bEnableBGM)
            {
                BgmAS.Stop();
                return;
            }
        }
        public void StopBGM()
        {
            BgmAS.Stop();
            g_nCurBGM = SND_EFFECT.BGM_MEDALGET;//it means NONE
        }
        public void PlayWinLoseBGM(SND_EFFECT id)
        {
            PlayBGM(id, false);
        }

        public void PlayEM(SND_EFFECT id , int ch = 0)
        {
            if (Globals.g_OptionInfo.IsSoundEffect() == 1)
                return;
            if (ch == 0)
            {
                SoundEffectAS.clip = yomiageAC[(int)id];
                SoundEffectAS.Play();
            }else if(ch == 1)
            {
                StoneEffectAS.clip = yomiageAC[(int)id];
                StoneEffectAS.Play();
            }
        }
        public void StopEM(int ch = 0)
        {
            if(ch == 0 )
                SoundEffectAS.Stop();
            else if(ch == 1)
                StoneEffectAS.Stop();
        }
    }
}