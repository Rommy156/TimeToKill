using UnityEngine;
using UnityEngine.UI;

public class TimerVisualFeedback : MonoBehaviour
{
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private Image screenVignette;
    //timer settings
    [SerializeField] private float warningTime = 30f;
    [SerializeField] private float criticalTime = 10f;
    //gradient
    [SerializeField] private int textureSize = 256;
    [SerializeField] private float gradientStrength = 0.9f;
    [SerializeField] private float transitionSpeed = 2f;
    [SerializeField] private float warningExpansion = 0.25f;
    [SerializeField] private float criticalExpansion = 0.40f;
    //pulse settings
    [SerializeField] private float pulseSpeed = 1.5f;
    [SerializeField] private float pulseStrength = 0.12f;
    //color settings
    [SerializeField]
    private Color warningColor =
        new Color(0.75f, 0.12f, 0.08f, 0.55f);

    [SerializeField]
    private Color criticalColor =
        new Color(0.85f, 0.02f, 0.02f, 0.85f);

    private Texture2D gradientTexture;
    private Sprite gradientSprite;

    private Color currentColor = Color.clear;
    private float currentGradientExpansions;

    private void Start()
    {
        currentGradientExpansions = warningExpansion;
        CreateGradient();
    }

    private void Update()
    {
        if (gameTimer == null || screenVignette == null)
            return;

        float currentTime = gameTimer.GetCurrentTime();

        Color targetColor = Color.clear;
        float targetExpansion = warningExpansion;

        if (currentTime <= warningTime)
        {
            float intensity = Mathf.InverseLerp(
                warningTime + 5f,
                warningTime,
                currentTime
            );

            targetColor = warningColor;
            targetColor.a *= intensity;
        }

        if (currentTime <= criticalTime + 5f)
        {
            float intensity = Mathf.InverseLerp(
                criticalTime + 5f,
                criticalTime,
                currentTime
            );

            targetExpansion = Mathf.Lerp(
                warningExpansion,
                criticalExpansion,
                intensity
            );

            targetColor = Color.Lerp(
                targetColor,
                criticalColor,
                intensity
            );
        }

        currentColor = Color.Lerp(
            currentColor,
            targetColor,
            Time.unscaledDeltaTime * transitionSpeed
        );

        currentGradientExpansions = Mathf.Lerp(
            currentGradientExpansions,
            targetExpansion,
            Time.unscaledDeltaTime * transitionSpeed
        );

        Color displayColor = currentColor;

        if (currentTime <= criticalTime)
        {
            float pulse = 1f - pulseStrength *
                ((Mathf.Sin(Time.unscaledTime * pulseSpeed * Mathf.PI * 2f) + 1f) / 2f);

            displayColor.a *= pulse;
        }

        if (currentTime <= criticalTime)
        {
            float criticalIntensity = Mathf.InverseLerp(
                criticalTime,
                0f,
                currentTime
            );

            displayColor.a *= 1f + criticalIntensity * 0.15f;
        }

        screenVignette.color = displayColor;

        UpdateGradient();
    }

    private void CreateGradient()
    {
        gradientTexture = new Texture2D(
            textureSize,
            textureSize,
            TextureFormat.RGBA32,
            false
        );

        gradientTexture.wrapMode = TextureWrapMode.Clamp;
        gradientTexture.filterMode = FilterMode.Bilinear;

        gradientSprite = Sprite.Create(
            gradientTexture,
            new Rect(0, 0, textureSize, textureSize),
            new Vector2(0.5f, 0.5f)
        );

        screenVignette.sprite = gradientSprite;
        screenVignette.color = Color.clear;

        UpdateGradient();
    }

    private void UpdateGradient()
    {
        if (gradientTexture == null)
            return;

        float aspectRatio = screenVignette.rectTransform.rect.width /
                            screenVignette.rectTransform.rect.height;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float nx = (x / (float)(textureSize - 1)) * 2f - 1f;
                float ny = (y / (float)(textureSize - 1)) * 2f - 1f;

                float horizontalEdgeDistance =
                    (1f - Mathf.Abs(nx)) * aspectRatio;

                float verticalEdgeDistance =
                    1f - Mathf.Abs(ny);

                float edgeDistance = Mathf.Min(
                    horizontalEdgeDistance,
                    verticalEdgeDistance
                );

                float alpha = 1f - Mathf.SmoothStep(
                    0f,
                    currentGradientExpansions,
                    edgeDistance
                );

                alpha *= gradientStrength;

                gradientTexture.SetPixel(
                    x,
                    y,
                    new Color(1f, 1f, 1f, alpha)
                );
            }
        }

        gradientTexture.Apply();
    }

    private void OnDestroy()
    {
        if (gradientSprite != null)
            Destroy(gradientSprite);

        if (gradientTexture != null)
            Destroy(gradientTexture);
    }
}
