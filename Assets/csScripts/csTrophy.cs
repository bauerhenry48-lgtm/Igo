using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;

public class csTrophy {

	Sony.NP.Trophies.TrophyDetails[] trophyDetails;
	Sony.NP.Trophies.TrophyData[] trophyData;

	private csTrophy() {
	}

	public void Initialize() {
		
#if UNITY_EDITOR || UNITY_STANDALONE
#elif UNITY_PSP2
		Sony.NP.Main.OnNPInitialized += OnNPInitialized;
		Sony.NP.Main.enableInternalLogging = true;
#endif
#if NPTOOLKIT_CROSS_PLATFORM_TROPHIES
		// Initialization for cross-platform trophies...
		//
		// By default Sony.NP.Main.Initialize performs trophy registration, however, if you intend to use cross-platform
		// trophies then trophy registration must be done separately after first registering a cross-platform npCommunications ID
		// for the trophy service (see the InitializeCrossPlatformTrophies function below). To achieve this the
		// Sony.NP.Main.kNpToolkitCreate_DoNotInitializeTrophies should be set in the npCreationFlags that are passed into
		// Sony.NP.Main.Initialize to prevent automatic trophy installation.

		Sony.NP.Main.Initialize(Sony.NP.Main.kNpToolkitCreate_DoNotInitializeTrophies);
		InitializeCrossPlatformTrophies();
#elif NPTOOLKIT_NO_RANKING
		// If your application does not make use of NP ranking then you must specify the
		// Sony.NP.Main.kNpToolkitCreate_NoRanking flag when initializing otherwise you will be
		// in violation of "TRC R3002 - Title calls NpScore",
		//
		Sony.NP.Main.Initialize(Sony.NP.Main.kNpToolkitCreate_CacheTrophyIcons | Sony.NP.Main.kNpToolkitCreate_NoRanking);
#elif NPTOOLKIT_OVERRIDE_AGE_RATING
		// You can override the age rating like this...
		Sony.NP.Main.InitializeWithNpAgeRating(npCreationFlagss, 12);
#elif !UNITY_EDITOR && !UNITY_STANDALONE
		// Initialise with trophy registration and the age rating that was set in the editor player settings...
		Sony.NP.Main.Initialize(Sony.NP.Main.kNpToolkitCreate_CacheTrophyIcons);
#endif
		Sony.NP.Trophies.OnAwardedTrophy += OnAwardedTrophy;
		Sony.NP.Trophies.OnAwardTrophyFailed += OnSomeEvent;
		Sony.NP.Trophies.OnAlreadyAwardedTrophy += OnSomeEvent;
		Sony.NP.Trophies.OnGotTrophyInfo += OnTrophyGotTrophyInfo;
	}

#if NPTOOLKIT_CROSS_PLATFORM_TROPHIES
	// Initialize cross-platform trophies, in this example the PS Vita, PS4 all share the same trophy pack
	// using the PS4's NP Communications ID.
	void InitializeCrossPlatformTrophies()
	{
#if UNITY_PSP2
	// Cross-platform Application Guide.
	// https://psvita.scedev.net/docs/vita-en,Cross_Platform_Application-Guide-vita/
	// 
	// Cross-platform Trophies
	// https://psvita.scedev.net/docs/vita-en,Cross_Platform_Application-Guide-vita,Cross-Platform_Trophy_System/1/
	// 
	// When creating trophy packs for cross-platform trophies in the Sony Trophy Pack File Utility make sure that you...
	// 
	// Set the supported platforms to include all of the platforms that will be sharing trophies, e.g. PSVita and PS4.
	// 
	// For the PSVita trophy pack set the NP Comms ID to the same shared ID, e.g. the trophy ID label that
	// the PS4 uses.
	// 
	// Then in your script code register the NP comms ID, pass phrase and signature for the trophy service before the
	// calling Sony.NP.Trophies.RegisterTrophyPack, (shown below)
	// 
	// Other Services.
	// 
	// You can also setup other cross-platform services, e.g. TUS, TSS and Ranking, to do this you would call RegisterCommsID
	// as shown below but change the serviceType param to whichever service you require. You also need to ask SCE to enable
	// cross-platform for any services you might want to this way by asking in your service requests thread on dev-net
	// 
	// Cross-platform Storage (TUS/TSS)
	// https://psvita.scedev.net/docs/vita-en,Cross_Platform_Application-Guide-vita,Cross-Platform_Online_Storage/
	// 
	// Cross-platform Score Ranking
	// https://psvita.scedev.net/docs/vita-en,Cross_Platform_Application-Guide-vita,Cross-Platform_Ranking/1/

	// For PS Vita we register the comms ID for the trophy service that matches the np Comms ID of the PS4 version of the application.
	ErrorHandler(Sony.NP.Main.RegisterCommsID(Sony.NP.NpServiceType.Trophy, m_PS4_NpCommsID, m_PS4_NpCommunicationPassphrase, m_PS4_NpCommunicationSignature));
#elif UNITY_PS4
	// NOTE: You only need to do one or the other, for example either call RegisterCommsID on the Vita app so that it can
	// share the PS4 trophies or call RegisterServiceLabel on the PS4 app so that it can share the PS Vita trophies.

	// For PS4 we register the service label for the trophy service that matches the np Comms ID of the PS Vita version of the application.
	ErrorHandler(Sony.NP.Main.RegisterServiceLabel(Sony.NP.NpServiceType.Trophy, 1));
#endif
	// Register the trophy pack.
	Sony.NP.Trophies.RegisterTrophyPack();
	}
	#endif

