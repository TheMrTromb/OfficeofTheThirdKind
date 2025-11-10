using UnityEngine;
using TMPro;

public class TaskManager : MonoBehaviour
{
    public TMP_Text taskText;
    public TMP_Text dayTimerText;

    public float dayDuration = 480f; // 8 minuti = 480 secondi
    private float dayTimeLeft;

    private string[] possibleTasks = { "Send Email", "Copy Documents", "Answer Call", "Organize Files", "Clean Desk" };
    private string currentTask;
    private bool taskActive = false;

    void Start()
    {
        dayTimeLeft = dayDuration;
        NewTask();
    }

    void Update()
    {
        // 🔹 Timer giornata
        dayTimeLeft -= Time.deltaTime;
        if (dayTimeLeft <= 0)
        {
            EndDay();
        }
        if (dayTimerText != null)
        {
            int minutes = Mathf.FloorToInt(dayTimeLeft / 60);
            int seconds = Mathf.FloorToInt(dayTimeLeft % 60);
            dayTimerText.text = $"Time Left: {minutes:00}:{seconds:00}";
        }

        // 🔹 Premendo P mostra la current task
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("Current Task: " + currentTask);
            if (taskText != null)
                taskText.text = "Current Task: " + currentTask;
        }
    }

    void NewTask()
    {
        currentTask = possibleTasks[Random.Range(0, possibleTasks.Length)];
        if (taskText != null)
            taskText.text = "Current Task: " + currentTask;
        taskActive = true;
    }

    void EndDay()
    {
        Debug.Log("Day Finished!");
        taskActive = false;
        currentTask = "";
        if (taskText != null)
            taskText.text = "Day Finished!";
        // Qui possiamo poi calcolare soldi guadagnati, sospetto ecc.
    }
}
