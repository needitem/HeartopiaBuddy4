using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace HeartopiaMod;

[HarmonyPatch(typeof(Image), "set_sprite")]
public static class SpriteHook
{
	public static void Postfix(Image __instance, Sprite value)
	{
		if (value == null)
		{
			return;
		}
		string name = value.name;
		if (!name.Contains("ui_item_normal"))
		{
			return;
		}
		if (!HeartopiaComplete.discoveredItems.Contains(name))
		{
			HeartopiaComplete.discoveredItems.Add(name);
		}
		Transform transform = __instance.transform.parent?.parent;
		if (transform != null)
		{
			if (!HeartopiaComplete.slotCache.ContainsKey(name))
			{
				HeartopiaComplete.slotCache[name] = new List<Transform>();
			}
			if (!HeartopiaComplete.slotCache[name].Contains(transform))
			{
				HeartopiaComplete.slotCache[name].Add(transform);
			}
		}
	}
}
