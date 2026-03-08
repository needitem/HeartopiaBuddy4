using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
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
}

