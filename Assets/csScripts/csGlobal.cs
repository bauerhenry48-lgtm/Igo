using UnityEngine;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using IgoGame;
public class csGlobal : MonoBehaviour
{
    public Texture txListWindow;
    public Rect rcListWindow;
    public Texture txScrollDown1;
    public Texture txScrollDown2;
    public Texture txScrollDown3;
    public Rect rcScrollDown;
    public Texture txScrollUp1;
    public Texture txScrollUp2;
    public Texture txScrollUp3;
    public Rect rcScrollUp;
    public Texture txScrollBar1;
    public Texture txScrollBar2;
    public Rect rcScrollBar;
    public Texture txMenuWindow2;
    public Texture txMenuWindow1;
    public Texture[] txMenuConfirm = new Texture[10];
    public Texture[] txMenuBtnChoice = new Texture[10];
	public Texture txCheck2;
    public Texture txMenuBtn1;
    public Texture txMenuBtn2;
    public Texture txMenuBtn1_c;
    public Texture txMenuBtn2_c;
    public Texture txMenuBtnFocus;
    public Texture txMenuOpBGM;
    public Texture txMenuOpSE;
    public Texture txMenuOpOn1;
    public Texture txMenuOpOn2;
    public Texture txMenuOpOff1;
    public Texture txMenuOpOff2;
    public Texture txBackground;
	public Texture txBackground_Black;
    
    public static int BRANCH = 1;
    public static int FORMAT = 2;
    public static int EXBRANCH = 3;
    public static int PRBRANCH = 4;
    public static int PRSAVE = 5;
    public static int CONFIRM = 6;


    //중인방해
    public static float responseInterval = 0.08f;
    public static float downReadyInterval = 0.5f;
    //for scroll
    public static float scrollMinY;
    public static float scrollMaxY;
    public static float scrollX;

    public static int m_pyon = 0;
    public static int m_kwon = 0;
    public static int m_jang = 0;

    static bool m_bSlideMode = true;
    public static bool m_bBGM = true;
    public static bool m_bSE = true;
    public static bool m_bOriBGM;
    public static bool m_bOriSE;
    public static bool m_bFormat;
    static int m_nMenuOffest;
    static int m_nProblemOffest;

    //	public const string SETINFO_FILE1		= "SetInfo1.dat";
    //	public const string SETINFO_FILE2		= "SetInfo2.dat";
    //	public const string SETINFO_FILE3		= "SetInfo3.dat";
    //	public const string SETINFO_FILE4       = "SetInfo4.dat";

    #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_SWITCH
    const byte SETINFO_FILE1_SLOT = 1;
	const byte SETINFO_FILE2_SLOT = 2;
	const byte SETINFO_FILE3_SLOT = 3;
	const byte SETINFO_FILE4_SLOT = 4;
	const byte SLOT_COUNT = 4;
	#elif UNITY_PSP2
	const byte PSVITA_SLOT = 0;
	#endif

	public class IODATA {
        public bool m_bRGM;
        public bool m_bSE;
        public bool m_bSlideMode;
        public int m_nMenuOffest;
        public int m_nProblemOffest;
    }

	private bool m_bOnceAfterLoaded = true;
	static bool m_bWillGetTrophyInfo = true;
	// public static bool m_bIsLoadedSaveData = false;

    public GameObject B3;
    public GameObject Title;
	public GameObject guideObj;
	// Use this for initialization
	void Awake () {
		
	}
	void Start () {
		__instance = this;

		InitializeGame();
		AutoLoadGameData();
        LoadResources();
		CreateEffectSound ();
    }
    
    void OnDestroy() {
		//csTrophy.instance.Destroy ();
		csSaveData.instance.Destroy ();
    }
    void OnGUI()
    {
        //GUI.depth = 100;
        //MyDrawTexture(0, 0, txBackground);
    }
	// Update is called once per frame
	void Update () {
		width = Screen.width;
		height = Screen.height;
		scaleW = width / 960;
		scaleH = height / 540;//csc   544->
		if (scaleW < scaleH)
		{
			scaleH = scaleW;
			left = 0;
			upper = (height - 544 * scaleW) / 2; //csc 544->
		}
		else
		{
			scaleW = scaleH;
			upper = 0;
			left = (width - 960 * scaleH) / 2;
		}

		scrollX = 848;
		scrollMinY = 120;
		scrollMaxY = 393;

		//csTrophy.instance.Update ();
		csSaveData.instance.Update ();

		if (m_bOnceAfterLoaded) {
			if ( csSaveData.instance.getIsLoadedData() ) {
				m_bOnceAfterLoaded = false;

				if (m_bFormat == true) {
					B3.SetActive (true);
					csGlobal.SetStatus (csGlobal.B3_Beginner);
					csGlobal.SetFormatStatus_B3_Beginner (csGlobal.m_bFormat);
				} else {
					Title.SetActive (true);
					csGlobal.SetStatus (csGlobal.B1_TitleScene);
				}
			}
		}

		//if (m_bWillGetTrophyInfo) {
		//	if (csTrophy.instance.RequestTrophyInfo ()) {
		//		m_bWillGetTrophyInfo = false;
		//	}
		//}
	}
    
	public static void SetCheckTheme()
	{ 
		csCommon.instance.m_byTheme[m_pyon, m_kwon, m_jang] = 1;
		CheckTrophyInfo();
	}

    public static void SetCheckProblem()
    {
		int i, njang = csGlobal.m_jang;

		csCommon.instance.m_byProblem[m_pyon].data[ m_kwon, njang, csCommon.instance.m_nCurProb + 1] = 1;


		if (csCommon.instance.m_byProblem[m_pyon].data[ m_kwon, njang, 0] == 0)
        {
			for (i = 1; i <= csCommon.instance.m_nCurProbSize; i++)	
            {
				if (csCommon.instance.m_byProblem[m_pyon].data[ m_kwon, njang, i] == 0)
                    break;
            }

			if (i > csCommon.instance.m_nCurProbSize)
            {
				csCommon.instance.m_byProblem[m_pyon].data[ m_kwon, njang, 0] = 1;
            }
        }

		CheckTrophyInfo();
    }
		
