using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using StringComparison = System.StringComparison;
using Il2CppSystem.Reflection;
using MelonLoader;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
	private enum AutoCropFarmState
	{
		Idle,
		Scanning,
		WaitingForInteraction,
		Acting,
		Cooldown,
		Blocked
	}

	private enum CropFarmActionKind
	{
		None,
		Harvest,
		Weed,
		Water,
		Plant
	}

	private enum AutoCropPlantBagState
	{
		Idle,
		OpeningInventory,
		SearchingSeed,
		SelectingSeed,
		ClickingUse,
		WaitingEquip
	}

	private sealed class CropTrackEntry
	{
		public string RootPath = "";

		public string IconSprite = "";

		public string ValueText = "";

		public string TimeText = "";

		public string DebugText = "";
	}

	private sealed class OwnedFieldEntry
	{
		public uint HomeNetId;

		public uint OwnerId;

		public int FieldId;

		public Vector3 Position;

		public bool IsActive;

		public bool IsLoaded;

		public bool HasPosition;
	}

	private const string CropTrackingRootKeyword = "/tracking_crop_cd_text@list/CommonIconForCropText(Clone)";

	private const string CropTrackValueChildPath = "root_visible@go/layout@go/value@txt";

	private const string CropTrackTimeChildPath = "root_visible@go/layout@go/time@txt";

	private const string CropTrackIconChildPath = "root_visible@go/icon@img@btn";

	private const string CropTrackDebugChildPath = "root_visible@go/debug@txt";

	private const string DialogueExitButtonPath = "GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/exit@btn@go";

	private const string AlertPanelPath = "GameApp/startup_root(Clone)/XDUIRoot/Popup/AlertPanel(Clone)";

	private const string MainJoyIconRelativePath = "Joy@ani/joyAniRoot@ani/Icon";

	private const string MainJoyClickRelativePath = "Joy@ani/stick@frame";

	private const double CropFarmUpdateInterval = 0.25;

	private const double CropFarmActionCooldown = 0.6;

	private const double CropFarmUnknownSpriteLogInterval = 5.0;

	private const double CropTrackScanInterval = 0.35;

	private const double OwnedFieldScanInterval = 2.0;

	private bool autoCropFarmEnabled;

	private bool autoCropHarvestEnabled = true;

	private bool autoCropWeedEnabled = true;

	private bool autoCropWaterEnabled = true;

	private bool autoCropPlantEnabled;

	private string autoCropSeedSprite = "";

	private string autoCropFarmStatus = "Disabled";

	private string autoCropLastInteractionSprite = "";

	private AutoCropFarmState autoCropFarmState;

	private CropFarmActionKind autoCropCurrentAction;

	private double nextCropFarmUpdateTime;

	private double nextCropFarmUnknownSpriteLogTime;

	private readonly List<CropTrackEntry> autoCropTrackEntries = new List<CropTrackEntry>(8);

	private readonly Dictionary<GameObject, Component> autoCropTextComponents = new Dictionary<GameObject, Component>();

	private readonly Dictionary<GameObject, PropertyInfo> autoCropTextProperties = new Dictionary<GameObject, PropertyInfo>();

	private AutoCropPlantBagState autoCropPlantBagState;

	private int autoCropPlantScrollAttempts;

	private double autoCropPlantNextStepTime;

	private float autoCropPlantStateEnteredAt;

	private double nextCropTrackScanTime;

	private GUIStyle autoCropTrackStyle;

	private readonly List<OwnedFieldEntry> ownedFieldEntries = new List<OwnedFieldEntry>(8);

	private double nextOwnedFieldScanTime;

	private string ownedFieldStatus = "Not scanned";

	private GUIStyle ownedFieldStyle;

	private string ownedFieldLastLoggedStatus = "";

	private void DrawAutoCropFarmSection(ref int num)
	{
		bool flag = autoCropFarmEnabled;
		GUI.backgroundColor = (autoCropFarmEnabled ? Color.green : Color.white);
		autoCropFarmEnabled = GUI.Toggle(new Rect(20f, num, 260f, 25f), autoCropFarmEnabled, "Auto Crop Farm (WIP)");
		GUI.backgroundColor = Color.white;
		if (!flag && autoCropFarmEnabled)
		{
			ResetAutoCropFarmRuntime();
			autoCropFarmStatus = "Scanning crop trackers...";
		}
		else if (flag && !autoCropFarmEnabled)
		{
			ResetAutoCropFarmRuntime(preserveEnabled: false);
		}
		num += 28;
		if (!autoCropFarmEnabled)
		{
			DrawVisibleCropTrackSection(ref num);
			num += 4;
			return;
		}
		GUI.DrawTexture(new Rect(28f, (float)num - 18f, 1f, 28f), GetLineTexture());
		GUI.DrawTexture(new Rect(28f, (float)num + 9f, 12f, 1f), GetLineTexture());
		autoCropHarvestEnabled = GUI.Toggle(new Rect(30f, num, 250f, 22f), autoCropHarvestEnabled, "  Harvest");
		num += 24;
		GUI.DrawTexture(new Rect(28f, (float)num - 18f, 1f, 28f), GetLineTexture());
		GUI.DrawTexture(new Rect(28f, (float)num + 9f, 12f, 1f), GetLineTexture());
		autoCropWeedEnabled = GUI.Toggle(new Rect(30f, num, 250f, 22f), autoCropWeedEnabled, "  Weed");
		num += 24;
		GUI.DrawTexture(new Rect(28f, (float)num - 18f, 1f, 28f), GetLineTexture());
		GUI.DrawTexture(new Rect(28f, (float)num + 9f, 12f, 1f), GetLineTexture());
		autoCropWaterEnabled = GUI.Toggle(new Rect(30f, num, 250f, 22f), autoCropWaterEnabled, "  Water");
		num += 24;
		GUI.DrawTexture(new Rect(28f, (float)num - 18f, 1f, 28f), GetLineTexture());
		GUI.DrawTexture(new Rect(28f, (float)num + 9f, 12f, 1f), GetLineTexture());
		autoCropPlantEnabled = GUI.Toggle(new Rect(30f, num, 250f, 22f), autoCropPlantEnabled, "  Plant (BuildWorld WIP)");
		num += 28;
		string text = string.IsNullOrEmpty(autoCropSeedSprite) ? "No seed selected" : autoCropSeedSprite.Replace("ui_item_normal_p_", "").Replace("ui_item_normal_", "").ToUpper();
		GUI.Label(new Rect(30f, num, 240f, 20f), "Seed: " + text);
		num += 22;
		if (!string.IsNullOrEmpty(bagSelectedID))
		{
			GUI.backgroundColor = Color.cyan;
			if (GUI.Button(new Rect(30f, num, 170f, 24f), "Use Bag Selected Seed"))
			{
				autoCropSeedSprite = bagSelectedID;
				ResetAutoCropPlantState();
				autoCropFarmStatus = "Selected seed: " + NormalizeCropSpriteName(autoCropSeedSprite);
			}
			GUI.backgroundColor = Color.white;
		}
		if (!string.IsNullOrEmpty(autoCropSeedSprite))
		{
			GUI.backgroundColor = Color.red;
			if (GUI.Button(new Rect(205f, num, 65f, 24f), "Clear"))
			{
				autoCropSeedSprite = "";
				ResetAutoCropPlantState();
				autoCropFarmStatus = "Cleared crop seed selection";
			}
			GUI.backgroundColor = Color.white;
		}
		num += 30;
		GUI.Label(new Rect(30f, num, 240f, 20f), "Status:");
		num += 20;
		GUI.color = GetCropFarmStateColor();
		GUI.Label(new Rect(30f, num, 240f, 34f), autoCropFarmStatus);
		GUI.color = Color.white;
		num += 36;
		if (!string.IsNullOrEmpty(autoCropLastInteractionSprite))
		{
			GUI.color = Color.cyan;
			GUI.Label(new Rect(30f, num, 240f, 34f), "Interaction sprite: " + autoCropLastInteractionSprite);
			GUI.color = Color.white;
			num += 36;
		}
		DrawVisibleCropTrackSection(ref num);
		DrawOwnedFieldSection(ref num);
		GUI.color = Color.gray;
		GUI.Label(new Rect(30f, num, 240f, 34f), "Current structure auto-runs only when the farm interaction sprite is recognizable.");
		GUI.color = Color.white;
		num += 38;
	}

	private void DrawVisibleCropTrackSection(ref int num)
	{
		GUI.Label(new Rect(30f, num, 240f, 20f), "Visible Crop State:");
		num += 20;
		if (autoCropTrackEntries.Count == 0)
		{
			GUI.color = Color.gray;
			GUI.Label(new Rect(30f, num, 240f, 20f), "No visible crop trackers");
			GUI.color = Color.white;
			num += 24;
			return;
		}
		if (autoCropTrackStyle == null)
		{
			autoCropTrackStyle = new GUIStyle(GUI.skin.label);
			autoCropTrackStyle.fontSize = 11;
			autoCropTrackStyle.wordWrap = true;
		}
		int num2 = Mathf.Min(autoCropTrackEntries.Count, 3);
		for (int i = 0; i < num2; i++)
		{
			GUI.color = Color.cyan;
			GUI.Label(new Rect(30f, num, 240f, 30f), (i + 1) + ". " + BuildCropTrackDisplayLine(autoCropTrackEntries[i]), autoCropTrackStyle);
			GUI.color = Color.white;
			num += 30;
		}
		if (autoCropTrackEntries.Count > num2)
		{
			GUI.color = Color.gray;
			GUI.Label(new Rect(30f, num, 240f, 20f), "+" + (autoCropTrackEntries.Count - num2) + " more crop tracker(s)");
			GUI.color = Color.white;
			num += 22;
		}
	}

	private void DrawOwnedFieldSection(ref int num)
	{
		RefreshOwnedFieldEntries();
		GUI.Label(new Rect(30f, num, 240f, 20f), "Owned Purchased Fields:");
		num += 20;
		if (ownedFieldStyle == null)
		{
			ownedFieldStyle = new GUIStyle(GUI.skin.label);
			ownedFieldStyle.fontSize = 11;
			ownedFieldStyle.wordWrap = true;
		}
		if (GUI.Button(new Rect(30f, num, 90f, 22f), "Refresh"))
		{
			RefreshOwnedFieldEntries(force: true);
		}
		GUI.color = Color.gray;
		GUI.Label(new Rect(125f, num, 145f, 36f), ownedFieldStatus, ownedFieldStyle);
		GUI.color = Color.white;
		num += 40;
		if (ownedFieldEntries.Count == 0)
		{
			GUI.color = Color.gray;
			GUI.Label(new Rect(30f, num, 240f, 20f), "No owned purchased fields detected");
			GUI.color = Color.white;
			num += 24;
			return;
		}
		int num2 = Mathf.Min(ownedFieldEntries.Count, 6);
		for (int i = 0; i < num2; i++)
		{
			GUI.color = Color.yellow;
			GUI.Label(new Rect(30f, num, 240f, 30f), BuildOwnedFieldDisplayLine(ownedFieldEntries[i]), ownedFieldStyle);
			GUI.color = Color.white;
			num += 30;
		}
		if (ownedFieldEntries.Count > num2)
		{
			GUI.color = Color.gray;
			GUI.Label(new Rect(30f, num, 240f, 20f), "+" + (ownedFieldEntries.Count - num2) + " more field(s)");
			GUI.color = Color.white;
			num += 22;
		}
	}

	private static string BuildOwnedFieldDisplayLine(OwnedFieldEntry entry)
	{
		string text = ((entry.FieldId > 0) ? entry.FieldId.ToString(CultureInfo.InvariantCulture) : "?");
		string text2 = (entry.HasPosition ? string.Format(CultureInfo.InvariantCulture, " | Pos {0:0.0},{1:0.0},{2:0.0}", entry.Position.x, entry.Position.y, entry.Position.z) : " | Pos n/a");
		string text3 = "";
		if (!entry.IsLoaded)
		{
			text3 = " | data-only";
		}
		else if (!entry.IsActive)
		{
			text3 = " | inactive";
		}
		return "FieldId " + text + " | HomeNet " + entry.HomeNetId.ToString(CultureInfo.InvariantCulture) + " | Owner " + entry.OwnerId.ToString(CultureInfo.InvariantCulture) + text2 + text3;
	}

	private string BuildCropTrackDisplayLine(CropTrackEntry entry)
	{
		List<string> list = new List<string>(4);
		string text = ExtractCropLabelFromSprite(entry.IconSprite);
		if (!string.IsNullOrEmpty(text))
		{
			list.Add("Crop " + text);
		}
		else if (!string.IsNullOrEmpty(entry.IconSprite))
		{
			list.Add("Icon " + NormalizeCropFieldText(entry.IconSprite));
		}
		string text2 = NormalizeCropFieldText(entry.DebugText);
		if (!string.IsNullOrEmpty(text2))
		{
			list.Add("Info " + text2);
		}
		string text3 = NormalizeCropFieldText(entry.ValueText);
		if (!string.IsNullOrEmpty(text3))
		{
			list.Add("Value " + text3);
		}
		string text4 = NormalizeCropFieldText(entry.TimeText);
		if (!string.IsNullOrEmpty(text4))
		{
			list.Add("ETA " + text4);
		}
		if (list.Count == 0)
		{
			return "Tracker ready";
		}
		return string.Join(" | ", list);
	}

	private static string NormalizeCropFieldText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "";
		}
		string text = value.Replace("\r", " ").Replace("\n", " | ").Trim();
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		if (IsMostlyAscii(text))
		{
			return text;
		}
		string text2 = ExtractAsciiAndNumericTokens(text);
		if (!string.IsNullOrEmpty(text2))
		{
			return text2;
		}
		return "";
	}

	private static bool IsMostlyAscii(string value)
	{
		int num = 0;
		int num2 = 0;
		foreach (char c in value)
		{
			if (!char.IsWhiteSpace(c))
			{
				num++;
				if (c <= '\u007f')
				{
					num2++;
				}
			}
		}
		if (num == 0)
		{
			return false;
		}
		return num2 * 100 / num >= 85;
	}

	private static string ExtractAsciiAndNumericTokens(string value)
	{
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		bool flag = false;
		foreach (char c in value)
		{
			if (char.IsLetterOrDigit(c) || c == ':' || c == '.' || c == '%' || c == '/' || c == '-' || c == '+' || c == '_' || c == '|' || c == '(' || c == ')')
			{
				stringBuilder.Append(c);
				flag = false;
			}
			else if (!flag)
			{
				stringBuilder.Append(' ');
				flag = true;
			}
		}
		return stringBuilder.ToString().Trim();
	}

	private static string ExtractCropLabelFromSprite(string spriteName)
	{
		string text = NormalizeCropSpriteName(spriteName);
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		text = text.ToLowerInvariant().Replace("ui_item_normal_p_", "").Replace("ui_item_normal_", "");
		string[] array = new string[5] { "croploot_", "cropseed_", "seedbag_", "plant_", "seed_" };
		foreach (string value in array)
		{
			int num = text.IndexOf(value, StringComparison.Ordinal);
			if (num >= 0)
			{
				text = text.Substring(num + value.Length);
				break;
			}
		}
		int num2 = text.IndexOf("_step", StringComparison.Ordinal);
		if (num2 >= 0)
		{
			text = text.Substring(0, num2);
		}
		num2 = text.IndexOf("_stage", StringComparison.Ordinal);
		if (num2 >= 0)
		{
			text = text.Substring(0, num2);
		}
		num2 = text.IndexOf("_icon", StringComparison.Ordinal);
		if (num2 >= 0)
		{
			text = text.Substring(0, num2);
		}
		text = text.Replace("loot", "");
		string[] array2 = text.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
		if (array2.Length == 0)
		{
			return "";
		}
		string text3 = array2[0];
		if ((text3 == "crop" || text3 == "seed" || text3 == "plant") && array2.Length > 1)
		{
			text3 = array2[1];
		}
		return string.IsNullOrWhiteSpace(text3) ? "" : text3.ToUpperInvariant();
	}

	private void RefreshVisibleCropTrackEntries(bool force = false)
	{
		if (!force && (double)Time.unscaledTime < nextCropTrackScanTime)
		{
			return;
		}
		nextCropTrackScanTime = Time.unscaledTime + CropTrackScanInterval;
		autoCropTrackEntries.Clear();
		TryCollectCropTrackEntries(autoCropTrackEntries);
	}

	private void RefreshOwnedFieldEntries(bool force = false)
	{
		if (!force && (double)Time.unscaledTime < nextOwnedFieldScanTime)
		{
			return;
		}
		nextOwnedFieldScanTime = Time.unscaledTime + OwnedFieldScanInterval;
		ownedFieldEntries.Clear();
		if (!TryCollectOwnedFieldEntries(ownedFieldEntries, out var status))
		{
			SetOwnedFieldStatus(status);
			return;
		}
		ownedFieldEntries.Sort((OwnedFieldEntry a, OwnedFieldEntry b) =>
		{
			int num = a.FieldId.CompareTo(b.FieldId);
			if (num != 0)
			{
				return num;
			}
			return a.HomeNetId.CompareTo(b.HomeNetId);
		});
		SetOwnedFieldStatus(status);
	}

	private bool TryCollectOwnedFieldEntries(List<OwnedFieldEntry> entries, out string status)
	{
		status = "No field data";
		uint? selfNetPlayerId = TryGetSelfNetPlayerId();
		List<OwnedFieldEntry> list = new List<OwnedFieldEntry>(8);
		List<OwnedFieldEntry> list2 = new List<OwnedFieldEntry>(8);
		List<OwnedFieldEntry> list3 = new List<OwnedFieldEntry>(8);
		List<OwnedFieldEntry> list4 = new List<OwnedFieldEntry>(8);
		List<OwnedFieldEntry> list5 = new List<OwnedFieldEntry>(8);
		List<OwnedFieldEntry> list6 = new List<OwnedFieldEntry>(8);
		Dictionary<uint, OwnedFieldEntry> dictionary = new Dictionary<uint, OwnedFieldEntry>();
		bool flag = TryCollectOwnedFieldEntriesFromHomelandSystem(list3, list4, dictionary, selfNetPlayerId, out var rawHomelandCount);
		bool flag2 = TryCollectOwnedFieldEntriesFromFieldSystem(list5, list6, dictionary, selfNetPlayerId, out var rawLoadedFieldCount);
		bool flag3 = TryCollectOwnedFieldEntriesFromCurrentData(list, list2, dictionary, selfNetPlayerId, out var rawCurrentDataCount);
		MergeOwnedFieldEntries(entries, list);
		MergeOwnedFieldEntries(entries, list3);
		MergeOwnedFieldEntries(entries, list5);
		if (entries.Count > 0)
		{
			status = BuildOwnedFieldStatus("Found " + entries.Count + " field(s)", selfNetPlayerId, rawCurrentDataCount, rawHomelandCount, rawLoadedFieldCount);
			return true;
		}
		if (list2.Count > 0)
		{
			MergeOwnedFieldEntries(entries, list2);
			status = BuildOwnedFieldStatus("No owner match; raw purchased data", selfNetPlayerId, rawCurrentDataCount, rawHomelandCount, rawLoadedFieldCount);
			return true;
		}
		if (list4.Count > 0)
		{
			MergeOwnedFieldEntries(entries, list4);
			status = BuildOwnedFieldStatus("No owner match; loaded homelands", selfNetPlayerId, rawCurrentDataCount, rawHomelandCount, rawLoadedFieldCount);
			return true;
		}
		if (list6.Count > 0)
		{
			MergeOwnedFieldEntries(entries, list6);
			status = BuildOwnedFieldStatus("No owner match; loaded fields", selfNetPlayerId, rawCurrentDataCount, rawHomelandCount, rawLoadedFieldCount);
			return true;
		}
		if (!flag3 && !flag && !flag2)
		{
			status = BuildOwnedFieldStatus("Purchased field sources unavailable", selfNetPlayerId, rawCurrentDataCount, rawHomelandCount, rawLoadedFieldCount);
			return false;
		}
		status = BuildOwnedFieldStatus(selfNetPlayerId.HasValue ? "No owned purchased fields loaded" : "Self player id unavailable", selfNetPlayerId, rawCurrentDataCount, rawHomelandCount, rawLoadedFieldCount);
		return false;
	}

	private bool TryCollectOwnedFieldEntriesFromCurrentData(List<OwnedFieldEntry> filteredEntries, List<OwnedFieldEntry> allEntries, Dictionary<uint, OwnedFieldEntry> loadedEntriesByHomeNet, uint? selfNetPlayerId, out int rawCount)
	{
		rawCount = 0;
		if (!TryGetCurrentLevelData(out var currentLevelData))
		{
			return false;
		}
		Type type = RuntimeTypeResolver.Find("XDTDataAndProtocol.ComponentsData.PrivateHomeComponentData") ?? FindRuntimeTypeByName("PrivateHomeComponentData");
		Type type2 = RuntimeTypeResolver.Find("EcsClient.XDT.Scene.Shared.Data.SharedData.EntityData") ?? FindRuntimeTypeByName("EntityData");
		if (type == null || type2 == null)
		{
			return false;
		}
		System.Reflection.MethodInfo method = null;
		System.Reflection.MethodInfo[] methods = currentLevelData.GetType().GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
		foreach (System.Reflection.MethodInfo methodInfo in methods)
		{
			if (methodInfo.IsGenericMethodDefinition && string.Equals(methodInfo.Name, "GetAllEntityData", StringComparison.Ordinal) && methodInfo.GetParameters().Length == 1)
			{
				method = methodInfo;
				break;
			}
		}
		if (method == null)
		{
			return false;
		}
		IList list = null;
		try
		{
			list = Activator.CreateInstance(typeof(List<>).MakeGenericType(type2)) as IList;
		}
		catch
		{
		}
		if (list == null)
		{
			return false;
		}
		try
		{
			rawCount = TryConvertToInt32(method.MakeGenericMethod(type).Invoke(currentLevelData, new object[1] { list }));
		}
		catch
		{
			return false;
		}
		foreach (object item in list)
		{
			object memberValue = TryReadMemberValue(item, "entityId");
			uint num = TryConvertToUInt32(TryReadMemberValue(memberValue, "value"));
			if (num == 0)
			{
				num = TryConvertToUInt32(TryReadMemberValue(item, "field"));
			}
			if (num == 0 || !TryGetPrivateHomeComponentData(num, out var componentData))
			{
				continue;
			}
			OwnedFieldEntry ownedFieldEntry = BuildOwnedFieldEntryFromPrivateHomeData(componentData, num, loadedEntriesByHomeNet);
			AddOwnedFieldEntry(allEntries, ownedFieldEntry);
			if (MatchesOwnedFieldFilter(selfNetPlayerId, ownedFieldEntry.OwnerId))
			{
				AddOwnedFieldEntry(filteredEntries, ownedFieldEntry);
			}
		}
		rawCount = Math.Max(rawCount, allEntries.Count);
		return true;
	}

	private bool TryCollectOwnedFieldEntriesFromHomelandSystem(List<OwnedFieldEntry> filteredEntries, List<OwnedFieldEntry> allEntries, Dictionary<uint, OwnedFieldEntry> loadedEntriesByHomeNet, uint? selfNetPlayerId, out int rawCount)
	{
		rawCount = 0;
		object homelandSystem = TryGetHomelandEntitySystem();
		if (homelandSystem == null)
		{
			return false;
		}
		object memberValue3 = TryReadMemberValue(homelandSystem, "AllHomelands") ?? TryReadMemberValue(homelandSystem, "_allHomelands");
		IEnumerable enumerable = memberValue3 as IEnumerable;
		if (enumerable == null)
		{
			return false;
		}
		foreach (object item in enumerable)
		{
			object value = TryReadMemberValue(item, "Value") ?? item;
			if (value == null)
			{
				continue;
			}
			rawCount++;
			object memberValue = TryReadMemberValue(value, "ComponentData");
			object memberValue2 = TryReadMemberValue(value, "fieldComponent");
			OwnedFieldEntry ownedFieldEntry = new OwnedFieldEntry();
			ownedFieldEntry.OwnerId = TryConvertToUInt32(TryReadMemberValue(value, "ownerNetId"));
			if (ownedFieldEntry.OwnerId == 0)
			{
				ownedFieldEntry.OwnerId = TryConvertToUInt32(TryReadMemberValue(memberValue, "ownerId"));
			}
			ownedFieldEntry.FieldId = TryConvertToInt32(TryReadMemberValue(memberValue, "fieldID"));
			ownedFieldEntry.HomeNetId = TryConvertToUInt32(TryReadMemberValue(memberValue2, "homeNetId"));
			if (ownedFieldEntry.HomeNetId == 0)
			{
				ownedFieldEntry.HomeNetId = TryConvertToUInt32(TryReadMemberValue(item, "Key"));
			}
			Vector3? componentPosition = TryGetComponentPosition(memberValue2) ?? TryGetComponentPosition(value);
			ownedFieldEntry.Position = componentPosition ?? Vector3.zero;
			ownedFieldEntry.HasPosition = componentPosition.HasValue;
			ownedFieldEntry.IsActive = TryConvertToBoolean(TryReadMemberValue(memberValue2, "FieldIsActive"), defaultValue: true);
			ownedFieldEntry.IsLoaded = true;
			RememberLoadedOwnedField(loadedEntriesByHomeNet, ownedFieldEntry);
			AddOwnedFieldEntry(allEntries, ownedFieldEntry);
			if (MatchesOwnedFieldFilter(selfNetPlayerId, ownedFieldEntry.OwnerId))
			{
				AddOwnedFieldEntry(filteredEntries, ownedFieldEntry);
			}
		}
		return true;
	}

	private bool TryCollectOwnedFieldEntriesFromFieldSystem(List<OwnedFieldEntry> filteredEntries, List<OwnedFieldEntry> allEntries, Dictionary<uint, OwnedFieldEntry> loadedEntriesByHomeNet, uint? selfNetPlayerId, out int rawCount)
	{
		rawCount = 0;
		object fieldComponentSystem = TryGetFieldComponentSystem();
		if (fieldComponentSystem == null)
		{
			return false;
		}
		IEnumerable enumerable = TryEnumerateFieldComponents(fieldComponentSystem);
		if (enumerable == null)
		{
			return false;
		}
		foreach (object item in enumerable)
		{
			if (item == null)
			{
				continue;
			}
			rawCount++;
			OwnedFieldEntry ownedFieldEntry = new OwnedFieldEntry();
			ownedFieldEntry.OwnerId = TryConvertToUInt32(TryReadMemberValue(item, "homeOwnerId"));
			ownedFieldEntry.HomeNetId = TryConvertToUInt32(TryReadMemberValue(item, "homeNetId"));
			ownedFieldEntry.FieldId = TryResolveFieldId(ownedFieldEntry.HomeNetId, loadedEntriesByHomeNet);
			Vector3? componentPosition = TryGetComponentPosition(item);
			ownedFieldEntry.Position = componentPosition ?? Vector3.zero;
			ownedFieldEntry.HasPosition = componentPosition.HasValue;
			ownedFieldEntry.IsActive = TryConvertToBoolean(TryReadMemberValue(item, "FieldIsActive"), defaultValue: true);
			ownedFieldEntry.IsLoaded = true;
			RememberLoadedOwnedField(loadedEntriesByHomeNet, ownedFieldEntry);
			AddOwnedFieldEntry(allEntries, ownedFieldEntry);
			if (MatchesOwnedFieldFilter(selfNetPlayerId, ownedFieldEntry.OwnerId))
			{
				AddOwnedFieldEntry(filteredEntries, ownedFieldEntry);
			}
		}
		return true;
	}

	private static void MergeOwnedFieldEntries(List<OwnedFieldEntry> target, List<OwnedFieldEntry> source)
	{
		for (int i = 0; i < source.Count; i++)
		{
			AddOwnedFieldEntry(target, source[i]);
		}
	}

	private static void AddOwnedFieldEntry(List<OwnedFieldEntry> entries, OwnedFieldEntry entry)
	{
		if (entry == null)
		{
			return;
		}
		for (int i = 0; i < entries.Count; i++)
		{
			OwnedFieldEntry ownedFieldEntry = entries[i];
			if (ownedFieldEntry != null && ownedFieldEntry.HomeNetId != 0 && ownedFieldEntry.HomeNetId == entry.HomeNetId)
			{
				entries[i] = MergeOwnedFieldEntry(ownedFieldEntry, entry);
				return;
			}
			if (ownedFieldEntry != null && ownedFieldEntry.HomeNetId == 0 && entry.HomeNetId == 0 && ownedFieldEntry.FieldId == entry.FieldId && ownedFieldEntry.OwnerId == entry.OwnerId)
			{
				entries[i] = MergeOwnedFieldEntry(ownedFieldEntry, entry);
				return;
			}
		}
		entries.Add(entry);
	}

	private static void RememberLoadedOwnedField(Dictionary<uint, OwnedFieldEntry> loadedEntriesByHomeNet, OwnedFieldEntry entry)
	{
		if (loadedEntriesByHomeNet == null || entry == null || entry.HomeNetId == 0)
		{
			return;
		}
		if (loadedEntriesByHomeNet.TryGetValue(entry.HomeNetId, out var value))
		{
			loadedEntriesByHomeNet[entry.HomeNetId] = MergeOwnedFieldEntry(value, entry);
			return;
		}
		loadedEntriesByHomeNet[entry.HomeNetId] = entry;
	}

	private static OwnedFieldEntry MergeOwnedFieldEntry(OwnedFieldEntry primary, OwnedFieldEntry secondary)
	{
		if (primary == null)
		{
			return secondary;
		}
		if (secondary == null)
		{
			return primary;
		}
		OwnedFieldEntry ownedFieldEntry = new OwnedFieldEntry();
		ownedFieldEntry.HomeNetId = ((primary.HomeNetId != 0) ? primary.HomeNetId : secondary.HomeNetId);
		ownedFieldEntry.OwnerId = ((primary.OwnerId != 0) ? primary.OwnerId : secondary.OwnerId);
		ownedFieldEntry.FieldId = ((primary.FieldId != 0) ? primary.FieldId : secondary.FieldId);
		ownedFieldEntry.Position = (primary.HasPosition ? primary.Position : secondary.Position);
		ownedFieldEntry.HasPosition = (primary.HasPosition || secondary.HasPosition);
		ownedFieldEntry.IsLoaded = (primary.IsLoaded || secondary.IsLoaded);
		ownedFieldEntry.IsActive = (primary.IsLoaded ? primary.IsActive : secondary.IsActive);
		return ownedFieldEntry;
	}

	private OwnedFieldEntry BuildOwnedFieldEntryFromPrivateHomeData(object privateHomeData, uint homeNetId, Dictionary<uint, OwnedFieldEntry> loadedEntriesByHomeNet)
	{
		OwnedFieldEntry ownedFieldEntry = new OwnedFieldEntry();
		ownedFieldEntry.HomeNetId = homeNetId;
		ownedFieldEntry.OwnerId = TryConvertToUInt32(TryReadMemberValue(privateHomeData, "ownerId"));
		ownedFieldEntry.FieldId = TryConvertToInt32(TryReadMemberValue(privateHomeData, "fieldID"));
		if (loadedEntriesByHomeNet != null && loadedEntriesByHomeNet.TryGetValue(homeNetId, out var value))
		{
			ownedFieldEntry.Position = value.Position;
			ownedFieldEntry.HasPosition = value.HasPosition;
			ownedFieldEntry.IsActive = value.IsActive;
			ownedFieldEntry.IsLoaded = value.IsLoaded;
			if (ownedFieldEntry.FieldId == 0)
			{
				ownedFieldEntry.FieldId = value.FieldId;
			}
		}
		return ownedFieldEntry;
	}

	private static bool MatchesOwnedFieldFilter(uint? selfNetPlayerId, uint ownerId)
	{
		if (!selfNetPlayerId.HasValue || selfNetPlayerId.Value == 0)
		{
			return true;
		}
		return ownerId == selfNetPlayerId.Value;
	}

	private static string BuildOwnedFieldStatus(string prefix, uint? selfNetPlayerId, int rawCurrentDataCount, int rawHomelandCount, int rawLoadedFieldCount)
	{
		return prefix + "\nself " + (selfNetPlayerId.HasValue ? selfNetPlayerId.Value.ToString(CultureInfo.InvariantCulture) : "n/a") + " | data " + rawCurrentDataCount.ToString(CultureInfo.InvariantCulture) + " | homeland " + rawHomelandCount.ToString(CultureInfo.InvariantCulture) + " | loaded " + rawLoadedFieldCount.ToString(CultureInfo.InvariantCulture);
	}

	private void SetOwnedFieldStatus(string status)
	{
		ownedFieldStatus = status;
		if (!string.Equals(ownedFieldLastLoggedStatus, status, StringComparison.Ordinal))
		{
			ownedFieldLastLoggedStatus = status;
			MelonLogger.Msg("[OwnedFields] " + status.Replace('\n', ' '));
		}
	}

	private static bool TryGetCurrentLevelData(out object currentLevelData)
	{
		currentLevelData = null;
		Type type = FindRuntimeTypeByName("DataCenter");
		if (type == null)
		{
			return false;
		}
		currentLevelData = TryReadStaticMemberValue(type, "CurrentData");
		return currentLevelData != null;
	}

	private static bool TryGetPrivateHomeComponentData(uint homeNetId, out object componentData)
	{
		componentData = null;
		Type type = FindRuntimeTypeByName("DataCenter");
		Type type2 = RuntimeTypeResolver.Find("XDTDataAndProtocol.ComponentsData.PrivateHomeComponentData") ?? FindRuntimeTypeByName("PrivateHomeComponentData");
		if (type == null || type2 == null)
		{
			return false;
		}
		System.Reflection.MethodInfo method = null;
		System.Reflection.MethodInfo[] methods = type.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
		foreach (System.Reflection.MethodInfo methodInfo in methods)
		{
			if (!methodInfo.IsGenericMethodDefinition || !string.Equals(methodInfo.Name, "TryGetComponentData", StringComparison.Ordinal))
			{
				continue;
			}
			if (methodInfo.GetParameters().Length == 2)
			{
				method = methodInfo;
				break;
			}
		}
		if (method == null)
		{
			return false;
		}
		System.Reflection.MethodInfo method2 = method.MakeGenericMethod(type2);
		System.Reflection.ParameterInfo[] parameters = method2.GetParameters();
		if (parameters.Length != 2)
		{
			return false;
		}
		object obj = TryCreateMethodArgument(parameters[0].ParameterType, homeNetId);
		if (obj == null)
		{
			return false;
		}
		object[] array = new object[2]
		{
			obj,
			Activator.CreateInstance(type2)
		};
		try
		{
			if (!TryConvertToBoolean(method2.Invoke(null, array), defaultValue: false))
			{
				return false;
			}
			componentData = array[1];
			return componentData != null;
		}
		catch
		{
			return false;
		}
	}

	private static object TryCreateMethodArgument(Type parameterType, uint value)
	{
		if (parameterType == null)
		{
			return null;
		}
		Type type = (parameterType.IsByRef ? parameterType.GetElementType() : parameterType);
		if (type == null)
		{
			return null;
		}
		if (type == typeof(uint))
		{
			return value;
		}
		if (type == typeof(int))
		{
			return (int)value;
		}
		if (type == typeof(ulong))
		{
			return (ulong)value;
		}
		if (type == typeof(long))
		{
			return (long)value;
		}
		try
		{
			System.Reflection.MethodInfo[] methods = type.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			foreach (System.Reflection.MethodInfo method in methods)
			{
				if (!string.Equals(method.Name, "op_Implicit", StringComparison.Ordinal))
				{
					continue;
				}
				System.Reflection.ParameterInfo[] parameters = method.GetParameters();
				if (parameters.Length != 1)
				{
					continue;
				}
				if (parameters[0].ParameterType == typeof(uint))
				{
					return method.Invoke(null, new object[1] { value });
				}
				if (parameters[0].ParameterType == typeof(int))
				{
					return method.Invoke(null, new object[1] { (int)value });
				}
			}
			System.Reflection.ConstructorInfo constructor = type.GetConstructor(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic, null, new Type[1] { typeof(uint) }, null);
			if (constructor != null)
			{
				return constructor.Invoke(new object[1] { value });
			}
			object obj = Activator.CreateInstance(type);
			System.Reflection.FieldInfo field = type.GetField("value", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(obj, value);
				return obj;
			}
			System.Reflection.FieldInfo field2 = type.GetField("_value", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			if (field2 != null)
			{
				field2.SetValue(obj, value);
				return obj;
			}
		}
		catch
		{
		}
		return null;
	}

	private static object TryReadStaticMemberValue(Type type, string memberName)
	{
		if (type == null || string.IsNullOrEmpty(memberName))
		{
			return null;
		}
		try
		{
			System.Reflection.FieldInfo field = type.GetField(memberName, System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			if (field != null)
			{
				return field.GetValue(null);
			}
			System.Reflection.PropertyInfo property = type.GetProperty(memberName, System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			if (property != null && property.GetIndexParameters().Length == 0)
			{
				return property.GetValue(null, null);
			}
		}
		catch
		{
		}
		return null;
	}

	private static int TryResolveFieldId(uint homeNetId, Dictionary<uint, OwnedFieldEntry> loadedEntriesByHomeNet)
	{
		if (homeNetId != 0 && loadedEntriesByHomeNet != null && loadedEntriesByHomeNet.TryGetValue(homeNetId, out var value) && value != null && value.FieldId != 0)
		{
			return value.FieldId;
		}
		return 0;
	}

	private static uint? TryGetSelfNetPlayerId()
	{
		try
		{
			Type type = RuntimeTypeResolver.Find("XDTGame.Core.PlayerDataCenter") ?? FindRuntimeTypeByName("PlayerDataCenter");
			if (type == null)
			{
				return null;
			}
			System.Reflection.MethodInfo method = type.GetMethod("GetSelfNetPlayerId", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			if (method == null)
			{
				return null;
			}
			return Convert.ToUInt32(method.Invoke(null, null), CultureInfo.InvariantCulture);
		}
		catch
		{
			return null;
		}
	}

	private static object TryGetHomelandEntitySystem()
	{
		try
		{
			Type type = RuntimeTypeResolver.Find("XDTLevelAndEntity.GameplaySystem.HomeLand.HomelandEntitySystem");
			if (type == null)
			{
				return null;
			}
			Type type2 = RuntimeTypeResolver.Find("XDTLevelAndEntity.Core.World.EntityWorld") ?? FindRuntimeTypeByName("EntityWorld");
			if (type2 != null)
			{
				foreach (System.Reflection.MethodInfo item in type2.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
				{
					if (!item.IsGenericMethodDefinition || !string.Equals(item.Name, "GetSystem", StringComparison.Ordinal) || item.GetParameters().Length != 0)
					{
						continue;
					}
					object obj = item.MakeGenericMethod(type).Invoke(null, null);
					if (obj != null)
					{
						return obj;
					}
				}
			}
			System.Reflection.MethodInfo method = type.GetMethod("GetSelfField", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			object obj2 = method?.Invoke(null, null);
			return TryReadMemberValue(obj2, "system");
		}
		catch
		{
			return null;
		}
	}

	private static object TryGetFieldComponentSystem()
	{
		try
		{
			Type type = RuntimeTypeResolver.Find("XDTLevelAndEntity.BaseSystem.EntitiesManager.Entities") ?? FindRuntimeTypeByName("Entities");
			object obj = TryReadStaticMemberValue(type, "fieldSystem");
			if (obj != null)
			{
				return obj;
			}
			Type type2 = RuntimeTypeResolver.Find("XDTLevelAndEntity.GameplaySystem.CraftingSystem.FieldComponentSystem") ?? FindRuntimeTypeByName("FieldComponentSystem");
			Type type3 = RuntimeTypeResolver.Find("XDTLevelAndEntity.Core.World.EntityWorld") ?? FindRuntimeTypeByName("EntityWorld");
			if (type2 == null || type3 == null)
			{
				return null;
			}
			foreach (System.Reflection.MethodInfo item in type3.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
			{
				if (!item.IsGenericMethodDefinition || !string.Equals(item.Name, "GetSystem", StringComparison.Ordinal) || item.GetParameters().Length != 0)
				{
					continue;
				}
				object obj2 = item.MakeGenericMethod(type2).Invoke(null, null);
				if (obj2 != null)
				{
					return obj2;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static IEnumerable TryEnumerateFieldComponents(object fieldComponentSystem)
	{
		if (fieldComponentSystem == null)
		{
			return null;
		}
		try
		{
			System.Reflection.MethodInfo method = fieldComponentSystem.GetType().GetMethod("GetFields", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			if (method != null)
			{
				object obj = method.Invoke(fieldComponentSystem, null);
				if (obj is IEnumerable enumerable)
				{
					return enumerable;
				}
				if (obj is IEnumerator enumerator)
				{
					List<object> list = new List<object>();
					while (enumerator.MoveNext())
					{
						list.Add(enumerator.Current);
					}
					return list;
				}
			}
			if (TryReadMemberValue(fieldComponentSystem, "_dictionaryByNetId") is IEnumerable enumerable2)
			{
				List<object> list2 = new List<object>();
				foreach (object item in enumerable2)
				{
					object value = TryReadMemberValue(item, "Value");
					if (value != null)
					{
						list2.Add(value);
					}
				}
				return list2;
			}
		}
		catch
		{
		}
		return null;
	}

	private static Type FindRuntimeTypeByName(string typeName)
	{
		if (string.IsNullOrWhiteSpace(typeName))
		{
			return null;
		}
		System.Reflection.Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (System.Reflection.Assembly assembly in assemblies)
		{
			Type[] array = RuntimeTypeResolver.TryGetTypes(assembly);
			foreach (Type type in array)
			{
				if (type == null)
				{
					continue;
				}
				if (string.Equals(type.Name, typeName, StringComparison.Ordinal) || string.Equals(type.FullName, typeName, StringComparison.Ordinal))
				{
					return type;
				}
			}
		}
		return null;
	}

	private static uint TryConvertToUInt32(object value)
	{
		if (value == null)
		{
			return 0u;
		}
		try
		{
			return Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
		catch
		{
			return 0u;
		}
	}

	private static int TryConvertToInt32(object value)
	{
		if (value == null)
		{
			return 0;
		}
		try
		{
			return Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		catch
		{
			return 0;
		}
	}

	private static bool TryConvertToBoolean(object value, bool defaultValue = false)
	{
		if (value == null)
		{
			return defaultValue;
		}
		try
		{
			return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		catch
		{
			return defaultValue;
		}
	}

	private static Vector3? TryGetComponentPosition(object target)
	{
		try
		{
			object memberValue = TryReadMemberValue(target, "transform");
			if (memberValue is Transform transform)
			{
				return transform.position;
			}
			if (memberValue is Component component)
			{
				return component.transform.position;
			}
			if (memberValue is GameObject gameObject)
			{
				return gameObject.transform.position;
			}
		}
		catch
		{
		}
		return null;
	}

	private void UpdateAutoCropFarmLogic()
	{
		if (!autoCropFarmEnabled)
		{
			return;
		}
		if ((double)Time.unscaledTime < nextCropFarmUpdateTime)
		{
			return;
		}
		nextCropFarmUpdateTime = Time.unscaledTime + CropFarmUpdateInterval;
		RefreshVisibleCropTrackEntries();
		if (autoCropTrackEntries.Count == 0)
		{
			autoCropCurrentAction = CropFarmActionKind.None;
			autoCropFarmState = AutoCropFarmState.Scanning;
			autoCropLastInteractionSprite = "";
			autoCropFarmStatus = "No visible crop trackers";
			return;
		}
		if (!TryGetInteractionButtonState(out var button, out var spriteName))
		{
			autoCropCurrentAction = CropFarmActionKind.None;
			autoCropLastInteractionSprite = "";
			if (autoCropPlantEnabled)
			{
				RunAutoCropPlantStep(null);
			}
			else
			{
				autoCropFarmState = AutoCropFarmState.WaitingForInteraction;
				autoCropFarmStatus = "Tracking " + autoCropTrackEntries.Count + " crop(s) | waiting for interaction button";
			}
			return;
		}
		autoCropLastInteractionSprite = NormalizeCropSpriteName(spriteName);
		autoCropCurrentAction = DetectCropAction(spriteName);
		if (autoCropCurrentAction == CropFarmActionKind.None)
		{
			autoCropFarmState = AutoCropFarmState.WaitingForInteraction;
			autoCropFarmStatus = "Tracking " + autoCropTrackEntries.Count + " crop(s) | action sprite: " + autoCropLastInteractionSprite;
			LogUnknownCropSprite(spriteName);
			return;
		}
		switch (autoCropCurrentAction)
		{
		case CropFarmActionKind.Harvest:
			RunAutoCropHarvestStep(button);
			return;
		case CropFarmActionKind.Weed:
			RunAutoCropWeedStep(button);
			return;
		case CropFarmActionKind.Water:
			RunAutoCropWaterStep(button);
			return;
		case CropFarmActionKind.Plant:
			RunAutoCropPlantStep(button);
			return;
		default:
			autoCropFarmState = AutoCropFarmState.Blocked;
			autoCropFarmStatus = "Unknown crop action";
			break;
		}
	}

	private void ResetAutoCropFarmRuntime(bool preserveEnabled = true)
	{
		if (!preserveEnabled)
		{
			autoCropFarmEnabled = false;
		}
		autoCropCurrentAction = CropFarmActionKind.None;
		autoCropFarmState = AutoCropFarmState.Idle;
		autoCropLastInteractionSprite = "";
		nextCropFarmUpdateTime = 0.0;
		nextCropTrackScanTime = 0.0;
		ResetAutoCropPlantState();
		autoCropFarmStatus = (autoCropFarmEnabled ? "Idle" : "Disabled");
	}

	private bool TryCollectCropTrackEntries(List<CropTrackEntry> entries)
	{
		GameObject[] cachedSceneObjects = GetCachedSceneObjects();
		if (cachedSceneObjects == null || cachedSceneObjects.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < cachedSceneObjects.Length; i++)
		{
			GameObject gameObject = cachedSceneObjects[i];
			if (gameObject == null || !gameObject.activeInHierarchy || gameObject.name != "CommonIconForCropText(Clone)")
			{
				continue;
			}
			string text = BuildSpriteDumpTransformPath(gameObject.transform);
			if (text.IndexOf(CropTrackingRootKeyword, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			entries.Add(BuildCropTrackEntry(gameObject, text));
		}
		return entries.Count > 0;
	}

	private CropTrackEntry BuildCropTrackEntry(GameObject root, string rootPath)
	{
		CropTrackEntry cropTrackEntry = new CropTrackEntry();
		cropTrackEntry.RootPath = rootPath;
		Transform transform = root.transform.Find(CropTrackValueChildPath);
		if (transform != null)
		{
			TryReadXdTextValueCached(transform.gameObject, out cropTrackEntry.ValueText);
		}
		Transform transform2 = root.transform.Find(CropTrackTimeChildPath);
		if (transform2 != null)
		{
			TryReadXdTextValueCached(transform2.gameObject, out cropTrackEntry.TimeText);
		}
		Transform transform3 = root.transform.Find(CropTrackIconChildPath);
		if (transform3 != null)
		{
			Image component = transform3.GetComponent<Image>();
			if (component != null && component.sprite != null)
			{
				cropTrackEntry.IconSprite = NormalizeCropSpriteName(component.sprite.name);
			}
		}
		Transform transform4 = root.transform.Find(CropTrackDebugChildPath);
		if (transform4 != null)
		{
			TryReadXdTextValueCached(transform4.gameObject, out cropTrackEntry.DebugText);
		}
		return cropTrackEntry;
	}

	private bool TryReadXdTextValueCached(GameObject source, out string value)
	{
		value = "";
		if (source == null)
		{
			return false;
		}
		autoCropTextComponents.TryGetValue(source, out var value2);
		autoCropTextProperties.TryGetValue(source, out var value3);
		if (!TryReadXdTextValue(source, ref value2, ref value3, out value))
		{
			autoCropTextComponents.Remove(source);
			autoCropTextProperties.Remove(source);
			return false;
		}
		autoCropTextComponents[source] = value2;
		autoCropTextProperties[source] = value3;
		return true;
	}

	private CropFarmActionKind DetectCropAction(string spriteName)
	{
		if (string.IsNullOrEmpty(spriteName))
		{
			return CropFarmActionKind.None;
		}
		string text = NormalizeCropSpriteName(spriteName);
		if (text.IndexOf("water", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("sprinkler", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return CropFarmActionKind.Water;
		}
		if (text.IndexOf("weed", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return CropFarmActionKind.Weed;
		}
		if (text.IndexOf("harvest", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("gather", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return CropFarmActionKind.Harvest;
		}
		if (text.IndexOf("seed", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("sow", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("planting", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return CropFarmActionKind.Plant;
		}
		return CropFarmActionKind.None;
	}

	private void RunAutoCropHarvestStep(Button button)
	{
		if (!autoCropHarvestEnabled)
		{
			autoCropFarmState = AutoCropFarmState.Blocked;
			autoCropFarmStatus = "Harvest detected but disabled";
			return;
		}
		TryInvokeCropInteraction(button, CropFarmActionKind.Harvest);
	}

	private void RunAutoCropWeedStep(Button button)
	{
		if (!autoCropWeedEnabled)
		{
			autoCropFarmState = AutoCropFarmState.Blocked;
			autoCropFarmStatus = "Weed detected but disabled";
			return;
		}
		TryInvokeCropInteraction(button, CropFarmActionKind.Weed);
	}

	private void RunAutoCropWaterStep(Button button)
	{
		if (!autoCropWaterEnabled)
		{
			autoCropFarmState = AutoCropFarmState.Blocked;
			autoCropFarmStatus = "Water detected but disabled";
			return;
		}
		TryInvokeCropInteraction(button, CropFarmActionKind.Water);
	}

	private void RunAutoCropPlantStep(Button interactionButton)
	{
		if (!autoCropPlantEnabled)
		{
			autoCropFarmState = AutoCropFarmState.Blocked;
			autoCropFarmStatus = "Plant detected but disabled";
			return;
		}
		if (string.IsNullOrEmpty(autoCropSeedSprite))
		{
			autoCropFarmState = AutoCropFarmState.Blocked;
			autoCropFarmStatus = "Select a seed in Bag tab, then click 'Use Bag Selected Seed'";
			return;
		}
		if (!TryEnsureAutoCropSeedEquipped())
		{
			return;
		}
		if (TryClickAlertConfirm())
		{
			autoCropFarmState = AutoCropFarmState.Acting;
			autoCropFarmStatus = "Confirmed planting popup";
			nextCropFarmUpdateTime = Time.unscaledTime + CropFarmActionCooldown;
			return;
		}
		if (interactionButton != null && interactionButton.interactable)
		{
			interactionButton.onClick.Invoke();
			autoCropFarmState = AutoCropFarmState.Acting;
			autoCropFarmStatus = "Plant interaction clicked | seed=" + NormalizeCropSpriteName(autoCropSeedSprite);
			nextCropFarmUpdateTime = Time.unscaledTime + CropFarmActionCooldown;
			return;
		}
		if (TryClickMainJoyButton())
		{
			autoCropFarmState = AutoCropFarmState.Acting;
			autoCropFarmStatus = "Plant confirm clicked | seed=" + NormalizeCropSpriteName(autoCropSeedSprite);
			nextCropFarmUpdateTime = Time.unscaledTime + CropFarmActionCooldown;
			return;
		}
		autoCropFarmState = AutoCropFarmState.Blocked;
		autoCropFarmStatus = "Seed equipped, but main joy confirm is not ready";
	}

	private void TryInvokeCropInteraction(Button button, CropFarmActionKind actionKind)
	{
		if (button == null || !button.interactable)
		{
			autoCropFarmState = AutoCropFarmState.Blocked;
			autoCropFarmStatus = actionKind.ToString() + " detected but interaction button is not ready";
			return;
		}
		button.onClick.Invoke();
		ClickButtonIfExists(DialogueExitButtonPath);
		autoCropFarmState = AutoCropFarmState.Acting;
		autoCropFarmStatus = actionKind.ToString() + " clicked | " + BuildCropTrackSummary();
		nextCropFarmUpdateTime = Time.unscaledTime + CropFarmActionCooldown;
	}

	private string BuildCropTrackSummary()
	{
		if (autoCropTrackEntries.Count == 0)
		{
			return "no crop trackers";
		}
		CropTrackEntry cropTrackEntry = autoCropTrackEntries[0];
		return "tracks=" + autoCropTrackEntries.Count + " | " + BuildCropTrackDisplayLine(cropTrackEntry);
	}

	private void LogUnknownCropSprite(string spriteName)
	{
		if (string.IsNullOrEmpty(spriteName) || (double)Time.unscaledTime < nextCropFarmUnknownSpriteLogTime)
		{
			return;
		}
		nextCropFarmUnknownSpriteLogTime = Time.unscaledTime + CropFarmUnknownSpriteLogInterval;
		MelonLogger.Msg("[CropFarm] Visible crop tracker with unclassified interaction sprite: " + spriteName);
	}

	private static string NormalizeCropSpriteName(string spriteName)
	{
		if (string.IsNullOrEmpty(spriteName))
		{
			return "";
		}
		return spriteName.Replace("(Clone)", "").Trim();
	}

	private void ResetAutoCropPlantState()
	{
		autoCropPlantBagState = AutoCropPlantBagState.Idle;
		autoCropPlantScrollAttempts = 0;
		autoCropPlantNextStepTime = 0.0;
		autoCropPlantStateEnteredAt = 0f;
	}

	private bool TryEnsureAutoCropSeedEquipped()
	{
		if (autoCropPlantBagState != AutoCropPlantBagState.Idle && autoCropPlantStateEnteredAt > 0f && Time.time - autoCropPlantStateEnteredAt > 10f)
		{
			CloseInventory();
			ResetScrollPosition();
			ResetAutoCropPlantState();
			autoCropFarmState = AutoCropFarmState.Blocked;
			autoCropFarmStatus = "Planting step timed out; reset bag flow";
			return false;
		}
		if (IsAutoCropSeedEquipped())
		{
			ResetAutoCropPlantState();
			return true;
		}
		if ((double)Time.time < autoCropPlantNextStepTime)
		{
			autoCropFarmState = AutoCropFarmState.Cooldown;
			return false;
		}
		switch (autoCropPlantBagState)
		{
		case AutoCropPlantBagState.Idle:
			SetAutoCropPlantBagState(AutoCropPlantBagState.OpeningInventory);
			goto case AutoCropPlantBagState.OpeningInventory;
		case AutoCropPlantBagState.OpeningInventory:
			if (OpenInventory())
			{
				SetAutoCropPlantBagState(AutoCropPlantBagState.SearchingSeed);
				autoCropPlantScrollAttempts = 0;
				autoCropPlantNextStepTime = Time.time + 0.5;
				autoCropFarmState = AutoCropFarmState.Acting;
				autoCropFarmStatus = "Opening bag for seed " + NormalizeCropSpriteName(autoCropSeedSprite);
			}
			else
			{
				autoCropFarmState = AutoCropFarmState.Blocked;
				autoCropFarmStatus = "Failed to open bag for auto planting";
			}
			return false;
		case AutoCropPlantBagState.SearchingSeed:
			if (IsFoodItemVisible(autoCropSeedSprite))
			{
				SetAutoCropPlantBagState(AutoCropPlantBagState.SelectingSeed);
				autoCropPlantNextStepTime = Time.time + 0.15;
				autoCropFarmStatus = "Seed visible in bag: " + NormalizeCropSpriteName(autoCropSeedSprite);
			}
			else if (autoCropPlantScrollAttempts < 30)
			{
				ForceScrollDown();
				autoCropPlantScrollAttempts++;
				autoCropPlantNextStepTime = Time.time + 0.15;
				autoCropFarmState = AutoCropFarmState.Scanning;
				autoCropFarmStatus = "Searching seed in bag... (" + autoCropPlantScrollAttempts + "/30)";
			}
			else
			{
				CloseInventory();
				ResetScrollPosition();
				ResetAutoCropPlantState();
				autoCropFarmState = AutoCropFarmState.Blocked;
				autoCropFarmStatus = "Selected seed not found in current bag scan";
			}
			return false;
		case AutoCropPlantBagState.SelectingSeed:
			if (ClickFoodItem(autoCropSeedSprite))
			{
				SetAutoCropPlantBagState(AutoCropPlantBagState.ClickingUse);
				autoCropPlantNextStepTime = Time.time + 0.35;
				autoCropFarmStatus = "Selecting seed item...";
			}
			else
			{
				CloseInventory();
				ResetScrollPosition();
				ResetAutoCropPlantState();
				autoCropFarmState = AutoCropFarmState.Blocked;
				autoCropFarmStatus = "Failed to click seed item in bag";
			}
			return false;
		case AutoCropPlantBagState.ClickingUse:
			if (ClickUseButton())
			{
				CloseInventory();
				ResetScrollPosition();
				SetAutoCropPlantBagState(AutoCropPlantBagState.WaitingEquip);
				autoCropPlantNextStepTime = Time.time + 0.6;
				autoCropFarmStatus = "Equipping seed...";
			}
			else
			{
				CloseInventory();
				ResetScrollPosition();
				ResetAutoCropPlantState();
				autoCropFarmState = AutoCropFarmState.Blocked;
				autoCropFarmStatus = "Seed selected, but 'Use' button was not available";
			}
			return false;
		case AutoCropPlantBagState.WaitingEquip:
			if (IsAutoCropSeedEquipped())
			{
				ResetAutoCropPlantState();
				autoCropFarmStatus = "Seed equipped: " + NormalizeCropSpriteName(autoCropSeedSprite);
				return true;
			}
			autoCropPlantNextStepTime = Time.time + 0.25;
			autoCropFarmState = AutoCropFarmState.Cooldown;
			autoCropFarmStatus = "Waiting for seed equip to reflect on main joy...";
			return false;
		default:
			ResetAutoCropPlantState();
			return false;
		}
	}

	private bool IsAutoCropSeedEquipped()
	{
		if (string.IsNullOrEmpty(autoCropSeedSprite) || !TryGetMainJoySpriteName(out var spriteName))
		{
			return false;
		}
		return string.Equals(NormalizeCropSpriteName(spriteName), NormalizeCropSpriteName(autoCropSeedSprite), StringComparison.OrdinalIgnoreCase);
	}

	private bool TryGetMainJoySpriteName(out string spriteName)
	{
		spriteName = "";
		GameObject gameObject = FindCachedObject(MAIN_JOY_PATH);
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return false;
		}
		Transform transform = gameObject.transform.Find(MainJoyIconRelativePath);
		if (transform == null)
		{
			return false;
		}
		Image component = transform.GetComponent<Image>();
		if (component == null || component.sprite == null)
		{
			return false;
		}
		spriteName = component.sprite.name;
		return true;
	}

	private void SetAutoCropPlantBagState(AutoCropPlantBagState state)
	{
		autoCropPlantBagState = state;
		autoCropPlantStateEnteredAt = Time.time;
	}

	private bool TryClickAlertConfirm()
	{
		GameObject gameObject = FindCachedObject(AlertPanelPath);
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return false;
		}
		Button[] componentsInChildren = gameObject.GetComponentsInChildren<Button>(includeInactive: true);
		foreach (Button button in componentsInChildren)
		{
			if (button == null || !button.gameObject.activeInHierarchy || !button.interactable)
			{
				continue;
			}
			string name = button.name;
			if (name.IndexOf("confirm", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("ok", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				button.onClick.Invoke();
				return true;
			}
		}
		return false;
	}

	private bool TryClickMainJoyButton()
	{
		GameObject gameObject = FindCachedObject(MAIN_JOY_PATH);
		if (gameObject == null || !gameObject.activeInHierarchy || EventSystem.current == null)
		{
			return false;
		}
		Transform transform = gameObject.transform.Find(MainJoyClickRelativePath);
		GameObject gameObject2 = ((transform != null) ? transform.gameObject : gameObject);
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.button = PointerEventData.InputButton.Left;
		ExecuteEvents.Execute(gameObject2, pointerEventData, ExecuteEvents.pointerDownHandler);
		ExecuteEvents.Execute(gameObject2, pointerEventData, ExecuteEvents.pointerUpHandler);
		ExecuteEvents.Execute(gameObject2, pointerEventData, ExecuteEvents.pointerClickHandler);
		return true;
	}

	private Color GetCropFarmStateColor()
	{
		switch (autoCropFarmState)
		{
		case AutoCropFarmState.Acting:
			return Color.green;
		case AutoCropFarmState.Blocked:
			return Color.yellow;
		case AutoCropFarmState.WaitingForInteraction:
			return Color.cyan;
		case AutoCropFarmState.Scanning:
		case AutoCropFarmState.Cooldown:
			return Color.white;
		default:
			return Color.gray;
		}
	}
}
