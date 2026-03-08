using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

[HarmonyPatch(typeof(CharacterController), "Move")]
public static class CharacterControllerPatch
{
	public static bool MovePrefix(CharacterController __instance, ref Vector3 motion)
	{
		if (HeartopiaComplete.OverridePlayerPosition)
		{
			Vector3 position = __instance.transform.position;
			Vector3 vector = HeartopiaComplete.OverridePosition - position;
			motion = vector;
		}
		return true;
	}
}
