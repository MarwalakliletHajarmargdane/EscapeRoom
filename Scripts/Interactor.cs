using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private float maxDistance = 2.5f;

    public bool HasBadge { get; private set; }

    private IInteractable currentInteractable;

    public void CollectBadge()
    {
        HasBadge = true;
    }

    private void Awake()
    {
        if (playerCamera == null)
        {
            Debug.LogError($"[{gameObject.name}] Le champ 'playerCamera' est vide sur {nameof(Interactor)}.", this);
        }

        if (promptText == null)
        {
            Debug.LogError($"[{gameObject.name}] Le champ 'promptText' est vide sur {nameof(Interactor)}.", this);
        }
    }

    private void Update()
    {
        UpdateTarget();

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E msha l-bloc! currentInteractable = " + (currentInteractable != null));

            if (currentInteractable != null)
            {
                currentInteractable.Interact(this);
            }
        }
    }

    private void UpdateTarget()
    {
        currentInteractable = null;

        if (playerCamera == null)
        {
            SetPrompt(string.Empty);
            return;
        }

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
            if (interactable != null)
            {
                currentInteractable = interactable;
                SetPrompt(currentInteractable.Prompt);
                return;
            }
        }

        SetPrompt(string.Empty);
    }

    private void SetPrompt(string message)
    {
        if (promptText != null && promptText.text != message)
        {
            promptText.text = message;
        }
    }
}