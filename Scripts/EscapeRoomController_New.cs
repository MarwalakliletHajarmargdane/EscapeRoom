using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class EscapeRoomController_New : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text winText;
    [SerializeField] private string winMessage = "Bravo ! Vous avez réussi l'Escape Room !";

    private bool hasWon = false;

    private void Awake()
    {
        if (winText != null)
        {
            winText.text = string.Empty;
            winText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            ReloadCurrentScene();
        }
    }

    public void TriggerEscapeWin()
    {
        if (hasWon)
        {
            return;
        }

        hasWon = true;
        Debug.Log($"[EscapeRoom] {winMessage}");

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = winMessage;
        }
    }

    public void ReloadCurrentScene()
    {
        Debug.Log("[EscapeRoom] Rechargement de la scène...");
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}