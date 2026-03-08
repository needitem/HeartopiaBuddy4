using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
private void DrawTeleportTab(int startY)
	{
		int num = startY;
		float num2 = windowRect.width - 20f;
		float num3 = 80f;
		float num4 = 5f;
		float num5 = num3 * 3f + num4 * 2f;
		float num6 = 10f + (num2 - num5) / 2f;
		GUI.backgroundColor = ((teleportSubTab == 1) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num6, num, num3, 25f), "NPCs"))
		{
			teleportSubTab = 1;
			teleportDeleteChecked.Clear();
		}
		GUI.backgroundColor = ((teleportSubTab == 0) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num6 + num3 + num4, num, num3, 25f), "Locations"))
		{
			teleportSubTab = 0;
			teleportDeleteChecked.Clear();
		}
		GUI.backgroundColor = ((teleportSubTab == 2) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num6 + (num3 + num4) * 2f, num, num3, 25f), "Events"))
		{
			teleportSubTab = 2;
			teleportDeleteChecked.Clear();
		}
		num += 28;
		float num7 = num3 * 2f + num4;
		float num8 = 10f + (num2 - num7) / 2f;
		GUI.backgroundColor = ((teleportSubTab == 3) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num8, num, num3, 25f), "Animals"))
		{
			teleportSubTab = 3;
			teleportDeleteChecked.Clear();
		}
		GUI.backgroundColor = ((teleportSubTab == 4) ? Color.cyan : Color.white);
		if (GUI.Button(new Rect(num8 + num3 + num4, num, num3, 25f), "Plots"))
		{
			teleportSubTab = 4;
			teleportDeleteChecked.Clear();
		}
		GUI.backgroundColor = Color.white;
		num += 38;
		System.Collections.Generic.Dictionary<string, Vector3> dictionary = ((teleportSubTab == 0) ? fastTravelLocations : ((teleportSubTab == 1) ? npcLocations : ((teleportSubTab == 2) ? eventLocations : ((teleportSubTab == 3) ? animalLocations : plotLocations))));
		fastTravelScrollPosition = GUI.BeginScrollView(new Rect(70f, num, 260f, 240f), viewRect: new Rect(0f, 0f, 240f, (float)dictionary.Count * 35f), scrollPosition: fastTravelScrollPosition);
		int num9 = 0;
		foreach (System.Collections.Generic.KeyValuePair<string, Vector3> item in dictionary)
		{
			bool flag = teleportDeleteChecked.Contains(item.Key);
			bool flag2 = GUI.Toggle(new Rect(5f, (float)num9 + 5f, 20f, 20f), flag, "");
			if (flag2 && !flag)
			{
				teleportDeleteChecked.Add(item.Key);
			}
			else if (!flag2 && flag)
			{
				teleportDeleteChecked.Remove(item.Key);
			}
			if (GUI.Button(new Rect(25f, num9, 210f, 30f), item.Key))
			{
				TeleportToLocation(item.Value);
			}
			num9 += 35;
		}
		GUI.EndScrollView();
		num += 250;
		GUILayout.BeginArea(new Rect(70f, num, 260f, 30f));
		GUILayout.BeginHorizontal(System.Array.Empty<GUILayoutOption>());
		GUI.backgroundColor = Color.green;
		if (GUILayout.Button("Add", GUILayout.Height(25f)))
		{
			GameObject player = GetPlayer();
			if (player != null)
			{
				teleportAddPosition = player.transform.position;
				teleportAddName = "";
				teleportAddPending = true;
			}
		}
		GUI.backgroundColor = ((teleportDeleteChecked.Count > 0) ? Color.red : Color.gray);
		GUI.enabled = teleportDeleteChecked.Count > 0;
		if (GUILayout.Button("Delete (" + teleportDeleteChecked.Count + ")", GUILayout.Height(25f)))
		{
			string text = ((teleportSubTab == 0) ? "Locations" : ((teleportSubTab == 1) ? "NPCs" : ((teleportSubTab == 2) ? "Events" : ((teleportSubTab == 3) ? "Animals" : "Plots"))));
			foreach (string item2 in teleportDeleteChecked)
			{
				dictionary.Remove(item2);
				string text2 = "tp|" + text + "|" + item2;
				if (hotkeys.ContainsKey(text2))
				{
					hotkeys.Remove(text2);
				}
				if (listeningForHotkey == text2)
				{
					listeningForHotkey = "";
				}
			}
			teleportDeleteChecked.Clear();
		}
		GUI.enabled = true;
		GUI.backgroundColor = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		num += 35;
		GUI.Label(new Rect(70f, num, 260f, 20f), "Home Position");
		num += 25;
		float num10 = 100f;
		float num11 = 10f;
		float num12 = 260f;
		float num13 = num10 * 3f + num11 * 2f;
		float num14 = 70f + (num12 - num13) / 2f;
		if (GUI.Button(new Rect(num14, num, num10, 25f), "Set Home"))
		{
			SetHomePosition();
		}
		GUI.backgroundColor = (homePositionSet ? Color.green : Color.gray);
		GUI.enabled = homePositionSet;
		if (GUI.Button(new Rect(num14 + (num10 + num11) * 1f, num, num10, 25f), "TP Home"))
		{
			TeleportToHome();
		}
		GUI.enabled = previousTeleportPosition.HasValue;
		GUI.backgroundColor = (previousTeleportPosition.HasValue ? Color.cyan : Color.gray);
		if (GUI.Button(new Rect(num14 + (num10 + num11) * 2f, num, num10, 25f), "Previous TP") && previousTeleportPosition.HasValue)
		{
			TeleportToLocation(previousTeleportPosition.Value);
		}
		GUI.enabled = true;
		GUI.backgroundColor = Color.white;
		num += 45;
		if (homePositionSet)
		{
			GUI.color = Color.green;
			GUI.Label(new Rect(70f, num, 260f, 20f), $"Home Set: ({homePosition.x:F1}, {homePosition.y:F1}, {homePosition.z:F1})");
		}
		else
		{
			GUI.color = Color.red;
			GUI.Label(new Rect(70f, num, 260f, 20f), "Home: Not Set");
			GUI.color = Color.white;
		}
		num += 25;
		GUI.Label(new Rect(70f, num, 260f, 20f), "Status:");
		num += 25;
		if (OverridePlayerPosition)
		{
			GUI.color = Color.yellow;
			GUI.Label(new Rect(70f, num, 260f, 20f), "Teleporting...");
			GUI.color = Color.white;
		}
		else
		{
			GUI.color = Color.green;
			GUI.Label(new Rect(70f, num, 260f, 20f), "Ready to Travel");
			GUI.color = Color.white;
		}
		num += 30;
		GameObject player2 = GetPlayer();
		if (player2 != null)
		{
			manualPosition = player2.transform.position;
			manualPosXStr = manualPosition.x.ToString("F2");
			manualPosYStr = manualPosition.y.ToString("F2");
			manualPosZStr = manualPosition.z.ToString("F2");
		}
		GUI.Label(new Rect(70f, num, 260f, 20f), "Current Position");
		num += 22;
		GUI.Label(new Rect(70f, num, 60f, 20f), "Modifier:");
		manualStepStr = GUI.TextField(new Rect(135f, num, 80f, 20f), manualStepStr);
		float.TryParse(manualStepStr, out manualPositionStep);
		GUI.backgroundColor = (manualLock ? Color.green : Color.white);
		if (GUI.Button(new Rect(220f, num, 83f, 20f), manualLock ? "Unlock pos." : "Lock pos."))
		{
			manualLock = !manualLock;
			if (!manualLock)
			{
				OverridePlayerPosition = false;
			}
		}
		GUI.backgroundColor = Color.white;
		num += 24;
		GUI.Label(new Rect(70f, num, 20f, 20f), "X");
		manualPosXStr = GUI.TextField(new Rect(95f, num, 120f, 20f), manualPosXStr);
		if (GUI.Button(new Rect(220f, num, 40f, 20f), "+"))
		{
			float.TryParse(manualPosXStr, out manualPosition.x);
			manualPosition.x += manualPositionStep;
			manualPosXStr = manualPosition.x.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		if (GUI.Button(new Rect(265f, num, 40f, 20f), "-"))
		{
			float.TryParse(manualPosXStr, out manualPosition.x);
			manualPosition.x -= manualPositionStep;
			manualPosXStr = manualPosition.x.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		num += 24;
		GUI.Label(new Rect(70f, num, 20f, 20f), "Y");
		manualPosYStr = GUI.TextField(new Rect(95f, num, 120f, 20f), manualPosYStr);
		if (GUI.Button(new Rect(220f, num, 40f, 20f), "+"))
		{
			float.TryParse(manualPosYStr, out manualPosition.y);
			manualPosition.y += manualPositionStep;
			manualPosYStr = manualPosition.y.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		if (GUI.Button(new Rect(265f, num, 40f, 20f), "-"))
		{
			float.TryParse(manualPosYStr, out manualPosition.y);
			manualPosition.y -= manualPositionStep;
			manualPosYStr = manualPosition.y.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		num += 24;
		GUI.Label(new Rect(70f, num, 20f, 20f), "Z");
		manualPosZStr = GUI.TextField(new Rect(95f, num, 120f, 20f), manualPosZStr);
		if (GUI.Button(new Rect(220f, num, 40f, 20f), "+"))
		{
			float.TryParse(manualPosZStr, out manualPosition.z);
			manualPosition.z += manualPositionStep;
			manualPosZStr = manualPosition.z.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		if (GUI.Button(new Rect(265f, num, 40f, 20f), "-"))
		{
			float.TryParse(manualPosZStr, out manualPosition.z);
			manualPosition.z -= manualPositionStep;
			manualPosZStr = manualPosition.z.ToString("F2");
			TeleportToLocation(manualPosition);
			if (manualLock)
			{
				OverridePosition = manualPosition;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		num += 28;
		GetMainCamera();
		if (GUI.Button(new Rect(70f, num, 125f, 30f), "Forward"))
		{
			Vector3 vector = manualPosition;
			GameObject player3 = GetPlayer();
			if (player3 != null)
			{
				Vector3 vector2 = player3.transform.forward;
				vector2.y = 0f;
				if (vector2.sqrMagnitude <= 0.001f)
				{
					vector2 = new Vector3(player3.transform.forward.x, 0f, player3.transform.forward.z);
				}
				vector2.Normalize();
				vector = player3.transform.position + vector2 * manualPositionStep;
			}
			TeleportToLocation(vector);
			manualPosition = vector;
			manualPosXStr = vector.x.ToString("F2");
			manualPosYStr = vector.y.ToString("F2");
			manualPosZStr = vector.z.ToString("F2");
			if (manualLock)
			{
				OverridePosition = vector;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
		if (GUI.Button(new Rect(205f, num, 125f, 30f), "Up"))
		{
			Vector3 vector3 = manualPosition + Vector3.up * manualPositionStep;
			TeleportToLocation(vector3);
			manualPosition = vector3;
			manualPosXStr = vector3.x.ToString("F2");
			manualPosYStr = vector3.y.ToString("F2");
			manualPosZStr = vector3.z.ToString("F2");
			if (manualLock)
			{
				OverridePosition = vector3;
				OverridePlayerPosition = true;
				teleportFramesRemaining = 0;
			}
		}
	}

	private void DrawAddLocationWindow(int windowId)
	{
		GUILayout.Space(5f);
		GUILayout.Label($"Position: ({teleportAddPosition.x:F1}, {teleportAddPosition.y:F1}, {teleportAddPosition.z:F1})");
		GUILayout.Space(5f);
		GUILayout.Label("Name:");
		GUI.SetNextControlName("AddLocationNameField");
		teleportAddName = GUILayout.TextField(teleportAddName, GUILayout.Width(230f));
		GUILayout.Space(10f);
		GUILayout.BeginHorizontal();
		GUI.backgroundColor = Color.green;
		GUI.enabled = teleportAddName.Trim().Length > 0;
		if (GUILayout.Button("Save", GUILayout.Height(30f)))
		{
			string key = teleportAddName.Trim();
			System.Collections.Generic.Dictionary<string, Vector3> dictionary = ((teleportSubTab == 0) ? fastTravelLocations : ((teleportSubTab == 1) ? npcLocations : ((teleportSubTab == 2) ? eventLocations : ((teleportSubTab == 3) ? animalLocations : plotLocations))));
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, teleportAddPosition);
			}
			teleportAddPending = false;
		}
		GUI.enabled = true;
		GUI.backgroundColor = Color.red;
		if (GUILayout.Button("Cancel", GUILayout.Height(30f)))
		{
			teleportAddPending = false;
		}
		GUI.backgroundColor = Color.white;
		GUILayout.EndHorizontal();
		GUI.DragWindow();
	}

	private void ApplyOverlapBypassPatch()
	{
		try
		{
			System.Type type = null;
			System.Reflection.Assembly[] assemblies = System.AppDomain.CurrentDomain.GetAssemblies();
			foreach (System.Reflection.Assembly assembly in assemblies)
			{
				type = assembly.GetType("XDT.Physics.PhysicsManager") ?? assembly.GetType("Il2CppXDT.Physics.PhysicsManager");
				if (type != null)
				{
					break;
				}
			}
			if (type == null)
			{
				return;
			}
			HarmonyMethod prefix = new HarmonyMethod(typeof(OverlapBypassPatch).GetMethod("BlockOverlapQuery"));
			int num = 0;
			System.Reflection.MethodInfo[] methods = type.GetMethods();
			foreach (System.Reflection.MethodInfo methodInfo in methods)
			{
				if (!(methodInfo.Name != "OverlapBoxNonAlloc") || !(methodInfo.Name != "OverlapSphereNonAlloc"))
				{
					harmonyInstance.Patch(methodInfo, prefix);
					num++;
				}
			}
			overlapBypassPatched = true;
		}
		catch (System.Exception)
		{
		}
	}

	private void SetHomePosition()
	{
		GameObject player = GetPlayer();
		if (!(player == null))
		{
			homePosition = player.transform.position;
			homePositionSet = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral("[HOME] Home position set to: ");
			defaultInterpolatedStringHandler.AppendFormatted(homePosition);
		}
	}

	private void TeleportToHome()
	{
		if (homePositionSet)
		{
			TeleportToLocation(homePosition);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler.AppendLiteral("[HOME] Teleported to home: ");
			defaultInterpolatedStringHandler.AppendFormatted(homePosition);
		}
	}

	private void RotateCameraAroundPlayer(float degrees = 180f)
	{
		GameObject player = GetPlayer();
		GameObject mainCameraObj = GetMainCameraObj();
		if (!(player == null) && !(mainCameraObj == null))
		{
			Vector3 position = player.transform.position;
			Vector3 vector = mainCameraObj.transform.position - position;
			float f = degrees * Mathf.Deg2Rad;
			float x = vector.x * Mathf.Cos(f) - vector.z * Mathf.Sin(f);
			float z = vector.x * Mathf.Sin(f) + vector.z * Mathf.Cos(f);
			Vector3 vector2 = new Vector3(x, vector.y, z);
			Vector3 vector3 = position + vector2;
			Vector3 vector4 = position - vector3;
			if (vector4 != Vector3.zero)
			{
				CameraOverrideRot = Quaternion.LookRotation(vector4);
			}
			CameraOverridePos = vector3;
			OverrideCameraPosition = true;
			cameraOverrideFramesRemaining = 60;
		}
	}

	private void TeleportToLocation(Vector3 targetPos)
	{
		GameObject player = GetPlayer();
		if (!(player == null))
		{
			try
			{
				Vector3 position = player.transform.position;
				previousTeleportPosition = position;
			}
			catch (System.Exception)
			{
			}
			_ = player.transform.position;
			OverridePosition = targetPos;
			OverridePlayerPosition = true;
			CharacterController component = player.GetComponent<CharacterController>();
			if (component != null)
			{
				component.enabled = false;
			}
			player.transform.position = targetPos;
			if (component != null)
			{
				component.enabled = true;
			}
			teleportFramesRemaining = 30;
		}
	}

	private Camera GetMainCamera()
	{
		if (cachedMainCamera == null || !cachedMainCamera.isActiveAndEnabled)
		{
			cachedMainCamera = Camera.main;
		}
		return cachedMainCamera;
	}

	public GameObject GetPlayer()
	{
		if (cachedPlayer == null)
		{
			cachedPlayer = FindCachedObject(PLAYER_PATH) ?? FindCachedObject(LOCAL_PLAYER_PATH);
		}
		return cachedPlayer;
	}

	private CanvasRenderer GetTargetCanvasRenderer()
	{
		if (cachedCanvasRenderer == null)
		{
			GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/TEST_INDEX");
			if (gameObject != null)
			{
				cachedCanvasRenderer = gameObject.GetComponent<CanvasRenderer>();
			}
		}
		return cachedCanvasRenderer;
	}

	private CanvasRenderer GetTargetCanvasRenderer2()
	{
		if (cachedCanvasRenderer2 == null)
		{
			GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Popup/PersonalInformationPanel(Clone)/AniRoot@queueanimation/information@t/PersonalInformationWidget_delvelopment(Clone)/AniRoot@queueanimation/information@go/bg/id@go@img/id@txt");
			if (gameObject != null)
			{
				cachedCanvasRenderer2 = gameObject.GetComponent<CanvasRenderer>();
			}
		}
		return cachedCanvasRenderer2;
	}

	private CanvasRenderer GetTargetCanvasRenderer3()
	{
		if (cachedCanvasRenderer3 == null)
		{
			GameObject gameObject = FindCachedObject("GameApp/startup_root(Clone)/XDUIRoot/Popup/PersonalInformationPanel(Clone)/AniRoot@queueanimation/information@t/PersonalInformationWidget_delvelopment(Clone)/AniRoot@queueanimation/information@go/bg@img/inforrmation/display/name@go/name@txt");
			if (gameObject != null)
			{
				cachedCanvasRenderer3 = gameObject.GetComponent<CanvasRenderer>();
			}
		}
		return cachedCanvasRenderer3;
	}

	private void SetCullUI(bool state)
	{
		float unscaledTime = Time.unscaledTime;
		if (lastCullUiState.HasValue && lastCullUiState.Value == state && unscaledTime < nextCullUiRefreshTime)
		{
			return;
		}
		lastCullUiState = state;
		nextCullUiRefreshTime = unscaledTime + CullUiRefreshInterval;
		CanvasRenderer targetCanvasRenderer = GetTargetCanvasRenderer();
		CanvasRenderer targetCanvasRenderer2 = GetTargetCanvasRenderer2();
		CanvasRenderer targetCanvasRenderer3 = GetTargetCanvasRenderer3();
		if (targetCanvasRenderer != null)
		{
			targetCanvasRenderer.cull = state;
		}
		if (targetCanvasRenderer2 != null)
		{
			targetCanvasRenderer2.cull = state;
		}
		if (targetCanvasRenderer3 != null)
		{
			targetCanvasRenderer3.cull = state;
		}
	}

	private GameObject GetMainCameraObj()
	{
		if (cachedMainCameraObj == null)
		{
			cachedMainCameraObj = FindCachedObject(MAIN_CAMERA_PATH);
		}
		return cachedMainCameraObj;
	}

	private GameObject GetInteractionButton()
	{
		if (cachedInteractionButton == null)
		{
			cachedInteractionButton = FindCachedObject(INTERACTION_BUTTON_PATH);
		}
		return cachedInteractionButton;
	}

	private Material GetXRayMaterial()
	{
		if (cachedXRayMaterial == null)
		{
			cachedXRayMaterial = new Material(Shader.Find("Hidden/Internal-Colored"));
			cachedXRayMaterial.SetInt("_ZTest", 0);
		}
		return cachedXRayMaterial;
	}

	private Material GetBgMaterial()
	{
		if (cachedBgMaterial == null)
		{
			cachedBgMaterial = new Material(Shader.Find("Hidden/Internal-Colored"));
			cachedBgMaterial.SetInt("_ZTest", 0);
			cachedBgMaterial.SetInt("_SrcBlend", 5);
			cachedBgMaterial.SetInt("_DstBlend", 10);
			cachedBgMaterial.SetInt("_ZWrite", 0);
		}
		return cachedBgMaterial;
	}
}

