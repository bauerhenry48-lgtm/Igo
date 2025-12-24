using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public class GameKifu : MonoBehaviour
    {
        [Header("Game Objects")]
        public GameObject[] kifuItems;
        //public GameObject texKifu1;
        //public GameObject KifuNm;
        //public GameObject KifuI_A;
        //public GameObject KifuI_B;
        //public GameObject KifuI_C;
        //public GameObject KifuSn;


        [Header("Properties")]
        public Texture[] stoneTextures;
        [HideInInspector]
        public BOOL m_bEnable;

        private int m_nLimitCount;
        private int m_nCurNo;
        private int m_nMaxCount;

        private int m_nStartMoveNum;


        public void Enable(BOOL bEnable)
        {
            m_bEnable = bEnable;
            if(m_bEnable)
            {
                //texKifu1.SetActive(false);
                //KifuNm.SetActive(true);
                //KifuI_A.SetActive(true);
                //KifuI_B.SetActive(true);
                //KifuI_C.SetActive(true);
                //KifuSn.SetActive(true);
            }
            else
            {
                //texKifu1.SetActive(true);
                //KifuNm.SetActive(false);
                //KifuI_A.SetActive(false);
                //KifuI_B.SetActive(false);
                //KifuI_C.SetActive(false);
                //KifuSn.SetActive(false);
            }
        }
        private void Awake()
        {
            GameKifu_Constructor();
        }
        public void Start()
        {
            // Delay KifuUpdate until Start() to ensure engine is initialized
            // If engine is ready, update the kifu display
            if (!GameEngineInterface.isFirstEngine && GameEngineInterface.m_nEngine != System.IntPtr.Zero)
            {
                KifuUpdate();
            }
        }
        public void GameKifu_Constructor()
        {
            m_bEnable = Constants.TRUE;
            m_nLimitCount = 10;
            m_nStartMoveNum = 0;
            m_nMaxCount = 0;
            m_nCurNo = 0;
            // Don't call KifuUpdate here - it will be called in Start() after engine initialization
            Init(); // Initialize UI elements to empty state

        }
        public void Draw()
        {
            //if (!m_bEnable)
            //{
            //    m_plyt->GetPane("winKifu").Draw();
            //    return;
            //}
            //m_plyt->GetPane("Kifu").Draw();
        }
        public void Init()
        {
            for (int nIndex = 0; nIndex < m_nLimitCount; nIndex++)
            {
                GameObject obj = kifuItems[nIndex].transform.Find("KifuNm").gameObject;
                obj.GetComponent<UILabel>().text = "";
                obj = kifuItems[nIndex].transform.Find("KifuI_A").gameObject;
                obj.GetComponent<UILabel>().text = "";
                obj = kifuItems[nIndex].transform.Find("KifuI_B").gameObject;
                obj.GetComponent<UILabel>().text = "";
                obj = kifuItems[nIndex].transform.Find("KifuI_C").gameObject;
                obj.GetComponent<UILabel>().text = "";
                
            }
        }
        public void KifuUpdate()
        {
            // Safety check: Ensure engine is initialized before accessing it
            if (GameEngineInterface.isFirstEngine || GameEngineInterface.m_nEngine == System.IntPtr.Zero)
            {
                // Engine not initialized yet, skip update
                Init(); // Initialize UI elements to empty state
                return;
            }
            
            MOVE move = new MOVE();
            int nStatus = GameEngineInterface.DoSS_GetStatus();
            int nCurNum = GameEngineInterface.DoSS_GetCurrentNum();
            int nKifuTotalCount = GameEngineInterface.DoSS_GetKifuSize();
            //Debug.Log(nCurNum + ":" + nKifuTotalCount);
            if (nCurNum == 0 && nKifuTotalCount == 0)
            {
                m_nStartMoveNum = 0;
                m_nCurNo = 1;
            }
            else
            {
                if (nCurNum >= m_nStartMoveNum + m_nCurNo)
                {
                    m_nCurNo = (nCurNum - m_nStartMoveNum) + 1;//m_nCurNo = nCurNum + 1;
                    if (m_nCurNo > m_nLimitCount)
                        m_nCurNo = m_nLimitCount;
                    m_nStartMoveNum = nCurNum - m_nCurNo + 1;
                }
                else if (nCurNum < m_nStartMoveNum)
                {
                    if (nStatus == MBridge.SS_ST_PLAY)
                    {
                        m_nStartMoveNum = nCurNum - m_nLimitCount + 1;
                        if (m_nStartMoveNum < 0)
                            m_nStartMoveNum = 0;
                        m_nCurNo = nCurNum - m_nStartMoveNum + 1;
                    }
                    else
                    {
                        m_nStartMoveNum = nCurNum;
                        m_nCurNo = 1;
                    }
                }
                else
                {
                    m_nCurNo = nCurNum - m_nStartMoveNum + 1;
                }
            }

            for (int nIndex = 0; nIndex < m_nLimitCount; nIndex++)
            {
               
                if (nIndex == 0)
                {
                    if (m_nStartMoveNum == 0)
                    {
                        GameObject obj = kifuItems[nIndex].transform.Find("texKifu1").gameObject;
                        obj.SetActive(true);
                        obj = kifuItems[nIndex].transform.Find("KifuNm").gameObject;
                        obj.SetActive(false);
                        obj = kifuItems[nIndex].transform.Find("KifuI_A").gameObject;
                        obj.SetActive(false);
                        obj = kifuItems[nIndex].transform.Find("KifuI_B").gameObject;
                        obj.SetActive(false);
                        obj = kifuItems[nIndex].transform.Find("KifuI_C").gameObject;
                        obj.SetActive(false);
                        obj = kifuItems[nIndex].transform.Find("KifuSn").gameObject;
                        obj.SetActive(false);
                    }
                    else
                    {
                        GameObject obj = kifuItems[nIndex].transform.Find("texKifu1").gameObject;
                        obj.SetActive(false);

                        GameEngineInterface.DoSS_GetKifuMove(m_nStartMoveNum + nIndex, ref move);

                        obj = kifuItems[nIndex].transform.Find("KifuNm").gameObject;
                        obj.GetComponent<UILabel>().text = string.Format("{0,3:000}", move.nStoneNum);
                        obj.SetActive(true);

                        if (move.x != -1)
                        {
                            obj = kifuItems[nIndex].transform.Find("KifuI_A").gameObject;
                            obj.GetComponent<UILabel>().text = Globals.cszKifuNum[move.x];
                            obj.SetActive(true);

                            obj = kifuItems[nIndex].transform.Find("KifuI_B").gameObject;
                            obj.GetComponent<UILabel>().text = ",";
                            obj.SetActive(true);

                            obj = kifuItems[nIndex].transform.Find("KifuI_C").gameObject;
                            obj.GetComponent<UILabel>().text = Globals.cszKifuNum1[move.y];
                            obj.SetActive(true);
                        }
                        else
                        {
                            obj = kifuItems[nIndex].transform.Find("KifuI_A").gameObject;
                            obj.GetComponent<UILabel>().text = "";
                            obj.SetActive(true);

                            obj = kifuItems[nIndex].transform.Find("KifuI_B").gameObject;
                            obj.SetActive(false);

                            obj = kifuItems[nIndex].transform.Find("KifuI_C").gameObject;
                            obj.GetComponent<UILabel>().text = "パス";
                            obj.SetActive(true);
                        }

                        obj = kifuItems[nIndex].transform.Find("KifuSn").gameObject;
                        if (move.nStoneColor == Common.SS_BLACK)
                            obj.GetComponent<UITexture>().mainTexture = stoneTextures[0];
                        else
                            obj.GetComponent<UITexture>().mainTexture = stoneTextures[1];
                        obj.SetActive(true);
                    }
                }
                else
                {
                    GameObject obj = kifuItems[nIndex].transform.Find("texKifu1").gameObject;
                    
                    if (m_nStartMoveNum + nIndex > nKifuTotalCount) //nCurNum)//
                    {
                        obj = kifuItems[nIndex].transform.Find("KifuNm").gameObject;
                        obj.SetActive(false);
                        obj = kifuItems[nIndex].transform.Find("KifuI_A").gameObject;
                        obj.SetActive(false);
                        obj = kifuItems[nIndex].transform.Find("KifuI_B").gameObject;
                        obj.SetActive(false);
                        obj = kifuItems[nIndex].transform.Find("KifuI_C").gameObject;
                        obj.SetActive(false);
                        obj = kifuItems[nIndex].transform.Find("KifuSn").gameObject;
                        obj.SetActive(false);
                    }
                    else
                    {
                        GameEngineInterface.DoSS_GetKifuMove(m_nStartMoveNum + nIndex, ref move);

                        obj = kifuItems[nIndex].transform.Find("KifuNm").gameObject;
                        obj.GetComponent<UILabel>().text = string.Format("{0,3:000}", move.nStoneNum);
                        obj.SetActive(true);

                        if (move.x != -1)
                        {
                            obj = kifuItems[nIndex].transform.Find("KifuI_A").gameObject;
                            obj.GetComponent<UILabel>().text = Globals.cszKifuNum[move.x];
                            obj.SetActive(true);

                            obj = kifuItems[nIndex].transform.Find("KifuI_B").gameObject;
                            obj.GetComponent<UILabel>().text = ",";
                            obj.SetActive(true);

                            obj = kifuItems[nIndex].transform.Find("KifuI_C").gameObject;
                            obj.GetComponent<UILabel>().text = Globals.cszKifuNum1[move.y];
                            obj.SetActive(true);
                        }
                        else
                        {
                            obj = kifuItems[nIndex].transform.Find("KifuI_A").gameObject;
                            obj.GetComponent<UILabel>().text = "";
                            obj.SetActive(true);

                            obj = kifuItems[nIndex].transform.Find("KifuI_B").gameObject;
                            obj.SetActive(false);

                            obj = kifuItems[nIndex].transform.Find("KifuI_C").gameObject;
                            obj.GetComponent<UILabel>().text = "パス";
                            obj.SetActive(true);
                        }

                        obj = kifuItems[nIndex].transform.Find("KifuSn").gameObject;
                        if (move.nStoneColor == Common.SS_BLACK)
                            obj.GetComponent<UITexture>().mainTexture = stoneTextures[0];
                        else
                            obj.GetComponent<UITexture>().mainTexture = stoneTextures[1];
                        obj.SetActive(true);
                    }
                }

                GameObject foucsObj = kifuItems[nIndex].transform.Find("Cursor").gameObject;
                foucsObj.SetActive(false);
            }
            GameObject temp = kifuItems[m_nCurNo - 1].transform.Find("Cursor").gameObject;

            temp.SetActive(true);


















            //if (nCurNum <= 0)
            //{

            //    //texKifu1.SetActive(true);
            //    //KifuNm.SetActive(false);
            //    //KifuI_A.SetActive(false);
            //    //KifuI_B.GetComponent<UILabel>().text = "";
            //    //KifuI_B.SetActive(false);
            //    //KifuI_C.SetActive(false);
            //    //KifuSn.SetActive(false);
            //}
            //else
            //{
            //    //texKifu1.SetActive(false);
            //    //GameEngineInterface.DoSS_GetKifuMove(nCurNum, ref move);
            //    //KifuNm.GetComponent<UILabel>().text = string.Format("{0,3:000}", move.nStoneNum);
            //    //KifuNm.SetActive(true);
            //    //if (move.x != -1)
            //    //{
            //    //    KifuI_A.GetComponent<UILabel>().text = Globals.cszKifuNum[move.x];
            //    //    KifuI_A.SetActive(true);

            //    //    KifuI_B.GetComponent<UILabel>().text = ",";
            //    //    KifuI_B.SetActive(true);

            //    //    KifuI_C.GetComponent<UILabel>().text = Globals.cszKifuNum1[move.y];
            //    //    KifuI_C.SetActive(true);

            //    //}
            //    //else
            //    //{
            //    //    KifuI_A.GetComponent<UILabel>().text = "";
            //    //    KifuI_A.SetActive(true);

            //    //    KifuI_B.GetComponent<UILabel>().text = "";
            //    //    KifuI_B.SetActive(false);

            //    //    KifuI_C.GetComponent<UILabel>().text = "パス";
            //    //    KifuI_C.SetActive(true);
            //    //}

            //    //if (move.nStoneColor == Common.SS_BLACK)
            //    //    KifuSn.GetComponent<UITexture>().mainTexture = stoneTextures[0];
            //    //else
            //    //    KifuSn.GetComponent<UITexture>().mainTexture = stoneTextures[1];

            //    //KifuSn.SetActive(true);
            //}
        }
    }
}