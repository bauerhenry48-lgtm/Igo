using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public class GameInfo : MonoBehaviour
    {
        [Header("Game Objects")]
        public GameObject handicapObj;
        public GameObject gomiObj;

        [Header("Properties")]
        [HideInInspector]
        public BOOL m_bEnable;

        public void Enable(BOOL bEnable)
        {
            m_bEnable = bEnable;
            if(m_bEnable)
            {
                handicapObj.SetActive(true);
                gomiObj.SetActive(true);
            }
            else
            {
                handicapObj.SetActive(false);
                gomiObj.SetActive(false);
            }
        }
        public void GameInfo_Constructor()
        {
            m_bEnable = Constants.TRUE;

        }
        public void Draw()
        {
            if (!m_bEnable)
            {
                //m_plyt->GetPane("winSt").Draw();
                return;
            }
            //m_plyt->GetPane("Setting").Draw();
        }
        public void Init()
        {
            //char szTxt[256];
            string[] szHandi = { "互先", "定先" };

            PLAY_SETTING info = new PLAY_SETTING();
            GameEngineInterface.DoSS_GetPlayInfo(ref info);

            if (info.nHandicap < 2)
                handicapObj.GetComponent<UILabel>().text = szHandi[info.nHandicap];
            //strcpy(szTxt, szHandi[info.nHandicap]);
            else
                handicapObj.GetComponent<UILabel>().text = string.Format("{0}子", info.nHandicap);
            //sprintf(szTxt, "%d子", info.nHandicap);

            //m_plyt->GetTextPane("texTeaiSt").SetString(szTxt);

            string[] szGomi = { "なし", "半目" };
            if (info.nGomi == 0)
                gomiObj.GetComponent<UILabel>().text = szGomi[0];
            //strcpy(szTxt, szGomi[0]);
            else if (info.nGomi == 5)
                gomiObj.GetComponent<UILabel>().text = szGomi[1];
            //strcpy(szTxt, szGomi[1]);
            else if ((info.nGomi % 10) == 0)
                gomiObj.GetComponent<UILabel>().text = string.Format("{0}目", info.nGomi / 10);
            //sprintf(szTxt, "%d目", info.nGomi / 10);
            else
                gomiObj.GetComponent<UILabel>().text = string.Format("{0}目半", info.nGomi / 10);
            //sprintf(szTxt, "%d目半", info.nGomi / 10);

            //m_plyt->GetTextPane("texKomiSt").SetString(szTxt);
        }
    }
}