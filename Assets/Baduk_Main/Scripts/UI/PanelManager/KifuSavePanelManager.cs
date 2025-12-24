using System.Collections;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using OYC.TransformUtil;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;
    public class KifuSavePanelManager : KeyEventHandler, MessageControlEvent
    {
        public GameObject UIManager;

        public GameObject COMN_nullBlack;
        public GameObject MainPanelUI;
        public GameObject CenterUI;

        [Header("Title UI")]
        public GameObject TopTitlePart;

        [Header("Bottom Buttons")]
        public GameObject BottomBtnPart;
        public GameObject[] BottomBtns;
        public Texture[] BottomBtnTextures;

        [Header("Scroll UI")]
        public GameObject ScrollBar;
        public GameObject ItemGrid;
        public GameObject ItemObj;
        int nSelectedItem = 0;
        int nSelectedItem_old = -1;
        int savePos = 0;
        //int nItemCntSize = 10;

        public SELOPP_BTN_LIST nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_COM;
        public WND_LIST nPrevWnd = WND_LIST.WND_NONE;
        public bool isPrevWinBackReq = true;

        public void onStartWindow(WND_LIST prevWndID, bool isBackReq = false)
        {
            SetControllerMode((int)Globals.applet_Mode);
            updateBtnTextures();

            nPrevWnd = prevWndID;
            isPrevWinBackReq = isBackReq;
            gameObject.SetActive(true);
            UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();

            initWnd();
            //화면의 시작animation들을 실행시킨다.
            //
            COMN_nullBlack.GetComponent<Animator>().Play("FadeIn_01");//20ms
            panelFadeIn();

            TopTitlePart.GetComponent<Animator>().Play("COMN_FadeIn_01_1");//60ms  옆으로 옮기는 action
            BottomBtnPart.GetComponent<Animator>().Play("COMN_FadeIn_01_4");//60ms  시작에 버튼을 우로 옮겨준다.
            CenterUI.GetComponent<Animator>().Play("C_1_FadeInBtn_01");//60ms
            refreshItemsAnimation();
            ScrollBar.GetComponent<UIScrollBar>().value = 0;
            
            // Setup mouse click handlers for all buttons
            SetupButtons();
            
            Invoke("onAfterStartAction", 1.0f);


        }
        public void onAfterStartAction()
        {
            //시작animation이 끝난후 처리를 한다.
            //UpdateBtnFocus();

            
        }

        IEnumerator onDestoryAction(WND_LIST nextWnd)
        {
            UIManager.GetComponent<CGSShogiWndMgr>().diableScreenTouch();
            //화면의 끝날때animation들을 실행시킨다.
            COMN_nullBlack.GetComponent<Animator>().Play("FadeOut_01");//20ms disappear효과
            TopTitlePart.GetComponent<Animator>().Play("COMN_FadeOut_01_1");//20ms  옆으로 옮기는 action
            CenterUI.GetComponent<Animator>().Play("C_1_FadeOutBtn_01");//60ms
            panelFadeOut();

            yield return new WaitForSeconds(0.4f);
            DeleteAllItems();
            StopAllCoroutines();
            gameObject.SetActive(false);
            UIManager.GetComponent<CGSShogiWndMgr>().SwitchWindow(WND_LIST.WND_KIFU_SAVE, nextWnd);
            //끝내기animation이 끝난후 처리를 한다.
        }
        void panelFadeIn()//show
        {
            MainPanelUI.GetComponent<TweenAlpha>().from = 0;
            MainPanelUI.GetComponent<TweenAlpha>().to = 1;
            MainPanelUI.GetComponent<TweenAlpha>().delay = 0.33f;
            MainPanelUI.GetComponent<TweenAlpha>().duration = 0.67f;
            MainPanelUI.GetComponent<TweenAlpha>().ResetToBeginning();
            MainPanelUI.GetComponent<TweenAlpha>().PlayForward();
        }
        void panelFadeOut()//show
        {
            MainPanelUI.GetComponent<TweenAlpha>().from = 1;
            MainPanelUI.GetComponent<TweenAlpha>().to = 0;
            MainPanelUI.GetComponent<TweenAlpha>().duration = 0.33f;
            MainPanelUI.GetComponent<TweenAlpha>().delay = 0f;
            MainPanelUI.GetComponent<TweenAlpha>().ResetToBeginning();
            MainPanelUI.GetComponent<TweenAlpha>().PlayForward();
        }
        public void onClickScrollUp()
        {
            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

            float stepVal = (float)1 / ((ItemGrid.transform.childCount - 5) / 5);
            float val = ScrollBar.GetComponent<UIScrollBar>().value - stepVal;
            if (val < 0)
                val = 0;
            ScrollBar.GetComponent<UIScrollBar>().value = val;
        }
        public void onClickScrollDown()
        {
            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

            float stepVal = (float)1 / ((ItemGrid.transform.childCount - 5) / 5);
            float val = ScrollBar.GetComponent<UIScrollBar>().value + stepVal;
            if (val > 1)
                val = 1;
            ScrollBar.GetComponent<UIScrollBar>().value = val;
           
        }
        public void onClickBackBtn()
        {
            //nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_CROSS;
            onCommand(SELOPP_BTN_LIST.IDC_BTN_CROSS);
        }
        public void onClickOKBtn()
        {
            //nSelectedMenu = SELOPP_BTN_LIST.IDC_BTN_CIRCLE;
            onCommand(SELOPP_BTN_LIST.IDC_BTN_CIRCLE);
        }
        private void Update()
        {
            CheckKeyEvent();

        }
        void OnKeyDown(KEYS key)
        {
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;
            if (key == KEYS.UP)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

                nSelectedItem--;
                if (nSelectedItem < 0)
                    nSelectedItem = 0;
                refreshItemsAnimation();

                float stepVal = (float)1 / ((ItemGrid.transform.childCount - 5) / 5);
                int nStep = (int)(ScrollBar.GetComponent<UIScrollBar>().value / stepVal);
                if (nStep != (nSelectedItem / 5))
                    onClickScrollUp();// OnCommand("ArrowUp");

                //nSelectedItem--;
                //if (nSelectedItem < 0)
                //    nSelectedItem = 0;
                //ScrollBar.GetComponent<UIScrollBar>().value = 0.111f * (float)nSelectedItem;
                //refreshItemsAnimation();
            }
            if (key == KEYS.DOWN)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

                nSelectedItem++;
                if (nSelectedItem >= ItemGrid.transform.childCount)
                    nSelectedItem = ItemGrid.transform.childCount - 1;
                refreshItemsAnimation();

                float stepVal = (float)1 / ((ItemGrid.transform.childCount - 5) / 5);
                int nStep = (int)(ScrollBar.GetComponent<UIScrollBar>().value / stepVal);
                if (nStep != (nSelectedItem / 5))
                    onClickScrollDown();//OnCommand("ArrowDown");

                //nSelectedItem++;
                //if (nSelectedItem > nItemCntSize - 1)
                //    nSelectedItem = nItemCntSize - 1;
                //ScrollBar.GetComponent<UIScrollBar>().value = 0.111f * (float)nSelectedItem;
                //refreshItemsAnimation();
            }

            if (key == KEYS.A)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                onCommand(SELOPP_BTN_LIST.IDC_BTN_CIRCLE);
            }
            if (key == KEYS.B)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                onCommand(SELOPP_BTN_LIST.IDC_BTN_CROSS);
            }
            if (key == KEYS.L)
            {
                onClickScrollUp();
            }
            if (key == KEYS.R)
            {
                onClickScrollDown();
            }
        }
        public void onCommand(SELOPP_BTN_LIST command)
        {
            //단추를 눌렀을떄 처리들
            //nSelectedMenu = command;
            switch (command)
            {
                case SELOPP_BTN_LIST.IDC_BTN_CROSS:
                    StartCoroutine(onDestoryAction(WND_LIST.WND_GAME));
                    break;
                case SELOPP_BTN_LIST.IDC_BTN_CIRCLE:

                    if (Globals.g_ReplayGameDoc.IsExistKifuData(300 + nSelectedItem + 1))
                    {
                        savePos = nSelectedItem;
                        MessageControl.OnShowWindow("上書きしますか？", MESSAGE_TYPE.MSG_TYPE_YN, 1001, this);
                    }
                    else
                    {
                        savePos = GetSavePos();
                        saveKifu();
                        UIManager.GetComponent<CGSShogiWndMgr>().enableScreenTouch();
                        
                        //MessageControl.OnShowWindow("保存しますか？", MESSAGE_TYPE.MSG_TYPE_YN, 1001, this);
                    }

                    //if (ItemGrid.transform.GetChild(nSelectedItem).GetChild(0).gameObject.activeSelf == false)
                    //    MessageControl.OnShowWindow("棋譜を保存しますか？", MESSAGE_TYPE.MSG_TYPE_YN, 1001, this);
                    //else
                    //    MessageControl.OnShowWindow("現在ギボシを消し保管しますか？", MESSAGE_TYPE.MSG_TYPE_YN, 1001, this);
                    break;
            }
        }
        void initWnd()
        {
            RefreshSaveItems();
            //자료가 있는가 확인
            //for (int i = 0; i < nItemCntSize; i++)
            //{
            //    string strNum = string.Format("{0,3:000}", i);
            //    string fileName = Application.dataPath + "/Save/Kifu" + strNum + ".dat";
            //    if (File.Exists(fileName))
            //        ItemGrid.transform.GetChild(i).GetChild(0).gameObject.SetActive(true);
            //    else
            //        ItemGrid.transform.GetChild(i).GetChild(0).gameObject.SetActive(false);
            //}
            nSelectedItem = 0;
            nSelectedItem_old = -1;
            savePos = 0;

        }
        public void onClickItem(GameObject item)
        {
            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);

            nSelectedItem = int.Parse(item.name) - 1;
            refreshItemsAnimation();
        }
        public void refreshItemsAnimation()
        {
            if (nSelectedItem_old == nSelectedItem)
                return;
            //item들의 animation초기화
            for (int i = 0; i < ItemGrid.transform.childCount; i++)
            {
                ItemGrid.transform.GetChild(i).gameObject.GetComponent<Animator>().enabled = true;
                ItemGrid.transform.GetChild(i).gameObject.GetComponent<Animator>().Play("SaveData_04");
            }
            ItemGrid.transform.GetChild(nSelectedItem).gameObject.GetComponent<Animator>().Play("SaveData_02");//sel loop
            nSelectedItem_old = nSelectedItem;
        }
        public void OnClick_MessageControl(int callbackID, int btnIndex)
        {
            switch (callbackID)
            {
                case 1001:
                    switch (btnIndex)
                    {
                        case 0://Yes
                            saveKifu();
                            //StartCoroutine(onDestoryAction(WND_LIST.WND_GAME));
                            break;
                        case 1://No
                            break;
                    }
                    break;
            }
        }

        void saveKifu()
        {
            Globals.g_kifuSaveSlot = savePos + 1;
            if (Globals.g_kifuSaveSlot != -1)
            {
                if (!Globals.g_ReplayGameDoc.SaveKifu(Globals.g_kifuSaveSlot))
                {
                }
                else
                {

                    RefreshSaveItems(savePos + 1);
                }
                Globals.g_kifuSaveSlot = -1;
            }
        }

        void RefreshSaveItems(int slot)
        {
           
            if (Globals.g_ReplayGameDoc.IsExistKifuData(300 + slot))
            {

                KIFU_INFO data = new KIFU_INFO();
                if (OYC.AutuSave.Swtich_SaveData.GetSlot(300 + slot, true).isOperateSuccess == true)
                {

                    data.Load(OYC.AutuSave.Swtich_SaveData.GetSlot(300 + slot, true).ReadBytes());
                }
                else
                    return;

                GameObject tempItem = ItemGrid.transform.GetChild(slot - 1).gameObject;
                tempItem.transform.GetChild<Transform>("Content").gameObject.SetActive(true);
                tempItem.transform.GetChild<Transform>("Content/Kifu_date").gameObject.GetComponent<UILabel>().text = data.kifu_date;
                tempItem.transform.GetChild<Transform>("Content/Kifu_time").gameObject.GetComponent<UILabel>().text = data.kifu_time;
                tempItem.transform.GetChild<Transform>("Content/Kifu_nm").gameObject.GetComponent<UILabel>().text = data.kifu_kifuSize;
                tempItem.transform.GetChild<Transform>("Content/Kifu_nm2").gameObject.GetComponent<UILabel>().text = data.kifu_handcap;
                tempItem.transform.GetChild<Transform>("Content/Kifu_p").gameObject.GetComponent<UILabel>().text = data.kifu_p;
                tempItem.transform.GetChild<Transform>("Content/Kifu_p2").gameObject.GetComponent<UILabel>().text = data.kifu_p2;
                tempItem.SetActive(true);
                // Setup mouse click handler for this item
                SetupItemButton(tempItem);

                if (IsHaveToMakeExtra())
                {

                    MakeExtraItems();
                }
            }
            
        }



        public void RefreshSaveItems()
        {
            for (int i = 0; ; i++)
            {
                if (Globals.g_ReplayGameDoc.IsExistKifuData(300 + i + 1))
                {
                    KIFU_INFO data = new KIFU_INFO();
                    if (OYC.AutuSave.Swtich_SaveData.GetSlot(300 + i + 1, true).isOperateSuccess == true)
                    {
                        data.Load(OYC.AutuSave.Swtich_SaveData.GetSlot(300 + i + 1, true).ReadBytes());
                    }
                    else
                        break;
                    GameObject tempItem = NGUITools.AddChild(ItemGrid, ItemObj);
                    tempItem.transform.GetChild<Transform>("Content").gameObject.SetActive(true);
                    tempItem.transform.GetChild<Transform>("Content/Kifu_date").gameObject.GetComponent<UILabel>().text = data.kifu_date;
                    tempItem.transform.GetChild<Transform>("Content/Kifu_time").gameObject.GetComponent<UILabel>().text = data.kifu_time;
                    tempItem.transform.GetChild<Transform>("Content/Kifu_nm").gameObject.GetComponent<UILabel>().text = data.kifu_kifuSize;
                    tempItem.transform.GetChild<Transform>("Content/Kifu_nm2").gameObject.GetComponent<UILabel>().text = data.kifu_handcap;
                    tempItem.transform.GetChild<Transform>("Content/Kifu_p").gameObject.GetComponent<UILabel>().text = data.kifu_p;
                    tempItem.transform.GetChild<Transform>("Content/Kifu_p2").gameObject.GetComponent<UILabel>().text = data.kifu_p2;
                    tempItem.transform.name = (i + 1).ToString();
                    tempItem.SetActive(true);
                    // Setup mouse click handler for this item
                    SetupItemButton(tempItem);
                }
                else
                    break;
            }
            MakeExtraItems();
        }

        private void MakeExtraItems()
        {
            int childCnt = ItemGrid.transform.childCount;
            if (childCnt >= 100)
            {
                ItemGrid.GetComponent<UIGrid>().Reposition();

                return;
            }
            int extraItem = 5 - (ItemGrid.transform.childCount % 5);
            for (int i = 0; i < extraItem; i++)
            {
                GameObject tempItem = NGUITools.AddChild(ItemGrid, ItemObj);
                tempItem.name = (childCnt + i + 1).ToString();
                tempItem.SetActive(true);
                // Setup mouse click handler for this item
                SetupItemButton(tempItem);
            }
            ItemGrid.GetComponent<UIGrid>().Reposition();

        }
        public void onScrollBarValueChange()
        {
            int i = 0;
            int nStep = 0; //(int)(val / stepVal);
            float val = ScrollBar.GetComponent<UIScrollBar>().value;
            float stepVal = (float)1 / ((ItemGrid.transform.childCount - 5) / 5);
            if (val < (stepVal / 2))
                ScrollBar.GetComponent<UIScrollBar>().value = 0;
            for (i = 1; i <= (ItemGrid.transform.childCount - 5) / 5; i++)
            {
                float uVal = stepVal * i + (stepVal / 2);
                float dVal = stepVal * (i - 1) + (stepVal / 2);
                if ((val <= uVal) && (val >= dVal))
                {
                    ScrollBar.GetComponent<UIScrollBar>().value = i * stepVal;
                    nStep = i;
                    break;
                }
            }

            if (nStep != (nSelectedItem / 5))
            {
                nSelectedItem = 5 * nStep;
                refreshItemsAnimation();
            }
        }

        
        public void DeleteAllItems()
        {
            for (int i = ItemGrid.transform.childCount - 1; i >= 0; i--)
                Destroy(ItemGrid.transform.GetChild(i).gameObject);
        }

        private int GetSavePos()
        {
            for (int i = 0; i < ItemGrid.transform.childCount; i++)
            {
                if (!Globals.g_ReplayGameDoc.IsExistKifuData(300 + i + 1))
                {
                    if (i >= nSelectedItem)
                        return nSelectedItem;
                    else
                        return i;
                }
            }
            return 0;
        }
        private bool IsHaveToMakeExtra()
        {
            int childCnt = ItemGrid.transform.childCount;
            if (Globals.g_ReplayGameDoc.IsExistKifuData(300 + childCnt))
                return true;
            return false;
        }
        public override void OnKeyPress(KEYS key, int nController)
        {
            if (Globals.g_KeyEnable || !UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                return;

            OnKeyDown(key);

        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }
        void updateBtnTextures()
        {
            for (int i = 0; i < (int)BottomBtns.Length; i++)
            {
                if (Globals.applet_Mode == Applet_MODE.One_Mode)
                    BottomBtns[i].GetComponent<UITexture>().mainTexture = BottomBtnTextures[i];
                else
                    BottomBtns[i].GetComponent<UITexture>().mainTexture = BottomBtnTextures[BottomBtns.Length + i];
            }
        }

        /// <summary>
        /// Setup mouse click handlers for all kifu save panel buttons
        /// </summary>
        void SetupButtons()
        {
            Debug.Log("KifuSavePanelManager: SetupButtons called");

            // Setup bottom buttons (Back, OK)
            if (BottomBtns != null && BottomBtns.Length >= 2)
            {
                // Back button (index 0)
                if (BottomBtns[0] != null)
                {
                    EnsureGameObjectHasCollider(BottomBtns[0]);
                    UIEventListener backListener = UIEventListener.Get(BottomBtns[0]);
                    if (backListener == null)
                    {
                        backListener = BottomBtns[0].AddComponent<UIEventListener>();
                    }
                    if (backListener != null)
                    {
                        backListener.onClick = (go) => {
                            Debug.Log("KifuSavePanelManager: Mouse clicked on Back button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickBackBtn();
                            }
                        };
                    }
                }

                // OK button (index 1)
                if (BottomBtns[1] != null)
                {
                    EnsureGameObjectHasCollider(BottomBtns[1]);
                    UIEventListener okListener = UIEventListener.Get(BottomBtns[1]);
                    if (okListener == null)
                    {
                        okListener = BottomBtns[1].AddComponent<UIEventListener>();
                    }
                    if (okListener != null)
                    {
                        okListener.onClick = (go) => {
                            Debug.Log("KifuSavePanelManager: Mouse clicked on OK button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickOKBtn();
                            }
                        };
                    }
                }
            }

            // Setup scroll buttons if they exist
            if (ScrollBar != null)
            {
                Transform scrollUp = ScrollBar.transform.Find("UpBtn");
                if (scrollUp == null)
                {
                    scrollUp = ScrollBar.transform.parent?.Find("UpBtn");
                }
                if (scrollUp != null)
                {
                    EnsureGameObjectHasCollider(scrollUp.gameObject);
                    UIEventListener upListener = UIEventListener.Get(scrollUp.gameObject);
                    if (upListener == null)
                    {
                        upListener = scrollUp.gameObject.AddComponent<UIEventListener>();
                    }
                    if (upListener != null)
                    {
                        upListener.onClick = (go) => {
                            Debug.Log("KifuSavePanelManager: Mouse clicked on Scroll Up button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickScrollUp();
                            }
                        };
                    }
                }

                Transform scrollDown = ScrollBar.transform.Find("DownBtn");
                if (scrollDown == null)
                {
                    scrollDown = ScrollBar.transform.parent?.Find("DownBtn");
                }
                if (scrollDown != null)
                {
                    EnsureGameObjectHasCollider(scrollDown.gameObject);
                    UIEventListener downListener = UIEventListener.Get(scrollDown.gameObject);
                    if (downListener == null)
                    {
                        downListener = scrollDown.gameObject.AddComponent<UIEventListener>();
                    }
                    if (downListener != null)
                    {
                        downListener.onClick = (go) => {
                            Debug.Log("KifuSavePanelManager: Mouse clicked on Scroll Down button");
                            if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                            {
                                onClickScrollDown();
                            }
                        };
                    }
                }
            }

            // Setup item grid items (these are created dynamically, so we'll set them up in RefreshSaveItems)
            // But we can set up the pattern here for items that already exist
            if (ItemGrid != null)
            {
                for (int i = 0; i < ItemGrid.transform.childCount; i++)
                {
                    GameObject item = ItemGrid.transform.GetChild(i).gameObject;
                    SetupItemButton(item);
                }
            }

            Debug.Log("KifuSavePanelManager: SetupButtons completed");
        }

        /// <summary>
        /// Setup mouse click handler for a single item in the grid
        /// </summary>
        void SetupItemButton(GameObject item)
        {
            if (item == null) return;

            EnsureGameObjectHasCollider(item);
            UIEventListener listener = UIEventListener.Get(item);
            if (listener == null)
            {
                listener = item.AddComponent<UIEventListener>();
            }
            if (listener != null)
            {
                GameObject itemObj = item; // Capture for closure
                listener.onClick = (go) => {
                    Debug.Log($"KifuSavePanelManager: Mouse clicked on item {itemObj.name}");
                    if (UIManager != null && UIManager.GetComponent<CGSShogiWndMgr>().isEnableScreenTouch())
                    {
                        onClickItem(itemObj);
                    }
                };
            }
        }

        /// <summary>
        /// Helper method to ensure GameObject has the correct collider type for mouse clicks
        /// </summary>
        void EnsureGameObjectHasCollider(GameObject go)
        {
            if (go == null) return;

            UICamera uiCam = UICamera.FindCameraForLayer(go.layer);
            bool needs2DCollider = false;
            if (uiCam != null)
            {
                needs2DCollider = (uiCam.eventType == UICamera.EventType.UI_2D || uiCam.eventType == UICamera.EventType.World_2D);
            }

            Collider col = go.GetComponent<Collider>();
            Collider2D col2D = go.GetComponent<Collider2D>();

            bool needsReplacement = false;
            if (needs2DCollider && col != null && col2D == null)
            {
                DestroyImmediate(col);
                col = null;
                needsReplacement = true;
            }
            else if (!needs2DCollider && col2D != null && col == null)
            {
                DestroyImmediate(col2D);
                col2D = null;
                needsReplacement = true;
            }

            if (col == null && col2D == null || needsReplacement)
            {
                NGUITools.AddWidgetCollider(go);
                NGUITools.UpdateWidgetCollider(go);
            }
            else
            {
                NGUITools.UpdateWidgetCollider(go);
            }

            col = go.GetComponent<Collider>();
            col2D = go.GetComponent<Collider2D>();
            if (col != null) col.enabled = true;
            else if (col2D != null) col2D.enabled = true;
        }
    }
}