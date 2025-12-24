using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using nn.hid;
namespace IgoGame
{
    public enum KEYS : int
    {
        A = 1 << 1,
        B = 1 << 2,
        X = 1 << 3,
        Y = 1 << 4,
        LEFT = 1 << 5,
        RIGHT = 1 << 6,
        UP = 1 << 7,
        DOWN = 1 << 8,
        L = 1 << 9,
        R = 1 << 10,
        PLUS = 1 << 11,
        MINUS = 1 << 12,

    }

    public abstract class KeyEventHandler : MonoBehaviour
    {

        protected class KeyHandler
        {
            private KEYS[] m_keys = new KEYS[]
            {
        KEYS.A,
        KEYS.B,
        KEYS.X,
        KEYS.Y,
        KEYS.LEFT,
        KEYS.RIGHT,
        KEYS.UP,
        KEYS.DOWN,
        KEYS.L,
        KEYS.R,
        KEYS.PLUS,
        KEYS.MINUS
            };

            private KeyEventHandler m_parent = null;
            private Dictionary<KEYS, BTN[]>[] m_mapSwitchBtns = new Dictionary<KEYS, BTN[]>[2];
            private Dictionary<KEYS, KeyCode> m_mapWindowBtns;

            private int m_nControllerMode; // 1: 1P, 2: 2P

            public void SetParent(KeyEventHandler parent)
            {
                m_parent = parent;
            }
            public KeyEventHandler GetParent()
            {
                return m_parent;
            }

