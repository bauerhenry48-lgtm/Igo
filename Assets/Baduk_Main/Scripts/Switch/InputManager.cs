using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using GlobalInfo;
using System.Text.RegularExpressions;

namespace IgoGame
{
    public enum BTN : int
    {
        NONE,       //押していない
        UP,         //上
        DOWN,       //下
        LEFT,       //左
        RIGHT,      //右
        A,          //Ａ
        B,          //Ｂ
        X,          //Ｘ
        Y,          //Ｙ
        L,          //Ｌ
        R,          //Ｒ
        START,      //スタート
        SELECT,     //セレクト
        PD_L_UP,    //上(左パッド)
        PD_L_DOWN,  //下(左パッド)
        PD_L_LEFT,  //左(左パッド)
        PD_L_RIGHT, //右(左パッド)
        PD_R_UP,    //上(右パッド)
        PD_R_DOWN,  //下(右パッド)
        PD_R_LEFT,  //左(右パッド)
        PD_R_RIGHT, //右(右パッド)
        SL,
        SR,
        DEBUG,      //デバッグ
        DEBUG2,     //デバッグ
        DEBUG3,     //デバッグ
    };

    public class InputManager
    {

        private float stepdelay = Mathf.Lerp(0.01732084f/*fast*/, 0.01659893f/*slow*/, 0.82f);
        //インスタンス
        private static InputManager m_Instance;

        //メンバ変数    
        public List<string> m_CaptureDataHold = new List<string>();
        public List<string> m_CaptureDataTrigger = new List<string>();

        //メンバ定数
        public bool m_IsLogEnable = false;    //キーログを取るかどうか(リリース時はここをfalseにしておく)
        public bool m_IsCapture = false;    //キーログをキャプチャするフラグ
        public bool m_IsReplay = false;    //リプレイをしているかどうかフラグ
        public float m_IndexHoldData = 0f;        //押しているデータの参照インデックス
        public float m_IndexTriggerData = 0f;        //押した瞬間の参照インデックス

        //押したフラグ
        private bool m_IsHoldBtnUp = false;
        private bool m_IsHoldBtnDown = false;
        private bool m_IsHoldBtnLeft = false;
        private bool m_IsHoldBtnRight = false;
        private bool m_IsHoldBtn_PD_L_Up = false;
        private bool m_IsHoldBtn_PD_L_Down = false;
        private bool m_IsHoldBtn_PD_L_Left = false;
        private bool m_IsHoldBtn_PD_L_Right = false;
        private bool m_IsHoldBtn_PD_R_Up = false;
        private bool m_IsHoldBtn_PD_R_Down = false;
        private bool m_IsHoldBtn_PD_R_Left = false;
        private bool m_IsHoldBtn_PD_R_Right = false;
        private bool m_IsHoldBtnA = false;
        private bool m_IsHoldBtnB = false;
        private bool m_IsHoldBtnX = false;
        private bool m_IsHoldBtnY = false;
        private bool m_IsHoldBtnL = false;
        private bool m_IsHoldBtnR = false;
        private bool m_IsHoldBtnStart = false;
        private bool m_IsHoldBtnSelect = false;
        private bool m_IsHoldBtnSL = false;
        private bool m_IsHoldBtnSR = false;

        private bool m_IsTriggerBtnUp = false;
        private bool m_IsTriggerBtnDown = false;
        private bool m_IsTriggerBtnLeft = false;
        private bool m_IsTriggerBtnRight = false;
        private bool m_IsTriggerBtn_PD_L_Up = false;
        private bool m_IsTriggerBtn_PD_L_Down = false;
        private bool m_IsTriggerBtn_PD_L_Left = false;
        private bool m_IsTriggerBtn_PD_L_Right = false;
        private bool m_IsTriggerBtn_PD_R_Up = false;
        private bool m_IsTriggerBtn_PD_R_Down = false;
        private bool m_IsTriggerBtn_PD_R_Left = false;
        private bool m_IsTriggerBtn_PD_R_Right = false;
        private bool m_IsTriggerBtnA = false;
        private bool m_IsTriggerBtnB = false;
        private bool m_IsTriggerBtnX = false;
        private bool m_IsTriggerBtnY = false;
        private bool m_IsTriggerBtnL = false;
        private bool m_IsTriggerBtnR = false;
        private bool m_IsTriggerBtnStart = false;
        private bool m_IsTriggerBtnSelect = false;
        private bool m_IsTriggerBtnSL = false;
        private bool m_IsTriggerBtnSR = false;

