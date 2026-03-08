using StringComparison = System.StringComparison;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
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
				GUI.Label(new Rect(20f, num, 260f, 40f), "[Warn] Fish toggle should not be\nused for Auto Farm", gUIStyle);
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
					GUI.Label(new Rect(20f, num, 260f, 30f), "[Warn] No radar toggles selected", gUIStyle);
				}
			}
			else
			{
				GUI.Label(new Rect(20f, num, 260f, 30f), "[Warn] No radar toggles selected", gUIStyle);
			}
		}
		else if (autoFarmStatus == "NO_TOGGLES_ERROR")
		{
			gUIStyle.normal.textColor = Color.red;
			if (Time.unscaledTime < noTogglesFlashEndTime)
			{
				if ((int)(Time.unscaledTime * 6f) % 2 == 0)
				{
					GUI.Label(new Rect(20f, num, 260f, 40f), "[Warn] No radar toggles selected\nAuto Farm disabled...", gUIStyle);
				}
			}
			else
			{
				GUI.Label(new Rect(20f, num, 260f, 40f), "[Warn] No radar toggles selected\nAuto Farm disabled...", gUIStyle);
			}
		}
		else if (autoFarmStatus == "CONFIRM_SETTINGS_ERROR")
		{
			gUIStyle.normal.textColor = Color.red;
			if (Time.unscaledTime < noTogglesFlashEndTime)
			{
				if ((int)(Time.unscaledTime * 6f) % 2 == 0)
				{
					GUI.Label(new Rect(20f, num, 260f, 40f), "[Warn] Confirm Auto Farm Settings Below!", gUIStyle);
				}
			}
			else
			{
				GUI.Label(new Rect(20f, num, 260f, 40f), "[Warn] Confirm Auto Farm Settings Below!", gUIStyle);
			}
		}
		else if (!autoFarmActive && (autoFarmStatus == "READY" || autoFarmStatus == "Idle" || autoFarmStatus == "NO_TOGGLES"))
		{
			gUIStyle.normal.textColor = Color.green;
			GUI.Label(new Rect(20f, num, 260f, 30f), "[OK] Ready", gUIStyle);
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
				GUI.Label(new Rect(20f, (float)num + 25f, 260f, 30f), "[Warn] Camera stuck, attempting fix!", cachedWarningStyle);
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
		GUI.Label(new Rect(20f, num, 260f, 180f), "Auto Farm will:\n- Enable Auto Collect (berries/mushrooms/truffle only)\n- Set GameSpeed to x5.0\n- Teleport to closest node\n- Rotate camera if node is not found\n- Only farm toggled node types\n- Skip nodes on cooldown\n- Move to the next area when no nodes are left");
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
					GUI.Label(new Rect(30f, num, 230f, 40f), "[Warn] Fish toggle should not be\nused for Auto Farm/Cook");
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
		autoCropFarmEnabled = false;
		standaloneAutoEatEnabled = false;
		autoEatEnabled = false;
		autoRepairOnDurability = false;
		autoRepairOnDurabilityFarm = false;
		farmSettingsConfirmed = false;
		ResetAutoCropFarmRuntime(preserveEnabled: false);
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
		DrawAutoCropFarmSection(ref num);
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
					RuntimeCollectableKind runtimeCollectableKind = GetRuntimeCollectableKindAtPosition(lastNodePosition, 3f, requireTree: true);
					bool flag15 = runtimeCollectableKind == RuntimeCollectableKind.Apple;
					bool flag16 = runtimeCollectableKind == RuntimeCollectableKind.Mandarin;
					bool flag17 = (flag15 && appleIncludeTimer) || (flag16 && mandarinIncludeTimer);
					treeClicksRequired = (flag17 ? 4 : 1);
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
						TryMarkRuntimeCollectableCollectedAt(lastNodePosition, 3f, requireTree: true);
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
}

