using UnityEngine;

public class Armoire : MonoBehaviour, IInteractable
{
    [SerializeField] private string clueMessage = "Indice : Cherchez le badge pour ouvrir la porte de sortie.";
    [SerializeField] private string promptMessage = "Appuyez sur E pour fouiller l'armoire";

    public string Prompt => promptMessage;

    public void Interact(Interactor who)
    {
        Debug.Log($"[Armoire] {clueMessage}");
    }
}