        private InputManager() { }

        public static InputManager Instance
        {
            get
            {
                if (m_Instance == null) m_Instance = new InputManager();
                return m_Instance;
            }
        }

        public void InputLog()
        {
            //インデックス初期化
            m_IndexHoldData = 0f;
            m_IndexHoldDataf = -1;
            m_IndexTriggerData = 0;
            m_IndexTriggerDataf = -1;
            //リスト初期化
            m_CaptureDataHold.Clear();
            m_CaptureDataTrigger.Clear();
            //キャプチャフラグON
            m_IsCapture = true;
        }

        public void OutputLog()
        {
            //キャプチャフラグOFF
            m_IsCapture = false;
            //リストに登録してあるデータを全出力
            string data = "";
            for (int i = 0; i < m_CaptureDataHold.Count; i++)
            {
                string dataHold = m_CaptureDataHold[i];
                string dataTrigger = m_CaptureDataTrigger[i];
                //データを連結
                data += dataHold + ":" + dataTrigger + ";";
            }
            //一気に書き出す(上書き)
            string name = "/play_" + SeriesId.ToString("00") + "_" + MainStageId.ToString("00") + "_" + SubStageId.ToString("00") + ".txt";
            StreamWriter write = new StreamWriter(Application.dataPath + name, false); //true=追記 false=上書き
            write.WriteLine(data);
            write.Flush();
            write.Close();
        }

