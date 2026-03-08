using StringComparison = System.StringComparison;
using UnityEngine;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
	private Vector3? FindClosestAvailableNode()
	{
		if (!isRadarActive || radarContainer == null)
		{
			return null;
		}
		GameObject player = GetPlayer();
		if (player == null)
		{
			return null;
		}
		Vector3 position = player.transform.position;
		Vector3? result = null;
		float num = float.MaxValue;
		float num2 = 2f * 2f;
		float unscaledTime = Time.unscaledTime;
		expiredVectorKeys.Clear();
		foreach (System.Collections.Generic.KeyValuePair<Vector3, float> recentlyVisitedNode in recentlyVisitedNodes)
		{
			if (unscaledTime >= recentlyVisitedNode.Value)
			{
				expiredVectorKeys.Add(recentlyVisitedNode.Key);
			}
		}
		for (int i = 0; i < expiredVectorKeys.Count; i++)
		{
			recentlyVisitedNodes.Remove(expiredVectorKeys[i]);
		}
		if (showOreRadar)
		{
			Vector3[] array = orePositions;
			foreach (Vector3 vector in array)
			{
				if (oreCooldowns.ContainsKey(vector) && unscaledTime < oreCooldowns[vector])
				{
					continue;
				}
				bool flag = false;
				foreach (Vector3 key in recentlyVisitedNodes.Keys)
				{
					if ((vector - key).sqrMagnitude < num2)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					float sqrMagnitude = (position - vector).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						result = vector;
					}
				}
			}
		}
		if (showStoneRadar)
		{
			Vector3[] array = stonePositions;
			foreach (Vector3 vector2 in array)
			{
				if (stoneCooldowns.ContainsKey(vector2) && unscaledTime < stoneCooldowns[vector2])
				{
					continue;
				}
				bool flag2 = false;
				foreach (Vector3 key2 in recentlyVisitedNodes.Keys)
				{
					if ((vector2 - key2).sqrMagnitude < num2)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					float sqrMagnitude2 = (position - vector2).sqrMagnitude;
					if (sqrMagnitude2 < num)
					{
						num = sqrMagnitude2;
						result = vector2;
					}
				}
			}
		}
		for (int j = 0; j < radarContainer.transform.childCount; j++)
		{
			Transform child = radarContainer.transform.GetChild(j);
			if (child == null)
			{
				continue;
			}
			GameObject gameObject = child.gameObject;
			TextMesh componentInChildren = gameObject.GetComponentInChildren<TextMesh>();
			if (componentInChildren == null)
			{
				continue;
			}
			string text = componentInChildren.text;
			if (text.Contains("[CD]") || text.Contains("Ore") || text.Contains("Stone") || pendingDestroyMarkerObjects.Contains(gameObject))
			{
				continue;
			}
			bool flag3 = false;
			foreach (Vector3 key3 in recentlyVisitedNodes.Keys)
			{
				if ((child.position - key3).sqrMagnitude < num2)
				{
					flag3 = true;
					break;
				}
			}
			if (flag3)
			{
				continue;
			}
			bool flag4 = false;
			if ((showOysterRadar && text.Contains("Oyster")) || (showButtonRadar && text.Contains("Button")) || (showPennyBunRadar && text.Contains("Penny Bun")) || (showShiitakeRadar && text.Contains("Shiitake")) || (showTruffleRadar && text.Contains("Truffle")))
			{
				flag4 = true;
			}
			else if (text.Contains("Blueberry") && showBlueberryRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Raspberry") && showRaspberryRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Bubble") && showBubbleRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Insect") && showInsectRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Apple") && showAppleRadar)
			{
				flag4 = true;
			}
			else if (text.Contains("Mandarin") && showCustomRadar)
			{
				flag4 = true;
			}
			if (flag4)
			{
				float sqrMagnitude3 = (position - child.position).sqrMagnitude;
				if (sqrMagnitude3 < num)
				{
					num = sqrMagnitude3;
					result = child.position;
				}
			}
		}
		return result;
	}

	private bool IsBubbleLocation(Vector3 targetPos)
	{
		if (!isRadarActive || radarContainer == null)
		{
			return false;
		}
		float num = 5f * 5f;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if (child != null && child.gameObject != null)
			{
				string name = child.gameObject.name;
				if ((name.Contains("Bubble") || name.Contains("bubble")) && (child.position - targetPos).sqrMagnitude < num)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsTreeNode(Vector3 targetPos)
	{
		if (!isRadarActive || radarContainer == null)
		{
			return false;
		}
		float num = 1f;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if (!(child == null))
			{
				TextMesh componentInChildren = child.gameObject.GetComponentInChildren<TextMesh>();
				if (componentInChildren != null && (componentInChildren.text.Contains("Apple") || componentInChildren.text.Contains("Mandarin")) && (child.position - targetPos).sqrMagnitude < num)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsOreNode(Vector3 targetPos)
	{
		Vector3[] array = orePositions;
		float num = 1f;
		for (int i = 0; i < array.Length; i++)
		{
			if ((array[i] - targetPos).sqrMagnitude < num)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsStoneNode(Vector3 targetPos)
	{
		Vector3[] array = stonePositions;
		float num = 1f;
		for (int i = 0; i < array.Length; i++)
		{
			if ((array[i] - targetPos).sqrMagnitude < num)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsInsectNode(Vector3 targetPos)
	{
		if (!isRadarActive || radarContainer == null)
		{
			return false;
		}
		float num = 1f;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if (!(child == null))
			{
				TextMesh componentInChildren = child.gameObject.GetComponentInChildren<TextMesh>();
				if (componentInChildren != null && componentInChildren.text.Contains("Insect") && (child.position - targetPos).sqrMagnitude < num)
				{
					return true;
				}
			}
		}
		return false;
	}
}
