#define SwitchDev

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
#if (UNITY_SWITCH && !UNITY_EDITOR) || SwitchDev
using nn.hid;
#endif
using GlobalInfo;

namespace IgoGame
{
    public class SwitchButtonClickManager : MonoBehaviour
    {

        static private SwitchButtonClickManager me;

        static public void Create()
        {
            if (me == null)
            {
                new GameObject("SwitchButtonClickManager", new System.Type[] { typeof(SwitchButtonClickManager) });
            }
            else
            {
            }
        }

        void Awake()
        {
            me = this;
            Debug.Log("SwitchButtonClickManager: Awake() called");
        }

        internal static void runfunction(object v)
        {
            throw new NotImplementedException();
        }

        public enum InputKeyType
        {
            Right, Down, Up, Left, A, B, X, Y, L, R, Start, Select, SL, SR, PD_L_UP, PD_L_DOWN, PD_L_LEFT, PD_L_RIGHT, PD_R_UP, PD_R_DOWN, PD_R_LEFT, PD_R_RIGHT
        }

#if UNITY_EDITOR
    private Dictionary<KeyCode, InputKeyType> keyMap;
    private static Dictionary<InputKeyType, KeyStats> keystatus = new Dictionary<InputKeyType, KeyStats>();
    private static Dictionary<InputKeyType, KeyStats> keystatus_Mode2 = new Dictionary<InputKeyType, KeyStats>();
#else
        private nn.hid.NpadId m_NpadId = nn.hid.NpadId.No8;
        private nn.hid.NpadStyle m_NpadStyle = nn.hid.NpadStyle.None;
        private NpadState npadState = new NpadState();
        private static Dictionary<InputKeyType, KeyStats> keystatus = new Dictionary<InputKeyType, KeyStats>();

        private static Dictionary<InputKeyType, KeyStats> keystatus_Mode2 = new Dictionary<InputKeyType, KeyStats>();

        private int[] m_nPreviousKeys = new int[2] { 0, 0 };
        private int[] m_nPressedKeys = new int[2] { 0, 0 };
        private int savedButtonFlag = 0;
        private int newButtonFlag = 0;
        private int savedButtonFlag_mode2 = 0;
        private int newButtonFlag_mode2 = 0;

        private Dictionary<int, Dictionary<nn.hid.NpadButton, InputKeyType>> keyMapLayout;
        private Dictionary<nn.hid.NpadButton, InputKeyType> GetCurrntKeyLayout
        {
            get
            {
                return keyMapLayout[((int)m_NpadStyle << 7 | (int)m_NpadId)];
            }
        }
#endif
        public enum KeyStats
        {
            None,
            Down,
            Hold,
            Up,
        }

        public static KeyStats GetKey(InputKeyType key)
        {
            if (Globals.applet_Mode == Applet_MODE.One_Mode)
            {
                if (keystatus.ContainsKey(key))
                {
                    return keystatus[key];
                }
                return KeyStats.None;
            }
            else
            {
                if (keystatus_Mode2.ContainsKey(key))
                {
                    return keystatus_Mode2[key];
                }
                return KeyStats.None;
            }
        }
        public enum KeyBoard
        {
            none = -1,
            left = 0,
            right = 1,
        }

