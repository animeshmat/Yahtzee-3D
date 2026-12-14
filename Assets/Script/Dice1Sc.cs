using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Dice1Sc : MonoBehaviour
{
	private float DRx, DRy, DRz, UV, LV;
	private bool S1, S2, S3, S4;
	private int S;
	public float Tx, Tz;

	public static Vector3 diceVelocity;

	private Rigidbody body;
	private DiceScript dice;
	private DiceCheckZoneScript zone;
	private Transform[] diceTransforms;

	void Awake()
	{
		body = GetComponent<Rigidbody>();
		dice = GetComponent<DiceScript>();
		zone = GameObject.Find("DiceCheck").GetComponent<DiceCheckZoneScript>();
		diceTransforms = new Transform[5];
		for (int i = 0; i < 5; i++)
			diceTransforms[i] = GameObject.Find("Dice_0" + (i + 1)).transform;
	}

	void Update()
	{
		diceVelocity = body.linearVelocity;

		if (Time.timeScale == 0f || zone.Throw < 1)
			return;

		Mouse mouse = Mouse.current;
		if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
			return;

		if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
			return;

		Camera cam = Camera.main;
		if (cam == null)
			return;

		Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
		if (!Physics.Raycast(ray, out RaycastHit hit))
			return;

		Dice1Sc clicked = hit.collider.GetComponentInParent<Dice1Sc>();
		if (clicked != this)
			return;

		HandleClick();
	}

	void HandleClick()
	{
		if (Time.timeScale == 0f || zone.Throw < 1)
			return;

		S1 = zone.CS1;
		S2 = zone.CS2;
		S3 = zone.CS3;
		S4 = zone.CS4;

		if (zone.Throw > 2)
			return;

		if (dice.enabled)
		{
			dice.enabled = false;

			int face = 0;
			switch (name)
			{
				case "Dice_01":
					face = zone.D1N;
					break;
				case "Dice_02":
					face = zone.D2N;
					break;
				case "Dice_03":
					face = zone.D3N;
					break;
				case "Dice_04":
					face = zone.D4N;
					break;
				case "Dice_05":
					face = zone.D5N;
					break;
			}
			DiceRotate(face);
			transform.eulerAngles = new Vector3(DRx, DRy, DRz);
			DicePosition();
			transform.position = new Vector3(DRx, DRy, DRz);
		}
		else
		{
			dice.enabled = true;

			DRx = Random.Range(-1.5f, 1.5f);
			DRz = Random.Range(-1.5f, 1.5f);

			int guard = 0;
			for (int i = 1; i < 6; i++)
			{
				Vector3 p = diceTransforms[i - 1].position;
				Tx = p.x;
				Tz = p.z;

				UV = Tx + .65f;
				LV = Tx - .65f;

				if (LV < DRx && DRx < UV)
				{
					UV = Tz + .65f;
					LV = Tz - .65f;

					if (LV < DRz && DRz < UV)
					{
						DRx = Random.Range(-1.5f, 1.5f);
						DRz = Random.Range(-1.5f, 1.5f);
						i = 1;
						if (++guard > 32)
							break;
					}
				}
			}

			transform.position = new Vector3(DRx, DRy, DRz);

			switch (S)
			{
				case 1:
					zone.CS1 = true;
					break;
				case 2:
					zone.CS2 = true;
					break;
				case 3:
					zone.CS3 = true;
					break;
				case 4:
					zone.CS4 = true;
					break;
			}
		}
	}

	void DiceRotate(int face)
	{
		switch (face)
		{
			case 1:
				DRx = 270.0f;
				DRy = 0.0f;
				DRz = 0.0f;
				break;
			case 2:
				DRx = 0.0f;
				DRy = 0.0f;
				DRz = 90.0f;
				break;
			case 3:
				DRx = 180.0f;
				DRy = 90.0f;
				DRz = 0.0f;
				break;
			case 4:
				DRx = 0.0f;
				DRy = 0.0f;
				DRz = 0.0f;
				break;
			case 5:
				DRx = 0.0f;
				DRy = 0.0f;
				DRz = 270.0f;
				break;
			case 6:
				DRx = 90.0f;
				DRy = 0.0f;
				DRz = 0.0f;
				break;
		}
	}

	void DicePosition()
	{
		if (S1)
		{
			DRx = -1.524f;
			S1 = false;
			S = 1;
		}
		else if (S2)
		{
			DRx = -0.758f;
			S2 = false;
			S = 2;
		}
		else if (S3)
		{
			DRx = 0.0f;
			S3 = false;
			S = 3;
		}
		else if (S4)
		{
			DRx = 0.758f;
			S4 = false;
			S = 4;
		}
		else
		{
			DRx = 1.524f;
			S = 5;
		}

		DRy = 0.255f;
		DRz = -2.285f;

		zone.CS1 = S1;
		zone.CS2 = S2;
		zone.CS3 = S3;
		zone.CS4 = S4;
	}
}
