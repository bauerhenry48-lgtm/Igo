using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    public class PopupMenuManager : KeyEventHandler
    {
        public GameObject UIManager;

        GAME_MENU_TYPE CurrentMenuType;

        int nSelectedMenu = 0;
        int nBtnCnt = 5;
        bool popup_KeyEnable = false;

        public void showMenu(GAME_MENU_TYPE menuType)
        {
            SetControllerMode((int)Globals.applet_Mode);

            Globals.g_KeyEnable = true;
            popup_KeyEnable = true;

            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
            CurrentMenuType = menuType;
            gameObject.GetComponent<TweenAlpha>().from = 0;
            gameObject.GetComponent<TweenAlpha>().to = 1;
            gameObject.GetComponent<TweenAlpha>().duration = 0.25f;
            gameObject.GetComponent<TweenAlpha>().ResetToBeginning();
            gameObject.GetComponent<TweenAlpha>().PlayForward();

            Invoke("refreshFocusButton", 0.25f);

        }
        IEnumerator hideMenu(GAME_MENU_ITEMS menuID)
        {
            popup_KeyEnable = false;

            gameObject.GetComponent<TweenAlpha>().from = 1;
            gameObject.GetComponent<TweenAlpha>().to = 0;
            gameObject.GetComponent<TweenAlpha>().duration = 0.33f;
            gameObject.GetComponent<TweenAlpha>().ResetToBeginning();
            gameObject.GetComponent<TweenAlpha>().PlayForward();

            yield return new WaitForSeconds(0.33f);
            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
            Globals.g_KeyEnable = false;
            GamePanelManager.ME.PopupMenu_Callback((int)menuID, CurrentMenuType);
            gameObject.SetActive(false);
        }
        //G_1_M(GAME_MENU_PLAY)------------G_2_M(GAME_MENU_REPLAY)
        public void onClick_ID_MENU_CLOSE()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_CLOSE));
        }
        public void onClick_ID_MENU_RESIGN()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_RESIGN));
        }
        public void onClick_ID_MENU_SAVE()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_SAVE));
        }
        public void onClick_ID_MENU_OPTION()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_OPTION));
        }
        public void onClick_ID_MENU_2TITLE()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_2TITLE));
        }
        //---G_3_M(GAME_MENU_INPUT)
        public void onClick_ID_MENU_INPUTEND()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_INPUTEND));
        }
        //---G_3_M(GAME_MENU_REINPUT)
        public void onClick_ID_MENU_REINPUT()
        {
            StartCoroutine(hideMenu(GAME_MENU_ITEMS.ID_MENU_REINPUT));
        }

        public void refreshFocusButton()
        {
            for (int i = 0; i < nBtnCnt; i++)
            {
                gameObject.transform.GetChild(i + 2).gameObject.GetComponent<Animator>().enabled = true;
                gameObject.transform.GetChild(i + 2).gameObject.GetComponent<Animator>().Play("MenuBtn_01_4");//focus
            }
            gameObject.transform.GetChild(nSelectedMenu + 2).gameObject.GetComponent<Animator>().Play("MenuBtn_01_1");//sel loop
        }
        private void Update()
        {
            CheckKeyEvent();
            //keyProc();
        }
        void keyProc(KEYS key)
        {
            if (!popup_KeyEnable)
                return;
            if (key == KEYS.UP)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                nSelectedMenu--;
                if (nSelectedMenu < 0)
                    nSelectedMenu = nBtnCnt - 1;
                refreshFocusButton();
            }
            if (key == KEYS.DOWN)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                nSelectedMenu++;
                if (nSelectedMenu >= nBtnCnt)
                    nSelectedMenu = 0;
                refreshFocusButton();
            }
            if (key == KEYS.B) {
                onClick_ID_MENU_CLOSE();
            }
            if (key == KEYS.A)
            {
                
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                if(CurrentMenuType == GAME_MENU_TYPE.GAME_MENU_PLAY)
                {
                    if(nSelectedMenu == 0)
                        onClick_ID_MENU_CLOSE();
                    else if (nSelectedMenu == 1)
                        onClick_ID_MENU_RESIGN();
                    else if (nSelectedMenu == 2)
                        onClick_ID_MENU_SAVE();
                    else if (nSelectedMenu == 3)
                        onClick_ID_MENU_OPTION();
                    else if (nSelectedMenu == 4)
                        onClick_ID_MENU_2TITLE();
                }
                else if (CurrentMenuType == GAME_MENU_TYPE.GAME_MENU_REPLAY)
                {
                    if (nSelectedMenu == 0)
                        onClick_ID_MENU_CLOSE();
                    else if (nSelectedMenu == 1)
                        onClick_ID_MENU_RESIGN();
                    else if (nSelectedMenu == 2)
                        onClick_ID_MENU_SAVE();
                    else if (nSelectedMenu == 3)
                        onClick_ID_MENU_OPTION();
                    else if (nSelectedMenu == 4)
                        onClick_ID_MENU_2TITLE();
                }
                else if (CurrentMenuType == GAME_MENU_TYPE.GAME_MENU_INPUT)
                {
                    if (nSelectedMenu == 0)
                        onClick_ID_MENU_CLOSE();
                    else if (nSelectedMenu == 1)
                        onClick_ID_MENU_INPUTEND();
                    else if (nSelectedMenu == 2)
                        onClick_ID_MENU_SAVE();
                    else if (nSelectedMenu == 3)
                        onClick_ID_MENU_OPTION();
                    else if (nSelectedMenu == 4)
                        onClick_ID_MENU_2TITLE();
                }
                else if (CurrentMenuType == GAME_MENU_TYPE.GAME_MENU_REINPUT)
                {
                    if (nSelectedMenu == 0)
                        onClick_ID_MENU_CLOSE();
                    else if (nSelectedMenu == 1)
                        onClick_ID_MENU_REINPUT();
                    else if (nSelectedMenu == 2)
                        onClick_ID_MENU_SAVE();
                    else if (nSelectedMenu == 3)
                        onClick_ID_MENU_OPTION();
                    else if (nSelectedMenu == 4)
                        onClick_ID_MENU_2TITLE();
                }
                //gameObject.transform.GetChild(nSelectedMenu + 2).gameObject.GetComponent<UIPlayAnimation>().PlayForward();
            }
        }
        public override void OnKeyPress(KEYS key, int nController)
        {
            keyProc(key);
        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }
    }
}