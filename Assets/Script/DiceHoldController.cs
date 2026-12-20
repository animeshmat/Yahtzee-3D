using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DiceHoldController : MonoBehaviour
{
    private float rotationX, rotationY, rotationZ;
    private float positionX, positionY, positionZ;

    private bool slot1Free, slot2Free, slot3Free, slot4Free;
    private int assignedHoldSlot;

    public static Vector3 diceVelocity;

    private Rigidbody body;
    private DiceRoller roller;
    private DiceFaceReader faceReader;
    private Transform[] allDice;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        roller = GetComponent<DiceRoller>();
        faceReader = GameObject.Find("DiceCheck").GetComponent<DiceFaceReader>();
        allDice = new Transform[5];
        for (int i = 0; i < 5; i++)
            allDice[i] = GameObject.Find("Dice_0" + (i + 1)).transform;
    }

    void Update()
    {
        diceVelocity = body.linearVelocity;

        if (Time.timeScale == 0f || faceReader.throwCount < 1)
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

        DiceHoldController clicked = hit.collider.GetComponentInParent<DiceHoldController>();
        if (clicked != this)
            return;

        ToggleHold();
    }

    void ToggleHold()
    {
        if (Time.timeScale == 0f || faceReader.throwCount < 1)
            return;

        slot1Free = faceReader.holdSlotAvailable1;
        slot2Free = faceReader.holdSlotAvailable2;
        slot3Free = faceReader.holdSlotAvailable3;
        slot4Free = faceReader.holdSlotAvailable4;

        if (faceReader.throwCount > 2)
            return;

        if (roller.enabled)
            HoldDie();
        else
            ReleaseDie();
    }

    void HoldDie()
    {
        roller.enabled = false;

        int face = FaceForThisDie();
        SetRotationForFace(face);
        transform.eulerAngles = new Vector3(rotationX, rotationY, rotationZ);

        AssignNextHoldSlot();
        transform.position = new Vector3(positionX, positionY, positionZ);
    }

    void ReleaseDie()
    {
        roller.enabled = true;

        positionX = Random.Range(-1.5f, 1.5f);
        positionZ = Random.Range(-1.5f, 1.5f);

        int attempts = 0;
        for (int i = 0; i < 5; i++)
        {
            Vector3 other = allDice[i].position;
            float otherX = other.x;
            float otherZ = other.z;

            if (otherX - 0.65f < positionX && positionX < otherX + 0.65f
                && otherZ - 0.65f < positionZ && positionZ < otherZ + 0.65f)
            {
                positionX = Random.Range(-1.5f, 1.5f);
                positionZ = Random.Range(-1.5f, 1.5f);
                i = -1;
                if (++attempts > 32)
                    break;
            }
        }

        transform.position = new Vector3(positionX, positionY, positionZ);

        switch (assignedHoldSlot)
        {
            case 1: faceReader.holdSlotAvailable1 = true; break;
            case 2: faceReader.holdSlotAvailable2 = true; break;
            case 3: faceReader.holdSlotAvailable3 = true; break;
            case 4: faceReader.holdSlotAvailable4 = true; break;
        }
    }

    int FaceForThisDie()
    {
        switch (name)
        {
            case "Dice_01": return faceReader.die1Face;
            case "Dice_02": return faceReader.die2Face;
            case "Dice_03": return faceReader.die3Face;
            case "Dice_04": return faceReader.die4Face;
            case "Dice_05": return faceReader.die5Face;
            default: return 0;
        }
    }

    void SetRotationForFace(int face)
    {
        switch (face)
        {
            case 1:
                rotationX = 270f; rotationY = 0f; rotationZ = 0f;
                break;
            case 2:
                rotationX = 0f; rotationY = 0f; rotationZ = 90f;
                break;
            case 3:
                rotationX = 180f; rotationY = 90f; rotationZ = 0f;
                break;
            case 4:
                rotationX = 0f; rotationY = 0f; rotationZ = 0f;
                break;
            case 5:
                rotationX = 0f; rotationY = 0f; rotationZ = 270f;
                break;
            case 6:
                rotationX = 90f; rotationY = 0f; rotationZ = 0f;
                break;
        }
    }

    void AssignNextHoldSlot()
    {
        if (slot1Free)
        {
            positionX = -1.524f;
            slot1Free = false;
            assignedHoldSlot = 1;
        }
        else if (slot2Free)
        {
            positionX = -0.758f;
            slot2Free = false;
            assignedHoldSlot = 2;
        }
        else if (slot3Free)
        {
            positionX = 0f;
            slot3Free = false;
            assignedHoldSlot = 3;
        }
        else if (slot4Free)
        {
            positionX = 0.758f;
            slot4Free = false;
            assignedHoldSlot = 4;
        }
        else
        {
            positionX = 1.524f;
            assignedHoldSlot = 5;
        }

        positionY = 0.255f;
        positionZ = -2.285f;

        faceReader.holdSlotAvailable1 = slot1Free;
        faceReader.holdSlotAvailable2 = slot2Free;
        faceReader.holdSlotAvailable3 = slot3Free;
        faceReader.holdSlotAvailable4 = slot4Free;
    }
}
