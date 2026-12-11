using System.Collections;
using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private TMP_Text notificationText;
    [SerializeField] private float displayDuration = 2.5f;

    private Coroutine hideRoutine;

    private void Awake()
    {
        if (inventory == null)
        {
            inventory = FindAnyObjectByType<Inventory>();
        }

        if (notificationText != null)
        {
            notificationText.text = string.Empty;
        }
    }

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.ItemAdded += OnItemAdded;
        }
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.ItemAdded -= OnItemAdded;
        }
    }

    private void OnItemAdded(string itemId, int totalCount)
    {
        if (notificationText == null) return;

        notificationText.text = $"Nouvel objet : {itemId} (x{totalCount})";

        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
        }
        hideRoutine = StartCoroutine(ClearAfterDelay());
    }

    private IEnumerator ClearAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        if (notificationText != null)
        {
            notificationText.text = string.Empty;
        }
        hideRoutine = null;
    }
}