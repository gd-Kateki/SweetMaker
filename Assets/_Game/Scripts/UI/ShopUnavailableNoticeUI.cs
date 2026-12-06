using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class ShopUnavailableNoticeUI : MonoBehaviour
{
    private const float NoticeDuration = 1.8f;
    private const float FadeDuration = 0.25f;

    private Button shopButton;
    private GameObject noticeRoot;
    private CanvasGroup noticeCanvasGroup;
    private Coroutine hideRoutine;

    private void Awake()
    {
        shopButton = GetComponent<Button>();
        if (shopButton == null)
        {
            Debug.LogError("ShopUnavailableNoticeUI requires a Button on the same object.", this);
            enabled = false;
            return;
        }

        CreateNotice();
        shopButton.onClick.AddListener(ShowNotice);
    }

    private void OnDestroy()
    {
        if (shopButton != null)
            shopButton.onClick.RemoveListener(ShowNotice);

        if (hideRoutine != null)
            StopCoroutine(hideRoutine);
    }

    private void CreateNotice()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("ShopUnavailableNoticeUI requires a parent Canvas.", this);
            enabled = false;
            return;
        }

        noticeRoot = new GameObject(
            "ShopUnavailableNotice",
            typeof(RectTransform),
            typeof(CanvasGroup),
            typeof(Image),
            typeof(Outline));
        noticeRoot.transform.SetParent(canvas.transform, false);
        noticeRoot.transform.SetAsLastSibling();

        RectTransform noticeRect = (RectTransform)noticeRoot.transform;
        noticeRect.anchorMin = noticeRect.anchorMax = new Vector2(0.5f, 0.5f);
        noticeRect.pivot = new Vector2(0.5f, 0.5f);
        noticeRect.anchoredPosition = new Vector2(0f, -360f);
        noticeRect.sizeDelta = new Vector2(460f, 104f);

        Image background = noticeRoot.GetComponent<Image>();
        background.color = new Color(0.20f, 0.10f, 0.29f, 0.98f);
        background.raycastTarget = false;

        Outline outline = noticeRoot.GetComponent<Outline>();
        outline.effectColor = new Color(1f, 0.78f, 0.25f, 0.95f);
        outline.effectDistance = new Vector2(2f, -2f);
        outline.useGraphicAlpha = false;

        noticeCanvasGroup = noticeRoot.GetComponent<CanvasGroup>();
        noticeCanvasGroup.interactable = false;
        noticeCanvasGroup.blocksRaycasts = false;

        GameObject labelObject = new GameObject(
            "Message",
            typeof(RectTransform),
            typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(noticeRoot.transform, false);

        RectTransform labelRect = (RectTransform)labelObject.transform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(14f, 8f);
        labelRect.offsetMax = new Vector2(-14f, -8f);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.text = "No Shop yet!";
        label.fontSize = 44f;
        label.fontSizeMin = 28f;
        label.fontSizeMax = 44f;
        label.enableAutoSizing = true;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color(1f, 0.94f, 0.78f, 1f);
        label.raycastTarget = false;

        noticeRoot.SetActive(false);
    }

    private void ShowNotice()
    {
        if (noticeRoot == null)
            return;

        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        noticeRoot.transform.SetAsLastSibling();
        noticeCanvasGroup.alpha = 1f;
        noticeRoot.SetActive(true);
        hideRoutine = StartCoroutine(HideNotice());
    }

    private IEnumerator HideNotice()
    {
        yield return new WaitForSecondsRealtime(NoticeDuration);

        float elapsed = 0f;
        while (elapsed < FadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            noticeCanvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / FadeDuration);
            yield return null;
        }

        noticeCanvasGroup.alpha = 0f;
        noticeRoot.SetActive(false);
        hideRoutine = null;
    }
}