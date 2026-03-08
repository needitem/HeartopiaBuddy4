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

public partial class HeartopiaComplete : MelonMod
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

	private Button lastBlueberryButton;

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
		"windowResizeDragStartH", "previousSelectedTab", "tabWindowHeights", "treeClickCount", "treeClickTimer", "autoCropPlantScrollAttempts", "autoCropPlantStateEnteredAt"
	};

	private static readonly HashSet<string> stringFieldWhitelist = new HashSet<string>
	{
		"autoFarmDurationHours", "autoFarmDurationMinutes", "autoFarmDurationSeconds", "autoFarmCookMasterHours", "autoFarmCookMasterMinutes", "autoFarmCookMasterSeconds", "farmBeforeCookHours", "farmBeforeCookMinutes", "farmBeforeCookSeconds", "bagSelectedID",
		"selectedConfigName", "manualPosXStr", "manualPosYStr", "manualPosZStr", "manualStepStr", "configNewName", "teleportAddName", "autoCropSeedSprite"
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

}

