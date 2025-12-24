using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public class GameMsg : MonoBehaviour
    {

        [Header("Game Objects")]
        public GameObject texMs;

        public GameObject texMnumber;
        public GameObject texM_B_1;
        public GameObject texM_B_2;
        public GameObject texM_A_3;
        public GameObject texM_B_3;
        public GameObject texM_C_3;
        public GameObject texMn_Ms;

        [Header("Properties")]
        [HideInInspector]
        public BOOL m_bEnable;
        private DWORD m_dwTic;
        private float m_BaseTime;
        private BOOL m_bAnimation;
        private BOOL m_bLandString;
        private string m_szMsg;


        public void GameMsg_Constructor()
        {
            m_bEnable = Constants.TRUE;
            m_dwTic = 0;
            m_szMsg = "";
            m_bLandString = Constants.FALSE;
        }
        public void Enable(BOOL bEnable)
        {
            m_bEnable = bEnable;
            if(m_bEnable)
            {

            }
            else
            {

            }
        }
        public void Draw()
        {
            if (m_bLandString)
            {
                //m_plyt->GetPane("winMs").Draw();
                texMnumber.SetActive(true);
                texMs.SetActive(false);
            }
            else
            {
                StopCoroutine("SetAnimText");
                if (m_bAnimation)
                {
                    StartCoroutine("SetAnimText");
                }
                //m_plyt->GetPane("winMs").Draw();
                texMnumber.SetActive(false);
                texMs.SetActive(true);
            }
        }
        public void Init()
        {
            m_bAnimation = Constants.FALSE;
            texMs.GetComponent<UILabel>().text = "";
            m_szMsg = "";
            Draw();
        }

        public void SetMsgString(string szMsg, BOOL bAnimation)
        {
            m_dwTic = 0;
            m_BaseTime = 0;
            m_bLandString = Constants.FALSE;
//# ifdef _AUTO_GAME_MODE_
//# ifndef FINAL_DEMO
            if (Common.g_bAutoGameTest)
            {
                
                m_szMsg = string.Format("対局{0}  B{1}:W{2}\n", Common.g_nAutoSave, Common.g_nBWin, Common.g_nWWin);
                m_szMsg = m_szMsg +"" + szMsg;
                //m_plyt->GetTextPane("texMs").SetString(m_szMsg);
                m_bAnimation = bAnimation;
                texMs.GetComponent<UILabel>().text = m_szMsg;
                Draw();
                return;
            }
//#endif
//#endif
            m_bAnimation = bAnimation;
            m_szMsg = szMsg;
            texMs.GetComponent<UILabel>().text = szMsg;
            Draw();
        }
        public void SetLandMsgString(string szBlack, string szWhite, string szKomi1, string szKomi2, string szKomi3, string szResult)
        {
            m_dwTic = 0;
            m_BaseTime = 0;
            m_bAnimation = Constants.FALSE;
            m_bLandString = Constants.TRUE;

            texM_B_1.GetComponent<UILabel>().text = szBlack;
            texM_B_2.GetComponent<UILabel>().text = szWhite;
            texM_A_3.GetComponent<UILabel>().text = szKomi1;
            texM_B_3.GetComponent<UILabel>().text = szKomi2;
            texM_C_3.GetComponent<UILabel>().text = szKomi3;
            texMn_Ms.GetComponent<UILabel>().text = szResult;
            Draw();
        }
        IEnumerator SetAnimText()
        {
            while (true)
            {
                yield return new WaitForSeconds(0.1f);

                float fTime = Time.time;//현재시간을 미리초로 얻는다.
                if (m_BaseTime == 0)
                {
                    m_BaseTime = fTime;
                    continue;
                }
                else
                {
                    if (fTime - m_BaseTime < 0.9f)
                        continue;
                    m_BaseTime = fTime;
                    m_dwTic++;
                }

                int nCount = (int)m_dwTic % 4;

                string szMsg = m_szMsg;
                for (int i = 0; i < nCount; i++)
                {
                    szMsg = szMsg + "・";
                }
                texMs.GetComponent<UILabel>().text = szMsg;
            }
        }
    }
}