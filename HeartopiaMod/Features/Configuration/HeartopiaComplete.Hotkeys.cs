using UnityEngine;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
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
			GUI.Box(new Rect(8f, num5, width - 16f, 32f), "Press a key to bind: " + text + "   (ESC = cancel)", gUIStyle);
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
		if (GUI.Button(new Rect(width - 62f, 3f, 58f, 20f), "Close"))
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
}