        public void CaptureLog()
        {
            //キャプチャフラグがない時は無視
            if (m_IsCapture == false)
            { return; }

            //押したフラグ
            string dataHold = "";
            if (m_IsHoldBtnUp) { dataHold += BTN.UP.ToString() + ","; }
            if (m_IsHoldBtnDown) { dataHold += BTN.DOWN.ToString() + ","; }
            if (m_IsHoldBtnLeft) { dataHold += BTN.LEFT.ToString() + ","; }
            if (m_IsHoldBtnRight) { dataHold += BTN.RIGHT.ToString() + ","; }

            if (m_IsHoldBtn_PD_L_Up) { dataHold += BTN.PD_L_UP.ToString() + ","; }
            if (m_IsHoldBtn_PD_L_Down) { dataHold += BTN.PD_L_DOWN.ToString() + ","; }
            if (m_IsHoldBtn_PD_L_Left) { dataHold += BTN.PD_L_LEFT.ToString() + ","; }
            if (m_IsHoldBtn_PD_L_Right) { dataHold += BTN.PD_L_RIGHT.ToString() + ","; }

            if (m_IsHoldBtn_PD_R_Up) { dataHold += BTN.PD_R_UP.ToString() + ","; }
            if (m_IsHoldBtn_PD_R_Down) { dataHold += BTN.PD_R_DOWN.ToString() + ","; }
            if (m_IsHoldBtn_PD_R_Left) { dataHold += BTN.PD_R_LEFT.ToString() + ","; }
            if (m_IsHoldBtn_PD_R_Right) { dataHold += BTN.PD_R_RIGHT.ToString() + ","; }

            if (m_IsHoldBtnA) { dataHold += BTN.A.ToString() + ","; }
            if (m_IsHoldBtnB) { dataHold += BTN.B.ToString() + ","; }
            if (m_IsHoldBtnX) { dataHold += BTN.X.ToString() + ","; }
            if (m_IsHoldBtnY) { dataHold += BTN.Y.ToString() + ","; }

            if (m_IsHoldBtnSL) { dataHold += BTN.SL.ToString() + ","; }
            if (m_IsHoldBtnSR) { dataHold += BTN.SR.ToString() + ","; }

            m_CaptureDataHold.Add(dataHold);

            //押した瞬間フラグ
            string dataTrigger = "";
            if (m_IsTriggerBtn_PD_L_Up) { dataTrigger += BTN.UP.ToString() + ","; }
            if (m_IsTriggerBtn_PD_L_Down) { dataTrigger += BTN.DOWN.ToString() + ","; }
            if (m_IsTriggerBtn_PD_L_Left) { dataTrigger += BTN.LEFT.ToString() + ","; }
            if (m_IsTriggerBtn_PD_L_Right) { dataTrigger += BTN.RIGHT.ToString() + ","; }

            if (m_IsTriggerBtn_PD_R_Up) { dataTrigger += BTN.PD_L_UP.ToString() + ","; }
            if (m_IsTriggerBtn_PD_R_Down) { dataTrigger += BTN.PD_L_DOWN.ToString() + ","; }
            if (m_IsTriggerBtn_PD_R_Left) { dataTrigger += BTN.PD_L_LEFT.ToString() + ","; }
            if (m_IsTriggerBtn_PD_R_Right) { dataTrigger += BTN.PD_L_RIGHT.ToString() + ","; }

            if (m_IsTriggerBtnUp) { dataTrigger += BTN.PD_R_UP.ToString() + ","; }
            if (m_IsTriggerBtnDown) { dataTrigger += BTN.PD_R_DOWN.ToString() + ","; }
            if (m_IsTriggerBtnLeft) { dataTrigger += BTN.PD_R_LEFT.ToString() + ","; }
            if (m_IsTriggerBtnRight) { dataTrigger += BTN.PD_R_RIGHT.ToString() + ","; }

            if (m_IsTriggerBtnA) { dataTrigger += BTN.A.ToString() + ","; }
            if (m_IsTriggerBtnB) { dataTrigger += BTN.B.ToString() + ","; }
            if (m_IsTriggerBtnX) { dataTrigger += BTN.X.ToString() + ","; }
            if (m_IsTriggerBtnY) { dataTrigger += BTN.Y.ToString() + ","; }

            if (m_IsTriggerBtnSL) { dataHold += BTN.SL.ToString() + ","; }
            if (m_IsTriggerBtnSR) { dataHold += BTN.SR.ToString() + ","; }
            m_CaptureDataTrigger.Add(dataTrigger);
        }

        public void ClearReplayIndex()
        {
            m_IndexHoldData = 0f;
            m_IndexHoldDataf = -1;
            m_IndexTriggerDataf = -1;
            m_IndexTriggerData = 0;
        }

        int SeriesId = 0;
        int MainStageId = 1;
        int SubStageId = 1;

        public void CreateReplayLog()
        {
            //初期化
            m_IndexHoldData = 0f;
            m_IndexHoldDataf = -1;
            m_IndexTriggerDataf = -1;
            m_IndexTriggerData = 0;
            m_CaptureDataHold.Clear();
            m_CaptureDataTrigger.Clear();

            //ファイル名作成
            int sid = SeriesId;
            int msid = MainStageId;
            int ssid = SubStageId;
        }