            //  mode : 1: 1P, 2: 2P
            public void SetControllerMode(int mode)
            {
                m_nControllerMode = mode;

                if (m_nControllerMode == 1)
                {
                    m_mapSwitchBtns[0] = new Dictionary<KEYS, BTN[]>();
                    m_mapSwitchBtns[0].Add(KEYS.A, new BTN[] { BTN.A });
                    m_mapSwitchBtns[0].Add(KEYS.B, new BTN[] { BTN.B });
                    m_mapSwitchBtns[0].Add(KEYS.X, new BTN[] { BTN.X });
                    m_mapSwitchBtns[0].Add(KEYS.Y, new BTN[] { BTN.Y });
                    m_mapSwitchBtns[0].Add(KEYS.UP, new BTN[] { BTN.UP, BTN.PD_L_UP, BTN.PD_R_UP });
                    m_mapSwitchBtns[0].Add(KEYS.DOWN, new BTN[] { BTN.DOWN, BTN.PD_L_DOWN, BTN.PD_R_DOWN });
                    m_mapSwitchBtns[0].Add(KEYS.LEFT, new BTN[] { BTN.LEFT, BTN.PD_L_LEFT, BTN.PD_R_LEFT });
                    m_mapSwitchBtns[0].Add(KEYS.RIGHT, new BTN[] { BTN.RIGHT, BTN.PD_L_RIGHT, BTN.PD_R_RIGHT });
                    m_mapSwitchBtns[0].Add(KEYS.L, new BTN[] { BTN.L });
                    m_mapSwitchBtns[0].Add(KEYS.R, new BTN[] { BTN.R });
                    m_mapSwitchBtns[0].Add(KEYS.PLUS, new BTN[] { BTN.START });
                    m_mapSwitchBtns[0].Add(KEYS.MINUS, new BTN[] { BTN.SELECT });
                }
                else if (m_nControllerMode == 2)
                {
                    NpadId[] id2P = { NpadId.No1, NpadId.No2 };
                    NpadId npadId_1 = id2P[0];
                    NpadStyle npadStyle_1 = Npad.GetStyleSet(npadId_1);
                    NpadId npadId_2 = id2P[1];
                    NpadStyle npadStyle_2 = Npad.GetStyleSet(npadId_2);
                    if (npadStyle_1 == NpadStyle.FullKey || npadStyle_1 == NpadStyle.JoyDual)
                    {
                        m_mapSwitchBtns[0] = new Dictionary<KEYS, BTN[]>();
                        m_mapSwitchBtns[0].Add(KEYS.A, new BTN[] { BTN.A });
                        m_mapSwitchBtns[0].Add(KEYS.B, new BTN[] { BTN.B });
                        m_mapSwitchBtns[0].Add(KEYS.X, new BTN[] { BTN.X });
                        m_mapSwitchBtns[0].Add(KEYS.Y, new BTN[] { BTN.Y });
                        m_mapSwitchBtns[0].Add(KEYS.UP, new BTN[] { BTN.UP, BTN.PD_L_UP, BTN.PD_R_UP });
                        m_mapSwitchBtns[0].Add(KEYS.DOWN, new BTN[] { BTN.DOWN, BTN.PD_L_DOWN, BTN.PD_R_DOWN });
                        m_mapSwitchBtns[0].Add(KEYS.LEFT, new BTN[] { BTN.LEFT, BTN.PD_L_LEFT, BTN.PD_R_LEFT });
                        m_mapSwitchBtns[0].Add(KEYS.RIGHT, new BTN[] { BTN.RIGHT, BTN.PD_L_RIGHT, BTN.PD_R_RIGHT });
                        m_mapSwitchBtns[0].Add(KEYS.L, new BTN[] { BTN.L });
                        m_mapSwitchBtns[0].Add(KEYS.R, new BTN[] { BTN.R });
                        m_mapSwitchBtns[0].Add(KEYS.PLUS, new BTN[] { BTN.START });
                        m_mapSwitchBtns[0].Add(KEYS.MINUS, new BTN[] { BTN.SELECT });
                    }
                    else if (npadStyle_1 == NpadStyle.JoyLeft || npadStyle_1 == NpadStyle.JoyRight)
                    {
                        m_mapSwitchBtns[0] = new Dictionary<KEYS, BTN[]>();
                        m_mapSwitchBtns[0].Add(KEYS.A, new BTN[] { BTN.DOWN });
                        m_mapSwitchBtns[0].Add(KEYS.B, new BTN[] { BTN.LEFT });
                        m_mapSwitchBtns[0].Add(KEYS.X, new BTN[] { BTN.RIGHT });
                        m_mapSwitchBtns[0].Add(KEYS.Y, new BTN[] { BTN.UP });
                        m_mapSwitchBtns[0].Add(KEYS.UP, new BTN[] { BTN.PD_L_RIGHT });
                        m_mapSwitchBtns[0].Add(KEYS.DOWN, new BTN[] { BTN.PD_L_LEFT });
                        m_mapSwitchBtns[0].Add(KEYS.LEFT, new BTN[] { BTN.PD_L_UP });
                        m_mapSwitchBtns[0].Add(KEYS.RIGHT, new BTN[] { BTN.PD_L_DOWN });
                        m_mapSwitchBtns[0].Add(KEYS.L, new BTN[] { BTN.SL });
                        m_mapSwitchBtns[0].Add(KEYS.R, new BTN[] { BTN.SR });
                        m_mapSwitchBtns[0].Add(KEYS.PLUS, new BTN[] { BTN.START });
                        m_mapSwitchBtns[0].Add(KEYS.MINUS, new BTN[] { BTN.SELECT });
                    }
                    if (npadStyle_2 == NpadStyle.FullKey || npadStyle_2 == NpadStyle.JoyDual)
                    {
                        m_mapSwitchBtns[1] = new Dictionary<KEYS, BTN[]>();
                        m_mapSwitchBtns[1].Add(KEYS.A, new BTN[] { BTN.A });
                        m_mapSwitchBtns[1].Add(KEYS.B, new BTN[] { BTN.B });
                        m_mapSwitchBtns[1].Add(KEYS.X, new BTN[] { BTN.X });
                        m_mapSwitchBtns[1].Add(KEYS.Y, new BTN[] { BTN.Y });
                        m_mapSwitchBtns[1].Add(KEYS.UP, new BTN[] { BTN.UP, BTN.PD_L_UP, BTN.PD_R_UP });
                        m_mapSwitchBtns[1].Add(KEYS.DOWN, new BTN[] { BTN.DOWN, BTN.PD_L_DOWN, BTN.PD_R_DOWN });
                        m_mapSwitchBtns[1].Add(KEYS.LEFT, new BTN[] { BTN.LEFT, BTN.PD_L_LEFT, BTN.PD_R_LEFT });
                        m_mapSwitchBtns[1].Add(KEYS.RIGHT, new BTN[] { BTN.RIGHT, BTN.PD_L_RIGHT, BTN.PD_R_RIGHT });
                        m_mapSwitchBtns[1].Add(KEYS.L, new BTN[] { BTN.L });
                        m_mapSwitchBtns[1].Add(KEYS.R, new BTN[] { BTN.R });
                        m_mapSwitchBtns[1].Add(KEYS.PLUS, new BTN[] { BTN.START });
                        m_mapSwitchBtns[1].Add(KEYS.MINUS, new BTN[] { BTN.SELECT });
                    }
                    else if (npadStyle_2 == NpadStyle.JoyLeft || npadStyle_2 == NpadStyle.JoyRight)
                    {
                        m_mapSwitchBtns[1] = new Dictionary<KEYS, BTN[]>();
                        m_mapSwitchBtns[1].Add(KEYS.A, new BTN[] { BTN.X });
                        m_mapSwitchBtns[1].Add(KEYS.B, new BTN[] { BTN.A });
                        m_mapSwitchBtns[1].Add(KEYS.X, new BTN[] { BTN.Y });
                        m_mapSwitchBtns[1].Add(KEYS.Y, new BTN[] { BTN.B });
                        m_mapSwitchBtns[1].Add(KEYS.UP, new BTN[] { BTN.PD_R_LEFT });
                        m_mapSwitchBtns[1].Add(KEYS.DOWN, new BTN[] { BTN.PD_R_RIGHT });
                        m_mapSwitchBtns[1].Add(KEYS.LEFT, new BTN[] { BTN.PD_R_DOWN });
                        m_mapSwitchBtns[1].Add(KEYS.RIGHT, new BTN[] { BTN.PD_R_UP });
                        m_mapSwitchBtns[1].Add(KEYS.L, new BTN[] { BTN.SL });
                        m_mapSwitchBtns[1].Add(KEYS.R, new BTN[] { BTN.SR });
                        m_mapSwitchBtns[1].Add(KEYS.PLUS, new BTN[] { BTN.START });
                        m_mapSwitchBtns[1].Add(KEYS.MINUS, new BTN[] { BTN.SELECT });
                    }
                }

                m_mapWindowBtns = new Dictionary<KEYS, KeyCode>();
                m_mapWindowBtns.Add(KEYS.A, KeyCode.A);
                m_mapWindowBtns.Add(KEYS.B, KeyCode.B);
                m_mapWindowBtns.Add(KEYS.X, KeyCode.X);
                m_mapWindowBtns.Add(KEYS.Y, KeyCode.Y);
                m_mapWindowBtns.Add(KEYS.UP, KeyCode.UpArrow);
                m_mapWindowBtns.Add(KEYS.DOWN, KeyCode.DownArrow);
                m_mapWindowBtns.Add(KEYS.LEFT, KeyCode.LeftArrow);
                m_mapWindowBtns.Add(KEYS.RIGHT, KeyCode.RightArrow);
                m_mapWindowBtns.Add(KEYS.L, KeyCode.PageUp);
                m_mapWindowBtns.Add(KEYS.R, KeyCode.PageDown);
                m_mapWindowBtns.Add(KEYS.PLUS, KeyCode.Plus);
                m_mapWindowBtns.Add(KEYS.MINUS, KeyCode.Minus);

                // InputManager.Instance.Create();
            }

