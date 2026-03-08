using StringComparison = System.StringComparison;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace HeartopiaMod;

public partial class HeartopiaComplete
{
	private GameObject CreateMarker(Vector3 pos, string meshName, Material xRay, Material bg, GameObject targetObject = null)
	{
		if (meshName.Contains("step0"))
		{
			goto IL_005b;
		}
		switch (meshName)
		{
		case "blueberry_cooldown":
		case "raspberry_cooldown":
		case "apple_cooldown":
		case "mandarin_cooldown":
		case "ore_cooldown":
			goto IL_005b;
		}
		int num = ((meshName == "stone_cooldown") ? 1 : 0);
		goto IL_005c;
		IL_005b:
		num = 1;
		goto IL_005c;
		IL_005c:
		bool flag = (byte)num != 0;
		string text = meshName;
		string text2 = "Mushroom";
		Color color = Color.white;
		if (meshName == "blueberry" || meshName == "blueberry_cooldown")
		{
			text2 = "Blueberry";
			color = Color.blue;
		}
		else if (meshName == "raspberry" || meshName == "raspberry_cooldown")
		{
			text2 = "Raspberry";
			color = Color.red;
		}
		else
		{
			switch (meshName)
			{
			case "bubble":
				text2 = "Bubble";
				color = Color.magenta;
				break;
			case "insect":
				text2 = "Insect";
				color = new Color(1f, 0.6f, 0f);
				break;
			case "fish":
				text2 = "Fish";
				color = new Color(0f, 0.8f, 1f);
				break;
			default:
				if (text.IndexOf("pleurotus", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text2 = "Oyster";
					color = Color.cyan;
					break;
				}
				switch (meshName)
				{
				case "mandarin":
				case "mandarin_cooldown":
					text2 = "Mandarin";
					color = new Color(1f, 0.5f, 0f);
					break;
				case "apple":
				case "apple_cooldown":
					text2 = "Apple";
					color = new Color(1f, 0f, 0f);
					break;
				case "ore":
				case "ore_cooldown":
					text2 = "Ore";
					color = new Color(0.7f, 0.7f, 0.7f);
					break;
				case "stone":
				case "stone_cooldown":
					text2 = "Stone";
					color = new Color(0.6f, 0.5f, 0.4f);
					break;
				default:
					if (text.Contains("tricholoma"))
					{
						text2 = "Button";
						color = Color.green;
					}
					else if (text.Contains("boletus"))
					{
						text2 = "Penny Bun";
						color = new Color(0.7f, 0.4f, 1f);
					}
					else if (text.Contains("shiitake"))
					{
						text2 = "Shiitake";
						color = new Color(1f, 0.5f, 0f);
					}
					else if (text.Contains("truffle"))
					{
						text2 = "Truffle";
						color = Color.yellow;
					}
					break;
				}
				break;
			}
		}
		if (text2 == "Oyster" && !showOysterRadar)
		{
			return null;
		}
		if (text2 == "Button" && !showButtonRadar)
		{
			return null;
		}
		if (text2 == "Penny Bun" && !showPennyBunRadar)
		{
			return null;
		}
		if (text2 == "Shiitake" && !showShiitakeRadar)
		{
			return null;
		}
		if (text2 == "Truffle" && !showTruffleRadar)
		{
			return null;
		}
		if (flag)
		{
			color = Color.red;
		}
		GameObject gameObject = new GameObject("ItemMarker");
		gameObject.transform.position = pos;
		gameObject.transform.SetParent(radarContainer.transform);
		if (targetObject != null)
		{
			gameObject.name = "TrackedMarker_" + targetObject.GetInstanceID();
			markerToTarget[gameObject] = targetObject;
		}
		LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
		lineRenderer.material = xRay;
		lineRenderer.useWorldSpace = false;
		float startWidth = (lineRenderer.endWidth = 0.08f);
		lineRenderer.startWidth = startWidth;
		lineRenderer.positionCount = 5;
		color.a = 0.8f;
		Color startColor = (lineRenderer.endColor = color);
		lineRenderer.startColor = startColor;
		lineRenderer.SetPosition(0, new Vector3(-0.6f, 0.1f, -0.6f));
		lineRenderer.SetPosition(1, new Vector3(0.6f, 0.1f, -0.6f));
		lineRenderer.SetPosition(2, new Vector3(0.6f, 0.1f, 0.6f));
		lineRenderer.SetPosition(3, new Vector3(-0.6f, 0.1f, 0.6f));
		lineRenderer.SetPosition(4, new Vector3(-0.6f, 0.1f, -0.6f));
		GameObject gameObject2 = new GameObject("LabelAnchor");
		gameObject2.transform.SetParent(gameObject.transform);
		gameObject2.transform.localPosition = new Vector3(0f, 1.8f, 0f);
		GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		UnityEngine.Object.Destroy(gameObject3.GetComponent<MeshCollider>());
		gameObject3.transform.SetParent(gameObject2.transform);
		gameObject3.transform.localPosition = Vector3.zero;
		gameObject3.transform.localScale = new Vector3(2.8f, 0.9f, 1f);
		gameObject3.GetComponent<MeshRenderer>().material = bg;
		Color color3 = new Color(0f, 0f, 0f, 0.5f);
		gameObject3.GetComponent<MeshRenderer>().material.color = color3;
		GameObject gameObject4 = new GameObject("Text");
		TextMesh textMesh = gameObject4.AddComponent<TextMesh>();
		gameObject4.transform.SetParent(gameObject2.transform);
		gameObject4.transform.localPosition = new Vector3(0f, 0f, -0.05f);
		textMesh.text = (flag ? (text2 + " [CD]") : text2);
		textMesh.color = new Color(1f, 1f, 1f, 0.8f);
		textMesh.fontStyle = FontStyle.Bold;
		textMesh.fontSize = 50;
		textMesh.characterSize = 0.07f;
		textMesh.anchor = TextAnchor.MiddleCenter;
		return gameObject;
	}

	private void UpdateMarkers()
	{
		if (radarContainer == null)
		{
			return;
		}
		Camera mainCamera = GetMainCamera();
		if (mainCamera == null)
		{
			return;
		}
		Transform transform = mainCamera.transform;
		GameObject player = GetPlayer();
		Vector3 a = ((player != null) ? player.transform.position : transform.position);
		float num = 75f * 75f;
		for (int i = radarContainer.transform.childCount - 1; i >= 0; i--)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if (child == null)
			{
				continue;
			}
			GameObject gameObject = child.gameObject;
			if ((child.position - a).sqrMagnitude > num)
			{
				UnityEngine.Object.Destroy(gameObject);
				RemoveTrackedMarker(gameObject);
				continue;
			}
			if (gameObject.name.StartsWith("TrackedMarker_"))
			{
				GameObject gameObject2 = GetTrackedMarkerTarget(gameObject);
				if (gameObject2 != null && gameObject2.name.IndexOf("p_insect_insect", StringComparison.OrdinalIgnoreCase) >= 0 && !showInsectRadar)
				{
					UnityEngine.Object.Destroy(gameObject);
					RemoveTrackedMarker(gameObject);
					continue;
				}
				if (!(gameObject2 != null) || !gameObject2.activeInHierarchy)
				{
					UnityEngine.Object.Destroy(gameObject);
					RemoveTrackedMarker(gameObject);
					continue;
				}
				child.position = gameObject2.transform.position;
			}
			Transform transform2 = child.Find("LabelAnchor");
			if (!(transform2 != null))
			{
				continue;
			}
			transform2.LookAt(transform);
			transform2.Rotate(0f, 180f, 0f);
			TextMesh componentInChildren = transform2.GetComponentInChildren<TextMesh>();
			if (componentInChildren != null)
			{
				float value = Mathf.Sqrt((transform.position - child.position).sqrMagnitude);
				string text = componentInChildren.text;
				int num2 = text.IndexOf('\n');
				if (num2 >= 0)
				{
					componentInChildren.text = $"{text.Substring(0, num2)}\n{value:F0}m";
				}
				else
				{
					componentInChildren.text = $"{text}\n{value:F0}m";
				}
			}
		}
	}