        public void Create()
        {
            SwitchButtonClickManager.Create();
            
            // CRITICAL: Poll input synchronously BEFORE reading key states
            // This ensures we capture Input.GetKeyDown() which is only true for one frame
            // Without this, we may miss input if Create() runs before SwitchButtonClickManager.Update()
            SwitchButtonClickManager.PollInput();
            
            //押した
            m_IsHoldBtnUp = false;
            m_IsHoldBtnDown = false;
            m_IsHoldBtnLeft = false;
            m_IsHoldBtnRight = false;

            m_IsHoldBtn_PD_L_Up = false;
            m_IsHoldBtn_PD_L_Down = false;
            m_IsHoldBtn_PD_L_Left = false;
            m_IsHoldBtn_PD_L_Right = false;

            m_IsHoldBtn_PD_R_Up = false;
            m_IsHoldBtn_PD_R_Down = false;
            m_IsHoldBtn_PD_R_Left = false;
            m_IsHoldBtn_PD_R_Right = false;

            m_IsHoldBtnA = false;
            m_IsHoldBtnB = false;
            m_IsHoldBtnX = false;
            m_IsHoldBtnY = false;
            m_IsHoldBtnL = false;
            m_IsHoldBtnR = false;
            m_IsHoldBtnStart = false;
            m_IsHoldBtnSelect = false;
            m_IsHoldBtnSL = false;
            m_IsHoldBtnSR = false;

            //データ作成
            if (m_IsReplay == true) { CreateHoldDataByLog(); }
            else { CreateHoldDataNormal(); }

            //押した瞬間
            m_IsTriggerBtnUp = false;
            m_IsTriggerBtnDown = false;
            m_IsTriggerBtnLeft = false;
            m_IsTriggerBtnRight = false;

            m_IsTriggerBtn_PD_L_Up = false;
            m_IsTriggerBtn_PD_L_Down = false;
            m_IsTriggerBtn_PD_L_Left = false;
            m_IsTriggerBtn_PD_L_Right = false;

            m_IsTriggerBtn_PD_R_Up = false;
            m_IsTriggerBtn_PD_R_Down = false;
            m_IsTriggerBtn_PD_R_Left = false;
            m_IsTriggerBtn_PD_R_Right = false;

            m_IsTriggerBtnA = false;
            m_IsTriggerBtnB = false;
            m_IsTriggerBtnX = false;
            m_IsTriggerBtnY = false;
            m_IsTriggerBtnL = false;
            m_IsTriggerBtnR = false;
            m_IsTriggerBtnStart = false;
            m_IsTriggerBtnSelect = false;
            m_IsTriggerBtnSL = false;
            m_IsTriggerBtnSR = false;

            //データ作成
            if (m_IsReplay == true) { CreateTriggerDataByLog(); }
            else { CreateTriggerDataNormal(); }

            //キーログキャプチャ
            CaptureLog();
        }

        private void CreateHoldDataNormal()
        {
            Applet_MODE current_Mode = Globals.applet_Mode;
#if UNITY_EDITOR || UNITY_STANDALONE_WIN || UNITY_SWITCH
            //上ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.Up))
            { m_IsHoldBtnUp = true; }
            //下ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.Down))
            { m_IsHoldBtnDown = true; }
            //左ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.Left))
            { m_IsHoldBtnLeft = true; }
            //右ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.Right))
            { m_IsHoldBtnRight = true; }

            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.PD_L_UP))
            { m_IsHoldBtn_PD_L_Up = true; }
            //下ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.PD_L_DOWN))
            { m_IsHoldBtn_PD_L_Down = true; }
            //左ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.PD_L_LEFT))
            { m_IsHoldBtn_PD_L_Left = true; }
            //右ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.PD_L_RIGHT))
            { m_IsHoldBtn_PD_L_Right = true; }

            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.PD_R_UP))
            { m_IsHoldBtn_PD_R_Up = true; }
            //下ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.PD_R_DOWN))
            { m_IsHoldBtn_PD_R_Down = true; }
            //左ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.PD_R_LEFT))
            { m_IsHoldBtn_PD_R_Left = true; }
            //右ボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.PD_R_RIGHT))
            { m_IsHoldBtn_PD_R_Right = true; }

            //Aボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.A))
            { m_IsHoldBtnA = true; }
            //Bボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.B))
            { m_IsHoldBtnB = true; }
            //Xボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.X))
            { m_IsHoldBtnX = true; }
            //Yボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.Y))
            { m_IsHoldBtnY = true; }
            //Lボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.L))
            { m_IsHoldBtnL = true; }
            //Rボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.R))
            { m_IsHoldBtnR = true; }
            //STARTボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.Start))
            { m_IsHoldBtnStart = true; }
            //SELECTボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.Select))
            { m_IsHoldBtnSelect = true; }

            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.SL))
            { m_IsHoldBtnSL = true; }
            //Yボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.SR))
            { m_IsHoldBtnSR = true; }
            //Lボタン
