using UnityEngine;
using UnityEngine.InputSystem;
using Cinemachine;
using TMPro;
using System.Collections;
using FMODUnity;
using FMOD.Studio;

public class IntroSequenceController : MonoBehaviour
{
    [System.Serializable]
    public struct DialogueLine
    {
        public string speakerName;
        [TextArea(2, 4)] public string lineText;
        public float displayDuration;
        public float delayBeforeNext;
        public EventReference audioEvent; 
    }

    [Header("Cinemachine Cameras")]
    [SerializeField] private CinemachineVirtualCamera consoleCam;      
    [SerializeField] private CinemachineVirtualCamera roadOverviewCam; 
    [SerializeField] private CinemachineVirtualCamera signGlanceCam;   

    [Header("Sign & Environment Setup")]
    [SerializeField] private PassingSignController signController;
    [SerializeField] private PassingTreeSpawner treeSpawner;
    [SerializeField] private float glanceDuration = 3.5f;

    [Header("Jump Scare Setup")]
    [SerializeField] private ZombieJumpScare zombieJumpScare;
    [SerializeField] private float delayBeforeJumpScare = 1.0f;

    [Header("UI Subtitles & Skip Prompt")]
    [SerializeField] private TextMeshProUGUI subtitleTextUI;
    [SerializeField] private CanvasGroup subtitleCanvasGroup;
    [SerializeField] private GameObject skipPromptUI; // Drag your "Press Q to Skip" UI parent object here
    [SerializeField] private float textFadeSpeed = 4.0f;

    [Header("Walkie-Talkie Dialogue Sequence")]
    [SerializeField] private DialogueLine[] dialogueLines;

    private bool sequenceStarted = false;
    private bool sequenceSkipped = false;
    private Coroutine introCoroutine;
    private EventInstance currentDialogueInstance;

    private void Start()
    {
        if (consoleCam != null) consoleCam.Priority = 30;
        if (roadOverviewCam != null) roadOverviewCam.Priority = 10;
        if (signGlanceCam != null) signGlanceCam.Priority = 10;

        if (subtitleCanvasGroup != null)
        {
            subtitleCanvasGroup.alpha = 0f;
        }

        // Hide the "Press Q to Skip" prompt while sitting at the main menu console
        if (skipPromptUI != null)
        {
            skipPromptUI.SetActive(false);
        }

        if (dialogueLines == null || dialogueLines.Length == 0)
        {
            SetupDefaultScript();
        }
    }

    private void Update()
    {
        // Only allow pressing 'Q' to skip once the intro narrative has actually started
        if (sequenceStarted && !sequenceSkipped)
        {
            if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
            {
                SkipIntroToJumpScare();
            }
        }
    }

    public void BeginIntroFromButton()
    {
        if (sequenceStarted) return;
        sequenceStarted = true;
        sequenceSkipped = false;

        if (skipPromptUI != null)
        {
            skipPromptUI.SetActive(true);
        }

        introCoroutine = StartCoroutine(PlayIntroSequence());
    }

    public void SkipIntroToJumpScare()
    {
        if (sequenceSkipped) return;
        sequenceSkipped = true;

        if (introCoroutine != null)
        {
            StopCoroutine(introCoroutine);
        }

        // Stop any currently speaking FMOD dialogue line immediately
        StopCurrentDialogueAudio();

        // Hide skip prompt and subtitles
        if (skipPromptUI != null)
        {
            skipPromptUI.SetActive(false);
        }

        if (subtitleCanvasGroup != null)
        {
            subtitleCanvasGroup.alpha = 0f;
        }

        // Ensure cameras and environment are active for the jump scare
        if (consoleCam != null) consoleCam.Priority = 5;
        if (signGlanceCam != null) signGlanceCam.Priority = 5;
        if (roadOverviewCam != null) roadOverviewCam.Priority = 30;
        if (treeSpawner != null) treeSpawner.StartSpawningTrees();

        if (zombieJumpScare != null)
        {
            zombieJumpScare.TriggerJumpScare();
        }
        else
        {
            Debug.LogError("ZombieJumpScare component is NOT assigned in the Inspector!");
        }
    }