            public void CheckKeyEvent()
            {
#if UNITY_EDITOR
#elif UNITY_SWITCH
        InputManager.Instance.Create();
#endif
                for (int i = 0; i < m_keys.Length; i++)
                {
                    if (m_parent == null)
                        return;

                    if (IsKeyPressed(m_keys[i], 1))
                        m_parent.OnKeyPress(m_keys[i], 1);
                    if (IsKeyHold(m_keys[i], 1))
                        m_parent.OnKeyHold(m_keys[i], 1);

                    if (m_nControllerMode == 2)
                    {
                        NpadId[] id2P = { NpadId.No1, NpadId.No2 };
                        NpadId npadId_1 = id2P[0];
                        NpadStyle npadStyle_1 = Npad.GetStyleSet(npadId_1);
                        NpadId npadId_2 = id2P[1];
                        NpadStyle npadStyle_2 = Npad.GetStyleSet(npadId_2);
                        if (npadStyle_1 != NpadStyle.FullKey && npadStyle_2 != NpadStyle.FullKey)//프로콘트롤을 리용하지 않을떄
                        {
                            if (IsKeyPressed(m_keys[i], 2))
                                m_parent.OnKeyPress(m_keys[i], 2);
                            if (IsKeyHold(m_keys[i], 2))
                                m_parent.OnKeyHold(m_keys[i], 2);
                        }
                    }
                    
                }
            }