#endif

        }

        int m_IndexHoldDataf = -1;
        private void CreateHoldDataByLog()
        {
            Applet_MODE current_Mode = Globals.applet_Mode;
            //処理するかどうか
            if ((int)m_IndexHoldData >= m_CaptureDataHold.Count)
            { CreateHoldDataNormal(); return; }
            if (m_IndexHoldDataf == (int)m_IndexHoldData && false)
            {
                return;
            }
            m_IndexHoldDataf++; //20171206
                                //ボタンデータを作る
            string data = m_CaptureDataHold[m_IndexHoldDataf];
            if (data.Contains("UP")) { m_IsHoldBtnUp = true; }
            if (data.Contains("DOWN")) { m_IsHoldBtnDown = true; }
            if (data.Contains("LEFT")) { m_IsHoldBtnLeft = true; }
            if (data.Contains("RIGHT")) { m_IsHoldBtnRight = true; }

            if (data.Contains("PD_L_UP")) { m_IsHoldBtn_PD_L_Up = true; }
            if (data.Contains("PD_L_DOWN")) { m_IsHoldBtn_PD_L_Down = true; }
            if (data.Contains("PD_L_LEFT")) { m_IsHoldBtn_PD_L_Left = true; }
            if (data.Contains("PD_L_RIGHT")) { m_IsHoldBtn_PD_L_Right = true; }

            if (data.Contains("PD_R_UP")) { m_IsHoldBtn_PD_R_Up = true; }
            if (data.Contains("PD_R_DOWN")) { m_IsHoldBtn_PD_R_Down = true; }
            if (data.Contains("PD_R_LEFT")) { m_IsHoldBtn_PD_R_Left = true; }
            if (data.Contains("PD_R_RIGHT")) { m_IsHoldBtn_PD_R_Right = true; }

            if (data.Contains("A")) { m_IsHoldBtnA = true; }
            if (data.Contains("B")) { m_IsHoldBtnB = true; }
            if (data.Contains("X")) { m_IsHoldBtnX = true; }
            if (data.Contains("Y")) { m_IsHoldBtnY = true; }

            if (data.Contains("SL")) { m_IsHoldBtnSL = true; }
            if (data.Contains("SR")) { m_IsHoldBtnSR = true; }

            //Lボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.L))
            { m_IsHoldBtnL = true; }
            //Rボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.R))
            { m_IsHoldBtnR = true; }
            //STARTボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.Start))
            { m_IsHoldBtnStart = true; }
            //SELECTボタン
            if (SwitchButtonClickManager.isKey(SwitchButtonClickManager.InputKeyType.Select))
            { m_IsHoldBtnSelect = true; }

            m_IndexHoldData += Time.deltaTime / stepdelay;
        }

        private void CreateTriggerDataNormal()
        {
#if UNITY_EDITOR || UNITY_STANDALONE_WIN || UNITY_SWITCH
            //上ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Up) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnUp = true; }
            //下ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Down) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnDown = true; }
            //左ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Left) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnLeft = true; }
            //右ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Right) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnRight = true; }


            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.PD_L_UP) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtn_PD_L_Up = true; }
            //下ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.PD_L_DOWN) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtn_PD_L_Down = true; }
            //左ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.PD_L_LEFT) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtn_PD_L_Left = true; }
            //右ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.PD_L_RIGHT) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtn_PD_L_Right = true; }


            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.PD_R_UP) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtn_PD_R_Up = true; }
            //下ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.PD_R_DOWN) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtn_PD_R_Down = true; }
            //左ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.PD_R_LEFT) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtn_PD_R_Left = true; }
            //右ボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.PD_R_RIGHT) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtn_PD_R_Right = true; }


            //Aボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.A) == SwitchButtonClickManager.KeyStats.Down)
            { 
                m_IsTriggerBtnA = true;
#if UNITY_EDITOR
                if (Time.frameCount % 10 == 0) // Log every 10 frames to avoid spam
                {
                    Debug.Log("InputManager: BTN.A trigger detected from SwitchButtonClickManager!");
                }
#endif
            }
            //Bボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.B) == SwitchButtonClickManager.KeyStats.Down)
            { 
                m_IsTriggerBtnB = true;
#if UNITY_EDITOR
                if (Time.frameCount % 10 == 0)
                {
                    Debug.Log("InputManager: BTN.B trigger detected from SwitchButtonClickManager!");
                }
#endif
            }
            //Xボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.X) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnX = true; }
            //Yボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Y) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnY = true; }
            //Lボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.L) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnL = true; }
            //Rボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.R) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnR = true; }
            //STARTボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Start) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnStart = true; }
            //SELECTボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Select) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnSelect = true; }

            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.SL) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnSL = true; }
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.SR) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnSR = true; }
#endif
        }

        int m_IndexTriggerDataf = -1;
        private void CreateTriggerDataByLog()
        {
            Applet_MODE current_Mode = Globals.applet_Mode;

            //処理するかどうか
            if ((int)m_IndexTriggerData >= m_CaptureDataTrigger.Count)
            { CreateTriggerDataNormal(); return; }
            if (m_IndexTriggerDataf == (int)m_IndexTriggerData && false)
            {
                return;
            }
            m_IndexTriggerDataf++; //20171206
                                   //ボタンデータを作る
            string data = m_CaptureDataTrigger[m_IndexTriggerDataf];
            if (data.Contains("UP")) { m_IsTriggerBtnUp = true; }
            if (data.Contains("DOWN")) { m_IsTriggerBtnDown = true; }
            if (data.Contains("LEFT")) { m_IsTriggerBtnLeft = true; }
            if (data.Contains("RIGHT")) { m_IsTriggerBtnRight = true; }

            if (data.Contains("PD_L_UP")) { m_IsTriggerBtn_PD_L_Up = true; }
            if (data.Contains("PD_L_DOWN")) { m_IsTriggerBtn_PD_L_Down = true; }
            if (data.Contains("PD_L_LEFT")) { m_IsTriggerBtn_PD_L_Left = true; }
            if (data.Contains("PD_L_RIGHT")) { m_IsTriggerBtn_PD_L_Right = true; }

            if (data.Contains("PD_R_UP")) { m_IsTriggerBtn_PD_R_Up = true; }
            if (data.Contains("PD_R_DOWN")) { m_IsTriggerBtn_PD_R_Down = true; }
            if (data.Contains("PD_R_LEFT")) { m_IsTriggerBtn_PD_R_Left = true; }
            if (data.Contains("PD_R_RIGHT")) { m_IsTriggerBtn_PD_R_Right = true; }

            if (data.Contains("A")) { m_IsTriggerBtnA = true; }
            if (data.Contains("B")) { m_IsTriggerBtnB = true; }
            if (data.Contains("X")) { m_IsTriggerBtnX = true; }
            if (data.Contains("Y")) { m_IsTriggerBtnY = true; }
            if (data.Contains("SL")) { m_IsTriggerBtnSL = true; }
            if (data.Contains("SR")) { m_IsTriggerBtnSR = true; }

            //m_IndexTriggerDataf = (int)m_IndexTriggerData; //20171206

            //インデックスを進める
            m_IndexTriggerData += Time.deltaTime / stepdelay;
#if UNITY_EDITOR || UNITY_STANDALONE_WIN || UNITY_SWITCH

            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.L) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnL = true; }
            //Rボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.R) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnR = true; }
            //STARTボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Start) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnStart = true; }
            //SELECTボタン
            if (SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Select) == SwitchButtonClickManager.KeyStats.Down)
            { m_IsTriggerBtnSelect = true; }