    private IEnumerator PlayIntroSequence()
    {
        if (consoleCam != null) consoleCam.Priority = 5;
        if (roadOverviewCam != null) roadOverviewCam.Priority = 20;

        yield return new WaitForSeconds(1.2f); 

        if (treeSpawner != null) treeSpawner.StartSpawningTrees();
        if (signController != null) signController.TriggerSignPass();
        if (signGlanceCam != null) signGlanceCam.Priority = 25; 

        yield return new WaitForSeconds(glanceDuration);

        if (signGlanceCam != null) signGlanceCam.Priority = 5;
        if (roadOverviewCam != null) roadOverviewCam.Priority = 30;

        yield return new WaitForSeconds(1.5f); 

        foreach (DialogueLine line in dialogueLines)
        {
            PlayDialogueAudio(line.audioEvent);

            string formattedText = string.IsNullOrEmpty(line.speakerName) 
                ? line.lineText 
                : $"<b>{line.speakerName}:</b> {line.lineText}";

            if (subtitleTextUI != null) subtitleTextUI.text = formattedText;

            yield return StartCoroutine(FadeSubtitles(1f));
            yield return new WaitForSeconds(line.displayDuration);
            yield return StartCoroutine(FadeSubtitles(0f));
            yield return new WaitForSeconds(line.delayBeforeNext);
        }

        // Hide skip prompt once narrative finishes naturally
        sequenceSkipped = true;
        if (skipPromptUI != null)
        {
            skipPromptUI.SetActive(false);
        }

        yield return new WaitForSeconds(delayBeforeJumpScare);

        if (zombieJumpScare != null)
        {
            zombieJumpScare.TriggerJumpScare();
        }
    }

    private void PlayDialogueAudio(EventReference eventRef)
    {
        StopCurrentDialogueAudio();

        if (!eventRef.IsNull)
        {
            currentDialogueInstance = RuntimeManager.CreateInstance(eventRef);
            currentDialogueInstance.start();
            currentDialogueInstance.release();
        }
    }

    private void StopCurrentDialogueAudio()
    {
        if (currentDialogueInstance.isValid())
        {
            currentDialogueInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            currentDialogueInstance.release();
        }
    }

    private IEnumerator FadeSubtitles(float targetAlpha)
    {
        if (subtitleCanvasGroup == null) yield break;

        while (!Mathf.Approximately(subtitleCanvasGroup.alpha, targetAlpha))
        {
            subtitleCanvasGroup.alpha = Mathf.MoveTowards(subtitleCanvasGroup.alpha, targetAlpha, Time.deltaTime * textFadeSpeed);
            yield return null;
        }
    }

    private void OnDestroy()
    {
        StopCurrentDialogueAudio();
    }

    private void SetupDefaultScript()
    {
        dialogueLines = new DialogueLine[]
        {
            new DialogueLine { speakerName = "Officer Jackson", lineText = "Unit 2-Alpha to Control, or any unit near the square.", displayDuration = 3.0f, delayBeforeNext = 0.5f },
            new DialogueLine { speakerName = "Bailey Morgan", lineText = "This is 3-Bravo, go ahead 2-Alpha.", displayDuration = 2.0f, delayBeforeNext = 0.5f },
            new DialogueLine { speakerName = "Officer Jackson", lineText = "3-Bravo, we have a code 10-54 out here. Heavy localized fog, citizens unaccounted for. Requesting immediate backup at the city square.", displayDuration = 6.0f, delayBeforeNext = 0.5f },
            new DialogueLine { speakerName = "Bailey Morgan", lineText = "Copy that... did you say fog? Give me a break, Alpha.", displayDuration = 3.0f, delayBeforeNext = 0.5f },
            new DialogueLine { speakerName = "Officer Jackson", lineText = "It's real. We need boots on the groun—", displayDuration = 3.0f, delayBeforeNext = 0.2f },
            new DialogueLine { speakerName = "Officer Jackson", lineText = "[Radio Static]SHOTS FIRED! SHOTS FIRED!", displayDuration = 2.5f, delayBeforeNext = 0.3f },
            new DialogueLine { speakerName = "Bailey Morgan", lineText = "2-Alpha, status! 2-Alpha, come in!", displayDuration = 2.5f, delayBeforeNext = 0.3f },
            new DialogueLine { speakerName = "Officer Jackson", lineText = "*Growls* [Radio Static]... HELP!!!", displayDuration = 2.5f, delayBeforeNext = 1.0f }
        };
    }
}