using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

public static class MovementComponentPatch
{
	public static void EnsurePatched(HarmonyLib.Harmony harmony)
	{
		try
		{
			Type type = RuntimeTypeResolver.Find("XDTLevelAndEntity.Gameplay.Component.MovementComponent");
			if (type == null)
			{
				return;
			}
			MethodInfo methodInfo = AccessTools.Method(type, "Move", new Type[1] { typeof(Vector3) });
			if (!(methodInfo == null))
			{
				MethodInfo method = typeof(MovementComponentPatch).GetMethod("Prefix", BindingFlags.Static | BindingFlags.Public);
				if (!(method == null))
				{
					harmony.Patch(methodInfo, new HarmonyMethod(method));
				}
			}
		}
		catch
		{
		}
	}

	public static bool Prefix(object __instance, ref Vector3 motion)
	{
		try
		{
			GameObject gameObject = null;
			if (HeartopiaComplete.Instance != null)
			{
				try
				{
					gameObject = HeartopiaComplete.Instance.GetPlayer();
				}
				catch
				{
				}
			}
			Transform transform = null;
			PropertyInfo property = __instance.GetType().GetProperty("transform");
			if (property != null)
			{
				transform = property.GetValue(__instance) as Transform;
			}
			if (gameObject != null && transform != null)
			{
				if (!(transform == gameObject.transform) && !transform.IsChildOf(gameObject.transform))
				{
				}
			}
			else if (transform != null && transform.gameObject != null)
			{
				_ = transform.gameObject.name == "p_player_skeleton(Clone)";
			}
		}
		catch
		{
		}
		return true;
	}
}
