using UnityEngine;
using UnityEngine.UI;

public class ArrowNote : MonoBehaviour
{
    public TrickManager.TrickInput direction;
    public float speed = 300f;

    [Header("Hit Settings")]
    public float hitLineX = 0f;   // X position of hit line
    public float hitWindow = 50f; // Allowed timing window

    public bool canBeHit = false;

    private RectTransform rect;
    private bool alreadyResolved = false;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    public void SetDirection(TrickManager.TrickInput dir)
    {
        direction = dir;

        switch (dir)
        {
            case TrickManager.TrickInput.Up:
                rect.localRotation = Quaternion.Euler(0, 0, 0);
                break;
            case TrickManager.TrickInput.Right:
                rect.localRotation = Quaternion.Euler(0, 0, -90);
                break;
            case TrickManager.TrickInput.Down:
                rect.localRotation = Quaternion.Euler(0, 0, 180);
                break;
            case TrickManager.TrickInput.Left:
                rect.localRotation = Quaternion.Euler(0, 0, 90);
                break;
        }
    }

    void Update()
    {
        // Move left every frame


        rect.anchoredPosition += Vector2.left * speed * Time.deltaTime;

        float x = rect.localPosition.x;


        // Enter hit window
        if (!canBeHit && Mathf.Abs(x - hitLineX) <= hitWindow)
        {
            canBeHit = true;
        }

        // Miss AFTER fully passing hit line
        if (x < hitLineX - hitWindow)
        {
            Miss();
        }
    }

    public void Miss()
    {
        if (alreadyResolved) return;
        alreadyResolved = true;

        Debug.Log("MISS!");
        BallHealth bh = Object.FindFirstObjectByType<BallHealth>();
        if (bh != null) bh.Lose();

        Destroy(gameObject);
    }
}
