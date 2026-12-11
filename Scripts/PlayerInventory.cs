using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public bool HasBadge { get; private set; }

    public void CollectBadge()
    {
        HasBadge = true;
        Debug.Log("Badge récupéré !");
    }
}