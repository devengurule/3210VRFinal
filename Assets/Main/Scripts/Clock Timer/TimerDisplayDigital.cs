using TMPro;
using UnityEngine;

public class TimerDisplayDigital : MonoBehaviour
{
    private TMP_Text tmPro;

    private void Awake()
    {
        tmPro = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        TimerScript.AnnounceTimeDigital += UpdateText;
    }

    private void OnDisable()
    {
        TimerScript.AnnounceTimeDigital -= UpdateText;
    }

    private void UpdateText(string text)
    {
        tmPro.text = text;
    }
}
