using System;
using HarmonyLib;
using UnityEngine.EventSystems;

namespace HeartopiaMod;

[HarmonyPatch(typeof(EventSystem), "IsPointerOverGameObject", new Type[] { typeof(int) })]
public static class EventSystem_Patch
{
	public static bool Prefix(ref bool __result)
	{
		if (HeartopiaComplete.Instance != null && HeartopiaComplete.Instance.showMenu && HeartopiaComplete.Instance.wasMouseOverMenuLastFrame)
		{
			__result = true;
			return false;
		}
		return true;
	}
}
