using System.Collections;
using UnityEngine;

public class ExitDoor : MonoBehaviour, IInteractable
{
    private enum DoorState
    {
        Locked,
        Closed,
        Opening,
        Open
    }

    [SerializeField] private string requiredItemId = "Badge";
    [SerializeField] private string lockedPrompt = "Appuyez sur E pour ouvrir (Badge requis)";
    [SerializeField] private string unlockedPrompt = "Appuyez sur E pour ouvrir la porte";
    [SerializeField] private float openDuration = 1.0f;
    [SerializeField] private Vector3 openRotationOffset = new Vector3(0f, 90f, 0f);
    [SerializeField] private bool hideOnComplete = false;

    private DoorState currentState = DoorState.Locked;
    private Inventory playerInventory;

    public string Prompt
    {
        get
        {
            if (currentState == DoorState.Opening || currentState == DoorState.Open)
                return string.Empty;

            bool hasKey = HasRequiredItem(playerInventory);
            return hasKey ? unlockedPrompt : lockedPrompt;
        }
    }

    private void OnEnable()
    {
        playerInventory = FindAnyObjectByType<Inventory>();
        currentState = HasRequiredItem(playerInventory) ? DoorState.Closed : DoorState.Locked;
    }

    public void Interact(Interactor who)
    {
        if (currentState == DoorState.Opening || currentState == DoorState.Open) return;

        if (who != null)
        {
            Inventory inv = who.GetComponentInParent<Inventory>();
            if (inv != null)
            {
                playerInventory = inv;
            }
        }

        bool hasKey = HasRequiredItem(playerInventory);
        if (!hasKey)
        {
            currentState = DoorState.Locked;
            Debug.Log("Mazal ma 3ndeksh l-badge! Sir jibo lwla.");
            return;
        }

        currentState = DoorState.Closed;
        StartCoroutine(OpenDoorRoutine());
    }

    private bool HasRequiredItem(Inventory inv)
    {
        return inv != null && inv.HasItem(requiredItemId, 1);
    }

    private IEnumerator OpenDoorRoutine()
    {
        currentState = DoorState.Opening;
        Debug.Log("Mabrouk! ExitDoor rah kat-t-hll (Opening)...");

        Quaternion startRot = transform.localRotation;
        Quaternion targetRot = startRot * Quaternion.Euler(openRotationOffset);

        float elapsed = 0f;
        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / openDuration);
            transform.localRotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }

        transform.localRotation = targetRot;
        currentState = DoorState.Open;
        Debug.Log("ExitDoor t-hllat kamla (Open)!");

        EscapeRoomController controller = FindAnyObjectByType<EscapeRoomController>();
        if (controller != null)
        {
            controller.TriggerEscapeWin();
        }

        if (hideOnComplete)
        {
            gameObject.SetActive(false);
        }
    }
}