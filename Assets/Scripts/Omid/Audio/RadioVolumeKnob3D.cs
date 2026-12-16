using UnityEngine;

public class RadioVolumeKnob3D : MonoBehaviour
{
    public enum InteractionType
    {
        RadialSpin,     // Orbit mouse around dial center
        LinearDrag      // Drag mouse Up/Right or Down/Left
    }

    [Header("Interaction & Direction")]
    [SerializeField] private InteractionType interactionMode = InteractionType.RadialSpin;

    [Tooltip("Check this if your local 3D mesh facing rotates backward relative to the camera")]
    [SerializeField] private bool invertDirection = false;

    [Tooltip("LayerMask for the knob collider (set to Everything or your Interactable layer)")]
    [SerializeField] private LayerMask knobLayerMask = ~0;

    [Header("Z-Axis Limits")]
    [Tooltip("Angle offset at 0 Volume")]
    [SerializeField] private float minZAngle = -135f;

    [Tooltip("Angle offset at 1 (Max) Volume")]
    [SerializeField] private float maxZAngle = 135f;

    [Header("Tactile Feel & Inertia")]
    [Tooltip("Inertia speed. Lower values (10-15) feel heavier; higher values (25-30) feel snappier.")]
    [SerializeField] private float smoothingSpeed = 18f;

    [Tooltip("Sensitivity multiplier when using Linear Drag mode")]
    [SerializeField] private float linearSensitivity = 1.5f;

    [Header("Camera Reference")]
    [Tooltip("Leave blank to automatically pick up Main Camera")]
    [SerializeField] private Camera targetCamera;

    [Header("State")]
    [Range(0f, 1f)]
    [SerializeField] private float currentVolume = 1f;

    private float targetZAngle;
    private float displayedZAngle;
    private float previousMouseAngle;
    private Vector3 previousMousePos;
    private Vector3 baseLocalEuler;
    private bool isDragging = false;
    private Collider knobCollider;

    private void Awake()
    {
        knobCollider = GetComponent<Collider>();
    }

    private void Start()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        // Cache base local angles to protect X and Y orientation
        baseLocalEuler = transform.localEulerAngles;

        // Sync initial volume from AudioManager
        if (AudioManager.instance != null)
        {
            currentVolume = AudioManager.instance.masterVolume;
        }

        // Set initial Z target angle based on volume
        targetZAngle = Mathf.Lerp(minZAngle, maxZAngle, currentVolume);
        displayedZAngle = targetZAngle;
        ApplyZRotation(displayedZAngle);
    }

    private void Update()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
            if (targetCamera == null) return;
        }

        HandleMouseInput();

        // Use unscaledDeltaTime so smooth rotation still works when Time.timeScale == 0 (Paused)
        if (Mathf.Abs(displayedZAngle - targetZAngle) > 0.001f)
        {
            displayedZAngle = Mathf.Lerp(displayedZAngle, targetZAngle, Time.unscaledDeltaTime * smoothingSpeed);
            ApplyZRotation(displayedZAngle);
        }
    }

    private void HandleMouseInput()
    {
        // 1. Check for initial click directly via Raycast (works reliably at Time.timeScale = 0)
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, knobLayerMask, QueryTriggerInteraction.Collide))
            {
                if (hit.collider == knobCollider || hit.transform.IsChildOf(transform))
                {
                    isDragging = true;
                    previousMousePos = Input.mousePosition;
                    previousMouseAngle = GetMouseAngleOnScreen();
                }
            }
        }

        // 2. Process drag while mouse button is held down
        if (isDragging && Input.GetMouseButton(0))
        {
            if (interactionMode == InteractionType.RadialSpin)
            {
                float currentMouseAngle = GetMouseAngleOnScreen();
                float frameDelta = Mathf.DeltaAngle(previousMouseAngle, currentMouseAngle);
                previousMouseAngle = currentMouseAngle;

                if (invertDirection) frameDelta = -frameDelta;

                targetZAngle = Mathf.Clamp(targetZAngle + frameDelta, minZAngle, maxZAngle);
            }
            else // Linear Drag
            {
                Vector3 mouseDelta = Input.mousePosition - previousMousePos;
                previousMousePos = Input.mousePosition;

                float dragAmount = (mouseDelta.x + mouseDelta.y) * linearSensitivity;
                if (invertDirection) dragAmount = -dragAmount;

                targetZAngle = Mathf.Clamp(targetZAngle + dragAmount, minZAngle, maxZAngle);
            }

            currentVolume = Mathf.InverseLerp(minZAngle, maxZAngle, targetZAngle);

            if (AudioManager.instance != null)
            {
                AudioManager.instance.masterVolume = currentVolume;
            }
        }

        // 3. Release drag & save volume setting
        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;

            if (AudioManager.instance != null)
            {
                AudioManager.instance.SaveVolumeSettings();
            }
        }
    }

    private float GetMouseAngleOnScreen()
    {
        Vector3 knobScreenPos = targetCamera.WorldToScreenPoint(transform.position);
        Vector3 mouseDirection = Input.mousePosition - knobScreenPos;

        return Mathf.Atan2(mouseDirection.y, mouseDirection.x) * Mathf.Rad2Deg;
    }

    private void ApplyZRotation(float zAngle)
    {
        transform.localEulerAngles = new Vector3(
            baseLocalEuler.x,
            baseLocalEuler.y,
            baseLocalEuler.z + zAngle
        );
    }
}