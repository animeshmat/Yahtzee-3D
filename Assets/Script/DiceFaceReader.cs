using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DiceFaceReader : MonoBehaviour
{
    public int die1Face, die2Face, die3Face, die4Face, die5Face;
    public bool holdSlotAvailable1, holdSlotAvailable2, holdSlotAvailable3, holdSlotAvailable4;
    public int throwCount = 0;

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

        if (Time.timeScale > 0f && keyboard.spaceKey.wasPressedThisFrame && throwCount < 10)
            throwCount++;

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
        Vector3 velocity = DiceHoldController.diceVelocity;
        if (velocity.x != 0f || velocity.y != 0f || velocity.z != 0f)
            return;

        if (!faceByCollider.TryGetValue(col.GetEntityId(), out int id))
            return;

        int face = id % 10;
        switch (id / 10)
        {
            case 1: die1Face = face; break;
            case 2: die2Face = face; break;
            case 3: die3Face = face; break;
            case 4: die4Face = face; break;
            case 5: die5Face = face; break;
        }
    }
}
