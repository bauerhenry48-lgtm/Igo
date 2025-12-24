using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OYC.AutuSave;
namespace IgoGame
{
    public class LogoSceneMananger : KeyEventHandler
    {

        public GameObject logoPanelObj;
        public GameObject loadingPanelObj;
        public Transform rotateRoot;


        public GameObject A1_SSJ_logo;
        public GameObject A1_SSJ_Logo_reflection;

        public const string TEXT_DATA_CANNOTCREATESAVEDATA = "セーブデータを作れませんでした。\n本体保存メモリーの空き容量が足りません。\n　HOMEメニューの設定→「データ管理」から、データを\n整理してください。";
        public const string TEXT_DATA_CANNOTCREATESAVEDATA_ENG = "Save data cannot be created.\nBecause there is not enough free space.\n　Please delete some save data, screenshots, and/or videos by going to the HOME Menu and\n selecting System Settings → Data Management.";

        public GameObject fullMemoryLb;

        float rotateInterval = 22.5f;
        float timeInterval = 0.1f;
        float tmp;
        // Use this for initialization
        IEnumerator Start()
        {
            yield return new WaitForSeconds(1);
            checkDeviceSettings();
        }
        void checkDeviceSettings()
        {
            Swtich_SaveData.CheckUser();
            if (Globals.applet_Mode != Applet_MODE.One_Mode)
            {
                bool bol_value = ControllerAppletScript.ShowControllerSupportApplet(1);
                if (bol_value == true)
                    Globals.applet_Mode = Applet_MODE.One_Mode;
                else
                    Globals.applet_Mode = Applet_MODE.Two_Mode;
            }
            SetControllerMode((int)Globals.applet_Mode);

            if (Swtich_SaveData.CheckSavedataSpaceEnough())
                StartCoroutine(showLogo());
            else
                fullMemoryLb.SetActive(true);
        }
        IEnumerator showLogo()
        {
            yield return new WaitForSeconds(0.1f);
            AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");
            logoPanelObj.SetActive(true);

            A1_SSJ_logo.GetComponent<UIPlayAnimation>().clipName = "A_1_FadeIn_01_1";//3s
            A1_SSJ_logo.GetComponent<UIPlayAnimation>().PlayForward();
            A1_SSJ_Logo_reflection.GetComponent<UIPlayAnimation>().clipName = "A_1_FadeIn_01_2";//3s
            A1_SSJ_Logo_reflection.GetComponent<UIPlayAnimation>().PlayForward();
        }
        public void onFinishLogoAction()
        {
            StartCoroutine(ShowLoadingPanel(0.5f)); 
        }
        IEnumerator ShowLoadingPanel(float time)
        {
            yield return new WaitForSeconds(time);
            logoPanelObj.SetActive(false);
            loadingPanelObj.GetComponent<UIPanel>().alpha = 1;
            //AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");
            //while (!asyncLoad.isDone)
            //{
            //    yield return null;
            //}
        }
        // Update is called once per frame
        void Update()
        {
            if (fullMemoryLb.activeSelf)
            {
                CheckKeyEvent();
            }
             //   


            if (Time.time - tmp > timeInterval)
            {
                tmp = Time.time;
                rotateRoot.localEulerAngles -= new Vector3(0, 0, 22.5f);
            }
        }
        public override void OnKeyPress(KEYS key, int nController)
        {
            switch (key)
            {
                case KEYS.A:
                    {
                        CheckAgainFullMemory();
                    }
                    break;
            }
        }
        public override void OnKeyHold(KEYS key, int nController)
        {

        }
        public void CheckAgainFullMemory()
        {
            fullMemoryLb.SetActive(false);
            StartCoroutine(CheckAgainFullMemory_After());
        }

        IEnumerator CheckAgainFullMemory_After()
        {
            yield return new WaitForSeconds(0.2f);
            checkDeviceSettings();
        }
    }
}