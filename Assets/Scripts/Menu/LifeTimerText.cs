using UnityEngine;
using TMPro;
using System;
public class LifeTimerText : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText; // The text that shows the countdown
    private void Update()
    {
        if (LivesManager.Instance == null) return;
        // When the lives are full there's nothing to count down, so clear the text
        if (LivesManager.Instance.IsFull)
        {
            timerText.text = "";
            return;
        }
        TimeSpan left = LivesManager.Instance.TimeUntilNextLife;
        // Show hh:mm:ss when it's an hour or more, otherwise mm:ss
        string time = left.TotalHours >= 1
            ? $"{(int)left.TotalHours}:{left.Minutes:00}:{left.Seconds:00}"
            : $"{left.Minutes:00}:{left.Seconds:00}";
        timerText.text = $"Next Life in {time}";
    }
}
