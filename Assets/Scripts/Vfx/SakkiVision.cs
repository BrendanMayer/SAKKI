using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SakkiVision : MonoBehaviour
{
    public static SakkiVision instance;

    [SerializeField] private Volume globalVolume;
    [SerializeField] private float fadeSpeed = 5f;

    private ColorAdjustments colorAdjustments;
    private float targetStrength;

    private void Awake()
    {
        if (instance == null) {
            instance = this;
        }
        
        if (!globalVolume ||
            !globalVolume.profile.TryGet(out colorAdjustments))
        {
            enabled = false;
            return;
        }

        colorAdjustments.saturation.overrideState = true;
    }

    private void Update()
    {
        colorAdjustments.saturation.value = Mathf.MoveTowards(
            colorAdjustments.saturation.value,
            Mathf.Lerp(0f, -100f, targetStrength),
            fadeSpeed * 100f * Time.unscaledDeltaTime
        );
    }

    public void EnableVision() => targetStrength = 1f;
    public void DisableVision() => targetStrength = 0f;
}