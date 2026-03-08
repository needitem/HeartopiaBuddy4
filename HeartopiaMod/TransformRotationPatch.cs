using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(typeof(Transform), "rotation", MethodType.Getter)]
public static class TransformRotationPatch
{
	public static bool SetRotationPrefix(Transform __instance, ref Quaternion value)
	{
		if (__instance == null || __instance.gameObject == null)
		{
			return true;
		}
		if (HeartopiaComplete.OverrideCameraPosition && __instance.gameObject.name == "Main Camera")
		{
			value = HeartopiaComplete.CameraOverrideRot;
		}
		return true;
	}
}