            private bool IsKeyPressed(KEYS key, int nControllerID)
            {
#if UNITY_EDITOR
                // Safety check: ensure m_mapWindowBtns is initialized
                if (m_mapWindowBtns == null || !m_mapWindowBtns.ContainsKey(key))
                    return false;
                
                // Special handling for PLUS key - KeyCode.Plus doesn't work reliably in Unity
                if (key == KEYS.PLUS)
                {
                    // Check for keypad plus or equals key (which produces '+' with Shift)
                    if (Input.GetKeyDown(KeyCode.KeypadPlus) || Input.GetKeyDown(KeyCode.Equals))
                        return true;
                }
                
                KeyCode keyCode = m_mapWindowBtns[key];
                if (Input.GetKeyDown(keyCode))
                    return true;
#elif UNITY_SWITCH
        int nIdx = nControllerID - 1;
        if (nIdx < 0)
            nIdx = 0;
        if (nIdx > 1)
            nIdx = 1;
        BTN[] btns = m_mapSwitchBtns[nIdx][key];
        if (btns == null)
            return false;

        for (int i = 0; i < btns.Length; i++)
        {
            if (InputManager.Instance.IsTrigger(btns[i]))
                {
                return true;
                }
        }
#endif
                return false;
            }
            private bool IsKeyHold(KEYS key, int nControllerID)
            {
#if UNITY_EDITOR
                // Safety check: ensure m_mapWindowBtns is initialized
                if (m_mapWindowBtns == null || !m_mapWindowBtns.ContainsKey(key))
                    return false;
                
                // Special handling for PLUS key - KeyCode.Plus doesn't work reliably in Unity
                if (key == KEYS.PLUS)
                {
                    // Check for keypad plus or equals key (which produces '+' with Shift)
                    if (Input.GetKey(KeyCode.KeypadPlus) || Input.GetKey(KeyCode.Equals))
                        return true;
                }
                
                KeyCode keyCode = m_mapWindowBtns[key];
                if (Input.GetKey(keyCode))
                    return true;
#elif UNITY_SWITCH
        int nIdx = nControllerID - 1;
        if (nIdx < 0)
            nIdx = 0;
        if (nIdx > 1)
            nIdx = 1;
        BTN[] btns = m_mapSwitchBtns[nIdx][key];
        if (btns == null)
            return false;

        for (int i = 0; i < btns.Length; i++)
        {
            if (InputManager.Instance.IsHold(btns[i]))
                return true;
        }
#endif
                return false;
            }
        }

        private static KeyHandler m_handler = new KeyHandler();


        public void SetControllerMode(int mode)
        {
#if UNITY_EDITOR
#elif UNITY_SWITCH
        InputManager.Instance.Create();
#endif
            //        KeyEventHandler parent_Prev = m_handler.GetParent();
            //        if (parent_Prev != this && parent_Prev != null && this != null)
            //            Debug.Log("Window changed from" + parent_Prev.ToString() + " to " + this.ToString());

            m_handler.SetControllerMode(mode);
        }

        public void CheckKeyEvent()
        {
            m_handler.SetParent(this);
            m_handler.CheckKeyEvent();

        }


        public void OnKeyDown(KEYS key, int nController) { }
        public abstract void OnKeyPress(KEYS key, int nController);
        public abstract void OnKeyHold(KEYS key, int nController);
        public void OnKeyUp(KEYS key, int nController) { }
    }
}