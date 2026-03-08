namespace HeartopiaMod;

public static class OverlapBypassPatch
{
	public static bool BlockOverlapQuery(ref int __result)
	{
		if (HeartopiaComplete.Instance != null && HeartopiaComplete.Instance.overlapBypassEnabled)
		{
			__result = 0;
			return false;
		}
		return true;
	}
}
