using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using MelonLoader;
using UnityEngine;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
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
		if (GUI.Button(new Rect(num3, num, num2, 35f), "Hotkey Manager"))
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
		if (GUI.Button(new Rect(num3, num, num2, 35f), "Dump Farm Scene Objects"))
		{
			DumpFarmSceneObjects();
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
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
			gUIStyle.wordWrap = true;
			float num8 = Mathf.Max(20f, gUIStyle.CalcHeight(new GUIContent(configSaveStatus), num2));
			GUI.Label(new Rect(num3, num, num2, num8), configSaveStatus, gUIStyle);
			GUI.color = Color.white;
			num += Mathf.CeilToInt(num8) + 5;
		}
		else
		{
			num += 25;
		}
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
}

