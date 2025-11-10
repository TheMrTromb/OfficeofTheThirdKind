using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public float dayDuration = 120f;
    private float timeLeft;
    public TextMeshProUGUI timerText;

    void Start() => timeLeft = dayDuration;

    void Update()
    {
        timeLeft -= Time.deltaTime;
        timerText.text = $"Time Left: {Mathf.CeilToInt(timeLeft)}s";

        if (timeLeft <= 0)
            EndDay();
    }

    void EndDay()
    {
        Debug.Log("Giornata finita!");
    }
}
