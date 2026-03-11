using TMPro;
using UnityEngine;

public class TerminalFlicker : MonoBehaviour
{
    TMP_Text text;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    void Update()
    {
        float flicker = Random.Range(0.85f, 1f);
        text.alpha = flicker;
    }
}