	public void InitGameData() {
		// InitSetInfo 1
		m_bBGM = true;
		m_bSE = true;
		m_bSlideMode = true;
		m_nMenuOffest = 0;
		m_nProblemOffest = 0;
		m_bFormat = true;
		m_bFormat_B3_Beginner = m_bFormat;
		//InitSetInfo2, InitSetInfo4
		ResetProblemHistory();

		//InitSetInfo3
		ResetThemeHistory();
	}
	public static void AutoLoadGameData()	{
		#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_SWITCH
		csSaveData.instance.setIsLoadedData(false);
		LoadSetInfo1();
		LoadSetInfo2();
		LoadSetInfo3();
		LoadSetInfo4();
		csSaveData.instance.setIsLoadedData(true);
		#elif UNITY_PSP2
		AutoLoadPSVita();
		#endif
	}
	public static void AutoSaveGameData()	{
		#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_SWITCH
		csSaveData.instance.m_bIsSavingData = true;
		SaveSetInfo1();
		SaveSetInfo2();
		SaveSetInfo3();
		SaveSetInfo4();
		csSaveData.instance.m_bIsSavingData = false;
		#elif UNITY_PSP2
		AutoSavePSVita();
		#endif
	}
	public static void ListSaveGameData()	{
        #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_SWITCH
        csSaveData.instance.m_bIsSavingData = true;
		SaveSetInfo1();
		SaveSetInfo2();
		SaveSetInfo3();
		SaveSetInfo4();
		csSaveData.instance.m_bIsSavingData = false;
		#elif UNITY_PSP2
		ListSavePSVita();
		#endif
        //Debug.Log("AAA");
	}
	public static void ListDeleteGameData()	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		ListDeletePSVita();
		#endif
	}
	////////////////////////////////// Save, load Proc //////////////////////////////////
	public static void int2bytes(int src, ref byte[] dest) {
		long[] ret = new long[4];
		long value;
		if (src >= 0)
		{
			value = src;
		}
		else {
			value = 0x100000000L + src;
		}

		ret[0] = (value & 0xFF000000) >> 24;
		ret[1] = (value & 0x00FF0000) >> 16;
		ret[2] = (value & 0x0000FF00) >> 8;
		ret[3] =  value & 0x000000FF;

		dest[0] = (byte)ret[0];
		dest[1] = (byte)ret[1];
		dest[2] = (byte)ret[2];
		dest[3] = (byte)ret[3];
	}
	public static int bytes2int(byte[] src)
	{
		long value;
		long n1, n2, n3, n4;
		n1 = (long)src[0];
		n2 = (long)src[1];
		n3 = (long)src[2];
		n4 = (long)src[3];

		value = (long)((n1 << 24) + (n2 << 16) + (n3 << 8) + n4);
		if (value > 0x100000000)
			value = 0x100000000 - value;

		return (int)value;
	}
	public static byte bool2byte(bool src)
	{
		if (src == true)
			return 1;

		return 0;
	}
	public static bool byte2bool(byte src)
	{
		if (src == 1)
			return true;

		return false;
	}
    #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_SWITCH
    public static bool LoadSetInfo1() {
		return csGlobal.instance.AutoLoad (SETINFO_FILE1_SLOT);
	}

	public static bool LoadSetInfo2() {
		return csGlobal.instance.AutoLoad (SETINFO_FILE2_SLOT);
	}

	public static bool LoadSetInfo3() {
		return csGlobal.instance.AutoLoad (SETINFO_FILE3_SLOT);
	}

	public static bool LoadSetInfo4() {
		return csGlobal.instance.AutoLoad (SETINFO_FILE4_SLOT);
	}

	public bool LoadSetInfo1(MemoryStream saveFile) {
        bool bRet = false;
        if (saveFile.Length != 0)
        {
            m_bBGM = byte2bool( (byte)saveFile.ReadByte() );
            //Debug.Log("::"+m_bBGM);
            m_bSE = byte2bool((byte)saveFile.ReadByte());
            m_bSlideMode = byte2bool((byte)saveFile.ReadByte());
            
            byte[] menu = new byte[4];
            saveFile.Read(menu, 0, 4);
            byte[] problem = new byte[4];
            saveFile.Read(problem, 0, 4);

            
            m_nMenuOffest = bytes2int(menu);
            m_nProblemOffest = bytes2int(problem);
            saveFile.Read(problem, 0, 4);
            m_bFormat = byte2bool((byte)saveFile.ReadByte());
            g_nTrophyState = bytes2int(problem);
            bRet = true;
        }
        else {
            m_bBGM = true;
            m_bSE = true;
            m_bSlideMode = true;
            m_nMenuOffest = 0;
            m_nProblemOffest = 0;
            m_bFormat = true;
        }
        //g_nTrophyState = -1;
        saveFile.Close();

        return bRet;
    }

    public static bool SaveSetInfo1() {
        bool bRet = false;
        
		MemoryStream saveFile = new MemoryStream();
        
        saveFile.WriteByte(bool2byte(m_bBGM));
        saveFile.WriteByte(bool2byte(m_bSE));
        saveFile.WriteByte(bool2byte(m_bSlideMode));
        byte[] menuOff = new byte[4];
        int2bytes(m_nMenuOffest, ref menuOff);
        byte[] problemOffset = new byte[4];
        int2bytes(m_nProblemOffest, ref problemOffset);
        byte[] trophyState = new byte[4];
        int2bytes(g_nTrophyState, ref trophyState);
        saveFile.Write(menuOff, 0, 4);
        saveFile.Write(problemOffset, 0, 4);

        saveFile.Write(trophyState, 0, 4);
        saveFile.WriteByte(bool2byte(m_bFormat));

        //csc add
        byte[] checksum = new byte[50];
        for (int i = 0; i < 50; i++)
            checksum[i] = 0;
        saveFile.Write(checksum, 0, 50);

        byte[] buf = saveFile.ToArray ();
		bRet = csGlobal.instance.AutoSave (SETINFO_FILE1_SLOT, buf);
        return bRet;
    }

	public bool LoadSetInfo2(MemoryStream saveFile) {
		int i, j, k, l;

		if (saveFile.Length == 0)
		{
			ResetProblemHistory();
			return false;
		}
		for (i = 0; i < 200; i++)
			for (j = 0; j < csCommon.JANG_MAX; j++)
				for (k = 0; k < csCommon.KWON_MAX; k++)
					for (l = 0; l < csCommon.PYON_MAX; l++)
						csCommon.instance.m_byProblem[l].data[ k, j, i] = (byte)saveFile.ReadByte();

		return true;
	}
    public static bool SaveSetInfo2() {
        int i, j, k, l;

		MemoryStream saveFile = new MemoryStream();
        if (saveFile == null)
            return false;
        for (i = 0; i < 200; i++)
            for (j = 0; j < csCommon.JANG_MAX; j++)
                for (k = 0; k < csCommon.KWON_MAX; k++)
                    for (l = 0; l < csCommon.PYON_MAX; l++)
						saveFile.WriteByte(csCommon.instance.m_byProblem[l].data[ k, j, i]);
        //csc add
        byte[] checksum = new byte[50];
        for (int ii = 0; ii < 50; ii++)
            checksum[ii] = 0;
        saveFile.Write(checksum, 0, 50);

        byte[] buf = saveFile.ToArray ();
		bool bRet = csGlobal.instance.AutoSave (SETINFO_FILE2_SLOT, buf);
		return bRet;
    }

	public bool LoadSetInfo3(MemoryStream saveFile) {
		int j, k, l;
		bool bRet = false;
		if (saveFile.Length != 0)
		{
			for (j = 0; j < csCommon.JANG_MAX; j++)
			{
				for (k = 0; k < csCommon.KWON_MAX; k++)
				{
					for (l = 0; l < csCommon.PYON_MAX; l++)
					{
						csCommon.instance.m_byTheme[l, k, j] = (byte)saveFile.ReadByte();
					}
				}
			}
			bRet = true;
		}
		else {
			ResetThemeHistory();
		}

		return bRet;
	}
	public static bool SaveSetInfo3() {
		int j, k, l;

		MemoryStream saveFile = new MemoryStream();

		for (j = 0; j < csCommon.JANG_MAX; j++)
		{
			for (k = 0; k < csCommon.KWON_MAX; k++)
			{
				for (l = 0; l < csCommon.PYON_MAX; l++)
				{
					saveFile.WriteByte(csCommon.instance.m_byTheme[l, k, j]);
				}
			}
		}

        //csc add
        byte[] checksum = new byte[50];
        for (int ii = 0; ii < 50; ii++)
            checksum[ii] = 0;
        saveFile.Write(checksum, 0, 50);

        byte[] buf = saveFile.ToArray ();
		bool bRet = csGlobal.instance.AutoSave (SETINFO_FILE3_SLOT, buf);
		return bRet;
	}

	public bool LoadSetInfo4(MemoryStream saveFile)
	{
		int j, k, l;

		if (saveFile.Length == 0)
		{
			ResetProblemHistory();
			return false;
		}

		for (j = 0; j < csCommon.JANG_MAX; j++)
			for (k = 0; k < csCommon.KWON_MAX; k++)
				for (l = 0; l < csCommon.PYON_MAX; l++)
					csCommon.instance.m_nAryProb[l, k, j] = (byte)saveFile.ReadByte();
		return true;
	}
    public static bool SaveSetInfo4()
    {
        int j, k, l;

		MemoryStream saveFile = new MemoryStream();
        if (saveFile == null)
            return false;
        
            for (j = 0; j < csCommon.JANG_MAX; j++)
                for (k = 0; k < csCommon.KWON_MAX; k++)
                    for (l = 0; l < csCommon.PYON_MAX; l++)
					saveFile.WriteByte(csCommon.instance.m_nAryProb[l, k, j]);

        //csc add
        byte[] checksum = new byte[50];
        for (int ii = 0; ii < 50; ii++)
            checksum[ii] = 0;
        saveFile.Write(checksum, 0, 50);

        byte[] buf = saveFile.ToArray ();
		bool bRet = csGlobal.instance.AutoSave (SETINFO_FILE4_SLOT, buf);
		return bRet;
    }

	public bool AutoSave(byte slotNumber, byte[] bytes)
	{
        bool m_IsErrorSaved = false;
        OYC.AutuSave.Swtich_SaveData.GetSlot(slotNumber, true).Delete();
        OYC.AutuSave.Swtich_SaveData.GetSlot(slotNumber, true).Write(bytes, ref m_IsErrorSaved);
        //      string fileName = Path.Combine(Application.dataPath, "SetInfo" + slotNumber + ".dat");
        //      FileStream saveFile = File.Open(fileName, FileMode.OpenOrCreate);
        //saveFile.Write(bytes, 0, bytes.Length);
        //saveFile.Close();

        return true;
	}

    public bool IsExistSaveData(int slot)
    {
        byte[] data = OYC.AutuSave.Swtich_SaveData.GetSlot(slot, true).ReadBytes();
        if (OYC.AutuSave.Swtich_SaveData.GetSlot(slot, true).isOperateSuccess == true)
            return true;
        else
            return false;
    }
    public bool AutoLoad(byte slotNumber)
	{
		bool bRet;
        if (IsExistSaveData(slotNumber))
        {
            if (OYC.AutuSave.Swtich_SaveData.GetSlot(slotNumber, true).isOperateSuccess == true)
            {
                byte[] data = OYC.AutuSave.Swtich_SaveData.GetSlot(slotNumber, true).ReadBytes();
                if (data != null)
                {
                    MemoryStream saveFile = new MemoryStream();
                    saveFile.Write(data, 0, data.Length);
                    saveFile.Seek(0, SeekOrigin.Begin);
                    if (saveFile.Length != 0)
                    {
                        
                        processLoadedGame(slotNumber, saveFile);
                        saveFile.Close();
                        bRet = true;
                    }
                    else
                    {
                        bRet = false;
                    }
                }
                else
                {
                    bRet = false;
                }
            }
            else
            {
                bRet = false;
            }
        }else
        {
            bRet = false;
        }
        



  //      string fileName = Path.Combine(Application.dataPath, "SetInfo" + slotNumber + ".dat");
  //      if (File.Exists (fileName)) {
		//	FileStream saveFile = File.Open (fileName, FileMode.Open);
		//	if (saveFile.Length != 0) {

  //              processLoadedGame (slotNumber, saveFile); 
		//		saveFile.Close ();
		//		bRet = true;
		//	} else {
		//		bRet = false;
		//	}
		//} else {
		//	bRet = false;
		//}

		return bRet;
	}
	void processLoadedGame(byte slotNum, MemoryStream s) {
		switch (slotNum) {
		case SETINFO_FILE1_SLOT:
			LoadSetInfo1 (s);
			break;
		case SETINFO_FILE2_SLOT:
			LoadSetInfo2 (s);
			break;
		case SETINFO_FILE3_SLOT:
			LoadSetInfo3 (s);
			break;
		case SETINFO_FILE4_SLOT:
			LoadSetInfo4 (s);
			break;
		}
	}
	#elif UNITY_PSP2
	private static bool AutoLoadPSVita() {
		csSaveData.instance.AutoLoad(PSVITA_SLOT);
		return true;
	}

	private static bool AutoSavePSVita() {
		MemoryStream saveFile = new MemoryStream();
		if (saveFile == null)
			return false;

		SaveDataToBinary_PSVita(saveFile);

		byte[] buf = saveFile.ToArray ();

		csSaveData.instance.AutoSave(PSVITA_SLOT, buf);
		return true;
	}

	private static void ListDeletePSVita() {
		csSaveData.instance.DeleteGameList();
		return;
	}

	private static bool ListSavePSVita() {
		MemoryStream saveFile = new MemoryStream();
		if (saveFile == null)
			return false;

		SaveDataToBinary_PSVita(saveFile);

		byte[] buf = saveFile.ToArray ();

		csSaveData.instance.SaveGameList(buf);
		return true;
	}

	public static void LoadDataFromBinary_PSVita(byte[] bytes){

		int i, j, k, l;
		if (bytes != null) {
			System.IO.MemoryStream input = new MemoryStream(bytes);
			System.IO.BinaryReader reader = new BinaryReader(input);

			//LoadSetInfo1
			m_bBGM = byte2bool( (byte)reader.ReadByte() );
			m_bSE = byte2bool((byte)reader.ReadByte());
			m_bSlideMode = byte2bool((byte)reader.ReadByte());

			byte[] menu = new byte[4];
			reader.Read(menu, 0, 4);
			byte[] problem = new byte[4];
			reader.Read(problem, 0, 4);

			m_nMenuOffest = bytes2int(menu);
			m_nProblemOffest = bytes2int(problem);
			reader.Read(problem, 0, 4);
			m_bFormat = byte2bool((byte)reader.ReadByte());
			g_nTrophyState = bytes2int(problem);

			//LoadSetInfo2
			for (i = 0; i < 200; i++) {
				for (j = 0; j < csCommon.JANG_MAX; j++) {
					for (k = 0; k < csCommon.KWON_MAX; k++) {
						for (l = 0; l < csCommon.PYON_MAX; l++) {
							csCommon.instance.m_byProblem[l].data[ k, j, i] = (byte)reader.ReadByte();
						}
					}
				}
			}

			//LoadSetInfo3
			for (j = 0; j < csCommon.JANG_MAX; j++) {
				for (k = 0; k < csCommon.KWON_MAX; k++) {
					for (l = 0; l < csCommon.PYON_MAX; l++) {
						csCommon.instance.m_byTheme[l, k, j] = (byte)reader.ReadByte();
					}
				}
			}

			//LoadSetInfo4
			for (j = 0; j < csCommon.JANG_MAX; j++) {
				for (k = 0; k < csCommon.KWON_MAX; k++) {
					for (l = 0; l < csCommon.PYON_MAX; l++) {
						csCommon.instance.m_nAryProb[l, k, j] = (byte)reader.ReadByte();
					}
				}
			}
		}
		else {
			//LoadSetInfo1
			m_bBGM = true;
			m_bSE = true;
			m_bSlideMode = true;
			m_nMenuOffest = 0;
			m_nProblemOffest = 0;
			m_bFormat = true;

			//LoadSetInfo2
			ResetProblemHistory();

			//LoadSetInfo3
			ResetThemeHistory();
		}

	}

	private static void SaveDataToBinary_PSVita(MemoryStream saveFile) {
		int i, j, k, l;

		// SaveSetInfo1
		saveFile.WriteByte(bool2byte(m_bBGM));
		saveFile.WriteByte(bool2byte(m_bSE));
		saveFile.WriteByte(bool2byte(m_bSlideMode));
		byte[] menuOff = new byte[4];
		int2bytes(m_nMenuOffest, ref menuOff);
		byte[] problemOffset = new byte[4];
		int2bytes(m_nProblemOffest, ref problemOffset);
		byte[] trophyState = new byte[4];
		int2bytes(g_nTrophyState, ref trophyState);
		saveFile.Write(menuOff, 0, 4);
		saveFile.Write(problemOffset, 0, 4);

		saveFile.Write(trophyState, 0, 4);
		saveFile.WriteByte(bool2byte(m_bFormat));

		// SaveSetInfo2
		for (i = 0; i < 200; i++) {
			for (j = 0; j < csCommon.JANG_MAX; j++) {
				for (k = 0; k < csCommon.KWON_MAX; k++) {
					for (l = 0; l < csCommon.PYON_MAX; l++) {
						saveFile.WriteByte(csCommon.instance.m_byProblem[l].data[ k, j, i]);
					}
				}
			}
		}

		// SaveSetInfo3
		for (j = 0; j < csCommon.JANG_MAX; j++) {
			for (k = 0; k < csCommon.KWON_MAX; k++) {
				for (l = 0; l < csCommon.PYON_MAX; l++) {
					saveFile.WriteByte(csCommon.instance.m_byTheme[l, k, j]);
				}
			}
		}

		// SaveSetInfo4
		for (j = 0; j < csCommon.JANG_MAX; j++) {
			for (k = 0; k < csCommon.KWON_MAX; k++) {
				for (l = 0; l < csCommon.PYON_MAX; l++) {
					saveFile.WriteByte(csCommon.instance.m_nAryProb[l, k, j]);
				}
			}
		}
	}

	#endif

	//////////////////////////////////  //////////////////////////////////
    public static bool GetSlideMode()
    {
        return m_bSlideMode;
    }
    public static void ResetProblemHistory()
    {
        for (int i = 0; i < 200; i++)
        {
            for (int j = 0; j < csCommon.JANG_MAX; j++)
            {
                for (int k = 0; k < csCommon.KWON_MAX; k++)
                {
                    for (int l = 0; l < csCommon.PYON_MAX; l++)
                    {
						csCommon.instance.m_byProblem[l].data[ k, j, i] = 0;
						csCommon.instance.m_nAryProb[l, k, j] = 0;
                    }
                }
            }
        }

    }
    public static void ResetThemeHistory()
    {
        for (int j = 0; j < csCommon.JANG_MAX; j++)
        {
            for (int k = 0; k < csCommon.KWON_MAX; k++)
            {
                for (int l = 0; l < csCommon.PYON_MAX; l++)
                {
					csCommon.instance.m_byTheme[l, k, j] = 0;
                }
            }
        }
    }
    public static void ResetThemeHistoryForPyon(int pyon) {
        int k, l;
        for (k = 0; k < csCommon.JANG_MAX; k++)
        {
            for (l = 0; l < csCommon.KWON_MAX; l++)
            {
				csCommon.instance.m_byTheme[pyon, l, k] = 0;
            }
        }
    }
    public static void ResetProblemHistoryForPyon(int pyon) {
        for (int i = 0; i < 200; i++)
        {
            for (int j = 0; j < csCommon.JANG_MAX; j++)
            {
                for (int k = 0; k < csCommon.KWON_MAX; k++)
                {     
					csCommon.instance.m_byProblem[pyon].data[ k, j, i] = 0;
                }
            }
        }
    }
    
    public static bool IsCompletedPyon(int pyon)
    {
        if (pyon >= csCommon.PYON_MAX)
            return false;
        int i, count;
        string[] statement;
        bool[] shuiming, wenti;
        if (pyon == 0)
        {
            count = 31;
			statement = csCommon.instance.statement1;
			shuiming = csCommon.instance.shuiming1;
			wenti = csCommon.instance.wenti1;
        }
        else if (pyon == 1)
        {
            count = 14;
			statement = csCommon.instance.statement2;
			shuiming = csCommon.instance.shuiming2;
			wenti = csCommon.instance.wenti2;
        }
        else if (pyon == 2)
        {
            count = 10;
			statement = csCommon.instance.statement3;
			shuiming = csCommon.instance.shuiming3;
			wenti = csCommon.instance.wenti3;
        }
        else
            return false;

        
        for (i = 0; i < count; i++)
        {
            string strLevel = statement[i + 1];
            int tempKwon, tempJang;
            tempKwon = System.Convert.ToInt32(strLevel.Substring(0, 1)) - 1;
            tempJang = System.Convert.ToInt32(strLevel.Substring(2, 1)) - 1;
            if (shuiming[i + 1] == true)
            {   
				if (csCommon.instance.m_byTheme[pyon, tempKwon, tempJang] == 0)
                    return false;
            }
            if (wenti[i + 1] == true)
            {
				if (csCommon.instance.m_byProblem[pyon].data[ tempKwon, tempJang, 0] == 0)
                    return false;
            }
        }
        
        return true;
    }
    public static void SingSound() {
        //AudioSource audio = Resources.Load<AudioSource>("Sound/Set");
        //AudioClip audio = Resources.Load<AudioClip>("Sound/Set");
        
        //audio.Play();
    }

    public static float width, height, scaleW, scaleH;
    public static float left;
    public static float upper;
    public static Rect rcDraw = new Rect();

    void InitializeGame()
    {
		InitGameData();
        seObj = this.gameObject;
        self = this;

		m_bWillGetTrophyInfo = true;
    }
    public static void MyDrawTexture(float x, float y, Texture texture)
    {
		if (texture == null)
			return;
		
        rcDraw.x = x * csGlobal.scaleH + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = texture.width * csGlobal.scaleH / 2.0f;//csc scale
        rcDraw.height = texture.height * csGlobal.scaleH / 2.0f;//csc scale
        GUI.DrawTexture(rcDraw, texture);
    }
    public static void MyDrawTexture2(float x, float y, Texture texture)
    {
        if (texture == null)
            return;

        rcDraw.x = x * csGlobal.scaleH + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = texture.width * csGlobal.scaleH ;//csc scale
        rcDraw.height = texture.height * csGlobal.scaleH ;//csc scale
        GUI.DrawTexture(rcDraw, texture);
    }
    //FirstSun
    public static Vector2 convertScreenToGUI(Vector2 pos)
    {
        Vector2 result = new Vector2(pos.x, Screen.height - pos.y);
        return result;
    }
    public static bool isMouseInTexture(Vector2 mousePosition, float x, float y, Texture texture)
    {
        if (texture == null)
            return false;

        rcDraw.x = x * csGlobal.scaleH + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = texture.width * csGlobal.scaleH / 2;//csc scale
        rcDraw.height = texture.height * csGlobal.scaleH / 2;//csc scale

        return rcDraw.Contains(convertScreenToGUI(mousePosition));
       
    }

    void LoadResources()
    {
        txBackground = Resources.Load<Texture>("PNG/COMN/COMN_background");
		txBackground_Black = Resources.Load<Texture>("PNG/COMN/COMN_BG_Black");

        txListWindow = Resources.Load<Texture>("PNG/COMN/COMN_list_window");
        rcListWindow = new Rect(61 * scaleW, 19 * scaleH, txListWindow.width * scaleW, txListWindow.height * scaleH);

        txScrollDown1 = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_down_1");
        txScrollDown2 = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_down_2");
        txScrollDown3 = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_down_3");
        rcScrollDown = new Rect(849 * scaleW, 439 * scaleH, txScrollDown1.width * scaleW, txScrollDown1.height * scaleH);

        txScrollUp1 = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_up_1");
        txScrollUp2 = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_up_2");
        txScrollUp3 = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_up_3");
        rcScrollUp = new Rect(849 * scaleW, 81 * scaleH, txScrollUp1.width * scaleW, txScrollUp1.height * scaleH);

        txScrollBar1 = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_bar_1");
        txScrollBar2 = Resources.Load<Texture>("PNG/COMN/COMN_btn_scroll_bar_2");
        rcScrollBar = new Rect(848 * scaleW, 120 * scaleH, txScrollBar1.width * scaleW, txScrollBar1.height * scaleH);

        txMenuWindow1 = Resources.Load<Texture>("PNG/menu/menu_window_1");
        txMenuWindow2 = Resources.Load<Texture>("PNG/menu/menu_window_2");
        int i;
        for (i = 1; i <= 10; i++)
            txMenuBtnChoice[i - 1] = Resources.Load<Texture>("PNG/menu/menu_btn_choice_" + i);
        for (i = 1; i <= 10; i++ )
            txMenuConfirm[i - 1] = Resources.Load<Texture>("PNG/menu/menu_confirm_" + i);
		txCheck2 = Resources.Load<Texture>("PNG/COMN/COMN_check_2");
        txMenuBtn1 = Resources.Load<Texture>("PNG/menu/menu_btn_1");
        txMenuBtn2 = Resources.Load<Texture>("PNG/menu/menu_btn_2");
        txMenuBtn1_c = Resources.Load<Texture>("PNG/menu/menu_btn_1_c");
        txMenuBtn2_c = Resources.Load<Texture>("PNG/menu/menu_btn_c");
        txMenuBtnFocus = Resources.Load<Texture>("PNG/menu/menu_btn_focus");
        txMenuOpBGM = Resources.Load<Texture>("PNG/menu/menu_option_bgm");
        txMenuOpSE = Resources.Load<Texture>("PNG/menu/menu_option_se");
        txMenuOpOn1 = Resources.Load<Texture>("PNG/menu/menu_option_on_1");
        txMenuOpOn2 = Resources.Load<Texture>("PNG/menu/menu_option_on_2");
        txMenuOpOff1 = Resources.Load<Texture>("PNG/menu/menu_option_off_1");
        txMenuOpOff2 = Resources.Load<Texture>("PNG/menu/menu_option_off_2");
    }
    void SoundEffectSet()
    {
        
    }

    public static int nCurSound = 0;
    public const int SOUND_SET = 1;
    public const int SOUND_OK = 2;
    public const int SOUND_CANCEL = 3;
    public const int SOUND_STONE = 4;
    public const int SOUND_CURSOR = 5;
    public const int SOUND_NO = 6;
    public const int SOUND_CURSOR2 = 7;
    public const int SOUND_SLIDE = 8;
    public const int SOUND_ANSWER = 9;
    public const int SOUND_UP = 10;
    public const int SOUND_DOWN = 11;
    public const int SOUND_WINDOWS = 12;
    public const int SOUND_MENUOPEN = 13;
    public const int SOUND_EFFECT_COUNT = 13;
    public static GameObject seObj;

	private static AudioSource[] audioSources = new AudioSource[SOUND_EFFECT_COUNT];
	private AudioClip[] audioClips = new AudioClip[SOUND_EFFECT_COUNT];

	private void CreateEffectSound() {
		audioClips[0] = Resources.Load<AudioClip>("Sound/new/Set");
		audioClips[1] = Resources.Load<AudioClip>("Sound/new/OK");
		audioClips[2] = Resources.Load<AudioClip>("Sound/new/Cancel");
		audioClips[3] = Resources.Load<AudioClip>("Sound/new/Stone");
		audioClips[4] = Resources.Load<AudioClip>("Sound/new/Cursor");
		audioClips[5] = Resources.Load<AudioClip>("Sound/new/No");
		audioClips[6] = Resources.Load<AudioClip>("Sound/new/Cursor_2");
		audioClips[7] = Resources.Load<AudioClip>("Sound/new/Slide_1");
		audioClips[8] = Resources.Load<AudioClip>("Sound/new/se_answer");
		audioClips[9] = Resources.Load<AudioClip>("Sound/new/se_up");
		audioClips[10] = Resources.Load<AudioClip>("Sound/new/se_down");
		audioClips[11] = Resources.Load<AudioClip>("Sound/new/se_windows");
        audioClips[12] = Resources.Load<AudioClip>("Sound/new/Menuopen");

        for (int i = 0; i < SOUND_EFFECT_COUNT; i++) { 
			audioSources [i] = gameObject.AddComponent <AudioSource> ();
			audioSources [i].Stop ();

			audioSources [i].clip = audioClips [i];
			audioSources [i].loop = false;
			audioSources [i].playOnAwake = false;
		}
	}

	private static void PlayEffectSound(int nSoundType) {
		if (audioSources [nSoundType-1].isPlaying)
		{
			audioSources [nSoundType-1].Stop();
		}
		audioSources [nSoundType-1].Play ();
	}

    public static void SoundEffect(int nSoundType)
    {
        if (csGlobal.m_bSE == false)
            return;

		if (nSoundType <= 0 || nSoundType > SOUND_EFFECT_COUNT)
			return;
		
		PlayEffectSound (nSoundType);
		/*
        AudioSource audioSrc = seObj.GetComponent<AudioSource>();
        if (nSoundType == nCurSound)
        {
            if (audioSrc.isPlaying)
            {
                audioSrc.Stop();
            }
            audioSrc.Play();
            return;
        }

        
        switch (nSoundType)
        {
            case SOUND_SET:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/Set");
                break;
            case SOUND_OK:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/OK");
                break;
            case SOUND_CANCEL:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/Cancel");
                break;
            case SOUND_CURSOR:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/Cursor");
                break;
            case SOUND_NO:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/No");
                break;
            case SOUND_STONE:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/Stone");
                break;
            case SOUND_SLIDE:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/Slide_1");
                break;
            case SOUND_CURSOR2:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/Cursor_2");
                break;
            case SOUND_ANSWER:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/se_answer");
                break;
            case SOUND_UP:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/se_up");
                break;
            case SOUND_DOWN:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/se_down");
                break;
            case SOUND_WINDOWS:
                audioSrc.clip = Resources.Load<AudioClip>("Sound/se_windows");
                break;
        }
        nCurSound = nSoundType;
        audioSrc.Play();
        */
    }

    //for guide
    public static int nStatus = -1;
    public static int nOldStatus = -2;
    public const int B1_TitleScene = 0;
    public const int B1_Option = 1;
    public const int B2_MainMenu = 2;
    public const int B2_SelectExProb = 3;
    public const int B2_Format = 4;
    public const int LI1_ProbList = 5;
    public const int EX1_ExplainScene = 6;
    public const int EX1_Kifu = 7;
    public const int EX1_Menu = 8;
    public const int TR1_DisplayProb = 9;
    public const int TR1_SolveProb = 10;
    public const int TR1_Correct = 11;
    public const int TR1_Incorrect = 12;
    public const int TR1_AnswerProb = 13;
    public const int TR1_Menu = 14;
    public const int TR1_ProbList = 15;
    public const int TR1_Save = 16;
	public const int TR1_Yose1_DisplayProb = 17;
	public const int TR1_Yose1_Solve = 18;
	public const int TR1_Yose1_Incorrect_0 = 19;
	public const int TR1_Yose1_Incorrect_0_Answer = 20;
	public const int TR1_Yose1_Incorrect_1 = 21;
	public const int TR1_Yose1_Incorrect_1_Answer = 22;
	public const int TR1_Yose1_Incorrect_2 = 23;
	public const int TR1_Yose1_Incorrect_2_Answer = 24;
	public const int TR1_Yose1_Correct_0 = 25;
    public const int TR1_Yose1_Correct_1 = 26;
	public const int TR1_Yose1_Correct_2 = 27;
	public const int TR1_Yose2_DisplayProb = 28;
	public const int TR1_Yose2_Solve = 29;
    public const int TR1_Yose2_Incorrect = 30;
    public const int TR1_Yose2_Answer = 31;
    public const int TR1_Yose2_Correct = 32;
    public const int TR1_Yose2_Pass = 33;
    public const int B3_Beginner = 34;
    public const int Being_Save = 35;
	public const int Being_Load = 36;
    public const int ClearLastProb = 37;


    public static void SetStatus(int nState){
        if (nStatus == nState)
            return;
        nOldStatus = nStatus;
        nStatus = nState;
    }
   
    public static void GoBackStatus()
    {
        int temp;
        temp = nStatus;
        nStatus = nOldStatus;
        nOldStatus = temp;
    }

    public static MonoBehaviour self;
    public static IEnumerator Waiting(GameObject src, GameObject des)
    {
		if (des.name == "LI" && (src.name == "Problem" || src.name == "Yose" || src.name == "Yose2")) {
            

		} else
            yield return new WaitForSeconds(inverval_SceneJump + 0.05f);
        //src.SetActive(false);
        colorOut.a = 0.0f;
        csGlobal.isWaitingOut = false;
        isWaitingProb2Li = false;
        csGlobal.isWaitingIn = true;
        if ((src.name == "Problem" || src.name == "Yose" || src.name == "Yose2" || src.name == "MainMenu") && des.name == "LI")
        {
            if (src.name == "Problem" || src.name == "Yose" || src.name == "Yose2")
                isWaitingProb2Li = true;


        }
        else
        {
            src.SetActive(false);
        }
        if (des.name == "Title")
        {
            SetStatus(B1_TitleScene);
            csTitle titleScript = des.GetComponent<csTitle>();
            titleScript.isWaitingIn = true;
            des.SetActive(true);
            
            titleScript.isWaitingIn = false;
        }
        if (des.name == "B3")
        {
            SetStatus(B3_Beginner);
			SetFormatStatus_B3_Beginner (m_bFormat);
            csB3 B3Script = des.GetComponent<csB3>();
            B3Script.OnActive();
            des.SetActive(true);
        }
        if (des.name == "MainMenu")
        {
            SetStatus(B2_MainMenu);
            csMenuScroll menuScript = des.GetComponent<csMenuScroll>();
            menuScript.OnActive();
            des.SetActive(true);

        }
        
        if (des.name == "Explain")
        {
            SetStatus(EX1_ExplainScene);
            csExplainMgr explainScript = des.GetComponent<csExplainMgr>();
			/*
			//< No.270	
			csGuide guide = explainScript.guideObj.GetComponent<csGuide>();
			guide.isLoadingStatus = true;
			guide.SetTimer_Load ();
			//>
			*/
			explainScript.OnActive();
            des.SetActive(true);

        }
        if (des.name == "LI")
        {
            src.SetActive(true);//FirstSun
            csLIMgr limgr = des.GetComponent<csLIMgr>();
            SetStatus(LI1_ProbList);
            limgr.OnActive();
            des.SetActive(true);
            
        }
        if (des.name == "Problem")
        {
			SetStatus(TR1_DisplayProb);
			csProblemMgr probMgr = des.GetComponent<csProblemMgr>();
			/*
			//< No.270	
			csGuide guide = probMgr.guideObj.GetComponent<csGuide>();
			guide.isLoadingStatus = true;
			guide.SetTimer_Load ();
			//>
			*/
            probMgr.OnActive();
            des.SetActive(true);

        }
        if (des.name == "Yose")
        {
            csYose yoseScript = des.GetComponent<csYose>();
			SetStatus(TR1_Yose1_DisplayProb);
            yoseScript.OnActive();
            des.SetActive(true);

        }
        if (des.name == "Yose2")
        {
            csYose2 yose2Script = des.GetComponent<csYose2>();
			SetStatus(TR1_Yose2_DisplayProb);
            yose2Script.OnActive();
            des.SetActive(true);

        }
        
        
        
        {
            lastTime = Time.time;
            csGlobal.isWaitingIn = true;
            yield return new WaitForSeconds(inverval_SceneJump + 0.05f);
            csGlobal.isWaitingIn = false;
            csGlobal.colorOut.a = 1.0f;
            csGlobal.colorIn.a = 0.0f;
            isWaitingProb2Li = false;
        }
        /*if (src.name == "Problem" || src.name == "Yose" || src.name == "Yose2")
        {
            if (des.name == "LI")
            {
                csGlobal.colorOut.a = 1.0f;
            }
            
        }else{
        
            lastTime = Time.time;
            csGlobal.isWaitingIn = true;
            yield return new WaitForSeconds(inverval_SceneJump);
            csGlobal.isWaitingIn = false;
            csGlobal.colorOut.a = 1.0f;
            csGlobal.colorIn.a = 0.0f;
        }*/
    }
    public static void GotoScene(GameObject src, GameObject des)
    {
        isWaitingOut = true;
        colorOut.a = 1.0f;
        colorIn.a = 0.0f;
        lastTime = Time.time;
        if (src.name == "Problem" || src.name == "Yose" || src.name == "Yose2")
            if (des.name == "LI")
            {
                isWaitingOut = false;
                isWaitingProb2Li = true;
            }
        
        self.StartCoroutine(Waiting(src, des));
        return;
		/*
        src.SetActive(false);
        if (des.name == "Title")
        {
            
            csTitle titleScript = des.GetComponent<csTitle>();
            des.SetActive(true);
            SetStatus(B1_TitleScene);
        }
        if (des.name == "B3")
        {
            SetStatus(B3_Beginner);
            SetFormatStatus_B3_Beginner (m_bFormat);
            csB3 B3Script = des.GetComponent<csB3>();
            B3Script.OnActive();
            des.SetActive(true);
        }
        if (des.name == "MainMenu")
        {
            SetStatus(B2_MainMenu);
            csMenuScroll menuScript = des.GetComponent<csMenuScroll>();
            menuScript.OnActive();
            des.SetActive(true);
            
        }
        if (des.name == "Explain")
        {
            SetStatus(EX1_ExplainScene);
            csExplainMgr explainScript = des.GetComponent<csExplainMgr>();
            explainScript.OnActive();
            des.SetActive(true);
            
        }
        if (des.name == "LI")
        {   
            csLIMgr limgr = des.GetComponent<csLIMgr>();
            SetStatus(LI1_ProbList);
            limgr.OnActive();
            des.SetActive(true);
            
        }
        if (des.name == "Problem")
        {   
            csProblemMgr probMgr = des.GetComponent<csProblemMgr>();
            SetStatus(TR1_DisplayProb);
            probMgr.OnActive();
            des.SetActive(true);
            
        }
        if (des.name == "Yose")
        {
            csYose yoseScript = des.GetComponent<csYose>();
            SetStatus(TR1_Yose1_DisplayProb);
            yoseScript.OnActive();
            des.SetActive(true);
            
        }
        if (des.name == "Yose2")
        {
            csYose2 yose2Script = des.GetComponent<csYose2>();
            SetStatus(TR1_Yose2_DisplayProb);
            yose2Script.OnActive();
            des.SetActive(true);
            
        }
        */
    }

    //draw text
    public const int Text_UpperLeft = 0;
    public const int Text_MiddleCenter = 1;
    public const int Text_UpperCenter = 2;
    public static void DrawTextByFont(float x, float y, float width, float height, int nFont, int position, string str)
    {
        GUIStyle style;
        rcDraw.x = (x) * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = (y + 2) * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = width * csGlobal.scaleW;
        rcDraw.height = height * csGlobal.scaleH;
        style = GUI.skin.label;
        style.fontSize = (int)(nFont * csGlobal.scaleW);
		style.font = Resources.Load<Font>("Font/TT-ShinMGoPro-Medium");
        if (position == Text_UpperLeft)
            style.alignment = TextAnchor.UpperLeft;
        else if (position == Text_MiddleCenter)
            style.alignment = TextAnchor.MiddleCenter;
        else if (position == Text_UpperCenter)
            style.alignment = TextAnchor.UpperCenter;
        else
            style.alignment = TextAnchor.UpperLeft;
        style.margin = new RectOffset(0, 0, (int)(6 * scaleH), 0);
        if (isWaitingOut == true)
        {
			GUI.color = new Color(0, 0, 0, colorOut.a);
			GUI.Label(rcDraw, str, style);
			GUI.color = new Color(1, 1, 1, colorOut.a);
        }
        else
        {
            GUI.color = new Color(0, 0, 0, 1);
            GUI.Label(rcDraw, str, style);
            GUI.color = new Color(1, 1, 1, 1);
        }
        
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = width * csGlobal.scaleW;
        rcDraw.height = height * csGlobal.scaleH;
        
        GUI.Label(rcDraw, str, style);
        GUI.color = colorOut;
    }
    public static void DrawTextByFont(float x, float y, float width, float height, int nFont, float a, int position, string str)
    {
        GUIStyle style;
        rcDraw.x = (x) * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = (y + 2) * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = width * csGlobal.scaleW;
        rcDraw.height = height * csGlobal.scaleH;
        style = GUI.skin.label;
        style.fontSize = (int)(nFont * csGlobal.scaleW);
		style.font = Resources.Load<Font>("Font/TT-ShinMGoPro-Medium");
        if (position == Text_UpperLeft)
            style.alignment = TextAnchor.UpperLeft;
        else if (position == Text_MiddleCenter)
            style.alignment = TextAnchor.MiddleCenter;
        else if (position == Text_UpperCenter)
            style.alignment = TextAnchor.UpperCenter;
        else
            style.alignment = TextAnchor.UpperLeft;
        style.margin = new RectOffset(0, 0, (int)(6 * scaleH), 0);

        GUI.color = new Color(0, 0, 0, a);
        GUI.Label(rcDraw, str, style);
        rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = width * csGlobal.scaleW;
        rcDraw.height = height * csGlobal.scaleH;

        GUI.color = new Color(1, 1, 1, a);
        GUI.Label(rcDraw, str, style);
        GUI.color = colorOut;
    }
    public static string[] splitStringByEnter = new string[20];
    public static string[] drawString = new string[10];
    public static string[] separatorString = { "\n"};
	public static string[] separatorString1 = { "\r\n"};
    public const int nFontSize = 25;
    public static void DrawTextInTxtWindow(float a, string str)
    {
		GUIStyle style;
        splitStringByEnter = str.Split(separatorString, System.StringSplitOptions.RemoveEmptyEntries);
        int len = splitStringByEnter.Length;
        int i, drawIndex = 0;
        int lenStr_oneline = 18, index_nextLine;
        for (i = 0; i < len; i++)
        {
            index_nextLine = 0;
            while (true){
                if (splitStringByEnter[i].Length > index_nextLine + 18 && (splitStringByEnter[i].Substring(index_nextLine + 18, 1) == "、" || splitStringByEnter[i].Substring(index_nextLine + 18, 1) == "。" || splitStringByEnter[i].Substring(index_nextLine + 18, 1) == "」" || splitStringByEnter[i].Substring(index_nextLine + 18, 1) == "？"))
                    lenStr_oneline = 19;
                else if (splitStringByEnter[i].Length > 18 + index_nextLine)
                    lenStr_oneline = 18;
                else
                {
                    lenStr_oneline = splitStringByEnter[i].Length - index_nextLine;
                    if (lenStr_oneline > 0)
                    {
                        drawString[drawIndex] = splitStringByEnter[i].Substring(index_nextLine, lenStr_oneline); drawIndex++;
                    }
                    break;
                }
                drawString[drawIndex] = splitStringByEnter[i].Substring(index_nextLine, lenStr_oneline); drawIndex++;
                index_nextLine += lenStr_oneline;
            }
            if (drawIndex >= 4)
                break;
        }

        for (i = 0; i < drawIndex; i++ )
        {
            float x, y;
            x = 70;
            if (i == 0)
                y = 374;
            else if (i == 1)
                y = 405;
            else if (i == 2)
                y = 437;
            else if (i == 3)
                y = 468;
            else
                return;
            
            style = GUI.skin.label;
            style.fontSize = (int)(nFontSize * csGlobal.scaleW);
			style.font = Resources.Load<Font>("Font/TT-ShinMGoPro-Medium");
            style.alignment = TextAnchor.UpperLeft;
            rcDraw.x = (x) * csGlobal.scaleW + csGlobal.left;
            rcDraw.y = (y + 2) * csGlobal.scaleH + csGlobal.upper;
            rcDraw.width = 550 * csGlobal.scaleW;
            rcDraw.height = 31 * csGlobal.scaleH;
            if (isWaitingOut == true)
            {
                //GUI.color = colorOut;
            }
            else
            {
                GUI.color = new Color(0, 0, 0, a);
                GUI.Label(rcDraw, drawString[i], style);
            }
                

            //style.richText = true;
            if (isWaitingOut == true)
                GUI.color = colorOut;
            else
                GUI.color = new Color(1, 1, 1, a);

            rcDraw.x = x * csGlobal.scaleW + csGlobal.left;
            rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
            rcDraw.width = 550 * csGlobal.scaleW;
            rcDraw.height = 31 * csGlobal.scaleH;
            GUI.Label(rcDraw, drawString[i], style);
            
        }
        GUI.color = colorOut;
    }
	////////////////////////////////// Trophy //////////////////////////////////
    public static int g_nTrophyState = 100;
    public const int TROPHY_TITLE = 13;
	public const int TROPHY_INTR1 = 12;
	public const int TROPHY_INTR2 = 11;
	public const int TROPHY_INTR3 = 10;
	public const int TROPHY_INTR4 = 9;
	public const int TROPHY_INTR5 = 8;
	public const int TROPHY_INTR6 = 7;
	public const int TROPHY_BEGIN1 = 6;
	public const int TROPHY_BEGIN2 = 5;
	public const int TROPHY_BEGIN3 = 4;
	public const int TROPHY_BEGIN4 = 3;
	public const int TROPHY_MIDDLE1 = 2;
	public const int TROPHY_MIDDLE2 = 1;
	public const int TROPHY_ALL = 0;

    public static void SetTrophy(int nTrophy)
    {
		csTrophy.instance.unlockTrophy (nTrophy);
		m_bWillGetTrophyInfo = true;
		if (g_nTrophyState > nTrophy)
        	g_nTrophyState = nTrophy;
    }

	public static void GetClearInfoForTrophy( ref int nPyon, ref int nKwon, ref int nJang ){
		bool bExplain = false, bProblem = false;

		for (int nP = 0; nP < csCommon.PYON_MAX; nP++) {
			for (int nK = 0; nK < csCommon.instance.m_nKwonCount[nP]; nK++) {
				for (int nJ = 0; nJ < csCommon.instance.m_nJangCount[nP, nK]; nJ++) {
					bExplain = true;
					bProblem = true;

					if (csCommon.instance.hasExplain [csCommon.instance.m_nIndex [nP, nK, nJ]] == true) {
						if (csCommon.instance.m_byTheme [nP, nK, nJ] != 1)
							bExplain = false;
					}

					if (csCommon.instance.hasProblem [csCommon.instance.m_nIndex [nP, nK, nJ]] == true) {
						if (csCommon.instance.m_byProblem[nP].data[ nK, nJ, 0] != 1)
							bProblem = false;
					}

					if (bExplain && bProblem) {
						nPyon = nP;
						nKwon = nK;
						nJang = nJ;
					} else
						return;
				}
			}
		}
	}

	public static bool IsClearKwon( int nPyon, int nKwon ){
		bool bExplain = false, bProblem = false;

		for (int nJ = 0; nJ < csCommon.instance.m_nJangCount[nPyon, nKwon]; nJ++) {
			bExplain = true;
			bProblem = true;

			if (csCommon.instance.hasExplain [csCommon.instance.m_nIndex [nPyon, nKwon, nJ]] == true) {
				if (csCommon.instance.m_byTheme [nPyon, nKwon, nJ] != 1)
					bExplain = false;
			}

			if (csCommon.instance.hasProblem [csCommon.instance.m_nIndex [nPyon, nKwon, nJ]] == true) {
				if (csCommon.instance.m_byProblem[nPyon].data[ nKwon, nJ, 0] != 1)
					bProblem = false;
			}

			if (!bExplain || !bProblem) {
				return false;
			}
		}

		return true;
	}

	public static void CheckTrophyInfo() {

		if ( IsClearKwon(0, 0) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_INTR1);
		}

		if ( IsClearKwon(0, 1) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_INTR2);
		}

		if ( IsClearKwon(0, 2) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_INTR3);
		}

		if ( IsClearKwon(0, 3) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_INTR4);
		}

		if ( IsClearKwon(0, 4) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_INTR5);
		}

		if ( IsClearKwon(0, 5) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_INTR6);
		}

		if ( IsClearKwon(1, 0) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_BEGIN1);
		}

		if ( IsClearKwon(1, 1) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_BEGIN2);
		}

		if ( IsClearKwon(1, 2) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_BEGIN3);
		}

		if ( IsClearKwon(1, 3) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_BEGIN4);
		}

		if ( IsClearKwon(2, 0) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_MIDDLE1);
		}

		if ( IsClearKwon(2, 1) ) {
			csGlobal.SetTrophy(csGlobal.TROPHY_MIDDLE2);
		}


		int nPyon = -1, nKwon = -1, nJang = -1;
		GetClearInfoForTrophy (ref nPyon, ref nKwon, ref nJang);

		if (nPyon >= 2 && nKwon >= 1 && nJang >= 4) {
			csGlobal.SetTrophy(csGlobal.TROPHY_ALL);
		}
	}

    // loading goto scene
    public static bool isWaitingProb2Li = false;
    public static bool isWaitingOut = false;
    public static bool isWaitingReturnLi2Prob = false;
    public static bool isWaitingIn = false;
    public static bool isWaitingLi2B2 = false;
    public static bool isWaitingLi2B2In = false;
    public static Color colorOut = Color.white;
    public static Color colorIn = Color.white;
    public static float lastTime;
	public const float inverval_SceneJump = 0.3f;// 0.25f;
    public const int Scene_B1 = 0;
    public const int Scene_B3 = 1;
    public const int Scene_B2 = 2;
    public const int Scene_LI1 = 3;
    public const int Scene_EX1 = 4;
    public const int Scene_TR1 = 5;
    public const int Scene_Yose1 = 6;
    public const int Scene_Yose2 = 7;

    //Get position for cursor
    //public static int[] posOf13X = { 26, 67, 108, 148, 190, 230, 271, 312, 352, 393, 434, 475, 516};//csc remove
    public static int[] posOf13X = { 26, 67, 108, 148, 189, 229, 269, 309, 350, 390, 430, 471, 512 };//csc add