#elif UNITY_PSP2
        if (Input.GetKeyDown(KeyCode.JoystickButton6))  { m_IsTriggerBtnSelect   = true; }
        if (Input.GetKeyDown(KeyCode.JoystickButton7))  { m_IsTriggerBtnStart    = true; }
#endif
        }

        public bool IsHold(BTN btn)
        {
            //上ボタン
            if (btn == BTN.UP) { if (m_IsHoldBtnUp == true) { return true; } }
            //下ボタン
            if (btn == BTN.DOWN) { if (m_IsHoldBtnDown == true) { return true; } }
            //左ボタン
            if (btn == BTN.LEFT) { if (m_IsHoldBtnLeft == true) { return true; } }
            //右ボタン
            if (btn == BTN.RIGHT) { if (m_IsHoldBtnRight == true) { return true; } }

            //上ボタン
            if (btn == BTN.PD_L_UP) { if (m_IsHoldBtn_PD_L_Up == true) { return true; } }
            //下ボタン
            if (btn == BTN.PD_L_DOWN) { if (m_IsHoldBtn_PD_L_Down == true) { return true; } }
            //左ボタン
            if (btn == BTN.PD_L_LEFT) { if (m_IsHoldBtn_PD_L_Left == true) { return true; } }
            //右ボタン
            if (btn == BTN.PD_L_RIGHT) { if (m_IsHoldBtn_PD_L_Right == true) { return true; } }


            //上ボタン
            if (btn == BTN.PD_R_UP) { if (m_IsHoldBtn_PD_R_Up == true) { return true; } }
            //下ボタン
            if (btn == BTN.PD_R_DOWN) { if (m_IsHoldBtn_PD_R_Down == true) { return true; } }
            //左ボタン
            if (btn == BTN.PD_R_LEFT) { if (m_IsHoldBtn_PD_R_Left == true) { return true; } }
            //右ボタン
            if (btn == BTN.PD_R_RIGHT) { if (m_IsHoldBtn_PD_R_Right == true) { return true; } }

            //Aボタン(Xキー)
            if (btn == BTN.A) { if (m_IsHoldBtnA == true) { return true; } }
            //Bボタン(Zキー)
            if (btn == BTN.B) { if (m_IsHoldBtnB == true) { return true; } }
            //Xボタン(Sキー)
            if (btn == BTN.X) { if (m_IsHoldBtnX == true) { return true; } }
            //Yボタン(Aキー)
            if (btn == BTN.Y) { if (m_IsHoldBtnY == true) { return true; } }
            //Lボタン(Qキー)
            if (btn == BTN.L) { if (m_IsHoldBtnL == true) { return true; } }
            //Rボタン(Wキー)
            if (btn == BTN.R) { if (m_IsHoldBtnR == true) { return true; } }
            //STARTボタン(Eキー)
            if (btn == BTN.START) { if (m_IsHoldBtnStart == true) { return true; } }
            //SELECTボタン(Rキー)
            if (btn == BTN.SELECT) { if (m_IsHoldBtnSelect == true) { return true; } }

            if (btn == BTN.SL) { if (m_IsHoldBtnSL == true) { return true; } }
            if (btn == BTN.SR) { if (m_IsHoldBtnSR == true) { return true; } }

            //エディタかウインドウズのみ
#if UNITY_EDITOR || UNITY_STANDALONE_WIN
            //デバッグボタン
            if (btn == BTN.DEBUG)
            {
                if (Input.GetKey(KeyCode.P))
                { return true; }
            }
            //デバッグボタン
            if (btn == BTN.DEBUG2)
            {
                if (Input.GetKey(KeyCode.O))
                { return true; }
            }
            //デバッグボタン
            if (btn == BTN.DEBUG3)
            {
                if (Input.GetKey(KeyCode.I))
                { return true; }
            }
#endif
            return false;
        }

        public bool IsTrigger(BTN btn)
        {
            //上ボタン
            if (btn == BTN.UP) { if (m_IsTriggerBtnUp == true) { return true; } }
            //下ボタン
            if (btn == BTN.DOWN) { if (m_IsTriggerBtnDown == true) { return true; } }
            //左ボタン
            if (btn == BTN.LEFT) { if (m_IsTriggerBtnLeft == true) { return true; } }
            //右ボタン
            if (btn == BTN.RIGHT) { if (m_IsTriggerBtnRight == true) { return true; } }

            //上ボタン
            if (btn == BTN.PD_L_UP) { if (m_IsTriggerBtn_PD_L_Up == true) { return true; } }
            //下ボタン
            if (btn == BTN.PD_L_DOWN) { if (m_IsTriggerBtn_PD_L_Down == true) { return true; } }
            //左ボタン
            if (btn == BTN.PD_L_LEFT) { if (m_IsTriggerBtn_PD_L_Left == true) { return true; } }
            //右ボタン
            if (btn == BTN.PD_L_RIGHT) { if (m_IsTriggerBtn_PD_L_Right == true) { return true; } }

            //上ボタン
            if (btn == BTN.PD_R_UP) { if (m_IsTriggerBtn_PD_R_Up == true) { return true; } }
            //下ボタン
            if (btn == BTN.PD_R_DOWN) { if (m_IsTriggerBtn_PD_R_Down == true) { return true; } }
            //左ボタン
            if (btn == BTN.PD_R_LEFT) { if (m_IsTriggerBtn_PD_R_Left == true) { return true; } }
            //右ボタン
            if (btn == BTN.PD_R_RIGHT) { if (m_IsTriggerBtn_PD_R_Right == true) { return true; } }

            //Aボタン(Xキー)
            if (btn == BTN.A) { if (m_IsTriggerBtnA == true) { return true; } }
            //Bボタン(Zキー)
            if (btn == BTN.B) { if (m_IsTriggerBtnB == true) { return true; } }
            //Xボタン(Sキー)
            if (btn == BTN.X) { if (m_IsTriggerBtnX == true) { return true; } }
            //Yボタン(Aキー)
            if (btn == BTN.Y) { if (m_IsTriggerBtnY == true) { return true; } }
            //Lボタン(Qキー)
            if (btn == BTN.L) { if (m_IsTriggerBtnL == true) { return true; } }
            //Rボタン(Wキー)
            if (btn == BTN.R) { if (m_IsTriggerBtnR == true) { return true; } }
            //STARTボタン(Eキー)
            if (btn == BTN.START) { if (m_IsTriggerBtnStart == true) { return true; } }
            //SELECTボタン(Rキー)
            if (btn == BTN.SELECT) { if (m_IsTriggerBtnSelect == true) { return true; } }

            if (btn == BTN.SL) { if (m_IsTriggerBtnSL == true) { return true; } }
            if (btn == BTN.SR) { if (m_IsTriggerBtnSR == true) { return true; } }

            //エディタかウインドウズのみ
#if UNITY_EDITOR || UNITY_STANDALONE_WIN
            //デバッグボタン
            if (btn == BTN.DEBUG)
            {
                if (Input.GetKeyDown(KeyCode.P))
                { return true; }
            }
            //デバッグボタン
            if (btn == BTN.DEBUG2)
            {
                if (Input.GetKeyDown(KeyCode.O))
                { return true; }
            }
            //デバッグボタン
            if (btn == BTN.DEBUG3)
            {
                if (Input.GetKeyDown(KeyCode.I))
                { return true; }
            }
#endif
            return false;
        }

    }
}