	private string GetMeshName(Il2CppSystem.Object group, Il2CppSystem.Reflection.BindingFlags flags)
	{
		try
		{
			Il2CppSystem.Reflection.FieldInfo field = group.GetIl2CppType().GetField("meshInfo", flags);
			Il2CppSystem.Object obj = ((field != null) ? field.GetValue(group) : null);
			Il2CppSystem.Object obj2;
			if (obj == null)
			{
				obj2 = null;
			}
			else
			{
				Il2CppSystem.Reflection.FieldInfo field2 = obj.GetIl2CppType().GetField("lodMesh", flags);
				obj2 = ((field2 != null) ? field2.GetValue(obj) : null);
			}
			Il2CppSystem.Object obj3 = obj2;
			if (obj3 == null)
			{
				return "";
			}
			Il2CppSystem.Reflection.MethodInfo method = obj3.GetIl2CppType().GetMethod("GetValue", new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppType.Of<int>() }));
			if (method == null)
			{
				return "";
			}
			Mesh mesh = method.Invoke(obj3, new Il2CppReferenceArray<Il2CppSystem.Object>(new Il2CppSystem.Object[1] { 0 }))?.TryCast<Mesh>();
			return ((mesh != null) ? mesh.name : null) ?? "";
		}
		catch
		{
			return "";
		}
	}

	private Vector3 GetBlockPos(Il2CppSystem.Object block, Il2CppSystem.Reflection.BindingFlags flags)
	{
		Il2CppSystem.Reflection.FieldInfo field = block.GetIl2CppType().GetField("aabb", flags);
		Il2CppSystem.Object obj = ((field != null) ? field.GetValue(block) : null);
		Il2CppSystem.Object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			Il2CppSystem.Reflection.FieldInfo field2 = obj.GetIl2CppType().GetField("m_Center", flags);
			obj2 = ((field2 != null) ? field2.GetValue(obj) : null);
		}
		Il2CppSystem.Object obj3 = obj2;
		float x = obj3.GetIl2CppType().GetField("x").GetValue(obj3).Unbox<float>();
		float y = obj3.GetIl2CppType().GetField("y").GetValue(obj3).Unbox<float>();
		float z = obj3.GetIl2CppType().GetField("z").GetValue(obj3).Unbox<float>();
		return new Vector3(x, y, z);
	}

	private void Cleanup()
	{
		if (radarContainer != null)
		{
			UnityEngine.Object.Destroy(radarContainer);
			radarContainer = null;
		}
		markerToTarget.Clear();
		trackedObjectMarkers.Clear();
	}
}
