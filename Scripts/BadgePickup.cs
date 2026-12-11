using UnityEngine;

public class BadgePickup : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemId = "Badge";
    [SerializeField] private int amount = 1;
    [SerializeField] private string promptMessage = "Appuyez sur E pour prendre le badge";

    public string Prompt => promptMessage;

    public void Interact(Interactor who)
    {
        if (who == null) return;

        Inventory inv = who.GetComponentInParent<Inventory>();
        if (inv == null)
        {
            inv = FindAnyObjectByType<Inventory>();
        }

        if (inv != null)
        {
            inv.AddItem(itemId, amount);
        }

        Debug.Log("Interact dyal BadgePickup t-kheddm !");
        Debug.Log("Badge récupéré !");
        gameObject.SetActive(false);
    }
}