using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;
    public enum NIGIRI_SELECT
    {
        NIGIRI_NONE = 0,
        NIGIRI_ODD = 1,
        NIGIRI_EVEN,
    };

    public class NigiriDlgManager : KeyEventHandler, MessageControlEvent 
    {
        [Header("UI")]
        public GameObject KisuObj;
        public GameObject GusuObj;
        public GameObject Bg;
        public GameObject MesInfo;
        public GameObject MsgLb;

        NIGIRI_SELECT m_nUserNigiriSelect;
        NIGIRI_SELECT m_nComNigiriSelect;

        public Texture whiteTexture;
        public Texture BlackTexture;
        bool isEnableTouch = false;//결정이 된다음에 타치하여 dlg를 없애게 한다.
        public void onShowNigiriSelDlg()
        {
            m_nUserNigiriSelect = NIGIRI_SELECT.NIGIRI_NONE;
            m_nComNigiriSelect = NIGIRI_SELECT.NIGIRI_NONE;

            gameObject.SetActive(true);
            TweenAlpha.Begin(gameObject, 0.001f, 1, 0);//nigiri창이 사라질떄 0이므로 다시 1로 만들어 준다.
            KisuObj.SetActive(false);
            GusuObj.SetActive(false);
            Bg.SetActive(false);
            MesInfo.SetActive(false);
            MsgLb.SetActive(false);
            isEnableTouch = false;

            SetControllerMode((int)Globals.applet_Mode);
            MessageControl.OnShowWindow("ニギリを行います。\n奇数と偶数のどちらかを選んでください。", MESSAGE_TYPE.MSG_TYPE_NIGIRI, 3001, this);
        }
        public void OnClick_MessageControl(int callbackID, int btnIndex)
        {
            switch (callbackID)
            {
                case 3001://NIGIRI
                    StartCoroutine(OnShowWindow(btnIndex));
                    // 0://KISU
                    // 1://GUSU
                    break;
            }
        }
        IEnumerator OnShowWindow(int nSelect)
        {
            if (nSelect == 0)
                m_nUserNigiriSelect = NIGIRI_SELECT.NIGIRI_ODD;
            else
                m_nUserNigiriSelect = NIGIRI_SELECT.NIGIRI_EVEN;

            int rand = (int)(Globals.GetTickCount() % 2);
            //int rand = (int)Random.Range(0, 100) % 2;
            
            if (rand == 0)
                m_nComNigiriSelect = NIGIRI_SELECT.NIGIRI_ODD;
            else
                m_nComNigiriSelect = NIGIRI_SELECT.NIGIRI_EVEN;
            //changeStones(rand);
            //
            if (m_nUserNigiriSelect == m_nComNigiriSelect)
            {
                if (Globals.IsCpuGame())
                {
                    MsgLb.GetComponent<UILabel>().text = "黒石：プレイヤー";
                    //changeStones(0);//black
                }
                else
                {
                    MsgLb.GetComponent<UILabel>().text = "黒石：プレイヤー1";
                    //changeStones(0);//black
                }//白
            }
            else
            {
                if (Globals.IsCpuGame())
                {
                    MsgLb.GetComponent<UILabel>().text = "白石：プレイヤー";// "黒石：コンピュータ";
                    //changeStones(1);//white
                }
                else
                {
                    MsgLb.GetComponent<UILabel>().text = "黒石：プレイヤー2";
                    //changeStones(0);//black
                }
            }

            //
            if (m_nComNigiriSelect == NIGIRI_SELECT.NIGIRI_ODD)
            {
                KisuObj.SetActive(true);//애니매션이 자동실행될것이다.
                Bg.SetActive(true);//애니매션이 자동실행될것이다.
            }
            else if (m_nComNigiriSelect == NIGIRI_SELECT.NIGIRI_EVEN)
            {
                GusuObj.SetActive(true);//애니매션이 자동실행될것이다.
                Bg.SetActive(true);//애니매션이 자동실행될것이다.
            }
            yield return new WaitForSeconds(1.0f);

            MesInfo.SetActive(true);//애니매션이 자동실행될것이다.
            MsgLb.SetActive(true);
            isEnableTouch = true;
        }
        //void changeStones(int color)//0 :black, 1: white
        //{
        //    for (int i = 0; i < KisuObj.transform.childCount; i++) {
        //        if (color == 0)//black
        //            KisuObj.transform.GetChild(i).gameObject.GetComponent<UITexture>().mainTexture = BlackTexture;
        //        else if(color == 1)//white
        //            KisuObj.transform.GetChild(i).gameObject.GetComponent<UITexture>().mainTexture = whiteTexture;
        //    }
        //    for (int i = 0; i < GusuObj.transform.childCount; i++)
        //    {
        //        if (color == 0)//black
        //            GusuObj.transform.GetChild(i).gameObject.GetComponent<UITexture>().mainTexture = BlackTexture;
        //        else if (color == 1)//white
        //            GusuObj.transform.GetChild(i).gameObject.GetComponent<UITexture>().mainTexture = whiteTexture;
        //    }

        //}
        public void onClickDlg()
        {
            if (!isEnableTouch)
                return;
            StartCoroutine(Destroy());
        }
        private void Update()
        {
            CheckKeyEvent();
            //if (InputManager.Instance.IsTrigger(BTN.A))
            //    onClickDlg();
        }

        IEnumerator Destroy()
        {
            int nNigiriResult;
            if (m_nUserNigiriSelect == m_nComNigiriSelect)
                nNigiriResult = 0;
            else
                nNigiriResult = 1;


            TweenAlpha.Begin(gameObject, 1.0f, 0, 0);//사라짐 효과
            yield return new WaitForSeconds(1.0f);
            Destroy(GetComponent<TweenAlpha>());
            gameObject.SetActive(false);
            GamePanelManager.ME.NigiriProc_Callback(nNigiriResult);
        }
        public override void OnKeyPress(KEYS key, int nController)
        {
            switch (key)
            {
                case KEYS.A:
                    {
                        onClickDlg();
                    }
                    break;
            }
        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }

    }
}