using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DiceCheckZoneScript : MonoBehaviour
{
	public int D1N, D2N, D3N, D4N, D5N;
	public bool CS1, CS2, CS3, CS4;
	public int Throw = 0;

	readonly Dictionary<EntityId, int> faceByCollider = new Dictionary<EntityId, int>(32);

	void Awake()
	{
		for (int die = 1; die <= 5; die++)
		{
			GameObject dieObject = GameObject.Find("Dice_0" + die);
			if (dieObject == null)
				continue;

			foreach (Transform child in dieObject.transform)
			{
				string childName = child.name;
				if (childName.Length != 8 || childName[0] != 'D' || childName[7] < '1' || childName[7] > '6')
					continue;

				Collider faceCollider = child.GetComponent<Collider>();
				if (faceCollider != null)
					faceByCollider[faceCollider.GetEntityId()] = die * 10 + (childName[7] - '0');
			}
		}
	}

	void Start()
	{
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
	}

	void Update()
	{
		Keyboard keyboard = Keyboard.current;
		if (keyboard == null)
			return;

		if (Time.timeScale > 0f && keyboard.spaceKey.wasPressedThisFrame && Throw < 10)
			Throw++;

		if (keyboard.escapeKey.wasPressedThisFrame)
		{
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#else
			Application.Quit();
#endif
		}
	}

	void OnTriggerStay(Collider col)
	{
		Vector3 velocity = Dice1Sc.diceVelocity;
		if (velocity.x != 0f || velocity.y != 0f || velocity.z != 0f)
			return;

		if (!faceByCollider.TryGetValue(col.GetEntityId(), out int id))
			return;

		int face = id % 10;
		switch (id / 10)
		{
			case 1: D1N = face; break;
			case 2: D2N = face; break;
			case 3: D3N = face; break;
			case 4: D4N = face; break;
			case 5: D5N = face; break;
		}
	}
}