        public static void SetKey(InputKeyType key, KeyStats stats)
        {
            if (Globals.applet_Mode == Applet_MODE.One_Mode)
            {
                if (keystatus.ContainsKey(key) == false)
                {
                    keystatus.Add(key, stats);
                }
                else
                {
                    keystatus[key] = stats;
                }
            }
            else
            {
                if (keystatus_Mode2.ContainsKey(key) == false)
                {
                    keystatus_Mode2.Add(key, stats);
                }
                else
                {
                    keystatus_Mode2[key] = stats;
                }
            }
        }
        public static bool isKey(InputKeyType key)
        {
            if (Globals.applet_Mode == Applet_MODE.One_Mode)
            {
                if (keystatus.ContainsKey(key))
                {
                    return keystatus[key] == KeyStats.Down || keystatus[key] == KeyStats.Hold;
                }
                return false;
            }
            else
            {
                if (keystatus_Mode2.ContainsKey(key))
                {
                    return keystatus_Mode2[key] == KeyStats.Down || keystatus_Mode2[key] == KeyStats.Hold;
                }
                return false;
            }
        }
        void Start()
        {
#if UNITY_EDITOR
        keyMap = new Dictionary<KeyCode, InputKeyType>();
        keyMap.Add(KeyCode.UpArrow, InputKeyType.Up);
        keyMap.Add(KeyCode.DownArrow, InputKeyType.Down);
        keyMap.Add(KeyCode.LeftArrow, InputKeyType.Left);
        keyMap.Add(KeyCode.RightArrow, InputKeyType.Right);
        keyMap.Add(KeyCode.D, InputKeyType.A);
        keyMap.Add(KeyCode.S, InputKeyType.B);
        keyMap.Add(KeyCode.W, InputKeyType.X);
        keyMap.Add(KeyCode.A, InputKeyType.Y);
        keyMap.Add(KeyCode.Q, InputKeyType.L);
        keyMap.Add(KeyCode.E, InputKeyType.R);
        keyMap.Add(KeyCode.Z, InputKeyType.Start);
        keyMap.Add(KeyCode.C, InputKeyType.Select);
#else

            //nn.hid.Npad.SetSupportedStyleSet(nn.hid.NpadStyle.Handheld | nn.hid.NpadStyle.JoyDual | NpadStyle.FullKey);
            //nn.hid.NpadId[] npadIds = { nn.hid.NpadId.Handheld ,nn.hid.NpadId.No1 };
            //nn.hid.Npad.SetSupportedIdType(npadIds);
            //nn.hid.NpadJoy.SetHoldType(nn.hid.NpadJoyHoldType.Horizontal);
            //nn.hid.NpadJoy.SetHandheldActivationMode(nn.hid.NpadHandheldActivationMode.Dual);

            keyMapLayout = new Dictionary<int, Dictionary<nn.hid.NpadButton, InputKeyType>>();
            Dictionary<nn.hid.NpadButton, InputKeyType> joyHandHeld = new Dictionary<nn.hid.NpadButton, InputKeyType>();

            joyHandHeld.Add(nn.hid.NpadButton.A, InputKeyType.A);
            joyHandHeld.Add(nn.hid.NpadButton.B, InputKeyType.B);
            joyHandHeld.Add(nn.hid.NpadButton.X, InputKeyType.X);
            joyHandHeld.Add(nn.hid.NpadButton.Y, InputKeyType.Y);

            joyHandHeld.Add(nn.hid.NpadButton.L, InputKeyType.L);
            joyHandHeld.Add(nn.hid.NpadButton.R, InputKeyType.R);
            joyHandHeld.Add(nn.hid.NpadButton.Plus, InputKeyType.Start);
            joyHandHeld.Add(nn.hid.NpadButton.Minus, InputKeyType.Select);

            joyHandHeld.Add(nn.hid.NpadButton.StickLUp, InputKeyType.PD_L_UP);
            joyHandHeld.Add(nn.hid.NpadButton.StickLDown, InputKeyType.PD_L_DOWN);
            joyHandHeld.Add(nn.hid.NpadButton.StickLLeft, InputKeyType.PD_L_LEFT);
            joyHandHeld.Add(nn.hid.NpadButton.StickLRight, InputKeyType.PD_L_RIGHT);

            joyHandHeld.Add(nn.hid.NpadButton.StickRUp, InputKeyType.PD_R_UP);
            joyHandHeld.Add(nn.hid.NpadButton.StickRDown, InputKeyType.PD_R_DOWN);
            joyHandHeld.Add(nn.hid.NpadButton.StickRLeft, InputKeyType.PD_R_LEFT);
            joyHandHeld.Add(nn.hid.NpadButton.StickRRight, InputKeyType.PD_R_RIGHT);

            joyHandHeld.Add(nn.hid.NpadButton.Up, InputKeyType.Up);
            joyHandHeld.Add(nn.hid.NpadButton.Down, InputKeyType.Down);
            joyHandHeld.Add(nn.hid.NpadButton.Left, InputKeyType.Left);
            joyHandHeld.Add(nn.hid.NpadButton.Right, InputKeyType.Right);

            joyHandHeld.Add(nn.hid.NpadButton.LeftSL, InputKeyType.SL);
            joyHandHeld.Add(nn.hid.NpadButton.LeftSR, InputKeyType.SR);

            joyHandHeld.Add(nn.hid.NpadButton.RightSL, InputKeyType.SL);
            joyHandHeld.Add(nn.hid.NpadButton.RightSR, InputKeyType.SR);

            
            Dictionary<nn.hid.NpadButton, InputKeyType> No1_JoyOnlyLeft = new Dictionary<nn.hid.NpadButton, InputKeyType>();
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.L, InputKeyType.L);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.Minus, InputKeyType.Select);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.StickLUp, InputKeyType.PD_L_UP);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.StickLDown, InputKeyType.PD_L_DOWN);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.StickLLeft, InputKeyType.PD_L_LEFT);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.StickLRight, InputKeyType.PD_L_RIGHT);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.Up, InputKeyType.Up);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.Down, InputKeyType.Down);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.Left, InputKeyType.Left);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.Right, InputKeyType.Right);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.LeftSL, InputKeyType.SL);
            No1_JoyOnlyLeft.Add(nn.hid.NpadButton.LeftSR, InputKeyType.SR);
            Dictionary<nn.hid.NpadButton, InputKeyType> No2_JoyOnlyRight = new Dictionary<nn.hid.NpadButton, InputKeyType>();
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.A, InputKeyType.A);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.B, InputKeyType.B);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.X, InputKeyType.X);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.Y, InputKeyType.Y);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.R, InputKeyType.R);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.Plus, InputKeyType.Start);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.StickRUp, InputKeyType.PD_R_UP);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.StickRDown, InputKeyType.PD_R_DOWN);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.StickRLeft, InputKeyType.PD_R_LEFT);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.StickRRight, InputKeyType.PD_R_RIGHT);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.RightSL, InputKeyType.SL);
            No2_JoyOnlyRight.Add(nn.hid.NpadButton.RightSR, InputKeyType.SR);

            Dictionary<nn.hid.NpadButton, InputKeyType> No2_JoyOnlyLeft = new Dictionary<nn.hid.NpadButton, InputKeyType>();
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.L, InputKeyType.L);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.Minus, InputKeyType.Select);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.StickLUp, InputKeyType.PD_R_DOWN);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.StickLDown, InputKeyType.PD_R_UP);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.StickLLeft, InputKeyType.PD_R_RIGHT);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.StickLRight, InputKeyType.PD_R_LEFT);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.Up, InputKeyType.B);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.Down, InputKeyType.X);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.Left, InputKeyType.A);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.Right, InputKeyType.Y);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.LeftSL, InputKeyType.SL);
            No2_JoyOnlyLeft.Add(nn.hid.NpadButton.LeftSR, InputKeyType.SR);
            Dictionary<nn.hid.NpadButton, InputKeyType> No1_JoyOnlyRight = new Dictionary<nn.hid.NpadButton, InputKeyType>();
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.A, InputKeyType.Left);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.B, InputKeyType.Up);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.X, InputKeyType.Down);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.Y, InputKeyType.Right);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.R, InputKeyType.R);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.Plus, InputKeyType.Start);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.StickRUp, InputKeyType.PD_L_DOWN);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.StickRDown, InputKeyType.PD_L_UP);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.StickRLeft, InputKeyType.PD_L_RIGHT);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.StickRRight, InputKeyType.PD_L_LEFT);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.RightSL, InputKeyType.SL);
            No1_JoyOnlyRight.Add(nn.hid.NpadButton.RightSR, InputKeyType.SR);


            keyMapLayout.Add(((int)NpadStyle.Handheld << 7 | (int)NpadId.Handheld), joyHandHeld);
            keyMapLayout.Add(((int)NpadStyle.Handheld << 7 | (int)NpadId.No1), joyHandHeld);

            keyMapLayout.Add(((int)NpadStyle.FullKey << 7 | (int)NpadId.Handheld), joyHandHeld);
            keyMapLayout.Add(((int)NpadStyle.FullKey << 7 | (int)NpadId.No1), joyHandHeld);
            keyMapLayout.Add(((int)NpadStyle.FullKey << 7 | (int)NpadId.No2), joyHandHeld);

            keyMapLayout.Add(((int)NpadStyle.JoyDual << 7 | (int)NpadId.Handheld), joyHandHeld);
            keyMapLayout.Add(((int)NpadStyle.JoyDual << 7 | (int)NpadId.No1), joyHandHeld);
            keyMapLayout.Add(((int)NpadStyle.JoyDual << 7 | (int)NpadId.No2), joyHandHeld);

            keyMapLayout.Add(((int)NpadStyle.JoyLeft << 7 | (int)NpadId.No1), No1_JoyOnlyLeft);
            keyMapLayout.Add(((int)NpadStyle.JoyLeft << 7 | (int)NpadId.No2), No2_JoyOnlyLeft);

            keyMapLayout.Add(((int)NpadStyle.JoyRight << 7 | (int)NpadId.No2), No2_JoyOnlyRight);
            keyMapLayout.Add(((int)NpadStyle.JoyRight << 7 | (int)NpadId.No1), No1_JoyOnlyRight);
