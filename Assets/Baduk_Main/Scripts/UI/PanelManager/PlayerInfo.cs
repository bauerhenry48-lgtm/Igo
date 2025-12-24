using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public class PlayerInfo : MonoBehaviour
    {
        [Header("Game Objects")]
        public GameObject nameObj;
        public GameObject timeObj;
        public GameObject stoneObj;

        [Header("Properties")]
        public Texture[] nameTextures;
        [HideInInspector]
        public BOOL m_bEnable;
        private BYTE m_byColor;
        private int m_nBlackPlayer; // 0:player1, 1:player2
        private int m_nTime;

        
        public void PlayerInfo_Constructor()
        {
            m_bEnable = Constants.TRUE;
            m_byColor = (BYTE)Common.SS_BLACK;
            m_nTime = 0;
            m_nBlackPlayer = -1;
            Init();
        }
        public void Init()
        {
            m_nBlackPlayer = -1;
            SetDeadStone(0);
            SetTime(0);
        }
        public void Enable(BOOL bEnable)
        {
            m_bEnable = bEnable;
            if (m_bEnable)
            {
                nameObj.SetActive(true);
                timeObj.SetActive(true);
                stoneObj.SetActive(true);
            }
            else
            {
                nameObj.SetActive(false);
                timeObj.SetActive(false);
                stoneObj.SetActive(false);
            }
        }
        public void SetBlackPlayer(int nBlackPlayerNum)
        {
            m_nBlackPlayer = nBlackPlayerNum;
        }
        public void SetColor(BYTE byColor)
        {
            m_byColor = byColor;
        }
        public void Draw()
        {
            //if (!m_bEnable)
            //{
            //    //m_plyt->GetPane("winP1").Draw();
            //    //m_plyt->GetPane("winP2").Draw();
            //    return;
            //}
            //if (m_byColor == Common.SS_BLACK)
            //{
            //    //m_plyt->GetPane("winP1").Draw();
            //    if (m_nBlackPlayer != -1) // is not nigiri
            //    {
            //        //m_plyt->GetPane("TexPlayerP1s").Draw();
            //        //m_plyt->GetPane("TexPlayerP1").Draw();
            //        //m_plyt->GetPane("texTimeP1").Draw();
            //        //m_plyt->GetPane("texAgeP1").Draw();
            //        //m_plyt->GetPane("cursorP1").Draw();
            //    }

            //}
            //if (m_byColor == Common.SS_WHITE)
            //{
            //    //m_plyt->GetPane("winP2").Draw();
            //    if (m_nBlackPlayer != -1) // is not nigiri
            //    {
            //        //m_plyt->GetPane("TexPlayerP2s").Draw();
            //        //m_plyt->GetPane("TexPlayerP2").Draw();
            //        //m_plyt->GetPane("texTimeP2").Draw();
            //        //m_plyt->GetPane("texAgeP2").Draw();
            //        //m_plyt->GetPane("cursorP2").Draw();
            //    }
            //}
        }
        
        
        public void UpdateName()
        {
            //char szTxt[256];
            PLAY_SETTING setInfo = new PLAY_SETTING();
            GameEngineInterface.DoSS_GetPlayInfo(ref setInfo);

            m_nTime = 0;

            //string[] cszComLevel =
            //{
            //    "銀星 入門",
            //    "銀星 ９級",
            //    "銀星 ８級",
            //    "銀星 ７級",
            //    "銀星 ６級",
            //    "銀星 ５級",
            //    "銀星 ４級",
            //    "銀星 ３級",
            //    "銀星 ２級",
            //    "銀星 １級",
            //    "銀星 初段",
            //    "銀星 二段",
            //};

            //string[] cszPairComLevel =
            //{
            //    "相棒 入門",
            //    "相棒 ９級",
            //    "相棒 ８級",
            //    "相棒 ７級",
            //    "相棒 ６級",
            //    "相棒 ５級",
            //    "相棒 ４級",
            //    "相棒 ３級",
            //    "相棒 ２級",
            //    "相棒 １級",
            //    "相棒 初段",
            //    "相棒 二段",
            //};

            if (m_byColor == Common.SS_BLACK)
            {
                if (Globals.IsCpuGame())
                {
//# ifdef _AUTO_GAME_MODE_
                    if (Common.g_bAutoGameTest)
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[Common.g_nBTestLevel];
                        //m_plyt->GetTextPane("TexPlayerP1").SetString(cszComLevel[g_nBTestLevel]);
                        //m_plyt->GetTextPane("TexPlayerP1s").SetString(cszComLevel[g_nBTestLevel]);
                    }
//#else

                    if (setInfo.nBlackPlayer == MBridge.SS_MAN)
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[12];// string "player"
                        //m_plyt->GetTextPane("TexPlayerP1").SetString(Globals.g_ReplayGameDoc.GetUserName());
                        //m_plyt->GetTextPane("TexPlayerP1s").SetString(Globals.g_ReplayGameDoc.GetUserName());
                    }
                    else
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[Globals.g_playRule.GetCpuLevel()];
                        //m_plyt->GetTextPane("TexPlayerP1").SetString(cszComLevel[Globals.g_playRule.GetCpuLevel()]);
                        //m_plyt->GetTextPane("TexPlayerP1s").SetString(cszComLevel[Globals.g_playRule.GetCpuLevel()]);
                    }
                }
                else
                {
                    if (m_nBlackPlayer == 0) // BlackPlayer is Player1.
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[13];// string "player1"
                        //m_plyt->GetTextPane("TexPlayerP1").SetString("プレイヤー1");
                        //m_plyt->GetTextPane("TexPlayerP1s").SetString("プレイヤー1");
                    }
                    else
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[14];// string "player2"
                        //m_plyt->GetTextPane("TexPlayerP1").SetString("プレイヤー２");
                        //m_plyt->GetTextPane("TexPlayerP1s").SetString("プレイヤー２");
                    }
                }

                SetDeadStone(0);//m_plyt->GetTextPane("texAgeP1").SetString("0");
                SetTime(0);
            }
            else if (m_byColor == Common.SS_WHITE)
            {
                if (Globals.IsCpuGame())
                {
//# ifdef _AUTO_GAME_MODE_
                    if (Common.g_bAutoGameTest)
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[Common.g_nWTestLevel];
                        //m_plyt->GetTextPane("TexPlayerP1").SetString(cszComLevel[g_nBTestLevel]);
                        //m_plyt->GetTextPane("TexPlayerP1s").SetString(cszComLevel[g_nBTestLevel]);
                    }
//#else

                    if (setInfo.nWhitePlayer == MBridge.SS_MAN)
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[12];// string "player"
                        //m_plyt->GetTextPane("TexPlayerP2").SetString(Globals.g_ReplayGameDoc.GetUserName());
                        //m_plyt->GetTextPane("TexPlayerP2s").SetString(Globals.g_ReplayGameDoc.GetUserName());
                    }
                    else
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[Globals.g_playRule.GetCpuLevel()];
                        //m_plyt->GetTextPane("TexPlayerP2").SetString(cszComLevel[Globals.g_playRule.GetCpuLevel()]);
                        //m_plyt->GetTextPane("TexPlayerP2s").SetString(cszComLevel[Globals.g_playRule.GetCpuLevel()]);
                    }
                }
                else
                {
                    if (m_nBlackPlayer == 0) // BlackPlayer is Player1.
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[14];// string "player2"
                        //m_plyt->GetTextPane("TexPlayerP2").SetString("プレイヤー２");
                        //m_plyt->GetTextPane("TexPlayerP2s").SetString("プレイヤー２");
                    }
                    else
                    {
                        nameObj.GetComponent<UITexture>().mainTexture = nameTextures[13];// string "player1"
                        //m_plyt->GetTextPane("TexPlayerP2").SetString("プレイヤー1");
                        //m_plyt->GetTextPane("TexPlayerP2s").SetString("プレイヤー1");
                    }
                }

                SetDeadStone(0);//m_plyt->GetTextPane("texAgeP2").SetString("0");
                SetTime(0);
            }
        }

        public void SetTime(int nTime)
        {

            //char szSec[10];
            //char szMin[10];
            //char szHour[10];
            //char szTime[30];

            // Added by hrh 2009-1218_<
            int nLimitTime = 3600 * 100;
            if (nTime >= nLimitTime)
            {
                int h = 99;
                int m = 59;
                int s = 59;
                nTime = 3600 * h + 60 * m + s;
            }

            int nSec = nTime % 60;
            //sprintf(szSec, "%02d", nSec);
            int nMin = nTime / 60;
            nMin = (nMin > 99) ? 99 : nMin;
            //sprintf(szMin, "%02d", nMin);
            //sprintf(szTime, "%s:%s", szMin, szSec);

            //if (m_byColor == Common.SS_BLACK)
            //{
            //    m_plyt->GetTextPane("texTimeP1").SetString(szTime);
            //}
            //if (m_byColor == Common.SS_WHITE)
            //{
            //    m_plyt->GetTextPane("texTimeP2").SetString(szTime);
            //}
            timeObj.GetComponent<UILabel>().text = string.Format("{0:00}:{1:00}", nMin, nSec);
            return;
        }

        public void SetDeadStone(int nDead)
        {
            stoneObj.GetComponent<UILabel>().text = nDead.ToString();
            //char szStone[10];
            //sprintf(szStone, "%d", nDead);
            //if (m_byColor == Common.SS_BLACK)
            //{
            //    m_plyt->GetTextPane("texAgeP1").SetString(szStone);
            //}
            //if (m_byColor == Common.SS_WHITE)
            //{
            //    m_plyt->GetTextPane("texAgeP2").SetString(szStone);
            //}
        }
    }
}
