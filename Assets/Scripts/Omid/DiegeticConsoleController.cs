using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class DiegeticConsoleController : MonoBehaviour
{
    [Header("Cameras & Viewpoints")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private PlayerShoot playerShoot;
    [SerializeField] private Transform consoleCameraTarget; // Empty GameObject aimed straight at DiegeticCanvas
    [SerializeField] private float cameraPanDuration = 0.65f;

    [Header("Diegetic Radio UI (Inside DiegeticCanvas)")]
    [SerializeField] private GameObject diegeticCanvasRoot;  // Your DiegeticCanvas object
    [SerializeField] private TMP_Text radioScreenText;       // Text (TMP) under GameOver ("Game Over" / "Paused")
    [SerializeField] private GameObject replayPromptObject;  // ReplayPrompt (active ONLY on Game Over)
    [SerializeField] private GameObject quitPromptObject;    // QuitPrompt (active on both Pause & Game Over)

    [Header("HUD & Crosshair")]
    [SerializeField] private GameObject playerHUD;           // PlayerHUD to hide while looking at console
    [SerializeField] private GameObject crosshairObject;     // Drag your Crosshair (or Reload prompt parent) here
    [SerializeField] private GameObject oldDeathScreen;      // Optional: ensures old flat DeathScreen stays hidden

    private Vector3 savedCamLocalPos;
    private Quaternion savedCamLocalRot;
    private bool hasSavedCamPose = false;

    private bool isPaused = false;
    private bool isGameOver = false;
    private bool isTransitioning = false;
    private Coroutine cameraRoutine;

    private void Start()
    {
        if (diegeticCanvasRoot != null)
            diegeticCanvasRoot.SetActive(false);

        if (oldDeathScreen != null)
            oldDeathScreen.SetActive(false);

        if (crosshairObject != null)
            crosshairObject.SetActive(true);
    }

    private void Update()
    {
        // Do not allow pausing if dead or mid-camera transition
        if (isGameOver || isTransitioning)
            return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused || isGameOver || isTransitioning) return;

        isPaused = true;
        Time.timeScale = 0f;

        SaveCameraPose();
        SetGameplayControlsEnabled(false);
        SetHUDAndCrosshairVisible(false);

        // Configure radio screen for PAUSED state (Hide Replay, Show Quit)
        if (radioScreenText != null)
            radioScreenText.text = "Paused";

        if (replayPromptObject != null)
            replayPromptObject.SetActive(false);

        if (quitPromptObject != null)
            quitPromptObject.SetActive(true);

        StartCameraTransition(toConsole: true, showDiegeticUIAtEnd: true);
    }

    public void ResumeGame()
    {
        if (!isPaused || isGameOver || isTransitioning) return;

        isPaused = false;

        // Hide diegetic prompts immediately as camera pans back up
        if (diegeticCanvasRoot != null)
            diegeticCanvasRoot.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        StartCameraTransition(toConsole: false, showDiegeticUIAtEnd: false);
    }

    /// <summary>
    /// Call this from PlayerHealth.Die()
    /// </summary>
    public void TriggerGameOver()
    {
        if (isGameOver) return;

        Debug.Log("DiegeticConsoleController: TriggerGameOver called!");

        isGameOver = true;
        isPaused = false;
        Time.timeScale = 0f;

        SaveCameraPose();
        SetGameplayControlsEnabled(false);
        SetHUDAndCrosshairVisible(false);

        // Configure radio screen for GAME OVER state (Show both Replay and Quit)
        if (radioScreenText != null)
            radioScreenText.text = "Game Over";

        if (replayPromptObject != null)
            replayPromptObject.SetActive(true);

        if (quitPromptObject != null)
            quitPromptObject.SetActive(true);

        if (oldDeathScreen != null)
            oldDeathScreen.SetActive(false);

        StartCameraTransition(toConsole: true, showDiegeticUIAtEnd: true);
    }

    private void SetHUDAndCrosshairVisible(bool visible)
    {
        if (playerHUD != null)
            playerHUD.SetActive(visible);

        if (crosshairObject != null)
            crosshairObject.SetActive(visible);
    }

    private void SaveCameraPose()
    {
        if (playerCamera != null && !hasSavedCamPose)
        {
            savedCamLocalPos = playerCamera.transform.localPosition;
            savedCamLocalRot = playerCamera.transform.localRotation;
            hasSavedCamPose = true;
        }
    }

    private void SetGameplayControlsEnabled(bool enabled)
    {
        if (playerLook != null)
        {
            if (enabled) playerLook.UnlockLook();
            else playerLook.LockLook();
        }

        if (playerShoot != null)
        {
            playerShoot.enabled = enabled;
        }
    }

    private void StartCameraTransition(bool toConsole, bool showDiegeticUIAtEnd)
    {
        if (cameraRoutine != null)
            StopCoroutine(cameraRoutine);

        cameraRoutine = StartCoroutine(PanCameraRoutine(toConsole, showDiegeticUIAtEnd));
    }

    private IEnumerator PanCameraRoutine(bool toConsole, bool showDiegeticUIAtEnd)
    {
        isTransitioning = true;

        if (playerCamera != null && consoleCameraTarget != null)
        {
            Vector3 startWorldPos = playerCamera.transform.position;
            Quaternion startWorldRot = playerCamera.transform.rotation;

            Vector3 targetWorldPos = toConsole
                ? consoleCameraTarget.position
                : (playerCamera.transform.parent != null
                    ? playerCamera.transform.parent.TransformPoint(savedCamLocalPos)
                    : savedCamLocalPos);

            Quaternion targetWorldRot = toConsole
                ? consoleCameraTarget.rotation
                : (playerCamera.transform.parent != null
                    ? playerCamera.transform.parent.rotation * savedCamLocalRot
                    : savedCamLocalRot);

            float elapsed = 0f;
            while (elapsed < cameraPanDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / cameraPanDuration);

                playerCamera.transform.position = Vector3.Lerp(startWorldPos, targetWorldPos, t);
                playerCamera.transform.rotation = Quaternion.Slerp(startWorldRot, targetWorldRot, t);
                yield return null;
            }

            if (toConsole)
            {
                playerCamera.transform.position = consoleCameraTarget.position;
                playerCamera.transform.rotation = consoleCameraTarget.rotation;
            }
            else
            {
                playerCamera.transform.localPosition = savedCamLocalPos;
                playerCamera.transform.localRotation = savedCamLocalRot;
            }
        }

        if (toConsole)
        {
            if (diegeticCanvasRoot != null && showDiegeticUIAtEnd)
                diegeticCanvasRoot.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            hasSavedCamPose = false;

            SetHUDAndCrosshairVisible(true);
            SetGameplayControlsEnabled(true);
            Time.timeScale = 1f;
        }

        isTransitioning = false;
    }

    /// <summary>
    /// Hook up to ReplayPrompt Button -> OnClick()
    /// </summary>
    public void OnReplayClicked()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Hook up to QuitPrompt Button -> OnClick()
    /// </summary>
    public void OnQuitClicked()
    {
        Time.timeScale = 1f;
        Debug.Log("Quitting Game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}