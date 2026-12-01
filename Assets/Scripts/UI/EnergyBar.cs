using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class EnergyBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Slider smoothBar;
    [SerializeField] private float smoothDelay = 1f;

    float smoothCatchUpTime = 0f;

    private void OnValidate()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
    }

    private void Update()
    {
        if (Time.time >= smoothCatchUpTime)
        {
            smoothBar.value = Mathf.Lerp(smoothBar.value, slider.value, Time.deltaTime * 10f);
        }
    }

    public void SetMaxPoints(float points)
    {
        slider.maxValue = points;
        smoothBar.maxValue = points;
    }

    public void SetPoints(float points)
    {
        slider.value = points;
        smoothBar.value = points;
    }

    public void DamagePoints(float points)
    {
        slider.value -= points;

        smoothCatchUpTime = Time.time + smoothDelay;
    }

    public void RestorePoints(float points)
    {
        slider.value += points;
        smoothBar.value = slider.value;
    }
}
