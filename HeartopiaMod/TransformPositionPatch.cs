using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(typeof(Transform), "position", MethodType.Getter)]
public static class TransformPositionPatch
{
	public static bool SetPositionPrefix(Transform __instance, ref Vector3 value)
	{
		if (__instance == null || __instance.gameObject == null)
		{
			return true;
		}
		string name = __instance.gameObject.name;
		if (HeartopiaComplete.OverridePlayerPosition && name == "p_player_skeleton(Clone)")
		{
			value = HeartopiaComplete.OverridePosition;
		}
		if (HeartopiaComplete.OverrideCameraPosition && name == "Main Camera")
		{
			value = HeartopiaComplete.CameraOverridePos;
		}
		return true;
	}
}
