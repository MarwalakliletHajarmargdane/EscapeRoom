using UnityEngine;

public class TestInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string promptMessage = "Appuyez sur E";

    public string Prompt => promptMessage;

    public void Interact(Interactor who)
    {
        Debug.Log($"Interaction avec {gameObject.name} par {who.name}", this);
    }
}