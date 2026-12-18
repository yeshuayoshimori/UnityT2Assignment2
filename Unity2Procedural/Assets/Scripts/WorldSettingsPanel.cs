using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorldSettingsPanel : MonoBehaviour
{
    [SerializeField] private WorldGenerator world;

    [Header("Sliders")]
    [SerializeField] private Slider scaleSlider;
    [SerializeField] private TMP_Text scaleLabel;
    [SerializeField] private Slider heightSlider;
    [SerializeField] private TMP_Text heightLabel;
    [SerializeField] private Slider waterSlider;
    [SerializeField] private TMP_Text waterLabel;

    [Header("Seed")]
    [SerializeField] private Toggle randomSeedToggle;
    [SerializeField] private TMP_InputField seedInput;

    [Header("Buttons")]
    [SerializeField] private Button regenerateButton;

    void OnEnable()
    {
        world.GenerationStarted += HandleGenerationStarted;
        world.GenerationCompleted += HandleGenerationCompleted;
    }

    void OnDisable()
    {
        world.GenerationStarted -= HandleGenerationStarted;
        world.GenerationCompleted -= HandleGenerationCompleted;
    }

    void Start()
    {
        WorldGenSettings s = world.RuntimeSettings;

        SetupSlider(scaleSlider, scaleLabel, "Scale", 0.01f, 0.5f, false, s.scale,
                    v => s.scale = v);
        SetupSlider(heightSlider, heightLabel, "Height", 1, 20, true, s.heightMultiplier,
                    v => s.heightMultiplier = Mathf.RoundToInt(v));
        SetupSlider(waterSlider, waterLabel, "Water", 0, 15, true, s.waterLevel,
                    v => s.waterLevel = Mathf.RoundToInt(v));

        randomSeedToggle.SetIsOnWithoutNotify(s.randomSeed);
        seedInput.text = s.seed.ToString();
        seedInput.interactable = !s.randomSeed;

        randomSeedToggle.onValueChanged.AddListener(isOn =>
        {
            s.randomSeed = isOn;
            seedInput.interactable = !isOn;
        });

        seedInput.onEndEdit.AddListener(text =>
        {
            if (int.TryParse(text, out int value))
                s.seed = value;
            else
                seedInput.text = s.seed.ToString();
        });

        regenerateButton.onClick.AddListener(world.Regenerate);
    }

    void SetupSlider(Slider slider, TMP_Text label, string title,
                     float min, float max, bool wholeNumbers, float startValue,
                     System.Action<float> applyValue)
    {
        slider.minValue = min;
        slider.maxValue = max;
        slider.wholeNumbers = wholeNumbers;
        slider.SetValueWithoutNotify(startValue);
        UpdateLabel(label, title, startValue, wholeNumbers);

        slider.onValueChanged.AddListener(value =>
        {
            applyValue(value);
            UpdateLabel(label, title, value, wholeNumbers);
        });
    }

    void UpdateLabel(TMP_Text label, string title, float value, bool wholeNumber)
    {
        label.text = wholeNumber ? $"{title}: {value:0}" : $"{title}: {value:0.00}";
    }

    void HandleGenerationStarted()
    {
        regenerateButton.interactable = false;
    }

    void HandleGenerationCompleted()
    {
        regenerateButton.interactable = true;

        seedInput.text = world.Seed.ToString();
    }
}
