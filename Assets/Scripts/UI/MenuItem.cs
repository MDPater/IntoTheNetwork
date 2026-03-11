using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public System.Action onClickAction;

    private TMP_Text text;
    private string baseText;

    private void Awake()
    {
        text = GetComponentInChildren<TMP_Text>();
        baseText = text.text;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        text.text = "> " + baseText;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        text.text = baseText;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        onClickAction?.Invoke();
    }
}