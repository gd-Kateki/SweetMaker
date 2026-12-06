using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
internal sealed class UiClickSfx : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    ISubmitHandler,
    IMoveHandler
{
    private Selectable control;
    private Button button;
    private Slider slider;
    private bool buttonClickPending;
    private Coroutine clearPointerPressRoutine;
    private float lastSliderValue;

    internal static bool TryPlay(Button button)
    {
        if (button == null ||
            !button.isActiveAndEnabled ||
            !button.IsInteractable())
        {
            return false;
        }

        // Bound controls play on pointer-down or through their onClick event.
        // Keep this helper for callers that run before the automatic binder sees
        // a newly-created control.
        if (button.GetComponent<UiClickSfx>() != null)
            return true;

        return AudioManager.TryPlay(SfxId.UI_Click);
    }

    private void Awake()
    {
        Bind(GetComponent<Selectable>());
    }

    private void OnEnable()
    {
        if (control == null)
            Bind(GetComponent<Selectable>());
    }

    private void OnDisable()
    {
        buttonClickPending = false;
        if (clearPointerPressRoutine != null)
        {
            StopCoroutine(clearPointerPressRoutine);
            clearPointerPressRoutine = null;
        }
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(HandleButtonClick);
    }

    internal void Bind(Selectable target)
    {
        if (target == null || control == target)
            return;

        if (button != null)
            button.onClick.RemoveListener(HandleButtonClick);

        control = target;
        button = target as Button;
        slider = target as Slider;
        if (slider != null)
            lastSliderValue = slider.value;

        if (button != null)
            button.onClick.AddListener(HandleButtonClick);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!CanInteract())
            return;

        if (button != null)
        {
            buttonClickPending = true;
            if (clearPointerPressRoutine != null)
            {
                StopCoroutine(clearPointerPressRoutine);
                clearPointerPressRoutine = null;
            }
        }

        if (slider != null)
            lastSliderValue = slider.value;

        PlayUiClick();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (button == null || !buttonClickPending)
            return;

        if (clearPointerPressRoutine != null)
            StopCoroutine(clearPointerPressRoutine);
        clearPointerPressRoutine = StartCoroutine(
            ClearCancelledPointerPress());
    }

    public void OnSubmit(BaseEventData eventData)
    {
        // Buttons are handled through onClick, which is also used for keyboard
        // and gamepad submission. Other Selectables need their own submit cue.
        if (button == null && CanInteract())
            PlayUiClick();
    }

    public void OnMove(AxisEventData eventData)
    {
        if (slider == null || !CanInteract())
            return;

        if (!Mathf.Approximately(lastSliderValue, slider.value))
        {
            lastSliderValue = slider.value;
            PlayUiClick();
        }
    }

    private void HandleButtonClick()
    {
        if (buttonClickPending)
        {
            buttonClickPending = false;
            if (clearPointerPressRoutine != null)
            {
                StopCoroutine(clearPointerPressRoutine);
                clearPointerPressRoutine = null;
            }

            return;
        }

        if (CanInteract())
            PlayUiClick();
    }

    private IEnumerator ClearCancelledPointerPress()
    {
        yield return null;
        buttonClickPending = false;
        clearPointerPressRoutine = null;
    }

    private bool CanInteract()
    {
        return control != null &&
               control.isActiveAndEnabled &&
               control.IsInteractable();
    }

    private static void PlayUiClick()
    {
        AudioManager.TryPlay(SfxId.UI_Click);
    }
}