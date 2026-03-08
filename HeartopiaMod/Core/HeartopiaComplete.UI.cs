using UnityEngine;

using System;
using System.IO;
using HarmonyLib;
using MelonLoader;
using UnityEngine.EventSystems;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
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
				MelonLogger.Msg("[OK] Successfully patched CharacterController.Move!");
			}
			else
			{
				MelonLogger.Warning($"Failed to find methods - ccMove: {method != null}, prefix: {method2 != null}");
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
				MelonLogger.Msg("[OK] Successfully patched Transform.position setter!");
			}
			else
			{
				MelonLogger.Warning($"Failed to find methods - setPos: {setMethod != null}, prefix: {method3 != null}");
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
				MelonLogger.Msg("[OK] Successfully patched Transform.rotation setter!");
			}
			else
			{
				MelonLogger.Warning($"Failed to find rotation methods - setRot: {setMethod2 != null}, prefix: {method4 != null}");
			}
		}
		catch (System.Exception)
		{
		}
		try
		{
			harmonyInstance.PatchAll(typeof(EventSystem_Patch));
			MelonLogger.Msg("[OK] Successfully patched EventSystem for click-through prevention!");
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
		RefreshVisibleCropTrackEntries();
		RefreshOwnedFieldEntries();
		UpdateAutoCropFarmLogic();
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
					MelonLogger.Msg("[POSITION CHANGED] From " + lastKnownPosition + " to " + position);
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
}

