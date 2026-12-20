using UnityEngine;
using UnityEngine.InputSystem;

public class DiceRoller : MonoBehaviour
{
    private Rigidbody body;
    private DiceFaceReader faceReader;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        faceReader = GameObject.Find("DiceCheck").GetComponent<DiceFaceReader>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        // Yahtzee allows up to 3 rolls; after that this die stops responding.
        if (faceReader.throwCount > 2)
            enabled = false;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
        {
            float torqueX = Random.Range(0, 500);
            float torqueY = Random.Range(0, 500);
            float torqueZ = Random.Range(0, 500);
            transform.position = new Vector3(0, 2, 0);
            transform.rotation = Quaternion.identity;
            body.AddForce(transform.up * 500);
            body.AddTorque(torqueX, torqueY, torqueZ);
        }
    }
}