#endif
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Time.frameCount == 1)
            {
                Debug.Log("SwitchButtonClickManager: Update() called - keyboard polling active");
            }
#endif
            CheckKey();
        }

        /// <summary>
        /// Public method to force synchronous input polling. 
        /// This ensures input is polled before InputManager reads it, eliminating race conditions.
        /// </summary>
        public static void PollInput()
        {
            if (me != null && me.enabled && me.gameObject.activeInHierarchy)
            {
                me.CheckKey();
            }
        }

        void CheckKey()
        {
#if UNITY_EDITOR
            // Poll keyboard input for Unity Editor
            if (keyMap == null)
            {
                if (Time.frameCount % 60 == 0)
                {
                    Debug.LogWarning("SwitchButtonClickManager: keyMap is null! Keyboard input will not work.");
                }
                return;
            }
            
            // Debug: Log when keys are pressed (every 60 frames to avoid spam)
            bool anyKeyPressed = false;
            InputKeyType pressedKey = InputKeyType.A;
                
            // Improved state machine: Check current input state and transition accordingly
            // This ensures we capture Input.GetKeyDown() reliably
            foreach (var kvp in keyMap)
            {
                InputKeyType inputKey = kvp.Value;
                bool isKeyDown = Input.GetKeyDown(kvp.Key);
                bool isKeyHeld = Input.GetKey(kvp.Key);
                
                KeyStats currentState = KeyStats.None;
                if (keystatus.ContainsKey(inputKey))
                {
                    currentState = keystatus[inputKey];
                }
                
                // State machine transitions
                if (isKeyDown)
                {
                    // Key just pressed - always set to Down
                    SetKey(inputKey, KeyStats.Down);
                    anyKeyPressed = true;
                    pressedKey = inputKey;
                    if (Time.frameCount % 10 == 0) // Log every 10 frames when key is pressed
                    {
                        Debug.Log($"SwitchButtonClickManager: Key pressed! {kvp.Key} -> {inputKey}, KeyStats.Down");
                    }
                }
                else if (isKeyHeld)
                {
                    // Key is held (but not just pressed)
                    if (currentState == KeyStats.Down || currentState == KeyStats.Hold)
                    {
                        // Was down or held, now still held -> Hold
                        SetKey(inputKey, KeyStats.Hold);
                    }
                    else
                    {
                        // Was None/Up but now held (edge case: key was pressed between frames)
                        // Treat as Hold to maintain consistency
                        SetKey(inputKey, KeyStats.Hold);
                    }
                }
                else
                {
                    // Key is not pressed
                    if (currentState == KeyStats.Down || currentState == KeyStats.Hold)
                    {
                        // Was down or held, now released -> Up
                        SetKey(inputKey, KeyStats.Up);
                    }
                    else if (currentState == KeyStats.Up)
                    {
                        // Was up, now still up -> None
                        SetKey(inputKey, KeyStats.None);
                    }
                    else
                    {
                        // Was None, still None
                        SetKey(inputKey, KeyStats.None);
                    }
                }
            }
            
            // Debug logging
            if (Time.frameCount % 60 == 0 && anyKeyPressed)
            {
                Debug.Log($"SwitchButtonClickManager: Keyboard polling active. Last pressed key: {pressedKey}");
            }
            
            return;
#else
            
            NpadId[] id1P = { NpadId.Handheld, NpadId.No1 };
            NpadId[] id2P = { NpadId.No1, NpadId.No2 };
            NpadId[] padIds = id1P;
            bool b2PMode = false;
            if (Globals.applet_Mode == Applet_MODE.Two_Mode)
            {
                padIds = id2P;
                b2PMode = true;
            }

            if(b2PMode)//csc add
            {
                if(!ControllerAppletScript.checkCorrect2PMode())
                {
                    bool bol_value = ControllerAppletScript.ShowControllerSupportApplet(2);
                    if (bol_value)//대국 화면에서 2p콘트롤들이 바뀌였을떄
                    {
                        GameObject gamePanel = GameObject.Find("GamePanel");//csc add
                        if (gamePanel != null)
                        {
                            GamePanelManager gamePanelMgr = gamePanel.GetComponent<GamePanelManager>();
                            if (gamePanelMgr != null)
                            {
                                gamePanelMgr.updateBtnsByControllerMode(Applet_MODE.Two_Mode);//csc add
                            }
                        }
                    }
                    return;
                }
            }
            for (int i = 0; i < padIds.Length; i++)
            {
                NpadStyle style = Npad.GetStyleSet(padIds[i]);
                if (style == NpadStyle.None)//style == NpadStyle.JoyDual
                {
                    m_nPreviousKeys[i] = 0;
                    m_nPressedKeys[i] = 0;
                    if (b2PMode)
                    {
                        bool bol_value = ControllerAppletScript.ShowControllerSupportApplet(2);
                        if (bol_value)
                        {
                            GameObject gamePanel = GameObject.Find("GamePanel");//csc add
                            gamePanel.GetComponent<GamePanelManager>().updateBtnsByControllerMode(Applet_MODE.Two_Mode);//csc add
                        }
                        return;
                    }
                    continue;
                }
                m_NpadId = padIds[i];
                m_NpadStyle = style;

                foreach (NpadButton key in GetCurrntKeyLayout.Keys)
                    SetKey(GetCurrntKeyLayout[key], KeyStats.None);

            }

            for (int i = 0; i < padIds.Length; i++)
            {
                NpadStyle style = Npad.GetStyleSet(padIds[i]);
                if (style == NpadStyle.None)//style == NpadStyle.JoyDual
                {
                    m_nPreviousKeys[i] = 0;
                    m_nPressedKeys[i] = 0;
                    continue;
                }
                m_NpadId = padIds[i];
                m_NpadStyle = style;

                Npad.GetState(ref npadState, m_NpadId, m_NpadStyle);

                m_nPreviousKeys[i] = m_nPressedKeys[i];
                m_nPressedKeys[i] = (int)npadState.buttons;


                foreach (NpadButton key in GetCurrntKeyLayout.Keys)
                {
                    if ((m_nPreviousKeys[i] & (int)key) != 0 && (m_nPressedKeys[i] & (int)key) != 0)
                    {
                        SetKey(GetCurrntKeyLayout[key], KeyStats.Hold);
                    }
                    else if ((m_nPreviousKeys[i] & (int)key) != 0 && (m_nPressedKeys[i] & (int)key) == 0)
                    {
                        SetKey(GetCurrntKeyLayout[key], KeyStats.Up);
                    }
                    else if ((m_nPreviousKeys[i] & (int)key) == 0 && (m_nPressedKeys[i] & (int)key) != 0)
                    {
                        SetKey(GetCurrntKeyLayout[key], KeyStats.Down);
                    }
                    else
                    {
                        //SetKey(GetCurrntKeyLayout[key], KeyStats.None);
                    }
                }
            }
#endif

        }


    }
}