using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-32000)]
internal sealed class UiSfxAutoBinder : MonoBehaviour
{
    private static UiSfxAutoBinder instance;
    private const float ScanIntervalSeconds = 0.35f;
    private float nextScanTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (instance != null)
            return;

        var root = new GameObject("UI SFX Auto Binder");
        root.AddComponent<UiSfxAutoBinder>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        if (instance == this)
            instance = null;
    }

    private void Start()
    {
        BindAllControls();
        nextScanTime = Time.unscaledTime + ScanIntervalSeconds;
    }

    private void Update()
    {
        if (Time.unscaledTime < nextScanTime)
            return;

        nextScanTime = Time.unscaledTime + ScanIntervalSeconds;
        BindAllControls();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BindAllControls();
    }

    private static void BindAllControls()
    {
        Selectable[] controls = FindObjectsByType<Selectable>(
            FindObjectsInactive.Include);

        foreach (Selectable control in controls)
        {
            if (control == null)
                continue;

            UiClickSfx clickSfx =
                control.GetComponent<UiClickSfx>();
            if (clickSfx == null)
                clickSfx = control.gameObject.AddComponent<UiClickSfx>();

            clickSfx.Bind(control);
        }
    }
}