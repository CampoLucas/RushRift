using System.Collections;
using UnityEngine;

public class ExternalLinkHandler : MonoBehaviour
{
    [Header("Copy Toast Feedback")]
    [SerializeField] private CanvasGroup copiedToastGroup;
    [SerializeField] private float displayDuration = 1.8f;
    [SerializeField] private float fadeDuration = 0.25f;

    private Coroutine toastRoutine;

    private void Awake()
    {
        if (copiedToastGroup != null)
        {
            copiedToastGroup.alpha = 0f;
            copiedToastGroup.gameObject.SetActive(false);
        }
    }

    public void OpenURL(string url)
    {
        if (!string.IsNullOrWhiteSpace(url))
        {
            Application.OpenURL(url);
        }
    }

    public void CopyLinkToClipboard(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;

        GUIUtility.systemCopyBuffer = url;

        if (copiedToastGroup != null)
        {
            if (toastRoutine != null)
            {
                StopCoroutine(toastRoutine);
            }
            toastRoutine = StartCoroutine(ShowToastRoutine());
        }
    }

    private IEnumerator ShowToastRoutine()
    {
        copiedToastGroup.gameObject.SetActive(true);

        // Fade in
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            copiedToastGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        copiedToastGroup.alpha = 1f;

        // Hold visible
        yield return new WaitForSecondsRealtime(displayDuration);

        // Fade out
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            copiedToastGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        copiedToastGroup.alpha = 0f;
        copiedToastGroup.gameObject.SetActive(false);
        toastRoutine = null;
    }
}
