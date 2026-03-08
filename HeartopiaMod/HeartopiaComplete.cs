using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using StringComparison = System.StringComparison;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using MelonLoader;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeartopiaMod;

public class HeartopiaComplete : MelonMod
{
	private enum AutoFarmCookState
	{
		Idle,
		Farming,
		TeleportingToCook,
		WaitingForLoad,
		Cooking
	}

	public struct POINT
	{
		public int X;

		public int Y;
	}

	private class FarmLocation
	{
		public string Name;

		public Vector3 Position;

		public string Type;

		public FarmLocation(string name, Vector3 position, string type)
		{
			Name = name;
			Position = position;
			Type = type;
		}
	}

	private enum AutoFarmState
	{
		Idle,
		ScanningForNodes,
		TeleportingToNode,
		Collecting,
		MovingToLocation,
		LoadingArea,
		WaitingForNodes,
		EquippingAxe,
		TreeCollecting,
		EquippingNet,
		InsectCollecting,
		OreCollecting,
		StoneCollecting
	}

	private bool showOreRadar;

	private static readonly Vector3[] orePositions = new Vector3[20]
	{
		new Vector3(130.86f, 21.51f, -6.17f),
		new Vector3(142.02f, 21.83f, -37.74f),
		new Vector3(110.42f, 20.84f, -63.8f),
		new Vector3(-131.39f, 19.09f, -70.01f),
		new Vector3(-152.19f, 20.89f, -85.69f),
		new Vector3(-168.97f, 19.84f, -33.69f),
		new Vector3(-145.3f, 20.2f, -16.3f),
		new Vector3(-175.01f, 20.31f, 6.77f),
		new Vector3(-178.51f, 21.39f, 66.8f),
		new Vector3(-98.24f, 20.2f, 170.98f),
		new Vector3(-73.71f, 20.07f, 149.82f),
		new Vector3(-26.57f, 19.97f, 161.18f),
		new Vector3(-22.22f, 20.05f, 131.14f),
		new Vector3(21.55f, 21.49f, 146.35f),
		new Vector3(35.61f, 20.93f, 126.96f),
		new Vector3(81.12f, 20.44f, 135.52f),
		new Vector3(141.95f, 22.99f, 78.47f),
		new Vector3(115.74f, 20.82f, -106.62f),
		new Vector3(121.11f, 23.18f, 43.67f),
		new Vector3(142.27f, 23.01f, 27.56f)
	};

	private System.Collections.Generic.Dictionary<Vector3, float> oreCooldowns = new System.Collections.Generic.Dictionary<Vector3, float>();

	private const float oreCooldownDuration = 300f;

	private System.Collections.Generic.Dictionary<Vector3, float> stoneCooldowns = new System.Collections.Generic.Dictionary<Vector3, float>();

	private const float stoneCooldownDuration = 300f;

	private bool showStoneRadar;

	private static readonly Vector3[] stonePositions = new Vector3[34]
	{
		new Vector3(-31.36f, 20.02f, 115.46f),
		new Vector3(-10.6f, 21.4f, 107.93f),
		new Vector3(16.32f, 21.34f, 146.61f),
		new Vector3(15.69f, 21.34f, 102.43f),
		new Vector3(48.21f, 20.68f, 96.87f),
		new Vector3(66.29f, 20.48f, 138.99f),
		new Vector3(96.28f, 23.28f, 70.82f),
		new Vector3(142.14f, 22.95f, 65.56f),
		new Vector3(97.33f, 22.64f, 50.28f),
		new Vector3(96.67f, 22.74f, 31.21f),
		new Vector3(143.01f, 22.9f, 21.73f),
		new Vector3(97.48f, 22.75f, 14.92f),
		new Vector3(92.79f, 21.53f, -16.12f),
		new Vector3(144.35f, 21.22f, -31.42f),
		new Vector3(90.14f, 21.57f, -34.13f),
		new Vector3(80.59f, 20.89f, -65.56f),
		new Vector3(126.48f, 21.07f, -99.65f),
		new Vector3(76.87f, 20.66f, -81.33f),
		new Vector3(-95.54f, 19.86f, -79.13f),
		new Vector3(-109.09f, 19.02f, -64.32f),
		new Vector3(-144.49f, 19.7f, -95.58f),
		new Vector3(-119f, 19.77f, -45.61f),
		new Vector3(-165.46f, 19.52f, -42.18f),
		new Vector3(-125.46f, 19.85f, -18.27f),
		new Vector3(-124.2f, 21.67f, -2.32f),
		new Vector3(-173.92f, 20.44f, -1.36f),
		new Vector3(-127.76f, 20.71f, 17.58f),
		new Vector3(-130.29f, 22.19f, 40.89f),
		new Vector3(-176.88f, 21.33f, 47.11f),
		new Vector3(-133.8f, 21.35f, 64.03f),
		new Vector3(-96.48f, 20.7f, 115.38f),
		new Vector3(-84.17f, 20.22f, 120.82f),
		new Vector3(-110.66f, 20.03f, 163.54f),
		new Vector3(-51.85f, 20.18f, 119.26f)
	};

	private HashSet<GameObject> pendingDestroyMarkerObjects = new HashSet<GameObject>();

	private const string REPAIR_KIT_SPRITE = "ui_item_normal_p_toolrestorer_toolrestorer_1";

	private const string BAG_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/top_right_layout@go@t/menu_bar@go/bag@go@btn@frame";

	private const string USE_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/tip@w@t/operate@go/operate1@btn";

	private const string CLOSE_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/close@btn";

	private const string SCROLL_CONTENT_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/bag1@unbreakscroll/Content";

	private const string PLAYER_PATH = "p_player_skeleton(Clone)";

	private const string LOCAL_PLAYER_PATH = "LocalPlayer";

	private const string MAIN_CAMERA_PATH = "GameApp/startup_root(Clone)/Main Camera";

	private const string INTERACTION_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";

	private const string TOAST_PANEL_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Tip/TipPanel(Clone)/ToastPanel(Clone)/toasts@t";

	private const float CachedObjectRetryInterval = 0.25f;

	private const float ActiveImageCacheRefreshInterval = 0.1f;

	private const float CooldownCleanupInterval = 0.25f;

	private const float BirdVacuumInterval = 0.25f;

	private const float ToolToastPollInterval = 0.25f;

	private const float EquippedToolScanInterval = 0.25f;

	private const float SceneObjectCacheRefreshInterval = 0.25f;

	private const float CullUiRefreshInterval = 0.5f;

	private bool isRepairing;

	private int repairStep;

	private float stepTimer;

	private int scrollAttempts;

	private const int MAX_SCROLL_ATTEMPTS = 30;

	private bool toolDurabilityDepleted;

	private bool toolDurabilityWasActive;

	private bool noThrowPositionDetected;

	private bool noThrowPositionWasActive;

	private bool noThrowRecoveryActive;

	private float noThrowRecoveryStartTime;

	private int noThrowRecoveryKeyIndex = -1;

	private const float noThrowRecoveryHoldTime = 0.5f;

	private bool noThrowWaitingToRetry;

	private float noThrowRetryTime;

	private const string TOAST_TEXT_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Tip/TipPanel(Clone)/ToastPanel(Clone)/toasts@t/ToastTextWidget(Clone)/AniRoot@ani/root_visible@go/root_visible/value@txt";

	private const string BOTTOM_DIALOG_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Tip/TipPanel(Clone)/BottomDialogPanel(Clone)";

	private float bottomDialogClickTimer;

	private const float BOTTOM_DIALOG_CLICK_INTERVAL = 0.3f;

	private GameObject cachedToastTextObj;

	private bool autoRepairOnDurability;

	private bool autoRepairOnDurabilityFarm;

	private bool farmSettingsConfirmed;

	private bool isAutoRepairRunning;

	private int autoRepairUseCount;

	private float autoRepairWaitTimer;

	private bool autoRepairWaiting;

	private float savedGameSpeedRepair = 1f;

	private bool standaloneAutoEatEnabled;

	private bool autoSnowEnabled;

	private float nextSnowClickTime;

	private bool eatStartedWithFarmActive;

	private bool farmPausedBySystem;

	private bool farmCookTransitionPending;

	private bool mandarinIncludeTimer;

	private Texture2D lineTexture;

	private bool appleIncludeTimer;

	private int treeClickCount;

	private float treeClickTimer;

	private int treeClicksRequired = 1;

	public static bool OverridePlayerPosition;

	public static Vector3 OverridePosition;

	public static bool OverrideCameraPosition;

	public static Vector3 CameraOverridePos;

	public static Quaternion CameraOverrideRot;

	public static bool OverridePlayerRotation;

	public static Quaternion PlayerOverrideRot;

	private int cameraOverrideFramesRemaining;

	public bool showMenu = true;

	private bool showHotkeyManager;

	private Rect hotkeyManagerRect = new Rect(470f, 50f, 500f, 780f);

	private string listeningForHotkey = "";

	private bool hotkeyJustAssigned;

	private Vector2 hotkeyScrollPos = Vector2.zero;

	private System.Collections.Generic.Dictionary<string, KeyCode> hotkeys = new System.Collections.Generic.Dictionary<string, KeyCode>();

	private Rect windowRect = new Rect(50f, 50f, 400f, 600f);

	private Vector2 windowScrollPos = Vector2.zero;

	private bool isResizingWindow;

	private bool windowHeightOverridden;

	private float windowResizeDragStartY;

	private float windowResizeDragStartH;

	private const float WINDOW_MIN_HEIGHT = 300f;

	private System.Collections.Generic.Dictionary<int, float> tabWindowHeights = new System.Collections.Generic.Dictionary<int, float>();

	private int selectedTab;

	private bool autoFarmCookActive;

	private string autoFarmCookMasterHours = "0";

	private string autoFarmCookMasterMinutes = "0";

	private string autoFarmCookMasterSeconds = "0";

	private float autoFarmCookMasterTotal;

	private float autoFarmCookMasterRemaining;

	private bool autoFarmCookMasterActive;

	private float autoFarmCookMasterStartTime;

	private bool autoFarmCookMasterSetPressed;

	private bool autoFarmCookMasterResetPressed;

	private Vector3 cookingPoint = Vector3.zero;

	private bool cookingPointSet;

	private string farmBeforeCookHours = "0";

	private string farmBeforeCookMinutes = "0";

	private string farmBeforeCookSeconds = "0";

	private float farmBeforeCookTotal;

	private float farmBeforeCookRemaining;

	private bool farmBeforeCookActive;

	private float farmBeforeCookStartTime;

	private float farmBeforeCookPauseTime;

	private bool farmBeforeCookSetPressed;

	private bool farmBeforeCookResetPressed;

	private string autoFarmCookStatus = "Idle";

	private AutoFarmCookState farmCookState;

	private float farmCookStateTimer;

	private string previousFocusedControlMaster = "";

	private string previousFocusedControlFarmCook = "";

	private float autoFarmCookFarmSpeed = 5f;

	private float autoFarmCookCookSpeed = 5f;

	public bool wasMouseOverMenuLastFrame;

	private int teleportFramesRemaining;

	private Vector3 lastKnownPosition;

	private bool monitorPosition;

	private System.Collections.Generic.List<FarmLocation> farmLocations = new System.Collections.Generic.List<FarmLocation>
	{
		new FarmLocation("Black Truffle Spawn", new Vector3(272.1f, 12.7f, 98.2f), "truffle"),
		new FarmLocation("Oyster Spawn", new Vector3(-139.8f, 21.3f, 205.2f), "oyster"),
		new FarmLocation("Penny Bun Spawn", new Vector3(176.9f, 25.9f, 59.8f), "pennyBun"),
		new FarmLocation("ShiiTake Spawn", new Vector3(57f, 18.3f, -131.5f), "shiitake"),
		new FarmLocation("Button Spawn", new Vector3(-156.3f, 18.8f, -115.2f), "button"),
		new FarmLocation("Blueberry Field", new Vector3(-114.2f, 20.1f, 142f), "BBerry"),
		new FarmLocation("Raspberry Field", new Vector3(-162.2f, 23.6f, 86.2f), "Rberry"),
		new FarmLocation("Mandarin Spawn", new Vector3(-109f, 20.9f, -102.2f), "MTree"),
		new FarmLocation("Apple Spawn", new Vector3(110f, 24.4f, 78.6f), "ATree"),
		new FarmLocation("Apple Spawn2", new Vector3(78.9f, 22.1f, 114.7f), "ATree"),
		new FarmLocation("Ore Spawn 1", new Vector3(-112.48f, 20.1f, 137f), "ore"),
		new FarmLocation("Ore Spawn 2", new Vector3(7.39f, 21.38f, 127.93f), "ore"),
		new FarmLocation("Ore Spawn 3", new Vector3(121.77f, 22.86f, 69.03f), "ore"),
		new FarmLocation("Ore Spawn 4", new Vector3(114.69f, 21.42f, -21.09f), "ore"),
		new FarmLocation("Ore Spawn 5", new Vector3(-131.61f, 19.13f, -97.31f), "ore"),
		new FarmLocation("Stone Spawn 1", new Vector3(-31.36f, 20.02f, 115.46f), "stone"),
		new FarmLocation("Stone Spawn 2", new Vector3(48.21f, 20.68f, 96.87f), "stone"),
		new FarmLocation("Stone Spawn 3", new Vector3(96.28f, 23.28f, 70.82f), "stone"),
		new FarmLocation("Stone Spawn 4", new Vector3(92.79f, 21.53f, -16.12f), "stone"),
		new FarmLocation("Stone Spawn 5", new Vector3(-109.09f, 19.02f, -64.32f), "stone"),
		new FarmLocation("Stone Spawn 6", new Vector3(-125.46f, 19.85f, -18.27f), "stone"),
		new FarmLocation("Stone Spawn 7", new Vector3(-130.29f, 22.19f, 40.89f), "stone"),
		new FarmLocation("Stone Spawn 8", new Vector3(96.18f, 20.61f, -89.98f), "stone"),
		new FarmLocation("Stone Spawn 9", new Vector3(53.7f, 20.54f, 120.73f), "stone"),
		new FarmLocation("Stone Spawn 10", new Vector3(-158.57f, 21.4f, 56.94f), "stone")
	};

	private System.Collections.Generic.Dictionary<string, float> locationCooldowns = new System.Collections.Generic.Dictionary<string, float>();

	private const float BLACK_TRUFFLE_COOLDOWN = 910f;

	private bool truffleWasOnCooldown;

	private static readonly Vector3 BLACK_TRUFFLE_POSITION = new Vector3(272.1f, 12.7f, 98.2f);

	private float truffleInternalCooldown;

	private System.Collections.Generic.Dictionary<string, Vector3> fastTravelLocations = new System.Collections.Generic.Dictionary<string, Vector3>
	{
		{
			"Black Truffle Spawn",
			new Vector3(272.1f, 12.7f, 98.2f)
		},
		{
			"Oyster Spawn",
			new Vector3(-139.8f, 21.3f, 205.2f)
		},
		{
			"Penny Bun Spawn",
			new Vector3(176.9f, 25.9f, 59.8f)
		},
		{
			"ShiiTake Spawn",
			new Vector3(57f, 18.3f, -131.5f)
		},
		{
			"Button Spawn",
			new Vector3(-156.3f, 18.8f, -115.2f)
		},
		{
			"Big Blueberry Field",
			new Vector3(-114.2f, 20.1f, 142f)
		},
		{
			"Raspberry Field",
			new Vector3(-162.2f, 23.6f, 86.2f)
		},
		{
			"Mandarin Spawn",
			new Vector3(-109f, 20.9f, -102.2f)
		},
		{
			"Apple Spawn",
			new Vector3(110f, 24.4f, 78.6f)
		}
	};

	private System.Collections.Generic.Dictionary<string, Vector3> npcLocations = new System.Collections.Generic.Dictionary<string, Vector3>
	{
		{
			"Dorothee (Clothing)",
			new Vector3(-15.9f, 33.7f, 19.1f)
		},
		{
			"Bob (Furniture)",
			new Vector3(-6.5f, 33.5f, 17.9f)
		},
		{
			"Massimo (Town) (Cooking)",
			new Vector3(-12f, 31.6f, 43.2f)
		},
		{
			"Massimo [EVENT] (Cooking)",
			new Vector3(-55.6f, 10.7f, 254.2f)
		},
		{
			"Vanya (Fishing)",
			new Vector3(26.5f, 31.8f, 36.5f)
		},
		{
			"Naniwa (Insect Catching)",
			new Vector3(50f, 28.7f, 10.5f)
		},
		{
			"Blanc (Gardening)",
			new Vector3(33.8f, 30.7f, -18f)
		},
		{
			"Blanc [EVENT] (Gardening)",
			new Vector3(-43.2f, 10.8f, 253.2f)
		},
		{
			"Baily J (Bird Watching)",
			new Vector3(11f, 37.1f, 6.5f)
		},
		{
			"Mrs.Joan (Pet Caring)",
			new Vector3(2.7f, 33.7f, 8.9f)
		},
		{
			"Ka Ching (General Store)",
			new Vector3(-62.3f, 28f, 60.5f)
		},
		{
			"Doris (Rain/Snowfall)",
			new Vector3(-60f, 30.5f, 3.4f)
		},
		{
			"Doris (Meteor Shower)",
			new Vector3(6f, 22.9f, 199.4f)
		},
		{
			"Azure [Event] (Fashion Wave)",
			new Vector3(-33.6f, 12.6f, 239.1f)
		}
	};

	private System.Collections.Generic.Dictionary<string, Vector3> eventLocations = new System.Collections.Generic.Dictionary<string, Vector3>
	{
		{
			"Bug Catching",
			new Vector3(7.2f, 22.8f, 183.6f)
		},
		{
			"Fishing",
			new Vector3(-46.4f, 10.7f, -134.1f)
		},
		{
			"Bird Watching",
			new Vector3(-19.4f, 12.3f, -126.9f)
		},
		{
			"Yello Duck Jump Puzzle Challenge",
			new Vector3(-184f, 10.7f, -159.7f)
		},
		{
			"Bubble Machine Challenge",
			new Vector3(-155.8f, 10.8f, -162.4f)
		}
	};

	private System.Collections.Generic.Dictionary<string, Vector3> animalLocations = new System.Collections.Generic.Dictionary<string, Vector3>
	{
		{
			"Deer",
			new Vector3(187.12148f, 25.393492f, 30.365686f)
		},
		{
			"Panda",
			new Vector3(165.35306f, 24.739582f, -91.25646f)
		},
		{
			"Otter",
			new Vector3(-0.40101618f, 13.28f, -149.19249f)
		},
		{
			"Alpaca",
			new Vector3(-128.86902f, 18.01554f, -134.11234f)
		},
		{
			"Fox",
			new Vector3(-185f, 19.5f, -40f)
		},
		{
			"Ferret",
			new Vector3(-141.3f, 26.8f, 97.8f)
		},
		{
			"Capybara",
			new Vector3(-124.1f, 22.3f, 208.7f)
		},
		{
			"Bunny",
			new Vector3(-92.3f, 23.3f, -14.8f)
		}
	};

	private System.Collections.Generic.Dictionary<string, Vector3> plotLocations = new System.Collections.Generic.Dictionary<string, Vector3>();

	private Vector2 fastTravelScrollPosition;

	private int teleportSubTab = 1;

	private HashSet<string> teleportDeleteChecked = new HashSet<string>();

	private bool teleportAddPending;

	private string teleportAddName = "";

	private Vector3 teleportAddPosition = Vector3.zero;

	private Rect teleportAddWindowRect = new Rect(400f, 300f, 260f, 160f);

	private string configSaveStatus = "";

	private Color configSaveStatusColor = Color.white;

	private string selectedConfigName = "Default";

	private System.Collections.Generic.List<string> configFiles = new System.Collections.Generic.List<string>();

	private bool configNewPending;

	private string configNewName = "";

	private Vector3 manualPosition = Vector3.zero;

	private string manualPosXStr = "";

	private string manualPosYStr = "";

	private string manualPosZStr = "";

	private float manualPositionStep = 1f;

	private string manualStepStr = "1.00";

	private bool manualLock;

	private float forwardTeleportDistance = 0.5f;

	private float upTeleportDistance = 3f;

	private bool cullUIEnabled = true;

	private CanvasRenderer cachedCanvasRenderer;

	public static System.Collections.Generic.List<string> discoveredItems = new System.Collections.Generic.List<string>();

	public static System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Transform>> slotCache = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Transform>>();

	private string bagSelectedID = "";

	private Vector2 bagScrollPos = Vector2.zero;

	private Vector3 homePosition = Vector3.zero;

	private bool homePositionSet;

	private bool autoFarmEnabled;

	private bool autoCookEnabled;

	private bool cookMovementEnabled;

	private bool cookingCleanupMode;

	private bool cookingPanelClosed;

	private float cookingPanelClosedTime;

	private float cookPanelCloseAttemptTime;

	private float cookPhaseStartTime;

	private float lastConfirmClickTime;

	private int cookMoveKeyIndex = -1;

	private float cookMoveKeyStartTime;

	private const float cookMoveKeyHoldTime = 0.5f;

	private bool bypassEnabled;

	internal bool overlapBypassEnabled;

	private bool overlapBypassPatched;

	private bool birdVacuumEnabled;

	private bool multiJumpEnabled;

	private int jumpCount;

	private int maxJumps = 2;

	private bool isJumping;

	private float jumpVelocityY;

	private Vector3 jumpXZVelocity = Vector3.zero;

	private Vector3 prevPlayerPositionJump = Vector3.zero;

	private const float JUMP_FORCE = 8f;

	private const float JUMP_GRAVITY = -25f;

	private const float JUMP_FORWARD_BOOST = 6f;

	private Vector3 jumpGroundDirection = Vector3.zero;

	private float jumpGroundSpeed;

	private float gameSpeed = 1f;

	private float nextFarmTime;

	private float nextCookTime;

	private readonly float baseFarmPeriod = 1f;

	private readonly float baseCookPeriod = 0.5f;

	private GameObject cacheStatusAnim;

	private GameObject cacheCookUI;

	private GameObject cacheSkeletonBody;

	private bool collectMushrooms = true;

	private bool collectBerries = true;

	private bool collectOther;

	private GameObject radarContainer;

	private bool isRadarActive;

	private bool showOysterRadar;

	private bool showButtonRadar;

	private bool showPennyBunRadar;

	private bool showShiitakeRadar;

	private bool showTruffleRadar;

	private bool showTruffleCooldownPopup;

	private string truffleCooldownPopupAction = "";

	private Rect truffleCooldownPopupRect = new Rect(0f, 0f, 480f, 200f);

	private bool skipTrufflePopup;

	private bool showBlueberryRadar;

	private bool showRaspberryRadar;

	private bool showBubbleRadar;

	private bool showInsectRadar;

	private bool showFishRadar;

	private float lastScanTime;

	private const float scanInterval = 2f;

	private const float blueberryRadarRange = 80f;

	private const float raspberryRadarRange = 80f;

	private bool showCustomRadar;

	private bool showAppleRadar;

	private System.Collections.Generic.Dictionary<GameObject, GameObject> markerToTarget = new System.Collections.Generic.Dictionary<GameObject, GameObject>();

	private System.Collections.Generic.Dictionary<int, GameObject> trackedObjectMarkers = new System.Collections.Generic.Dictionary<int, GameObject>();

	private System.Collections.Generic.Dictionary<int, float> blueberryCooldowns = new System.Collections.Generic.Dictionary<int, float>();

	private System.Collections.Generic.Dictionary<int, float> blueberryHideUntil = new System.Collections.Generic.Dictionary<int, float>();

	private System.Collections.Generic.Dictionary<int, float> blueberryJustCollected = new System.Collections.Generic.Dictionary<int, float>();

	private float blueberryCooldownDuration = 125f;

	private const float blueberryHideDelay = 10f;

	private const float blueberryCollectDelay = 4f;

	private Button lastBlueberryButton;

	private System.Collections.Generic.Dictionary<int, float> raspberryCooldowns = new System.Collections.Generic.Dictionary<int, float>();

	private System.Collections.Generic.Dictionary<int, float> raspberryHideUntil = new System.Collections.Generic.Dictionary<int, float>();

	private System.Collections.Generic.Dictionary<int, float> raspberryJustCollected = new System.Collections.Generic.Dictionary<int, float>();

	private float raspberryCooldownDuration = 125f;

	private const float raspberryHideDelay = 10f;

	private const float raspberryCollectDelay = 4f;

	private System.Collections.Generic.Dictionary<int, float> customCooldowns = new System.Collections.Generic.Dictionary<int, float>();

	private System.Collections.Generic.Dictionary<int, float> customHideUntil = new System.Collections.Generic.Dictionary<int, float>();

	private System.Collections.Generic.Dictionary<int, float> customJustCollected = new System.Collections.Generic.Dictionary<int, float>();

	private float customCooldownDuration = 120f;

	private System.Collections.Generic.Dictionary<int, float> appleCooldowns = new System.Collections.Generic.Dictionary<int, float>();

	private System.Collections.Generic.Dictionary<int, float> appleHideUntil = new System.Collections.Generic.Dictionary<int, float>();

	private System.Collections.Generic.Dictionary<int, float> appleJustCollected = new System.Collections.Generic.Dictionary<int, float>();

	private float appleCooldownDuration = 120f;

	private Button lastMandarinButton;

	private bool axeEquipped;

	private int axeEquipStep;

	private float axeEquipTimer;

	private bool axeUsedThisNode;

	private const string TOOLBOX_PARENT_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/bottom_right_layout@go/handable_bar@go";

	private const string SKILL_BAR_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go";

	private const string TOOLBOX_SPRITE = "ui_hud_icon_toolbox";

	private const string AXE_SPRITE = "ui_item_normal_p_axe_axe001";

	private Button lastRaspberryButton;

	private bool axeEquippedForFarm;

	private float axeEquipWaitTimer;

	private Vector3 pendingTreeNode = Vector3.zero;

	private bool netEquippedForFarm;

	private float netEquipWaitTimer;

	private Vector3 pendingInsectNode = Vector3.zero;

	private GameObject trackedInsectTarget;

	private const int INSECT_CLICK_COUNT = 3;

	private int insectClicksRemaining;

	private float insectClickInterval = 0.2f;

	private float insectClickIntervalTimer;

	private float insectInRangeTimer;

	private bool autoFarmActive;

	private string autoFarmStatus = "Idle";

	private float autoFarmTimer;

	private int currentLocationIndex;

	private AutoFarmState farmState;

	private Vector3 lastNodePosition = Vector3.zero;

	private System.Collections.Generic.Dictionary<Vector3, float> recentlyVisitedNodes = new System.Collections.Generic.Dictionary<Vector3, float>();

	private const float nodeVisitCooldown = 15f;

	private bool autoCollectClickedSinceArrival;

	private int cameraRotationAttempts;

	private const int maxCameraRotationAttempts = 3;

	private float cameraStuckDisplayTimer;

	private float noTogglesFlashEndTime;

	private const float NO_TOGGLES_FLASH_DURATION = 2f;

	private bool bubbleSuspensionActive;

	private float bubbleSuspensionTimer;

	private Vector3 bubbleSuspensionReturnPosition = Vector3.zero;

	private Vector3 bubbleSuspensionTargetPosition = Vector3.zero;

	private const float BUBBLE_SUSPENSION_MAX_TIMEOUT = 10f;

	private float areaLoadDelay = 4f;

	private float collectDelay = 3f;

	private Vector3[] blueberryPositions = new Vector3[72]
	{
		new Vector3(-5.86f, 23.17f, 99.33f),
		new Vector3(-14.15f, 22.26f, 105.27f),
		new Vector3(-28.76f, 20.56f, 113.32f),
		new Vector3(-40.26f, 20.28f, 115.89f),
		new Vector3(-58.97f, 20.68f, 117.67f),
		new Vector3(-65.91f, 20.14f, 123.47f),
		new Vector3(-78.43f, 20.29f, 121.14f),
		new Vector3(-93.45f, 20.52f, 118.26f),
		new Vector3(21.94f, 22.14f, 98.96f),
		new Vector3(37.23f, 20.74f, 100.19f),
		new Vector3(47.98f, 21.6f, 94.41f),
		new Vector3(64.27f, 21f, 94.7f),
		new Vector3(76.87f, 20.5f, 97.59f),
		new Vector3(80.03f, 20.47f, 108.47f),
		new Vector3(74.95f, 20.64f, 137.79f),
		new Vector3(45.61f, 20.67f, 141.06f),
		new Vector3(24.01f, 21.66f, 146.53f),
		new Vector3(9.77f, 21.48f, 147.94f),
		new Vector3(-23.05f, 20.09f, 158.1f),
		new Vector3(-44.83f, 19.96f, 164.72f),
		new Vector3(97.88f, 22.73f, 52.9f),
		new Vector3(100.22f, 22.88f, 43.81f),
		new Vector3(97.27f, 23.1f, 67.74f),
		new Vector3(121.26f, 23.08f, 84.34f),
		new Vector3(137.91f, 23.15f, 82.24f),
		new Vector3(142.78f, 22.95f, 63.66f),
		new Vector3(123.6f, 22.89f, 43.15f),
		new Vector3(96.94f, 22.82f, 28.91f),
		new Vector3(97.84f, 22.82f, 18.08f),
		new Vector3(97.85f, 22.83f, 7.06f),
		new Vector3(103.39f, 22.97f, 1.14f),
		new Vector3(110.07f, 21.81f, -11.87f),
		new Vector3(124.84f, 22.04f, -4.28f),
		new Vector3(93.88f, 21.75f, -22.81f),
		new Vector3(89.69f, 21.88f, -30.47f),
		new Vector3(93.98f, 21.57f, -41.11f),
		new Vector3(89.38f, 20.78f, -58.92f),
		new Vector3(82.51f, 20.87f, -63.06f),
		new Vector3(75.68f, 20.65f, -76.41f),
		new Vector3(76.12f, 20.53f, -86.39f),
		new Vector3(-102.05f, 19.36f, -70.15f),
		new Vector3(-96.11f, 19.69f, -77.12f),
		new Vector3(-91.35f, 19.47f, -92.45f),
		new Vector3(-111.74f, 19.18f, -60.99f),
		new Vector3(-117.23f, 19.84f, -54.52f),
		new Vector3(-118.64f, 19.95f, -42.71f),
		new Vector3(-120.71f, 20.37f, -28.66f),
		new Vector3(-123.18f, 19.91f, -26.54f),
		new Vector3(-127.92f, 21.14f, -3.41f),
		new Vector3(-129.59f, 20.66f, 27.85f),
		new Vector3(-132.93f, 21.48f, 48.36f),
		new Vector3(-131.08f, 21.88f, 66.78f),
		new Vector3(-132.79f, 21.7f, 75.47f),
		new Vector3(-135.89f, 23.12f, 86.09f),
		new Vector3(-16.93f, 20.17f, 140.75f),
		new Vector3(-68.31f, 20.36f, 143.23f),
		new Vector3(-82.89f, 20.23f, 159.33f),
		new Vector3(-97.04f, 20.14f, 165.01f),
		new Vector3(-116.84f, 20.05f, 148.01f),
		new Vector3(-112.68f, 20.21f, 124.94f),
		new Vector3(-105.49f, 20.18f, 119.81f),
		new Vector3(31.73f, 21.5f, 124.29f),
		new Vector3(141.92f, 23.06f, 24.95f),
		new Vector3(141.98f, 22.85f, 8.89f),
		new Vector3(149.34f, 20.9f, -25.04f),
		new Vector3(126.56f, 21.47f, -57.81f),
		new Vector3(109.28f, 21.17f, -61.6f),
		new Vector3(112.94f, 20.65f, -109.74f),
		new Vector3(-125.76f, 21.13f, 5.11f),
		new Vector3(-123.9f, 21.98f, 19.82f),
		new Vector3(5.07f, 23.09f, 97.91f),
		new Vector3(127.5f, 21.23f, -84.44f)
	};

	private Vector3[] raspberryPositions = new Vector3[17]
	{
		new Vector3(-168.1f, 20.1f, -44.82f),
		new Vector3(-159.86f, 19.99f, -60.52f),
		new Vector3(-135.03f, 18.95f, -70.75f),
		new Vector3(-198.25f, 21.78f, -71.53f),
		new Vector3(-124.88f, 19.07f, -113.42f),
		new Vector3(-106.8f, 19.11f, -104.88f),
		new Vector3(-153.52f, 20.7f, -15.07f),
		new Vector3(-173.6f, 20.71f, -7.49f),
		new Vector3(-189.19f, 20.02f, 8.1f),
		new Vector3(-176.01f, 20.65f, 12.34f),
		new Vector3(-201.96f, 19.37f, -18.05f),
		new Vector3(-159.2f, 20.92f, 30.83f),
		new Vector3(-178.5f, 21.6f, 43.58f),
		new Vector3(-193.46f, 23.25f, 38.61f),
		new Vector3(-177.76f, 21.35f, 68.47f),
		new Vector3(-163.76f, 21.49f, 79.07f),
		new Vector3(-160.83f, 19.05f, -103.41f)
	};

	private Vector3[] mandarinPositions = new Vector3[27]
	{
		new Vector3(-36.34f, 20.18f, 115.65f),
		new Vector3(-56.55f, 20.18f, 120.67f),
		new Vector3(-65.73f, 20.92f, 120.2f),
		new Vector3(-66.84f, 20.37f, 139.3f),
		new Vector3(-32.52f, 20.18f, 160.38f),
		new Vector3(-94.02f, 20.18f, 166.78f),
		new Vector3(-81.36f, 20.73f, 118.9f),
		new Vector3(-95.85f, 20.59f, 118.67f),
		new Vector3(-114.38f, 20.37f, 128.72f),
		new Vector3(-131.08f, 22.35f, 76.65f),
		new Vector3(-131.34f, 22f, 69.88f),
		new Vector3(-127.13f, 23.02f, 40.54f),
		new Vector3(-176.81f, 21.49f, 38.67f),
		new Vector3(-155.47f, 20.69f, 30.68f),
		new Vector3(-126.61f, 21.9f, 23.35f),
		new Vector3(-174.26f, 20.42f, 9.26f),
		new Vector3(-121.27f, 22.28f, -5.92f),
		new Vector3(-125.4f, 21.42f, -8.61f),
		new Vector3(-123.38f, 20.23f, -22.64f),
		new Vector3(-120.61f, 20.38f, -30.04f),
		new Vector3(-117.51f, 19.93f, -50.84f),
		new Vector3(-134.72f, 19.21f, -66.5f),
		new Vector3(-159.54f, 20.15f, -64.13f),
		new Vector3(-107.53f, 19.21f, -66.71f),
		new Vector3(-94.39f, 19.51f, -89.31f),
		new Vector3(-139.07f, 19.35f, -105.9f),
		new Vector3(-92.92f, 19.14f, -95.43f)
	};

	private Vector3[] applePositions = new Vector3[27]
	{
		new Vector3(75.23f, 20.61f, -90.56f),
		new Vector3(73.31f, 20.56f, -78.31f),
		new Vector3(124.84f, 21.33f, -89.82f),
		new Vector3(84.79f, 20.71f, -65.84f),
		new Vector3(92.11f, 21.71f, -44.37f),
		new Vector3(108.99f, 21.61f, -53.08f),
		new Vector3(130.79f, 21.63f, -42.09f),
		new Vector3(92.63f, 21.77f, -20.51f),
		new Vector3(105.58f, 21.65f, -15.25f),
		new Vector3(106.65f, 22.84f, 0.59f),
		new Vector3(94.72f, 22.51f, 5.86f),
		new Vector3(141.55f, 22.9f, 17.7f),
		new Vector3(94.16f, 22.32f, 28.67f),
		new Vector3(112.89f, 22.93f, 39.89f),
		new Vector3(97.42f, 22.89f, 45.89f),
		new Vector3(94.29f, 22.25f, 55.3f),
		new Vector3(141.46f, 22.95f, 74.86f),
		new Vector3(98.35f, 23f, 75.01f),
		new Vector3(75.8f, 20.71f, 93.52f),
		new Vector3(67.58f, 20.83f, 94.39f),
		new Vector3(63.39f, 20.57f, 139.33f),
		new Vector3(43.95f, 20.62f, 98.4f),
		new Vector3(36.55f, 20.65f, 116.08f),
		new Vector3(29.03f, 22.64f, 96.38f),
		new Vector3(18.62f, 21.6f, 146.54f),
		new Vector3(8.81f, 23.24f, 97.1f),
		new Vector3(-15.95f, 22.96f, 102.76f)
	};

	private bool energyWarningEnabled;

	private int currentEnergy = -1;

	private int maxEnergy = -1;

	private float lastEnergyCheckTime;

	private const float ENERGY_CHECK_INTERVAL = 1f;

	private const string ENERGY_TEXT_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/top_left_layout@go/energy_bar@go@w/root/energy_progress@go/energy_more@slider/energy_progress@txt";

	private GameObject cachedEnergyTextObj;

	private Component cachedEnergyTextComponent;

	private Il2CppSystem.Reflection.PropertyInfo cachedEnergyTextProperty;

	private bool autoEatEnabled;

	private bool isEating;

	private int eatStep;

	private float eatStepTimer;

	private int eatScrollAttempts;

	private const int MAX_EAT_SCROLL_ATTEMPTS = 30;

	private int eatEnergyThreshold = 20;

	private System.Collections.Generic.List<string> selectedFoods = new System.Collections.Generic.List<string>();

	private int currentFoodIndex;

	private bool showOutOfFoodPopup;

	private float outOfFoodPopupTimer;

	private bool showFoodDropdown;

	private Vector2 foodDropdownScroll = Vector2.zero;

	private bool foodRescanPending;

	private float foodRescanTime;

	private float savedGameSpeed = 5f;

	private string autoFarmDurationHours = "0";

	private string autoFarmDurationMinutes = "0";

	private string autoFarmDurationSeconds = "0";

	private float autoFarmDurationTotal;

	private float autoFarmDurationRemaining;

	private bool autoFarmDurationActive;

	private float autoFarmDurationStartTime;

	private bool setButtonPressed;

	private bool resetButtonPressed;

	private string previousFocusedControl = "";

	private int previousSelectedTab = -1;

	private Button lastAppleButton;

	private static readonly Vector2[] cookMoveDirections = new Vector2[4]
	{
		new Vector2(1f, 0f),
		new Vector2(0f, -1f),
		new Vector2(-1f, 0f),
		new Vector2(0f, 1f)
	};

	private object cachedInputManager;

	private System.Reflection.MethodInfo cachedSendMoveMethod;

	private System.Reflection.MethodInfo cachedGetMoveMethod;

	private System.Reflection.PropertyInfo cachedMoveInputProperty;

	private bool inputManagerSearched;

	private const string MAIN_JOY_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w";

	private bool userDataDirVerified;

	private static readonly HashSet<string> configBlacklist = new HashSet<string>
	{
		"isRepairing", "repairStep", "stepTimer", "scrollAttempts", "isAutoRepairRunning", "autoRepairUseCount", "autoRepairWaitTimer", "autoRepairWaiting", "savedGameSpeedRepair", "toolDurabilityDepleted",
		"toolDurabilityWasActive", "isEating", "eatStep", "eatStepTimer", "eatScrollAttempts", "currentFoodIndex", "showOutOfFoodPopup", "outOfFoodPopupTimer", "showFoodDropdown", "savedGameSpeed",
		"foodRescanPending", "foodRescanTime", "autoFarmActive", "autoFarmTimer", "autoFarmStatus", "currentLocationIndex", "autoCollectClickedSinceArrival", "cameraRotationAttempts", "cameraStuckDisplayTimer", "axeEquippedForFarm",
		"axeEquipWaitTimer", "axeEquipped", "axeEquipStep", "axeEquipTimer", "axeUsedThisNode", "noTogglesFlashEndTime", "truffleWasOnCooldown", "truffleInternalCooldown", "autoFarmCookActive", "autoFarmCookMasterActive",
		"autoFarmCookMasterStartTime", "autoFarmCookMasterSetPressed", "autoFarmCookMasterResetPressed", "farmBeforeCookActive", "farmBeforeCookStartTime", "farmBeforeCookSetPressed", "farmBeforeCookResetPressed", "farmCookState", "farmCookStateTimer", "autoFarmDurationActive",
		"autoFarmDurationStartTime", "autoFarmDurationRemaining", "autoFarmCookMasterRemaining", "farmBeforeCookRemaining", "setButtonPressed", "resetButtonPressed", "bubbleSuspensionActive", "bubbleSuspensionTimer", "cameraOverrideFramesRemaining", "equipAxePending",
		"equipAxeTime", "equipNetPending", "equipNetTime", "testMainButtonPending", "testMainButtonTime", "testMainButtonStep", "isJumping", "jumpCount", "jumpVelocityY", "cookingPanelClosed",
		"cookingPanelClosedTime", "cookMoveKeyIndex", "cookMoveKeyStartTime", "cookingCleanupMode", "cookMovementEnabled", "teleportFramesRemaining", "teleportAddPending", "overlapBypassPatched", "selectedTab", "wasMouseOverMenuLastFrame",
		"manualLock", "configNewPending", "configSaveStatus", "previousFocusedControl", "previousFocusedControlMaster", "previousFocusedControlFarmCook", "showHotkeyManager", "listeningForHotkey", "hotkeyScrollPos", "hotkeyManagerRect",
		"hotkeyCollapsedCats", "cachedToastTextObj", "cachedEnergyTextObj", "cachedEnergyTextComponent", "cachedEnergyTextProperty", "cachedPlayer", "cachedMainCameraObj", "cachedInteractionButton", "cachedInteractionButtonSource", "cachedInteractionButtonImage", "cachedInteractionButtonButton", "cachedMainCamera",
		"cachedXRayMaterial", "cachedBgMaterial", "cachedStatusStyle", "cachedWarningStyle", "cachedCanvasRenderer", "cachedCanvasRenderer2", "cachedCanvasRenderer3", "cachedInputManager", "inputManagerSearched", "cacheStatusAnim",
		"cacheCookUI", "cacheSkeletonBody", "radarContainer", "lineTexture", "lastEnergyCheckTime", "lastScanTime", "nextFarmTime", "nextCookTime", "lastAppleButton", "lastBlueberryButton",
		"objectPathCache", "objectPathNextLookupTime", "cachedActiveSpriteImages", "cachedActiveImages", "activeImageCacheValid", "nextActiveImageRefreshTime", "nextCooldownCleanupTime",
		"nextBirdVacuumTime", "nextToolToastCheckTime", "lastCullUiState", "nextCullUiRefreshTime", "expiredIntKeys", "expiredVectorKeys", "staleMarkerKeys", "markerCleanupMarkers", "staleTrackedMarkerIds",
		"cachedAxeAlreadyEquipped", "nextAxeEquippedScanTime", "cachedNetAlreadyEquipped", "nextNetEquippedScanTime", "cachedSceneObjects", "nextSceneObjectRefreshTime",
		"lastMandarinButton", "lastRaspberryButton", "gameSpeed", "lastKnownPosition", "monitorPosition", "homePosition", "homePositionSet", "lastNodePosition", "pendingTreeNode", "bagScrollPos",
		"foodDropdownScroll", "fastTravelScrollPosition", "configSaveStatusColor", "teleportAddWindowRect", "windowRect", "userDataDirVerified", "windowScrollPos", "isResizingWindow", "windowHeightOverridden", "windowResizeDragStartY",
		"windowResizeDragStartH", "previousSelectedTab", "tabWindowHeights", "treeClickCount", "treeClickTimer"
	};

	private static readonly HashSet<string> stringFieldWhitelist = new HashSet<string>
	{
		"autoFarmDurationHours", "autoFarmDurationMinutes", "autoFarmDurationSeconds", "autoFarmCookMasterHours", "autoFarmCookMasterMinutes", "autoFarmCookMasterSeconds", "farmBeforeCookHours", "farmBeforeCookMinutes", "farmBeforeCookSeconds", "bagSelectedID",
		"selectedConfigName", "manualPosXStr", "manualPosYStr", "manualPosZStr", "manualStepStr", "configNewName", "teleportAddName"
	};

	private HashSet<string> hotkeyCollapsedCats = new HashSet<string>();

	private static readonly (string id, string name, string cat)[] hotkeyActionDefs = new(string, string, string)[34]
	{
		("toggle_autofarmmcook", "Enable / Disable Auto Farm/Cook", "Auto Farm/Cook"),
		("toggle_autofarm", "Enable / Disable Auto Farm", "Auto Farm"),
		("toggle_autoeat_farm", "Toggle Auto Eat (Low Energy)", "Auto Farm"),
		("toggle_autorepair_farm", "Toggle Auto Repair (On Durability)", "Auto Farm"),
		("toggle_autocollect", "Toggle Auto Collect", "Automation"),
		("toggle_collectmush", "Toggle Collect Mushrooms", "Automation"),
		("toggle_collectberries", "Toggle Collect Berries / Bushes", "Automation"),
		("toggle_autocook", "Toggle Auto Cook", "Automation"),
		("toggle_movecook", "Toggle Move While Cooking", "Automation"),
		("toggle_bypass", "Toggle Hide UI + Player (Client Side)", "Automation"),
		("toggle_birdvac", "Toggle Bird Vacuum (Client Side)", "Automation"),
		("toggle_overlapbypass", "Toggle Bypass Overlap Building", "Automation"),
		("toggle_autosnow", "Toggle Auto Snow Sculpting", "Automation"),
		("toggle_multijump", "Toggle Multi Jump", "Automation"),
		("toggle_autoeat", "Toggle Auto Eat (Standalone)", "Automation"),
		("toggle_autorepair", "Toggle Auto Repair (Standalone)", "Automation"),
		("disable_all_automation", "Disable All", "Automation"),
		("speed_1", "Set Game Speed  1횞", "Automation"),
		("speed_2", "Set Game Speed  2횞", "Automation"),
		("speed_5", "Set Game Speed  5횞", "Automation"),
		("speed_10", "Set Game Speed 10횞", "Automation"),
		("toggle_insect", "Toggle Insects", "Radar"),
		("toggle_blueberry", "Toggle Blueberries", "Radar"),
		("toggle_raspberry", "Toggle Raspberries", "Radar"),
		("toggle_mandarin", "Toggle Mandarins", "Radar"),
		("toggle_apple", "Toggle Apples", "Radar"),
		("toggle_oyster", "Toggle Oyster Mushroom", "Radar"),
		("toggle_button", "Toggle Button Mushroom", "Radar"),
		("toggle_pennybun", "Toggle Penny Bun", "Radar"),
		("toggle_shiitake", "Toggle Shiitake", "Radar"),
		("toggle_ore", "Toggle Ore", "Radar"),
		("toggle_bubble", "Toggle Bubble Berry", "Radar"),
		("toggle_truffle", "Toggle Black Truffle", "Radar"),
		("toggle_cullui", "Toggle Hide Player ID (Client Side)", "Settings")
	};

	private const int MaxRepairScrollAttempts = 10;

	public static HeartopiaComplete Instance;

	private new static HarmonyLib.Harmony harmonyInstance;

	private Camera cachedMainCamera;

	private GameObject cachedPlayer;

	private GameObject cachedMainCameraObj;

	private GameObject cachedInteractionButton;

	private GameObject cachedInteractionButtonSource;

	private Image cachedInteractionButtonImage;

	private Button cachedInteractionButtonButton;

	private Material cachedXRayMaterial;

	private Material cachedBgMaterial;

	private GUIStyle cachedStatusStyle;

	private GUIStyle cachedWarningStyle;

	private CanvasRenderer cachedCanvasRenderer2;

	private CanvasRenderer cachedCanvasRenderer3;

	private readonly System.Collections.Generic.Dictionary<string, GameObject> objectPathCache = new System.Collections.Generic.Dictionary<string, GameObject>();

	private readonly System.Collections.Generic.Dictionary<string, float> objectPathNextLookupTime = new System.Collections.Generic.Dictionary<string, float>();

	private readonly System.Collections.Generic.Dictionary<string, Image> cachedActiveSpriteImages = new System.Collections.Generic.Dictionary<string, Image>();

	private Image[] cachedActiveImages = System.Array.Empty<Image>();

	private bool activeImageCacheValid;

	private float nextActiveImageRefreshTime;

	private GameObject[] cachedSceneObjects = System.Array.Empty<GameObject>();

	private float nextSceneObjectRefreshTime;

	private float nextCooldownCleanupTime;

	private float nextBirdVacuumTime;

	private float nextToolToastCheckTime;

	private bool? lastCullUiState;

	private float nextCullUiRefreshTime;

	private readonly System.Collections.Generic.List<int> expiredIntKeys = new System.Collections.Generic.List<int>();

	private readonly System.Collections.Generic.List<Vector3> expiredVectorKeys = new System.Collections.Generic.List<Vector3>();

	private readonly System.Collections.Generic.List<GameObject> staleMarkerKeys = new System.Collections.Generic.List<GameObject>();

	private readonly System.Collections.Generic.List<GameObject> markerCleanupMarkers = new System.Collections.Generic.List<GameObject>();

	private readonly System.Collections.Generic.List<int> staleTrackedMarkerIds = new System.Collections.Generic.List<int>();

	private bool cachedAxeAlreadyEquipped;

	private float nextAxeEquippedScanTime;

	private bool cachedNetAlreadyEquipped;

	private float nextNetEquippedScanTime;

	private bool equipAxePending;

	private float equipAxeTime;

	private bool equipNetPending;

	private float equipNetTime;

	private bool testMainButtonPending;

	private float testMainButtonTime;

	private int testMainButtonStep;

	private float lastTeleportAttemptTime;

	private Vector3? lastTeleportTarget;

	private Vector3? previousTeleportPosition;

	private bool anyMushroomRadar
	{
		get
		{
			if (!showOysterRadar && !showButtonRadar && !showPennyBunRadar)
			{
				return showShiitakeRadar;
			}
			return true;
		}
	}

	private Texture2D GetLineTexture()
	{
		if (lineTexture == null)
		{
			lineTexture = new Texture2D(1, 1);
			lineTexture.SetPixel(0, 0, new Color(1f, 1f, 1f, 0.4f));
			lineTexture.Apply();
		}
		return lineTexture;
	}

	public override void OnInitializeMelon()
	{
		Instance = this;
		harmonyInstance = new HarmonyLib.Harmony("com.heartopia.teleport");
		MelonLogger.Msg("=== Attempting Harmony Patches ===");
		try
		{
			System.Reflection.MethodInfo method = typeof(CharacterController).GetMethod("Move", new System.Type[1] { typeof(Vector3) });
			System.Reflection.MethodInfo method2 = typeof(CharacterControllerPatch).GetMethod("MovePrefix");
			if (method != null && method2 != null)
			{
				harmonyInstance.Patch(method, new HarmonyMethod(method2));
				MelonLogger.Msg("??Successfully patched CharacterController.Move!");
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 2);
				defaultInterpolatedStringHandler.AppendLiteral("??Failed to find methods - ccMove: ");
				defaultInterpolatedStringHandler.AppendFormatted(method != null);
				defaultInterpolatedStringHandler.AppendLiteral(", prefix: ");
				defaultInterpolatedStringHandler.AppendFormatted(method2 != null);
			}
		}
		catch (System.Exception)
		{
		}
		try
		{
			System.Reflection.MethodInfo setMethod = typeof(Transform).GetProperty("position").GetSetMethod();
			System.Reflection.MethodInfo method3 = typeof(TransformPositionPatch).GetMethod("SetPositionPrefix");
			if (setMethod != null && method3 != null)
			{
				harmonyInstance.Patch(setMethod, new HarmonyMethod(method3));
				MelonLogger.Msg("??Successfully patched Transform.position setter!");
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(45, 2);
				defaultInterpolatedStringHandler2.AppendLiteral("??Failed to find methods - setPos: ");
				defaultInterpolatedStringHandler2.AppendFormatted(setMethod != null);
				defaultInterpolatedStringHandler2.AppendLiteral(", prefix: ");
				defaultInterpolatedStringHandler2.AppendFormatted(method3 != null);
			}
		}
		catch (System.Exception)
		{
		}
		try
		{
			System.Reflection.MethodInfo setMethod2 = typeof(Transform).GetProperty("rotation").GetSetMethod();
			System.Reflection.MethodInfo method4 = typeof(TransformRotationPatch).GetMethod("SetRotationPrefix");
			if (setMethod2 != null && method4 != null)
			{
				harmonyInstance.Patch(setMethod2, new HarmonyMethod(method4));
				MelonLogger.Msg("??Successfully patched Transform.rotation setter!");
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(54, 2);
				defaultInterpolatedStringHandler3.AppendLiteral("??Failed to find rotation methods - setRot: ");
				defaultInterpolatedStringHandler3.AppendFormatted(setMethod2 != null);
				defaultInterpolatedStringHandler3.AppendLiteral(", prefix: ");
				defaultInterpolatedStringHandler3.AppendFormatted(method4 != null);
			}
		}
		catch (System.Exception)
		{
		}
		try
		{
			harmonyInstance.PatchAll(typeof(EventSystem_Patch));
			MelonLogger.Msg("??Successfully patched EventSystem for click-through prevention!");
		}
		catch (System.Exception)
		{
		}
		try
		{
			MovementComponentPatch.EnsurePatched(harmonyInstance);
		}
		catch (System.Exception)
		{
		}
		try
		{
			harmonyInstance.PatchAll(typeof(SpriteHook));
		}
		catch (System.Exception)
		{
		}
		LoadPrefs();
		MelonLogger.Msg($"[Config] Init: selectedConfigName='{selectedConfigName}', UserData dir='{GetUserDataDir()}'");
		if (!File.Exists(Path.Combine(GetUserDataDir(), "HeartopiaBuddy_Default.cfg")))
		{
			MelonLogger.Msg("[Config] First-time setup: creating Default config");
			CreateDefaultConfig();
		}
		RefreshConfigList();
		string savePath = GetSavePath();
		if (File.Exists(savePath))
		{
			MelonLogger.Msg("[Config] Auto-loading config: " + savePath);
			LoadConfig();
			return;
		}
		MelonLogger.Msg("[Config] Selected config '" + selectedConfigName + "' not found, falling back to Default");
		selectedConfigName = "Default";
		SavePrefs();
		savePath = GetSavePath();
		if (File.Exists(savePath))
		{
			LoadConfig();
		}
		else
		{
			MelonLogger.Msg("[Config] WARNING: Default config also not found after creation!");
		}
	}

	public override void OnGUI()
	{
		if (!showMenu)
		{
			wasMouseOverMenuLastFrame = false;
			return;
		}
		if (isResizingWindow)
		{
			float num = (float)Screen.height - Input.mousePosition.y;
			windowRect.height = Mathf.Max(300f, num - windowRect.y + 5f);
			if (!Input.GetMouseButton(0))
			{
				isResizingWindow = false;
				tabWindowHeights[selectedTab] = windowRect.height;
			}
		}
		Color backgroundColor = GUI.backgroundColor;
		GUI.backgroundColor = new Color(0.15f, 0.15f, 0.15f, 1f);
		GUI.Box(windowRect, "");
		GUI.backgroundColor = backgroundColor;
		windowRect = GUI.Window(0, windowRect, (System.Action<int>)DrawWindow, "Heartopia Buddy 5.0.1");
		if (teleportAddPending)
		{
			teleportAddWindowRect = GUI.Window(99, teleportAddWindowRect, (System.Action<int>)DrawAddLocationWindow, "Add Location");
		}
		if (showOutOfFoodPopup)
		{
			if (Time.unscaledTime >= outOfFoodPopupTimer)
			{
				showOutOfFoodPopup = false;
			}
			else
			{
				float num2 = 300f;
				float num3 = 100f;
				float num4 = ((float)Screen.width - num2) / 2f;
				float num5 = ((float)Screen.height - num3) / 2f;
				GUI.color = Color.white;
				GUI.backgroundColor = new Color(0.8f, 0.1f, 0.1f, 1f);
				GUI.Box(new Rect(num4, num5, num2, num3), "");
				GUI.backgroundColor = Color.white;
				GUIStyle gUIStyle = new GUIStyle(GUI.skin.label)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 16,
					fontStyle = FontStyle.Bold,
					normal = 
					{
						textColor = Color.white
					}
				};
				GUI.Label(new Rect(num4, num5 + 10f, num2, 40f), "Out of Food!", gUIStyle);
				gUIStyle.fontSize = 13;
				gUIStyle.fontStyle = FontStyle.Normal;
				GUI.Label(new Rect(num4, num5 + 40f, num2, 25f), "No selected food items found in bag.", gUIStyle);
				if (GUI.Button(new Rect(num4 + 110f, num5 + 70f, 80f, 25f), "OK"))
				{
					showOutOfFoodPopup = false;
				}
			}
		}
		if (showTruffleCooldownPopup)
		{
			float num6 = 480f;
			float num7 = 220f;
			float num8 = ((float)Screen.width - num6) / 2f;
			float num9 = ((float)Screen.height - num7) / 2f;
			truffleCooldownPopupRect = new Rect(num8, num9, num6, num7);
			GUI.color = Color.white;
			GUI.backgroundColor = new Color(0.15f, 0.15f, 0.15f, 1f);
			GUI.Box(new Rect(num8, num9, num6, num7), "");
			GUI.backgroundColor = Color.white;
			GUIStyle gUIStyle2 = new GUIStyle(GUI.skin.label);
			gUIStyle2.alignment = TextAnchor.MiddleCenter;
			gUIStyle2.fontSize = 14;
			gUIStyle2.fontStyle = FontStyle.Bold;
			gUIStyle2.normal.textColor = Color.yellow;
			gUIStyle2.wordWrap = true;
			GUI.Label(new Rect(num8 + 10f, num9 + 10f, num6 - 20f, 80f), "Do you want to reset the truffle timer cooldown tracker?\n(If you closed the game and reopened before the truffles came off cooldown)\nyou will need to manually check there status and confirm first!", gUIStyle2);
			GUI.backgroundColor = Color.green;
			if (GUI.Button(new Rect(num8 + 20f, num9 + 110f, 130f, 35f), "Yes"))
			{
				truffleInternalCooldown = 0f;
				truffleWasOnCooldown = false;
				showTruffleCooldownPopup = false;
				StartAutoActionAfterPopup();
			}
			GUI.backgroundColor = Color.green;
			GUI.Box(new Rect(num8 + 20f, num9 + 148f, 130f, 22f), "");
			GUI.backgroundColor = Color.white;
			GUIStyle gUIStyle3 = new GUIStyle(GUI.skin.label);
			gUIStyle3.alignment = TextAnchor.MiddleCenter;
			gUIStyle3.fontSize = 11;
			gUIStyle3.normal.textColor = Color.white;
			GUI.Label(new Rect(num8 + 20f, num9 + 148f, 130f, 22f), "They are OFF cooldown", gUIStyle3);
			GUI.backgroundColor = Color.red;
			if (GUI.Button(new Rect(num8 + 170f, num9 + 110f, 130f, 35f), "No"))
			{
				showTruffleCooldownPopup = false;
				StartAutoActionAfterPopup();
			}
			GUI.backgroundColor = Color.red;
			GUI.Box(new Rect(num8 + 170f, num9 + 148f, 130f, 22f), "");
			GUI.backgroundColor = Color.white;
			GUIStyle gUIStyle4 = new GUIStyle(GUI.skin.label);
			gUIStyle4.alignment = TextAnchor.MiddleCenter;
			gUIStyle4.fontSize = 11;
			gUIStyle4.normal.textColor = Color.white;
			GUI.Label(new Rect(num8 + 170f, num9 + 148f, 130f, 22f), "They are ON Cooldown", gUIStyle4);
			GUI.backgroundColor = Color.yellow;
			if (GUI.Button(new Rect(num8 + 320f, num9 + 110f, 140f, 35f), "Teleport To Truffles"))
			{
				TeleportToLocation(BLACK_TRUFFLE_POSITION);
			}
			GUI.backgroundColor = Color.white;
		}
		Vector2 point = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
		wasMouseOverMenuLastFrame = windowRect.Contains(point);
		if (teleportAddPending)
		{
			wasMouseOverMenuLastFrame = wasMouseOverMenuLastFrame || teleportAddWindowRect.Contains(point);
		}
		if (showTruffleCooldownPopup)
		{
			wasMouseOverMenuLastFrame = wasMouseOverMenuLastFrame || truffleCooldownPopupRect.Contains(point);
		}
		if (showHotkeyManager)
		{
			wasMouseOverMenuLastFrame = wasMouseOverMenuLastFrame || hotkeyManagerRect.Contains(point);
			if (!string.IsNullOrEmpty(listeningForHotkey))
			{
				Event current = Event.current;
				if (current != null && current.type == EventType.KeyDown)
				{
					if (current.keyCode == KeyCode.Escape || current.keyCode == KeyCode.None)
					{
						listeningForHotkey = "";
					}
					else if (current.keyCode != KeyCode.Insert)
					{
						hotkeys[listeningForHotkey] = current.keyCode;
						listeningForHotkey = "";
						hotkeyJustAssigned = true;
					}
					current.Use();
				}
			}
			hotkeyManagerRect = GUI.Window(10, hotkeyManagerRect, (System.Action<int>)DrawHotkeyManagerWindow, "Hotkey Manager");
		}
		if (wasMouseOverMenuLastFrame)
		{
			Event current2 = Event.current;
			if (current2 != null && current2.isMouse)
			{
				current2.Use();
			}
			if (EventSystem.current != null)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
		}
	}

	public override void OnUpdate()
	{
		if (cullUIEnabled)
		{
			SetCullUI(state: true);
		}
		if (overlapBypassEnabled && !overlapBypassPatched)
		{
			ApplyOverlapBypassPatch();
		}
		if (Input.GetKeyDown(KeyCode.Insert))
		{
			showMenu = !showMenu;
		}
		if (isRadarActive)
		{
			if (Time.unscaledTime - lastScanTime > 2f)
			{
				RunRadar();
				lastScanTime = Time.unscaledTime;
			}
			UpdateMarkers();
			CleanupExpiredCooldowns();
		}
		if (autoFarmEnabled && Time.unscaledTime >= nextFarmTime)
		{
			RunAutoCollectLogic();
			nextFarmTime = Time.unscaledTime + baseFarmPeriod / gameSpeed;
		}
		if (autoCookEnabled && Time.unscaledTime >= nextCookTime)
		{
			RunAutoCookLogic();
			nextCookTime = Time.unscaledTime + baseCookPeriod / gameSpeed;
		}
		UpdateCookMovement();
		CheckToolDurabilityToast();
		UpdateNoThrowRecovery();
		if (noThrowWaitingToRetry && Time.unscaledTime >= noThrowRetryTime)
		{
			noThrowWaitingToRetry = false;
			if (toolDurabilityDepleted && autoRepairOnDurabilityFarm && !isRepairing && !isAutoRepairRunning)
			{
				isAutoRepairRunning = true;
				autoRepairUseCount = 0;
				autoRepairWaiting = false;
				StartRepair();
			}
		}
		if (bypassEnabled)
		{
			RunBypassLogic(shouldHide: true);
		}
		else
		{
			RunBypassLogic(shouldHide: false);
		}
		if (birdVacuumEnabled)
		{
			VacuumBirds();
		}
		if (multiJumpEnabled)
		{
			HandleMultiJump();
		}
		if ((energyWarningEnabled || (autoEatEnabled && autoFarmActive) || standaloneAutoEatEnabled) && Time.unscaledTime >= lastEnergyCheckTime + 1f)
		{
			lastEnergyCheckTime = Time.unscaledTime;
			if (TryReadEnergy(out var current, out var max))
			{
				if (energyWarningEnabled && current == 10)
				{
					_ = currentEnergy;
					_ = 10;
				}
				currentEnergy = current;
				maxEnergy = max;
			}
		}
		GameObject gameObject = FindCachedObject(BOTTOM_DIALOG_PATH);
		if (gameObject != null && gameObject.activeInHierarchy && EventSystem.current != null)
		{
			bottomDialogClickTimer += Time.unscaledDeltaTime;
			if (bottomDialogClickTimer >= 0.3f)
			{
				bottomDialogClickTimer = 0f;
				float x = (float)Screen.width / 2f;
				float y = (float)Screen.height * 0.92f;
				PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
				pointerEventData.position = new Vector2(x, y);
				Il2CppSystem.Collections.Generic.List<RaycastResult> list = new Il2CppSystem.Collections.Generic.List<RaycastResult>();
				EventSystem.current.RaycastAll(pointerEventData, list);
				Il2CppSystem.Collections.Generic.List<RaycastResult>.Enumerator enumerator = list.GetEnumerator();
				if (enumerator.MoveNext())
				{
					ExecuteEvents.Execute(enumerator.Current.gameObject, pointerEventData, ExecuteEvents.pointerClickHandler);
				}
			}
		}
		else
		{
			bottomDialogClickTimer = 0f;
		}
		if (toolDurabilityDepleted && autoRepairOnDurability && !isRepairing && !isAutoRepairRunning && !autoFarmActive)
		{
			StartAutoRepairFromDurability();
		}
		if (standaloneAutoEatEnabled && !isEating && !autoFarmActive && currentEnergy >= 0 && currentEnergy <= eatEnergyThreshold && selectedFoods.Count > 0)
		{
			StartAutoEatStandalone();
		}
		if (isEating && !autoFarmActive)
		{
			ExecuteEatStep();
		}
		if (foodRescanPending && Time.unscaledTime >= foodRescanTime)
		{
			foodRescanPending = false;
			selectedFoods.RemoveAll((string f) => !discoveredItems.Contains(f));
		}
		ProcessHotkeys();
		if (equipAxePending && Time.time >= equipAxeTime)
		{
			equipAxePending = false;
			ClickSpriteButton("ui_item_normal_p_axe_axe001");
		}
		if (equipNetPending && Time.time >= equipNetTime)
		{
			equipNetPending = false;
			ClickSpriteButton("ui_item_normal_p_net_net001");
		}
		TestMainButtonClick();
		Time.timeScale = gameSpeed;
		if (autoFarmCookActive)
		{
			RunAutoFarmCookLogic();
		}
		if (autoFarmEnabled || autoFarmActive)
		{
			RunAutoFarmLogic();
		}
		UpdateAutoSnow();
		if (showBlueberryRadar)
		{
			CheckManualBlueberryCollection();
		}
		if (showRaspberryRadar)
		{
			CheckManualRaspberryCollection();
		}
		if (showCustomRadar)
		{
			CheckManualMandarinCollection();
		}
		if (showAppleRadar)
		{
			CheckManualAppleCollection();
		}
		if (isRepairing)
		{
			ExecuteRepairStep();
		}
		if (!manualLock && teleportFramesRemaining > 0)
		{
			teleportFramesRemaining--;
			if (teleportFramesRemaining <= 0)
			{
				OverridePlayerPosition = false;
			}
		}
		if (cameraOverrideFramesRemaining > 0)
		{
			cameraOverrideFramesRemaining--;
			if (cameraOverrideFramesRemaining <= 0)
			{
				OverrideCameraPosition = false;
			}
		}
	}

	public override void OnLateUpdate()
	{
		if (cullUIEnabled)
		{
			SetCullUI(state: true);
		}
		if (monitorPosition)
		{
			GameObject player = GetPlayer();
			if (player != null)
			{
				Vector3 position = player.transform.position;
				if ((position - lastKnownPosition).sqrMagnitude > 0.0001f)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
					defaultInterpolatedStringHandler.AppendLiteral("[POSITION CHANGED] From ");
					defaultInterpolatedStringHandler.AppendFormatted(lastKnownPosition);
					defaultInterpolatedStringHandler.AppendLiteral(" to ");
					defaultInterpolatedStringHandler.AppendFormatted(position);
					lastKnownPosition = position;
				}
			}
		}
		if (OverrideCameraPosition && cameraOverrideFramesRemaining > 0)
		{
			GameObject mainCameraObj = GetMainCameraObj();
			if (mainCameraObj != null)
			{
				mainCameraObj.transform.position = CameraOverridePos;
				mainCameraObj.transform.rotation = CameraOverrideRot;
			}
			cameraOverrideFramesRemaining--;
			if (cameraOverrideFramesRemaining <= 0)
			{
				OverrideCameraPosition = false;
			}
		}
	}

	private void DrawWindow(int windowID)
	{
		NormalizeSelectedTabState();
		float num = ((selectedTab == 5) ? 850f : ((selectedTab == 0 || selectedTab == 2 || selectedTab == 3 || selectedTab == 4) ? 760f : ((selectedTab != 1) ? 560f : ((autoEatEnabled && showFoodDropdown) ? 1020f : ((!autoEatEnabled) ? 760f : 900f)))));
		if (previousSelectedTab >= 0 && previousSelectedTab != selectedTab && windowHeightOverridden)
		{
			tabWindowHeights[previousSelectedTab] = windowRect.height;
		}
		if (!windowHeightOverridden || selectedTab != previousSelectedTab)
		{
			if (tabWindowHeights.TryGetValue(selectedTab, out var value))
			{
				windowRect.height = value;
				windowHeightOverridden = true;
			}
			else
			{
				windowRect.height = num;
				windowHeightOverridden = false;
			}
		}
		previousSelectedTab = selectedTab;
		if (windowRect.height < 300f)
		{
			windowRect.height = 300f;
		}
		Color backgroundColor = GUI.backgroundColor;
		GUI.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f);
		GUI.Box(new Rect(0f, 0f, windowRect.width, 20f), "");
		GUI.backgroundColor = backgroundColor;
		GUI.DragWindow(new Rect(0f, 0f, windowRect.width, 20f));
		int num2 = 30;
		GUILayout.BeginArea(new Rect(10f, num2, windowRect.width - 20f, 40f));
		GUILayout.BeginHorizontal(System.Array.Empty<GUILayoutOption>());
		GUI.backgroundColor = ((selectedTab == 0) ? Color.green : Color.white);
		if (GUILayout.Button("Auto Farm/Cook", GUILayout.Height(35f)))
		{
			selectedTab = 0;
		}
		GUI.backgroundColor = ((selectedTab == 1) ? Color.green : Color.white);
		if (GUILayout.Button("Auto Farm", GUILayout.Height(35f)))
		{
			selectedTab = 1;
		}
		GUI.backgroundColor = ((selectedTab == 3) ? Color.green : Color.white);
		if (GUILayout.Button("Automation", GUILayout.Height(35f)))
		{
			selectedTab = 3;
		}
		GUI.backgroundColor = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		num2 += 45;
		GUILayout.BeginArea(new Rect(10f, num2, windowRect.width - 20f, 40f));
		GUILayout.BeginHorizontal(System.Array.Empty<GUILayoutOption>());
		GUI.backgroundColor = ((selectedTab == 4) ? Color.green : Color.white);
		if (GUILayout.Button("Radar", GUILayout.Height(35f)))
		{
			selectedTab = 4;
		}
		GUI.backgroundColor = ((selectedTab == 5) ? Color.green : Color.white);
		if (GUILayout.Button("Teleport", GUILayout.Height(35f)))
		{
			selectedTab = 5;
		}
		GUI.backgroundColor = ((selectedTab == 6) ? Color.green : Color.white);
		if (GUILayout.Button("Bag", GUILayout.Height(35f)))
		{
			selectedTab = 6;
		}
		GUI.backgroundColor = ((selectedTab == 7) ? Color.green : Color.white);
		if (GUILayout.Button("Settings", GUILayout.Height(35f)))
		{
			selectedTab = 7;
		}
		GUI.backgroundColor = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		num2 += 50;
		Color color = GUI.color;
		GUI.color = Color.gray;
		GUI.DrawTexture(new Rect(10f, num2, windowRect.width - 20f, 2f), Texture2D.whiteTexture);
		GUI.color = color;
		num2 += 8;
		float num3 = num2;
		float num4 = 18f;
		float num5 = windowRect.height - num3 - num4;
		if (num5 < 50f)
		{
			num5 = 50f;
		}
		float num6 = num - num3;
		if (num6 < num5)
		{
			num6 = num5;
		}
		windowScrollPos = GUI.BeginScrollView(new Rect(0f, num3, windowRect.width, num5), viewRect: new Rect(0f, 0f, windowRect.width - 20f, num6), scrollPosition: windowScrollPos);
		int startY = 0;
		if (selectedTab == 0)
		{
			DrawAutoFarmCookTab(startY);
		}
		else if (selectedTab == 1)
		{
			DrawAutoFarmTab(startY);
		}
		else if (selectedTab == 3)
		{
			DrawAutomationTab(startY);
		}
		else if (selectedTab == 4)
		{
			DrawRadarTab(startY);
		}
		else if (selectedTab == 5)
		{
			DrawTeleportTab(startY);
		}
		else if (selectedTab == 6)
		{
			DrawBagTab(startY);
		}
		else if (selectedTab == 7)
		{
			DrawSettingsTab(startY);
		}
		GUI.EndScrollView();
		float num7 = 15f;
		Rect position = new Rect(windowRect.width - num7 - 3f, windowRect.height - num7 - 3f, num7, num7);
		if (isResizingWindow)
		{
			GUI.color = new Color(0.9f, 0.9f, 1f, 1f);
		}
		else
		{
			GUI.color = new Color(0.6f, 0.6f, 0.6f, 0.8f);
		}
		GUI.DrawTexture(position, Texture2D.whiteTexture);
		GUI.color = (isResizingWindow ? new Color(0.1f, 0.1f, 0.2f, 1f) : new Color(0.3f, 0.3f, 0.3f, 1f));
		for (int i = 0; i < 3; i++)
		{
			float num8 = 4f + (float)i * 4f;
			GUI.DrawTexture(new Rect(position.x + num8, position.yMax - 2f, num7 - num8, 1f), Texture2D.whiteTexture);
		}
		GUI.color = Color.white;
		Event current = Event.current;
		if (current.type == EventType.MouseDown && position.Contains(current.mousePosition))
		{
			isResizingWindow = true;
			windowHeightOverridden = true;
			windowResizeDragStartY = current.mousePosition.y;
			windowResizeDragStartH = windowRect.height;
			current.Use();
		}
	}

	private void DrawAutoFarmTab(int startY)
	{
		GUI.enabled = !autoFarmCookActive;
		bool flag = anyMushroomRadar || showTruffleRadar || showBlueberryRadar || showRaspberryRadar || showBubbleRadar || showInsectRadar || showCustomRadar || showAppleRadar || showOreRadar || showStoneRadar;
		string text = (autoFarmActive ? "DISABLE AUTO FARM" : "ENABLE AUTO FARM");
		GUI.backgroundColor = (autoFarmActive ? Color.green : Color.red);
		if (GUI.Button(new Rect(20f, startY, 260f, 40f), text))
		{
			if (!autoFarmActive && showTruffleRadar && !skipTrufflePopup)
			{
				truffleCooldownPopupAction = "AutoFarm";
				showTruffleCooldownPopup = true;
			}
			else
			{
				ToggleAutoFarm();
			}
		}
		GUI.backgroundColor = Color.white;
		int num = startY + 50;
		GUI.Label(new Rect(20f, num, 260f, 20f), "Status:");
		num += 25;
		if (cachedStatusStyle == null)
		{
			cachedStatusStyle = new GUIStyle(GUI.skin.label);
			cachedStatusStyle.fontSize = 16;
			cachedStatusStyle.fontStyle = FontStyle.Bold;
		}
		GUIStyle gUIStyle = cachedStatusStyle;
		if (showFishRadar)
		{
			gUIStyle.normal.textColor = Color.red;
			if ((int)(Time.unscaledTime * 6f) % 2 == 0)
			{
				GUI.Label(new Rect(20f, num, 260f, 40f), "??Fish toggle may not be\n   used for Auto Farm", gUIStyle);
			}
		}
		else if (!flag)
		{
			gUIStyle.normal.textColor = Color.red;
			if (autoFarmActive)
			{
				autoFarmActive = false;
				autoFarmEnabled = false;
				gameSpeed = 1f;
				farmState = AutoFarmState.Idle;
				bubbleSuspensionActive = false;
				bubbleSuspensionTimer = 0f;
				axeEquippedForFarm = false;
				netEquippedForFarm = false;
				trackedInsectTarget = null;
				treeClickCount = 0;
				treeClicksRequired = 1;
				autoCollectClickedSinceArrival = false;
				if (isEating)
				{
					isEating = false;
					eatStep = 0;
				}
				if (isAutoRepairRunning)
				{
					isRepairing = false;
					isAutoRepairRunning = false;
					autoRepairWaiting = false;
					repairStep = 0;
				}
			}
			if (autoFarmStatus == "NO_TOGGLES_ERROR" && Time.unscaledTime < noTogglesFlashEndTime)
			{
				if ((int)(Time.unscaledTime * 6f) % 2 == 0)
				{
					GUI.Label(new Rect(20f, num, 260f, 30f), "??No radar toggles selected", gUIStyle);
				}
			}
			else
			{
				GUI.Label(new Rect(20f, num, 260f, 30f), "??No radar toggles selected", gUIStyle);
			}
		}
		else if (autoFarmStatus == "NO_TOGGLES_ERROR")
		{
			gUIStyle.normal.textColor = Color.red;
			if (Time.unscaledTime < noTogglesFlashEndTime)
			{
				if ((int)(Time.unscaledTime * 6f) % 2 == 0)
				{
					GUI.Label(new Rect(20f, num, 260f, 40f), "??No radar toggles selected\n   Auto Farm disabled...", gUIStyle);
				}
			}
			else
			{
				GUI.Label(new Rect(20f, num, 260f, 40f), "??No radar toggles selected\n   Auto Farm disabled...", gUIStyle);
			}
		}
		else if (autoFarmStatus == "CONFIRM_SETTINGS_ERROR")
		{
			gUIStyle.normal.textColor = Color.red;
			if (Time.unscaledTime < noTogglesFlashEndTime)
			{
				if ((int)(Time.unscaledTime * 6f) % 2 == 0)
				{
					GUI.Label(new Rect(20f, num, 260f, 40f), "?볛넃 Confirm Auto Farm Settings Below! ?볛넃", gUIStyle);
				}
			}
			else
			{
				GUI.Label(new Rect(20f, num, 260f, 40f), "?볛넃 Confirm Auto Farm Settings Below! ?볛넃", gUIStyle);
			}
		}
		else if (!autoFarmActive && (autoFarmStatus == "READY" || autoFarmStatus == "Idle" || autoFarmStatus == "NO_TOGGLES"))
		{
			gUIStyle.normal.textColor = Color.green;
			GUI.Label(new Rect(20f, num, 260f, 30f), "??Ready", gUIStyle);
			gUIStyle.fontSize = 12;
			float num2 = (float)num + 24f;
			float num3 = 20f;
			gUIStyle.normal.textColor = Color.white;
			GUI.Label(new Rect(num3, num2, 55f, 20f), "Targets:", gUIStyle);
			num3 += 50f;
			int num4 = 0;
			int num5 = (showOysterRadar ? 1 : 0) + (showButtonRadar ? 1 : 0) + (showPennyBunRadar ? 1 : 0) + (showShiitakeRadar ? 1 : 0) + (showTruffleRadar ? 1 : 0) + (showBlueberryRadar ? 1 : 0) + (showRaspberryRadar ? 1 : 0) + (showBubbleRadar ? 1 : 0) + (showInsectRadar ? 1 : 0) + (showCustomRadar ? 1 : 0) + (showAppleRadar ? 1 : 0) + (showOreRadar ? 1 : 0) + (showStoneRadar ? 1 : 0);
			if (showOysterRadar)
			{
				gUIStyle.normal.textColor = Color.cyan;
				string text2 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 55f, 20f), "Oyster" + text2, gUIStyle);
				num3 += 50f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showButtonRadar)
			{
				gUIStyle.normal.textColor = Color.green;
				string text3 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 55f, 20f), "Button" + text3, gUIStyle);
				num3 += 50f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showPennyBunRadar)
			{
				gUIStyle.normal.textColor = new Color(0.7f, 0.4f, 1f);
				string text4 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 70f, 20f), "PennyBun" + text4, gUIStyle);
				num3 += 66f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showShiitakeRadar)
			{
				gUIStyle.normal.textColor = new Color(1f, 0.5f, 0f);
				string text5 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 60f, 20f), "Shiitake" + text5, gUIStyle);
				num3 += 56f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showTruffleRadar)
			{
				gUIStyle.normal.textColor = Color.yellow;
				string text6 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 55f, 20f), "Truffle" + text6, gUIStyle);
				num3 += 50f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showBlueberryRadar)
			{
				gUIStyle.normal.textColor = Color.blue;
				string text7 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 65f, 20f), "Blueberry" + text7, gUIStyle);
				num3 += 64f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showRaspberryRadar)
			{
				gUIStyle.normal.textColor = Color.red;
				string text8 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 68f, 20f), "Raspberry" + text8, gUIStyle);
				num3 += 62f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showCustomRadar)
			{
				gUIStyle.normal.textColor = new Color(1f, 0.5f, 0f);
				string text9 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 65f, 20f), "Mandarin" + text9, gUIStyle);
				num3 += 62f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showAppleRadar)
			{
				gUIStyle.normal.textColor = new Color(1f, 0f, 0f);
				string text10 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 50f, 20f), "Apple" + text10, gUIStyle);
				num3 += 46f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showBubbleRadar)
			{
				gUIStyle.normal.textColor = Color.magenta;
				string text11 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 55f, 20f), "Bubble" + text11, gUIStyle);
				num3 += 50f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showInsectRadar)
			{
				gUIStyle.normal.textColor = new Color(1f, 0.6f, 0f);
				string text12 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 50f, 20f), "Insect" + text12, gUIStyle);
				num3 += 50f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showOreRadar)
			{
				gUIStyle.normal.textColor = new Color(0.7f, 0.7f, 0.7f);
				string text13 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 45f, 20f), "Ore" + text13, gUIStyle);
				num3 += 45f;
				if (num4 == 3)
				{
					num3 = 70f;
					num2 += 16f;
				}
			}
			if (showStoneRadar)
			{
				gUIStyle.normal.textColor = new Color(0.6f, 0.5f, 0.4f);
				string text14 = ((++num4 < num5) ? ", " : "");
				GUI.Label(new Rect(num3, num2, 55f, 20f), "Stone" + text14, gUIStyle);
			}
			gUIStyle.fontSize = 14;
		}
		else
		{
			GUI.Label(new Rect(20f, num, 260f, 60f), autoFarmStatus);
			if (cameraStuckDisplayTimer > 0f)
			{
				if (cachedWarningStyle == null)
				{
					cachedWarningStyle = new GUIStyle(GUI.skin.label);
					cachedWarningStyle.fontSize = 14;
					cachedWarningStyle.fontStyle = FontStyle.Bold;
					cachedWarningStyle.normal.textColor = Color.red;
				}
				GUI.Label(new Rect(20f, (float)num + 25f, 260f, 30f), "??Camera Stuck Attempting Fix!", cachedWarningStyle);
			}
		}
		num += 70;
		GUI.Label(new Rect(20f, num, 260f, 20f), "Auto Farm Duration:");
		num += 22;
		string nameOfFocusedControl = GUI.GetNameOfFocusedControl();
		if (nameOfFocusedControl != previousFocusedControl)
		{
			if (previousFocusedControl == "HoursField" && string.IsNullOrEmpty(autoFarmDurationHours))
			{
				autoFarmDurationHours = "0";
			}
			else if (previousFocusedControl == "MinutesField" && string.IsNullOrEmpty(autoFarmDurationMinutes))
			{
				autoFarmDurationMinutes = "0";
			}
			else if (previousFocusedControl == "SecondsField" && string.IsNullOrEmpty(autoFarmDurationSeconds))
			{
				autoFarmDurationSeconds = "0";
			}
			if (nameOfFocusedControl == "HoursField" && autoFarmDurationHours == "0")
			{
				autoFarmDurationHours = "";
			}
			else if (nameOfFocusedControl == "MinutesField" && autoFarmDurationMinutes == "0")
			{
				autoFarmDurationMinutes = "";
			}
			else if (nameOfFocusedControl == "SecondsField" && autoFarmDurationSeconds == "0")
			{
				autoFarmDurationSeconds = "";
			}
			previousFocusedControl = nameOfFocusedControl;
		}
		if (autoFarmDurationTotal > 0f)
		{
			Color backgroundColor = GUI.backgroundColor;
			GUI.backgroundColor = Color.green;
			GUI.Box(new Rect(16f, (float)num - 3f, 234f, 28f), "");
			GUI.backgroundColor = backgroundColor;
		}
		GUI.Label(new Rect(30f, num, 30f, 20f), "H:");
		GUI.SetNextControlName("HoursField");
		autoFarmDurationHours = GUI.TextField(new Rect(45f, num, 30f, 20f), autoFarmDurationHours, 2);
		GUI.Label(new Rect(90f, num, 30f, 20f), "M:");
		GUI.SetNextControlName("MinutesField");
		autoFarmDurationMinutes = GUI.TextField(new Rect(105f, num, 30f, 20f), autoFarmDurationMinutes, 2);
		GUI.Label(new Rect(150f, num, 30f, 20f), "S:");
		GUI.SetNextControlName("SecondsField");
		autoFarmDurationSeconds = GUI.TextField(new Rect(165f, num, 30f, 20f), autoFarmDurationSeconds, 2);
		Color backgroundColor2 = GUI.backgroundColor;
		GUI.backgroundColor = ((autoFarmDurationActive || setButtonPressed || resetButtonPressed) ? Color.green : backgroundColor2);
		bool num6 = GUI.Button(new Rect(200f, num, 45f, 22f), "Set");
		bool flag2 = GUI.Button(new Rect(248f, num, 45f, 22f), "Reset");
		GUI.backgroundColor = backgroundColor2;
		if (num6)
		{
			setButtonPressed = true;
			StartDurationTimer();
		}
		else
		{
			setButtonPressed = false;
		}
		if (flag2)
		{
			resetButtonPressed = true;
			autoFarmDurationHours = "0";
			autoFarmDurationMinutes = "0";
			autoFarmDurationSeconds = "0";
			autoFarmDurationActive = false;
			autoFarmDurationTotal = 0f;
			autoFarmDurationRemaining = 0f;
		}
		else
		{
			resetButtonPressed = false;
		}
		num += 25;
		if (autoFarmDurationActive)
		{
			int value = Mathf.FloorToInt(autoFarmDurationRemaining / 3600f);
			int value2 = Mathf.FloorToInt(autoFarmDurationRemaining % 3600f / 60f);
			int value3 = Mathf.FloorToInt(autoFarmDurationRemaining % 60f);
			GUI.Label(new Rect(20f, num, 200f, 20f), $"Time Remaining: {value:00}:{value2:00}:{value3:00}");
			num += 22;
			if (GUI.Button(new Rect(20f, num, 100f, 20f), "Stop Timer"))
			{
				autoFarmDurationActive = false;
				autoFarmDurationRemaining = 0f;
				setButtonPressed = false;
			}
			num += 25;
		}
		else if (autoFarmDurationTotal > 0f)
		{
			int value4 = Mathf.FloorToInt(autoFarmDurationTotal / 3600f);
			int value5 = Mathf.FloorToInt(autoFarmDurationTotal % 3600f / 60f);
			int value6 = Mathf.FloorToInt(autoFarmDurationTotal % 60f);
			GUI.Label(new Rect(20f, num, 200f, 20f), $"Duration Set: {value4:00}:{value5:00}:{value6:00}");
			num += 25;
		}
		num += 10;
		int num7 = num;
		num += 6;
		GUI.backgroundColor = (farmSettingsConfirmed ? Color.green : Color.white);
		farmSettingsConfirmed = GUI.Toggle(new Rect(22f, num, 256f, 22f), farmSettingsConfirmed, "  Confirm Auto Farm Settings");
		GUI.backgroundColor = Color.white;
		num += 28;
		GUI.color = new Color(1f, 1f, 1f, 0.2f);
		GUI.DrawTexture(new Rect(16f, num, 260f, 1f), Texture2D.whiteTexture);
		GUI.color = Color.white;
		num += 8;
		GUI.Label(new Rect(20f, num, 260f, 20f), $"Area Load Delay: {(int)areaLoadDelay}s");
		num += 22;
		areaLoadDelay = Mathf.Round(GUI.HorizontalSlider(new Rect(20f, num, 260f, 20f), areaLoadDelay, 1f, 10f));
		num += 30;
		GUI.Label(new Rect(20f, num, 260f, 20f), "Collect Delay: " + (int)collectDelay + "s");
		num += 22;
		collectDelay = Mathf.Round(GUI.HorizontalSlider(new Rect(20f, num, 260f, 20f), collectDelay, 1f, 10f));
		num += 30;
		GUI.backgroundColor = (autoEatEnabled ? Color.green : Color.white);
		autoEatEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), autoEatEnabled, "  Auto Eat (Low Energy)");
		GUI.backgroundColor = Color.white;
		num += 28;
		if (autoEatEnabled)
		{
			GUI.Label(new Rect(30f, num, 260f, 20f), "Eat at Energy: <= " + eatEnergyThreshold);
			num += 20;
			eatEnergyThreshold = (int)GUI.HorizontalSlider(new Rect(30f, num, 240f, 20f), eatEnergyThreshold, 10f, 50f);
			num += 25;
			if (isEating)
			{
				GUI.color = Color.yellow;
				GUI.Label(new Rect(30f, num, 240f, 20f), "Eating... Energy: " + currentEnergy);
				GUI.color = Color.white;
				num += 22;
			}
			string text15 = (showFoodDropdown ? "Select Food v" : "Select Food >");
			if (GUI.Button(new Rect(30f, num, 200f, 25f), text15))
			{
				showFoodDropdown = !showFoodDropdown;
				if (showFoodDropdown)
				{
					RemoveDiscoveredFoodEntries();
					OpenInventory();
					foodRescanPending = true;
					foodRescanTime = Time.unscaledTime + 0.5f;
				}
				else
				{
					CloseInventory();
				}
			}
			num += 28;
			if (showFoodDropdown)
			{
				System.Collections.Generic.List<string> list = GetDiscoveredFoodEntries();
				int num8 = Mathf.Min(list.Count * 25, 150);
				if (num8 < 25)
				{
					num8 = 25;
				}
				foodDropdownScroll = GUI.BeginScrollView(new Rect(30f, num, 240f, num8), viewRect: new Rect(0f, 0f, 220f, list.Count * 25), scrollPosition: foodDropdownScroll);
				int num9 = 0;
				foreach (string item2 in list)
				{
					bool flag3 = selectedFoods.Contains(item2);
					string text16 = item2.Replace("ui_item_normal_p_", "").ToUpper();
					bool flag4 = GUI.Toggle(new Rect(0f, num9, 220f, 22f), flag3, text16);
					if (flag4 && !flag3)
					{
						selectedFoods.Add(item2);
					}
					else if (!flag4 && flag3)
					{
						selectedFoods.Remove(item2);
					}
					num9 += 25;
				}
				GUI.EndScrollView();
				num += num8 + 5;
			}
			if (selectedFoods.Count > 0)
			{
				string text17 = "";
				for (int num10 = 0; num10 < selectedFoods.Count; num10++)
				{
					string text18 = selectedFoods[num10].Replace("ui_item_normal_p_", "").ToUpper();
					text17 = text17 + (num10 + 1) + ". " + text18;
					if (num10 < selectedFoods.Count - 1)
					{
						text17 += "\n";
					}
				}
				int num11 = selectedFoods.Count * 18;
				GUI.color = Color.cyan;
				GUI.Label(new Rect(30f, num, 240f, 18f), "Priority (top = first):");
				GUI.color = Color.white;
				num += 18;
				GUI.Label(new Rect(35f, num, 235f, num11), text17);
				num += num11 + 5;
			}
			else
			{
				GUI.color = Color.gray;
				GUI.Label(new Rect(30f, num, 240f, 20f), "No food selected");
				GUI.color = Color.white;
				num += 22;
			}
		}
		GUI.backgroundColor = (autoRepairOnDurabilityFarm ? Color.green : Color.white);
		autoRepairOnDurabilityFarm = GUI.Toggle(new Rect(20f, num, 260f, 25f), autoRepairOnDurabilityFarm, "  Auto Repair (On Durability)");
		GUI.backgroundColor = Color.white;
		num += 25;
		if (isAutoRepairRunning || isRepairing || noThrowRecoveryActive || noThrowWaitingToRetry)
		{
			GUI.color = Color.yellow;
			GUI.Label(text: noThrowRecoveryActive ? "No throw pos - moving to retry..." : (noThrowWaitingToRetry ? "Waiting to retry repair..." : ((!autoRepairWaiting) ? ("Repairing... (" + autoRepairUseCount + "/2)") : ("Repairing... Wait " + Mathf.CeilToInt(autoRepairWaitTimer - Time.time) + "s"))), position: new Rect(30f, num, 240f, 20f));
			GUI.color = Color.white;
			num += 22;
		}
		num += 8;
		int num12 = num;
		GUI.DrawTexture(new Rect(12f, num7, 276f, 1f), GetLineTexture());
		GUI.DrawTexture(new Rect(12f, num12, 276f, 1f), GetLineTexture());
		GUI.DrawTexture(new Rect(12f, num7, 1f, (float)(num12 - num7) + 1f), GetLineTexture());
		GUI.DrawTexture(new Rect(288f, num7, 1f, (float)(num12 - num7) + 1f), GetLineTexture());
		num += 10;
		GUI.Label(new Rect(20f, num, 260f, 180f), "Auto Farm will:\n??Enable Auto Collect (berries/mushrooms/truffle only)\n??Set GameSpeed to x5.0\n??Teleport to closest node\n??Rotate camera if node not found\n??Only farm toggled node types\n??Skip nodes on cooldown\n??Move to next area when no nodes left");
		GUI.enabled = true;
	}

	private void DrawAutoFarmCookTab(int startY)
	{
		int num = startY;
		bool flag = anyMushroomRadar || showTruffleRadar || showBlueberryRadar || showRaspberryRadar || showBubbleRadar || showInsectRadar || showCustomRadar || showAppleRadar || showOreRadar || showStoneRadar;
		bool flag2 = showFishRadar;
		if (!autoFarmCookActive)
		{
			GUI.Label(new Rect(20f, num, 260f, 20f), "Requirements:");
			num += 20;
			if (flag2)
			{
				GUI.color = Color.red;
				if ((int)(Time.unscaledTime * 6f) % 2 == 0)
				{
					GUI.Label(new Rect(30f, num, 230f, 40f), "??Fish toggle may not be\n   used for Auto Farm/Cook");
				}
				GUI.color = Color.white;
				num += 36;
			}
			else
			{
				GUI.color = (flag ? Color.green : Color.red);
				GUI.Label(new Rect(30f, num, 230f, 20f), (flag ? "[OK]" : "[X]") + " Radar Toggle Selected");
				num += 18;
			}
			GUI.color = (farmSettingsConfirmed ? Color.green : Color.red);
			GUI.Label(new Rect(30f, num, 230f, 20f), (farmSettingsConfirmed ? "[OK]" : "[X]") + " Auto Farm Settings Confirmed");
			num += 18;
			GUI.color = ((autoFarmCookMasterTotal > 0f) ? Color.green : Color.red);
			GUI.Label(new Rect(30f, num, 230f, 20f), ((autoFarmCookMasterTotal > 0f) ? "[OK]" : "[X]") + " Master Timer Set");
			num += 18;
			GUI.color = (cookingPointSet ? Color.green : Color.red);
			GUI.Label(new Rect(30f, num, 230f, 20f), (cookingPointSet ? "[OK]" : "[X]") + " Cooking Point Set");
			num += 18;
			GUI.color = ((farmBeforeCookTotal > 0f) ? Color.green : Color.red);
			GUI.Label(new Rect(30f, num, 230f, 20f), ((farmBeforeCookTotal > 0f) ? "[OK]" : "[X]") + " Farm Duration Set");
			GUI.color = Color.white;
			num += 25;
			Color color = GUI.color;
			GUI.color = Color.gray;
			GUI.DrawTexture(new Rect(10f, num, windowRect.width - 20f, 2f), Texture2D.whiteTexture);
			GUI.color = color;
			num += 8;
		}
		GUI.Label(new Rect(20f, num, 260f, 20f), "Master Timer (Total Runtime):");
		num += 22;
		if (autoFarmCookMasterTotal > 0f)
		{
			Color backgroundColor = GUI.backgroundColor;
			GUI.backgroundColor = Color.green;
			GUI.Box(new Rect(16f, (float)num - 3f, 234f, 28f), "");
			GUI.backgroundColor = backgroundColor;
		}
		GUI.Label(new Rect(20f, num, 30f, 20f), "H:");
		GUI.SetNextControlName("MasterHoursField");
		autoFarmCookMasterHours = GUI.TextField(new Rect(45f, num, 30f, 20f), autoFarmCookMasterHours, 2);
		GUI.Label(new Rect(90f, num, 30f, 20f), "M:");
		GUI.SetNextControlName("MasterMinutesField");
		autoFarmCookMasterMinutes = GUI.TextField(new Rect(105f, num, 30f, 20f), autoFarmCookMasterMinutes, 2);
		GUI.Label(new Rect(150f, num, 30f, 20f), "S:");
		GUI.SetNextControlName("MasterSecondsField");
		autoFarmCookMasterSeconds = GUI.TextField(new Rect(165f, num, 30f, 20f), autoFarmCookMasterSeconds, 2);
		Color backgroundColor2 = GUI.backgroundColor;
		GUI.backgroundColor = ((autoFarmCookMasterActive || autoFarmCookMasterSetPressed) ? Color.green : backgroundColor2);
		if (GUI.Button(new Rect(200f, num, 45f, 22f), "Set"))
		{
			autoFarmCookMasterSetPressed = true;
			StartMasterTimer();
		}
		else
		{
			autoFarmCookMasterSetPressed = false;
		}
		GUI.backgroundColor = backgroundColor2;
		num += 28;
		if (autoFarmCookMasterActive)
		{
			int value = Mathf.FloorToInt(autoFarmCookMasterRemaining / 3600f);
			int value2 = Mathf.FloorToInt(autoFarmCookMasterRemaining % 3600f / 60f);
			int value3 = Mathf.FloorToInt(autoFarmCookMasterRemaining % 60f);
			GUI.color = Color.yellow;
			GUI.Label(new Rect(20f, num, 200f, 20f), $"Shutdown In: {value:00}:{value2:00}:{value3:00}");
			GUI.color = Color.white;
			num += 22;
		}
		else if (autoFarmCookMasterTotal > 0f)
		{
			int value4 = Mathf.FloorToInt(autoFarmCookMasterTotal / 3600f);
			int value5 = Mathf.FloorToInt(autoFarmCookMasterTotal % 3600f / 60f);
			int value6 = Mathf.FloorToInt(autoFarmCookMasterTotal % 60f);
			GUI.color = Color.green;
			GUI.Label(new Rect(20f, num, 200f, 20f), $"Shutdown Set: {value4:00}:{value5:00}:{value6:00}");
			GUI.color = Color.white;
			num += 25;
		}
		num += 10;
		GUI.Label(new Rect(20f, num, 260f, 20f), "Cooking Point (Teleport here to Cook):");
		num += 22;
		GUI.backgroundColor = (cookingPointSet ? Color.green : Color.gray);
		if (GUI.Button(new Rect(20f, num, 120f, 25f), cookingPointSet ? "Clear Point" : "Set Point"))
		{
			if (cookingPointSet)
			{
				cookingPoint = Vector3.zero;
				cookingPointSet = false;
			}
			else
			{
				GameObject player = GetPlayer();
				if (player != null)
				{
					cookingPoint = player.transform.position;
					cookingPointSet = true;
				}
			}
		}
		GUI.backgroundColor = backgroundColor2;
		num += 35;
		GUI.Label(new Rect(20f, num, 260f, 20f), "Farm Duration (Before Cook):");
		num += 22;
		GUI.Label(new Rect(20f, num, 30f, 20f), "H:");
		GUI.SetNextControlName("FarmBeforeCookHoursField");
		farmBeforeCookHours = GUI.TextField(new Rect(45f, num, 30f, 20f), farmBeforeCookHours, 2);
		GUI.Label(new Rect(90f, num, 30f, 20f), "M:");
		GUI.SetNextControlName("FarmBeforeCookMinutesField");
		farmBeforeCookMinutes = GUI.TextField(new Rect(105f, num, 30f, 20f), farmBeforeCookMinutes, 2);
		GUI.Label(new Rect(150f, num, 30f, 20f), "S:");
		GUI.SetNextControlName("FarmBeforeCookSecondsField");
		farmBeforeCookSeconds = GUI.TextField(new Rect(165f, num, 30f, 20f), farmBeforeCookSeconds, 2);
		GUI.backgroundColor = ((farmBeforeCookActive || farmBeforeCookSetPressed) ? Color.green : backgroundColor2);
		if (GUI.Button(new Rect(200f, num, 45f, 22f), "Set"))
		{
			farmBeforeCookSetPressed = true;
			StartFarmBeforeCookTimer();
		}
		else
		{
			farmBeforeCookSetPressed = false;
		}
		GUI.backgroundColor = backgroundColor2;
		num += 28;
		if (farmBeforeCookActive)
		{
			int value7 = Mathf.FloorToInt(farmBeforeCookRemaining / 3600f);
			int value8 = Mathf.FloorToInt(farmBeforeCookRemaining % 3600f / 60f);
			int value9 = Mathf.FloorToInt(farmBeforeCookRemaining % 60f);
			GUI.color = Color.yellow;
			GUI.Label(new Rect(20f, num, 200f, 20f), $"Farm Time Left: {value7:00}:{value8:00}:{value9:00}");
			GUI.color = Color.white;
			num += 22;
		}
		else if (farmBeforeCookTotal > 0f)
		{
			int value10 = Mathf.FloorToInt(farmBeforeCookTotal / 3600f);
			int value11 = Mathf.FloorToInt(farmBeforeCookTotal % 3600f / 60f);
			int value12 = Mathf.FloorToInt(farmBeforeCookTotal % 60f);
			GUI.color = Color.green;
			GUI.Label(new Rect(20f, num, 200f, 20f), $"Farm Duration Set: {value10:00}:{value11:00}:{value12:00}");
			GUI.color = Color.white;
			num += 25;
		}
		num += 10;
		GUI.Label(new Rect(20f, num, 60f, 20f), "Status:");
		GUI.color = (autoFarmCookActive ? Color.green : Color.white);
		GUI.Label(new Rect(70f, num, 210f, 20f), autoFarmCookStatus);
		GUI.color = Color.white;
		num += 25;
		bool flag3 = flag && !flag2 && autoFarmCookMasterTotal > 0f && cookingPointSet && farmBeforeCookTotal > 0f;
		GUI.enabled = flag3 || autoFarmCookActive;
		GUI.backgroundColor = (autoFarmCookActive ? Color.red : (flag3 ? Color.green : Color.gray));
		if (GUI.Button(new Rect(20f, num, 260f, 35f), autoFarmCookActive ? "STOP AUTO FARM/COOK" : "START AUTO FARM/COOK"))
		{
			if (autoFarmCookActive)
			{
				ShutdownAutoFarmCook();
			}
			else if (flag3)
			{
				if (showTruffleRadar && !skipTrufflePopup)
				{
					truffleCooldownPopupAction = "AutoFarmCook";
					showTruffleCooldownPopup = true;
				}
				else
				{
					StartAutoFarmCook();
				}
			}
		}
		GUI.backgroundColor = Color.white;
		GUI.enabled = true;
		num += 40;
		num += 25;
		GUI.Label(new Rect(20f, num, 260f, 20f), "Farming Speed: " + autoFarmCookFarmSpeed.ToString("F1") + "x");
		num += 20;
		autoFarmCookFarmSpeed = GUI.HorizontalSlider(new Rect(20f, num, 260f, 20f), autoFarmCookFarmSpeed, 1f, 10f);
		num += 25;
		GUI.Label(new Rect(20f, num, 260f, 20f), "Cooking Speed: " + autoFarmCookCookSpeed.ToString("F1") + "x");
		num += 20;
		autoFarmCookCookSpeed = GUI.HorizontalSlider(new Rect(20f, num, 260f, 20f), autoFarmCookCookSpeed, 1f, 10f);
	}

	private void StartMasterTimer()
	{
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		int.TryParse(autoFarmCookMasterHours, out result);
		int.TryParse(autoFarmCookMasterMinutes, out result2);
		int.TryParse(autoFarmCookMasterSeconds, out result3);
		autoFarmCookMasterTotal = result * 3600 + result2 * 60 + result3;
		if (autoFarmCookMasterTotal > 0f)
		{
			autoFarmCookMasterRemaining = autoFarmCookMasterTotal;
			autoFarmCookStatus = "Master timer configured";
		}
		else
		{
			autoFarmCookMasterActive = false;
		}
	}

	private void StartFarmBeforeCookTimer()
	{
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		int.TryParse(farmBeforeCookHours, out result);
		int.TryParse(farmBeforeCookMinutes, out result2);
		int.TryParse(farmBeforeCookSeconds, out result3);
		farmBeforeCookTotal = result * 3600 + result2 * 60 + result3;
		if (farmBeforeCookTotal > 0f)
		{
			farmBeforeCookRemaining = farmBeforeCookTotal;
			autoFarmCookStatus = "Farm duration configured";
		}
		else
		{
			farmBeforeCookActive = false;
		}
	}

	private void StartAutoFarmCook()
	{
		if (!autoFarmCookActive)
		{
			autoFarmCookActive = true;
			autoFarmCookStatus = "Starting...";
			autoFarmCookMasterActive = true;
			autoFarmCookMasterStartTime = Time.unscaledTime;
			autoFarmCookMasterRemaining = autoFarmCookMasterTotal;
			farmBeforeCookActive = true;
			farmBeforeCookStartTime = Time.unscaledTime;
			farmBeforeCookRemaining = farmBeforeCookTotal;
			if (!autoFarmActive)
			{
				ToggleAutoFarm();
			}
			gameSpeed = autoFarmCookFarmSpeed;
			farmCookState = AutoFarmCookState.Farming;
			autoFarmCookStatus = "Farming...";
		}
	}

	private void RunAutoFarmCookLogic()
	{
		if (!autoFarmCookActive)
		{
			return;
		}
		if (autoFarmCookMasterActive)
		{
			autoFarmCookMasterRemaining = autoFarmCookMasterTotal - (Time.unscaledTime - autoFarmCookMasterStartTime);
			if (autoFarmCookMasterRemaining <= 0f)
			{
				ShutdownAutoFarmCook();
				return;
			}
		}
		switch (farmCookState)
		{
		case AutoFarmCookState.Farming:
			if (farmBeforeCookActive)
			{
				farmBeforeCookRemaining = farmBeforeCookTotal - (Time.unscaledTime - farmBeforeCookStartTime);
				if (farmBeforeCookRemaining <= 0f)
				{
					farmBeforeCookActive = false;
					if (farmPausedBySystem || isAutoRepairRunning || isEating)
					{
						farmCookTransitionPending = true;
						farmPausedBySystem = false;
						autoFarmCookStatus = "Waiting for repair/eat to finish...";
					}
					else
					{
						TransitionToCooking();
					}
					break;
				}
			}
			if (farmCookTransitionPending && !farmPausedBySystem && !isAutoRepairRunning && !isRepairing && !isEating)
			{
				farmCookTransitionPending = false;
				TransitionToCooking();
			}
			else if (!autoFarmActive && !farmPausedBySystem && !farmCookTransitionPending)
			{
				ToggleAutoFarm();
			}
			break;
		case AutoFarmCookState.TeleportingToCook:
			if (teleportFramesRemaining <= 0)
			{
				farmCookState = AutoFarmCookState.WaitingForLoad;
				farmCookStateTimer = Time.unscaledTime + areaLoadDelay;
				autoFarmCookStatus = "Loading cooking area...";
			}
			break;
		case AutoFarmCookState.WaitingForLoad:
			if (Time.unscaledTime >= farmCookStateTimer)
			{
				autoCookEnabled = true;
				gameSpeed = autoFarmCookCookSpeed;
				autoFarmCookStatus = "Cooking...";
				farmCookState = AutoFarmCookState.Cooking;
				farmCookStateTimer = Time.unscaledTime;
				cookPhaseStartTime = Time.unscaledTime;
				lastConfirmClickTime = Time.unscaledTime;
			}
			break;
		case AutoFarmCookState.Cooking:
			if (Time.unscaledTime - cookPhaseStartTime > 600f)
			{
				autoCookEnabled = false;
				cookingCleanupMode = false;
				if (cookMoveKeyIndex >= 0)
				{
					TrySendMove(Vector2.zero);
					cookMoveKeyIndex = -1;
				}
				TransitionToFarming();
			}
			else if (!autoCookEnabled && !cookingCleanupMode)
			{
				if (cookMoveKeyIndex >= 0)
				{
					TrySendMove(Vector2.zero);
					cookMoveKeyIndex = -1;
				}
				TransitionToFarming();
			}
			else if (cookingCleanupMode)
			{
				float value = Time.unscaledTime - cookingPanelClosedTime;
				autoFarmCookStatus = $"Cleaning up... ({value:F0}s)";
			}
			else if (autoCookEnabled)
			{
				float value2 = Time.unscaledTime - farmCookStateTimer;
				autoFarmCookStatus = $"Cooking... ({value2:F0}s)";
			}
			break;
		}
	}

	private void TransitionToCooking()
	{
		if (!cookingPointSet)
		{
			autoFarmCookStatus = "ERROR: No cooking point!";
			ShutdownAutoFarmCook();
			return;
		}
		if (autoFarmActive)
		{
			ToggleAutoFarm();
		}
		gameSpeed = autoFarmCookCookSpeed;
		TeleportToLocation(cookingPoint);
		farmCookState = AutoFarmCookState.TeleportingToCook;
		autoFarmCookStatus = "Teleporting to cooking point...";
	}

	private void TransitionToFarming()
	{
		farmBeforeCookActive = true;
		farmBeforeCookStartTime = Time.unscaledTime;
		farmBeforeCookRemaining = farmBeforeCookTotal;
		if (!autoFarmActive)
		{
			ToggleAutoFarm();
		}
		gameSpeed = autoFarmCookFarmSpeed;
		farmCookState = AutoFarmCookState.Farming;
		autoFarmCookStatus = "Farming...";
	}

	private void DisableAllAutomation()
	{
		if (autoFarmCookActive)
		{
			ShutdownAutoFarmCook();
		}
		if (autoFarmActive)
		{
			ToggleAutoFarm();
		}
		if (isEating)
		{
			CloseInventory();
			isEating = false;
			eatStep = 0;
		}
		if (isAutoRepairRunning || isRepairing)
		{
			CloseInventory();
			isRepairing = false;
			isAutoRepairRunning = false;
			autoRepairWaiting = false;
			repairStep = 0;
		}
		farmPausedBySystem = false;
		farmCookTransitionPending = false;
		autoFarmEnabled = false;
		autoCookEnabled = false;
		bypassEnabled = false;
		birdVacuumEnabled = false;
		overlapBypassEnabled = false;
		multiJumpEnabled = false;
		autoSnowEnabled = false;
		standaloneAutoEatEnabled = false;
		autoEatEnabled = false;
		autoRepairOnDurability = false;
		autoRepairOnDurabilityFarm = false;
		farmSettingsConfirmed = false;
		gameSpeed = 1f;
		if (cookMoveKeyIndex >= 0)
		{
			TrySendMove(Vector2.zero);
			cookMoveKeyIndex = -1;
		}
		cookingCleanupMode = false;
	}

	private void ShutdownAutoFarmCook()
	{
		if (autoFarmActive)
		{
			ToggleAutoFarm();
		}
		autoCookEnabled = false;
		cookingCleanupMode = false;
		if (cookMoveKeyIndex >= 0)
		{
			TrySendMove(Vector2.zero);
			cookMoveKeyIndex = -1;
		}
		autoFarmEnabled = false;
		bypassEnabled = false;
		birdVacuumEnabled = false;
		gameSpeed = 1f;
		showOysterRadar = false;
		showButtonRadar = false;
		showPennyBunRadar = false;
		showShiitakeRadar = false;
		showTruffleRadar = false;
		showBlueberryRadar = false;
		showRaspberryRadar = false;
		showBubbleRadar = false;
		showInsectRadar = false;
		showCustomRadar = false;
		showAppleRadar = false;
		showFishRadar = false;
		CheckRadarAutoToggle();
		autoFarmCookActive = false;
		autoFarmCookMasterActive = false;
		farmBeforeCookActive = false;
		farmCookState = AutoFarmCookState.Idle;
		autoFarmCookStatus = "Idle";
		farmPausedBySystem = false;
		farmCookTransitionPending = false;
	}

	private void DrawAutomationTab(int startY)
	{
		GUI.enabled = !autoFarmCookActive;
		GUI.Label(new Rect(20f, startY, 260f, 20f), "Automation & Tweaks");
		int num = startY + 25;
		bool num2 = autoFarmEnabled;
		autoFarmEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), autoFarmEnabled, "Auto Collect");
		if (num2 && !autoFarmEnabled)
		{
			autoFarmDurationActive = false;
			autoFarmDurationRemaining = 0f;
			setButtonPressed = false;
		}
		num += 25;
		if (autoFarmEnabled)
		{
			GUI.Label(new Rect(40f, num, 240f, 20f), "Collect Types:");
			num += 22;
			GUI.DrawTexture(new Rect(38f, (float)num - 18f, 1f, 28f), GetLineTexture());
			GUI.DrawTexture(new Rect(38f, (float)num + 9f, 12f, 1f), GetLineTexture());
			collectMushrooms = GUI.Toggle(new Rect(40f, num, 240f, 20f), collectMushrooms, "  Mushrooms");
			num += 22;
			GUI.DrawTexture(new Rect(38f, (float)num - 18f, 1f, 28f), GetLineTexture());
			GUI.DrawTexture(new Rect(38f, (float)num + 9f, 12f, 1f), GetLineTexture());
			collectBerries = GUI.Toggle(new Rect(40f, num, 240f, 20f), collectBerries, "  Berries / Bushes / Plants");
			num += 32;
		}
		else
		{
			num += 5;
		}
		bool num3 = autoCookEnabled;
		autoCookEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), autoCookEnabled, "Auto Cook");
		if (num3 && !autoCookEnabled)
		{
			cookingCleanupMode = false;
			if (cookMoveKeyIndex >= 0)
			{
				TrySendMove(Vector2.zero);
				cookMoveKeyIndex = -1;
			}
		}
		num += 30;
		if (autoCookEnabled)
		{
			GUI.DrawTexture(new Rect(28f, (float)num - 18f, 1f, 28f), GetLineTexture());
			GUI.DrawTexture(new Rect(28f, (float)num + 9f, 12f, 1f), GetLineTexture());
			GUI.backgroundColor = (cookMovementEnabled ? Color.green : Color.white);
			cookMovementEnabled = GUI.Toggle(new Rect(30f, num, 250f, 22f), cookMovementEnabled, "  Move While Cooking");
			GUI.backgroundColor = Color.white;
			if (!cookMovementEnabled && cookMoveKeyIndex >= 0)
			{
				TrySendMove(Vector2.zero);
				cookMoveKeyIndex = -1;
			}
			num += 25;
		}
		bypassEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), bypassEnabled, "Hide UI + Player (Client Side)");
		num += 30;
		birdVacuumEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), birdVacuumEnabled, "Bird Vacuum (Client Side)");
		num += 30;
		overlapBypassEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), overlapBypassEnabled, "Bypass Overlap Building");
		num += 30;
		GUI.backgroundColor = (autoSnowEnabled ? Color.green : Color.white);
		autoSnowEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), autoSnowEnabled, "Auto Snow Sculpting");
		GUI.backgroundColor = Color.white;
		num += 30;
		bool num4 = multiJumpEnabled;
		multiJumpEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), multiJumpEnabled, "Multi Jump");
		if (num4 && !multiJumpEnabled)
		{
			isJumping = false;
			jumpCount = 0;
			jumpVelocityY = 0f;
			jumpXZVelocity = Vector3.zero;
		}
		num += 35;
		GUI.backgroundColor = (standaloneAutoEatEnabled ? Color.green : Color.white);
		standaloneAutoEatEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), standaloneAutoEatEnabled, "Auto Eat (Standalone)");
		GUI.backgroundColor = Color.white;
		if (standaloneAutoEatEnabled)
		{
			num += 22;
			GUI.Label(new Rect(40f, num, 200f, 20f), "Eat at Energy: <= " + eatEnergyThreshold);
			num += 20;
			eatEnergyThreshold = (int)GUI.HorizontalSlider(new Rect(40f, num, 220f, 20f), eatEnergyThreshold, 10f, 50f);
			num += 22;
			if (currentEnergy >= 0)
			{
				GUI.color = ((currentEnergy <= eatEnergyThreshold) ? Color.red : Color.green);
				GUI.Label(new Rect(40f, num, 240f, 20f), $"Energy: {currentEnergy}/{maxEnergy}");
				GUI.color = Color.white;
				num += 20;
			}
			if (isEating)
			{
				GUI.color = Color.yellow;
				GUI.Label(new Rect(40f, num, 240f, 20f), "Eating...");
				GUI.color = Color.white;
				num += 20;
			}
		}
		num += 30;
		GUI.backgroundColor = (autoRepairOnDurability ? Color.green : Color.white);
		autoRepairOnDurability = GUI.Toggle(new Rect(20f, num, 260f, 25f), autoRepairOnDurability, "Auto Repair (Standalone)");
		GUI.backgroundColor = Color.white;
		if (isAutoRepairRunning)
		{
			num += 22;
			GUI.color = Color.yellow;
			string text = (autoRepairWaiting ? ("Waiting " + Mathf.CeilToInt(autoRepairWaitTimer - Time.time) + "s...") : ("Repairing... (" + autoRepairUseCount + "/2)"));
			GUI.Label(new Rect(40f, num, 240f, 20f), text);
			GUI.color = Color.white;
		}
		num += 30;
		GUI.Label(new Rect(20f, num, 260f, 20f), $"Game Speed: {gameSpeed:F1}x");
		num += 22;
		gameSpeed = GUI.HorizontalSlider(new Rect(20f, num, 260f, 20f), gameSpeed, 1f, 10f);
		num += 40;
		GUI.backgroundColor = Color.red;
		if (GUI.Button(new Rect(20f, num, 260f, 35f), "DISABLE ALL"))
		{
			DisableAllAutomation();
		}
		GUI.backgroundColor = Color.white;
		num += 45;
		GUI.enabled = true;
	}

	private void DrawRadarTab(int startY)
	{
		GUI.enabled = !autoFarmCookActive;
		int num = startY;
		string text = (isRadarActive ? "DISABLE RADAR" : "ENABLE RADAR");
		GUI.backgroundColor = (isRadarActive ? Color.green : Color.red);
		if (GUI.Button(new Rect(20f, num, 260f, 40f), text))
		{
			ToggleRadar();
		}
		GUI.backgroundColor = Color.white;
		num += 50;
		bool flag = autoFarmActive;
		if (flag)
		{
			GUI.enabled = false;
		}
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Creature ===");
		num += 22;
		bool flag2 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showInsectRadar, "  Insects");
		if (flag2 != showInsectRadar)
		{
			showInsectRadar = flag2;
			if (!showInsectRadar && radarContainer != null)
			{
				RemoveTrackedMarkers((GameObject target) => target.name.IndexOf("p_insect_insect", StringComparison.OrdinalIgnoreCase) >= 0);
			}
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 30;
		bool flag3 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showFishRadar, "  Fish");
		if (flag3 != showFishRadar)
		{
			showFishRadar = flag3;
			if (!showFishRadar && radarContainer != null)
			{
				RemoveTrackedMarkers((GameObject target) => target.name.IndexOf("p_fish_", StringComparison.OrdinalIgnoreCase) >= 0 || target.name.IndexOf("sk_fish", StringComparison.OrdinalIgnoreCase) >= 0);
			}
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 35;
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Fruit ===");
		num += 22;
		bool flag4 = GUI.Toggle(new Rect(20f, num, 130f, 25f), showBlueberryRadar, "  Blueberries");
		if (flag4 != showBlueberryRadar)
		{
			showBlueberryRadar = flag4;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		bool flag5 = GUI.Toggle(new Rect(160f, num, 130f, 25f), showRaspberryRadar, "  Raspberries");
		if (flag5 != showRaspberryRadar)
		{
			showRaspberryRadar = flag5;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 25;
		bool flag6 = GUI.Toggle(new Rect(20f, num, 130f, 25f), showCustomRadar, "  Mandarins");
		if (flag6 != showCustomRadar)
		{
			showCustomRadar = flag6;
			CheckRadarAutoToggle();
			if (showCustomRadar && !isRadarActive)
			{
				ToggleRadar();
			}
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		bool flag7 = GUI.Toggle(new Rect(160f, num, 130f, 25f), showAppleRadar, "  Apples");
		if (flag7 != showAppleRadar)
		{
			showAppleRadar = flag7;
			CheckRadarAutoToggle();
			if (showAppleRadar && !isRadarActive)
			{
				ToggleRadar();
			}
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 25;
		if (showCustomRadar || showAppleRadar)
		{
			if (showCustomRadar)
			{
				GUI.DrawTexture(new Rect(28f, (float)num - 18f, 1f, 28f), GetLineTexture());
				GUI.DrawTexture(new Rect(28f, (float)num + 9f, 12f, 1f), GetLineTexture());
				string text2 = "+ Timber" + (mandarinIncludeTimer ? " [Timer]" : "");
				mandarinIncludeTimer = GUI.Toggle(new Rect(30f, num, 130f, 20f), mandarinIncludeTimer, text2);
			}
			if (showAppleRadar)
			{
				GUI.DrawTexture(new Rect(168f, (float)num - 18f, 1f, 28f), GetLineTexture());
				GUI.DrawTexture(new Rect(168f, (float)num + 9f, 12f, 1f), GetLineTexture());
				string text3 = "+ Timber" + (appleIncludeTimer ? " [Timer]" : "");
				appleIncludeTimer = GUI.Toggle(new Rect(170f, num, 130f, 20f), appleIncludeTimer, text3);
			}
			num += 25;
		}
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Mushrooms ===");
		num += 22;
		bool flag8 = GUI.Toggle(new Rect(20f, num, 130f, 25f), showOysterRadar, "  Oyster");
		if (flag8 != showOysterRadar)
		{
			showOysterRadar = flag8;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		bool flag9 = GUI.Toggle(new Rect(160f, num, 130f, 25f), showButtonRadar, "  Button");
		if (flag9 != showButtonRadar)
		{
			showButtonRadar = flag9;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 25;
		bool flag10 = GUI.Toggle(new Rect(20f, num, 130f, 25f), showPennyBunRadar, "  Penny Bun");
		if (flag10 != showPennyBunRadar)
		{
			showPennyBunRadar = flag10;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		bool flag11 = GUI.Toggle(new Rect(160f, num, 130f, 25f), showShiitakeRadar, "  Shiitake");
		if (flag11 != showShiitakeRadar)
		{
			showShiitakeRadar = flag11;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 35;
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Materials ===");
		num += 22;
		bool flag12 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showOreRadar, "  Ore");
		if (flag12 != showOreRadar)
		{
			showOreRadar = flag12;
			CheckRadarAutoToggle();
			if (showOreRadar && !isRadarActive)
			{
				ToggleRadar();
			}
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 35;
		bool flag13 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showStoneRadar, "  Stone");
		if (flag13 != showStoneRadar)
		{
			showStoneRadar = flag13;
			CheckRadarAutoToggle();
			if (showStoneRadar && !isRadarActive)
			{
				ToggleRadar();
			}
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 35;
		GUI.enabled = !autoFarmCookActive;
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Special ===");
		num += 22;
		bool flag14 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showBubbleRadar, "  Bubbles");
		if (flag14 != showBubbleRadar)
		{
			showBubbleRadar = flag14;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 30;
		bool flag15 = GUI.Toggle(new Rect(20f, num, 140f, 25f), showTruffleRadar, "  Black Truffle");
		if (flag15 != showTruffleRadar)
		{
			showTruffleRadar = flag15;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		if (showTruffleRadar && Time.unscaledTime < truffleInternalCooldown)
		{
			float num2 = truffleInternalCooldown - Time.unscaledTime;
			int num3 = (int)(num2 / 60f);
			int num4 = (int)(num2 % 60f);
			GUI.color = Color.yellow;
			GUI.Label(new Rect(155f, num, 200f, 25f), "Black Truffle CD: " + num3 + "m " + num4 + "s");
			GUI.color = Color.white;
		}
		num += 35;
		if (flag)
		{
			GUI.enabled = !autoFarmCookActive;
		}
		GUI.enabled = true;
	}

	private void MarkNearestBlueberryCollected()
	{
		Camera main = Camera.main;
		Transform transform = ((main != null) ? main.transform : null);
		if (transform == null)
		{
			return;
		}
		Vector3 position = transform.position;
		int num = -1;
		float num2 = float.MaxValue;
		float num3 = 5f * 5f;
		for (int i = 0; i < blueberryPositions.Length; i++)
		{
			if ((!blueberryCooldowns.ContainsKey(i) || !(Time.unscaledTime < blueberryCooldowns[i])) && (!blueberryJustCollected.ContainsKey(i) || !(Time.unscaledTime < blueberryJustCollected[i])))
			{
				float sqrMagnitude = (position - blueberryPositions[i]).sqrMagnitude;
				if (sqrMagnitude < num2 && sqrMagnitude < num3)
				{
					num2 = sqrMagnitude;
					num = i;
				}
			}
		}
		if (num != -1)
		{
			float unscaledTime = Time.unscaledTime;
			blueberryJustCollected[num] = unscaledTime + 4f;
			blueberryCooldowns[num] = unscaledTime + blueberryCooldownDuration;
			blueberryHideUntil[num] = unscaledTime + 4f + 10f;
		}
	}

	private void CheckManualBlueberryCollection()
	{
		if (!TryGetInteractionButtonButton("interaction_8", out var button))
		{
			lastBlueberryButton = null;
			return;
		}
		if (button != lastBlueberryButton)
		{
			lastBlueberryButton = button;
			button.onClick.AddListener((System.Action)delegate
			{
				MarkNearestBlueberryCollected();
			});
		}
	}

	private void MarkNearestRaspberryCollected()
	{
		Camera main = Camera.main;
		Transform transform = ((main != null) ? main.transform : null);
		if (transform == null)
		{
			return;
		}
		Vector3 position = transform.position;
		int num = -1;
		float num2 = float.MaxValue;
		float num3 = 5f * 5f;
		for (int i = 0; i < raspberryPositions.Length; i++)
		{
			if ((!raspberryCooldowns.ContainsKey(i) || !(Time.unscaledTime < raspberryCooldowns[i])) && (!raspberryJustCollected.ContainsKey(i) || !(Time.unscaledTime < raspberryJustCollected[i])))
			{
				float sqrMagnitude = (position - raspberryPositions[i]).sqrMagnitude;
				if (sqrMagnitude < num2 && sqrMagnitude < num3)
				{
					num2 = sqrMagnitude;
					num = i;
				}
			}
		}
		if (num != -1)
		{
			float unscaledTime = Time.unscaledTime;
			raspberryJustCollected[num] = unscaledTime + 4f;
			raspberryCooldowns[num] = unscaledTime + raspberryCooldownDuration;
			raspberryHideUntil[num] = unscaledTime + 4f + 10f;
		}
	}

	private void CheckManualRaspberryCollection()
	{
		if (!TryGetInteractionButtonButton("interaction_8", out var button))
		{
			lastRaspberryButton = null;
			return;
		}
		if (button != lastRaspberryButton)
		{
			lastRaspberryButton = button;
			button.onClick.AddListener((System.Action)delegate
			{
				MarkNearestRaspberryCollected();
			});
		}
	}

	private void MarkNearestMandarinCollected()
	{
		Camera main = Camera.main;
		Transform transform = ((main != null) ? main.transform : null);
		if (transform == null)
		{
			return;
		}
		Vector3 position = transform.position;
		int num = -1;
		float num2 = float.MaxValue;
		float num3 = 5f * 5f;
		for (int i = 0; i < mandarinPositions.Length; i++)
		{
			if ((!customCooldowns.ContainsKey(i) || !(Time.unscaledTime < customCooldowns[i])) && (!customJustCollected.ContainsKey(i) || !(Time.unscaledTime < customJustCollected[i])))
			{
				float sqrMagnitude = (position - mandarinPositions[i]).sqrMagnitude;
				if (sqrMagnitude < num2 && sqrMagnitude < num3)
				{
					num2 = sqrMagnitude;
					num = i;
				}
			}
		}
		if (num != -1)
		{
			float unscaledTime = Time.unscaledTime;
			customJustCollected[num] = unscaledTime + 4f;
			customCooldowns[num] = unscaledTime + customCooldownDuration;
			customHideUntil[num] = unscaledTime + 4f + 10f;
		}
	}

	private void CheckManualMandarinCollection()
	{
		if (!TryGetInteractionButtonButton("interaction_8", out var button))
		{
			lastMandarinButton = null;
			return;
		}
		if (button != lastMandarinButton)
		{
			lastMandarinButton = button;
			button.onClick.AddListener((System.Action)delegate
			{
				MarkNearestMandarinCollected();
			});
		}
	}

	private void MarkNearestAppleCollected()
	{
		Camera main = Camera.main;
		Transform transform = ((main != null) ? main.transform : null);
		if (transform == null)
		{
			return;
		}
		Vector3 position = transform.position;
		int num = -1;
		float num2 = float.MaxValue;
		float num3 = 5f * 5f;
		for (int i = 0; i < applePositions.Length; i++)
		{
			if ((!appleCooldowns.ContainsKey(i) || !(Time.unscaledTime < appleCooldowns[i])) && (!appleJustCollected.ContainsKey(i) || !(Time.unscaledTime < appleJustCollected[i])))
			{
				float sqrMagnitude = (position - applePositions[i]).sqrMagnitude;
				if (sqrMagnitude < num2 && sqrMagnitude < num3)
				{
					num2 = sqrMagnitude;
					num = i;
				}
			}
		}
		if (num != -1)
		{
			float unscaledTime = Time.unscaledTime;
			appleJustCollected[num] = unscaledTime + 4f;
			appleCooldowns[num] = unscaledTime + appleCooldownDuration;
			appleHideUntil[num] = unscaledTime + 4f + 10f;
		}
	}

	private void CheckManualAppleCollection()
	{
		if (!TryGetInteractionButtonButton("interaction_8", out var button))
		{
			lastAppleButton = null;
			return;
		}
		if (button != lastAppleButton)
		{
			lastAppleButton = button;
			button.onClick.AddListener((System.Action)delegate
			{
				MarkNearestAppleCollected();
			});
		}
	}

	private void CleanupExpiredCooldowns()
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < nextCooldownCleanupTime)
		{
			return;
		}
		nextCooldownCleanupTime = unscaledTime + CooldownCleanupInterval;
		bool flag = false;
		flag |= RemoveExpiredCooldownEntries(blueberryCooldowns, blueberryHideUntil, blueberryJustCollected, unscaledTime);
		flag |= RemoveExpiredCooldownEntries(raspberryCooldowns, raspberryHideUntil, raspberryJustCollected, unscaledTime);
		flag |= RemoveExpiredCooldownEntries(customCooldowns, customHideUntil, customJustCollected, unscaledTime);
		flag |= RemoveExpiredCooldownEntries(appleCooldowns, appleHideUntil, appleJustCollected, unscaledTime);
		flag |= RemoveExpiredCooldownEntries(oreCooldowns, unscaledTime);
		flag |= RemoveExpiredCooldownEntries(stoneCooldowns, unscaledTime);
		if (flag)
		{
			RunRadar();
		}
	}

	private void RunAutoCollectLogic()
	{
		if (!TryGetInteractionButtonState(out var button, out var spriteName))
		{
			return;
		}
		bool flag = false;
		if (spriteName.IndexOf("mushroom", StringComparison.OrdinalIgnoreCase) >= 0 && collectMushrooms)
		{
			flag = true;
		}
		else if (spriteName.IndexOf("interaction_8", StringComparison.OrdinalIgnoreCase) >= 0 && collectBerries)
		{
			flag = true;
		}
		else if (collectOther && spriteName.IndexOf("mushroom", StringComparison.OrdinalIgnoreCase) < 0 && spriteName.IndexOf("interaction_8", StringComparison.OrdinalIgnoreCase) < 0)
		{
			flag = true;
		}
		if (flag && button != null && button.interactable)
		{
			button.onClick.Invoke();
			autoCollectClickedSinceArrival = true;
			ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/exit@btn@go");
		}
	}

	private void RunAutoCookLogic()
	{
		if (!cookingCleanupMode && IsAddButtonVisible())
		{
			cookingCleanupMode = true;
			cookingPanelClosed = false;
		}
		Button[] array2;
		if (cookingCleanupMode)
		{
			if (!cookingPanelClosed)
			{
				GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)");
				if (gameObject != null)
				{
					string[] array = new string[6] { "back@w", "back@btn", "close@btn", "closeBtn@w", "BackBtn", "back_btn" };
					foreach (string text in array)
					{
						Transform transform = gameObject.transform.Find(text);
						if (transform == null)
						{
							array2 = gameObject.GetComponentsInChildren<Button>(includeInactive: true);
							foreach (Button button in array2)
							{
								if (button.name == text && button.gameObject.activeInHierarchy && button.interactable)
								{
									button.onClick.Invoke();
									cookingPanelClosed = true;
									cookingPanelClosedTime = Time.unscaledTime;
									return;
								}
							}
						}
						else
						{
							Button component = transform.GetComponent<Button>();
							if (component != null && transform.gameObject.activeInHierarchy)
							{
								component.onClick.Invoke();
								cookingPanelClosed = true;
								cookingPanelClosedTime = Time.unscaledTime;
								break;
							}
						}
					}
					return;
				}
				cookingPanelClosed = true;
				cookingPanelClosedTime = Time.unscaledTime;
			}
			if (!ClickCookingCleanup() && !(Time.unscaledTime - cookingPanelClosedTime < 15f))
			{
				cookingCleanupMode = false;
				cookingPanelClosed = false;
				autoCookEnabled = false;
				if (cookMoveKeyIndex >= 0)
				{
					TrySendMove(Vector2.zero);
					cookMoveKeyIndex = -1;
				}
			}
			return;
		}
		bool flag = false;
		GameObject gameObject2 = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)/AniRoot@queueanimation/detail@t/btnBar@go/confirm@swapbtn");
		if (gameObject2 != null)
		{
			Button component2 = gameObject2.GetComponent<Button>();
			if (component2 != null && gameObject2.activeInHierarchy && component2.interactable)
			{
				component2.onClick.Invoke();
				lastConfirmClickTime = Time.unscaledTime;
				flag = true;
			}
		}
		ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
		ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_danger@list/CommonIconForCookDanger(Clone)/root_visible@go/icon@img@btn");
		if (flag || !(Time.unscaledTime - lastConfirmClickTime > 5f))
		{
			return;
		}
		GameObject gameObject3 = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)");
		if (!(gameObject3 != null))
		{
			return;
		}
		array2 = gameObject3.GetComponentsInChildren<Button>(includeInactive: true);
		foreach (Button button2 in array2)
		{
			if (button2.gameObject.activeInHierarchy && button2.interactable)
			{
				string text2 = button2.name;
				if (text2.IndexOf("confirm", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("queue", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("cook", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("start", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					button2.onClick.Invoke();
					lastConfirmClickTime = Time.unscaledTime;
					break;
				}
			}
		}
	}

	private bool IsAddButtonVisible()
	{
		GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)/AniRoot@queueanimation/detail@t/material@list");
		if (gameObject == null)
		{
			return false;
		}
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			Transform transform = gameObject.transform.GetChild(i).Find("Root/cornerButton@frame/add@btn");
			if (transform != null && transform.gameObject.activeInHierarchy)
			{
				return true;
			}
		}
		return false;
	}

	private bool ClickCookingCleanup()
	{
		bool result = false;
		string[] array = new string[2] { "ui_dynamic_interaction_900", "ui_dynamic_interaction_902" };
		RefreshActiveImageCache();
		Image[] array2 = cachedActiveImages;
		foreach (Image item in array2)
		{
			if (item == null || item.sprite == null || !item.gameObject.activeInHierarchy)
			{
				continue;
			}
			string name = item.sprite.name;
			string[] array3 = array;
			foreach (string value in array3)
			{
				if (name.Contains(value))
				{
					result = true;
					Button button = item.GetComponent<Button>();
					if (button == null)
					{
						button = item.GetComponentInParent<Button>();
					}
					if (button != null && button.interactable)
					{
						button.onClick.Invoke();
					}
					break;
				}
			}
		}
		return result;
	}

	private bool IsOutOfIngredients()
	{
		GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)");
		if (gameObject == null)
		{
			return false;
		}
		foreach (Transform componentsInChild in gameObject.GetComponentsInChildren<Transform>(includeInactive: true))
		{
			if (componentsInChild.name == "mask@go")
			{
				Image component = componentsInChild.GetComponent<Image>();
				if (component != null && component.enabled)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool TrySendMove(Vector2 direction)
	{
		if (!inputManagerSearched)
		{
			inputManagerSearched = true;
			System.Reflection.Assembly[] assemblies = System.AppDomain.CurrentDomain.GetAssemblies();
			foreach (System.Reflection.Assembly assembly in assemblies)
			{
				try
				{
					System.Type[] types = RuntimeTypeResolver.TryGetTypes(assembly);
					foreach (System.Type type in types)
					{
						if (!(type.FullName == "Il2CppScriptsRefactory.BaseService.Input.InputManager"))
						{
							continue;
						}
						System.Reflection.PropertyInfo property = type.GetProperty("Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
						if (property != null)
						{
							cachedInputManager = property.GetValue(null);
						}
						System.Reflection.MethodInfo[] methods = type.GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
						foreach (System.Reflection.MethodInfo methodInfo in methods)
						{
							if (methodInfo.Name == "SendMoveValueToControl" && methodInfo.GetParameters().Length == 2)
							{
								cachedSendMoveMethod = methodInfo;
							}
						}
						if (cachedSendMoveMethod != null && cachedInputManager != null)
						{
							return true;
						}
					}
				}
				catch (System.Exception)
				{
				}
			}
			if (cachedSendMoveMethod == null || cachedInputManager == null)
			{
				return false;
			}
		}
		try
		{
			cachedSendMoveMethod.Invoke(cachedInputManager, new object[2] { 0u, direction });
			return true;
		}
		catch (System.Exception)
		{
			return false;
		}
	}

	private void UpdateCookMovement()
	{
		if ((!autoCookEnabled && !cookingCleanupMode) || !cookMovementEnabled)
		{
			if (cookMoveKeyIndex >= 0)
			{
				TrySendMove(Vector2.zero);
				cookMoveKeyIndex = -1;
			}
			return;
		}
		if (cookMoveKeyIndex < 0)
		{
			cookMoveKeyIndex = 0;
			cookMoveKeyStartTime = Time.unscaledTime;
		}
		if (Time.unscaledTime - cookMoveKeyStartTime >= 0.5f)
		{
			cookMoveKeyIndex = (cookMoveKeyIndex + 1) % cookMoveDirections.Length;
			cookMoveKeyStartTime = Time.unscaledTime;
		}
		TrySendMove(cookMoveDirections[cookMoveKeyIndex]);
	}

	private void UpdateNoThrowRecovery()
	{
		if (!noThrowRecoveryActive)
		{
			return;
		}
		if (!noThrowPositionWasActive)
		{
			TrySendMove(Vector2.zero);
			noThrowRecoveryActive = false;
			noThrowPositionDetected = false;
			noThrowRecoveryKeyIndex = -1;
			noThrowWaitingToRetry = true;
			noThrowRetryTime = Time.unscaledTime + 2f;
			return;
		}
		if (Time.unscaledTime - noThrowRecoveryStartTime > 6f)
		{
			TrySendMove(Vector2.zero);
			noThrowRecoveryActive = false;
			noThrowRecoveryKeyIndex = -1;
			return;
		}
		if (noThrowRecoveryKeyIndex < 0)
		{
			noThrowRecoveryKeyIndex = 0;
			noThrowRecoveryStartTime = Time.unscaledTime;
		}
		if (Time.unscaledTime - noThrowRecoveryStartTime >= 0.5f)
		{
			noThrowRecoveryKeyIndex = (noThrowRecoveryKeyIndex + 1) % cookMoveDirections.Length;
			noThrowRecoveryStartTime = Time.unscaledTime;
		}
		TrySendMove(cookMoveDirections[noThrowRecoveryKeyIndex]);
	}

	private void ClickButtonIfExists(string path)
	{
		GameObject gameObject = FindCachedObject(path);
		if (!(gameObject == null))
		{
			Button component = gameObject.GetComponent<Button>();
			if (component != null && gameObject.activeInHierarchy && component.interactable)
			{
				component.onClick.Invoke();
			}
		}
	}

	private void ClickGameObject(string path)
	{
		GameObject gameObject = FindCachedObject(path);
		if (!(gameObject == null) && gameObject.activeInHierarchy)
		{
			Button button = gameObject.GetComponent<Button>();
			if (button == null)
			{
				button = gameObject.GetComponentInParent<Button>();
			}
			if (button != null && button.interactable)
			{
				button.onClick.Invoke();
				return;
			}
			PointerEventData eventData = new PointerEventData(EventSystem.current);
			ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.pointerClickHandler);
		}
	}

	private void FireClickAtScreenPos(Vector2 pos, string type = "Click")
	{
		if (EventSystem.current == null)
		{
			return;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = pos;
		Il2CppSystem.Collections.Generic.List<RaycastResult> list = new Il2CppSystem.Collections.Generic.List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		if (list.Count != 0)
		{
			if (type == "Down")
			{
				ExecuteEvents.Execute(list[0].gameObject, pointerEventData, ExecuteEvents.pointerDownHandler);
			}
			else if (type == "Up")
			{
				ExecuteEvents.Execute(list[0].gameObject, pointerEventData, ExecuteEvents.pointerUpHandler);
			}
			else
			{
				ExecuteEvents.Execute(list[0].gameObject, pointerEventData, ExecuteEvents.pointerClickHandler);
			}
		}
	}

	private void ClickActiveSpriteImage(string spriteName)
	{
		if (!TryGetActiveSpriteImage(spriteName, out var image))
		{
			return;
		}
		Button button = image.GetComponent<Button>();
		if (button == null)
		{
			button = image.GetComponentInParent<Button>();
		}
		if (button != null && button.interactable)
		{
			button.onClick.Invoke();
			return;
		}
		PointerEventData eventData = new PointerEventData(EventSystem.current);
		ExecuteEvents.Execute(image.gameObject, eventData, ExecuteEvents.pointerClickHandler);
	}

	private void RunBypassLogic(bool shouldHide)
	{
		bool targetState = !shouldHide;
		ManageObject(ref cacheStatusAnim, "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation", targetState);
		ManageObject(ref cacheCookUI, "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_normal@list", targetState);
		ManageObject(ref cacheSkeletonBody, "p_player_skeleton(Clone)/sk_player_player_skeleton", targetState);
	}

	private void ManageObject(ref GameObject cached, string path, bool targetState)
	{
		if (cached == null)
		{
			cached = FindCachedObject(path);
		}
		if (cached != null && cached.activeSelf != targetState)
		{
			cached.SetActive(targetState);
		}
	}

	private GameObject FindCachedObject(string path, float retryInterval = CachedObjectRetryInterval)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		if (objectPathCache.TryGetValue(path, out var value) && value != null)
		{
			return value;
		}
		float unscaledTime = Time.unscaledTime;
		if (objectPathNextLookupTime.TryGetValue(path, out var value2) && unscaledTime < value2)
		{
			return null;
		}
		GameObject gameObject = GameObject.Find(path);
		objectPathNextLookupTime[path] = unscaledTime + retryInterval;
		if (gameObject != null)
		{
			objectPathCache[path] = gameObject;
		}
		else
		{
			objectPathCache.Remove(path);
		}
		return gameObject;
	}

	private T FindCachedComponent<T>(string path, float retryInterval = CachedObjectRetryInterval) where T : Component
	{
		GameObject gameObject = FindCachedObject(path, retryInterval);
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponent<T>();
	}

	private void ResetInteractionButtonComponentCache()
	{
		cachedInteractionButtonSource = null;
		cachedInteractionButtonImage = null;
		cachedInteractionButtonButton = null;
	}

	private bool TryGetInteractionButtonState(out Button button, out string spriteName)
	{
		button = null;
		spriteName = null;
		GameObject interactionButton = GetInteractionButton();
		if (interactionButton == null || !interactionButton.activeInHierarchy)
		{
			ResetInteractionButtonComponentCache();
			return false;
		}
		if (cachedInteractionButtonSource != interactionButton)
		{
			cachedInteractionButtonSource = interactionButton;
			cachedInteractionButtonImage = interactionButton.GetComponent<Image>();
			cachedInteractionButtonButton = interactionButton.GetComponent<Button>();
		}
		else
		{
			if (cachedInteractionButtonImage == null)
			{
				cachedInteractionButtonImage = interactionButton.GetComponent<Image>();
			}
			if (cachedInteractionButtonButton == null)
			{
				cachedInteractionButtonButton = interactionButton.GetComponent<Button>();
			}
		}
		if (cachedInteractionButtonImage == null || cachedInteractionButtonImage.sprite == null)
		{
			return false;
		}
		button = cachedInteractionButtonButton;
		spriteName = cachedInteractionButtonImage.sprite.name;
		return true;
	}

	private bool TryGetInteractionButtonButton(string spritePattern, out Button button)
	{
		button = null;
		if (!TryGetInteractionButtonState(out var button2, out var spriteName) || spriteName.IndexOf(spritePattern, StringComparison.OrdinalIgnoreCase) < 0)
		{
			return false;
		}
		button = button2;
		return button != null;
	}

	private static bool TryReadXdTextValue(GameObject source, ref Component cachedComponent, ref Il2CppSystem.Reflection.PropertyInfo cachedTextProperty, out string value)
	{
		value = "";
		if (source == null)
		{
			return false;
		}
		if (cachedComponent == null || cachedTextProperty == null)
		{
			cachedComponent = null;
			cachedTextProperty = null;
			foreach (Component component in source.GetComponents<Component>())
			{
				if (component == null)
				{
					continue;
				}
				Il2CppSystem.Type il2CppType = component.GetIl2CppType();
				if (il2CppType.Name != "XDText")
				{
					continue;
				}
				Il2CppSystem.Reflection.PropertyInfo property = il2CppType.GetProperty("text");
				if (property == null)
				{
					return false;
				}
				cachedComponent = component;
				cachedTextProperty = property;
				break;
			}
		}
		if (cachedComponent == null || cachedTextProperty == null)
		{
			return false;
		}
		try
		{
			value = cachedTextProperty.GetValue(cachedComponent)?.ToString() ?? "";
			return true;
		}
		catch
		{
			cachedComponent = null;
			cachedTextProperty = null;
			return false;
		}
	}

	private static System.ReadOnlySpan<char> TrimWhitespace(System.ReadOnlySpan<char> value)
	{
		int num = 0;
		int num2 = value.Length - 1;
		while (num <= num2 && char.IsWhiteSpace(value[num]))
		{
			num++;
		}
		while (num2 >= num && char.IsWhiteSpace(value[num2]))
		{
			num2--;
		}
		return (num > num2) ? System.ReadOnlySpan<char>.Empty : value.Slice(num, num2 - num + 1);
	}

	private static bool TryParseEnergyText(string text, out int current, out int max)
	{
		current = -1;
		max = -1;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		System.ReadOnlySpan<char> readOnlySpan = text.AsSpan();
		int num = readOnlySpan.IndexOf('/');
		if (num <= 0 || num >= readOnlySpan.Length - 1)
		{
			return false;
		}
		System.ReadOnlySpan<char> s = TrimWhitespace(readOnlySpan.Slice(0, num));
		System.ReadOnlySpan<char> s2 = TrimWhitespace(readOnlySpan.Slice(num + 1));
		return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out current) && int.TryParse(s2, NumberStyles.Integer, CultureInfo.InvariantCulture, out max);
	}

	private void RefreshActiveImageCache(bool force = false)
	{
		float unscaledTime = Time.unscaledTime;
		if (!force && activeImageCacheValid && unscaledTime < nextActiveImageRefreshTime)
		{
			return;
		}
		cachedActiveImages = UnityEngine.Object.FindObjectsOfType<Image>();
		cachedActiveSpriteImages.Clear();
		for (int i = 0; i < cachedActiveImages.Length; i++)
		{
			Image image = cachedActiveImages[i];
			if (image != null && image.sprite != null && image.gameObject.activeInHierarchy && !cachedActiveSpriteImages.ContainsKey(image.sprite.name))
			{
				cachedActiveSpriteImages[image.sprite.name] = image;
			}
		}
		activeImageCacheValid = true;
		nextActiveImageRefreshTime = unscaledTime + ActiveImageCacheRefreshInterval;
	}

	private GameObject[] GetCachedSceneObjects(bool force = false)
	{
		float unscaledTime = Time.unscaledTime;
		if (!force && unscaledTime < nextSceneObjectRefreshTime)
		{
			return cachedSceneObjects;
		}
		cachedSceneObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();
		nextSceneObjectRefreshTime = unscaledTime + SceneObjectCacheRefreshInterval;
		return cachedSceneObjects;
	}

	private bool TryGetActiveSpriteImage(string spriteName, out Image image)
	{
		RefreshActiveImageCache();
		if (cachedActiveSpriteImages.TryGetValue(spriteName, out image) && image != null && image.sprite != null && image.gameObject.activeInHierarchy)
		{
			return true;
		}
		RefreshActiveImageCache(force: true);
		if (cachedActiveSpriteImages.TryGetValue(spriteName, out image) && image != null && image.sprite != null && image.gameObject.activeInHierarchy)
		{
			return true;
		}
		image = null;
		return false;
	}

	private bool TryClickActiveSpriteHierarchy(string spriteName)
	{
		if (!TryGetActiveSpriteImage(spriteName, out var image))
		{
			return false;
		}
		Transform transform = image.transform;
		for (int i = 0; i < 5; i++)
		{
			if (transform == null)
			{
				break;
			}
			if (SimulateClick(transform.gameObject))
			{
				return true;
			}
			transform = transform.parent;
		}
		return false;
	}

	private static bool IsFoodSpriteName(string value)
	{
		return value.IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0 || value.IndexOf("fruit", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private void RemoveDiscoveredFoodEntries()
	{
		for (int i = discoveredItems.Count - 1; i >= 0; i--)
		{
			string text = discoveredItems[i];
			if (IsFoodSpriteName(text))
			{
				discoveredItems.RemoveAt(i);
				slotCache.Remove(text);
			}
		}
	}

	private System.Collections.Generic.List<string> GetDiscoveredFoodEntries()
	{
		System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>();
		for (int i = 0; i < discoveredItems.Count; i++)
		{
			string item = discoveredItems[i];
			if (IsFoodSpriteName(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private GameObject GetTrackedMarkerTarget(GameObject marker)
	{
		if (markerToTarget.TryGetValue(marker, out var value))
		{
			return value;
		}
		foreach (System.Collections.Generic.KeyValuePair<GameObject, GameObject> markerToTarget2 in markerToTarget)
		{
			if (markerToTarget2.Key == marker || (markerToTarget2.Key != null && markerToTarget2.Key.name == marker.name))
			{
				return markerToTarget2.Value;
			}
		}
		return null;
	}

	private void RemoveTrackedMarker(GameObject marker)
	{
		if (marker == null)
		{
			return;
		}
		markerToTarget.Remove(marker);
		GameObject gameObject = null;
		foreach (System.Collections.Generic.KeyValuePair<GameObject, GameObject> markerToTarget2 in markerToTarget)
		{
			if (markerToTarget2.Key == marker || (markerToTarget2.Key != null && markerToTarget2.Key.name == marker.name))
			{
				gameObject = markerToTarget2.Key;
				break;
			}
		}
		if (gameObject != null)
		{
			markerToTarget.Remove(gameObject);
		}
		int key = 0;
		bool flag = false;
		foreach (System.Collections.Generic.KeyValuePair<int, GameObject> trackedObjectMarker in trackedObjectMarkers)
		{
			if (trackedObjectMarker.Value == marker)
			{
				key = trackedObjectMarker.Key;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			trackedObjectMarkers.Remove(key);
		}
	}

	private void RemoveNullMarkerTargets()
	{
		staleMarkerKeys.Clear();
		foreach (System.Collections.Generic.KeyValuePair<GameObject, GameObject> item in markerToTarget)
		{
			if (item.Key == null || item.Value == null)
			{
				staleMarkerKeys.Add(item.Key);
			}
		}
		for (int i = 0; i < staleMarkerKeys.Count; i++)
		{
			markerToTarget.Remove(staleMarkerKeys[i]);
		}
	}

	private void RemoveNullTrackedObjectMarkers()
	{
		staleTrackedMarkerIds.Clear();
		foreach (System.Collections.Generic.KeyValuePair<int, GameObject> trackedObjectMarker in trackedObjectMarkers)
		{
			if (trackedObjectMarker.Value == null)
			{
				staleTrackedMarkerIds.Add(trackedObjectMarker.Key);
			}
		}
		for (int i = 0; i < staleTrackedMarkerIds.Count; i++)
		{
			trackedObjectMarkers.Remove(staleTrackedMarkerIds[i]);
		}
	}

	private void RemoveTrackedMarkers(System.Func<GameObject, bool> targetPredicate)
	{
		markerCleanupMarkers.Clear();
		staleTrackedMarkerIds.Clear();
		foreach (System.Collections.Generic.KeyValuePair<int, GameObject> item in trackedObjectMarkers)
		{
			GameObject value = item.Value;
			if (!(value != null) || !value.name.StartsWith("TrackedMarker_"))
			{
				continue;
			}
			GameObject trackedMarkerTarget = GetTrackedMarkerTarget(value);
			if (trackedMarkerTarget != null && targetPredicate(trackedMarkerTarget))
			{
				markerCleanupMarkers.Add(value);
				staleTrackedMarkerIds.Add(item.Key);
			}
		}
		for (int i = 0; i < markerCleanupMarkers.Count; i++)
		{
			GameObject gameObject = markerCleanupMarkers[i];
			markerToTarget.Remove(gameObject);
			UnityEngine.Object.Destroy(gameObject);
		}
		for (int j = 0; j < staleTrackedMarkerIds.Count; j++)
		{
			trackedObjectMarkers.Remove(staleTrackedMarkerIds[j]);
		}
	}

	private bool RemoveExpiredCooldownEntries(System.Collections.Generic.Dictionary<int, float> cooldowns, System.Collections.Generic.Dictionary<int, float> hideUntil, System.Collections.Generic.Dictionary<int, float> justCollected, float currentTime)
	{
		expiredIntKeys.Clear();
		foreach (System.Collections.Generic.KeyValuePair<int, float> cooldown in cooldowns)
		{
			if (currentTime >= cooldown.Value)
			{
				expiredIntKeys.Add(cooldown.Key);
			}
		}
		for (int i = 0; i < expiredIntKeys.Count; i++)
		{
			int num = expiredIntKeys[i];
			cooldowns.Remove(num);
			hideUntil.Remove(num);
			justCollected.Remove(num);
		}
		return expiredIntKeys.Count > 0;
	}

	private bool RemoveExpiredCooldownEntries(System.Collections.Generic.Dictionary<Vector3, float> cooldowns, float currentTime)
	{
		expiredVectorKeys.Clear();
		foreach (System.Collections.Generic.KeyValuePair<Vector3, float> cooldown in cooldowns)
		{
			if (currentTime >= cooldown.Value)
			{
				expiredVectorKeys.Add(cooldown.Key);
			}
		}
		for (int i = 0; i < expiredVectorKeys.Count; i++)
		{
			cooldowns.Remove(expiredVectorKeys[i]);
		}
		return expiredVectorKeys.Count > 0;
	}

	private static int NormalizeTabIndex(int tabIndex)
	{
		if (tabIndex < 0)
		{
			return 0;
		}
		if (tabIndex >= 7)
		{
			return 7;
		}
		return tabIndex;
	}

	private void NormalizeSelectedTabState()
	{
		selectedTab = NormalizeTabIndex(selectedTab);
		if (selectedTab == 2)
		{
			selectedTab = 3;
		}
		if (previousSelectedTab >= 0)
		{
			previousSelectedTab = NormalizeTabIndex(previousSelectedTab);
			if (previousSelectedTab == 2)
			{
				previousSelectedTab = 3;
			}
		}
	}

	private void StartDurationTimer()
	{
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		if (!int.TryParse(autoFarmDurationHours, out result) || result < 0 || result > 23)
		{
			result = 0;
			autoFarmDurationHours = "0";
		}
		if (!int.TryParse(autoFarmDurationMinutes, out result2) || result2 < 0 || result2 > 59)
		{
			result2 = 0;
			autoFarmDurationMinutes = "0";
		}
		if (!int.TryParse(autoFarmDurationSeconds, out result3) || result3 < 0 || result3 > 59)
		{
			result3 = 0;
			autoFarmDurationSeconds = "0";
		}
		autoFarmDurationTotal = result * 3600 + result2 * 60 + result3;
		autoFarmDurationActive = false;
		autoFarmDurationRemaining = autoFarmDurationTotal;
	}

	private void RunAutoFarmLogic()
	{
		if (autoFarmDurationActive)
		{
			autoFarmDurationRemaining = autoFarmDurationTotal - (Time.unscaledTime - autoFarmDurationStartTime);
			if (autoFarmDurationRemaining <= 0f)
			{
				autoFarmActive = false;
				autoFarmEnabled = false;
				autoFarmDurationActive = false;
				autoFarmDurationRemaining = 0f;
				setButtonPressed = false;
				farmPausedBySystem = false;
				farmState = AutoFarmState.Idle;
				autoFarmStatus = "READY";
				gameSpeed = 1f;
				OverrideCameraPosition = false;
				cameraOverrideFramesRemaining = 0;
				bubbleSuspensionActive = false;
				bubbleSuspensionTimer = 0f;
				axeEquippedForFarm = false;
				netEquippedForFarm = false;
				trackedInsectTarget = null;
				if (isEating)
				{
					CloseInventory();
					isEating = false;
					eatStep = 0;
				}
				if (isAutoRepairRunning)
				{
					CloseInventory();
					isRepairing = false;
					isAutoRepairRunning = false;
					autoRepairWaiting = false;
					repairStep = 0;
				}
				return;
			}
		}
		autoFarmTimer += Time.unscaledDeltaTime;
		if (cameraStuckDisplayTimer > 0f)
		{
			cameraStuckDisplayTimer -= Time.unscaledDeltaTime;
		}
		if (bubbleSuspensionActive)
		{
			bubbleSuspensionTimer += Time.unscaledDeltaTime;
			bool num = IsBubbleLocation(bubbleSuspensionTargetPosition);
			bool flag = bubbleSuspensionTimer >= 10f;
			if (!num || flag)
			{
				TeleportToLocation(bubbleSuspensionReturnPosition);
				bubbleSuspensionActive = false;
				bubbleSuspensionTimer = 0f;
				farmState = AutoFarmState.ScanningForNodes;
				autoFarmTimer = 0f;
			}
		}
		if (showTruffleRadar)
		{
			bool flag2 = Time.unscaledTime < truffleInternalCooldown;
			if (truffleWasOnCooldown && !flag2)
			{
				autoFarmStatus = "Truffle respawned! Teleporting...";
				TeleportToLocation(BLACK_TRUFFLE_POSITION);
				lastNodePosition = BLACK_TRUFFLE_POSITION;
				farmState = AutoFarmState.Collecting;
				autoFarmTimer = 0f;
				autoCollectClickedSinceArrival = false;
				cameraRotationAttempts = 0;
				truffleWasOnCooldown = false;
				return;
			}
			truffleWasOnCooldown = flag2;
		}
		if (toolDurabilityDepleted && autoRepairOnDurabilityFarm && !isRepairing && !isAutoRepairRunning && !isEating)
		{
			autoFarmStatus = "Tool broken! Repairing...";
			StartAutoRepairFromDurability();
		}
		else
		{
			if (isAutoRepairRunning)
			{
				return;
			}
			if (autoEatEnabled && !isEating && currentEnergy >= 0 && currentEnergy <= eatEnergyThreshold && IsCurrentFarmUsingEnergy())
			{
				StartAutoEat();
				return;
			}
			if (isEating)
			{
				ExecuteEatStep();
				return;
			}
			switch (farmState)
			{
			case AutoFarmState.ScanningForNodes:
			{
				Vector3? vector2 = FindClosestAvailableNode();
				if (vector2.HasValue)
				{
					bool flag19 = IsInsectNode(vector2.Value);
					bool flag20 = !flag19 && IsTreeNode(vector2.Value);
					bool flag21 = !flag19 && !flag20 && IsStoneNode(vector2.Value);
					bool flag22 = !flag19 && !flag20 && !flag21 && IsOreNode(vector2.Value);
					if (flag20 || flag22 || flag21)
					{
						netEquippedForFarm = false;
					}
					if ((flag20 || flag22 || flag21) && !axeEquippedForFarm)
					{
						if (!IsAxeAlreadyEquipped())
						{
							pendingTreeNode = vector2.Value;
							autoFarmStatus = "Equipping axe...";
							equipNetPending = false;
							OpenToolboxIfClosed();
							equipAxePending = true;
							equipAxeTime = Time.time + 1f;
							axeEquipWaitTimer = 0f;
							farmState = AutoFarmState.EquippingAxe;
							break;
						}
						axeEquippedForFarm = true;
					}
					if (flag19)
					{
						axeEquippedForFarm = false;
					}
					if (flag19 && !netEquippedForFarm)
					{
						if (!IsNetAlreadyEquipped())
						{
							pendingInsectNode = vector2.Value;
							autoFarmStatus = "Equipping net...";
							equipAxePending = false;
							OpenToolboxIfClosed();
							equipNetPending = true;
							equipNetTime = Time.time + 1f;
							netEquipWaitTimer = 0f;
							farmState = AutoFarmState.EquippingNet;
							break;
						}
						netEquippedForFarm = true;
					}
					Camera mainCamera2 = GetMainCamera();
					float value3 = ((mainCamera2 != null) ? Vector3.Distance(mainCamera2.transform.position, vector2.Value) : 0f);
					string value4 = (flag19 ? "Insect" : (flag20 ? "Tree" : (flag21 ? "Stone" : (flag22 ? "Ore" : "Node"))));
					autoFarmStatus = $"Teleporting to {value4} ({value3:F0}m)...";
					bool num6 = IsBubbleLocation(vector2.Value);
					if (num6 && showBubbleRadar && !bubbleSuspensionActive)
					{
						GameObject player4 = GetPlayer();
						if (player4 != null)
						{
							bubbleSuspensionReturnPosition = player4.transform.position;
						}
					}
					TeleportToLocation(vector2.Value);
					if (num6 && showBubbleRadar && !bubbleSuspensionActive)
					{
						bubbleSuspensionActive = true;
						bubbleSuspensionTimer = 0f;
						bubbleSuspensionTargetPosition = vector2.Value;
					}
					lastNodePosition = vector2.Value;
					farmState = (flag20 ? AutoFarmState.TreeCollecting : (flag19 ? AutoFarmState.InsectCollecting : (flag22 ? AutoFarmState.OreCollecting : (flag21 ? AutoFarmState.StoneCollecting : AutoFarmState.Collecting))));
					autoFarmTimer = 0f;
					autoCollectClickedSinceArrival = false;
					treeClickCount = 0;
					treeClicksRequired = 1;
					if (flag19)
					{
						trackedInsectTarget = null;
					}
					cameraRotationAttempts = 0;
				}
				else if (showInsectRadar && !anyMushroomRadar && !showTruffleRadar && !showBlueberryRadar && !showRaspberryRadar && !showBubbleRadar && !showCustomRadar && !showAppleRadar && !showFishRadar)
				{
					autoFarmStatus = "Waiting for insects to spawn...";
					autoFarmTimer = 0f;
				}
				else if (showInsectRadar)
				{
					if (autoFarmTimer >= 0.5f)
					{
						farmState = AutoFarmState.MovingToLocation;
						autoFarmTimer = 0f;
					}
					else
					{
						autoFarmStatus = "Scanning for targets... (" + (2f - autoFarmTimer).ToString("F1") + "s)";
					}
				}
				else
				{
					farmState = AutoFarmState.MovingToLocation;
					autoFarmTimer = 0f;
				}
				break;
			}
			case AutoFarmState.Collecting:
				if (autoFarmTimer >= collectDelay + 2f)
				{
					recentlyVisitedNodes[lastNodePosition] = Time.unscaledTime + 15f;
					farmState = AutoFarmState.ScanningForNodes;
					autoFarmTimer = 0f;
				}
				else if (autoFarmTimer >= collectDelay)
				{
					recentlyVisitedNodes[lastNodePosition] = Time.unscaledTime + 15f;
					farmState = AutoFarmState.ScanningForNodes;
					autoFarmTimer = 0f;
				}
				else if (!autoCollectClickedSinceArrival && !OverrideCameraPosition)
				{
					if (autoFarmTimer >= 1f && cameraRotationAttempts == 0)
					{
						RotateCameraAroundPlayer(90f);
						cameraRotationAttempts = 1;
						autoFarmStatus = "Adjusting camera (90째)...";
						cameraStuckDisplayTimer = 2f;
					}
					else if (autoFarmTimer >= 1.75f && cameraRotationAttempts == 1)
					{
						RotateCameraAroundPlayer(90f);
						cameraRotationAttempts = 2;
						autoFarmStatus = "Adjusting camera (180째)...";
						cameraStuckDisplayTimer = 2f;
					}
					else if (autoFarmTimer >= 2.5f && cameraRotationAttempts == 2)
					{
						RotateCameraAroundPlayer(90f);
						cameraRotationAttempts = 3;
						autoFarmStatus = "Adjusting camera (270째)...";
						cameraStuckDisplayTimer = 2f;
					}
					else if (cameraRotationAttempts < 3)
					{
						autoFarmStatus = $"Collecting... ({collectDelay - autoFarmTimer:F1}s remaining)";
					}
				}
				else
				{
					autoFarmStatus = $"Collecting... ({collectDelay - autoFarmTimer:F1}s remaining)";
				}
				break;
			case AutoFarmState.EquippingAxe:
				axeEquipWaitTimer += Time.unscaledDeltaTime;
				if (axeEquipWaitTimer >= 2f)
				{
					axeEquippedForFarm = true;
					bool flag11 = IsOreNode(pendingTreeNode);
					bool flag12 = IsStoneNode(pendingTreeNode);
					string text = (flag12 ? "stone" : (flag11 ? "ore" : "tree"));
					autoFarmStatus = ((flag11 || flag12) ? ("Axe equipped! Teleporting to " + text + "...") : "Axe equipped! Teleporting to tree...");
					TeleportToLocation(pendingTreeNode);
					lastNodePosition = pendingTreeNode;
					farmState = (flag11 ? AutoFarmState.OreCollecting : (flag12 ? AutoFarmState.StoneCollecting : AutoFarmState.TreeCollecting));
					autoFarmTimer = 0f;
					autoCollectClickedSinceArrival = false;
					treeClickCount = 0;
					treeClicksRequired = 1;
					cameraRotationAttempts = 0;
				}
				else
				{
					autoFarmStatus = "Equipping axe... (" + (2f - axeEquipWaitTimer).ToString("F1") + "s)";
				}
				break;
			case AutoFarmState.EquippingNet:
				netEquipWaitTimer += Time.unscaledDeltaTime;
				if (netEquipWaitTimer >= 2f)
				{
					netEquippedForFarm = true;
					autoFarmStatus = "Net equipped! Teleporting to insect...";
					TeleportToLocation(pendingInsectNode);
					lastNodePosition = pendingInsectNode;
					farmState = AutoFarmState.InsectCollecting;
					autoFarmTimer = 0f;
					autoCollectClickedSinceArrival = false;
					cameraRotationAttempts = 0;
				}
				else
				{
					autoFarmStatus = "Equipping net... (" + (2f - netEquipWaitTimer).ToString("F1") + "s)";
				}
				break;
			case AutoFarmState.TreeCollecting:
				if (!autoCollectClickedSinceArrival && treeClickCount == 0)
				{
					bool flag15 = false;
					bool flag16 = false;
					float num6 = 3f * 3f;
					for (int i = 0; i < applePositions.Length; i++)
					{
						if ((applePositions[i] - lastNodePosition).sqrMagnitude < num6)
						{
							flag15 = true;
							break;
						}
					}
					if (!flag15)
					{
						for (int j = 0; j < mandarinPositions.Length; j++)
						{
							if ((mandarinPositions[j] - lastNodePosition).sqrMagnitude < num6)
							{
								flag16 = true;
								break;
							}
						}
					}
					bool flag17 = (flag15 && appleIncludeTimer) || (flag16 && mandarinIncludeTimer);
					treeClicksRequired = ((!flag17) ? 1 : 4);
				}
				if (((treeClickCount == 0) ? (autoFarmTimer >= 1f) : (Time.unscaledTime >= treeClickTimer)) && treeClickCount < treeClicksRequired)
				{
					GameObject gameObject3 = FindCachedObject(MAIN_JOY_PATH);
					if (gameObject3 != null && gameObject3.activeInHierarchy)
					{
						PointerEventData pointerEventData3 = new PointerEventData(EventSystem.current);
						pointerEventData3.button = PointerEventData.InputButton.Left;
						ExecuteEvents.Execute(gameObject3, pointerEventData3, ExecuteEvents.pointerDownHandler);
						ExecuteEvents.Execute(gameObject3, pointerEventData3, ExecuteEvents.pointerUpHandler);
						treeClickCount++;
						treeClickTimer = Time.unscaledTime + 0.5f;
						autoFarmStatus = $"Chopping tree... ({treeClickCount}/{treeClicksRequired})";
					}
					if (treeClickCount >= treeClicksRequired)
					{
						autoCollectClickedSinceArrival = true;
						bool flag18 = false;
						for (int k = 0; k < applePositions.Length; k++)
						{
							if ((applePositions[k] - lastNodePosition).sqrMagnitude < 9f)
							{
								float unscaledTime = Time.unscaledTime;
								appleJustCollected[k] = unscaledTime + 4f;
								appleCooldowns[k] = unscaledTime + appleCooldownDuration;
								appleHideUntil[k] = unscaledTime + 4f + 10f;
								flag18 = true;
								RunRadar();
								break;
							}
						}
						if (!flag18)
						{
							for (int l = 0; l < mandarinPositions.Length; l++)
							{
								if ((mandarinPositions[l] - lastNodePosition).sqrMagnitude < 9f)
								{
									float unscaledTime2 = Time.unscaledTime;
									customJustCollected[l] = unscaledTime2 + 4f;
									customCooldowns[l] = unscaledTime2 + customCooldownDuration;
									customHideUntil[l] = unscaledTime2 + 4f + 10f;
									RunRadar();
									break;
								}
							}
						}
					}
				}
				if (autoCollectClickedSinceArrival && autoFarmTimer >= 1f + (float)treeClicksRequired * 0.5f + collectDelay)
				{
					recentlyVisitedNodes[lastNodePosition] = Time.unscaledTime + 15f;
					farmState = AutoFarmState.ScanningForNodes;
					autoFarmTimer = 0f;
					autoCollectClickedSinceArrival = false;
					treeClickCount = 0;
					treeClicksRequired = 1;
				}
				break;
			case AutoFarmState.InsectCollecting:
			{
				GameObject player3 = GetPlayer();
				GetMainCamera();
				if ((trackedInsectTarget == null || !trackedInsectTarget.activeInHierarchy) && player3 != null)
				{
					GameObject gameObject4 = null;
					float num4 = float.MaxValue;
					foreach (System.Collections.Generic.KeyValuePair<GameObject, GameObject> item in markerToTarget)
					{
						if (!(item.Value == null) && item.Value.activeInHierarchy && item.Value.name.IndexOf("p_insect_insect", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							float sqrMagnitude = (player3.transform.position - item.Value.transform.position).sqrMagnitude;
							if (sqrMagnitude < num4)
							{
								num4 = sqrMagnitude;
								gameObject4 = item.Value;
							}
						}
					}
					if (gameObject4 != null)
					{
						trackedInsectTarget = gameObject4;
						lastNodePosition = gameObject4.transform.position;
						if (player3 != null)
						{
							Vector3 forward = gameObject4.transform.position - player3.transform.position;
							forward.y = 0f;
							if (forward.sqrMagnitude > 0.01f)
							{
								player3.transform.rotation = Quaternion.LookRotation(forward);
							}
						}
					}
				}
				if (!autoCollectClickedSinceArrival)
				{
					TrySendMove(Vector2.zero);
					if (trackedInsectTarget != null && trackedInsectTarget.activeInHierarchy && player3 != null)
					{
						Vector3 forward2 = trackedInsectTarget.transform.position - player3.transform.position;
						forward2.y = 0f;
						if (forward2.sqrMagnitude > 0.01f)
						{
							player3.transform.rotation = Quaternion.LookRotation(forward2);
						}
					}
					insectInRangeTimer += Time.unscaledDeltaTime;
					if (insectInRangeTimer >= 0.3f)
					{
						GameObject gameObject5 = FindCachedObject(MAIN_JOY_PATH);
						if (gameObject5 != null && gameObject5.activeInHierarchy)
						{
							PointerEventData pointerEventData4 = new PointerEventData(EventSystem.current);
							pointerEventData4.button = PointerEventData.InputButton.Left;
							ExecuteEvents.Execute(gameObject5, pointerEventData4, ExecuteEvents.pointerDownHandler);
							ExecuteEvents.Execute(gameObject5, pointerEventData4, ExecuteEvents.pointerUpHandler);
							insectClicksRemaining = 2;
							insectClickIntervalTimer = 0f;
							insectInRangeTimer = 0f;
							autoCollectClickedSinceArrival = true;
							autoFarmStatus = "Catching insect!";
						}
					}
					else
					{
						autoFarmStatus = $"Waiting to catch... ({0.3f - insectInRangeTimer:F2}s)";
					}
				}
				if (autoCollectClickedSinceArrival && insectClicksRemaining > 0)
				{
					insectClickIntervalTimer += Time.unscaledDeltaTime;
					if (insectClickIntervalTimer >= insectClickInterval)
					{
						insectClickIntervalTimer = 0f;
						GameObject gameObject6 = FindCachedObject(MAIN_JOY_PATH);
						if (gameObject6 != null && gameObject6.activeInHierarchy)
						{
							PointerEventData pointerEventData5 = new PointerEventData(EventSystem.current);
							pointerEventData5.button = PointerEventData.InputButton.Left;
							ExecuteEvents.Execute(gameObject6, pointerEventData5, ExecuteEvents.pointerDownHandler);
							ExecuteEvents.Execute(gameObject6, pointerEventData5, ExecuteEvents.pointerUpHandler);
							insectClicksRemaining--;
						}
					}
				}
				if (autoCollectClickedSinceArrival && autoFarmTimer >= collectDelay)
				{
					TrySendMove(Vector2.zero);
					trackedInsectTarget = null;
					farmState = AutoFarmState.ScanningForNodes;
					autoFarmTimer = 0f;
					autoCollectClickedSinceArrival = false;
					RunRadar();
					lastScanTime = Time.unscaledTime;
					insectInRangeTimer = 0f;
				}
				break;
			}
			case AutoFarmState.OreCollecting:
				if (!autoCollectClickedSinceArrival && treeClickCount == 0)
				{
					treeClicksRequired = 4;
				}
				if (((treeClickCount == 0) ? (autoFarmTimer >= 1f) : (Time.unscaledTime >= treeClickTimer)) && treeClickCount < treeClicksRequired)
				{
					GameObject gameObject2 = FindCachedObject(MAIN_JOY_PATH);
					if (gameObject2 != null && gameObject2.activeInHierarchy)
					{
						PointerEventData pointerEventData2 = new PointerEventData(EventSystem.current);
						pointerEventData2.button = PointerEventData.InputButton.Left;
						ExecuteEvents.Execute(gameObject2, pointerEventData2, ExecuteEvents.pointerDownHandler);
						ExecuteEvents.Execute(gameObject2, pointerEventData2, ExecuteEvents.pointerUpHandler);
						treeClickCount++;
						treeClickTimer = Time.unscaledTime + 0.5f;
						autoFarmStatus = $"Mining {(IsStoneNode(lastNodePosition) ? "stone" : "ore")}... ({treeClickCount}/{treeClicksRequired})";
					}
					if (treeClickCount >= treeClicksRequired)
					{
						autoCollectClickedSinceArrival = true;
						oreCooldowns[lastNodePosition] = Time.unscaledTime + 300f;
						RunRadar();
					}
				}
				if (autoCollectClickedSinceArrival && autoFarmTimer >= 1f + (float)treeClicksRequired * 0.5f + collectDelay)
				{
					recentlyVisitedNodes[lastNodePosition] = Time.unscaledTime + 15f;
					farmState = AutoFarmState.ScanningForNodes;
					autoFarmTimer = 0f;
					autoCollectClickedSinceArrival = false;
					treeClickCount = 0;
					treeClicksRequired = 1;
				}
				break;
			case AutoFarmState.StoneCollecting:
				if (!autoCollectClickedSinceArrival && treeClickCount == 0)
				{
					treeClicksRequired = 4;
				}
				if (((treeClickCount == 0) ? (autoFarmTimer >= 1f) : (Time.unscaledTime >= treeClickTimer)) && treeClickCount < treeClicksRequired)
				{
					GameObject gameObject = FindCachedObject(MAIN_JOY_PATH);
					if (gameObject != null && gameObject.activeInHierarchy)
					{
						PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
						pointerEventData.button = PointerEventData.InputButton.Left;
						ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerDownHandler);
						ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerUpHandler);
						treeClickCount++;
						treeClickTimer = Time.unscaledTime + 0.5f;
						autoFarmStatus = $"Mining stone... ({treeClickCount}/{treeClicksRequired})";
					}
					if (treeClickCount >= treeClicksRequired)
					{
						autoCollectClickedSinceArrival = true;
						stoneCooldowns[lastNodePosition] = Time.unscaledTime + 300f;
						RunRadar();
					}
				}
				if (autoCollectClickedSinceArrival && autoFarmTimer >= 1f + (float)treeClicksRequired * 0.5f + collectDelay)
				{
					recentlyVisitedNodes[lastNodePosition] = Time.unscaledTime + 15f;
					farmState = AutoFarmState.ScanningForNodes;
					autoFarmTimer = 0f;
					autoCollectClickedSinceArrival = false;
					treeClickCount = 0;
					treeClicksRequired = 1;
				}
				break;
			case AutoFarmState.MovingToLocation:
			{
				if (lastTeleportAttemptTime > 0f && Time.unscaledTime - lastTeleportAttemptTime > 8f && lastTeleportTarget.HasValue)
				{
					GameObject player2 = GetPlayer();
					if (player2 != null && (player2.transform.position - lastTeleportTarget.Value).sqrMagnitude > 25f)
					{
						farmState = AutoFarmState.ScanningForNodes;
						autoFarmTimer = 0f;
						lastTeleportAttemptTime = 0f;
						break;
					}
				}
				if (farmLocations.Count == 0)
				{
					autoFarmStatus = "No locations configured!";
					break;
				}
				bool flag13 = showBlueberryRadar || showRaspberryRadar;
				_ = currentLocationIndex;
				FarmLocation farmLocation = null;
				int num3 = 0;
				do
				{
					currentLocationIndex = (currentLocationIndex + 1) % farmLocations.Count;
					FarmLocation farmLocation2 = farmLocations[currentLocationIndex];
					bool flag14 = false;
					if (farmLocation2.Type == "any")
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "both" && (anyMushroomRadar || showTruffleRadar || flag13))
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "oyster" && showOysterRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "button" && showButtonRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "pennyBun" && showPennyBunRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "shiitake" && showShiitakeRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "truffle" && showTruffleRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "BBerry" && showBlueberryRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "Rberry" && showRaspberryRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "MTree" && showCustomRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "ATree" && showAppleRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "ore" && showOreRadar)
					{
						flag14 = true;
					}
					else if (farmLocation2.Type == "stone" && showStoneRadar)
					{
						flag14 = true;
					}
					if (flag14)
					{
						if (!(farmLocation2.Name == "Black Truffle Spawn") || !(Time.unscaledTime < truffleInternalCooldown))
						{
							farmLocation = farmLocation2;
							break;
						}
						flag14 = false;
					}
					num3++;
				}
				while (num3 < farmLocations.Count);
				if (farmLocation == null)
				{
					autoFarmStatus = "No matching locations for enabled toggles!";
					break;
				}
				autoFarmStatus = "Moving to " + farmLocation.Name + "...";
				TeleportToLocation(farmLocation.Position);
				lastTeleportAttemptTime = Time.unscaledTime;
				lastTeleportTarget = farmLocation.Position;
				if (farmLocation.Name == "Black Truffle Spawn")
				{
					truffleInternalCooldown = Time.unscaledTime + 910f;
				}
				farmState = AutoFarmState.LoadingArea;
				autoFarmTimer = 0f;
				break;
			}
			case AutoFarmState.LoadingArea:
				if (lastTeleportAttemptTime > 0f && Time.unscaledTime - lastTeleportAttemptTime > areaLoadDelay + 8f)
				{
					farmState = AutoFarmState.ScanningForNodes;
					autoFarmTimer = 0f;
					lastTeleportAttemptTime = 0f;
				}
				else if (autoFarmTimer >= areaLoadDelay)
				{
					farmState = AutoFarmState.WaitingForNodes;
					autoFarmTimer = 0f;
				}
				else
				{
					autoFarmStatus = $"Loading area... ({areaLoadDelay - autoFarmTimer:F1}s remaining)";
				}
				break;
			case AutoFarmState.WaitingForNodes:
			{
				Vector3? vector = FindClosestAvailableNode();
				if (vector.HasValue)
				{
					Camera mainCamera = GetMainCamera();
					float value = ((mainCamera != null) ? Vector3.Distance(mainCamera.transform.position, vector.Value) : 0f);
					bool num2 = IsInsectNode(vector.Value);
					bool flag3 = !num2 && IsTreeNode(vector.Value);
					bool flag4 = !num2 && !flag3 && IsOreNode(vector.Value);
					bool flag5 = !num2 && !flag3 && !flag4 && IsStoneNode(vector.Value);
					string value2 = (num2 ? "Insect" : (flag3 ? "Tree" : (flag5 ? "Stone" : (flag4 ? "Ore" : "Node"))));
					autoFarmStatus = $"{value2} found! Teleporting ({value:F0}m)...";
					bool flag6 = IsBubbleLocation(vector.Value);
					if (flag6 && showBubbleRadar && !bubbleSuspensionActive)
					{
						GameObject player = GetPlayer();
						if (player != null)
						{
							bubbleSuspensionReturnPosition = player.transform.position;
						}
					}
					bool flag7 = IsInsectNode(vector.Value);
					bool flag8 = !flag7 && IsTreeNode(vector.Value);
					bool flag9 = !flag7 && !flag8 && IsOreNode(vector.Value);
					bool flag10 = !flag7 && !flag8 && !flag9 && IsStoneNode(vector.Value);
					if (flag8 || flag9 || flag10)
					{
						netEquippedForFarm = false;
					}
					if ((flag8 || flag9 || flag10) && !axeEquippedForFarm)
					{
						if (!IsAxeAlreadyEquipped())
						{
							pendingTreeNode = vector.Value;
							autoFarmStatus = "Equipping axe...";
							equipNetPending = false;
							OpenToolboxIfClosed();
							equipAxePending = true;
							equipAxeTime = Time.time + 1f;
							axeEquipWaitTimer = 0f;
							farmState = AutoFarmState.EquippingAxe;
							break;
						}
						axeEquippedForFarm = true;
					}
					if (flag7)
					{
						axeEquippedForFarm = false;
					}
					if (flag7 && !netEquippedForFarm)
					{
						if (!IsNetAlreadyEquipped())
						{
							pendingInsectNode = vector.Value;
							autoFarmStatus = "Equipping net...";
							equipAxePending = false;
							OpenToolboxIfClosed();
							equipNetPending = true;
							equipNetTime = Time.time + 1f;
							netEquipWaitTimer = 0f;
							farmState = AutoFarmState.EquippingNet;
							break;
						}
						netEquippedForFarm = true;
					}
					TeleportToLocation(vector.Value);
					if (flag6 && showBubbleRadar && !bubbleSuspensionActive)
					{
						bubbleSuspensionActive = true;
						bubbleSuspensionTimer = 0f;
						bubbleSuspensionTargetPosition = vector.Value;
					}
					lastNodePosition = vector.Value;
					farmState = (flag8 ? AutoFarmState.TreeCollecting : (flag7 ? AutoFarmState.InsectCollecting : (flag9 ? AutoFarmState.OreCollecting : (flag10 ? AutoFarmState.StoneCollecting : AutoFarmState.Collecting))));
					autoFarmTimer = 0f;
					autoCollectClickedSinceArrival = false;
					if (flag7)
					{
						trackedInsectTarget = null;
					}
					cameraRotationAttempts = 0;
				}
				else if (autoFarmTimer >= 5f)
				{
					if (showInsectRadar && !anyMushroomRadar && !showTruffleRadar && !showBlueberryRadar && !showRaspberryRadar && !showBubbleRadar && !showCustomRadar && !showAppleRadar && !showFishRadar)
					{
						autoFarmStatus = "Waiting for insects to spawn...";
						autoFarmTimer = 0f;
					}
					else
					{
						autoFarmStatus = "No nodes found, cycling...";
						farmState = AutoFarmState.MovingToLocation;
						autoFarmTimer = 0f;
					}
				}
				else
				{
					autoFarmStatus = $"Scanning for nodes... ({5f - autoFarmTimer:F1}s)";
				}
				break;
			}
			case AutoFarmState.TeleportingToNode:
				break;
			}
		}
	}

	private Vector3? FindClosestAvailableNode()
	{
		if (!isRadarActive || radarContainer == null)
		{
			return null;
		}
		GameObject player = GetPlayer();
		if (player == null)
		{
			return null;
		}
		Vector3 position = player.transform.position;
		Vector3? result = null;
		float num = float.MaxValue;
		float num2 = 2f * 2f;
		float unscaledTime = Time.unscaledTime;
		expiredVectorKeys.Clear();
		foreach (System.Collections.Generic.KeyValuePair<Vector3, float> recentlyVisitedNode in recentlyVisitedNodes)
		{
			if (unscaledTime >= recentlyVisitedNode.Value)
			{
				expiredVectorKeys.Add(recentlyVisitedNode.Key);
			}
		}
		for (int i = 0; i < expiredVectorKeys.Count; i++)
		{
			recentlyVisitedNodes.Remove(expiredVectorKeys[i]);
		}
		if (showOreRadar)
		{
			Vector3[] array = orePositions;
			foreach (Vector3 vector in array)
			{
				if (oreCooldowns.ContainsKey(vector) && unscaledTime < oreCooldowns[vector])
				{
					continue;
				}
				bool flag = false;
				foreach (Vector3 key in recentlyVisitedNodes.Keys)
				{
					if ((vector - key).sqrMagnitude < num2)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					float sqrMagnitude = (position - vector).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						result = vector;
					}
				}
			}
		}
		if (showStoneRadar)
		{
			Vector3[] array = stonePositions;
			foreach (Vector3 vector2 in array)
			{
				if (stoneCooldowns.ContainsKey(vector2) && unscaledTime < stoneCooldowns[vector2])
				{
					continue;
				}
				bool flag2 = false;
				foreach (Vector3 key2 in recentlyVisitedNodes.Keys)
				{
					if ((vector2 - key2).sqrMagnitude < num2)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					float sqrMagnitude2 = (position - vector2).sqrMagnitude;
					if (sqrMagnitude2 < num)
					{
						num = sqrMagnitude2;
						result = vector2;
					}
				}
			}
		}
		for (int j = 0; j < radarContainer.transform.childCount; j++)
		{
			Transform child = radarContainer.transform.GetChild(j);
			if (child == null)
			{
				continue;
			}
			GameObject gameObject = child.gameObject;
			TextMesh componentInChildren = gameObject.GetComponentInChildren<TextMesh>();
			if (componentInChildren == null)
			{
				continue;
			}
			string text = componentInChildren.text;
			if (text.Contains("[CD]") || text.Contains("Ore") || text.Contains("Stone") || pendingDestroyMarkerObjects.Contains(gameObject))
			{
				continue;
			}
			bool flag3 = false;
			foreach (Vector3 key3 in recentlyVisitedNodes.Keys)
			{
				if ((child.position - key3).sqrMagnitude < num2)
				{
					flag3 = true;
					break;
				}
			}
			if (flag3)
			{
				continue;
			}
			bool flag4 = false;
			if ((showOysterRadar && text.Contains("Oyster")) || (showButtonRadar && text.Contains("Button")) || (showPennyBunRadar && text.Contains("Penny Bun")) || (showShiitakeRadar && text.Contains("Shiitake")) || (showTruffleRadar && text.Contains("Truffle")))
			{
				flag4 = true;
			}
			else if (text.Contains("Blueberry") && showBlueberryRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Raspberry") && showRaspberryRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Bubble") && showBubbleRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Insect") && showInsectRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Apple") && showAppleRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Mandarin") && showCustomRadar)
			{
				flag4 = true;
			}
			if (flag4)
			{
				float sqrMagnitude3 = (position - child.position).sqrMagnitude;
				if (sqrMagnitude3 < num)
				{
					num = sqrMagnitude3;
					result = child.position;
				}
			}
		}
		return result;
	}

	private void StartAutoActionAfterPopup()
	{
		skipTrufflePopup = true;
		if (truffleCooldownPopupAction == "AutoFarm")
		{
			ToggleAutoFarm();
		}
		else if (truffleCooldownPopupAction == "AutoFarmCook")
		{
			StartAutoFarmCook();
		}
		skipTrufflePopup = false;
		truffleCooldownPopupAction = "";
	}

	private void ToggleRadar()
	{
		isRadarActive = !isRadarActive;
		if (!isRadarActive)
		{
			Cleanup();
			return;
		}
		lastScanTime = Time.unscaledTime;
		RunRadar();
	}

	private void CheckRadarAutoToggle()
	{
		bool flag = anyMushroomRadar || showTruffleRadar || showBlueberryRadar || showRaspberryRadar || showBubbleRadar || showInsectRadar || showCustomRadar || showFishRadar || showAppleRadar || showOreRadar || showStoneRadar || showOysterRadar || showButtonRadar || showPennyBunRadar || showShiitakeRadar;
		if (flag && !isRadarActive)
		{
			isRadarActive = true;
			lastScanTime = Time.unscaledTime;
			RunRadar();
		}
		else if (!flag && isRadarActive)
		{
			isRadarActive = false;
			Cleanup();
		}
		if (!autoFarmActive)
		{
			if (flag)
			{
				autoFarmStatus = "READY";
			}
			else
			{
				autoFarmStatus = "NO_TOGGLES";
			}
		}
	}

	private void ToggleAutoFarm()
	{
		bool flag = anyMushroomRadar || showTruffleRadar || showBlueberryRadar || showRaspberryRadar || showBubbleRadar || showInsectRadar || showCustomRadar || showAppleRadar || showOreRadar || showStoneRadar;
		if (!autoFarmActive && showFishRadar)
		{
			autoFarmStatus = "FISH_ENABLED_ERROR";
			noTogglesFlashEndTime = Time.unscaledTime + 2f;
			return;
		}
		if (!autoFarmActive && !farmSettingsConfirmed)
		{
			autoFarmStatus = "CONFIRM_SETTINGS_ERROR";
			noTogglesFlashEndTime = Time.unscaledTime + 2f;
			return;
		}
		if (!autoFarmActive && !flag)
		{
			autoFarmStatus = "NO_TOGGLES_ERROR";
			noTogglesFlashEndTime = Time.unscaledTime + 2f;
			return;
		}
		autoFarmActive = !autoFarmActive;
		if (autoFarmActive)
		{
			if ((showBlueberryRadar || showRaspberryRadar || showOysterRadar || showButtonRadar || showPennyBunRadar || showShiitakeRadar || showTruffleRadar) && !autoFarmEnabled)
			{
				autoFarmEnabled = true;
			}
			gameSpeed = 5f;
			CheckRadarAutoToggle();
			farmState = AutoFarmState.ScanningForNodes;
			autoFarmStatus = "Starting Auto Farm...";
			autoFarmTimer = 0f;
			lastTeleportAttemptTime = 0f;
			currentLocationIndex = 0;
			recentlyVisitedNodes.Clear();
			cameraRotationAttempts = 0;
			treeClickCount = 0;
			treeClicksRequired = 1;
			autoCollectClickedSinceArrival = false;
			truffleWasOnCooldown = Time.unscaledTime < truffleInternalCooldown;
			if (autoFarmDurationTotal > 0f && !autoFarmDurationActive)
			{
				autoFarmDurationActive = true;
				if (autoFarmDurationRemaining > 0f && autoFarmDurationRemaining < autoFarmDurationTotal)
				{
					autoFarmDurationStartTime = Time.unscaledTime - (autoFarmDurationTotal - autoFarmDurationRemaining);
					return;
				}
				autoFarmDurationRemaining = autoFarmDurationTotal;
				autoFarmDurationStartTime = Time.unscaledTime;
			}
			return;
		}
		farmState = AutoFarmState.Idle;
		autoFarmStatus = "READY";
		autoFarmTimer = 0f;
		autoFarmEnabled = false;
		gameSpeed = 1f;
		OverrideCameraPosition = false;
		cameraOverrideFramesRemaining = 0;
		OverridePlayerPosition = false;
		teleportFramesRemaining = 0;
		bubbleSuspensionActive = false;
		bubbleSuspensionTimer = 0f;
		if (!farmPausedBySystem)
		{
			if (autoFarmDurationActive && autoFarmDurationStartTime > 0f)
			{
				autoFarmDurationRemaining = autoFarmDurationTotal - (Time.unscaledTime - autoFarmDurationStartTime);
				if (autoFarmDurationRemaining < 0f)
				{
					autoFarmDurationRemaining = 0f;
				}
			}
			autoFarmDurationActive = false;
		}
		if (isEating)
		{
			CloseInventory();
			isEating = false;
			eatStep = 0;
		}
		if (isAutoRepairRunning)
		{
			CloseInventory();
			isRepairing = false;
			isAutoRepairRunning = false;
			autoRepairWaiting = false;
			repairStep = 0;
		}
	}

	private void RunRadar()
	{
		if (radarContainer == null)
		{
			radarContainer = new GameObject("Universal_Mushroom_Radar");
			UnityEngine.Object.DontDestroyOnLoad(radarContainer);
		}
		else
		{
			pendingDestroyMarkerObjects.Clear();
			RemoveNullMarkerTargets();
			markerCleanupMarkers.Clear();
			for (int num = radarContainer.transform.childCount - 1; num >= 0; num--)
			{
				Transform child = radarContainer.transform.GetChild(num);
				if (!(child == null))
				{
					GameObject gameObject = child.gameObject;
					if (!gameObject.name.StartsWith("TrackedMarker_"))
					{
						markerCleanupMarkers.Add(gameObject);
					}
				}
			}
			for (int i = 0; i < markerCleanupMarkers.Count; i++)
			{
				GameObject item4 = markerCleanupMarkers[i];
				pendingDestroyMarkerObjects.Add(item4);
				UnityEngine.Object.Destroy(item4);
			}
		}
		Il2CppSystem.Reflection.BindingFlags bindingFlags = Il2CppSystem.Reflection.BindingFlags.DeclaredOnly | Il2CppSystem.Reflection.BindingFlags.Instance | Il2CppSystem.Reflection.BindingFlags.Static | Il2CppSystem.Reflection.BindingFlags.Public | Il2CppSystem.Reflection.BindingFlags.NonPublic;
		Il2CppSystem.Object obj = Il2CppSystem.Type.GetType("ScriptsRefactory.BaseService.RenderSystem.Brg.BrgManager, Client")?.GetField("_manager", bindingFlags)?.GetValue(null);
		Material xRayMaterial = GetXRayMaterial();
		Material bgMaterial = GetBgMaterial();
		Camera mainCamera = GetMainCamera();
		if (mainCamera == null)
		{
			return;
		}
		GameObject player = GetPlayer();
		Vector3 a = ((player != null) ? player.transform.position : mainCamera.transform.position);
		float radarRangeSqr = 80f * 80f;
		if (showBlueberryRadar)
		{
			float unscaledTime = Time.unscaledTime;
			int num2 = 0;
			while (num2 < blueberryPositions.Length)
			{
				Vector3 vector = blueberryPositions[num2];
				if ((a - vector).sqrMagnitude <= radarRangeSqr)
				{
					if (blueberryHideUntil.ContainsKey(num2) && unscaledTime < blueberryHideUntil[num2])
					{
						float num3 = blueberryHideUntil[num2] - 10f - 4f + 4f;
						if (unscaledTime >= num3)
						{
							num2++;
							continue;
						}
					}
					bool flag = blueberryCooldowns.ContainsKey(num2) && unscaledTime < blueberryCooldowns[num2];
					if (flag && (!blueberryHideUntil.ContainsKey(num2) || unscaledTime >= blueberryHideUntil[num2]))
					{
						CreateMarker(vector, "blueberry_cooldown", xRayMaterial, bgMaterial);
					}
					else if (!flag)
					{
						CreateMarker(vector, "blueberry", xRayMaterial, bgMaterial);
					}
				}
				num2++;
			}
		}
		if (showRaspberryRadar)
		{
			float unscaledTime2 = Time.unscaledTime;
			int num4 = 0;
			while (num4 < raspberryPositions.Length)
			{
				Vector3 vector2 = raspberryPositions[num4];
				if ((a - vector2).sqrMagnitude <= radarRangeSqr)
				{
					if (raspberryHideUntil.ContainsKey(num4) && unscaledTime2 < raspberryHideUntil[num4])
					{
						float num5 = raspberryHideUntil[num4] - 10f - 4f + 4f;
						if (unscaledTime2 >= num5)
						{
							num4++;
							continue;
						}
					}
					bool flag2 = raspberryCooldowns.ContainsKey(num4) && unscaledTime2 < raspberryCooldowns[num4];
					if (flag2 && (!raspberryHideUntil.ContainsKey(num4) || unscaledTime2 >= raspberryHideUntil[num4]))
					{
						CreateMarker(vector2, "raspberry_cooldown", xRayMaterial, bgMaterial);
					}
					else if (!flag2)
					{
						CreateMarker(vector2, "raspberry", xRayMaterial, bgMaterial);
					}
				}
				num4++;
			}
		}
		if (showCustomRadar)
		{
			float unscaledTime3 = Time.unscaledTime;
			int num6 = 0;
			while (num6 < mandarinPositions.Length)
			{
				Vector3 vector3 = mandarinPositions[num6];
				if ((a - vector3).sqrMagnitude <= radarRangeSqr)
				{
					if (customHideUntil.ContainsKey(num6) && unscaledTime3 < customHideUntil[num6])
					{
						float num7 = customHideUntil[num6] - 10f - 4f + 4f;
						if (unscaledTime3 >= num7)
						{
							num6++;
							continue;
						}
					}
					bool flag3 = customCooldowns.ContainsKey(num6) && unscaledTime3 < customCooldowns[num6];
					if (flag3 && (!customHideUntil.ContainsKey(num6) || unscaledTime3 >= customHideUntil[num6]))
					{
						CreateMarker(vector3, "mandarin_cooldown", xRayMaterial, bgMaterial);
					}
					else if (!flag3)
					{
						CreateMarker(vector3, "mandarin", xRayMaterial, bgMaterial);
					}
				}
				num6++;
			}
		}
		if (showAppleRadar)
		{
			float unscaledTime4 = Time.unscaledTime;
			int num8 = 0;
			while (num8 < applePositions.Length)
			{
				Vector3 vector4 = applePositions[num8];
				if ((a - vector4).sqrMagnitude <= radarRangeSqr)
				{
					if (appleHideUntil.ContainsKey(num8) && unscaledTime4 < appleHideUntil[num8])
					{
						float num9 = appleHideUntil[num8] - 10f - 4f + 4f;
						if (unscaledTime4 >= num9)
						{
							num8++;
							continue;
						}
					}
					bool flag4 = appleCooldowns.ContainsKey(num8) && unscaledTime4 < appleCooldowns[num8];
					if (flag4 && (!appleHideUntil.ContainsKey(num8) || unscaledTime4 >= appleHideUntil[num8]))
					{
						CreateMarker(vector4, "apple_cooldown", xRayMaterial, bgMaterial);
					}
					else if (!flag4)
					{
						CreateMarker(vector4, "apple", xRayMaterial, bgMaterial);
					}
				}
				num8++;
			}
		}
		if (showOreRadar)
		{
			float unscaledTime5 = Time.unscaledTime;
			for (int i = 0; i < orePositions.Length; i++)
			{
				Vector3 vector5 = orePositions[i];
				if ((a - vector5).sqrMagnitude <= radarRangeSqr)
				{
					if (oreCooldowns.ContainsKey(vector5) && unscaledTime5 < oreCooldowns[vector5])
					{
						CreateMarker(vector5, "ore_cooldown", xRayMaterial, bgMaterial);
					}
					else
					{
						CreateMarker(vector5, "ore", xRayMaterial, bgMaterial);
					}
				}
			}
		}
		if (showStoneRadar)
		{
			float unscaledTime6 = Time.unscaledTime;
			for (int j = 0; j < stonePositions.Length; j++)
			{
				Vector3 vector6 = stonePositions[j];
				if ((a - vector6).sqrMagnitude <= radarRangeSqr)
				{
					if (stoneCooldowns.ContainsKey(vector6) && unscaledTime6 < stoneCooldowns[vector6])
					{
						CreateMarker(vector6, "stone_cooldown", xRayMaterial, bgMaterial);
					}
					else
					{
						CreateMarker(vector6, "stone", xRayMaterial, bgMaterial);
					}
				}
			}
		}
		bool flag5 = showBubbleRadar;
		bool flag6 = showInsectRadar;
		bool flag7 = showFishRadar;
		if (flag5 || flag6 || flag7)
		{
			GameObject[] array = GetCachedSceneObjects();
			RemoveNullTrackedObjectMarkers();
			if (flag5)
			{
				GameObject[] array2 = array;
				foreach (GameObject gameObject2 in array2)
				{
					if (gameObject2 == null || gameObject2.name == null)
					{
						continue;
					}
					string text = gameObject2.name;
					if (text.IndexOf("p_bubble_bubble_", StringComparison.OrdinalIgnoreCase) >= 0 && text.IndexOf("(clone)", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						int instanceID = gameObject2.GetInstanceID();
						if (!trackedObjectMarkers.ContainsKey(instanceID))
						{
							GameObject value = CreateMarker(gameObject2.transform.position, "bubble", xRayMaterial, bgMaterial, gameObject2);
							trackedObjectMarkers[instanceID] = value;
						}
					}
				}
			}
			if (flag6)
			{
				GameObject[] array2 = array;
				foreach (GameObject gameObject3 in array2)
				{
					if (gameObject3 == null || gameObject3.name == null)
					{
						continue;
					}
					string text2 = gameObject3.name;
					if (text2.IndexOf("p_insect_insect", StringComparison.OrdinalIgnoreCase) >= 0 && text2.IndexOf("(clone)", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						int instanceID2 = gameObject3.GetInstanceID();
						if (!trackedObjectMarkers.ContainsKey(instanceID2))
						{
							GameObject value2 = CreateMarker(gameObject3.transform.position, "insect", xRayMaterial, bgMaterial, gameObject3);
							trackedObjectMarkers[instanceID2] = value2;
						}
					}
				}
			}
			if (flag7)
			{
				GameObject[] array2 = array;
				foreach (GameObject gameObject4 in array2)
				{
					if (gameObject4 == null || gameObject4.name == null)
					{
						continue;
					}
					string text3 = gameObject4.name;
					if (text3.IndexOf("p_fish", StringComparison.OrdinalIgnoreCase) >= 0 && text3.IndexOf("(clone)", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						int instanceID3 = gameObject4.GetInstanceID();
						if (!trackedObjectMarkers.ContainsKey(instanceID3))
						{
							GameObject value3 = CreateMarker(gameObject4.transform.position, "fish", xRayMaterial, bgMaterial, gameObject4);
							trackedObjectMarkers[instanceID3] = value3;
						}
					}
				}
			}
		}
		if (obj == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		Il2CppReferenceArray<Il2CppSystem.Reflection.FieldInfo> fields = obj.GetIl2CppType().GetFields(bindingFlags);
		for (int l = 0; l < fields.Count; l++)
		{
			Il2CppSystem.Object value4 = fields[l].GetValue(obj);
			Il2CppSystem.Object obj2;
			if (value4 == null)
			{
				obj2 = null;
			}
			else
			{
				Il2CppSystem.Reflection.FieldInfo field = value4.GetIl2CppType().GetField("_brgData", bindingFlags);
				obj2 = ((field != null) ? field.GetValue(value4) : null);
			}
			Il2CppSystem.Object obj3 = obj2;
			Il2CppSystem.Object obj4;
			if (obj3 == null)
			{
				obj4 = null;
			}
			else
			{
				Il2CppSystem.Reflection.FieldInfo field2 = obj3.GetIl2CppType().GetField("CycleEntities", bindingFlags);
				obj4 = ((field2 != null) ? field2.GetValue(obj3) : null);
			}
			Il2CppSystem.Object obj5 = obj4;
			if (obj5 == null)
			{
				continue;
			}
			Il2CppSystem.Type il2CppType = obj5.GetIl2CppType();
			int num10 = il2CppType.GetProperty("Count").GetValue(obj5).Unbox<int>();
			for (int m = 0; m < num10; m++)
			{
				Il2CppSystem.Object obj6 = il2CppType.GetMethod("get_Item").Invoke(obj5, new Il2CppReferenceArray<Il2CppSystem.Object>(new Il2CppSystem.Object[1] { m }));
				string meshName = GetMeshName(obj6, bindingFlags);
					if ((!anyMushroomRadar && !showTruffleRadar) || meshName.IndexOf("dynamicbush", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				Il2CppSystem.Reflection.FieldInfo field3 = obj6.GetIl2CppType().GetField("blocks", bindingFlags);
				Il2CppSystem.Object obj7 = ((field3 != null) ? field3.GetValue(obj6) : null);
				if (obj7 == null)
				{
					continue;
				}
				int num11 = obj7.GetIl2CppType().GetProperty("Count").GetValue(obj7)
					.Unbox<int>();
				for (int n = 0; n < num11; n++)
				{
					Il2CppSystem.Object block = obj7.GetIl2CppType().GetMethod("get_Item").Invoke(obj7, new Il2CppReferenceArray<Il2CppSystem.Object>(new Il2CppSystem.Object[1] { n }));
					Vector3 blockPos = GetBlockPos(block, bindingFlags);
					string item = $"{blockPos.x:F1}{blockPos.z:F1}";
					if (!hashSet.Contains(item))
					{
						hashSet.Add(item);
						CreateMarker(blockPos, meshName, xRayMaterial, bgMaterial);
					}
				}
			}
		}
	}

	private GameObject CreateMarker(Vector3 pos, string meshName, Material xRay, Material bg, GameObject targetObject = null)
	{
		if (meshName.Contains("step0"))
		{
			goto IL_005b;
		}
		switch (meshName)
		{
		case "blueberry_cooldown":
		case "raspberry_cooldown":
		case "apple_cooldown":
		case "mandarin_cooldown":
		case "ore_cooldown":
			goto IL_005b;
		}
		int num = ((meshName == "stone_cooldown") ? 1 : 0);
		goto IL_005c;
		IL_005b:
		num = 1;
		goto IL_005c;
		IL_005c:
		bool flag = (byte)num != 0;
		string text = meshName;
		string text2 = "Mushroom";
		Color color = Color.white;
		if (meshName == "blueberry" || meshName == "blueberry_cooldown")
		{
			text2 = "Blueberry";
			color = Color.blue;
		}
		else if (meshName == "raspberry" || meshName == "raspberry_cooldown")
		{
			text2 = "Raspberry";
			color = Color.red;
		}
		else
		{
			switch (meshName)
			{
			case "bubble":
				text2 = "Bubble";
				color = Color.magenta;
				break;
			case "insect":
				text2 = "Insect";
				color = new Color(1f, 0.6f, 0f);
				break;
			case "fish":
				text2 = "Fish";
				color = new Color(0f, 0.8f, 1f);
				break;
			default:
				if (text.IndexOf("pleurotus", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text2 = "Oyster";
					color = Color.cyan;
					break;
				}
				switch (meshName)
				{
				case "mandarin":
				case "mandarin_cooldown":
					text2 = "Mandarin";
					color = new Color(1f, 0.5f, 0f);
					break;
				case "apple":
				case "apple_cooldown":
					text2 = "Apple";
					color = new Color(1f, 0f, 0f);
					break;
				case "ore":
				case "ore_cooldown":
					text2 = "Ore";
					color = new Color(0.7f, 0.7f, 0.7f);
					break;
				case "stone":
				case "stone_cooldown":
					text2 = "Stone";
					color = new Color(0.6f, 0.5f, 0.4f);
					break;
				default:
					if (text.Contains("tricholoma"))
					{
						text2 = "Button";
						color = Color.green;
					}
					else if (text.Contains("boletus"))
					{
						text2 = "Penny Bun";
						color = new Color(0.7f, 0.4f, 1f);
					}
					else if (text.Contains("shiitake"))
					{
						text2 = "Shiitake";
						color = new Color(1f, 0.5f, 0f);
					}
					else if (text.Contains("truffle"))
					{
						text2 = "Truffle";
						color = Color.yellow;
					}
					break;
				}
				break;
			}
		}
		if (text2 == "Oyster" && !showOysterRadar)
		{
			return null;
		}
		if (text2 == "Button" && !showButtonRadar)
		{
			return null;
		}
		if (text2 == "Penny Bun" && !showPennyBunRadar)
		{
			return null;
		}
		if (text2 == "Shiitake" && !showShiitakeRadar)
		{
			return null;
		}
		if (text2 == "Truffle" && !showTruffleRadar)
		{
			return null;
		}
		if (flag)
		{
			color = Color.red;
		}
		GameObject gameObject = new GameObject("ItemMarker");
		gameObject.transform.position = pos;
		gameObject.transform.SetParent(radarContainer.transform);
		if (targetObject != null)
		{
			gameObject.name = "TrackedMarker_" + targetObject.GetInstanceID();
			markerToTarget[gameObject] = targetObject;
		}
		LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
		lineRenderer.material = xRay;
		lineRenderer.useWorldSpace = false;
		float startWidth = (lineRenderer.endWidth = 0.08f);
		lineRenderer.startWidth = startWidth;
		lineRenderer.positionCount = 5;
		color.a = 0.8f;
		Color startColor = (lineRenderer.endColor = color);
		lineRenderer.startColor = startColor;
		lineRenderer.SetPosition(0, new Vector3(-0.6f, 0.1f, -0.6f));
		lineRenderer.SetPosition(1, new Vector3(0.6f, 0.1f, -0.6f));
		lineRenderer.SetPosition(2, new Vector3(0.6f, 0.1f, 0.6f));
		lineRenderer.SetPosition(3, new Vector3(-0.6f, 0.1f, 0.6f));
		lineRenderer.SetPosition(4, new Vector3(-0.6f, 0.1f, -0.6f));
		GameObject gameObject2 = new GameObject("LabelAnchor");
		gameObject2.transform.SetParent(gameObject.transform);
		gameObject2.transform.localPosition = new Vector3(0f, 1.8f, 0f);
		GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		UnityEngine.Object.Destroy(gameObject3.GetComponent<MeshCollider>());
		gameObject3.transform.SetParent(gameObject2.transform);
		gameObject3.transform.localPosition = Vector3.zero;
		gameObject3.transform.localScale = new Vector3(2.8f, 0.9f, 1f);
		gameObject3.GetComponent<MeshRenderer>().material = bg;
		Color color3 = new Color(0f, 0f, 0f, 0.5f);
		gameObject3.GetComponent<MeshRenderer>().material.color = color3;
		GameObject gameObject4 = new GameObject("Text");
		TextMesh textMesh = gameObject4.AddComponent<TextMesh>();
		gameObject4.transform.SetParent(gameObject2.transform);
		gameObject4.transform.localPosition = new Vector3(0f, 0f, -0.05f);
		textMesh.text = (flag ? (text2 + " [CD]") : text2);
		textMesh.color = new Color(1f, 1f, 1f, 0.8f);
		textMesh.fontStyle = FontStyle.Bold;
		textMesh.fontSize = 50;
		textMesh.characterSize = 0.07f;
		textMesh.anchor = TextAnchor.MiddleCenter;
		return gameObject;
	}

	private void UpdateMarkers()
	{
		if (radarContainer == null)
		{
			return;
		}
		Camera mainCamera = GetMainCamera();
		if (mainCamera == null)
		{
			return;
		}
		Transform transform = mainCamera.transform;
		GameObject player = GetPlayer();
		Vector3 a = ((player != null) ? player.transform.position : transform.position);
		float num = 75f * 75f;
		for (int i = radarContainer.transform.childCount - 1; i >= 0; i--)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if (child == null)
			{
				continue;
			}
			GameObject gameObject = child.gameObject;
			if ((child.position - a).sqrMagnitude > num)
			{
				UnityEngine.Object.Destroy(gameObject);
				RemoveTrackedMarker(gameObject);
				continue;
			}
			if (gameObject.name.StartsWith("TrackedMarker_"))
			{
				GameObject gameObject2 = GetTrackedMarkerTarget(gameObject);
				if (gameObject2 != null && gameObject2.name.IndexOf("p_insect_insect", StringComparison.OrdinalIgnoreCase) >= 0 && !showInsectRadar)
				{
					UnityEngine.Object.Destroy(gameObject);
					RemoveTrackedMarker(gameObject);
					continue;
				}
				if (!(gameObject2 != null) || !gameObject2.activeInHierarchy)
				{
					UnityEngine.Object.Destroy(gameObject);
					RemoveTrackedMarker(gameObject);
					continue;
				}
				child.position = gameObject2.transform.position;
			}
			Transform transform2 = child.Find("LabelAnchor");
			if (!(transform2 != null))
			{
				continue;
			}
			transform2.LookAt(transform);
			transform2.Rotate(0f, 180f, 0f);
			TextMesh componentInChildren = transform2.GetComponentInChildren<TextMesh>();
			if (componentInChildren != null)
			{
				float value = Mathf.Sqrt((transform.position - child.position).sqrMagnitude);
				string text = componentInChildren.text;
				int num2 = text.IndexOf('\n');
				if (num2 >= 0)
				{
					componentInChildren.text = $"{text.Substring(0, num2)}\n{value:F0}m";
				}
				else
				{
					componentInChildren.text = $"{text}\n{value:F0}m";
				}
			}
		}
	}

	private string GetMeshName(Il2CppSystem.Object group, Il2CppSystem.Reflection.BindingFlags flags)
	{
		try
		{
			Il2CppSystem.Reflection.FieldInfo field = group.GetIl2CppType().GetField("meshInfo", flags);
			Il2CppSystem.Object obj = ((field != null) ? field.GetValue(group) : null);
			Il2CppSystem.Object obj2;
			if (obj == null)
			{
				obj2 = null;
			}
			else
			{
				Il2CppSystem.Reflection.FieldInfo field2 = obj.GetIl2CppType().GetField("lodMesh", flags);
				obj2 = ((field2 != null) ? field2.GetValue(obj) : null);
			}
			Il2CppSystem.Object obj3 = obj2;
			if (obj3 == null)
			{
				return "";
			}
			Il2CppSystem.Reflection.MethodInfo method = obj3.GetIl2CppType().GetMethod("GetValue", new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppType.Of<int>() }));
			if (method == null)
			{
				return "";
			}
			Mesh mesh = method.Invoke(obj3, new Il2CppReferenceArray<Il2CppSystem.Object>(new Il2CppSystem.Object[1] { 0 }))?.TryCast<Mesh>();
			return ((mesh != null) ? mesh.name : null) ?? "";
		}
		catch
		{
			return "";
		}
	}

	private Vector3 GetBlockPos(Il2CppSystem.Object block, Il2CppSystem.Reflection.BindingFlags flags)
	{
		Il2CppSystem.Reflection.FieldInfo field = block.GetIl2CppType().GetField("aabb", flags);
		Il2CppSystem.Object obj = ((field != null) ? field.GetValue(block) : null);
		Il2CppSystem.Object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			Il2CppSystem.Reflection.FieldInfo field2 = obj.GetIl2CppType().GetField("m_Center", flags);
			obj2 = ((field2 != null) ? field2.GetValue(obj) : null);
		}
		Il2CppSystem.Object obj3 = obj2;
		float x = obj3.GetIl2CppType().GetField("x").GetValue(obj3)
			.Unbox<float>();
		float y = obj3.GetIl2CppType().GetField("y").GetValue(obj3)
			.Unbox<float>();
		float z = obj3.GetIl2CppType().GetField("z").GetValue(obj3)
			.Unbox<float>();
		return new Vector3(x, y, z);
	}

	private void Cleanup()
	{
		if (radarContainer != null)
		{
			UnityEngine.Object.Destroy(radarContainer);
			radarContainer = null;
		}
		markerToTarget.Clear();
		trackedObjectMarkers.Clear();
	}

	private void HandleMultiJump()
	{
		GameObject player = GetPlayer();
		if (player == null)
		{
			return;
		}
		Vector3 position = player.transform.position;
		float deltaTime = Time.deltaTime;
		if (deltaTime <= 0f)
		{
			return;
		}
		if (!isJumping)
		{
			Vector3 vector = position - prevPlayerPositionJump;
			Vector3 vector2 = new Vector3(vector.x / deltaTime, 0f, vector.z / deltaTime);
			if (vector2.sqrMagnitude > 0.5f)
			{
				jumpGroundDirection = vector2.normalized;
				jumpGroundSpeed = vector2.magnitude;
			}
			else
			{
				jumpGroundDirection = Vector3.zero;
				jumpGroundSpeed = 0f;
			}
			if (jumpCount > 0 && Mathf.Abs(position.y - prevPlayerPositionJump.y) < 0.01f)
			{
				jumpCount = 0;
			}
			prevPlayerPositionJump = position;
			if (Input.GetKeyDown(KeyCode.Space))
			{
				jumpCount = 1;
			}
		}
		if (!isJumping && jumpCount > 0)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				isJumping = true;
				jumpVelocityY = 8f;
				jumpCount++;
				prevPlayerPositionJump = position;
				if (jumpGroundDirection.sqrMagnitude > 0.1f)
				{
					float num = 11f;
					jumpXZVelocity = jumpGroundDirection * num;
				}
				else
				{
					jumpXZVelocity = Vector3.zero;
				}
			}
		}
		else if (isJumping)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				jumpVelocityY = 8f;
				jumpCount++;
			}
			float axisRaw = Input.GetAxisRaw("Horizontal");
			float axisRaw2 = Input.GetAxisRaw("Vertical");
			bool num2 = Mathf.Abs(axisRaw) > 0.1f || Mathf.Abs(axisRaw2) > 0.1f;
			Camera mainCamera = GetMainCamera();
			if (num2 && mainCamera != null)
			{
				Vector3 forward = mainCamera.transform.forward;
				Vector3 right = mainCamera.transform.right;
				forward.y = 0f;
				right.y = 0f;
				forward.Normalize();
				right.Normalize();
				Vector3 normalized = (right * axisRaw + forward * axisRaw2).normalized;
				float num3 = 11f;
				jumpXZVelocity = normalized * num3;
			}
			else if (jumpXZVelocity.sqrMagnitude > 0.1f && mainCamera != null)
			{
				float magnitude = jumpXZVelocity.magnitude;
				Vector3 forward2 = mainCamera.transform.forward;
				forward2.y = 0f;
				forward2.Normalize();
				jumpXZVelocity = forward2 * magnitude;
			}
			jumpVelocityY += -25f * deltaTime;
			Vector3 overridePosition = position;
			overridePosition.x += jumpXZVelocity.x * deltaTime;
			overridePosition.y += jumpVelocityY * deltaTime;
			overridePosition.z += jumpXZVelocity.z * deltaTime;
			OverridePosition = overridePosition;
			OverridePlayerPosition = true;
			teleportFramesRemaining = 2;
			prevPlayerPositionJump = overridePosition;
			if (jumpVelocityY < -5f)
			{
				isJumping = false;
				jumpCount = 0;
				jumpVelocityY = 0f;
				jumpXZVelocity = Vector3.zero;
				OverridePlayerPosition = false;
			}
		}
	}

	private void VacuumBirds()
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < nextBirdVacuumTime)
		{
			return;
		}
		nextBirdVacuumTime = unscaledTime + BirdVacuumInterval;
		GameObject player = GetPlayer();
		if (player == null)
		{
			return;
		}
		Transform transform = player.transform;
		Vector3 position = transform.position + transform.forward * 3f;
		position.y = transform.position.y;
		GameObject[] array = GetCachedSceneObjects();
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject == null) && gameObject.name != null)
			{
				string name = gameObject.name;
				if (name.IndexOf("p_bird", StringComparison.OrdinalIgnoreCase) >= 0 && name.IndexOf("birdscanner", StringComparison.OrdinalIgnoreCase) < 0)
				{
					gameObject.transform.position = position;
				}
			}
		}
	}

	private void DrawTeleportTab(int startY)
	{
		int num = startY;
		float num2 = windowRect.width - 20f;
		float num3 = 80f;
		float num4 = 5f;
		float num5 = num3 * 3f + num4 * 2f;
		float num6 = 10f + (num2 - num5) / 2f;
		GUI.backgroundColor = ((teleportSubTab == 1) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num6, num, num3, 25f), "NPCs"))
		{
			teleportSubTab = 1;
			teleportDeleteChecked.Clear();
		}
		GUI.backgroundColor = ((teleportSubTab == 0) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num6 + num3 + num4, num, num3, 25f), "Locations"))
		{
			teleportSubTab = 0;
			teleportDeleteChecked.Clear();
		}
		GUI.backgroundColor = ((teleportSubTab == 2) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num6 + (num3 + num4) * 2f, num, num3, 25f), "Events"))
		{
			teleportSubTab = 2;
			teleportDeleteChecked.Clear();
		}
		num += 28;
		float num7 = num3 * 2f + num4;
		float num8 = 10f + (num2 - num7) / 2f;
		GUI.backgroundColor = ((teleportSubTab == 3) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num8, num, num3, 25f), "Animals"))
		{
			teleportSubTab = 3;
			teleportDeleteChecked.Clear();
		}
		GUI.backgroundColor = ((teleportSubTab == 4) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num8 + num3 + num4, num, num3, 25f), "Plots"))
		{
			teleportSubTab = 4;
			teleportDeleteChecked.Clear();
		}
		GUI.backgroundColor = Color.white;
		num += 38;
		System.Collections.Generic.Dictionary<string, Vector3> dictionary = ((teleportSubTab == 0) ? fastTravelLocations : ((teleportSubTab == 1) ? npcLocations : ((teleportSubTab == 2) ? eventLocations : ((teleportSubTab == 3) ? animalLocations : plotLocations))));
		fastTravelScrollPosition = GUI.BeginScrollView(new Rect(70f, num, 260f, 240f), viewRect: new Rect(0f, 0f, 240f, (float)dictionary.Count * 35f), scrollPosition: fastTravelScrollPosition);
		int num9 = 0;
		foreach (System.Collections.Generic.KeyValuePair<string, Vector3> item in dictionary)
		{
			bool flag = teleportDeleteChecked.Contains(item.Key);
			bool flag2 = GUI.Toggle(new Rect(5f, (float)num9 + 5f, 20f, 20f), flag, "");
			if (flag2 && !flag)
			{
				teleportDeleteChecked.Add(item.Key);
			}
			else if (!flag2 && flag)
			{
				teleportDeleteChecked.Remove(item.Key);
			}
			if (GUI.Button(new Rect(25f, num9, 210f, 30f), item.Key))
			{
				TeleportToLocation(item.Value);
			}
			num9 += 35;
		}
		GUI.EndScrollView();
		num += 250;
		GUILayout.BeginArea(new Rect(70f, num, 260f, 30f));
		GUILayout.BeginHorizontal(System.Array.Empty<GUILayoutOption>());
		GUI.backgroundColor = Color.green;
		if (GUILayout.Button("Add", GUILayout.Height(25f)))
		{
			GameObject player = GetPlayer();
			if (player != null)
			{
				teleportAddPosition = player.transform.position;
				teleportAddName = "";
				teleportAddPending = true;
			}
		}
		GUI.backgroundColor = ((teleportDeleteChecked.Count > 0) ? Color.red : Color.gray);
		GUI.enabled = teleportDeleteChecked.Count > 0;
		if (GUILayout.Button("Delete (" + teleportDeleteChecked.Count + ")", GUILayout.Height(25f)))
		{
			string text = ((teleportSubTab == 0) ? "Locations" : ((teleportSubTab == 1) ? "NPCs" : ((teleportSubTab == 2) ? "Events" : ((teleportSubTab == 3) ? "Animals" : "Plots"))));
			foreach (string item2 in teleportDeleteChecked)
			{
				dictionary.Remove(item2);
				string text2 = "tp|" + text + "|" + item2;
				if (hotkeys.ContainsKey(text2))
				{
					hotkeys.Remove(text2);
				}
				if (listeningForHotkey == text2)
				{
					listeningForHotkey = "";
				}
			}
			teleportDeleteChecked.Clear();
		}
		GUI.enabled = true;
		GUI.backgroundColor = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		num += 35;
		GUI.Label(new Rect(70f, num, 260f, 20f), "Home Position");
		num += 25;
		float num10 = 100f;
		float num11 = 10f;
		float num12 = 260f;
		float num13 = num10 * 3f + num11 * 2f;
		float num14 = 70f + (num12 - num13) / 2f;
		if (GUI.Button(new Rect(num14, num, num10, 25f), "Set Home"))
		{
			SetHomePosition();
		}
		GUI.backgroundColor = (homePositionSet ? Color.green : Color.gray);
		GUI.enabled = homePositionSet;
		if (GUI.Button(new Rect(num14 + (num10 + num11) * 1f, num, num10, 25f), "TP Home"))
		{
			TeleportToHome();
		}
		GUI.enabled = previousTeleportPosition.HasValue;
		GUI.backgroundColor = (previousTeleportPosition.HasValue ? Color.cyan : Color.gray);
		if (GUI.Button(new Rect(num14 + (num10 + num11) * 2f, num, num10, 25f), "Previous TP") && previousTeleportPosition.HasValue)
		{
			TeleportToLocation(previousTeleportPosition.Value);
		}
		GUI.enabled = true;
		GUI.backgroundColor = Color.white;
		num += 45;
		if (homePositionSet)
		{
			GUI.color = Color.green;
			GUI.Label(new Rect(70f, num, 260f, 20f), $"Home Set: ({homePosition.x:F1}, {homePosition.y:F1}, {homePosition.z:F1})");
		}
		else
		{
			GUI.color = Color.red;
			GUI.Label(new Rect(70f, num, 260f, 20f), "Home: Not Set");
			GUI.color = Color.white;
		}
		num += 25;
		GUI.Label(new Rect(70f, num, 260f, 20f), "Status:");
		num += 25;
		if (OverridePlayerPosition)
		{
			GUI.color = Color.yellow;
			GUI.Label(new Rect(70f, num, 260f, 20f), "??Teleporting...");
			GUI.color = Color.white;
		}
		else
		{
			GUI.color = Color.green;
			GUI.Label(new Rect(70f, num, 260f, 20f), "??Ready to Travel");
			GUI.color = Color.white;
		}
		num += 30;
		GameObject player2 = GetPlayer();
		if (player2 != null)
		{
			manualPosition = player2.transform.position;
			manualPosXStr = manualPosition.x.ToString("F2");
			manualPosYStr = manualPosition.y.ToString("F2");
			manualPosZStr = manualPosition.z.ToString("F2");
		}
		GUI.Label(new Rect(70f, num, 260f, 20f), "Current Position");
		num += 22;
		GUI.Label(new Rect(70f, num, 60f, 20f), "Modifier:");
		manualStepStr = GUI.TextField(new Rect(135f, num, 80f, 20f), manualStepStr);
		float.TryParse(manualStepStr, out manualPositionStep);
		GUI.backgroundColor = (manualLock ? Color.green : Color.white);
		if (GUI.Button(new Rect(220f, num, 83f, 20f), manualLock ? "Unlock pos." : "Lock pos."))
		{
			manualLock = !manualLock;
			if (!manualLock)
			{
				OverridePlayerPosition = false;
			}
		}
		GUI.backgroundColor = Color.white;
		num += 24;
		GUI.Label(new Rect(70f, num, 20f, 20f), "X");
		manualPosXStr = GUI.TextField(new Rect(95f, num, 120f, 20f), manualPosXStr);
		if (GUI.Button(new Rect(220f, num, 40f, 20f), "+"))
		{
			float.TryParse(manualPosXStr, out manualPosition.x);
			manualPosition.x += manualPositionStep;
			manualPosXStr = manualPosition.x.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		if (GUI.Button(new Rect(265f, num, 40f, 20f), "-"))
		{
			float.TryParse(manualPosXStr, out manualPosition.x);
			manualPosition.x -= manualPositionStep;
			manualPosXStr = manualPosition.x.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		num += 24;
		GUI.Label(new Rect(70f, num, 20f, 20f), "Y");
		manualPosYStr = GUI.TextField(new Rect(95f, num, 120f, 20f), manualPosYStr);
		if (GUI.Button(new Rect(220f, num, 40f, 20f), "+"))
		{
			float.TryParse(manualPosYStr, out manualPosition.y);
			manualPosition.y += manualPositionStep;
			manualPosYStr = manualPosition.y.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		if (GUI.Button(new Rect(265f, num, 40f, 20f), "-"))
		{
			float.TryParse(manualPosYStr, out manualPosition.y);
			manualPosition.y -= manualPositionStep;
			manualPosYStr = manualPosition.y.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		num += 24;
		GUI.Label(new Rect(70f, num, 20f, 20f), "Z");
		manualPosZStr = GUI.TextField(new Rect(95f, num, 120f, 20f), manualPosZStr);
		if (GUI.Button(new Rect(220f, num, 40f, 20f), "+"))
		{
			float.TryParse(manualPosZStr, out manualPosition.z);
			manualPosition.z += manualPositionStep;
			manualPosZStr = manualPosition.z.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		if (GUI.Button(new Rect(265f, num, 40f, 20f), "-"))
		{
			float.TryParse(manualPosZStr, out manualPosition.z);
			manualPosition.z -= manualPositionStep;
			manualPosZStr = manualPosition.z.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		num += 28;
		GetMainCamera();
		if (GUI.Button(new Rect(70f, num, 125f, 30f), "Forward"))
		{
			Vector3 vector = manualPosition;
			GameObject player3 = GetPlayer();
			if (player3 != null)
			{
				Vector3 vector2 = player3.transform.forward;
				vector2.y = 0f;
				if (vector2.sqrMagnitude <= 0.001f)
				{
					vector2 = new Vector3(player3.transform.forward.x, 0f, player3.transform.forward.z);
				}
				vector2.Normalize();
				vector = player3.transform.position + vector2 * manualPositionStep;
			}
			TeleportToLocation(vector);
			manualPosition = vector;
			manualPosXStr = vector.x.ToString("F2");
			manualPosYStr = vector.y.ToString("F2");
			manualPosZStr = vector.z.ToString("F2");
			if (manualLock)
			{
				OverridePosition = vector;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		if (GUI.Button(new Rect(205f, num, 125f, 30f), "Up"))
		{
			Vector3 vector3 = manualPosition + Vector3.up * manualPositionStep;
			TeleportToLocation(vector3);
			manualPosition = vector3;
			manualPosXStr = vector3.x.ToString("F2");
			manualPosYStr = vector3.y.ToString("F2");
			manualPosZStr = vector3.z.ToString("F2");
			if (manualLock)
			{
				OverridePosition = vector3;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
	}

	private void DrawBagTab(int startY)
	{
		int num = startY;
		float num2 = windowRect.width - 40f;
		float x = 20f;
		GUI.backgroundColor = Color.cyan;
		if (GUI.Button(new Rect(x, num, num2, 30f), "REFRESH & SCAN BAG"))
		{
			discoveredItems.Clear();
			slotCache.Clear();
			bagSelectedID = "";
		}
		GUI.backgroundColor = Color.white;
		num += 35;
		GUI.Label(new Rect(x, num, num2, 20f), "ITEMS DETECTED:");
		num += 22;
		bagScrollPos = GUI.BeginScrollView(new Rect(x, num, num2, 200f), viewRect: new Rect(0f, 0f, num2 - 20f, (float)discoveredItems.Count * 28f), scrollPosition: bagScrollPos);
		int num3 = 0;
		foreach (string discoveredItem in discoveredItems)
		{
			if (bagSelectedID == discoveredItem)
			{
				GUI.backgroundColor = Color.cyan;
			}
			string text = discoveredItem.Replace("ui_item_normal_p_", "").ToUpper();
			if (GUI.Button(new Rect(0f, num3, num2 - 20f, 25f), text))
			{
				bagSelectedID = discoveredItem;
			}
			GUI.backgroundColor = Color.white;
			num3 += 28;
		}
		GUI.EndScrollView();
		num += 205;
		if (!string.IsNullOrEmpty(bagSelectedID))
		{
			int num4 = (slotCache.ContainsKey(bagSelectedID) ? slotCache[bagSelectedID].Count : 0);
			string text2 = bagSelectedID.Replace("ui_item_normal_p_", "").ToUpper();
			GUI.Label(new Rect(x, num, num2, 20f), "SELECTED: " + text2);
			num += 22;
			GUI.Label(new Rect(x, num, num2, 20f), "SLOTS: " + num4);
			num += 28;
			GUI.backgroundColor = Color.cyan;
			if (GUI.Button(new Rect(x, num, num2, 45f), "SELECT ALL"))
			{
				ExecuteBagMultiClick();
			}
			GUI.backgroundColor = Color.white;
		}
		else
		{
			GUI.color = Color.yellow;
			GUI.Label(new Rect(x, num, num2, 20f), "WAITING FOR SELECTION...");
			GUI.color = Color.white;
		}
	}

	private void DrawAddLocationWindow(int windowId)
	{
		GUILayout.Space(5f);
		GUILayout.Label($"Position: ({teleportAddPosition.x:F1}, {teleportAddPosition.y:F1}, {teleportAddPosition.z:F1})");
		GUILayout.Space(5f);
		GUILayout.Label("Name:");
		GUI.SetNextControlName("AddLocationNameField");
		teleportAddName = GUILayout.TextField(teleportAddName, GUILayout.Width(230f));
		GUILayout.Space(10f);
		GUILayout.BeginHorizontal();
		GUI.backgroundColor = Color.green;
		GUI.enabled = teleportAddName.Trim().Length > 0;
		if (GUILayout.Button("Save", GUILayout.Height(30f)))
		{
			string key = teleportAddName.Trim();
			System.Collections.Generic.Dictionary<string, Vector3> dictionary = ((teleportSubTab == 0) ? fastTravelLocations : ((teleportSubTab == 1) ? npcLocations : ((teleportSubTab == 2) ? eventLocations : ((teleportSubTab == 3) ? animalLocations : plotLocations))));
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, teleportAddPosition);
			}
			teleportAddPending = false;
		}
		GUI.enabled = true;
		GUI.backgroundColor = Color.red;
		if (GUILayout.Button("Cancel", GUILayout.Height(30f)))
		{
			teleportAddPending = false;
		}
		GUI.backgroundColor = Color.white;
		GUILayout.EndHorizontal();
		GUI.DragWindow();
	}

	private string GetUserDataDir()
	{
		string text = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)), "UserData");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
			MelonLogger.Msg("[Config] Created UserData directory: " + text);
		}
		if (!userDataDirVerified)
		{
			try
			{
				string path = Path.Combine(text, ".writetest");
				File.WriteAllText(path, "test");
				File.Delete(path);
				userDataDirVerified = true;
			}
			catch (System.Exception ex)
			{
				MelonLogger.Msg("[Config] WARNING: UserData directory is NOT writable! Path: " + text + " Error: " + ex.Message);
			}
		}
		return text;
	}

	private string GetSavePath()
	{
		return Path.Combine(GetUserDataDir(), "HeartopiaBuddy_" + selectedConfigName + ".cfg");
	}

	private string GetPrefsPath()
	{
		return Path.Combine(GetUserDataDir(), "HeartopiaBuddy_Prefs.cfg");
	}

	private void RefreshConfigList()
	{
		configFiles.Clear();
		string[] files = Directory.GetFiles(GetUserDataDir(), "HeartopiaBuddy_*.cfg");
		for (int i = 0; i < files.Length; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
			if (!(fileNameWithoutExtension == "HeartopiaBuddy_Prefs"))
			{
				string text = fileNameWithoutExtension.Substring("HeartopiaBuddy_".Length);
				if (!string.IsNullOrEmpty(text))
				{
					configFiles.Add(text);
				}
			}
		}
		if (!configFiles.Contains(selectedConfigName))
		{
			configFiles.Add(selectedConfigName);
		}
		configFiles.Sort();
	}

	private void SavePrefs()
	{
		try
		{
			string prefsPath = GetPrefsPath();
			string text = prefsPath + ".tmp";
			File.WriteAllText(text, selectedConfigName);
			if (File.Exists(prefsPath))
			{
				File.Delete(prefsPath);
			}
			File.Move(text, prefsPath);
		}
		catch (System.Exception ex)
		{
			MelonLogger.Msg("[Config] SavePrefs failed: " + ex.Message);
		}
	}

	private void LoadPrefs()
	{
		try
		{
			string prefsPath = GetPrefsPath();
			if (File.Exists(prefsPath))
			{
				string value = File.ReadAllText(prefsPath).Trim();
				if (!string.IsNullOrEmpty(value))
				{
					selectedConfigName = value;
				}
			}
		}
		catch (System.Exception ex)
		{
			MelonLogger.Msg("[Config] LoadPrefs failed: " + ex.Message);
		}
	}

	private void SaveConfig()
	{
		try
		{
			NormalizeSelectedTabState();
			System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>();
			list.Add("[Settings]");
			System.Reflection.BindingFlags bindingAttr = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
			System.Reflection.FieldInfo[] fields = typeof(HeartopiaComplete).GetFields(bindingAttr);
			foreach (System.Reflection.FieldInfo fieldInfo in fields)
			{
				if (!fieldInfo.IsStatic && !configBlacklist.Contains(fieldInfo.Name))
				{
					System.Type fieldType = fieldInfo.FieldType;
					if (fieldType == typeof(bool))
					{
						list.Add($"{fieldInfo.Name}={fieldInfo.GetValue(this)}");
					}
					else if (fieldType == typeof(int))
					{
						list.Add($"{fieldInfo.Name}={fieldInfo.GetValue(this)}");
					}
					else if (fieldType == typeof(float))
					{
						list.Add(fieldInfo.Name + "=" + ((float)fieldInfo.GetValue(this)).ToString("F2", CultureInfo.InvariantCulture));
					}
					else if (fieldType == typeof(string) && stringFieldWhitelist.Contains(fieldInfo.Name))
					{
						list.Add($"{fieldInfo.Name}={fieldInfo.GetValue(this) ?? ""}");
					}
				}
			}
			list.Add("selectedFoods=" + string.Join("|", selectedFoods));
			list.Add("[Hotkeys]");
			foreach (System.Collections.Generic.KeyValuePair<string, KeyCode> hotkey in hotkeys)
			{
				list.Add($"{hotkey.Key}={hotkey.Value}");
			}
			list.Add("[Locations]");
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> fastTravelLocation in fastTravelLocations)
			{
				list.Add($"{fastTravelLocation.Key}={fastTravelLocation.Value.x.ToString("F1", CultureInfo.InvariantCulture)},{fastTravelLocation.Value.y.ToString("F1", CultureInfo.InvariantCulture)},{fastTravelLocation.Value.z.ToString("F1", CultureInfo.InvariantCulture)}");
			}
			list.Add("[NPCs]");
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> npcLocation in npcLocations)
			{
				list.Add($"{npcLocation.Key}={npcLocation.Value.x.ToString("F1", CultureInfo.InvariantCulture)},{npcLocation.Value.y.ToString("F1", CultureInfo.InvariantCulture)},{npcLocation.Value.z.ToString("F1", CultureInfo.InvariantCulture)}");
			}
			list.Add("[Events]");
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> eventLocation in eventLocations)
			{
				list.Add($"{eventLocation.Key}={eventLocation.Value.x.ToString("F1", CultureInfo.InvariantCulture)},{eventLocation.Value.y.ToString("F1", CultureInfo.InvariantCulture)},{eventLocation.Value.z.ToString("F1", CultureInfo.InvariantCulture)}");
			}
			list.Add("[Animals]");
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> animalLocation in animalLocations)
			{
				list.Add($"{animalLocation.Key}={animalLocation.Value.x.ToString("F1", CultureInfo.InvariantCulture)},{animalLocation.Value.y.ToString("F1", CultureInfo.InvariantCulture)},{animalLocation.Value.z.ToString("F1", CultureInfo.InvariantCulture)}");
			}
			list.Add("[Plots]");
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> plotLocation in plotLocations)
			{
				list.Add($"{plotLocation.Key}={plotLocation.Value.x.ToString("F1", CultureInfo.InvariantCulture)},{plotLocation.Value.y.ToString("F1", CultureInfo.InvariantCulture)},{plotLocation.Value.z.ToString("F1", CultureInfo.InvariantCulture)}");
			}
			list.Add("[TabHeights]");
			System.Collections.Generic.Dictionary<int, float> dictionary = new System.Collections.Generic.Dictionary<int, float>();
			foreach (System.Collections.Generic.KeyValuePair<int, float> tabWindowHeight in tabWindowHeights)
			{
				dictionary[NormalizeTabIndex(tabWindowHeight.Key)] = tabWindowHeight.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<int, float> item in dictionary)
			{
				list.Add($"{item.Key}={item.Value.ToString("F1", CultureInfo.InvariantCulture)}");
			}
			string savePath = GetSavePath();
			string text = savePath + ".tmp";
			string text2 = savePath + ".bak";
			File.WriteAllLines(text, list.ToArray());
			if (!File.Exists(text) || new FileInfo(text).Length == 0L)
			{
				configSaveStatus = "Save failed! (write verification)";
				configSaveStatusColor = Color.red;
				MelonLogger.Msg("[Config] SaveConfig failed: temp file empty or missing after write");
				return;
			}
			if (File.Exists(savePath))
			{
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
				File.Copy(savePath, text2);
				File.Delete(savePath);
			}
			File.Move(text, savePath);
			int value = fastTravelLocations.Count + npcLocations.Count + eventLocations.Count + animalLocations.Count + plotLocations.Count;
			MelonLogger.Msg($"[Config] Saved '{selectedConfigName}' ({list.Count} lines, {value} locations)");
			configSaveStatus = "Saved to '" + selectedConfigName + "'!";
			configSaveStatusColor = Color.green;
			SavePrefs();
			RefreshConfigList();
		}
		catch (System.Exception ex)
		{
			configSaveStatus = "Save failed!";
			configSaveStatusColor = Color.red;
			MelonLogger.Msg("[Config] SaveConfig exception: " + ex.Message);
			try
			{
				string savePath2 = GetSavePath();
				string text3 = savePath2 + ".bak";
				if (!File.Exists(savePath2) && File.Exists(text3))
				{
					File.Copy(text3, savePath2);
					MelonLogger.Msg("[Config] Restored backup after failed save");
				}
			}
			catch (System.Exception)
			{
			}
		}
	}

	private void LoadConfig()
	{
		try
		{
			string savePath = GetSavePath();
			if (!File.Exists(savePath))
			{
				string text = savePath + ".bak";
				if (!File.Exists(text))
				{
					configSaveStatus = "No save file found!";
					configSaveStatusColor = Color.red;
					MelonLogger.Msg("[Config] LoadConfig: file not found at " + savePath);
					return;
				}
				MelonLogger.Msg("[Config] Primary config missing, restoring from backup: " + text);
				File.Copy(text, savePath);
			}
			string[] array = File.ReadAllLines(savePath);
			if (array.Length < 2)
			{
				MelonLogger.Msg($"[Config] LoadConfig: file appears empty or corrupt ({array.Length} lines), attempting backup recovery");
				string path = savePath + ".bak";
				if (!File.Exists(path))
				{
					configSaveStatus = "Config file corrupt!";
					configSaveStatusColor = Color.red;
					return;
				}
				array = File.ReadAllLines(path);
				if (array.Length < 2)
				{
					configSaveStatus = "Config file corrupt!";
					configSaveStatusColor = Color.red;
					return;
				}
				MelonLogger.Msg("[Config] Recovered from backup file");
			}
			System.Collections.Generic.Dictionary<string, Vector3> dictionary = new System.Collections.Generic.Dictionary<string, Vector3>();
			System.Collections.Generic.Dictionary<string, Vector3> dictionary2 = new System.Collections.Generic.Dictionary<string, Vector3>();
			System.Collections.Generic.Dictionary<string, Vector3> dictionary3 = new System.Collections.Generic.Dictionary<string, Vector3>();
			System.Collections.Generic.Dictionary<string, Vector3> dictionary4 = new System.Collections.Generic.Dictionary<string, Vector3>();
			System.Collections.Generic.Dictionary<string, Vector3> dictionary5 = new System.Collections.Generic.Dictionary<string, Vector3>();
			System.Collections.Generic.Dictionary<string, KeyCode> dictionary6 = new System.Collections.Generic.Dictionary<string, KeyCode>();
			System.Collections.Generic.Dictionary<int, float> dictionary7 = new System.Collections.Generic.Dictionary<int, float>();
			string text2 = "";
			System.Collections.Generic.Dictionary<string, Vector3> dictionary8 = null;
			int num = 0;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text3 = array2[i].Trim();
				if (text3.StartsWith("[") && text3.EndsWith("]"))
				{
					text2 = text3;
					dictionary8 = null;
					switch (text3)
					{
					case "[Locations]":
						dictionary8 = dictionary;
						break;
					case "[NPCs]":
						dictionary8 = dictionary2;
						break;
					case "[Events]":
						dictionary8 = dictionary3;
						break;
					case "[Animals]":
						dictionary8 = dictionary4;
						break;
					case "[Plots]":
						dictionary8 = dictionary5;
						break;
					case "[TabHeights]":
						dictionary8 = null;
						break;
					}
				}
				else
				{
					if (!text3.Contains("="))
					{
						continue;
					}
					int num2 = text3.IndexOf('=');
					string text4 = text3.Substring(0, num2).Trim();
					string text5 = text3.Substring(num2 + 1).Trim();
					switch (text2)
					{
					case "[Hotkeys]":
					{
						if (System.Enum.TryParse<KeyCode>(text5, out var result4))
						{
							dictionary6[text4] = result4;
						}
						num++;
						continue;
					}
					case "[TabHeights]":
					{
						if (int.TryParse(text4, out var result5) && float.TryParse(text5, NumberStyles.Float, CultureInfo.InvariantCulture, out var result6))
						{
							dictionary7[NormalizeTabIndex(result5)] = result6;
						}
						num++;
						continue;
					}
					case "[Settings]":
					{
						if (text4 == "selectedFoods")
						{
							selectedFoods.Clear();
							if (!string.IsNullOrEmpty(text5))
							{
								string[] array3 = text5.Split('|');
								for (int j = 0; j < array3.Length; j++)
								{
									string text6 = array3[j].Trim();
									if (!string.IsNullOrEmpty(text6))
									{
										selectedFoods.Add(text6);
									}
								}
							}
							num++;
							continue;
						}
						System.Reflection.BindingFlags bindingAttr = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
						System.Reflection.FieldInfo field = typeof(HeartopiaComplete).GetField(text4, bindingAttr);
						if (field != null && !field.IsStatic && !configBlacklist.Contains(text4))
						{
							System.Type fieldType = field.FieldType;
							if (fieldType == typeof(bool))
							{
								if (bool.TryParse(text5, out var result))
								{
									field.SetValue(this, result);
								}
							}
							else if (fieldType == typeof(int))
							{
								if (int.TryParse(text5, out var result2))
								{
									field.SetValue(this, result2);
								}
							}
							else if (fieldType == typeof(float))
							{
								if (float.TryParse(text5, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
								{
									field.SetValue(this, result3);
								}
							}
							else if (fieldType == typeof(string) && stringFieldWhitelist.Contains(text4))
							{
								field.SetValue(this, text5);
							}
						}
						num++;
						continue;
					}
					}
					if (dictionary8 != null)
					{
						string[] array4 = text5.Split(',');
						if (array4.Length == 3 && float.TryParse(array4[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result7) && float.TryParse(array4[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result8) && float.TryParse(array4[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result9))
						{
							dictionary8[text4] = new Vector3(result7, result8, result9);
							num++;
						}
						else if (array4.Length == 6 && float.TryParse(array4[0].Trim() + "." + array4[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out result7) && float.TryParse(array4[2].Trim() + "." + array4[3].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out result8) && float.TryParse(array4[4].Trim() + "." + array4[5].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out result9))
						{
							dictionary8[text4] = new Vector3(result7, result8, result9);
							num++;
						}
					}
				}
			}
			fastTravelLocations.Clear();
			npcLocations.Clear();
			eventLocations.Clear();
			animalLocations.Clear();
			plotLocations.Clear();
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> item in dictionary)
			{
				fastTravelLocations[item.Key] = item.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> item2 in dictionary2)
			{
				npcLocations[item2.Key] = item2.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> item3 in dictionary3)
			{
				eventLocations[item3.Key] = item3.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> item4 in dictionary4)
			{
				animalLocations[item4.Key] = item4.Value;
			}
			foreach (System.Collections.Generic.KeyValuePair<string, Vector3> item5 in dictionary5)
			{
				plotLocations[item5.Key] = item5.Value;
			}
			hotkeys.Clear();
			foreach (System.Collections.Generic.KeyValuePair<string, KeyCode> item6 in dictionary6)
			{
				hotkeys[item6.Key] = item6.Value;
			}
			tabWindowHeights.Clear();
			foreach (System.Collections.Generic.KeyValuePair<int, float> item7 in dictionary7)
			{
				tabWindowHeights[NormalizeTabIndex(item7.Key)] = item7.Value;
			}
			NormalizeSelectedTabState();
			int value = fastTravelLocations.Count + npcLocations.Count + eventLocations.Count + animalLocations.Count + plotLocations.Count;
			MelonLogger.Msg($"[Config] Loaded '{selectedConfigName}' ({num} entries, {value} locations)");
			configSaveStatus = "Loaded '" + selectedConfigName + "'!";
			configSaveStatusColor = Color.green;
		}
		catch (System.Exception ex)
		{
			configSaveStatus = "Load failed!";
			configSaveStatusColor = Color.red;
			MelonLogger.Msg("[Config] LoadConfig exception: " + ex.Message);
		}
	}

	private void CreateDefaultConfig()
	{
		MelonLogger.Msg("[Config] CreateDefaultConfig: building default config with hardcoded locations");
		string text = selectedConfigName;
		selectedConfigName = "Default";
		bool flag = autoFarmEnabled;
		bool flag2 = collectMushrooms;
		bool flag3 = collectBerries;
		bool flag4 = autoCookEnabled;
		bool flag5 = bypassEnabled;
		bool flag6 = birdVacuumEnabled;
		bool flag7 = multiJumpEnabled;
		bool flag8 = showOysterRadar;
		bool flag9 = showButtonRadar;
		bool flag10 = showPennyBunRadar;
		bool flag11 = showShiitakeRadar;
		bool flag12 = showTruffleRadar;
		bool flag13 = showBlueberryRadar;
		bool flag14 = showRaspberryRadar;
		bool flag15 = showCustomRadar;
		bool flag16 = showAppleRadar;
		bool flag17 = showInsectRadar;
		bool flag18 = showFishRadar;
		bool flag19 = showBubbleRadar;
		bool flag20 = mandarinIncludeTimer;
		bool flag21 = appleIncludeTimer;
		bool flag22 = cullUIEnabled;
		float num = areaLoadDelay;
		float num2 = collectDelay;
		bool flag23 = isRadarActive;
		string text2 = autoFarmDurationHours;
		string text3 = autoFarmDurationMinutes;
		string text4 = autoFarmDurationSeconds;
		float num3 = autoFarmDurationTotal;
		string text5 = autoFarmCookMasterHours;
		string text6 = autoFarmCookMasterMinutes;
		string text7 = autoFarmCookMasterSeconds;
		float num4 = autoFarmCookMasterTotal;
		string text8 = farmBeforeCookHours;
		string text9 = farmBeforeCookMinutes;
		string text10 = farmBeforeCookSeconds;
		float num5 = farmBeforeCookTotal;
		bool flag24 = cookingPointSet;
		Vector3 vector = cookingPoint;
		autoFarmEnabled = false;
		collectMushrooms = true;
		collectBerries = true;
		autoCookEnabled = false;
		bypassEnabled = false;
		birdVacuumEnabled = false;
		multiJumpEnabled = false;
		showOysterRadar = false;
		showButtonRadar = false;
		showPennyBunRadar = false;
		showShiitakeRadar = false;
		showTruffleRadar = false;
		showBlueberryRadar = false;
		showRaspberryRadar = false;
		showCustomRadar = false;
		showAppleRadar = false;
		showInsectRadar = false;
		showFishRadar = false;
		showBubbleRadar = false;
		mandarinIncludeTimer = false;
		appleIncludeTimer = false;
		cullUIEnabled = true;
		areaLoadDelay = 4f;
		collectDelay = 3f;
		isRadarActive = false;
		autoFarmDurationHours = "0";
		autoFarmDurationMinutes = "0";
		autoFarmDurationSeconds = "0";
		autoFarmDurationTotal = 0f;
		autoFarmCookMasterHours = "0";
		autoFarmCookMasterMinutes = "0";
		autoFarmCookMasterSeconds = "0";
		autoFarmCookMasterTotal = 0f;
		farmBeforeCookHours = "0";
		farmBeforeCookMinutes = "0";
		farmBeforeCookSeconds = "0";
		farmBeforeCookTotal = 0f;
		cookingPointSet = false;
		cookingPoint = Vector3.zero;
		fastTravelLocations = new System.Collections.Generic.Dictionary<string, Vector3>
		{
			{
				"Black Truffle Spawn",
				new Vector3(272.1f, 12.7f, 98.2f)
			},
			{
				"Oyster Spawn",
				new Vector3(-139.8f, 21.3f, 205.2f)
			},
			{
				"Penny Bun Spawn",
				new Vector3(176.9f, 25.9f, 59.8f)
			},
			{
				"ShiiTake Spawn",
				new Vector3(57f, 18.3f, -131.5f)
			},
			{
				"Button Spawn",
				new Vector3(-156.3f, 18.8f, -115.2f)
			},
			{
				"Big Blueberry Field",
				new Vector3(-114.2f, 20.1f, 142f)
			},
			{
				"Raspberry Field",
				new Vector3(-162.2f, 23.6f, 86.2f)
			},
			{
				"Mandarin Spawn",
				new Vector3(-109f, 20.9f, -102.2f)
			},
			{
				"Apple Spawn",
				new Vector3(110f, 24.4f, 78.6f)
			}
		};
		npcLocations = new System.Collections.Generic.Dictionary<string, Vector3>
		{
			{
				"Dorothee (Clothing)",
				new Vector3(-15.9f, 33.7f, 19.1f)
			},
			{
				"Bob (Furniture)",
				new Vector3(-6.5f, 33.5f, 17.9f)
			},
			{
				"Massimo (Town) (Cooking)",
				new Vector3(-12f, 31.6f, 43.2f)
			},
			{
				"Massimo [EVENT] (Cooking)",
				new Vector3(-55.6f, 10.7f, 254.2f)
			},
			{
				"Vanya (Fishing)",
				new Vector3(26.5f, 31.8f, 36.5f)
			},
			{
				"Naniwa (Insect Catching)",
				new Vector3(50f, 28.7f, 10.5f)
			},
			{
				"Blanc (Gardening)",
				new Vector3(33.8f, 30.7f, -18f)
			},
			{
				"Blanc [EVENT] (Gardening)",
				new Vector3(-43.2f, 10.8f, 253.2f)
			},
			{
				"Baily J (Bird Watching)",
				new Vector3(11f, 37.1f, 6.5f)
			},
			{
				"Mrs.Joan (Pet Caring)",
				new Vector3(2.7f, 33.7f, 8.9f)
			},
			{
				"Ka Ching (General Store)",
				new Vector3(-62.3f, 28f, 60.5f)
			},
			{
				"Doris (Rain/Snowfall)",
				new Vector3(-60f, 30.5f, 3.4f)
			},
			{
				"Doris (Meteor Shower)",
				new Vector3(6f, 22.9f, 199.4f)
			},
			{
				"Azure [Event] (Fashion Wave)",
				new Vector3(-33.6f, 12.6f, 239.1f)
			}
		};
		eventLocations = new System.Collections.Generic.Dictionary<string, Vector3>
		{
			{
				"Bug Catching",
				new Vector3(7.2f, 22.8f, 183.6f)
			},
			{
				"Fishing",
				new Vector3(-46.4f, 10.7f, -134.1f)
			},
			{
				"Bird Watching",
				new Vector3(-19.4f, 12.3f, -126.9f)
			},
			{
				"Yello Duck Jump Puzzle Challenge",
				new Vector3(-184f, 10.7f, -159.7f)
			},
			{
				"Bubble Machine Challenge",
				new Vector3(-155.8f, 10.8f, -162.4f)
			}
		};
		animalLocations = new System.Collections.Generic.Dictionary<string, Vector3>
		{
			{
				"Deer",
				new Vector3(187.12148f, 25.393492f, 30.365686f)
			},
			{
				"Panda",
				new Vector3(165.35306f, 24.739582f, -91.25646f)
			},
			{
				"Otter",
				new Vector3(-0.40101618f, 13.28f, -149.19249f)
			},
			{
				"Alpaca",
				new Vector3(-128.86902f, 18.01554f, -134.11234f)
			},
			{
				"Fox",
				new Vector3(-185f, 19.5f, -40f)
			},
			{
				"Ferret",
				new Vector3(-141.3f, 26.8f, 97.8f)
			},
			{
				"Capybara",
				new Vector3(-124.1f, 22.3f, 208.7f)
			},
			{
				"Bunny",
				new Vector3(-92.3f, 23.3f, -14.8f)
			}
		};
		plotLocations = new System.Collections.Generic.Dictionary<string, Vector3>();
		SaveConfig();
		autoFarmEnabled = flag;
		collectMushrooms = flag2;
		collectBerries = flag3;
		autoCookEnabled = flag4;
		bypassEnabled = flag5;
		birdVacuumEnabled = flag6;
		multiJumpEnabled = flag7;
		showOysterRadar = flag8;
		showButtonRadar = flag9;
		showPennyBunRadar = flag10;
		showShiitakeRadar = flag11;
		showTruffleRadar = flag12;
		showBlueberryRadar = flag13;
		showRaspberryRadar = flag14;
		showCustomRadar = flag15;
		showAppleRadar = flag16;
		showInsectRadar = flag17;
		showFishRadar = flag18;
		showBubbleRadar = flag19;
		mandarinIncludeTimer = flag20;
		appleIncludeTimer = flag21;
		cullUIEnabled = flag22;
		areaLoadDelay = num;
		collectDelay = num2;
		isRadarActive = flag23;
		autoFarmDurationHours = text2;
		autoFarmDurationMinutes = text3;
		autoFarmDurationSeconds = text4;
		autoFarmDurationTotal = num3;
		autoFarmCookMasterHours = text5;
		autoFarmCookMasterMinutes = text6;
		autoFarmCookMasterSeconds = text7;
		autoFarmCookMasterTotal = num4;
		farmBeforeCookHours = text8;
		farmBeforeCookMinutes = text9;
		farmBeforeCookSeconds = text10;
		farmBeforeCookTotal = num5;
		cookingPointSet = flag24;
		cookingPoint = vector;
		selectedConfigName = text;
		configSaveStatus = "";
	}

	private string HotkeyKeyName(string actionId)
	{
		if (hotkeys.TryGetValue(actionId, out var value))
		{
			return value.ToString();
		}
		return "Unassigned";
	}

	private System.Collections.Generic.Dictionary<string, Vector3> GetTeleportDictByName(string name)
	{
		return name switch
		{
			"NPCs" => npcLocations, 
			"Locations" => fastTravelLocations, 
			"Events" => eventLocations, 
			"Animals" => animalLocations, 
			"Plots" => plotLocations, 
			_ => null, 
		};
	}

	private int HotkeyCalcCategoryHeight(string cat, bool collapsed)
	{
		int num = 26;
		if (collapsed)
		{
			return num;
		}
		(string, string, string)[] array = hotkeyActionDefs;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Item3 == cat)
			{
				num += 30;
			}
		}
		return num;
	}

	private bool HotkeyDrawCategoryHeader(ref int sy, string label, string collapseKey, float cw, float pad)
	{
		bool flag = hotkeyCollapsedCats.Contains(collapseKey);
		string text = (flag ? "v" : ">");
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
		gUIStyle.fontStyle = FontStyle.Bold;
		gUIStyle.fontSize = 12;
		gUIStyle.normal.textColor = Color.cyan;
		GUI.color = new Color(0.12f, 0.12f, 0.22f, 1f);
		GUI.DrawTexture(new Rect(0f, sy, cw, 24f), Texture2D.whiteTexture);
		GUI.color = Color.white;
		if (GUI.Button(new Rect(0f, sy, cw, 24f), "", GUIStyle.none))
		{
			if (flag)
			{
				hotkeyCollapsedCats.Remove(collapseKey);
			}
			else
			{
				hotkeyCollapsedCats.Add(collapseKey);
			}
			flag = !flag;
		}
		GUI.Label(new Rect(pad + 2f, (float)sy + 3f, cw - 8f, 20f), text + "  " + label, gUIStyle);
		sy += 26;
		return !flag;
	}

	private bool HotkeyDrawSubHeader(ref int sy, string label, string collapseKey, float cw, float pad)
	{
		bool flag = hotkeyCollapsedCats.Contains(collapseKey);
		string text = (flag ? "  v" : "  >");
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
		gUIStyle.fontStyle = FontStyle.Bold;
		gUIStyle.fontSize = 11;
		gUIStyle.normal.textColor = new Color(0.8f, 0.8f, 1f, 1f);
		GUI.color = new Color(0.1f, 0.1f, 0.18f, 1f);
		GUI.DrawTexture(new Rect(0f, sy, cw, 22f), Texture2D.whiteTexture);
		GUI.color = Color.white;
		if (GUI.Button(new Rect(0f, sy, cw, 22f), "", GUIStyle.none))
		{
			if (flag)
			{
				hotkeyCollapsedCats.Remove(collapseKey);
			}
			else
			{
				hotkeyCollapsedCats.Add(collapseKey);
			}
			flag = !flag;
		}
		GUI.Label(new Rect(pad + 2f, (float)sy + 2f, cw - 8f, 18f), text + "  " + label, gUIStyle);
		sy += 24;
		return !flag;
	}

	private void HotkeyDrawRow(ref int sy, string actionId, string displayName, float cw, float nameW, float keyW, float btnW, float clrW, float pad, bool disabled = false)
	{
		bool flag = listeningForHotkey == actionId;
		bool flag2 = hotkeys.ContainsKey(actionId);
		if (disabled)
		{
			GUI.enabled = false;
			flag = false;
		}
		if (flag)
		{
			GUI.color = new Color(0.3f, 0.3f, 0f, 0.5f);
			GUI.DrawTexture(new Rect(0f, sy, cw, 28f), Texture2D.whiteTexture);
			GUI.color = Color.white;
		}
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
		gUIStyle.fontSize = 11;
		gUIStyle.alignment = TextAnchor.MiddleLeft;
		gUIStyle.normal.textColor = (disabled ? new Color(0.4f, 0.4f, 0.4f) : (flag ? Color.yellow : Color.white));
		GUI.Label(new Rect(pad, (float)sy + 4f, nameW - 4f, 22f), displayName, gUIStyle);
		float num = pad + nameW;
		GUIStyle gUIStyle2 = new GUIStyle(GUI.skin.box);
		gUIStyle2.fontSize = 11;
		gUIStyle2.fontStyle = FontStyle.Bold;
		gUIStyle2.alignment = TextAnchor.MiddleCenter;
		if (flag)
		{
			gUIStyle2.normal.textColor = Color.yellow;
			GUI.backgroundColor = new Color(0.25f, 0.25f, 0f);
			GUI.Box(new Rect(num, (float)sy + 3f, keyW - 4f, 22f), "...", gUIStyle2);
		}
		else if (flag2)
		{
			gUIStyle2.normal.textColor = (disabled ? new Color(0.3f, 0.3f, 0.3f) : Color.green);
			GUI.backgroundColor = (disabled ? new Color(0.1f, 0.1f, 0.1f) : new Color(0f, 0.2f, 0f));
			GUI.Box(new Rect(num, (float)sy + 3f, keyW - 4f, 22f), HotkeyKeyName(actionId), gUIStyle2);
		}
		else
		{
			gUIStyle2.normal.textColor = new Color(0.4f, 0.4f, 0.4f);
			GUI.backgroundColor = new Color(0.12f, 0.12f, 0.12f);
			GUI.Box(new Rect(num, (float)sy + 3f, keyW - 4f, 22f), "none", gUIStyle2);
		}
		GUI.backgroundColor = Color.white;
		float num2 = num + keyW;
		GUI.backgroundColor = (flag ? Color.yellow : (disabled ? new Color(0.15f, 0.25f, 0.4f) : new Color(0.2f, 0.5f, 1f)));
		if (GUI.Button(new Rect(num2, (float)sy + 3f, btnW, 22f), flag ? "Press..." : "Set"))
		{
			listeningForHotkey = (flag ? "" : actionId);
		}
		GUI.backgroundColor = Color.white;
		float x = num2 + btnW + 2f;
		GUI.backgroundColor = ((GUI.enabled = flag2 && !disabled) ? new Color(0.7f, 0.1f, 0.1f) : new Color(0.25f, 0.25f, 0.25f));
		if (GUI.Button(new Rect(x, (float)sy + 3f, clrW, 22f), "Clear"))
		{
			hotkeys.Remove(actionId);
			if (listeningForHotkey == actionId)
			{
				listeningForHotkey = "";
			}
		}
		GUI.backgroundColor = Color.white;
		GUI.enabled = true;
		sy += 30;
	}

	private void DrawHotkeyManagerWindow(int windowID)
	{
		float width = hotkeyManagerRect.width;
		float num = width - 30f;
		float num2 = 4f;
		float num3 = num - 160f;
		float num4 = 80f;
		float btnW = 38f;
		float clrW = 28f;
		int num5 = 28;
		(string, string, string)[] array;
		if (!string.IsNullOrEmpty(listeningForHotkey))
		{
			string text = listeningForHotkey;
			array = hotkeyActionDefs;
			for (int i = 0; i < array.Length; i++)
			{
				(string, string, string) tuple = array[i];
				if (tuple.Item1 == listeningForHotkey)
				{
					text = tuple.Item2;
					break;
				}
			}
			if (text == listeningForHotkey && listeningForHotkey.StartsWith("tp|"))
			{
				string[] array2 = listeningForHotkey.Split('|');
				if (array2.Length == 3)
				{
					text = array2[2];
				}
			}
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.box);
			gUIStyle.normal.textColor = Color.yellow;
			gUIStyle.fontStyle = FontStyle.Bold;
			gUIStyle.fontSize = 12;
			gUIStyle.alignment = TextAnchor.MiddleCenter;
			GUI.backgroundColor = new Color(0.2f, 0.2f, 0f, 1f);
			GUI.Box(new Rect(8f, num5, width - 16f, 32f), "?? Press a key to bind:  " + text + "   ( ESC = cancel )", gUIStyle);
			GUI.backgroundColor = Color.white;
			num5 += 38;
		}
		int num6 = 4;
		string text2 = "";
		array = hotkeyActionDefs;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string) tuple2 = array[i];
			if (tuple2.Item3 == "Settings")
			{
				continue;
			}
			if (tuple2.Item3 != text2)
			{
				text2 = tuple2.Item3;
				num6 += 26;
				if (hotkeyCollapsedCats.Contains(text2))
				{
					continue;
				}
			}
			if (!hotkeyCollapsedCats.Contains(tuple2.Item3))
			{
				num6 += 30;
			}
		}
		num6 += 26;
		if (!hotkeyCollapsedCats.Contains("Teleport"))
		{
			num6 += 24;
			if (!hotkeyCollapsedCats.Contains("tp_Home"))
			{
				num6 += 90;
			}
			num6 += 24;
			if (!hotkeyCollapsedCats.Contains("tp_NPCs"))
			{
				num6 += npcLocations.Count * 30;
			}
			num6 += 24;
			if (!hotkeyCollapsedCats.Contains("tp_Locations"))
			{
				num6 += fastTravelLocations.Count * 30;
			}
			num6 += 24;
			if (!hotkeyCollapsedCats.Contains("tp_Events"))
			{
				num6 += eventLocations.Count * 30;
			}
			num6 += 24;
			if (!hotkeyCollapsedCats.Contains("tp_Animals"))
			{
				num6 += animalLocations.Count * 30;
			}
			num6 += 24;
			if (!hotkeyCollapsedCats.Contains("tp_Plots"))
			{
				num6 += plotLocations.Count * 30;
			}
		}
		text2 = "";
		array = hotkeyActionDefs;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string) tuple3 = array[i];
			if (tuple3.Item3 != "Settings")
			{
				continue;
			}
			if (tuple3.Item3 != text2)
			{
				text2 = tuple3.Item3;
				num6 += 26;
				if (hotkeyCollapsedCats.Contains(text2))
				{
					continue;
				}
			}
			if (!hotkeyCollapsedCats.Contains(tuple3.Item3))
			{
				num6 += 30;
			}
		}
		num6 += 8;
		hotkeyScrollPos = GUI.BeginScrollView(new Rect(6f, num5, width - 12f, hotkeyManagerRect.height - (float)num5 - 8f), viewRect: new Rect(0f, 0f, num, num6), scrollPosition: hotkeyScrollPos);
		int num7 = 4;
		GUIStyle gUIStyle2 = new GUIStyle(GUI.skin.label);
		gUIStyle2.fontSize = 10;
		gUIStyle2.normal.textColor = new Color(0.6f, 0.6f, 0.6f, 1f);
		GUI.Label(new Rect(num2, num7, num3, 18f), "Action", gUIStyle2);
		GUI.Label(new Rect(num2 + num3, num7, num4, 18f), "Bound Key", gUIStyle2);
		num7 += 18;
		GUI.color = new Color(0.4f, 0.4f, 0.4f, 1f);
		GUI.DrawTexture(new Rect(0f, num7, num, 1f), Texture2D.whiteTexture);
		GUI.color = Color.white;
		num7 += 5;
		text2 = "";
		bool flag = true;
		array = hotkeyActionDefs;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string) tuple4 = array[i];
			if (!(tuple4.Item3 == "Settings"))
			{
				if (tuple4.Item3 != text2)
				{
					text2 = tuple4.Item3;
					flag = HotkeyDrawCategoryHeader(ref num7, text2, text2, num, num2);
				}
				if (flag)
				{
					HotkeyDrawRow(ref num7, tuple4.Item1, tuple4.Item2, num, num3, num4, btnW, clrW, num2);
				}
			}
		}
		if (HotkeyDrawCategoryHeader(ref num7, "Teleport", "Teleport", num, num2))
		{
			if (HotkeyDrawSubHeader(ref num7, "Home Position", "tp_Home", num, num2))
			{
				HotkeyDrawRow(ref num7, "tp_home_set", "Set Home Position", num, num3, num4, btnW, clrW, num2);
				HotkeyDrawRow(ref num7, "tp_home_go", "Teleport to Home", num, num3, num4, btnW, clrW, num2);
				HotkeyDrawRow(ref num7, "tp_home_previous", "Previous Teleport", num, num3, num4, btnW, clrW, num2);
			}
			(string, string, System.Collections.Generic.Dictionary<string, Vector3>)[] array3 = new(string, string, System.Collections.Generic.Dictionary<string, Vector3>)[5]
			{
				("NPCs", "tp_NPCs", npcLocations),
				("Locations", "tp_Locations", fastTravelLocations),
				("Events", "tp_Events", eventLocations),
				("Animals", "tp_Animals", animalLocations),
				("Plots", "tp_Plots", plotLocations)
			};
			for (int i = 0; i < array3.Length; i++)
			{
				(string, string, System.Collections.Generic.Dictionary<string, Vector3>) tuple5 = array3[i];
				if (!HotkeyDrawSubHeader(ref num7, tuple5.Item1, tuple5.Item2, num, num2))
				{
					continue;
				}
				foreach (System.Collections.Generic.KeyValuePair<string, Vector3> item in tuple5.Item3)
				{
					string actionId = "tp|" + tuple5.Item1 + "|" + item.Key;
					HotkeyDrawRow(ref num7, actionId, item.Key, num, num3, num4, btnW, clrW, num2);
				}
			}
		}
		text2 = "";
		flag = true;
		array = hotkeyActionDefs;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string) tuple6 = array[i];
			if (!(tuple6.Item3 != "Settings"))
			{
				if (tuple6.Item3 != text2)
				{
					text2 = tuple6.Item3;
					flag = HotkeyDrawCategoryHeader(ref num7, text2, text2, num, num2);
				}
				if (flag)
				{
					HotkeyDrawRow(ref num7, tuple6.Item1, tuple6.Item2, num, num3, num4, btnW, clrW, num2);
				}
			}
		}
		GUI.EndScrollView();
		GUI.backgroundColor = new Color(0.7f, 0.1f, 0.1f);
		if (GUI.Button(new Rect(width - 62f, 3f, 58f, 20f), "?? Close"))
		{
			listeningForHotkey = "";
			showHotkeyManager = false;
		}
		GUI.backgroundColor = Color.white;
		GUI.DragWindow(new Rect(0f, 0f, width - 64f, 24f));
	}

	private void ProcessHotkeys()
	{
		if (!string.IsNullOrEmpty(listeningForHotkey))
		{
			return;
		}
		if (hotkeyJustAssigned)
		{
			hotkeyJustAssigned = false;
			return;
		}
		foreach (System.Collections.Generic.KeyValuePair<string, KeyCode> hotkey in hotkeys)
		{
			if (Input.GetKeyDown(hotkey.Value))
			{
				ExecuteHotkeyAction(hotkey.Key);
			}
		}
	}

	private void ExecuteHotkeyAction(string actionId)
	{
		if (actionId.StartsWith("tp|"))
		{
			string[] array = actionId.Split('|');
			if (array.Length == 3)
			{
				System.Collections.Generic.Dictionary<string, Vector3> teleportDictByName = GetTeleportDictByName(array[1]);
				if (teleportDictByName != null && teleportDictByName.ContainsKey(array[2]))
				{
					TeleportToLocation(teleportDictByName[array[2]]);
				}
			}
		}
		else
		{
			if (actionId == null)
			{
				return;
			}
			switch (actionId.Length)
			{
			case 20:
				switch (actionId[7])
				{
				case 'a':
					if (actionId == "toggle_autofarmmcook")
					{
						if (autoFarmCookActive)
						{
							ShutdownAutoFarmCook();
						}
						else
						{
							StartAutoFarmCook();
						}
					}
					break;
				case 'o':
					if (actionId == "toggle_overlapbypass")
					{
						overlapBypassEnabled = !overlapBypassEnabled;
					}
					break;
				}
				break;
			case 15:
				switch (actionId[11])
				{
				case 'f':
					if (actionId == "toggle_autofarm")
					{
						if (!autoFarmActive && showTruffleRadar && !skipTrufflePopup)
						{
							truffleCooldownPopupAction = "AutoFarm";
							showTruffleCooldownPopup = true;
						}
						else
						{
							ToggleAutoFarm();
						}
					}
					break;
				case 'c':
					if (!(actionId == "toggle_autocook"))
					{
						if (actionId == "toggle_movecook")
						{
							cookMovementEnabled = !cookMovementEnabled;
							if (!cookMovementEnabled && cookMoveKeyIndex >= 0)
							{
								TrySendMove(Vector2.zero);
								cookMoveKeyIndex = -1;
							}
						}
						break;
					}
					autoCookEnabled = !autoCookEnabled;
					if (!autoCookEnabled)
					{
						cookingCleanupMode = false;
						if (cookMoveKeyIndex >= 0)
						{
							TrySendMove(Vector2.zero);
							cookMoveKeyIndex = -1;
						}
					}
					break;
				case 's':
					if (actionId == "toggle_autosnow")
					{
						autoSnowEnabled = !autoSnowEnabled;
					}
					break;
				case 'a':
					if (actionId == "toggle_mandarin")
					{
						showCustomRadar = !showCustomRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				case 'y':
					if (actionId == "toggle_pennybun")
					{
						showPennyBunRadar = !showPennyBunRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				case 't':
					if (actionId == "toggle_shiitake")
					{
						showShiitakeRadar = !showShiitakeRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				}
				break;
			case 22:
				switch (actionId[0])
				{
				case 't':
					if (actionId == "toggle_autorepair_farm")
					{
						autoRepairOnDurabilityFarm = !autoRepairOnDurabilityFarm;
					}
					break;
				case 'd':
					if (actionId == "disable_all_automation")
					{
						DisableAllAutomation();
					}
					break;
				}
				break;
			case 18:
				switch (actionId[11])
				{
				case 'c':
					if (actionId == "toggle_autocollect")
					{
						autoFarmEnabled = !autoFarmEnabled;
					}
					break;
				case 'e':
					if (actionId == "toggle_collectmush")
					{
						collectMushrooms = !collectMushrooms;
					}
					break;
				case 'd':
					break;
				}
				break;
			case 21:
				switch (actionId[7])
				{
				case 'c':
					if (actionId == "toggle_collectberries")
					{
						collectBerries = !collectBerries;
					}
					break;
				}
				break;
			case 14:
				switch (actionId[7])
				{
				case 'a':
					if (actionId == "toggle_autoeat")
					{
						standaloneAutoEatEnabled = !standaloneAutoEatEnabled;
					}
					break;
				case 'b':
					if (actionId == "toggle_birdvac")
					{
						birdVacuumEnabled = !birdVacuumEnabled;
					}
					break;
				case 't':
					if (actionId == "toggle_truffle")
					{
						showTruffleRadar = !showTruffleRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				}
				break;
			case 13:
				switch (actionId[11])
				{
				case 's':
					if (actionId == "toggle_bypass")
					{
						bypassEnabled = !bypassEnabled;
					}
					break;
				case 'c':
					if (actionId == "toggle_insect")
					{
						showInsectRadar = !showInsectRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				case 'e':
					if (actionId == "toggle_oyster")
					{
						showOysterRadar = !showOysterRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				case 'o':
					if (actionId == "toggle_button")
					{
						showButtonRadar = !showButtonRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				case 'l':
					if (actionId == "toggle_bubble")
					{
						showBubbleRadar = !showBubbleRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				case 'u':
					if (actionId == "toggle_cullui")
					{
						cullUIEnabled = !cullUIEnabled;
						if (!cullUIEnabled)
						{
							SetCullUI(state: false);
							cachedCanvasRenderer = null;
							cachedCanvasRenderer2 = null;
							cachedCanvasRenderer3 = null;
						}
					}
					break;
				}
				break;
			case 16:
				switch (actionId[7])
				{
				case 'm':
					if (actionId == "toggle_multijump")
					{
						multiJumpEnabled = !multiJumpEnabled;
					}
					break;
				case 'b':
					if (actionId == "toggle_blueberry")
					{
						showBlueberryRadar = !showBlueberryRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				case 'r':
					if (actionId == "toggle_raspberry")
					{
						showRaspberryRadar = !showRaspberryRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				case '_':
					if (actionId == "tp_home_previous" && previousTeleportPosition.HasValue)
					{
						TeleportToLocation(previousTeleportPosition.Value);
					}
					break;
				}
				break;
			case 10:
				switch (actionId[1])
				{
				case 'o':
					if (actionId == "toggle_ore")
					{
						showOreRadar = !showOreRadar;
						CheckRadarAutoToggle();
						if (isRadarActive)
						{
							RunRadar();
						}
					}
					break;
				case 'p':
					if (actionId == "tp_home_go" && homePositionSet)
					{
						TeleportToHome();
					}
					break;
				}
				break;
			case 7:
				switch (actionId[6])
				{
				case '1':
					if (actionId == "speed_1")
					{
						gameSpeed = 1f;
					}
					break;
				case '2':
					if (actionId == "speed_2")
					{
						gameSpeed = 2f;
					}
					break;
				case '5':
					if (actionId == "speed_5")
					{
						gameSpeed = 5f;
					}
					break;
				case '3':
				case '4':
					break;
				}
				break;
			case 19:
				if (actionId == "toggle_autoeat_farm")
				{
					autoEatEnabled = !autoEatEnabled;
				}
				break;
			case 17:
				if (actionId == "toggle_autorepair")
				{
					autoRepairOnDurability = !autoRepairOnDurability;
				}
				break;
			case 12:
				if (actionId == "toggle_apple")
				{
					showAppleRadar = !showAppleRadar;
					CheckRadarAutoToggle();
					if (isRadarActive)
					{
						RunRadar();
					}
				}
				break;
			case 8:
				if (actionId == "speed_10")
				{
					gameSpeed = 10f;
				}
				break;
			case 11:
				if (actionId == "tp_home_set")
				{
					SetHomePosition();
				}
				break;
			case 9:
				break;
			}
		}
	}

	private void DumpAllActiveSprites()
	{
		RefreshActiveImageCache(force: true);
		Image[]? array = cachedActiveImages;
		int num = 0;
		Image[] array2 = array;
		foreach (Image image in array2)
		{
			if (!(image == null) && image.gameObject.activeInHierarchy && !(image.sprite == null))
			{
				string text = image.transform.name;
				Transform parent = image.transform.parent;
				int num2 = 0;
				while (parent != null && num2 < 6)
				{
					text = parent.name + "/" + text;
					parent = parent.parent;
					num2++;
				}
				num++;
			}
		}
	}

	private void TestMainButtonClick()
	{
		if (!testMainButtonPending || Time.time < testMainButtonTime)
		{
			return;
		}
		GameObject gameObject = FindCachedObject(MAIN_JOY_PATH + "/Joy@ani");
		switch (testMainButtonStep)
		{
		case 0:
			testMainButtonStep = 1;
			testMainButtonTime = Time.time + 1.5f;
			break;
		case 1:
			if (gameObject != null)
			{
				Transform transform2 = gameObject.transform.Find("stick@frame");
				try
				{
					if (transform2 != null)
					{
						transform2.gameObject.SendMessage("OnPointerDown", null, SendMessageOptions.DontRequireReceiver);
						transform2.gameObject.SendMessage("OnPointerUp", null, SendMessageOptions.DontRequireReceiver);
						transform2.gameObject.SendMessage("OnPointerClick", null, SendMessageOptions.DontRequireReceiver);
					}
				}
				catch (System.Exception)
				{
				}
			}
			testMainButtonStep = 2;
			testMainButtonTime = Time.time + 1.5f;
			break;
		case 2:
			if (gameObject != null)
			{
				Transform transform = gameObject.transform.Find("stick@frame");
				if (transform != null)
				{
					PointerEventData pointerEventData2 = new PointerEventData(EventSystem.current);
					pointerEventData2.button = PointerEventData.InputButton.Left;
					ExecuteEvents.Execute(transform.gameObject, pointerEventData2, ExecuteEvents.pointerDownHandler);
					ExecuteEvents.Execute(transform.gameObject, pointerEventData2, ExecuteEvents.pointerUpHandler);
					ExecuteEvents.Execute(transform.gameObject, pointerEventData2, ExecuteEvents.pointerClickHandler);
				}
			}
			testMainButtonStep = 3;
			testMainButtonTime = Time.time + 1.5f;
			break;
		case 3:
			if (gameObject != null)
			{
				Component[] array = gameObject.GetComponentsInChildren<Component>(includeInactive: true);
				foreach (Component component in array)
				{
					if (!(component == null))
					{
						Il2CppSystem.Type il2CppType = component.GetIl2CppType();
						if (il2CppType.FullName.StartsWith("UnityEngine."))
						{
							il2CppType.FullName.Contains("EventSystems");
						}
					}
				}
				Transform parent = gameObject.transform.parent;
				if (parent != null)
				{
					PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
					pointerEventData.button = PointerEventData.InputButton.Left;
					ExecuteEvents.Execute(parent.gameObject, pointerEventData, ExecuteEvents.pointerDownHandler);
					ExecuteEvents.Execute(parent.gameObject, pointerEventData, ExecuteEvents.pointerUpHandler);
					ExecuteEvents.Execute(parent.gameObject, pointerEventData, ExecuteEvents.pointerClickHandler);
				}
			}
			testMainButtonPending = false;
			break;
		}
	}

	private void ClickSpriteButton(string spriteName)
	{
		Image[] array;
		if (slotCache.ContainsKey(spriteName))
		{
			foreach (Transform item in slotCache[spriteName])
			{
				if (item == null || !item.gameObject.activeInHierarchy)
				{
					continue;
				}
				array = item.GetComponentsInChildren<Image>();
				foreach (Image image in array)
				{
					if (image.sprite != null && image.sprite.name == spriteName)
					{
						Button button = image.GetComponent<Button>();
						if (button == null)
						{
							button = image.GetComponentInParent<Button>();
						}
						if (button != null && button.interactable)
						{
							button.onClick.Invoke();
							return;
						}
						PointerEventData eventData = new PointerEventData(EventSystem.current);
						ExecuteEvents.Execute(image.gameObject, eventData, ExecuteEvents.pointerClickHandler);
						return;
					}
				}
			}
		}
		if (!TryGetActiveSpriteImage(spriteName, out var image2))
		{
			return;
		}
		Button button2 = image2.GetComponent<Button>();
		if (button2 == null)
		{
			button2 = image2.GetComponentInParent<Button>();
		}
		if (button2 != null)
		{
			button2.onClick.Invoke();
			return;
		}
		PointerEventData eventData2 = new PointerEventData(EventSystem.current);
		ExecuteEvents.Execute(image2.gameObject, eventData2, ExecuteEvents.pointerClickHandler);
	}

	private static string GetGameObjectPath(Transform t)
	{
		string text = t.gameObject.name;
		while (t.parent != null)
		{
			t = t.parent;
			text = t.gameObject.name + "/" + text;
		}
		return text;
	}

	private bool IsNearbyToolEquipped(string toolObjectName, ref bool cachedResult, ref float nextScanTime)
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < nextScanTime)
		{
			return cachedResult;
		}
		nextScanTime = unscaledTime + EquippedToolScanInterval;
		cachedResult = false;
		GameObject player = GetPlayer();
		if (player == null)
		{
			return false;
		}
		Vector3 position = player.transform.position;
		float num = 2f * 2f;
		foreach (GameObject item in Resources.FindObjectsOfTypeAll<GameObject>())
		{
			if (!(item == null) && item.activeInHierarchy && item.name == toolObjectName && (item.transform.position - position).sqrMagnitude < num)
			{
				cachedResult = true;
				break;
			}
		}
		return cachedResult;
	}

	private bool IsAxeAlreadyEquipped()
	{
		return IsNearbyToolEquipped("sm_axe_axe003_LOD1", ref cachedAxeAlreadyEquipped, ref nextAxeEquippedScanTime);
	}

	private bool IsNetAlreadyEquipped()
	{
		return IsNearbyToolEquipped("p_net_net001(Clone)", ref cachedNetAlreadyEquipped, ref nextNetEquippedScanTime);
	}

	private void OpenToolboxIfClosed()
	{
		GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/bottom_right_layout@go/handable_bar@go/toolbox@w@go");
		if (!(gameObject != null) || !gameObject.activeInHierarchy)
		{
			ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/bottom_right_layout@go/handable_bar@go/handable@btn@ani");
		}
	}

	private void ExecuteBagMultiClick()
	{
		if (!slotCache.ContainsKey(bagSelectedID))
		{
			return;
		}
		PointerEventData eventData = new PointerEventData(EventSystem.current);
		foreach (Transform item in slotCache[bagSelectedID])
		{
			if (item == null || !item.gameObject.activeInHierarchy)
			{
				continue;
			}
			Transform transform = item.Find("Root/add@w");
			if (transform != null)
			{
				for (int i = 0; i < 200; i++)
				{
					ExecuteEvents.Execute(transform.gameObject, eventData, ExecuteEvents.pointerClickHandler);
				}
			}
		}
	}

	private void DrawSettingsTab(int startY)
	{
		int num = startY;
		float num2 = 260f;
		float num3 = (windowRect.width - num2) / 2f;
		GUI.Label(new Rect(num3, num, num2, 25f), "Settings");
		num += 30;
		bool num4 = cullUIEnabled;
		cullUIEnabled = GUI.Toggle(new Rect(num3, num, num2, 25f), cullUIEnabled, "  Hide Player Id (Client Side)");
		if (num4 && !cullUIEnabled)
		{
			SetCullUI(state: false);
			cachedCanvasRenderer = null;
			cachedCanvasRenderer2 = null;
			cachedCanvasRenderer3 = null;
		}
		num += 35;
		GUI.backgroundColor = (showHotkeyManager ? Color.green : Color.white);
		if (GUI.Button(new Rect(num3, num, num2, 35f), "?? Hotkey Manager"))
		{
			showHotkeyManager = !showHotkeyManager;
			if (!showHotkeyManager)
			{
				listeningForHotkey = "";
			}
		}
		GUI.backgroundColor = Color.white;
		num += 40;
		if (GUI.Button(new Rect(num3, num, num2, 35f), "Dump Active Sprites"))
		{
			DumpAllActiveSprites();
		}
		num += 40;
		GUI.backgroundColor = (isRepairing ? Color.yellow : Color.green);
		if (GUI.Button(new Rect(num3, num, num2, 35f), isRepairing ? "Repairing..." : "Auto Repair Tool") && !isRepairing)
		{
			StartRepair();
		}
		GUI.backgroundColor = Color.white;
		num += 50;
		GUI.Label(new Rect(num3, num, num2, 20f), "Config");
		num += 25;
		if (configFiles.Count == 0)
		{
			RefreshConfigList();
		}
		if (GUI.Button(new Rect(num3, num, 30f, 25f), "<"))
		{
			int num5 = configFiles.IndexOf(selectedConfigName);
			if (num5 > 0)
			{
				selectedConfigName = configFiles[num5 - 1];
				SavePrefs();
			}
			else if (configFiles.Count > 0)
			{
				selectedConfigName = configFiles[configFiles.Count - 1];
				SavePrefs();
			}
		}
		GUI.Label(new Rect(num3 + 35f, num, 140f, 25f), selectedConfigName);
		if (GUI.Button(new Rect(num3 + 175f, num, 30f, 25f), ">"))
		{
			int num6 = configFiles.IndexOf(selectedConfigName);
			if (num6 < configFiles.Count - 1)
			{
				selectedConfigName = configFiles[num6 + 1];
				SavePrefs();
			}
			else if (configFiles.Count > 0)
			{
				selectedConfigName = configFiles[0];
				SavePrefs();
			}
		}
		GUI.backgroundColor = Color.green;
		if (GUI.Button(new Rect(num3 + 210f, num, 50f, 25f), "New"))
		{
			configNewPending = true;
			configNewName = "";
		}
		GUI.backgroundColor = Color.white;
		num += 30;
		if (configNewPending)
		{
			GUI.Label(new Rect(num3, num, 50f, 20f), "Name:");
			configNewName = GUI.TextField(new Rect(num3 + 50f, num, 140f, 20f), configNewName);
			GUI.backgroundColor = Color.cyan;
			if (GUI.Button(new Rect(num3 + 195f, num, 35f, 20f), "OK"))
			{
				string text = configNewName.Trim();
				if (!string.IsNullOrEmpty(text) && text != "Default")
				{
					selectedConfigName = text;
					SavePrefs();
					RefreshConfigList();
				}
				else if (text == "Default")
				{
					configSaveStatus = "Cannot use name 'Default'!";
					configSaveStatusColor = Color.red;
				}
				configNewPending = false;
			}
			GUI.backgroundColor = Color.red;
			if (GUI.Button(new Rect(num3 + 233f, num, 27f, 20f), "X"))
			{
				configNewPending = false;
			}
			GUI.backgroundColor = Color.white;
			num += 25;
		}
		bool num7 = selectedConfigName == "Default";
		GUI.backgroundColor = (num7 ? Color.gray : Color.cyan);
		GUI.enabled = !num7;
		if (GUI.Button(new Rect(num3, num, 80f, 35f), "Save"))
		{
			SaveConfig();
		}
		GUI.enabled = true;
		GUI.backgroundColor = Color.yellow;
		if (GUI.Button(new Rect(num3 + 85f, num, 80f, 35f), "Load"))
		{
			LoadConfig();
		}
		GUI.backgroundColor = (num7 ? Color.gray : Color.red);
		GUI.enabled = !num7;
		if (GUI.Button(new Rect(num3 + 170f, num, 90f, 35f), "Delete"))
		{
			try
			{
				string savePath = GetSavePath();
				if (File.Exists(savePath))
				{
					File.Delete(savePath);
					configSaveStatus = "Deleted '" + selectedConfigName + "'";
					configSaveStatusColor = Color.yellow;
					RefreshConfigList();
					if (configFiles.Count > 0)
					{
						selectedConfigName = configFiles[0];
					}
					else
					{
						selectedConfigName = "Default";
					}
					SavePrefs();
					RefreshConfigList();
				}
				else
				{
					configSaveStatus = "File not found!";
					configSaveStatusColor = Color.red;
				}
			}
			catch (System.Exception ex)
			{
				configSaveStatus = "Delete failed!";
				configSaveStatusColor = Color.red;
				MelonLogger.Msg("[Config] Delete failed: " + ex.Message);
			}
		}
		GUI.enabled = true;
		GUI.backgroundColor = Color.white;
		num += 40;
		if (!string.IsNullOrEmpty(configSaveStatus))
		{
			GUI.color = configSaveStatusColor;
			GUI.Label(new Rect(num3, num, num2, 20f), configSaveStatus);
			GUI.color = Color.white;
		}
		num += 25;
	}

	private void StartRepair()
	{
		isRepairing = true;
		repairStep = 0;
		scrollAttempts = 0;
		stepTimer = Time.time;
	}

	private void StartAutoRepairFromDurability()
	{
		if (!noThrowRecoveryActive && !noThrowWaitingToRetry)
		{
			if (autoFarmActive)
			{
				farmPausedBySystem = true;
				farmBeforeCookPauseTime = Time.unscaledTime;
				ToggleAutoFarm();
			}
			isAutoRepairRunning = true;
			autoRepairUseCount = 0;
			autoRepairWaiting = false;
			StartRepair();
		}
	}

	private void ExecuteRepairStep()
	{
		if (Time.time < stepTimer)
		{
			return;
		}
		if (noThrowRecoveryActive || noThrowPositionDetected)
		{
			CloseInventory();
			isRepairing = false;
			isAutoRepairRunning = false;
			autoRepairWaiting = false;
			repairStep = 0;
			autoRepairUseCount = 0;
			return;
		}
		switch (repairStep)
		{
		case 0:
			if (OpenInventory())
			{
				repairStep = 1;
				stepTimer = Time.time + 0.5f;
			}
			else
			{
				FinishRepair();
			}
			break;
		case 1:
			if (IsRepairKitVisible())
			{
				repairStep = 2;
				stepTimer = Time.time + 0.2f;
			}
			else if (scrollAttempts < 30)
			{
				ForceScrollDown();
				scrollAttempts++;
				stepTimer = Time.time + 0.15f;
			}
			else
			{
				CloseInventory();
				FinishRepair();
			}
			break;
		case 2:
			if (ClickRepairKit())
			{
				repairStep = 3;
				stepTimer = Time.time + 0.5f;
			}
			else
			{
				CloseInventory();
				FinishRepair();
			}
			break;
		case 3:
			if (ClickUseButton())
			{
				autoRepairUseCount++;
				CloseInventory();
				repairStep = 4;
				stepTimer = Time.time + 1.5f;
			}
			else
			{
				CloseInventory();
				FinishRepair();
			}
			break;
		case 4:
			if (isAutoRepairRunning && autoRepairUseCount < 2)
			{
				repairStep = 5;
				autoRepairWaiting = true;
				autoRepairWaitTimer = Time.time + 17f;
				stepTimer = Time.time + 17f;
			}
			else
			{
				repairStep = 6;
				autoRepairWaiting = true;
				autoRepairWaitTimer = Time.time + 17f;
				stepTimer = Time.time + 17f;
			}
			break;
		case 5:
			autoRepairWaiting = false;
			scrollAttempts = 0;
			repairStep = 0;
			stepTimer = Time.time + 0.3f;
			break;
		case 6:
			autoRepairWaiting = false;
			FinishRepair();
			break;
		}
	}

	private void FinishRepair()
	{
		bool num = isAutoRepairRunning;
		isRepairing = false;
		repairStep = 0;
		isAutoRepairRunning = false;
		autoRepairWaiting = false;
		toolDurabilityDepleted = false;
		if (!num)
		{
			return;
		}
		OverridePlayerPosition = false;
		teleportFramesRemaining = 0;
		bool num2 = farmPausedBySystem;
		farmPausedBySystem = false;
		if (num2 && !autoFarmActive)
		{
			if (autoFarmCookActive && farmBeforeCookActive && farmBeforeCookPauseTime > 0f)
			{
				float num3 = Time.unscaledTime - farmBeforeCookPauseTime;
				farmBeforeCookStartTime += num3;
				farmBeforeCookPauseTime = 0f;
			}
			ToggleAutoFarm();
		}
	}

	private void ForceScrollDown()
	{
		GameObject gameObject = FindCachedObject(SCROLL_CONTENT_PATH);
		if (gameObject != null)
		{
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.y += 200f;
			gameObject.transform.localPosition = localPosition;
		}
	}

	private bool IsRepairKitVisible()
	{
		return TryGetActiveSpriteImage(REPAIR_KIT_SPRITE, out _);
	}

	private bool ClickRepairKit()
	{
		return TryClickActiveSpriteHierarchy(REPAIR_KIT_SPRITE);
	}

	private bool SimulateClick(GameObject target)
	{
		EventTrigger component = target.GetComponent<EventTrigger>();
		if (component != null && component.triggers.Count > 0)
		{
			PointerEventData arg = new PointerEventData(EventSystem.current);
			Il2CppSystem.Collections.Generic.List<EventTrigger.Entry>.Enumerator enumerator = component.triggers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				EventTrigger.Entry current = enumerator.Current;
				if (current.eventID == EventTriggerType.PointerClick || current.eventID == EventTriggerType.PointerDown)
				{
					current.callback.Invoke(arg);
					return true;
				}
			}
		}
		if (!ExecuteEvents.Execute(target, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler))
		{
			return ExecuteEvents.Execute(target, new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
		}
		return true;
	}

	private bool OpenInventory()
	{
		Button button = FindCachedComponent<Button>(BAG_BUTTON_PATH);
		if (button != null && button.interactable)
		{
			button.onClick.Invoke();
			return true;
		}
		return false;
	}

	private bool ClickUseButton()
	{
		Button button = FindCachedComponent<Button>(USE_BUTTON_PATH);
		if (button != null && button.interactable)
		{
			Text componentInChildren = button.GetComponentInChildren<Text>();
			if (componentInChildren != null && componentInChildren.text == "Use")
			{
				button.onClick.Invoke();
				return true;
			}
		}
		return false;
	}

	private void CloseInventory()
	{
		FindCachedComponent<Button>(CLOSE_BUTTON_PATH)?.onClick?.Invoke();
	}

	private bool IsCurrentFarmUsingEnergy()
	{
		if (!showAppleRadar && !showCustomRadar && !showOreRadar)
		{
			return showStoneRadar;
		}
		return true;
	}

	private void StartAutoEat()
	{
		if (selectedFoods.Count == 0)
		{
			showOutOfFoodPopup = true;
			outOfFoodPopupTimer = Time.unscaledTime + 5f;
			return;
		}
		eatStartedWithFarmActive = true;
		if (autoFarmActive)
		{
			farmPausedBySystem = true;
			farmBeforeCookPauseTime = Time.unscaledTime;
			ToggleAutoFarm();
		}
		isEating = true;
		eatStep = 0;
		eatScrollAttempts = 0;
		currentFoodIndex = 0;
		eatStepTimer = Time.time;
	}

	private void UpdateAutoSnow()
	{
		if (!autoSnowEnabled || Time.time < nextSnowClickTime)
		{
			return;
		}
		RefreshActiveImageCache();
		bool flag = false;
		Image[] array = cachedActiveImages;
		for (int j = 0; j < array.Length; j++)
		{
			Image item = array[j];
			if (!(item != null) || !(item.sprite != null) || !item.gameObject.activeInHierarchy || !item.sprite.name.Contains("ui_snowsculpture_btn_sculpt"))
			{
				continue;
			}
			Button componentInParent = item.GetComponentInParent<Button>();
			if (componentInParent != null && componentInParent.interactable)
			{
				componentInParent.onClick.Invoke();
				flag = true;
				continue;
			}
			Transform transform = item.transform;
			bool flag2 = false;
			for (int i = 0; i < 6; i++)
			{
				if (transform == null)
				{
					break;
				}
				if ((transform.name.Contains("SnowSculptureButtonWidget") || transform.GetComponent<Button>() != null || transform.GetComponent<EventTrigger>() != null) && SimulateClick(transform.gameObject))
				{
					flag = true;
					flag2 = true;
					break;
				}
				transform = transform.parent;
			}
			if (!flag2)
			{
				if (SimulateClick(item.gameObject))
				{
					flag = true;
				}
				else if (item.transform.parent != null && SimulateClick(item.transform.parent.gameObject))
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			nextSnowClickTime = Time.time + 0.1f;
		}
	}

	private void StartAutoEatStandalone()
	{
		if (selectedFoods.Count == 0)
		{
			showOutOfFoodPopup = true;
			outOfFoodPopupTimer = Time.unscaledTime + 5f;
			return;
		}
		isEating = true;
		eatStep = 0;
		eatScrollAttempts = 0;
		currentFoodIndex = 0;
		eatStepTimer = Time.time;
		savedGameSpeed = gameSpeed;
		eatStartedWithFarmActive = autoFarmActive;
	}

	private void StopAutoEat(bool resume)
	{
		isEating = false;
		eatStep = 0;
		if (!resume || !eatStartedWithFarmActive)
		{
			return;
		}
		OverridePlayerPosition = false;
		teleportFramesRemaining = 0;
		bool num = farmPausedBySystem;
		farmPausedBySystem = false;
		if (num && !autoFarmActive)
		{
			if (autoFarmCookActive && farmBeforeCookActive && farmBeforeCookPauseTime > 0f)
			{
				float num2 = Time.unscaledTime - farmBeforeCookPauseTime;
				farmBeforeCookStartTime += num2;
				farmBeforeCookPauseTime = 0f;
			}
			ToggleAutoFarm();
		}
	}

	private void ExecuteEatStep()
	{
		if (Time.time < eatStepTimer)
		{
			return;
		}
		switch (eatStep)
		{
		case 0:
			if (OpenInventory())
			{
				eatStep = 1;
				eatStepTimer = Time.time + 0.5f;
				eatScrollAttempts = 0;
			}
			else
			{
				CloseInventory();
				StopAutoEat(resume: true);
			}
			break;
		case 1:
		{
			if (currentFoodIndex >= selectedFoods.Count)
			{
				CloseInventory();
				showOutOfFoodPopup = true;
				outOfFoodPopupTimer = Time.unscaledTime + 5f;
				autoFarmActive = false;
				autoFarmEnabled = false;
				gameSpeed = 1f;
				farmState = AutoFarmState.Idle;
				autoFarmStatus = "READY";
				StopAutoEat(resume: false);
				break;
			}
			string spriteName = selectedFoods[currentFoodIndex];
			if (IsFoodItemVisible(spriteName))
			{
				eatStep = 2;
				eatStepTimer = Time.time + 0.2f;
			}
			else if (eatScrollAttempts < 30)
			{
				ForceScrollDown();
				eatScrollAttempts++;
				eatStepTimer = Time.time + 0.15f;
			}
			else
			{
				currentFoodIndex++;
				eatScrollAttempts = 0;
				ResetScrollPosition();
				eatStepTimer = Time.time + 0.2f;
			}
			break;
		}
		case 2:
		{
			string spriteName2 = selectedFoods[currentFoodIndex];
			if (ClickFoodItem(spriteName2))
			{
				eatStep = 3;
				eatStepTimer = Time.time + 0.5f;
				break;
			}
			currentFoodIndex++;
			eatScrollAttempts = 0;
			ResetScrollPosition();
			eatStep = 1;
			eatStepTimer = Time.time + 0.2f;
			break;
		}
		case 3:
			if (ClickEatButton())
			{
				eatStep = 4;
				eatStepTimer = Time.time + 0.5f;
			}
			else
			{
				CloseInventory();
				StopAutoEat(resume: true);
			}
			break;
		case 4:
		{
			if (TryReadEnergy(out var current, out var max))
			{
				currentEnergy = current;
				maxEnergy = max;
			}
			if (currentEnergy >= 100)
			{
				eatStep = 5;
				eatStepTimer = Time.time + 0.3f;
				break;
			}
			eatScrollAttempts = 0;
			ResetScrollPosition();
			eatStep = 1;
			eatStepTimer = Time.time + 0.3f;
			break;
		}
		case 5:
			CloseInventory();
			StopAutoEat(resume: true);
			break;
		}
	}

	private bool IsFoodItemVisible(string spriteName)
	{
		return TryGetActiveSpriteImage(spriteName, out _);
	}

	private bool ClickFoodItem(string spriteName)
	{
		return TryClickActiveSpriteHierarchy(spriteName);
	}

	private bool ClickEatButton()
	{
		Button button = FindCachedComponent<Button>(USE_BUTTON_PATH);
		if (button != null && button.interactable)
		{
			Text componentInChildren = button.GetComponentInChildren<Text>();
			if (componentInChildren != null && componentInChildren.text == "Eat")
			{
				button.onClick.Invoke();
				return true;
			}
		}
		return false;
	}

	private void ResetScrollPosition()
	{
		GameObject gameObject = FindCachedObject(SCROLL_CONTENT_PATH);
		if (gameObject != null)
		{
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.y = 0f;
			gameObject.transform.localPosition = localPosition;
		}
	}

	private void CheckToolDurabilityToast()
	{
		if (Time.unscaledTime < nextToolToastCheckTime)
		{
			return;
		}
		nextToolToastCheckTime = Time.unscaledTime + ToolToastPollInterval;
		bool flag = false;
		bool flag2 = false;
		GameObject gameObject = FindCachedObject(TOAST_PANEL_PATH);
		if (gameObject != null)
		{
			int childCount = gameObject.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = gameObject.transform.GetChild(i);
				if (child == null || !child.gameObject.activeInHierarchy)
				{
					continue;
				}
				Transform transform = child.Find("AniRoot@ani/root_visible@go/root_visible/value@txt");
				if (transform == null || !transform.gameObject.activeInHierarchy)
				{
					continue;
				}
				foreach (Component component in transform.gameObject.GetComponents<Component>())
				{
					if (component == null)
					{
						continue;
					}
					Il2CppSystem.Type il2CppType = component.GetIl2CppType();
					if (il2CppType.Name != "XDText")
					{
						continue;
					}
					Il2CppSystem.Reflection.PropertyInfo property = il2CppType.GetProperty("text");
					if (!(property == null))
					{
						string obj = property.GetValue(component)?.ToString() ?? "";
						if (obj.Contains("Tool durability depleted"))
						{
							flag = true;
						}
						if (obj.Contains("No available throwing position"))
						{
							flag2 = true;
						}
					}
					break;
				}
			}
		}
		if (flag && !toolDurabilityWasActive)
		{
			toolDurabilityDepleted = true;
		}
		if (flag2 && !noThrowPositionWasActive)
		{
			noThrowPositionDetected = true;
			noThrowRecoveryActive = true;
			noThrowRecoveryStartTime = Time.unscaledTime;
			noThrowRecoveryKeyIndex = 0;
			if (isRepairing || isAutoRepairRunning)
			{
				CloseInventory();
				isRepairing = false;
				isAutoRepairRunning = false;
				autoRepairWaiting = false;
				repairStep = 0;
				autoRepairUseCount = 0;
			}
		}
		toolDurabilityWasActive = flag;
		noThrowPositionWasActive = flag2;
	}

	private bool TryReadEnergy(out int current, out int max)
	{
		current = -1;
		max = -1;
		GameObject gameObject = FindCachedObject(ENERGY_TEXT_PATH);
		if (gameObject != cachedEnergyTextObj)
		{
			cachedEnergyTextObj = gameObject;
			cachedEnergyTextComponent = null;
			cachedEnergyTextProperty = null;
		}
		if (cachedEnergyTextObj == null)
		{
			return false;
		}
		if (!TryReadXdTextValue(cachedEnergyTextObj, ref cachedEnergyTextComponent, ref cachedEnergyTextProperty, out var value))
		{
			return false;
		}
		return TryParseEnergyText(value, out current, out max);
	}

	private void ApplyOverlapBypassPatch()
	{
		try
		{
			System.Type type = null;
			System.Reflection.Assembly[] assemblies = System.AppDomain.CurrentDomain.GetAssemblies();
			foreach (System.Reflection.Assembly assembly in assemblies)
			{
				type = assembly.GetType("XDT.Physics.PhysicsManager") ?? assembly.GetType("Il2CppXDT.Physics.PhysicsManager");
				if (type != null)
				{
					break;
				}
			}
			if (type == null)
			{
				return;
			}
			HarmonyMethod prefix = new HarmonyMethod(typeof(OverlapBypassPatch).GetMethod("BlockOverlapQuery"));
			int num = 0;
			System.Reflection.MethodInfo[] methods = type.GetMethods();
			foreach (System.Reflection.MethodInfo methodInfo in methods)
			{
				if (!(methodInfo.Name != "OverlapBoxNonAlloc") || !(methodInfo.Name != "OverlapSphereNonAlloc"))
				{
					harmonyInstance.Patch(methodInfo, prefix);
					num++;
				}
			}
			overlapBypassPatched = true;
		}
		catch (System.Exception)
		{
		}
	}

	private void SetHomePosition()
	{
		GameObject player = GetPlayer();
		if (!(player == null))
		{
			homePosition = player.transform.position;
			homePositionSet = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral("[HOME] Home position set to: ");
			defaultInterpolatedStringHandler.AppendFormatted(homePosition);
		}
	}

	private void TeleportToHome()
	{
		if (homePositionSet)
		{
			TeleportToLocation(homePosition);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler.AppendLiteral("[HOME] Teleported to home: ");
			defaultInterpolatedStringHandler.AppendFormatted(homePosition);
		}
	}

	private void RotateCameraAroundPlayer(float degrees = 180f)
	{
		GameObject player = GetPlayer();
		GameObject mainCameraObj = GetMainCameraObj();
		if (!(player == null) && !(mainCameraObj == null))
		{
			Vector3 position = player.transform.position;
			Vector3 vector = mainCameraObj.transform.position - position;
			float f = degrees * Mathf.Deg2Rad;
			float x = vector.x * Mathf.Cos(f) - vector.z * Mathf.Sin(f);
			float z = vector.x * Mathf.Sin(f) + vector.z * Mathf.Cos(f);
			Vector3 vector2 = new Vector3(x, vector.y, z);
			Vector3 vector3 = position + vector2;
			Vector3 vector4 = position - vector3;
			if (vector4 != Vector3.zero)
			{
				CameraOverrideRot = Quaternion.LookRotation(vector4);
			}
			CameraOverridePos = vector3;
			OverrideCameraPosition = true;
			cameraOverrideFramesRemaining = 60;
		}
	}

	private bool IsBubbleLocation(Vector3 targetPos)
	{
		if (!isRadarActive || radarContainer == null)
		{
			return false;
		}
		float num = 5f * 5f;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if (child != null && child.gameObject != null)
			{
				string name = child.gameObject.name;
				if ((name.Contains("Bubble") || name.Contains("bubble")) && (child.position - targetPos).sqrMagnitude < num)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsTreeNode(Vector3 targetPos)
	{
		if (!isRadarActive || radarContainer == null)
		{
			return false;
		}
		float num = 1f;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if (!(child == null))
			{
				TextMesh componentInChildren = child.gameObject.GetComponentInChildren<TextMesh>();
				if (componentInChildren != null && (componentInChildren.text.Contains("Apple") || componentInChildren.text.Contains("Mandarin")) && (child.position - targetPos).sqrMagnitude < num)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsOreNode(Vector3 targetPos)
	{
		Vector3[] array = orePositions;
		float num = 1f;
		for (int i = 0; i < array.Length; i++)
		{
			if ((array[i] - targetPos).sqrMagnitude < num)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsStoneNode(Vector3 targetPos)
	{
		Vector3[] array = stonePositions;
		float num = 1f;
		for (int i = 0; i < array.Length; i++)
		{
			if ((array[i] - targetPos).sqrMagnitude < num)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsInsectNode(Vector3 targetPos)
	{
		if (!isRadarActive || radarContainer == null)
		{
			return false;
		}
		float num = 1f;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if (!(child == null))
			{
				TextMesh componentInChildren = child.gameObject.GetComponentInChildren<TextMesh>();
				if (componentInChildren != null && componentInChildren.text.Contains("Insect") && (child.position - targetPos).sqrMagnitude < num)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void TeleportToLocation(Vector3 targetPos)
	{
		GameObject player = GetPlayer();
		if (!(player == null))
		{
			try
			{
				Vector3 position = player.transform.position;
				previousTeleportPosition = position;
			}
			catch (System.Exception)
			{
			}
			_ = player.transform.position;
			OverridePosition = targetPos;
			OverridePlayerPosition = true;
			CharacterController component = player.GetComponent<CharacterController>();
			if (component != null)
			{
				component.enabled = false;
			}
			player.transform.position = targetPos;
			if (component != null)
			{
				component.enabled = true;
			}
			teleportFramesRemaining = 30;
		}
	}

	private Camera GetMainCamera()
	{
		if (cachedMainCamera == null || !cachedMainCamera.isActiveAndEnabled)
		{
			cachedMainCamera = Camera.main;
		}
		return cachedMainCamera;
	}

	public GameObject GetPlayer()
	{
		if (cachedPlayer == null)
		{
			cachedPlayer = FindCachedObject(PLAYER_PATH) ?? FindCachedObject(LOCAL_PLAYER_PATH);
		}
		return cachedPlayer;
	}

	private CanvasRenderer GetTargetCanvasRenderer()
	{
		if (cachedCanvasRenderer == null)
		{
			GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/TEST_INDEX");
			if (gameObject != null)
			{
				cachedCanvasRenderer = gameObject.GetComponent<CanvasRenderer>();
			}
		}
		return cachedCanvasRenderer;
	}

	private CanvasRenderer GetTargetCanvasRenderer2()
	{
		if (cachedCanvasRenderer2 == null)
		{
			GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Popup/PersonalInformationPanel(Clone)/AniRoot@queueanimation/information@t/PersonalInformationWidget_delvelopment(Clone)/AniRoot@queueanimation/information@go/bg/id@go@img/id@txt");
			if (gameObject != null)
			{
				cachedCanvasRenderer2 = gameObject.GetComponent<CanvasRenderer>();
			}
		}
		return cachedCanvasRenderer2;
	}

	private CanvasRenderer GetTargetCanvasRenderer3()
	{
		if (cachedCanvasRenderer3 == null)
		{
			GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Popup/PersonalInformationPanel(Clone)/AniRoot@queueanimation/information@t/PersonalInformationWidget_delvelopment(Clone)/AniRoot@queueanimation/information@go/bg@img/inforrmation/display/name@go/name@txt");
			if (gameObject != null)
			{
				cachedCanvasRenderer3 = gameObject.GetComponent<CanvasRenderer>();
			}
		}
		return cachedCanvasRenderer3;
	}

	private void SetCullUI(bool state)
	{
		float unscaledTime = Time.unscaledTime;
		if (lastCullUiState.HasValue && lastCullUiState.Value == state && unscaledTime < nextCullUiRefreshTime)
		{
			return;
		}
		lastCullUiState = state;
		nextCullUiRefreshTime = unscaledTime + CullUiRefreshInterval;
		CanvasRenderer targetCanvasRenderer = GetTargetCanvasRenderer();
		CanvasRenderer targetCanvasRenderer2 = GetTargetCanvasRenderer2();
		CanvasRenderer targetCanvasRenderer3 = GetTargetCanvasRenderer3();
		if (targetCanvasRenderer != null)
		{
			targetCanvasRenderer.cull = state;
		}
		if (targetCanvasRenderer2 != null)
		{
			targetCanvasRenderer2.cull = state;
		}
		if (targetCanvasRenderer3 != null)
		{
			targetCanvasRenderer3.cull = state;
		}
	}

	private GameObject GetMainCameraObj()
	{
		if (cachedMainCameraObj == null)
		{
			cachedMainCameraObj = FindCachedObject(MAIN_CAMERA_PATH);
		}
		return cachedMainCameraObj;
	}

	private GameObject GetInteractionButton()
	{
		if (cachedInteractionButton == null)
		{
			cachedInteractionButton = FindCachedObject(INTERACTION_BUTTON_PATH);
		}
		return cachedInteractionButton;
	}

	private Material GetXRayMaterial()
	{
		if (cachedXRayMaterial == null)
		{
			cachedXRayMaterial = new Material(Shader.Find("Hidden/Internal-Colored"));
			cachedXRayMaterial.SetInt("_ZTest", 0);
		}
		return cachedXRayMaterial;
	}

	private Material GetBgMaterial()
	{
		if (cachedBgMaterial == null)
		{
			cachedBgMaterial = new Material(Shader.Find("Hidden/Internal-Colored"));
			cachedBgMaterial.SetInt("_ZTest", 0);
			cachedBgMaterial.SetInt("_SrcBlend", 5);
			cachedBgMaterial.SetInt("_DstBlend", 10);
			cachedBgMaterial.SetInt("_ZWrite", 0);
		}
		return cachedBgMaterial;
	}
}

