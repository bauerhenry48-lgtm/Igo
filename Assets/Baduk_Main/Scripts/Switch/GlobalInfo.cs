using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

namespace GlobalInfo
{
    //public enum GameState
    //{
    //    None,
    //    First,
    //    Setting,
    //    F2LoadScene,
    //    F2AskScene,
    //    NewGameStart,
    //    ReplayGamestart,
    //    GameDoing,
    //    D2MenuSeleted,
    //    D2MenuAskScene,
    //    E2MenuSelected,
    //    E2MenuAskScene,
    //    F1Scene,
    //    F1Ask,
    //    GameMenuSelected,
    //    ChoiceAnimation,
    //}

    //public enum COM_LEVEL
    //{
    //    LV1 = 1,
    //    LV2,
    //    LV3,
    //    LV4,
    //    LV5,
    //    MAX
    //};

    //public enum GAME_MODE
    //{
    //    ONE = 0,
    //    TWO,
    //};

    //public enum FIRST_PLYER
    //{
    //    P1 = 0,
    //    COM
    //};

    //public enum ANIMATION_MODE
    //{
    //    NO = 1,
    //    SLOW = 2,
    //    FAST = 3,
    //};

    //public enum Applet_MODE
    //{
    //    One_Mode = 1,
    //    Two_Mode = 2,
    //};

//    class _GameSetInfo
//    {
//        public GAME_MODE nGameMode;

//        public COM_LEVEL nComLevel;        //only use in 1P mode

//        // 1 Page	
//        public FIRST_PLYER nSente;
//        public bool bBGM;
//        public bool bSound;
//        public bool bOute;         //only use in 1P mode

//        // 2 Page
//        public bool bNextMove;
//        public bool bPrevMove;
//        public bool bSujidan;
//        public bool bDaisi;            //only use in 1P mode

//        public bool bhandshow;
//        public ANIMATION_MODE nAnimationMode;

//        void Init(GAME_MODE nMode)
//        {
//            nGameMode = nMode;

//            nSente = FIRST_PLYER.P1;
//            bBGM = true;
//            bSound = true;
//            bOute = true;
//            bNextMove = true;
//            bPrevMove = true;
//            bSujidan = true;

//            bhandshow = true;
//            nAnimationMode = ANIMATION_MODE.NO;


//            if (nGameMode == GAME_MODE.ONE)
//            {//if GAME_MODE.ONE

//                nComLevel = COM_LEVEL.LV1;  //only use in 1P mode
//                bDaisi = true;          //only use in 1P mode
//            }
//            else
//            {//if GAME_MODE.TWO
//                nComLevel = COM_LEVEL.LV1;  //no mean
//                bDaisi = false;         //no mean
//            }
//        }

//        public bool Check()
//        {
//            bool bRet = true;

//            if (nComLevel < 0 || COM_LEVEL.MAX <= nComLevel)
//            {
//                bRet = false;
//            }

//            if (nGameMode == GAME_MODE.ONE)
//            {
//                switch (nSente)
//                {
//                    case FIRST_PLYER.P1:
//                    case FIRST_PLYER.COM: break;
//                    default: bRet = false; break;
//                }
//            }
//            else
//            {
//                if (bDaisi)
//                    bRet = false;
//            }

//            return bRet;
//        }
//        public void Adjust()
//        {
//            if (nComLevel < 0 || COM_LEVEL.MAX <= nComLevel)
//            {
//                nComLevel = COM_LEVEL.LV1;
//            }

//            if (nGameMode == GAME_MODE.ONE)
//            {
//                switch (nSente)
//                {
//                    case FIRST_PLYER.P1:
//                    case FIRST_PLYER.COM: break;
//                    default: nSente = FIRST_PLYER.P1; break;
//                }
//            }
//            else
//            {
//                if (bDaisi)
//                    bDaisi = false;
//            }
//        }
//    };


//    public class CGameSetInfo
//    {
//        private GAME_MODE m_nMode;  //GAME_MODE.ONE, GAME_MODE.TWO
//        private _GameSetInfo[] m_info = new _GameSetInfo[2];

//        public CGameSetInfo()
//        {
//            for (int i = 0; i < m_info.Length; i++)
//                m_info[i] = new _GameSetInfo();
//        }


//        public bool Load()
//        {
//#if UNITY_EDITOR
//            if (!PlayerPrefs.HasKey("State_ChoiceAnimationShow_1"))
//            {

//                PlayerPrefs.SetInt("State_Level_1", 1);
//                PlayerPrefs.SetInt("State_Sente_1", 0);
//                PlayerPrefs.SetInt("State_BGMOn_1", 1);
//                PlayerPrefs.SetInt("State_SoundEffectOn_1", 1);
//                PlayerPrefs.SetInt("State_CheckShow_1", 1);
//                PlayerPrefs.SetInt("State_ChoiceWayShow_1", 1);
//                PlayerPrefs.SetInt("State_XYPositionShow_1", 1);
//                PlayerPrefs.SetInt("State_MouseHandShow_1", 1);
//                PlayerPrefs.SetInt("State_ChoiceAnimationShow_1", 1);

//                PlayerPrefs.SetInt("State_Level_2", 1);
//                PlayerPrefs.SetInt("State_Sente_2", 0);
//                PlayerPrefs.SetInt("State_BGMOn_2", 1);
//                PlayerPrefs.SetInt("State_SoundEffectOn_2", 1);
//                PlayerPrefs.SetInt("State_CheckShow_2", 1);
//                PlayerPrefs.SetInt("State_ChoiceWayShow_2", 1);
//                PlayerPrefs.SetInt("State_XYPositionShow_2", 1);
//                PlayerPrefs.SetInt("State_MouseHandShow_2", 1);
//                PlayerPrefs.SetInt("State_ChoiceAnimationShow_2", 1);


//                m_info[0].nComLevel = (COM_LEVEL)PlayerPrefs.GetInt("State_Level_1");
//                m_info[0].nSente = (FIRST_PLYER)(PlayerPrefs.GetInt("State_Sente_1"));
//                m_info[0].bBGM = ChangeInttoBool(PlayerPrefs.GetInt("State_BGMOn_1"));
//                m_info[0].bSound = ChangeInttoBool(PlayerPrefs.GetInt("State_SoundEffectOn_1"));
//                m_info[0].bOute = ChangeInttoBool(PlayerPrefs.GetInt("State_CheckShow_1"));
//                m_info[0].bNextMove = ChangeInttoBool(PlayerPrefs.GetInt("State_ChoiceWayShow_1"));
//                m_info[0].bSujidan = ChangeInttoBool(PlayerPrefs.GetInt("State_XYPositionShow_1"));
//                m_info[0].bhandshow = ChangeInttoBool(PlayerPrefs.GetInt("State_MouseHandShow_1"));
//                m_info[0].nAnimationMode = (ANIMATION_MODE)(PlayerPrefs.GetInt("State_ChoiceAnimationShow_1"));

//                m_info[1].nComLevel = (COM_LEVEL)PlayerPrefs.GetInt("State_Level_2");
//                m_info[1].nSente = (FIRST_PLYER)(PlayerPrefs.GetInt("State_Sente_2"));
//                m_info[1].bBGM = ChangeInttoBool(PlayerPrefs.GetInt("State_BGMOn_2"));
//                m_info[1].bSound = ChangeInttoBool(PlayerPrefs.GetInt("State_SoundEffectOn_2"));
//                m_info[1].bOute = ChangeInttoBool(PlayerPrefs.GetInt("State_CheckShow_2"));
//                m_info[1].bNextMove = ChangeInttoBool(PlayerPrefs.GetInt("State_ChoiceWayShow_2"));
//                m_info[1].bSujidan = ChangeInttoBool(PlayerPrefs.GetInt("State_XYPositionShow_2"));
//                m_info[0].bhandshow = ChangeInttoBool(PlayerPrefs.GetInt("State_MouseHandShow_2"));
//                m_info[1].nAnimationMode = (ANIMATION_MODE)(PlayerPrefs.GetInt("State_ChoiceAnimationShow_2"));

//                return false;

//            }
//            else
//            {
//                m_info[0].nComLevel = (COM_LEVEL)(PlayerPrefs.GetInt("State_Level_1"));
//                m_info[0].nSente = (FIRST_PLYER)(PlayerPrefs.GetInt("State_Sente_1"));
//                m_info[0].bBGM = ChangeInttoBool(PlayerPrefs.GetInt("State_BGMOn_1"));
//                m_info[0].bSound = ChangeInttoBool(PlayerPrefs.GetInt("State_SoundEffectOn_1"));
//                m_info[0].bOute = ChangeInttoBool(PlayerPrefs.GetInt("State_CheckShow_1"));
//                m_info[0].bNextMove = ChangeInttoBool(PlayerPrefs.GetInt("State_ChoiceWayShow_1"));
//                m_info[0].bSujidan = ChangeInttoBool(PlayerPrefs.GetInt("State_XYPositionShow_1"));
//                m_info[0].bhandshow = ChangeInttoBool(PlayerPrefs.GetInt("State_MouseHandShow_1"));
//                m_info[0].nAnimationMode = (ANIMATION_MODE)(PlayerPrefs.GetInt("State_ChoiceAnimationShow_1"));

//                m_info[1].nComLevel = (COM_LEVEL)(PlayerPrefs.GetInt("State_Level_2"));
//                m_info[1].nSente = (FIRST_PLYER)(PlayerPrefs.GetInt("State_Sente_2"));
//                m_info[1].bBGM = ChangeInttoBool(PlayerPrefs.GetInt("State_BGMOn_2"));
//                m_info[1].bSound = ChangeInttoBool(PlayerPrefs.GetInt("State_SoundEffectOn_2"));
//                m_info[1].bOute = ChangeInttoBool(PlayerPrefs.GetInt("State_CheckShow_2"));
//                m_info[1].bNextMove = ChangeInttoBool(PlayerPrefs.GetInt("State_ChoiceWayShow_2"));
//                m_info[1].bSujidan = ChangeInttoBool(PlayerPrefs.GetInt("State_XYPositionShow_2"));
//                m_info[1].bhandshow = ChangeInttoBool(PlayerPrefs.GetInt("State_MouseHandShow_2"));
//                m_info[1].nAnimationMode = (ANIMATION_MODE)(PlayerPrefs.GetInt("State_ChoiceAnimationShow_2"));

//                return true;

//            }

//#elif UNITY_SWITCH
//            byte[] buf_1 = Swtich_SaveData.GetSlot(9991, true).ReadBytes();
//            byte[] buf_2 = Swtich_SaveData.GetSlot(9992, true).ReadBytes();

//            if(buf_1 == null && buf_2 == null)
//            {
//                m_info[0].nComLevel = (COM_LEVEL)1;
//                m_info[0].nSente = (FIRST_PLYER)0;
//                m_info[0].bBGM = ChangeInttoBool(1);
//                m_info[0].bSound = ChangeInttoBool(1);
//                m_info[0].bOute = ChangeInttoBool(1);
//                m_info[0].bNextMove = ChangeInttoBool(1);
//                m_info[0].bSujidan = ChangeInttoBool(1);
//                m_info[0].bhandshow = ChangeInttoBool(0);
//                m_info[0].nAnimationMode = (ANIMATION_MODE)(1);

//                m_info[1].nComLevel = (COM_LEVEL)1;
//                m_info[1].nSente = (FIRST_PLYER)0;
//                m_info[1].bBGM = ChangeInttoBool(1);
//                m_info[1].bSound = ChangeInttoBool(1);
//                m_info[1].bOute = ChangeInttoBool(1);
//                m_info[1].bNextMove = ChangeInttoBool(1);
//                m_info[1].bSujidan = ChangeInttoBool(1);
//                m_info[1].bhandshow = ChangeInttoBool(0);
//                m_info[1].nAnimationMode = (ANIMATION_MODE)(1);
                
////                Save();
//                Debug.Log("savedata is Null");
//                return false;
//            }
//            else
//            {
//                if (buf_1 != null)
//                {

//                    int[]  Byte_int_array = new int[9];
//                    for(int  i = 0; i < 9;i++)
//                    {
//                        Byte_int_array[i] =  BitConverter.ToInt32(buf_1, i * sizeof (int));
//                    }

//                    m_info[0].nComLevel = (COM_LEVEL)(Byte_int_array[0]);
//                    m_info[0].nSente = (FIRST_PLYER)(Byte_int_array[1]);
//                    m_info[0].bBGM = ChangeInttoBool((Byte_int_array[2]));
//                    m_info[0].bSound = ChangeInttoBool((Byte_int_array[3]));
//                    m_info[0].bOute = ChangeInttoBool((Byte_int_array[4]));
//                    m_info[0].bNextMove = ChangeInttoBool((Byte_int_array[5]));
//                    m_info[0].bSujidan = ChangeInttoBool((Byte_int_array[6]));
//                    m_info[0].bhandshow = ChangeInttoBool((Byte_int_array[7]));
//                    m_info[0].nAnimationMode = (ANIMATION_MODE)((Byte_int_array[8]));
//                }
//                if (buf_2 != null)
//                {
//                    int[]  bytesAsInts2 = new int[9];
//                    for(int  i = 0; i < 9;i++)
//                    {
//                        bytesAsInts2[i] =  BitConverter.ToInt32(buf_2, i * sizeof (int));
//                    }
//                    m_info[1].nComLevel = (COM_LEVEL)(bytesAsInts2[0]);
//                    m_info[1].nSente = (FIRST_PLYER)(bytesAsInts2[1]);
//                    m_info[1].bBGM = ChangeInttoBool((bytesAsInts2[2]));
//                    m_info[1].bSound = ChangeInttoBool((bytesAsInts2[3]));
//                    m_info[1].bOute = ChangeInttoBool((bytesAsInts2[4]));
//                    m_info[1].bNextMove = ChangeInttoBool((bytesAsInts2[5]));
//                    m_info[1].bSujidan = ChangeInttoBool((bytesAsInts2[6]));
//                    m_info[1].bhandshow = ChangeInttoBool((bytesAsInts2[7]));
//                    m_info[1].nAnimationMode = (ANIMATION_MODE)((bytesAsInts2[8]));
//                }
//                Debug.Log("savedata is not Null");
//                return true;
//            }
//#endif
//        }

//        public void Save()
//        {
//#if UNITY_EDITOR
//                PlayerPrefs.SetInt("State_Level_1", (int)(m_info[0].nComLevel));
//                PlayerPrefs.SetInt("State_Sente_1", (int)(m_info[0].nSente));
//                PlayerPrefs.SetInt("State_BGMOn_1", changeBooltoInt(m_info[0].bBGM));
//                PlayerPrefs.SetInt("State_SoundEffectOn_1", changeBooltoInt(m_info[0].bSound));
//                PlayerPrefs.SetInt("State_CheckShow_1", changeBooltoInt(m_info[0].bOute));
//                PlayerPrefs.SetInt("State_ChoiceWayShow_1", changeBooltoInt(m_info[0].bNextMove));
//                PlayerPrefs.SetInt("State_XYPositionShow_1", changeBooltoInt(m_info[0].bSujidan));
//                PlayerPrefs.SetInt("State_MouseHandShow_1", changeBooltoInt(m_info[0].bhandshow));
//                PlayerPrefs.SetInt("State_ChoiceAnimationShow_1", (int)(m_info[0].nAnimationMode));

//                PlayerPrefs.SetInt("State_Level_2", (int)(m_info[1].nComLevel));
//                PlayerPrefs.SetInt("State_Sente_2", (int)(m_info[1].nSente));
//                PlayerPrefs.SetInt("State_BGMOn_2", changeBooltoInt(m_info[1].bBGM));
//                PlayerPrefs.SetInt("State_SoundEffectOn_2", changeBooltoInt(m_info[1].bSound));
//                PlayerPrefs.SetInt("State_CheckShow_2", changeBooltoInt(m_info[1].bOute));
//                PlayerPrefs.SetInt("State_ChoiceWayShow_2", changeBooltoInt(m_info[1].bNextMove));
//                PlayerPrefs.SetInt("State_XYPositionShow_2", changeBooltoInt(m_info[1].bSujidan));
//                PlayerPrefs.SetInt("State_MouseHandShow_2", changeBooltoInt(m_info[1].bhandshow));
//                PlayerPrefs.SetInt("State_ChoiceAnimationShow_2", (int)(m_info[1].nAnimationMode));
//#elif UNITY_SWITCH
//            {
//                List<int> int_List = new List<int>();
//                int_List.Add((int)(m_info[0].nComLevel));
//                int_List.Add((int)(m_info[0].nSente));
//                int_List.Add(changeBooltoInt(m_info[0].bBGM));
//                int_List.Add(changeBooltoInt(m_info[0].bSound));
//                int_List.Add(changeBooltoInt(m_info[0].bOute));
//                int_List.Add(changeBooltoInt(m_info[0].bNextMove));
//                int_List.Add(changeBooltoInt(m_info[0].bSujidan));
//                int_List.Add(changeBooltoInt(m_info[0].bhandshow));
//                int_List.Add((int)(m_info[0].nAnimationMode));

//                int[] int_array = int_List.ToArray();

//                byte[] result = new byte[int_array.Length * sizeof(int)];

//                if( result == null)
//                    Debug.Log(result);
//                Buffer.BlockCopy(int_array, 0, result, 0, result.Length);
//                Swtich_SaveData.GetSlot(9991, true).Write_Byte(result.extendMD5Length());
//            }
//            {
//                List<int> int_List = new List<int>();
//                int_List.Add((int)(m_info[1].nComLevel));
//                int_List.Add((int)(m_info[1].nSente));
//                int_List.Add(changeBooltoInt(m_info[1].bBGM));
//                int_List.Add(changeBooltoInt(m_info[1].bSound));
//                int_List.Add(changeBooltoInt(m_info[1].bOute));
//                int_List.Add(changeBooltoInt(m_info[1].bNextMove));
//                int_List.Add(changeBooltoInt(m_info[1].bSujidan));
//                int_List.Add(changeBooltoInt(m_info[1].bhandshow));
//                int_List.Add((int)(m_info[1].nAnimationMode));

//                int[] int_array = int_List.ToArray();

//                byte[] result = new byte[int_array.Length * sizeof(int)];
//                Buffer.BlockCopy(int_array, 0, result, 0, result.Length);

//                Swtich_SaveData.GetSlot(9992, true).Write_Byte(result.extendMD5Length());
//            }
//#endif          
//        }

//        public bool Check()
//        {
//            if (m_info[(int)GAME_MODE.ONE].Check() == false || m_info[(int)GAME_MODE.TWO].Check() == false)
//            {
//                return false;
//            }

//            return true;
//        }
//        public void Adjust()
//        {
//            m_info[(int)GAME_MODE.ONE].Adjust();
//            m_info[(int)GAME_MODE.TWO].Adjust();
//        }

//        public GAME_MODE GetMode() { return m_nMode; }
//        public void SetMode(GAME_MODE mode) { m_nMode = mode; }

//        public COM_LEVEL GetComLevel() { return m_info[(int)m_nMode].nComLevel; }
//        public void SetComLevel(COM_LEVEL val) { m_info[(int)m_nMode].nComLevel = val; }

//        //1 Page
//        public FIRST_PLYER GetSente() { return m_info[(int)m_nMode].nSente; }
//        public void SetSente(FIRST_PLYER val) {
//            m_info[(int)m_nMode].nSente = val;
//        }

//        public bool GetPlayBGM() { return m_info[(int)m_nMode].bBGM; }
//        public void SetPlayBGM(bool val) { m_info[(int)m_nMode].bBGM = val; }

//        public bool GetPlaySound() { return m_info[(int)m_nMode].bSound; }
//        public void SetPlaySound(bool val) { m_info[(int)m_nMode].bSound = val; }

//        public bool GetOute() { return m_info[(int)m_nMode].bOute; }
//        public void SetOute(bool val) { m_info[(int)m_nMode].bOute = val; }

//        //2Page
//        public bool GetNextMove() { return m_info[(int)m_nMode].bNextMove; }
//        public void SetNextMove(bool val) { m_info[(int)m_nMode].bNextMove = val; }

//        public bool GetPrevMove() { return m_info[(int)m_nMode].bPrevMove; }
//        public void SetPrevMove(bool val) { m_info[(int)m_nMode].bPrevMove = val; }

//        public bool GetSujidan() { return m_info[(int)m_nMode].bSujidan; }
//        public void SetSujidan(bool val) { m_info[(int)m_nMode].bSujidan = val; }

//        public bool GetDaisi() { return m_info[(int)m_nMode].bDaisi; }
//        public void SetDaisi(bool val) { m_info[(int)m_nMode].bDaisi = val; }

//        public bool GetHandShow() { return m_info[(int)m_nMode].bhandshow; }
//        public void SetHandShow(bool val) { m_info[(int)m_nMode].bhandshow = val; }

//        public ANIMATION_MODE GetAnimationShow() { return m_info[(int)m_nMode].nAnimationMode; }
//        public void SetAnimationShow(ANIMATION_MODE val) { m_info[(int)m_nMode].nAnimationMode = val; }

//        public bool ChangeInttoBool(int a)
//        {
//            if (a == 1)
//                return true;
//            else
//                return false;
//        }

//        public int changeBooltoInt(bool a)
//        {
//            if (a == true)
//                return 1;
//            else
//                return 0;
//        }

//    }


    //public enum PreviousScene4B1Scene
    //{
    //    P1_Game_Scene = 1,
    //    P2_Game_Scene = 2,
    //    F2_Scene = 3
    //};

    //public enum Game_Language
    //{
    //    Japanese,
    //    English,
    //    None,
    //}
    
    //public static class MainGameSetting
    //{
    //    //public static CGameSetInfo g_GameSetInfo = new CGameSetInfo();

       
    //    public static GameState gamestate;
    //    public static Applet_MODE applet_Mode;
    //    public static Game_Language current_Language;

    //}
}