	void OnNPInitialized(Sony.NP.Messages.PluginMessage msg)
	{
	}

	void OnAwardedTrophy(Sony.NP.Messages.PluginMessage msg)
	{
		RequestTrophyInfo ();
	}

	void OnSomeEvent(Sony.NP.Messages.PluginMessage msg)
	{
		RequestTrophyInfo ();
	}

	public bool isBusyRequestTrophyInfo() {
		return Sony.NP.Trophies.RequestTrophyInfoIsBusy ();
	}

	public bool RequestTrophyInfo() {
		Sony.NP.ErrorCode errorCode = Sony.NP.ErrorCode.NP_OK;
#if UNITY_EDITOR || UNITY_STANDALONE
#elif UNITY_PSP2
		errorCode = Sony.NP.Trophies.RequestTrophyInfo ();
#endif
		return (errorCode == Sony.NP.ErrorCode.NP_OK);
	}

	public bool isUnlocked(int trophyId) {
#if UNITY_EDITOR || UNITY_STANDALONE
        return false;
#elif UNITY_PSP2		
		if (trophyDetails == null || trophyData == null) {
			return false;
		}

		for (int i = 0; i < trophyDetails.Length; i++)
		{
			if (trophyDetails [i].trophyId == trophyId) {
				return trophyData [i].unlocked;
			}
		}

		return false;
#endif
	}

	void OnTrophyGotTrophyInfo(Sony.NP.Messages.PluginMessage msg)
	{
#if UNITY_EDITOR || UNITY_STANDALONE
#elif UNITY_PSP2
		trophyDetails = Sony.NP.Trophies.GetCachedTrophyDetails();
		trophyData = Sony.NP.Trophies.GetCachedTrophyData();
#endif
	}



	public void Update() {
#if UNITY_EDITOR || UNITY_STANDALONE
#elif UNITY_PSP2
		Sony.NP.Main.Update();
#endif
	}

	public void Destroy() {
	}

	public void unlockTrophy(int trophyId) {
#if UNITY_EDITOR || UNITY_STANDALONE
#elif UNITY_PSP2
		if (Sony.NP.Trophies.AwardTrophy (trophyId) == Sony.NP.ErrorCode.NP_OK) {
			
		}
		else {
			RequestTrophyInfo ();
		}
#endif
	}

	private static csTrophy _instance = null;

	public static csTrophy instance {
		get {
			if (_instance == null)
				_instance = new csTrophy ();
			return _instance;
		}
	}

}
