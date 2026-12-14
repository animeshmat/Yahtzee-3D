using UnityEngine;
using UnityEngine.InputSystem;

public class DiceScript : MonoBehaviour
{
	private Rigidbody rb;
	private DiceCheckZoneScript zone;

	void Awake()
	{
		rb = GetComponent<Rigidbody>();
		zone = GameObject.Find("DiceCheck").GetComponent<DiceCheckZoneScript>();
	}

	void Update()
	{
		if (Time.timeScale == 0f)
			return;

		if (zone.Throw > 2)
			enabled = false;

		Keyboard keyboard = Keyboard.current;
		if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
		{
			float dirX = Random.Range(0, 500);
			float dirY = Random.Range(0, 500);
			float dirZ = Random.Range(0, 500);
			transform.position = new Vector3(0, 2, 0);
			transform.rotation = Quaternion.identity;
			rb.AddForce(transform.up * 500);
			rb.AddTorque(dirX, dirY, dirZ);
		}
	}
}
