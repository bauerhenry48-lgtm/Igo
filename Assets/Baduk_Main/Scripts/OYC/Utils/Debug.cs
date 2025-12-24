using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using System.Collections;
using System.IO;
using OYC.Utils;

namespace OYC.Logger
{
    static public class DEBUG
    {
        public static bool isDebug = true;
        public static string SCREENSHOT_DIRECTORY = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop) + @"/";
        public static string captureScreenShot(string foldername)
        {
            string path = FileOperation.GetUserDirectoryPath(SCREENSHOT_DIRECTORY + foldername, DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".png");
            //ScreenCapture.CaptureScreenshot(path);//csc remove
            return path;
        }

        static public void Log(string lastFilename, object obj)
        {
            if (isDebug == false) return;
            float t = Time.realtimeSinceStartup;
            //UnityEngine.Debug.Log("(" + t + ")" + obj);
            string path = FileOperation.GetUserDirectoryPath(Application.dataPath + @"/../log", System.DateTime.Now.ToString("yyyy-MM-dd_HH") + "_Log" + lastFilename + ".txt");
            System.IO.File.AppendAllText(path, System.DateTime.Now.ToString("(" + t + ")yyyy-MM-dd HH:mm:ss fff") + " (L)  " + obj + (new StringBuilder()).AppendLine().ToString());
        }
        static public void LogError(string lastFilename, object obj, bool isScreenShot = false)
        {
            if (isDebug == false) return;
            if (isScreenShot) captureScreenShot("LogError");
            float t = Time.realtimeSinceStartup;
            UnityEngine.Debug.LogError("(" + t + ")" + obj);
            string path = FileOperation.GetUserDirectoryPath(Application.dataPath + @"/../log", System.DateTime.Now.ToString("yyyy-MM-dd_HH") + "_Log" + lastFilename + ".txt");
            System.IO.File.AppendAllText(path, System.DateTime.Now.ToString("(" + t + ")yyyy-MM-dd HH:mm:ss fff") + " (E)  " + obj + (new StringBuilder()).AppendLine().ToString());
        }
    }
}
