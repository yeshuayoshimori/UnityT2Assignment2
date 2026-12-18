using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private WorldGenerator world;
    [SerializeField] private GameObject panel;
    [Tooltip("An Image with Image Type = Filled, Fill Method = Horizontal.")]
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text percentText;

    void OnEnable()
    {
        if (world == null)
        {
            Debug.LogError("LoadingScreen needs a WorldGenerator reference.", this);
            enabled = false;
            return;
        }

        world.GenerationStarted += Show;
        world.GenerationProgress += SetProgress;
        world.GenerationCompleted += Hide;
    }

    void OnDisable()
    {
        if (world == null) return;

        world.GenerationStarted -= Show;
        world.GenerationProgress -= SetProgress;
        world.GenerationCompleted -= Hide;
    }

    void Show() => panel.SetActive(true);
    void Hide() => panel.SetActive(false);

    void SetProgress(float progress)
    {
        fillImage.fillAmount = progress;
        percentText.text = $"Building world... {progress:P0}";
    }
}
