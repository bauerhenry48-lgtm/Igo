using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using System.Runtime.Serialization.Formatters.Binary;

public class csSaveData {
	public bool m_bIsLoadedData = false;
	public bool m_bIsSavingData = false;
	public bool m_bIsVisibleListWnd = false;

	public bool getIsLoadedData () {
		return m_bIsLoadedData;
	}

	public void setIsLoadedData (bool bset) {
		m_bIsLoadedData = bset;
	}

	public bool getIsAutoSaving () {
		return m_bIsSavingData;
	}

	public bool IsVisibleListWnd () {
		#if UNITY_EDITOR || UNITY_STANDALONE
		return m_bIsVisibleListWnd ;
		#elif UNITY_PSP2
		return m_bIsVisibleListWnd || Sony.Vita.SavedGame.SaveLoad.IsDialogOpen;
		#else
		return m_bIsVisibleListWnd ;
		#endif
	}

	public Sony.Vita.SavedGame.ErrorCode GetLastError() 
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		return Sony.Vita.SavedGame.ErrorCode.SG_OK;
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.ResultCode result = new Sony.Vita.SavedGame.ResultCode();
		Sony.Vita.SavedGame.SaveLoad.GetLastError(out result);
		return result.lastError;
		#else
		return Sony.Vita.SavedGame.ErrorCode.SG_OK;
		#endif
	}

	public bool IsNoSpaceOrBrokenData()
	{
		Sony.Vita.SavedGame.ErrorCode res = GetLastError ();

		if (res == Sony.Vita.SavedGame.ErrorCode.SG_ERR_NO_SPACE)
			return true;
		if (res == Sony.Vita.SavedGame.ErrorCode.SG_ERR_NO_SPACE_QUOTA)
			return true;
		if (res == Sony.Vita.SavedGame.ErrorCode.SG_ERR_BAD_FILE)
			return true;

		return false;
	}

	#if UNITY_EDITOR || UNITY_STANDALONE
	#elif UNITY_PSP2
	// Save/load behavior control flags. Currently only used to say whether the "no space" dialog should show the continuable message or not.
	Sony.Vita.SavedGame.SaveLoad.ControlFlags controlFlags = Sony.Vita.SavedGame.SaveLoad.ControlFlags.NOSPACE_DIALOG_CONTINUABLE;
	
	const int kSlotCount = 1;
	const int kAutoSaveSlot = 0;
	const int kDefaultSaveSlot = 0;
	const string kEmptySlotIconFileName = "SaveIconEmpty.png";
	const string kSlotIconFileName = "SaveIcon.png";
	const string kSlotTitle = "だれでも初段になれる囲碁教室";
	const string kSlotSubTitle = "だれでも初段になれる囲碁教室";
	const string kSlotDetail = "";
	#endif
	
	public void Initialize()
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.Main.enableInternalLogging = true;

		// Add log message handlers.
		Sony.Vita.SavedGame.Main.OnLog += OnLog;
		Sony.Vita.SavedGame.Main.OnLogWarning += OnLogWarning;
		Sony.Vita.SavedGame.Main.OnLogError += OnLogError;

		// Add message handlers for completion of asynchronous save/load operations.
		Sony.Vita.SavedGame.SaveLoad.OnGameSaved += OnSavedGameSaved;
		Sony.Vita.SavedGame.SaveLoad.OnGameLoaded += OnSavedGameLoaded;
		Sony.Vita.SavedGame.SaveLoad.OnGameDeleted += OnSavedGameDeleted;
		Sony.Vita.SavedGame.SaveLoad.OnCanceled += OnSavedGameCanceled;
		Sony.Vita.SavedGame.SaveLoad.OnSaveError += OnSaveError;
		Sony.Vita.SavedGame.SaveLoad.OnLoadError += OnLoadError;
		Sony.Vita.SavedGame.SaveLoad.OnLoadNoData += OnLoadNoData;

		// Note: Saving and loading is performed asynchronously in a separate thread and you cannot perform a save/load operation
		// while another is still in progress.
		//
		// To check when it is safe to call save or load you can poll Sony.Vita.SavedGame.SaveLoad.IsBusy until it becomes false
		// and/or wait for one of the completion message handlers to be called, e.g. Sony.Vita.SavedGame.SaveLoad.OnGameSaved etc.
		//
		// If you attempt to perform a save/load operation while one is already in progress then the error code SG_ERR_BUSY is
		// returned immediately.

		Sony.Vita.SavedGame.Main.Initialise();

		// Set the icon to use for empty save slots, just one of these unlike the icon for used slots which is specified for each save.
		Sony.Vita.SavedGame.SaveLoad.SetEmptySlotIconPath(Path.Combine(Application.streamingAssetsPath, kEmptySlotIconFileName));

		// Set the save slot count, only do this once.
		Sony.Vita.SavedGame.SaveLoad.SetSlotCount(kSlotCount);
		#endif
	}

	public void Destroy() {
	}

	// Demonstrates getting the current saved game storage usage.
	public void GetStorageInfo()
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		// Get the quota (max storage space), this value is specified in the "Param File" section of the player settings.
		int quota = Sony.Vita.SavedGame.SaveLoad.GetQuota();

		// Get the current amount of used storage, note that this value is only valid when running from an installed package
		// and using the memory card for storage, e.g. not connected to host0:, otherwise it is always 0.
		int used = Sony.Vita.SavedGame.SaveLoad.GetUsedSize();

		// OnScreenLog.Add("Storage used = " + used + "KB / " + quota + "KB");
		#endif
	}

	// Demonstrates getting the metadata for save slots, useful if you want to implement a system that supports multiple save
	// slots and use your own UI instead of using Sony.Vita.SavedGame.SaveLoad.SaveGameList which uses the OS dialogs to display
	// the list.
	public void GetSlotInfoAndLoad()
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.SaveLoad.SavedGameSlotInfo[] slotInfo = new Sony.Vita.SavedGame.SaveLoad.SavedGameSlotInfo[kSlotCount];

		// Get metadata for all save slots.
		int foundSlots = 0;
		for (int i=0; i < kSlotCount; i++)
		{
			Sony.Vita.SavedGame.ErrorCode res = Sony.Vita.SavedGame.SaveLoad.GetSlotInfo(i, out slotInfo[i]);
			if (res == Sony.Vita.SavedGame.ErrorCode.SG_OK)
			{
				// Show slots which are not empty.
				if (slotInfo[i].status != Sony.Vita.SavedGame.SaveLoad.SlotStatus.EMPTY)
				{
					// OnScreenLog.Add("Slot " + slotInfo[i].slotNumber + " status: " + slotInfo[i].status);
					// OnScreenLog.Add("  title: " + slotInfo[i].title);
					// OnScreenLog.Add("  subTitle: " + slotInfo[i].subTitle);
					// OnScreenLog.Add("  detail: " + slotInfo[i].detail);
					// OnScreenLog.Add("  iconPath: " + slotInfo[i].iconPath);
					// OnScreenLog.Add("  modifiedTime: " + slotInfo[i].modifiedTime);
					foundSlots++;
				}
			}
			else
			{
				// Some error occurred.
				Sony.Vita.SavedGame.ResultCode result = new Sony.Vita.SavedGame.ResultCode();
				Sony.Vita.SavedGame.SaveLoad.GetLastError(out result);
				// OnScreenLog.Add("Slot " + i + " error: " + result.lastError + "(" + result.lastErrorSCE.ToString("X8") + ")");
			}
		}

		if (foundSlots > 0)
		{
			// As a test, load the last slot that has data...
			for (int i=kSlotCount - 1; i >= 0; i--)
			{
				if (slotInfo[i].status == Sony.Vita.SavedGame.SaveLoad.SlotStatus.AVAILABLE)
				{
					// OnScreenLog.Add("Loading from slot " + slotInfo[i].slotNumber);

					// Use AutoLoadGame which silently loads the data without asking for user confirmation and only displays OS dialogs
					// if an error occurs. If you want confirmation then you could use LoadGame instead which uses the OS dialogs
					// to ask the user if they are sure they want to load the game.
					Sony.Vita.SavedGame.ErrorCode result = Sony.Vita.SavedGame.SaveLoad.AutoLoadGame(slotInfo[i].slotNumber);
					if (result != Sony.Vita.SavedGame.ErrorCode.SG_OK)
					{
						// OnScreenLog.Add("Load failed: " + result);
					}
					break;
				}
			}
		}
		else
		{
			// OnScreenLog.Add("No slots in use");
		}
		#endif
	}

	// Demonstrates deleting a save slot.
	public void DeleteSlot(int slotNumber, bool useDialogs)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.ErrorCode res = Sony.Vita.SavedGame.SaveLoad.Delete(slotNumber, useDialogs);
		if (res == Sony.Vita.SavedGame.ErrorCode.SG_OK)
		{
			// OnScreenLog.Add("Delete Slot " + slotNumber);
		}
		else
		{
			// Some error occurred.
			Sony.Vita.SavedGame.ResultCode result = new Sony.Vita.SavedGame.ResultCode();
			Sony.Vita.SavedGame.SaveLoad.GetLastError(out result);
			// OnScreenLog.Add("Delete Slot failed with error: " + result.lastError + "(" + result.lastErrorSCE.ToString("X8") + ")");
		}
		#endif
	}

	// Demonstrates auto-save, auto save writes the data silently with no OS confirmation dialogs.
	// OS dialogs are displayed if an error occurs.
	public void AutoSave(int slotNumber, byte[] bytes)
	{
		m_bIsSavingData = true;

		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		// Initialize the slot parameters.
		Sony.Vita.SavedGame.SaveLoad.SavedGameSlotParams slotParams = new Sony.Vita.SavedGame.SaveLoad.SavedGameSlotParams();
		slotParams.title = kSlotTitle;
		slotParams.subTitle = kSlotSubTitle;
		slotParams.detail = kSlotDetail;
		slotParams.iconPath = Path.Combine(Application.streamingAssetsPath, kSlotIconFileName);

		// OnScreenLog.Add("Saving Game...");
		// OnScreenLog.Add(" size: " + bytes.Length / 1024 + "KB");

		Sony.Vita.SavedGame.ErrorCode result = Sony.Vita.SavedGame.SaveLoad.AutoSaveGame(bytes, slotNumber, slotParams, controlFlags);
		if (result != Sony.Vita.SavedGame.ErrorCode.SG_OK)
		{
			// OnScreenLog.Add("Save failed: " + result);
			m_bIsSavingData = false;
		}
		#endif
	}

	// Demonstrates auto-load, auto load reads the data silently with no OS confirmation dialogs.
	// OS dialogs are displayed if an error occurs.
	public void AutoLoad(int slotNumber)
	{
		m_bIsLoadedData = false;

		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.ErrorCode result = Sony.Vita.SavedGame.SaveLoad.AutoLoadGame(slotNumber);
		if (result != Sony.Vita.SavedGame.ErrorCode.SG_OK)
		{
			m_bIsLoadedData = true;
			// OnScreenLog.Add("Load failed: " + result);
		}
		#endif
	}

	// Demonstrates a simple save that saves data with an OS user confirmation dialog.
	public void SimpleSave(int slotNumber, byte[] bytes)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.SaveLoad.SavedGameSlotParams slotParams = new Sony.Vita.SavedGame.SaveLoad.SavedGameSlotParams();
		slotParams.title = kSlotTitle;
		slotParams.subTitle = kSlotSubTitle;
		slotParams.detail = kSlotDetail;
		slotParams.iconPath = Path.Combine(Application.streamingAssetsPath, kSlotIconFileName);

		// OnScreenLog.Add("Saving Game...");
		// OnScreenLog.Add(" size: " + bytes.Length / 1024 + "KB");

		Sony.Vita.SavedGame.ErrorCode result = Sony.Vita.SavedGame.SaveLoad.SaveGame(bytes, slotNumber, slotParams, controlFlags);
		if (result != Sony.Vita.SavedGame.ErrorCode.SG_OK)
		{
			// OnScreenLog.Add("Save failed: " + result);
		}
		#endif
	}

	// Demonstrates a simple load that loads data with an OS user confirmation dialog.
	public void SimpleLoad(int slotNumber)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.ErrorCode result = Sony.Vita.SavedGame.SaveLoad.LoadGame(slotNumber);
		if (result != Sony.Vita.SavedGame.ErrorCode.SG_OK)
		{
			// OnScreenLog.Add("Load failed: " + result);
		}
		#endif
	}

	////////////////////////////////////////// List /////////////////////////////////////////////////////
	// Demonstrates saving data using the OS dialogs to let the user select the slot that is used.
	public void SaveGameList(byte[] bytes)
	{
		m_bIsSavingData = true;
		m_bIsVisibleListWnd = true;

		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.SaveLoad.SavedGameSlotParams slotParams = new Sony.Vita.SavedGame.SaveLoad.SavedGameSlotParams();
		slotParams.title = kSlotTitle;
		slotParams.subTitle = kSlotSubTitle;
		slotParams.detail = kSlotDetail;
		slotParams.iconPath = Path.Combine(Application.streamingAssetsPath, kSlotIconFileName);

		// OnScreenLog.Add("Saving Game...");
		// OnScreenLog.Add(" size: " + bytes.Length / 1024 + "KB");

		Sony.Vita.SavedGame.ErrorCode result = Sony.Vita.SavedGame.SaveLoad.SaveGameList(bytes, slotParams, controlFlags);
		if (result != Sony.Vita.SavedGame.ErrorCode.SG_OK)
		{
			// OnScreenLog.Add("Save failed: " + result);
			m_bIsSavingData = false;
			m_bIsVisibleListWnd = false;
		}
		#endif
	}

	// Demonstrates loading data using the OS dialogs to let the user select the slot that is used.
	public void LoadGameList()
	{
		m_bIsVisibleListWnd = true;
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.ErrorCode result = Sony.Vita.SavedGame.SaveLoad.LoadGameList();
		if (result != Sony.Vita.SavedGame.ErrorCode.SG_OK)
		{
			// OnScreenLog.Add("Load failed: " + result);
			m_bIsVisibleListWnd = false;
		}
		#endif
	}

	// Demonstrates deleting data using the OS dialogs to let the user select the slot to delete.
	public void DeleteGameList()
	{
		m_bIsVisibleListWnd = true;
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.ErrorCode result = Sony.Vita.SavedGame.SaveLoad.DeleteGameList();
		if (result != Sony.Vita.SavedGame.ErrorCode.SG_OK)
		{
			// OnScreenLog.Add("Delete failed: " + result);
			m_bIsVisibleListWnd = false;
		}
		#endif
	}

	void OnSavedGameSaved(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		// OnScreenLog.Add("Game Saved!");
		#endif

		m_bIsSavingData = false;
		m_bIsVisibleListWnd = false;
	}

	void OnSavedGameLoaded(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		// OnScreenLog.Add("Game Loaded..." + Sony.Vita.SavedGame.SaveLoad.GetQuota ());
		byte[] bytes = Sony.Vita.SavedGame.SaveLoad.GetLoadedGame();
					
		if (bytes != null)
		{
			// Read the game data from the buffer.
			csGlobal.LoadDataFromBinary_PSVita(bytes);
		}
		else
		{
			csGlobal.LoadDataFromBinary_PSVita(null);
			// OnScreenLog.Add(" ERROR: No data");
		}
		#endif

		m_bIsLoadedData = true;
		m_bIsVisibleListWnd = false;
	}

	void OnSavedGameDeleted(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		// OnScreenLog.Add("Game deleted!");
		#endif

		m_bIsVisibleListWnd = false;
	}
	
	void OnSavedGameCanceled(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		// OnScreenLog.Add("Canceled");
		#endif

		m_bIsSavingData = false;
		m_bIsVisibleListWnd = false;
	}

	void OnSaveError(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.ResultCode res = new Sony.Vita.SavedGame.ResultCode();
		Sony.Vita.SavedGame.SaveLoad.GetLastError(out res);
		// OnScreenLog.Add("Failed to save: " + res.className + ": " + res.lastError + ", sce error 0x" + res.lastErrorSCE.ToString("X8"));
		#endif

		m_bIsSavingData = false;
		m_bIsVisibleListWnd = false;

	}

	void OnLoadError(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		csGlobal.LoadDataFromBinary_PSVita(null);
		Sony.Vita.SavedGame.ResultCode res = new Sony.Vita.SavedGame.ResultCode();
		Sony.Vita.SavedGame.SaveLoad.GetLastError(out res);
		// OnScreenLog.Add("Failed to load: " + res.className + ": " + res.lastError + ", sce error 0x" + res.lastErrorSCE.ToString("X8"));
		#endif

		m_bIsLoadedData = true;
		m_bIsVisibleListWnd = false;
	}

	void OnLoadNoData(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		csGlobal.LoadDataFromBinary_PSVita(null);
		// OnScreenLog.Add("Nothing to load");
		#endif

		m_bIsLoadedData = true;
		m_bIsVisibleListWnd = false;
	}
	
	public void Update ()
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		Sony.Vita.SavedGame.Main.Update();
		#endif
	}

	void OnLog(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		// OnScreenLog.Add(msg.Text);
		#endif
	}

	void OnLogWarning(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		// OnScreenLog.Add("WARNING: " + msg.Text);
		#endif
	}

	void OnLogError(Sony.Vita.SavedGame.Messages.PluginMessage msg)
	{
		#if UNITY_EDITOR || UNITY_STANDALONE
		#elif UNITY_PSP2
		// OnScreenLog.Add("ERROR: " + msg.Text);
		#endif
	}
	
	private static csSaveData _instance = null;
	public static csSaveData instance {
		get {
			if (_instance == null)
				_instance = new csSaveData ();
			return _instance;
		}
	}

}
