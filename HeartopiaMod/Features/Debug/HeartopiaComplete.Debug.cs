using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
	private static readonly Encoding Utf8BomEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);

	private static readonly string[] FarmDirectTypeKeywords = new string[14]
	{
		"FieldComponent",
		"CropBoxComponent",
		"CropComponent",
		"PlantComponent",
		"SeedComponent",
		"CropWeedComponent",
		"CropIrrigationComponent",
		"HandHoldSeed",
		"HandHoldPlantingBox",
		"HarvestCropsCommand",
		"SeedBagCommand",
		"PlantingBoxCommand",
		"GardenCdTrackCellModel",
		"CropCdTrackCellMode"
	};

	private static readonly string[] FarmLooseKeywords = new string[12]
	{
		"field",
		"crop",
		"plant",
		"seed",
		"garden",
		"harvest",
		"irrigation",
		"weed",
		"watercorridor",
		"wheat",
		"soil",
		"farm"
	};

	private void DumpAllActiveSprites()
	{
		try
		{
			RefreshActiveImageCache(force: true);
			Image[] array = cachedActiveImages ?? Array.Empty<Image>();
			List<string> list = new List<string>(array.Length);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			int num = 0;
			Image[] array2 = array;
			foreach (Image image in array2)
			{
				if (image == null || image.sprite == null || !image.gameObject.activeInHierarchy)
				{
					continue;
				}
				num++;
				hashSet.Add(image.sprite.name);
				Button button = image.GetComponent<Button>();
				if (button == null)
				{
					button = image.GetComponentInParent<Button>();
				}
				string text = ((button == null) ? "none" : (BuildSpriteDumpTransformPath(button.transform) + " interactable=" + button.interactable.ToString()));
				list.Add(string.Format(CultureInfo.InvariantCulture, "{0:D4} | sprite={1} | object={2} | imageEnabled={3} | raycastTarget={4} | button={5}", num, image.sprite.name, BuildSpriteDumpTransformPath(image.transform), image.enabled, image.raycastTarget, text));
			}
			list.Sort(StringComparer.Ordinal);
			string path = Path.Combine(GetUserDataDir(), "HeartopiaBuddy_ActiveSprites.log");
			StringBuilder stringBuilder = new StringBuilder(Math.Max(256, list.Count * 96));
			stringBuilder.AppendLine("HeartopiaBuddy Active Sprite Dump");
			stringBuilder.Append("Generated: ");
			stringBuilder.AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));
			stringBuilder.Append("Active images with sprites: ");
			stringBuilder.AppendLine(num.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("Unique sprite names: ");
			stringBuilder.AppendLine(hashSet.Count.ToString(CultureInfo.InvariantCulture));
			stringBuilder.AppendLine();
			for (int i = 0; i < list.Count; i++)
			{
				stringBuilder.AppendLine(list[i]);
			}
			File.WriteAllText(path, stringBuilder.ToString(), Utf8BomEncoding);
			configSaveStatus = "Sprite dump saved:\n" + path;
			configSaveStatusColor = Color.cyan;
			MelonLogger.Msg("[Debug] Active sprite dump saved: " + path + " (" + num.ToString(CultureInfo.InvariantCulture) + " entries)");
		}
		catch (Exception ex)
		{
			configSaveStatus = "Sprite dump failed: " + ex.Message;
			configSaveStatusColor = Color.red;
			MelonLogger.Msg("[Debug] Active sprite dump failed: " + ex);
		}
	}

	private void DumpFarmSceneObjects()
	{
		try
		{
			GameObject[] array = Resources.FindObjectsOfTypeAll<GameObject>();
			List<string> list = new List<string>(128);
			List<string> list2 = new List<string>(256);
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.Ordinal);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			GameObject[] array2 = array;
			foreach (GameObject gameObject in array2)
			{
				if (gameObject == null)
				{
					continue;
				}
				Scene scene = gameObject.scene;
				if (!scene.IsValid())
				{
					continue;
				}
				num++;
				string text = BuildSpriteDumpTransformPath(gameObject.transform);
				bool flag = text.IndexOf("/XDUIRoot/", StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag2 = ContainsAnyKeyword(gameObject.name, FarmLooseKeywords) || ContainsAnyKeyword(text, FarmLooseKeywords);
				Component[] components = gameObject.GetComponents<Component>();
				List<string> list3 = new List<string>(components.Length);
				List<string> list4 = new List<string>(4);
				for (int i = 0; i < components.Length; i++)
				{
					string searchText;
					string dynamicBehaviourType;
					string dumpComponentTypeName = GetDumpComponentTypeName(components[i], out searchText, out dynamicBehaviourType);
					if (string.IsNullOrEmpty(dumpComponentTypeName))
					{
						continue;
					}
					list3.Add(dumpComponentTypeName);
					if (!string.IsNullOrEmpty(dynamicBehaviourType))
					{
						if (!dictionary.TryGetValue(dynamicBehaviourType, out var value))
						{
							dictionary[dynamicBehaviourType] = 1;
							dictionary2[dynamicBehaviourType] = text;
						}
						else
						{
							dictionary[dynamicBehaviourType] = value + 1;
						}
					}
					if (ContainsAnyKeyword(searchText, FarmDirectTypeKeywords) && !list4.Contains(dumpComponentTypeName))
					{
						list4.Add(dumpComponentTypeName);
					}
					if (ContainsAnyKeyword(searchText, FarmLooseKeywords))
					{
						flag2 = true;
					}
				}
				if (list4.Count == 0 && !flag2)
				{
					continue;
				}
				num2++;
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0:D4} | scope={1} | scene={2} | activeSelf={3} | activeHierarchy={4} | layer={5} | object={6}{7} | components={8}", num2, flag ? "UI" : "World", scene.name, gameObject.activeSelf, gameObject.activeInHierarchy, gameObject.layer, text, FormatWorldPosition(gameObject.transform, flag), string.Join(", ", list3.ToArray()));
				if (list4.Count > 0)
				{
					num3++;
					list.Add(text2 + " | directHits=" + string.Join(", ", list4.ToArray()));
				}
				else
				{
					list2.Add(text2);
				}
			}
			list.Sort(StringComparer.Ordinal);
			list2.Sort(StringComparer.Ordinal);
			string path = Path.Combine(GetUserDataDir(), "HeartopiaBuddy_FarmSceneObjects.log");
			StringBuilder stringBuilder = new StringBuilder(Math.Max(512, (list.Count + list2.Count) * 160));
			stringBuilder.AppendLine("HeartopiaBuddy Farm Scene Object Dump");
			stringBuilder.Append("Generated: ");
			stringBuilder.AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));
			stringBuilder.Append("Scanned scene objects: ");
			stringBuilder.AppendLine(num.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("Matched scene objects: ");
			stringBuilder.AppendLine(num2.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("Direct farm component matches: ");
			stringBuilder.AppendLine(num3.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("Loose keyword matches: ");
			stringBuilder.AppendLine(list2.Count.ToString(CultureInfo.InvariantCulture));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("[Dynamic BehaviourType Summary]");
			if (dictionary.Count == 0)
			{
				stringBuilder.AppendLine("<none>");
			}
			else
			{
				List<KeyValuePair<string, int>> list5 = new List<KeyValuePair<string, int>>(dictionary);
				list5.Sort((KeyValuePair<string, int> a, KeyValuePair<string, int> b) =>
				{
					int num4 = b.Value.CompareTo(a.Value);
					return (num4 != 0) ? num4 : string.Compare(a.Key, b.Key, StringComparison.Ordinal);
				});
				for (int l = 0; l < list5.Count; l++)
				{
					KeyValuePair<string, int> keyValuePair = list5[l];
					dictionary2.TryGetValue(keyValuePair.Key, out var value2);
					stringBuilder.Append(keyValuePair.Value.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append("x | ");
					stringBuilder.Append(keyValuePair.Key);
					if (!string.IsNullOrEmpty(value2))
					{
						stringBuilder.Append(" | sample=");
						stringBuilder.Append(value2);
					}
					stringBuilder.AppendLine();
				}
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("[Direct Farm Component Matches]");
			for (int j = 0; j < list.Count; j++)
			{
				stringBuilder.AppendLine(list[j]);
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("[Loose Keyword Matches]");
			for (int k = 0; k < list2.Count; k++)
			{
				stringBuilder.AppendLine(list2[k]);
			}
			File.WriteAllText(path, stringBuilder.ToString(), Utf8BomEncoding);
			configSaveStatus = "Farm dump saved:\n" + path;
			configSaveStatusColor = Color.cyan;
			MelonLogger.Msg("[Debug] Farm scene dump saved: " + path + " (matched=" + num2.ToString(CultureInfo.InvariantCulture) + ", direct=" + num3.ToString(CultureInfo.InvariantCulture) + ")");
		}
		catch (Exception ex)
		{
			configSaveStatus = "Farm dump failed: " + ex.Message;
			configSaveStatusColor = Color.red;
			MelonLogger.Msg("[Debug] Farm scene dump failed: " + ex);
		}
	}

	private static string BuildSpriteDumpTransformPath(Transform transform)
	{
		if (transform == null)
		{
			return "<null>";
		}
		List<string> list = new List<string>(16);
		Transform transform2 = transform;
		while (transform2 != null)
		{
			list.Add(transform2.name);
			transform2 = transform2.parent;
		}
		list.Reverse();
		return string.Join("/", list);
	}

	private static bool ContainsAnyKeyword(string value, string[] keywords)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		for (int i = 0; i < keywords.Length; i++)
		{
			if (value.IndexOf(keywords[i], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private static string GetDumpComponentTypeName(Component component, out string searchText, out string dynamicBehaviourType)
	{
		searchText = "";
		dynamicBehaviourType = "";
		if (component == null)
		{
			searchText = "<null>";
			return "<null>";
		}
		string text = "";
		try
		{
			Il2CppSystem.Type il2CppType = component.GetIl2CppType();
			if (il2CppType != null && !string.IsNullOrEmpty(il2CppType.FullName))
			{
				text = il2CppType.FullName;
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(text))
		{
			try
			{
				Type type = component.GetType();
				if (type != null && !string.IsNullOrEmpty(type.FullName))
				{
					text = type.FullName;
				}
			}
			catch
			{
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = component.GetType().Name;
		}
		searchText = text;
		string text2 = TryReadStringMember(component, "BehaviourType");
		if (!string.IsNullOrEmpty(text2))
		{
			dynamicBehaviourType = text2;
			searchText = text + "|" + text2;
			string text3 = " behaviourType=" + text2;
			ulong? num = TryReadUInt64Member(component, "dataSourceHandle");
			if (num.HasValue && num.Value != 0)
			{
				text3 = text3 + " handle=0x" + num.Value.ToString("X", CultureInfo.InvariantCulture);
			}
			int? num2 = TryReadByteArrayLength(component, "messagePackData");
			if (num2.HasValue && num2.Value > 0)
			{
				text3 = text3 + " bytes=" + num2.Value.ToString(CultureInfo.InvariantCulture);
			}
			return text + "{" + text3.TrimStart() + "}";
		}
		return text;
	}

	private static string TryReadStringMember(object target, string memberName)
	{
		object memberValue = TryReadMemberValue(target, memberName);
		return memberValue?.ToString() ?? "";
	}

	private static ulong? TryReadUInt64Member(object target, string memberName)
	{
		object memberValue = TryReadMemberValue(target, memberName);
		if (memberValue == null)
		{
			return null;
		}
		try
		{
			return Convert.ToUInt64(memberValue, CultureInfo.InvariantCulture);
		}
		catch
		{
			return null;
		}
	}

	private static int? TryReadByteArrayLength(object target, string memberName)
	{
		object memberValue = TryReadMemberValue(target, memberName);
		if (memberValue is byte[] array)
		{
			return array.Length;
		}
		return null;
	}

	private static object TryReadMemberValue(object target, string memberName)
	{
		if (target == null || string.IsNullOrEmpty(memberName))
		{
			return null;
		}
		try
		{
			Type type = target.GetType();
			FieldInfo field = type.GetField(memberName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				return field.GetValue(target);
			}
			PropertyInfo property = type.GetProperty(memberName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null && property.GetIndexParameters().Length == 0)
			{
				return property.GetValue(target, null);
			}
		}
		catch
		{
		}
		return null;
	}

	private static string FormatWorldPosition(Transform transform, bool isUi)
	{
		if (transform == null || isUi)
		{
			return "";
		}
		Vector3 position = transform.position;
		return string.Format(CultureInfo.InvariantCulture, " | pos=({0:0.###},{1:0.###},{2:0.###})", position.x, position.y, position.z);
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
}
