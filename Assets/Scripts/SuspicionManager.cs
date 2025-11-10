using UnityEngine;
using UnityEngine.UI;

public class SuspicionManager : MonoBehaviour
{
    [Header("References")]
    public Image suspicionBar;

    [Header("Stats")]
    public float suspicion = 0f;
    public float maxSuspicion = 100f;
    public bool detected = false;

    void Start()
    {
        UpdateBar();
    }

    void UpdateBar()
    {
        float fill = Mathf.Clamp01(suspicion / maxSuspicion);
        suspicionBar.fillAmount = fill;
    }

    public void AddSuspicion(float amount)
    {
        suspicion = Mathf.Clamp(suspicion + amount, 0, maxSuspicion);
        UpdateBar();

        if (suspicion >= maxSuspicion && !detected)
        {
            detected = true;
            Debug.Log("⚠️ Sei stato scoperto!");
            // Qui potremo aggiungere effetti, game over o reset giornata
        }
    }

    public void ReduceSuspicion(float amount)
    {
        suspicion = Mathf.Clamp(suspicion - amount, 0, maxSuspicion);
        UpdateBar();
    }
}
