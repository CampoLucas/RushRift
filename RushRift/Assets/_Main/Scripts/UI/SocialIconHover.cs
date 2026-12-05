using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class SocialIconHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Scale Settings")]
    [SerializeField] private float hoverScale = 1.15f;
    [SerializeField] private float animationSpeed = 12f;

    [Header("Color / Opacity Settings")]
    [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 0.75f);
    [SerializeField] private Color hoverColor = Color.white;

    private Image iconImage;
    private Vector3 targetScale;
    private Color targetColor;

    private void Awake()
    {
        iconImage = GetComponent<Image>();
        targetScale = Vector3.one;
        targetColor = normalColor;
        iconImage.color = normalColor;
    }

    private void OnDisable()
    {
        // Reset state if the menu closes while hovered
        transform.localScale = Vector3.one;
        targetScale = Vector3.one;
        if (iconImage != null)
        {
            iconImage.color = normalColor;
            targetColor = normalColor;
        }
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * animationSpeed);
        iconImage.color = Color.Lerp(iconImage.color, targetColor, Time.unscaledDeltaTime * animationSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = Vector3.one * hoverScale;
        targetColor = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = Vector3.one;
        targetColor = normalColor;
    }
}