//    public static int[] posOf19X = { 27, 54, 82, 109, 136, 163, 190, 217, 244, 271, 299, 327, 353, 380, 408, 436, 462, 490, 517};//csc remove
    public static int[] posOf19X = { 27, 54, 81, 108, 135, 162, 189, 216, 243, 270, 297, 325, 351, 378, 405, 432, 459, 486, 514 };


    public static Vector2 ConvertCursorOfPos_Logic2Real(int nBoardSize, int x, int y)
    {
        Vector2 ret = Vector2.zero;
        switch (nBoardSize)
        {
            case 19:
                //ret.x = posOf19X[x];
                //ret.y = posOf19X[y];
                ret.x = 27 + x * 27;
                ret.y = 27 + y * 27;
                break;
            case 13:
                {
                    //ret.x = posOf13X[x];
                    //ret.y = posOf13X[y];
                    ret.x = 26 + x * 40.5f;
                    ret.y = 26 + y * 40.5f;
                }
                break;
            case 9:
                {
                    if (x % 2 == 0)
                        ret.x = 33 + (x / 2) * 119;
                    else
                        ret.x = 93 + (x / 2) * 119;

                    //ret.x = -8 + x * 70;
                    //ret.y = -4 + y * 70;
                }
                break;
            case 6:
                {
                    if (x <= 3)
                        ret.x = 48 + x * 89;
                    else
                        ret.x = 316 + (x - 4) * 89;

                    if (y <= 3)
                        ret.y = 48 + y * 89;
                    else
                        ret.y = 316 + (y - 4) * 89;

                    //ret.x = -15 + x * 105;
                    //ret.y = -15 + y * 105;
                }
                break;

        }
        //ret *= width / 648;
        return ret;
    }

	public static bool m_bFormat_B3_Beginner;
	public static void SetFormatStatus_B3_Beginner(bool bFormat) 
	{
		m_bFormat_B3_Beginner = bFormat;
	}

	private static csGlobal __instance;

	public static csGlobal instance {
		get {
			return __instance;
		}
	}


}
