using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
	private const string RuntimeBushComponentTypeName = "XDTLevelAndEntity.Gameplay.Component.Gather.CollectableBushComponent";

	private const string RuntimeTreeComponentTypeName = "XDTLevelAndEntity.Gameplay.Component.Gather.CollectableAdvancedTreeComponent";

	private const string RuntimeCollectableObjectComponentTypeName = "XDTLevelAndEntity.Gameplay.Component.Gather.CollectableObjectComponent";

	private const int RuntimeCollectableComponentSearchDepth = 3;

	private const float RuntimeCollectableRefreshInterval = 0.5f;

	private enum RuntimeCollectableKind
	{
		Unknown,
		Blueberry,
		Raspberry,
		Mandarin,
		Apple
	}

	private sealed class RuntimeCollectableNode
	{
		public ulong UniqueId;

		public int ItemTypeId;

		public Vector3 Position;

		public RuntimeCollectableKind Kind;

		public bool IsTree;

		public bool IsCold;

		public string Signature = "";
	}

	private sealed class RuntimeCollectableGroup
	{
		public string Key = "";

		public bool IsTree;

		public RuntimeCollectableKind Kind;

		public readonly List<RuntimeCollectableNode> Nodes = new List<RuntimeCollectableNode>();

		public int Count => Nodes.Count;

		public Vector2 GetAverageXZ()
		{
			if (Nodes.Count == 0)
			{
				return Vector2.zero;
			}
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < Nodes.Count; i++)
			{
				num += Nodes[i].Position.x;
				num2 += Nodes[i].Position.z;
			}
			return new Vector2(num / (float)Nodes.Count, num2 / (float)Nodes.Count);
		}

		public float GetAverageX()
		{
			return GetAverageXZ().x;
		}
	}

	private readonly List<RuntimeCollectableNode> runtimeCollectableNodes = new List<RuntimeCollectableNode>();

	private readonly Dictionary<ulong, RuntimeCollectableNode> runtimeCollectableNodeById = new Dictionary<ulong, RuntimeCollectableNode>();

	private readonly Dictionary<ulong, float> localCollectableHideUntil = new Dictionary<ulong, float>();

	private readonly List<ulong> expiredCollectableIds = new List<ulong>();

	private readonly Dictionary<int, RuntimeCollectableKind> runtimeCollectableKindByItemType = new Dictionary<int, RuntimeCollectableKind>();

	private readonly Dictionary<string, RuntimeCollectableKind> runtimeCollectableKindBySignature = new Dictionary<string, RuntimeCollectableKind>(StringComparer.Ordinal);

	private float nextRuntimeCollectableRefreshTime;

	private IReadOnlyList<RuntimeCollectableNode> GetRuntimeCollectableNodes(bool force = false)
	{
		float unscaledTime = Time.unscaledTime;
		if (!force && unscaledTime < nextRuntimeCollectableRefreshTime)
		{
			return runtimeCollectableNodes;
		}
		nextRuntimeCollectableRefreshTime = unscaledTime + RuntimeCollectableRefreshInterval;
		RefreshRuntimeCollectableNodes();
		return runtimeCollectableNodes;
	}

	private void RefreshRuntimeCollectableNodes()
	{
		runtimeCollectableNodes.Clear();
		runtimeCollectableNodeById.Clear();
		GameObject[] cachedSceneObjects = GetCachedSceneObjects();
		for (int i = 0; i < cachedSceneObjects.Length; i++)
		{
			GameObject gameObject = cachedSceneObjects[i];
			if (gameObject == null || !gameObject.activeInHierarchy || !gameObject.scene.IsValid() || !TryGetRuntimeCollectableComponent(gameObject, out var component, out var isTree))
			{
				continue;
			}
			RuntimeCollectableNode runtimeCollectableNode = BuildRuntimeCollectableNode(component, isTree);
			if (runtimeCollectableNode == null || runtimeCollectableNode.UniqueId == 0 || runtimeCollectableNodeById.ContainsKey(runtimeCollectableNode.UniqueId))
			{
				continue;
			}
			runtimeCollectableNodes.Add(runtimeCollectableNode);
			runtimeCollectableNodeById[runtimeCollectableNode.UniqueId] = runtimeCollectableNode;
		}
		if (runtimeCollectableNodes.Count == 0)
		{
			runtimeCollectableKindByItemType.Clear();
			runtimeCollectableKindBySignature.Clear();
			return;
		}
		ClassifyRuntimeCollectableNodes(runtimeCollectableNodes);
	}

	private bool TryGetRuntimeCollectableComponent(GameObject gameObject, out Component component, out bool isTree)
	{
		component = null;
		isTree = false;
		Component[] components = gameObject.GetComponents<Component>();
		for (int i = 0; i < components.Length; i++)
		{
			Component component2 = components[i];
			if (component2 == null)
			{
				continue;
			}
			string runtimeTypeName = GetRuntimeTypeName(component2);
			if (string.Equals(runtimeTypeName, RuntimeBushComponentTypeName, StringComparison.Ordinal))
			{
				component = component2;
				return true;
			}
			if (string.Equals(runtimeTypeName, RuntimeTreeComponentTypeName, StringComparison.Ordinal))
			{
				component = component2;
				isTree = true;
				return true;
			}
		}
		return false;
	}

	private RuntimeCollectableNode BuildRuntimeCollectableNode(Component component, bool isTree)
	{
		if (component == null || component.transform == null)
		{
			return null;
		}
		Vector3 position = component.transform.position;
		if (float.IsNaN(position.x) || float.IsNaN(position.y) || float.IsNaN(position.z))
		{
			return null;
		}
		Component runtimeCollectableObjectComponent = GetRuntimeCollectableObjectComponent(component.gameObject);
		ulong num = ResolveRuntimeCollectableUniqueId(component, runtimeCollectableObjectComponent);
		if (num == 0L)
		{
			num = (ulong)component.gameObject.GetInstanceID();
		}
		return new RuntimeCollectableNode
		{
			UniqueId = num,
			ItemTypeId = ResolveRuntimeCollectableItemTypeId(component, runtimeCollectableObjectComponent),
			Position = position,
			IsTree = isTree,
			IsCold = ResolveRuntimeCollectableColdState(component, runtimeCollectableObjectComponent),
			Signature = BuildRuntimeCollectableSignature(component, runtimeCollectableObjectComponent, isTree)
		};
	}

	private Component GetRuntimeCollectableObjectComponent(GameObject gameObject)
	{
		Transform transform = ((gameObject != null) ? gameObject.transform : null);
		for (int i = 0; i < RuntimeCollectableComponentSearchDepth && transform != null; i++)
		{
			if (TryFindComponentByTypeName(transform.gameObject, RuntimeCollectableObjectComponentTypeName, out var component))
			{
				return component;
			}
			transform = transform.parent;
		}
		return null;
	}

	private static ulong ResolveRuntimeCollectableUniqueId(Component component, Component collectableObjectComponent)
	{
		return TryReadUInt64Member(component, "resourceID") ?? TryReadUInt64Member(component, "resourceId") ?? TryReadUInt64Member(collectableObjectComponent, "resourceID") ?? TryReadUInt64Member(collectableObjectComponent, "resourceId") ?? 0uL;
	}

	private static int ResolveRuntimeCollectableItemTypeId(Component component, Component collectableObjectComponent)
	{
		return TryReadInt32Member(component, "itemTypeID") ?? TryReadInt32Member(component, "itemTypeId") ?? TryReadInt32Member(collectableObjectComponent, "itemTypeID") ?? TryReadInt32Member(collectableObjectComponent, "itemTypeId") ?? 0;
	}

	private static bool ResolveRuntimeCollectableColdState(Component component, Component collectableObjectComponent)
	{
		return TryReadBooleanMember(collectableObjectComponent, "inCold") ?? TryReadBooleanMember(component, "inCold") ?? false;
	}

	private static string BuildRuntimeCollectableSignature(Component component, Component collectableObjectComponent, bool isTree)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		AddRuntimeSignatureToken(hashSet, isTree ? "tree" : "bush");
		AddRuntimeSignatureToken(hashSet, GetRuntimeTypeName(component));
		AddRuntimeSignatureToken(hashSet, component.gameObject?.name);
		AddRuntimeTransformTokens(hashSet, component.transform);
		AddRuntimeComponentTypeTokens(hashSet, component.gameObject);
		if (collectableObjectComponent != null)
		{
			AddRuntimeSignatureToken(hashSet, GetRuntimeTypeName(collectableObjectComponent));
			AddRuntimeComponentTypeTokens(hashSet, collectableObjectComponent.gameObject);
		}
		return string.Join("|", hashSet);
	}

	private static void AddRuntimeTransformTokens(HashSet<string> tokens, Transform transform)
	{
		for (int i = 0; i < RuntimeCollectableComponentSearchDepth && transform != null; i++)
		{
			AddRuntimeSignatureToken(tokens, transform.name);
			transform = transform.parent;
		}
	}

	private static void AddRuntimeComponentTypeTokens(HashSet<string> tokens, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return;
		}
		try
		{
			Component[] components = gameObject.GetComponents<Component>();
			for (int i = 0; i < components.Length; i++)
			{
				Component component = components[i];
				if (component != null)
				{
					AddRuntimeSignatureToken(tokens, GetRuntimeTypeName(component));
				}
			}
		}
		catch
		{
		}
	}

	private static void AddRuntimeSignatureToken(HashSet<string> tokens, string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		string text = value.Trim();
		if (text.Length != 0)
		{
			tokens.Add(text);
		}
	}

	private static string GetRuntimeTypeName(object target)
	{
		if (target == null)
		{
			return "";
		}
		try
		{
			if (target is Component component)
			{
				Il2CppSystem.Type il2CppType = component.GetIl2CppType();
				if (il2CppType != null && !string.IsNullOrEmpty(il2CppType.FullName))
				{
					return il2CppType.FullName;
				}
			}
		}
		catch
		{
		}
		try
		{
			Type type = target.GetType();
			return type.FullName ?? type.Name;
		}
		catch
		{
			return "";
		}
	}

	private bool TryFindComponentByTypeName(GameObject gameObject, string typeName, out Component component)
	{
		component = null;
		if (gameObject == null)
		{
			return false;
		}
		try
		{
			Component[] components = gameObject.GetComponents<Component>();
			for (int i = 0; i < components.Length; i++)
			{
				Component component2 = components[i];
				if (component2 != null && string.Equals(GetRuntimeTypeName(component2), typeName, StringComparison.Ordinal))
				{
					component = component2;
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void ClassifyRuntimeCollectableNodes(List<RuntimeCollectableNode> nodes)
	{
		Dictionary<string, RuntimeCollectableGroup> dictionary = new Dictionary<string, RuntimeCollectableGroup>(StringComparer.Ordinal);
		for (int i = 0; i < nodes.Count; i++)
		{
			RuntimeCollectableNode runtimeCollectableNode = nodes[i];
			runtimeCollectableNode.Kind = ResolveRuntimeCollectableKind(runtimeCollectableNode);
			string runtimeCollectableGroupKey = GetRuntimeCollectableGroupKey(runtimeCollectableNode);
			if (!dictionary.TryGetValue(runtimeCollectableGroupKey, out var value))
			{
				value = new RuntimeCollectableGroup
				{
					Key = runtimeCollectableGroupKey,
					IsTree = runtimeCollectableNode.IsTree
				};
				dictionary[runtimeCollectableGroupKey] = value;
			}
			value.Nodes.Add(runtimeCollectableNode);
			if (runtimeCollectableNode.Kind != 0)
			{
				value.Kind = runtimeCollectableNode.Kind;
			}
		}
		List<RuntimeCollectableGroup> list = new List<RuntimeCollectableGroup>();
		List<RuntimeCollectableGroup> list2 = new List<RuntimeCollectableGroup>();
		foreach (RuntimeCollectableGroup value2 in dictionary.Values)
		{
			if (value2.IsTree)
			{
				list2.Add(value2);
			}
			else
			{
				list.Add(value2);
			}
		}
		ResolveRuntimeCollectableGroups(list, RuntimeCollectableKind.Blueberry, RuntimeCollectableKind.Raspberry, primaryByHigherX: false);
		ResolveRuntimeCollectableGroups(list2, RuntimeCollectableKind.Apple, RuntimeCollectableKind.Mandarin, primaryByHigherX: true);
		ApplyRuntimeCollectableGroupKinds(list);
		ApplyRuntimeCollectableGroupKinds(list2);
	}

	private RuntimeCollectableKind ResolveRuntimeCollectableKind(RuntimeCollectableNode node)
	{
		if (node.ItemTypeId != 0 && runtimeCollectableKindByItemType.TryGetValue(node.ItemTypeId, out var value) && value != 0)
		{
			return value;
		}
		if (!string.IsNullOrEmpty(node.Signature) && runtimeCollectableKindBySignature.TryGetValue(node.Signature, out var value2) && value2 != 0)
		{
			return value2;
		}
		return DetectRuntimeCollectableKind(node.Signature);
	}

	private void ApplyRuntimeCollectableGroupKinds(List<RuntimeCollectableGroup> groups)
	{
		for (int i = 0; i < groups.Count; i++)
		{
			RuntimeCollectableGroup runtimeCollectableGroup = groups[i];
			if (runtimeCollectableGroup.Kind == RuntimeCollectableKind.Unknown)
			{
				continue;
			}
			CacheRuntimeCollectableGroupKind(runtimeCollectableGroup);
			for (int j = 0; j < runtimeCollectableGroup.Nodes.Count; j++)
			{
				runtimeCollectableGroup.Nodes[j].Kind = runtimeCollectableGroup.Kind;
			}
		}
	}

	private void CacheRuntimeCollectableGroupKind(RuntimeCollectableGroup group)
	{
		for (int i = 0; i < group.Nodes.Count; i++)
		{
			RuntimeCollectableNode runtimeCollectableNode = group.Nodes[i];
			if (runtimeCollectableNode.ItemTypeId != 0)
			{
				runtimeCollectableKindByItemType[runtimeCollectableNode.ItemTypeId] = group.Kind;
			}
			if (!string.IsNullOrEmpty(runtimeCollectableNode.Signature))
			{
				runtimeCollectableKindBySignature[runtimeCollectableNode.Signature] = group.Kind;
			}
		}
	}

	private static string GetRuntimeCollectableGroupKey(RuntimeCollectableNode node)
	{
		if (node.ItemTypeId != 0)
		{
			return "item:" + node.ItemTypeId.ToString(CultureInfo.InvariantCulture);
		}
		if (!string.IsNullOrEmpty(node.Signature))
		{
			return "sig:" + node.Signature;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1:0.##}:{2:0.##}:{3:0.##}", node.IsTree ? "tree" : "bush", node.Position.x, node.Position.y, node.Position.z);
	}

	private static RuntimeCollectableKind DetectRuntimeCollectableKind(string descriptor)
	{
		if (string.IsNullOrWhiteSpace(descriptor))
		{
			return RuntimeCollectableKind.Unknown;
		}
		string text = descriptor.ToLowerInvariant();
		if (text.Contains("blueberry") || text.Contains("blue berry") || text.Contains("bberry"))
		{
			return RuntimeCollectableKind.Blueberry;
		}
		if (text.Contains("raspberry") || text.Contains("rasp berry") || text.Contains("rberry"))
		{
			return RuntimeCollectableKind.Raspberry;
		}
		if (text.Contains("mandarin") || text.Contains("orange") || text.Contains("m_tree") || text.Contains("mtree") || text.Contains("citrus"))
		{
			return RuntimeCollectableKind.Mandarin;
		}
		if (text.Contains("apple") || text.Contains("a_tree") || text.Contains("atree"))
		{
			return RuntimeCollectableKind.Apple;
		}
		return RuntimeCollectableKind.Unknown;
	}

	private static void ResolveRuntimeCollectableGroups(List<RuntimeCollectableGroup> groups, RuntimeCollectableKind primaryKind, RuntimeCollectableKind secondaryKind, bool primaryByHigherX)
	{
		List<RuntimeCollectableGroup> list = new List<RuntimeCollectableGroup>();
		for (int i = 0; i < groups.Count; i++)
		{
			if (groups[i].Kind == RuntimeCollectableKind.Unknown)
			{
				list.Add(groups[i]);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		if (TryAssignUnknownRuntimeCollectableGroupsFromKnownCenters(groups, list, primaryKind, secondaryKind))
		{
			return;
		}
		if (list.Count == 1)
		{
			list[0].Kind = ResolveSingleUnknownRuntimeCollectableGroupKind(groups, list[0], primaryKind, secondaryKind, primaryByHigherX);
			return;
		}
		ResolveUnknownRuntimeCollectableGroupsByClusters(list, primaryKind, secondaryKind, primaryByHigherX);
	}

	private static bool TryAssignUnknownRuntimeCollectableGroupsFromKnownCenters(List<RuntimeCollectableGroup> groups, List<RuntimeCollectableGroup> unknownGroups, RuntimeCollectableKind primaryKind, RuntimeCollectableKind secondaryKind)
	{
		if (!TryGetRuntimeCollectableWeightedCenter(groups, primaryKind, out var center) || !TryGetRuntimeCollectableWeightedCenter(groups, secondaryKind, out var center2))
		{
			return false;
		}
		for (int i = 0; i < unknownGroups.Count; i++)
		{
			RuntimeCollectableGroup runtimeCollectableGroup = unknownGroups[i];
			Vector2 averageXZ = runtimeCollectableGroup.GetAverageXZ();
			runtimeCollectableGroup.Kind = (((averageXZ - center).sqrMagnitude <= (averageXZ - center2).sqrMagnitude) ? primaryKind : secondaryKind);
		}
		return true;
	}

	private static RuntimeCollectableKind ResolveSingleUnknownRuntimeCollectableGroupKind(List<RuntimeCollectableGroup> groups, RuntimeCollectableGroup unknownGroup, RuntimeCollectableKind primaryKind, RuntimeCollectableKind secondaryKind, bool primaryByHigherX)
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < groups.Count; i++)
		{
			RuntimeCollectableKind kind = groups[i].Kind;
			if (kind == primaryKind)
			{
				flag = true;
			}
			else if (kind == secondaryKind)
			{
				flag2 = true;
			}
		}
		if (flag && !flag2)
		{
			return secondaryKind;
		}
		if (!flag && flag2)
		{
			return primaryKind;
		}
		if (!primaryByHigherX)
		{
			return primaryKind;
		}
		return (unknownGroup.GetAverageX() >= 0f) ? primaryKind : secondaryKind;
	}

	private static void ResolveUnknownRuntimeCollectableGroupsByClusters(List<RuntimeCollectableGroup> groups, RuntimeCollectableKind primaryKind, RuntimeCollectableKind secondaryKind, bool primaryByHigherX)
	{
		if (groups.Count == 0)
		{
			return;
		}
		if (groups.Count == 1)
		{
			groups[0].Kind = (primaryByHigherX ? ((groups[0].GetAverageX() >= 0f) ? primaryKind : secondaryKind) : primaryKind);
			return;
		}
		GetInitialRuntimeCollectableCenters(groups, out var center, out var center2);
		List<RuntimeCollectableGroup> list = new List<RuntimeCollectableGroup>();
		List<RuntimeCollectableGroup> list2 = new List<RuntimeCollectableGroup>();
		for (int i = 0; i < 4; i++)
		{
			list.Clear();
			list2.Clear();
			for (int j = 0; j < groups.Count; j++)
			{
				RuntimeCollectableGroup runtimeCollectableGroup = groups[j];
				Vector2 averageXZ = runtimeCollectableGroup.GetAverageXZ();
				if ((averageXZ - center).sqrMagnitude <= (averageXZ - center2).sqrMagnitude)
				{
					list.Add(runtimeCollectableGroup);
				}
				else
				{
					list2.Add(runtimeCollectableGroup);
				}
			}
			if (list.Count == 0 || list2.Count == 0)
			{
				SplitRuntimeCollectableGroupsByX(groups, list, list2);
			}
			center = GetRuntimeCollectableWeightedCenter(list);
			center2 = GetRuntimeCollectableWeightedCenter(list2);
		}
		if (list.Count == 0 || list2.Count == 0)
		{
			SplitRuntimeCollectableGroupsByX(groups, list, list2);
		}
		bool flag = (!primaryByHigherX) ? (GetRuntimeCollectableTotalCount(list) >= GetRuntimeCollectableTotalCount(list2)) : (GetRuntimeCollectableWeightedCenter(list).x >= GetRuntimeCollectableWeightedCenter(list2).x);
		AssignRuntimeCollectableKind(list, flag ? primaryKind : secondaryKind);
		AssignRuntimeCollectableKind(list2, flag ? secondaryKind : primaryKind);
	}

	private static void GetInitialRuntimeCollectableCenters(List<RuntimeCollectableGroup> groups, out Vector2 centerA, out Vector2 centerB)
	{
		centerA = groups[0].GetAverageXZ();
		centerB = groups[groups.Count - 1].GetAverageXZ();
		float num = -1f;
		for (int i = 0; i < groups.Count; i++)
		{
			Vector2 averageXZ = groups[i].GetAverageXZ();
			for (int j = i + 1; j < groups.Count; j++)
			{
				Vector2 averageXZ2 = groups[j].GetAverageXZ();
				float sqrMagnitude = (averageXZ - averageXZ2).sqrMagnitude;
				if (sqrMagnitude > num)
				{
					num = sqrMagnitude;
					centerA = averageXZ;
					centerB = averageXZ2;
				}
			}
		}
	}

	private static void SplitRuntimeCollectableGroupsByX(List<RuntimeCollectableGroup> groups, List<RuntimeCollectableGroup> first, List<RuntimeCollectableGroup> second)
	{
		List<RuntimeCollectableGroup> list = new List<RuntimeCollectableGroup>(groups);
		list.Sort((RuntimeCollectableGroup a, RuntimeCollectableGroup b) => a.GetAverageX().CompareTo(b.GetAverageX()));
		first.Clear();
		second.Clear();
		int num = Math.Max(1, list.Count / 2);
		for (int i = 0; i < list.Count; i++)
		{
			if (i < num)
			{
				first.Add(list[i]);
			}
			else
			{
				second.Add(list[i]);
			}
		}
		if (second.Count == 0 && first.Count > 1)
		{
			second.Add(first[first.Count - 1]);
			first.RemoveAt(first.Count - 1);
		}
	}

	private static bool TryGetRuntimeCollectableWeightedCenter(List<RuntimeCollectableGroup> groups, RuntimeCollectableKind kind, out Vector2 center)
	{
		List<RuntimeCollectableGroup> list = new List<RuntimeCollectableGroup>();
		for (int i = 0; i < groups.Count; i++)
		{
			if (groups[i].Kind == kind)
			{
				list.Add(groups[i]);
			}
		}
		if (list.Count == 0)
		{
			center = Vector2.zero;
			return false;
		}
		center = GetRuntimeCollectableWeightedCenter(list);
		return true;
	}

	private static Vector2 GetRuntimeCollectableWeightedCenter(List<RuntimeCollectableGroup> groups)
	{
		if (groups.Count == 0)
		{
			return Vector2.zero;
		}
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		for (int i = 0; i < groups.Count; i++)
		{
			RuntimeCollectableGroup runtimeCollectableGroup = groups[i];
			Vector2 averageXZ = runtimeCollectableGroup.GetAverageXZ();
			int count = runtimeCollectableGroup.Count;
			num += averageXZ.x * (float)count;
			num2 += averageXZ.y * (float)count;
			num3 += count;
		}
		if (num3 <= 0)
		{
			return Vector2.zero;
		}
		return new Vector2(num / (float)num3, num2 / (float)num3);
	}

	private static int GetRuntimeCollectableTotalCount(List<RuntimeCollectableGroup> groups)
	{
		int num = 0;
		for (int i = 0; i < groups.Count; i++)
		{
			num += groups[i].Count;
		}
		return num;
	}

	private static void AssignRuntimeCollectableKind(List<RuntimeCollectableGroup> groups, RuntimeCollectableKind kind)
	{
		for (int i = 0; i < groups.Count; i++)
		{
			groups[i].Kind = kind;
		}
	}

	private bool IsRuntimeCollectableEnabled(RuntimeCollectableKind kind)
	{
		return kind switch
		{
			RuntimeCollectableKind.Blueberry => showBlueberryRadar,
			RuntimeCollectableKind.Raspberry => showRaspberryRadar,
			RuntimeCollectableKind.Mandarin => showCustomRadar,
			RuntimeCollectableKind.Apple => showAppleRadar,
			_ => false,
		};
	}

	private static string GetRuntimeCollectableMarkerName(RuntimeCollectableKind kind, bool cooldown)
	{
		return kind switch
		{
			RuntimeCollectableKind.Blueberry => cooldown ? "blueberry_cooldown" : "blueberry",
			RuntimeCollectableKind.Raspberry => cooldown ? "raspberry_cooldown" : "raspberry",
			RuntimeCollectableKind.Mandarin => cooldown ? "mandarin_cooldown" : "mandarin",
			RuntimeCollectableKind.Apple => cooldown ? "apple_cooldown" : "apple",
			_ => "",
		};
	}

	private bool IsRuntimeCollectableLocallyHidden(ulong uniqueId, float currentTime)
	{
		return localCollectableHideUntil.TryGetValue(uniqueId, out var value) && currentTime < value;
	}

	private RuntimeCollectableNode FindNearestRuntimeCollectableNode(Vector3 origin, RuntimeCollectableKind kind, float maxDistance, bool requireTree = false, bool includeLocallyHidden = false)
	{
		float num = maxDistance * maxDistance;
		float unscaledTime = Time.unscaledTime;
		RuntimeCollectableNode result = null;
		IReadOnlyList<RuntimeCollectableNode> runtimeCollectableNodes = GetRuntimeCollectableNodes();
		for (int i = 0; i < runtimeCollectableNodes.Count; i++)
		{
			RuntimeCollectableNode runtimeCollectableNode = runtimeCollectableNodes[i];
			if ((kind != 0 && runtimeCollectableNode.Kind != kind) || runtimeCollectableNode.Kind == 0)
			{
				continue;
			}
			if (requireTree && !runtimeCollectableNode.IsTree)
			{
				continue;
			}
			if (!includeLocallyHidden && IsRuntimeCollectableLocallyHidden(runtimeCollectableNode.UniqueId, unscaledTime))
			{
				continue;
			}
			float sqrMagnitude = (origin - runtimeCollectableNode.Position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = runtimeCollectableNode;
			}
		}
		return result;
	}

	private RuntimeCollectableKind GetRuntimeCollectableKindAtPosition(Vector3 position, float maxDistance = 3f, bool requireTree = false)
	{
		RuntimeCollectableNode nearestRuntimeCollectableNode = FindNearestRuntimeCollectableNode(position, RuntimeCollectableKind.Unknown, maxDistance, requireTree, includeLocallyHidden: true);
		return nearestRuntimeCollectableNode?.Kind ?? RuntimeCollectableKind.Unknown;
	}

	private bool TryMarkNearestRuntimeCollectableCollected(RuntimeCollectableKind kind, float maxDistance = 5f)
	{
		Camera main = Camera.main;
		Transform transform = ((main != null) ? main.transform : null);
		if (transform == null)
		{
			return false;
		}
		RuntimeCollectableNode nearestRuntimeCollectableNode = FindNearestRuntimeCollectableNode(transform.position, kind, maxDistance, kind == RuntimeCollectableKind.Apple || kind == RuntimeCollectableKind.Mandarin, includeLocallyHidden: true);
		return MarkRuntimeCollectableLocally(nearestRuntimeCollectableNode);
	}

	private bool TryMarkRuntimeCollectableCollectedAt(Vector3 position, float maxDistance = 3f, bool requireTree = false)
	{
		RuntimeCollectableNode nearestRuntimeCollectableNode = FindNearestRuntimeCollectableNode(position, RuntimeCollectableKind.Unknown, maxDistance, requireTree, includeLocallyHidden: true);
		return MarkRuntimeCollectableLocally(nearestRuntimeCollectableNode);
	}

	private bool MarkRuntimeCollectableLocally(RuntimeCollectableNode node)
	{
		if (node == null || node.Kind == RuntimeCollectableKind.Unknown)
		{
			return false;
		}
		localCollectableHideUntil[node.UniqueId] = Time.unscaledTime + 4f;
		RunRadar();
		return true;
	}

	private static int? TryReadInt32Member(object target, string memberName)
	{
		object memberValue = TryReadMemberValue(target, memberName);
		if (memberValue == null)
		{
			return null;
		}
		try
		{
			return Convert.ToInt32(memberValue, CultureInfo.InvariantCulture);
		}
		catch
		{
			return null;
		}
	}

	private static bool? TryReadBooleanMember(object target, string memberName)
	{
		object memberValue = TryReadMemberValue(target, memberName);
		if (memberValue == null)
		{
			return null;
		}
		try
		{
			return Convert.ToBoolean(memberValue, CultureInfo.InvariantCulture);
		}
		catch
		{
			return null;
		}
	}
}
