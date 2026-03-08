using UnityEngine;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
	private void MarkNearestBlueberryCollected()
	{
		TryMarkNearestRuntimeCollectableCollected(RuntimeCollectableKind.Blueberry);
	}

	private void CheckManualBlueberryCollection()
	{
		if (!TryGetInteractionButtonButton("interaction_8", out var button))
		{
			lastBlueberryButton = null;
			return;
		}
		if (button != lastBlueberryButton)
		{
			lastBlueberryButton = button;
			button.onClick.AddListener((System.Action)delegate
			{
				MarkNearestBlueberryCollected();
			});
		}
	}

	private void MarkNearestRaspberryCollected()
	{
		TryMarkNearestRuntimeCollectableCollected(RuntimeCollectableKind.Raspberry);
	}

	private void CheckManualRaspberryCollection()
	{
		if (!TryGetInteractionButtonButton("interaction_8", out var button))
		{
			lastRaspberryButton = null;
			return;
		}
		if (button != lastRaspberryButton)
		{
			lastRaspberryButton = button;
			button.onClick.AddListener((System.Action)delegate
			{
				MarkNearestRaspberryCollected();
			});
		}
	}

	private void MarkNearestMandarinCollected()
	{
		TryMarkNearestRuntimeCollectableCollected(RuntimeCollectableKind.Mandarin);
	}

	private void CheckManualMandarinCollection()
	{
		if (!TryGetInteractionButtonButton("interaction_8", out var button))
		{
			lastMandarinButton = null;
			return;
		}
		if (button != lastMandarinButton)
		{
			lastMandarinButton = button;
			button.onClick.AddListener((System.Action)delegate
			{
				MarkNearestMandarinCollected();
			});
		}
	}

	private void MarkNearestAppleCollected()
	{
		TryMarkNearestRuntimeCollectableCollected(RuntimeCollectableKind.Apple);
	}

	private void CheckManualAppleCollection()
	{
		if (!TryGetInteractionButtonButton("interaction_8", out var button))
		{
			lastAppleButton = null;
			return;
		}
		if (button != lastAppleButton)
		{
			lastAppleButton = button;
			button.onClick.AddListener((System.Action)delegate
			{
				MarkNearestAppleCollected();
			});
		}
	}

	private void CleanupExpiredCooldowns()
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < nextCooldownCleanupTime)
		{
			return;
		}
		nextCooldownCleanupTime = unscaledTime + CooldownCleanupInterval;
		bool flag = false;
		expiredCollectableIds.Clear();
		foreach (System.Collections.Generic.KeyValuePair<ulong, float> item in localCollectableHideUntil)
		{
			if (unscaledTime >= item.Value)
			{
				expiredCollectableIds.Add(item.Key);
			}
		}
		for (int i = 0; i < expiredCollectableIds.Count; i++)
		{
			localCollectableHideUntil.Remove(expiredCollectableIds[i]);
		}
		flag |= expiredCollectableIds.Count > 0;
		flag |= RemoveExpiredCooldownEntries(oreCooldowns, unscaledTime);
		flag |= RemoveExpiredCooldownEntries(stoneCooldowns, unscaledTime);
		if (flag)
		{
			RunRadar();
		}
	}
}
