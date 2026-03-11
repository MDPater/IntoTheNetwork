using UnityEngine;
using UnityEngine.UI;

public class ScrollController : MonoBehaviour
{
    public ScrollRect scrollRect;
    public float scrollSpeed = 0.2f;

    private PlayerInputActions input;

    private void Awake()
    {
        input = new PlayerInputActions();
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.ScrollUp.performed += _ => ScrollUp();
        input.Player.ScrollDown.performed += _ => ScrollDown();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void ScrollUp()
    {
        scrollRect.verticalNormalizedPosition += scrollSpeed;
    }

    private void ScrollDown()
    {
        scrollRect.verticalNormalizedPosition -= scrollSpeed;
    }
}