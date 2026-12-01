
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class MenuButtonHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    ISelectHandler, IDeselectHandler
{
    [Header("References")]
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private Image topLine;
    [SerializeField] private Image bottomLine;

    [Header("Animation")]
    [SerializeField] private float fadeSpeed = 10f;

    private readonly Color normalText =
        new Color32(240, 239, 235, 255);

    private readonly Color hoverText =
        new Color32(182, 165, 139, 255);

    private readonly Color gold =
        new Color32(182, 165, 139, 255);

    private bool isHighlighted;
    private float currentFade;

    private void Start()
    {
        currentFade = 0.15f;
        buttonText.color = normalText;

        SetLineAlpha(currentFade);
    }

    private void Update()
    {
        float target = isHighlighted ? 1f : 0.15f;

        currentFade = Mathf.MoveTowards(
            currentFade,
            target,
            fadeSpeed * Time.unscaledDeltaTime
        );

        SetLineAlpha(currentFade);

        //buttonText.color = Color.Lerp(
        //    normalText,
        //    hoverText,
        //    (currentFade - 0.15f) / 0.85f
        //);
    }

    private void SetLineAlpha(float alpha)
    {
        Color lineColor = gold;
        lineColor.a = alpha;

        topLine.color = lineColor;
        bottomLine.color = lineColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHighlighted = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHighlighted = false;
    }

    public void OnSelect(BaseEventData eventData)
    {
        isHighlighted = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        isHighlighted = false;
    }

    private void OnDisable()
    {
        isHighlighted = false;
    }
}
