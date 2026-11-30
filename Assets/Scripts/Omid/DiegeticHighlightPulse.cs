using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Image))]
public class DiegeticHighlightPulse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Pulse Settings")]
    [SerializeField] private float pulseSpeed = 3.5f;
    [SerializeField] private float minAlpha = 0.25f;
    [SerializeField] private float maxAlpha = 1.0f;
    [SerializeField] private float scalePulseAmount = 0.06f; // Subtle 6% breathing scale

    [Header("Hover Feedback")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color hoverColor = new Color(1f, 0.95f, 0.5f, 1f);

    private Image highlightImage;
    private Vector3 baseScale;
    private bool isHovered = false;

    private void Awake()
    {
        highlightImage = GetComponent<Image>();
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        isHovered = false;
        transform.localScale = baseScale;
    }

    private void Update()
    {
        if (highlightImage == null) return;

        // Uses unscaledTime so the glow keeps pulsing while Time.timeScale == 0
        float wave = (Mathf.Sin(Time.unscaledTime * pulseSpeed) + 1f) * 0.5f;

        if (isHovered)
        {
            // Lock at bright full alpha and slightly larger scale when cursor hovers over button
            Color c = hoverColor;
            c.a = 1f;
            highlightImage.color = c;
            transform.localScale = baseScale * (1f + scalePulseAmount * 1.4f);
        }
        else
        {
            Color c = normalColor;
            c.a = Mathf.Lerp(minAlpha, maxAlpha, wave);
            highlightImage.color = c;

            float scaleOffset = Mathf.Lerp(0f, scalePulseAmount, wave);
            transform.localScale = baseScale * (1f + scaleOffset);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }
}