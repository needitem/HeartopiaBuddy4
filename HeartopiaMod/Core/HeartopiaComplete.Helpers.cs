using System;
using System.Globalization;
using StringComparison = System.StringComparison;
using Il2CppSystem.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
	private void ClickButtonIfExists(string path)
	{
		GameObject gameObject = FindCachedObject(path);
		if (!(gameObject == null))
		{
			Button component = gameObject.GetComponent<Button>();
			if (component != null && gameObject.activeInHierarchy && component.interactable)
			{
				component.onClick.Invoke();
			}
		}
	}

	private void ClickGameObject(string path)
	{
		GameObject gameObject = FindCachedObject(path);
		if (!(gameObject == null) && gameObject.activeInHierarchy)
		{
			Button button = gameObject.GetComponent<Button>();
			if (button == null)
			{
				button = gameObject.GetComponentInParent<Button>();
			}
			if (button != null && button.interactable)
			{
				button.onClick.Invoke();
				return;
			}
			PointerEventData eventData = new PointerEventData(EventSystem.current);
			ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.pointerClickHandler);
		}
	}

	private void FireClickAtScreenPos(Vector2 pos, string type = "Click")
	{
		if (EventSystem.current == null)
		{
			return;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = pos;
		Il2CppSystem.Collections.Generic.List<RaycastResult> list = new Il2CppSystem.Collections.Generic.List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		if (list.Count != 0)
		{
			if (type == "Down")
			{
				ExecuteEvents.Execute(list[0].gameObject, pointerEventData, ExecuteEvents.pointerDownHandler);
			}
			else if (type == "Up")
			{
				ExecuteEvents.Execute(list[0].gameObject, pointerEventData, ExecuteEvents.pointerUpHandler);
			}
			else
			{
				ExecuteEvents.Execute(list[0].gameObject, pointerEventData, ExecuteEvents.pointerClickHandler);
			}
		}
	}

	private void ClickActiveSpriteImage(string spriteName)
	{
		if (!TryGetActiveSpriteImage(spriteName, out var image))
		{
			return;
		}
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
	}

	private void RunBypassLogic(bool shouldHide)
	{
		bool targetState = !shouldHide;
		ManageObject(ref cacheStatusAnim, "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation", targetState);
		ManageObject(ref cacheCookUI, "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_normal@list", targetState);
		ManageObject(ref cacheSkeletonBody, "p_player_skeleton(Clone)/sk_player_player_skeleton", targetState);
	}

	private void ManageObject(ref GameObject cached, string path, bool targetState)
	{
		if (cached == null)
		{
			cached = FindCachedObject(path);
		}
		if (cached != null && cached.activeSelf != targetState)
		{
			cached.SetActive(targetState);
		}
	}

	private GameObject FindCachedObject(string path, float retryInterval = CachedObjectRetryInterval)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		if (objectPathCache.TryGetValue(path, out var value) && value != null)
		{
			return value;
		}
		float unscaledTime = Time.unscaledTime;
		if (objectPathNextLookupTime.TryGetValue(path, out var value2) && unscaledTime < value2)
		{
			return null;
		}
		GameObject gameObject = GameObject.Find(path);
		objectPathNextLookupTime[path] = unscaledTime + retryInterval;
		if (gameObject != null)
		{
			objectPathCache[path] = gameObject;
		}
		else
		{
			objectPathCache.Remove(path);
		}
		return gameObject;
	}

	private T FindCachedComponent<T>(string path, float retryInterval = CachedObjectRetryInterval) where T : Component
	{
		GameObject gameObject = FindCachedObject(path, retryInterval);
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponent<T>();
	}

	private void ResetInteractionButtonComponentCache()
	{
		cachedInteractionButtonSource = null;
		cachedInteractionButtonImage = null;
		cachedInteractionButtonButton = null;
	}

	private bool TryGetInteractionButtonState(out Button button, out string spriteName)
	{
		button = null;
		spriteName = null;
		GameObject interactionButton = GetInteractionButton();
		if (interactionButton == null || !interactionButton.activeInHierarchy)
		{
			ResetInteractionButtonComponentCache();
			return false;
		}
		if (cachedInteractionButtonSource != interactionButton)
		{
			cachedInteractionButtonSource = interactionButton;
			cachedInteractionButtonImage = interactionButton.GetComponent<Image>();
			cachedInteractionButtonButton = interactionButton.GetComponent<Button>();
		}
		else
		{
			if (cachedInteractionButtonImage == null)
			{
				cachedInteractionButtonImage = interactionButton.GetComponent<Image>();
			}
			if (cachedInteractionButtonButton == null)
			{
				cachedInteractionButtonButton = interactionButton.GetComponent<Button>();
			}
		}
		if (cachedInteractionButtonImage == null || cachedInteractionButtonImage.sprite == null)
		{
			return false;
		}
		button = cachedInteractionButtonButton;
		spriteName = cachedInteractionButtonImage.sprite.name;
		return true;
	}

	private bool TryGetInteractionButtonButton(string spritePattern, out Button button)
	{
		button = null;
		if (!TryGetInteractionButtonState(out var button2, out var spriteName) || spriteName.IndexOf(spritePattern, StringComparison.OrdinalIgnoreCase) < 0)
		{
			return false;
		}
		button = button2;
		return button != null;
	}

	private static bool TryReadXdTextValue(GameObject source, ref Component cachedComponent, ref PropertyInfo cachedTextProperty, out string value)
	{
		value = "";
		if (source == null)
		{
			return false;
		}
		if (cachedComponent == null || cachedTextProperty == null)
		{
			cachedComponent = null;
			cachedTextProperty = null;
			foreach (Component component in source.GetComponents<Component>())
			{
				if (component == null)
				{
					continue;
				}
				Il2CppSystem.Type il2CppType = component.GetIl2CppType();
				if (il2CppType.Name != "XDText")
				{
					continue;
				}
				PropertyInfo property = il2CppType.GetProperty("text");
				if (property == null)
				{
					return false;
				}
				cachedComponent = component;
				cachedTextProperty = property;
				break;
			}
		}
		if (cachedComponent == null || cachedTextProperty == null)
		{
			return false;
		}
		try
		{
			value = cachedTextProperty.GetValue(cachedComponent)?.ToString() ?? "";
			return true;
		}
		catch
		{
			cachedComponent = null;
			cachedTextProperty = null;
			return false;
		}
	}

	private static System.ReadOnlySpan<char> TrimWhitespace(System.ReadOnlySpan<char> value)
	{
		int num = 0;
		int num2 = value.Length - 1;
		while (num <= num2 && char.IsWhiteSpace(value[num]))
		{
			num++;
		}
		while (num2 >= num && char.IsWhiteSpace(value[num2]))
		{
			num2--;
		}
		return (num > num2) ? System.ReadOnlySpan<char>.Empty : value.Slice(num, num2 - num + 1);
	}

	private static bool TryParseEnergyText(string text, out int current, out int max)
	{
		current = -1;
		max = -1;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		System.ReadOnlySpan<char> readOnlySpan = text.AsSpan();
		int num = readOnlySpan.IndexOf('/');
		if (num <= 0 || num >= readOnlySpan.Length - 1)
		{
			return false;
		}
		System.ReadOnlySpan<char> s = TrimWhitespace(readOnlySpan.Slice(0, num));
		System.ReadOnlySpan<char> s2 = TrimWhitespace(readOnlySpan.Slice(num + 1));
		return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out current) && int.TryParse(s2, NumberStyles.Integer, CultureInfo.InvariantCulture, out max);
	}

	private void RefreshActiveImageCache(bool force = false)
	{
		float unscaledTime = Time.unscaledTime;
		if (!force && activeImageCacheValid && unscaledTime < nextActiveImageRefreshTime)
		{
			return;
		}
		cachedActiveImages = UnityEngine.Object.FindObjectsOfType<Image>();
		cachedActiveSpriteImages.Clear();
		for (int i = 0; i < cachedActiveImages.Length; i++)
		{
			Image image = cachedActiveImages[i];
			if (image != null && image.sprite != null && image.gameObject.activeInHierarchy && !cachedActiveSpriteImages.ContainsKey(image.sprite.name))
			{
				cachedActiveSpriteImages[image.sprite.name] = image;
			}
		}
		activeImageCacheValid = true;
		nextActiveImageRefreshTime = unscaledTime + ActiveImageCacheRefreshInterval;
	}

	private GameObject[] GetCachedSceneObjects(bool force = false)
	{
		float unscaledTime = Time.unscaledTime;
		if (!force && unscaledTime < nextSceneObjectRefreshTime)
		{
			return cachedSceneObjects;
		}
		cachedSceneObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();
		nextSceneObjectRefreshTime = unscaledTime + SceneObjectCacheRefreshInterval;
		return cachedSceneObjects;
	}

	private bool TryGetActiveSpriteImage(string spriteName, out Image image)
	{
		RefreshActiveImageCache();
		if (cachedActiveSpriteImages.TryGetValue(spriteName, out image) && image != null && image.sprite != null && image.gameObject.activeInHierarchy)
		{
			return true;
		}
		RefreshActiveImageCache(force: true);
		if (cachedActiveSpriteImages.TryGetValue(spriteName, out image) && image != null && image.sprite != null && image.gameObject.activeInHierarchy)
		{
			return true;
		}
		image = null;
		return false;
	}

	private bool TryClickActiveSpriteHierarchy(string spriteName)
	{
		if (!TryGetActiveSpriteImage(spriteName, out var image))
		{
			return false;
		}
		Transform transform = image.transform;
		for (int i = 0; i < 5; i++)
		{
			if (transform == null)
			{
				break;
			}
			if (SimulateClick(transform.gameObject))
			{
				return true;
			}
			transform = transform.parent;
		}
		return false;
	}

	private static bool IsFoodSpriteName(string value)
	{
		return value.IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0 || value.IndexOf("fruit", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private void RemoveDiscoveredFoodEntries()
	{
		for (int i = discoveredItems.Count - 1; i >= 0; i--)
		{
			string text = discoveredItems[i];
			if (IsFoodSpriteName(text))
			{
				discoveredItems.RemoveAt(i);
				slotCache.Remove(text);
			}
		}
	}

	private System.Collections.Generic.List<string> GetDiscoveredFoodEntries()
	{
		System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>();
		for (int i = 0; i < discoveredItems.Count; i++)
		{
			string item = discoveredItems[i];
			if (IsFoodSpriteName(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private GameObject GetTrackedMarkerTarget(GameObject marker)
	{
		if (markerToTarget.TryGetValue(marker, out var value))
		{
			return value;
		}
		foreach (System.Collections.Generic.KeyValuePair<GameObject, GameObject> markerToTarget2 in markerToTarget)
		{
			if (markerToTarget2.Key == marker || (markerToTarget2.Key != null && markerToTarget2.Key.name == marker.name))
			{
				return markerToTarget2.Value;
			}
		}
		return null;
	}

	private void RemoveTrackedMarker(GameObject marker)
	{
		if (marker == null)
		{
			return;
		}
		markerToTarget.Remove(marker);
		GameObject gameObject = null;
		foreach (System.Collections.Generic.KeyValuePair<GameObject, GameObject> markerToTarget2 in markerToTarget)
		{
			if (markerToTarget2.Key == marker || (markerToTarget2.Key != null && markerToTarget2.Key.name == marker.name))
			{
				gameObject = markerToTarget2.Key;
				break;
			}
		}
		if (gameObject != null)
		{
			markerToTarget.Remove(gameObject);
		}
		int key = 0;
		bool flag = false;
		foreach (System.Collections.Generic.KeyValuePair<int, GameObject> trackedObjectMarker in trackedObjectMarkers)
		{
			if (trackedObjectMarker.Value == marker)
			{
				key = trackedObjectMarker.Key;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			trackedObjectMarkers.Remove(key);
		}
	}

	private void RemoveNullMarkerTargets()
	{
		staleMarkerKeys.Clear();
		foreach (System.Collections.Generic.KeyValuePair<GameObject, GameObject> item in markerToTarget)
		{
			if (item.Key == null || item.Value == null)
			{
				staleMarkerKeys.Add(item.Key);
			}
		}
		for (int i = 0; i < staleMarkerKeys.Count; i++)
		{
			markerToTarget.Remove(staleMarkerKeys[i]);
		}
	}

	private void RemoveNullTrackedObjectMarkers()
	{
		staleTrackedMarkerIds.Clear();
		foreach (System.Collections.Generic.KeyValuePair<int, GameObject> trackedObjectMarker in trackedObjectMarkers)
		{
			if (trackedObjectMarker.Value == null)
			{
				staleTrackedMarkerIds.Add(trackedObjectMarker.Key);
			}
		}
		for (int i = 0; i < staleTrackedMarkerIds.Count; i++)
		{
			trackedObjectMarkers.Remove(staleTrackedMarkerIds[i]);
		}
	}

	private void RemoveTrackedMarkers(System.Func<GameObject, bool> targetPredicate)
	{
		markerCleanupMarkers.Clear();
		staleTrackedMarkerIds.Clear();
		foreach (System.Collections.Generic.KeyValuePair<int, GameObject> item in trackedObjectMarkers)
		{
			GameObject value = item.Value;
			if (!(value != null) || !value.name.StartsWith("TrackedMarker_"))
			{
				continue;
			}
			GameObject trackedMarkerTarget = GetTrackedMarkerTarget(value);
			if (trackedMarkerTarget != null && targetPredicate(trackedMarkerTarget))
			{
				markerCleanupMarkers.Add(value);
				staleTrackedMarkerIds.Add(item.Key);
			}
		}
		for (int i = 0; i < markerCleanupMarkers.Count; i++)
		{
			GameObject gameObject = markerCleanupMarkers[i];
			markerToTarget.Remove(gameObject);
			UnityEngine.Object.Destroy(gameObject);
		}
		for (int j = 0; j < staleTrackedMarkerIds.Count; j++)
		{
			trackedObjectMarkers.Remove(staleTrackedMarkerIds[j]);
		}
	}

	private bool RemoveExpiredCooldownEntries(System.Collections.Generic.Dictionary<int, float> cooldowns, System.Collections.Generic.Dictionary<int, float> hideUntil, System.Collections.Generic.Dictionary<int, float> justCollected, float currentTime)
	{
		expiredIntKeys.Clear();
		foreach (System.Collections.Generic.KeyValuePair<int, float> cooldown in cooldowns)
		{
			if (currentTime >= cooldown.Value)
			{
				expiredIntKeys.Add(cooldown.Key);
			}
		}
		for (int i = 0; i < expiredIntKeys.Count; i++)
		{
			int num = expiredIntKeys[i];
			cooldowns.Remove(num);
			hideUntil.Remove(num);
			justCollected.Remove(num);
		}
		return expiredIntKeys.Count > 0;
	}

	private bool RemoveExpiredCooldownEntries(System.Collections.Generic.Dictionary<Vector3, float> cooldowns, float currentTime)
	{
		expiredVectorKeys.Clear();
		foreach (System.Collections.Generic.KeyValuePair<Vector3, float> cooldown in cooldowns)
		{
			if (currentTime >= cooldown.Value)
			{
				expiredVectorKeys.Add(cooldown.Key);
			}
		}
		for (int i = 0; i < expiredVectorKeys.Count; i++)
		{
			cooldowns.Remove(expiredVectorKeys[i]);
		}
		return expiredVectorKeys.Count > 0;
	}

	private static int NormalizeTabIndex(int tabIndex)
	{
		if (tabIndex < 0)
		{
			return 0;
		}
		if (tabIndex >= 7)
		{
			return 7;
		}
		return tabIndex;
	}

	private void NormalizeSelectedTabState()
	{
		selectedTab = NormalizeTabIndex(selectedTab);
		if (selectedTab == 2)
		{
			selectedTab = 3;
		}
		if (previousSelectedTab >= 0)
		{
			previousSelectedTab = NormalizeTabIndex(previousSelectedTab);
			if (previousSelectedTab == 2)
			{
				previousSelectedTab = 3;
			}
		}
	}
}
