using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EscapeRoomController : MonoBehaviour
{
    [SerializeField] private TMP_Text winText;
    [SerializeField] private string winMessage = "Bravo ! Vous avez réussi l'Escape Room !";
    [SerializeField] private float winDisplayDuration = 5f;

    private bool hasEscaped = false;

    private void Awake()
    {
        if (winText != null)
        {
            winText.text = string.Empty;
        }
    }

    private void Update()
    {
        bool rPressed = false;

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            rPressed = true;
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            rPressed = true;
        }

        if (rPressed)
        {
            ReloadCurrentScene();
        }
    }

    public void TriggerEscapeWin()
    {
        if (hasEscaped) return;
        hasEscaped = true;

        Debug.Log("[EscapeRoom] " + winMessage);

        if (winText != null)
        {
            winText.text = winMessage;
            StartCoroutine(HideWinMessageAfterDelay());
        }
    }

    public void ReloadCurrentScene()
    {
        Debug.Log("[EscapeRoom] Rechargement de la scène...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private IEnumerator HideWinMessageAfterDelay()
    {
        yield return new WaitForSeconds(winDisplayDuration);
        if (winText != null)
        {
            winText.text = string.Empty;
        }
    }
}