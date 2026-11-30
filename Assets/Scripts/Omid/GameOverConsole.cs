using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverConsole : MonoBehaviour
{
    [Header("Cameras & Viewpoints")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform consoleCameraTarget; // Empty GameObject placed right in front of the radio screen
    [SerializeField] private float cameraMoveDuration = 1.0f;

    [Header("Diegetic Radio UI")]
    [SerializeField] private GameObject normalRadioScreen;   // Optional: the "AWAKENED" mesh to hide on death
    [SerializeField] private GameObject gameOverWorldCanvas; // World-Space Canvas placed over the radio screen
    [SerializeField] private GameObject gameplayHUDCanvas;   // Hide crosshair/health HUD on death

    private bool isGameOver = false;
    private bool isRestarting = false;

    private void Start()
    {
        if (gameOverWorldCanvas != null)
        {
            gameOverWorldCanvas.SetActive(false);
        }
    }

    /// <summary>
    /// Call this from PlayerHealth.Die() instead of opening a flat DeathScreen.
    /// </summary>
    public void TriggerDiegeticGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (gameplayHUDCanvas != null)
        {
            gameplayHUDCanvas.SetActive(false);
        }

        StartCoroutine(PanToConsoleRoutine());
    }

    private IEnumerator PanToConsoleRoutine()
    {
        // Use unscaledDeltaTime so the camera still smoothly pans even if Time.timeScale == 0
        if (playerCamera != null && consoleCameraTarget != null)
        {
            Vector3 startPos = playerCamera.transform.position;
            Quaternion startRot = playerCamera.transform.rotation;
            float elapsed = 0f;

            while (elapsed < cameraMoveDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / cameraMoveDuration);

                playerCamera.transform.position = Vector3.Lerp(startPos, consoleCameraTarget.position, t);
                playerCamera.transform.rotation = Quaternion.Slerp(startRot, consoleCameraTarget.rotation, t);
                yield return null;
            }

            playerCamera.transform.position = consoleCameraTarget.position;
            playerCamera.transform.rotation = consoleCameraTarget.rotation;
        }

        // Swap the radio display to the clickable World-Space Game Over UI
        if (normalRadioScreen != null)
        {
            normalRadioScreen.SetActive(false);
        }

        if (gameOverWorldCanvas != null)
        {
            gameOverWorldCanvas.SetActive(true);
        }

        // Unlock cursor so the player can click the diegetic Retry button
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// Hook this up to the OnClick() event of your diegetic Retry button on the radio screen.
    /// </summary>
    public void RestartScene()
    {
        if (isRestarting) return;
        isRestarting = true;

        // Re-lock cursor and restore normal time before reloading
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}