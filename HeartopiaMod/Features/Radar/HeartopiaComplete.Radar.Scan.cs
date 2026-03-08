using System.Collections.Generic;
using StringComparison = System.StringComparison;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
	private void ToggleRadar()
	{
		isRadarActive = !isRadarActive;
		if (!isRadarActive)
		{
			Cleanup();
			return;
		}
		lastScanTime = Time.unscaledTime;
		RunRadar();
	}

	private void CheckRadarAutoToggle()
	{
		bool flag = anyMushroomRadar || showTruffleRadar || showBlueberryRadar || showRaspberryRadar || showBubbleRadar || showInsectRadar || showCustomRadar || showFishRadar || showAppleRadar || showOreRadar || showStoneRadar || showOysterRadar || showButtonRadar || showPennyBunRadar || showShiitakeRadar;
		if (flag && !isRadarActive)
		{
			isRadarActive = true;
			lastScanTime = Time.unscaledTime;
			RunRadar();
		}
		else if (!flag && isRadarActive)
		{
			isRadarActive = false;
			Cleanup();
		}
		if (!autoFarmActive)
		{
			if (flag)
			{
				autoFarmStatus = "READY";
			}
			else
			{
				autoFarmStatus = "NO_TOGGLES";
			}
		}
	}

	private void RunRadar()
	{
		if (radarContainer == null)
		{
			radarContainer = new GameObject("Universal_Mushroom_Radar");
			UnityEngine.Object.DontDestroyOnLoad(radarContainer);
		}
		else
		{
			pendingDestroyMarkerObjects.Clear();
			RemoveNullMarkerTargets();
			markerCleanupMarkers.Clear();
			for (int num = radarContainer.transform.childCount - 1; num >= 0; num--)
			{
				Transform child = radarContainer.transform.GetChild(num);
				if (!(child == null))
				{
					GameObject gameObject = child.gameObject;
					if (!gameObject.name.StartsWith("TrackedMarker_"))
					{
						markerCleanupMarkers.Add(gameObject);
					}
				}
			}
			for (int i = 0; i < markerCleanupMarkers.Count; i++)
			{
				GameObject gameObject2 = markerCleanupMarkers[i];
				pendingDestroyMarkerObjects.Add(gameObject2);
				UnityEngine.Object.Destroy(gameObject2);
			}
		}
		Il2CppSystem.Reflection.BindingFlags bindingFlags = Il2CppSystem.Reflection.BindingFlags.DeclaredOnly | Il2CppSystem.Reflection.BindingFlags.Instance | Il2CppSystem.Reflection.BindingFlags.Static | Il2CppSystem.Reflection.BindingFlags.Public | Il2CppSystem.Reflection.BindingFlags.NonPublic;
		Il2CppSystem.Object obj = Il2CppSystem.Type.GetType("ScriptsRefactory.BaseService.RenderSystem.Brg.BrgManager, Client")?.GetField("_manager", bindingFlags)?.GetValue(null);
		Material xRayMaterial = GetXRayMaterial();
		Material bgMaterial = GetBgMaterial();
		Camera mainCamera = GetMainCamera();
		if (mainCamera == null)
		{
			return;
		}
		GameObject player = GetPlayer();
		Vector3 a = ((player != null) ? player.transform.position : mainCamera.transform.position);
		float radarRangeSqr = 80f * 80f;
		float unscaledTime = Time.unscaledTime;
		bool flag = showBlueberryRadar || showRaspberryRadar || showCustomRadar || showAppleRadar;
		if (flag)
		{
			IReadOnlyList<RuntimeCollectableNode> runtimeCollectableNodes = GetRuntimeCollectableNodes();
			for (int i = 0; i < runtimeCollectableNodes.Count; i++)
			{
				RuntimeCollectableNode runtimeCollectableNode = runtimeCollectableNodes[i];
				if (!IsRuntimeCollectableEnabled(runtimeCollectableNode.Kind) || (a - runtimeCollectableNode.Position).sqrMagnitude > radarRangeSqr || IsRuntimeCollectableLocallyHidden(runtimeCollectableNode.UniqueId, unscaledTime))
				{
					continue;
				}
				string runtimeCollectableMarkerName = GetRuntimeCollectableMarkerName(runtimeCollectableNode.Kind, runtimeCollectableNode.IsCold);
				if (!string.IsNullOrEmpty(runtimeCollectableMarkerName))
				{
					CreateMarker(runtimeCollectableNode.Position, runtimeCollectableMarkerName, xRayMaterial, bgMaterial);
				}
			}
		}
		if (showOreRadar)
		{
			for (int j = 0; j < orePositions.Length; j++)
			{
				Vector3 vector = orePositions[j];
				if ((a - vector).sqrMagnitude <= radarRangeSqr)
				{
					if (oreCooldowns.TryGetValue(vector, out var value) && unscaledTime < value)
					{
						CreateMarker(vector, "ore_cooldown", xRayMaterial, bgMaterial);
					}
					else
					{
						CreateMarker(vector, "ore", xRayMaterial, bgMaterial);
					}
				}
			}
		}
		if (showStoneRadar)
		{
			for (int k = 0; k < stonePositions.Length; k++)
			{
				Vector3 vector2 = stonePositions[k];
				if ((a - vector2).sqrMagnitude <= radarRangeSqr)
				{
					if (stoneCooldowns.TryGetValue(vector2, out var value2) && unscaledTime < value2)
					{
						CreateMarker(vector2, "stone_cooldown", xRayMaterial, bgMaterial);
					}
					else
					{
						CreateMarker(vector2, "stone", xRayMaterial, bgMaterial);
					}
				}
			}
		}
		bool flag5 = showBubbleRadar;
		bool flag6 = showInsectRadar;
		bool flag7 = showFishRadar;
		if (flag5 || flag6 || flag7)
		{
			GameObject[] array = GetCachedSceneObjects();
			RemoveNullTrackedObjectMarkers();
			if (flag5)
			{
				GameObject[] array2 = array;
				foreach (GameObject gameObject3 in array2)
				{
					if (gameObject3 == null || gameObject3.name == null)
					{
						continue;
					}
					string text = gameObject3.name;
					if (text.IndexOf("p_bubble_bubble_", StringComparison.OrdinalIgnoreCase) >= 0 && text.IndexOf("(clone)", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						int instanceID = gameObject3.GetInstanceID();
						if (!trackedObjectMarkers.ContainsKey(instanceID))
						{
							GameObject value = CreateMarker(gameObject3.transform.position, "bubble", xRayMaterial, bgMaterial, gameObject3);
							trackedObjectMarkers[instanceID] = value;
						}
					}
				}
			}
			if (flag6)
			{
				GameObject[] array2 = array;
				foreach (GameObject gameObject4 in array2)
				{
					if (gameObject4 == null || gameObject4.name == null)
					{
						continue;
					}
					string text2 = gameObject4.name;
					if (text2.IndexOf("p_insect_insect", StringComparison.OrdinalIgnoreCase) >= 0 && text2.IndexOf("(clone)", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						int instanceID2 = gameObject4.GetInstanceID();
						if (!trackedObjectMarkers.ContainsKey(instanceID2))
						{
							GameObject value2 = CreateMarker(gameObject4.transform.position, "insect", xRayMaterial, bgMaterial, gameObject4);
							trackedObjectMarkers[instanceID2] = value2;
						}
					}
				}
			}
			if (flag7)
			{
				GameObject[] array2 = array;
				foreach (GameObject gameObject5 in array2)
				{
					if (gameObject5 == null || gameObject5.name == null)
					{
						continue;
					}
					string text3 = gameObject5.name;
					if (text3.IndexOf("p_fish", StringComparison.OrdinalIgnoreCase) >= 0 && text3.IndexOf("(clone)", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						int instanceID3 = gameObject5.GetInstanceID();
						if (!trackedObjectMarkers.ContainsKey(instanceID3))
						{
							GameObject value3 = CreateMarker(gameObject5.transform.position, "fish", xRayMaterial, bgMaterial, gameObject5);
							trackedObjectMarkers[instanceID3] = value3;
						}
					}
				}
			}
		}
		if (obj == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		Il2CppReferenceArray<Il2CppSystem.Reflection.FieldInfo> fields = obj.GetIl2CppType().GetFields(bindingFlags);
		for (int l = 0; l < fields.Count; l++)
		{
			Il2CppSystem.Object value4 = fields[l].GetValue(obj);
			Il2CppSystem.Object obj2;
			if (value4 == null)
			{
				obj2 = null;
			}
			else
			{
				Il2CppSystem.Reflection.FieldInfo field = value4.GetIl2CppType().GetField("_brgData", bindingFlags);
				obj2 = ((field != null) ? field.GetValue(value4) : null);
			}
			Il2CppSystem.Object obj3 = obj2;
			Il2CppSystem.Object obj4;
			if (obj3 == null)
			{
				obj4 = null;
			}
			else
			{
				Il2CppSystem.Reflection.FieldInfo field2 = obj3.GetIl2CppType().GetField("CycleEntities", bindingFlags);
				obj4 = ((field2 != null) ? field2.GetValue(obj3) : null);
			}
			Il2CppSystem.Object obj5 = obj4;
			if (obj5 == null)
			{
				continue;
			}
			Il2CppSystem.Type il2CppType = obj5.GetIl2CppType();
			int num10 = il2CppType.GetProperty("Count").GetValue(obj5).Unbox<int>();
			for (int m = 0; m < num10; m++)
			{
				Il2CppSystem.Object obj6 = il2CppType.GetMethod("get_Item").Invoke(obj5, new Il2CppReferenceArray<Il2CppSystem.Object>(new Il2CppSystem.Object[1] { m }));
				string meshName = GetMeshName(obj6, bindingFlags);
				if ((!anyMushroomRadar && !showTruffleRadar) || meshName.IndexOf("dynamicbush", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				Il2CppSystem.Reflection.FieldInfo field3 = obj6.GetIl2CppType().GetField("blocks", bindingFlags);
				Il2CppSystem.Object obj7 = ((field3 != null) ? field3.GetValue(obj6) : null);
				if (obj7 == null)
				{
					continue;
				}
				int num11 = obj7.GetIl2CppType().GetProperty("Count").GetValue(obj7).Unbox<int>();
				for (int n = 0; n < num11; n++)
				{
					Il2CppSystem.Object block = obj7.GetIl2CppType().GetMethod("get_Item").Invoke(obj7, new Il2CppReferenceArray<Il2CppSystem.Object>(new Il2CppSystem.Object[1] { n }));
					Vector3 blockPos = GetBlockPos(block, bindingFlags);
					string item = $"{blockPos.x:F1}{blockPos.z:F1}";
					if (!hashSet.Contains(item))
					{
						hashSet.Add(item);
						CreateMarker(blockPos, meshName, xRayMaterial, bgMaterial);
					}
				}
			}
		}
	}
}
