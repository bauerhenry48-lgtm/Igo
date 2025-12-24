using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using System.Runtime.InteropServices;
using System.Text;
namespace IgoGame
{
    public class ScreenManager : MonoBehaviour
    {
        public static int nAnimBtnClicked = 0;

        int lastWidth = Screen.width;
        int lastHeight = Screen.height;
        bool isReseting = false;
        float ratio = 1;

       
        void Awake()
        {
            
            //DontDestroyOnLoad(transform.gameObject);
        }
        
        
        void Start()
        {

            //ratio = (float)9 / 16;
            //CreateIgoEngine();
        }
        public void initialGames()
        {
            DontDestroyOnLoad(transform.gameObject);
            ratio = (float)9 / 16;
            CreateIgoEngine();
        }
        private void OnDestroy()
        {
            DeleteIgoEngine();
        }

        private void CreateIgoEngine()
        {
            if (GameEngineInterface.isFirstEngine == true)
            {
                /*
                string path = Application.dataPath + "/StreamingAssets";
                //var japaneseEncoding = System.Text.Encoding.GetEncoding(932);
                byte[] array = Encoding.UTF8.GetBytes(path); //japaneseEncoding.GetBytes(path);
                GameEngineInterface.DoConstructEngine(array);
                */
                string path = Application.dataPath + "/StreamingAssets";
                byte[] array = System.Text.Encoding.UTF8.GetBytes(path);
                GameEngineInterface.DoConstructEngine(array);
            }
        }
        private void DeleteIgoEngine()
        {
            if (GameEngineInterface.isFirstEngine == false)
            {
                //Debug.Log("DeleteIgoEngine");
                GameEngineInterface.DoSS_StopThink();
                GameEngineInterface.DoDeleteEngine();
            }
        }


        //void FixedUpdate()
        //{
        //    if (Camera.main.aspect != 1 && !isReseting)
        //    {
        //        if (!(Screen.width >= 853 && Screen.height >= 480))
        //            StartCoroutine(SetResolution());
        //        //if (Screen.width != lastWidth || Screen.height != lastHeight /*|| ((int)Screen.width * ratio != Screen.height)*/)
        //        //{
        //        //    // user is resizing width
        //        //    StartCoroutine(SetResolution());

        //        //}
        //        //else
        //        //{
        //        //   // user is resizing height
        //        //    //StartCoroutine(SetResolution());
        //        //}
        //    }
        //}
        //IEnumerator SetResolution()
        //{
        //    isReseting = true;
        //    //Screen.fullScreen = false;//!Screen.fullScreen;
        //    if (!(Screen.width >= 853 && Screen.height >= 480))
        //        Screen.SetResolution(853, 480, false);
        //    //if (!(Screen.width >= 930 && Screen.height >= (int)(930 * ratio)))
        //    //    Screen.SetResolution(931, (int)(931 * ratio), false);
        //    //else
        //    //    Screen.SetResolution(Screen.width, (int)(Screen.width * ratio), false);
        //    yield return new WaitForSeconds(0.5F);
        //    //UpdatePlayerInfoUI();
        //    isReseting = false;
        //    lastWidth = Screen.width;
        //    lastHeight = Screen.height;
        //    //HideMinimizeAndMaximizeButtons();
        //    yield return null;
        //}

    }
}