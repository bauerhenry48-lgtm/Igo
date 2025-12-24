using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public class CIgoYomiage : MonoBehaviour
    {
        public static CIgoYomiage ME;

        void Awake()
        {
            ME = this;
        }

        public List<int> m_SoundIDs = new List<int>();
        BOOL m_bEnable = true;

        public void YomiAgeSoundStop()
        {
            if (!m_bEnable)
                return;
            //SoundManager.ME.yomiageAS.Stop();
            SoundManager.ME.StopStrm();
        }
        void YomiAgeStart()
        {
            if (!m_bEnable)
                return;
            m_SoundIDs.Clear();
        }

        void YomiAgeEndRealPlay()
        {
            if (!m_bEnable)
                return;
            SoundManager.ME.PlayStrmAsync(m_SoundIDs, m_SoundIDs.Count);
        }

        public BOOL IsSoundPlay()
        {

            //if (m_pYomiSound->IsStrmPlay())
            //    return TRUE;
            //if (m_pYomiSound->IsStrmPlay())
            //    return TRUE;
            //return false;
            return SoundManager.ME.yomiageAS.isPlaying;
            
        }

        void YomiAgeStoneSound(BOOL bSync)
        {
            /*
                if (!m_bEnable)
                    return;

                YomiAgeStart();

                m_SoundIDs.push_back(IDR_WAVE_STONE_SOUND);//-PlaySound(MAKEINTRESOURCE(IDR_WAVE_STONE_SOUND),m_hmod,SND_RESOURCE);

            //	YomiAgeEndRealPlay();	

                // m_YomiSound.Load(m_szSndFileName);
            //	if (bSync)
            //		m_pYomiSound->PlayStrmSync(&m_SoundIDs[0], m_SoundIDs.size());
            //	else
                    m_pYomiSound->PlayStrmAsync(&m_SoundIDs[0], m_SoundIDs.size());
            */
        }

        public void YomiAgeGibo(int nColor, int nX, int nY)
        {

            if (!m_bEnable)
                return;

            YomiAgeStart();

            // Turn	
            switch (nColor)
            {
                case 2: m_SoundIDs.Add(SoundManager.SE_YOMIAGE_BLACK); break;  // Black
                case 1: m_SoundIDs.Add(SoundManager.SE_YOMIAGE_WHITE); break;  // White 
            }

            // Pos
            int nPosID = nY * 19 + nX + SoundManager.SE_YOMIAGE_START;
            //ASSERT(nPosID <= SE_YOMIAGE_END);
            m_SoundIDs.Add(nPosID);

            YomiAgeEndRealPlay();
        }
    }
}