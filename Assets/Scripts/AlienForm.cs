using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AlienForm : MonoBehaviour
{
    public SuspicionManager suspicionManager;
    public float alienDuration = 5f;
    public float suspicionRate = 5f; // quanto sospetto al secondo
    private bool isAlien = false;
    private float timer = 0f;
    private SpriteRenderer sprite;

    public Color humanColor = Color.green;
    public Color alienColor = Color.cyan;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        sprite.color = humanColor;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && !isAlien)
        {
            ActivateAlienForm();
        }

        if (isAlien)
        {
            timer -= Time.deltaTime;
            suspicionManager.AddSuspicion(suspicionRate * Time.deltaTime);

            if (timer <= 0)
                DeactivateAlienForm();
        }
    }

    void ActivateAlienForm()
    {
        isAlien = true;
        timer = alienDuration;
        sprite.color = alienColor;
        Debug.Log("🧬 Modalità aliena attivata!");
    }

    void DeactivateAlienForm()
    {
        isAlien = false;
        sprite.color = humanColor;
        Debug.Log("🧍 Tornato in forma umana.");
    }
}
