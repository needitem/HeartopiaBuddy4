using StringComparison = System.StringComparison;
using UnityEngine;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
private void DrawRadarTab(int startY)
	{
		GUI.enabled = !autoFarmCookActive;
		int num = startY;
		string text = (isRadarActive ? "DISABLE RADAR" : "ENABLE RADAR");
		GUI.backgroundColor = (isRadarActive ? Color.green : Color.red);
		if (GUI.Button(new Rect(20f, num, 260f, 40f), text))
		{
			ToggleRadar();
		}
		GUI.backgroundColor = Color.white;
		num += 50;
		bool flag = autoFarmActive;
		if (flag)
		{
			GUI.enabled = false;
		}
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Creature ===");
		num += 22;
		bool flag2 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showInsectRadar, "  Insects");
		if (flag2 != showInsectRadar)
		{
			showInsectRadar = flag2;
			if (!showInsectRadar && radarContainer != null)
			{
				RemoveTrackedMarkers((GameObject target) => target.name.IndexOf("p_insect_insect", StringComparison.OrdinalIgnoreCase) >= 0);
			}
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 30;
		bool flag3 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showFishRadar, "  Fish");
		if (flag3 != showFishRadar)
		{
			showFishRadar = flag3;
			if (!showFishRadar && radarContainer != null)
			{
				RemoveTrackedMarkers((GameObject target) => target.name.IndexOf("p_fish_", StringComparison.OrdinalIgnoreCase) >= 0 || target.name.IndexOf("sk_fish", StringComparison.OrdinalIgnoreCase) >= 0);
			}
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 35;
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Fruit ===");
		num += 22;
		bool flag4 = GUI.Toggle(new Rect(20f, num, 130f, 25f), showBlueberryRadar, "  Blueberries");
		if (flag4 != showBlueberryRadar)
		{
			showBlueberryRadar = flag4;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		bool flag5 = GUI.Toggle(new Rect(160f, num, 130f, 25f), showRaspberryRadar, "  Raspberries");
		if (flag5 != showRaspberryRadar)
		{
			showRaspberryRadar = flag5;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 25;
		bool flag6 = GUI.Toggle(new Rect(20f, num, 130f, 25f), showCustomRadar, "  Mandarins");
		if (flag6 != showCustomRadar)
		{
			showCustomRadar = flag6;
			CheckRadarAutoToggle();
			if (showCustomRadar && !isRadarActive)
			{
				ToggleRadar();
			}
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		bool flag7 = GUI.Toggle(new Rect(160f, num, 130f, 25f), showAppleRadar, "  Apples");
		if (flag7 != showAppleRadar)
		{
			showAppleRadar = flag7;
			CheckRadarAutoToggle();
			if (showAppleRadar && !isRadarActive)
			{
				ToggleRadar();
			}
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 25;
		if (showCustomRadar || showAppleRadar)
		{
			if (showCustomRadar)
			{
				GUI.DrawTexture(new Rect(28f, (float)num - 18f, 1f, 28f), GetLineTexture());
				GUI.DrawTexture(new Rect(28f, (float)num + 9f, 12f, 1f), GetLineTexture());
				string text2 = "+ Timber" + (mandarinIncludeTimer ? " [Timer]" : "");
				mandarinIncludeTimer = GUI.Toggle(new Rect(30f, num, 130f, 20f), mandarinIncludeTimer, text2);
			}
			if (showAppleRadar)
			{
				GUI.DrawTexture(new Rect(168f, (float)num - 18f, 1f, 28f), GetLineTexture());
				GUI.DrawTexture(new Rect(168f, (float)num + 9f, 12f, 1f), GetLineTexture());
				string text3 = "+ Timber" + (appleIncludeTimer ? " [Timer]" : "");
				appleIncludeTimer = GUI.Toggle(new Rect(170f, num, 130f, 20f), appleIncludeTimer, text3);
			}
			num += 25;
		}
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Mushrooms ===");
		num += 22;
		bool flag8 = GUI.Toggle(new Rect(20f, num, 130f, 25f), showOysterRadar, "  Oyster");
		if (flag8 != showOysterRadar)
		{
			showOysterRadar = flag8;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		bool flag9 = GUI.Toggle(new Rect(160f, num, 130f, 25f), showButtonRadar, "  Button");
		if (flag9 != showButtonRadar)
		{
			showButtonRadar = flag9;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 25;
		bool flag10 = GUI.Toggle(new Rect(20f, num, 130f, 25f), showPennyBunRadar, "  Penny Bun");
		if (flag10 != showPennyBunRadar)
		{
			showPennyBunRadar = flag10;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		bool flag11 = GUI.Toggle(new Rect(160f, num, 130f, 25f), showShiitakeRadar, "  Shiitake");
		if (flag11 != showShiitakeRadar)
		{
			showShiitakeRadar = flag11;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 35;
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Materials ===");
		num += 22;
		bool flag12 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showOreRadar, "  Ore");
		if (flag12 != showOreRadar)
		{
			showOreRadar = flag12;
			CheckRadarAutoToggle();
			if (showOreRadar && !isRadarActive)
			{
				ToggleRadar();
			}
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 35;
		bool flag13 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showStoneRadar, "  Stone");
		if (flag13 != showStoneRadar)
		{
			showStoneRadar = flag13;
			CheckRadarAutoToggle();
			if (showStoneRadar && !isRadarActive)
			{
				ToggleRadar();
			}
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 35;
		GUI.enabled = !autoFarmCookActive;
		GUI.Label(new Rect(20f, num, 260f, 20f), "=== Special ===");
		num += 22;
		bool flag14 = GUI.Toggle(new Rect(20f, num, 260f, 25f), showBubbleRadar, "  Bubbles");
		if (flag14 != showBubbleRadar)
		{
			showBubbleRadar = flag14;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		num += 30;
		bool flag15 = GUI.Toggle(new Rect(20f, num, 140f, 25f), showTruffleRadar, "  Black Truffle");
		if (flag15 != showTruffleRadar)
		{
			showTruffleRadar = flag15;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		if (showTruffleRadar && Time.unscaledTime < truffleInternalCooldown)
		{
			float num2 = truffleInternalCooldown - Time.unscaledTime;
			int num3 = (int)(num2 / 60f);
			int num4 = (int)(num2 % 60f);
			GUI.color = Color.yellow;
			GUI.Label(new Rect(155f, num, 200f, 25f), "Black Truffle CD: " + num3 + "m " + num4 + "s");
			GUI.color = Color.white;
		}
		num += 35;
		if (flag)
		{
			GUI.enabled = !autoFarmCookActive;
		}
		GUI.enabled = true;
	}
}

