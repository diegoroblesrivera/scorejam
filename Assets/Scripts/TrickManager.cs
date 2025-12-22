using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TrickManager : MonoBehaviour
{
    [Header("Arrow Spawning")]
    public GameObject arrowPrefab;
    public Transform arrowParent;
    public float spawnInterval = 0.8f;

    [Header("Difficulty Scaling")]
    public float speedIncrease = 10f;
    public float intervalDecrease = 0.02f;
    public float minSpawnInterval = 0.25f;

    [Header("Hit Line")]
    public RectTransform hitLine;
    public float hitWindow = 50f;

    public enum TrickInput { Up, Down, Left, Right }

    [Header("Game State")]
    public bool isTrickActive = false;

    [Header("Events")]
    public UnityEvent OnTrickSuccess;
    public UnityEvent OnTrickFail;

    private void Start()
    {
        StartTrickEncounter();
    }

    private void Update()
    {
        if (!isTrickActive) return;
        DetectInput();
    }

    public void StartTrickEncounter()
    {
        isTrickActive = true;
        StartCoroutine(SpawnLoop());
    }

    // ================= INPUT =================

    private void DetectInput()
    {
        ArrowNote[] notes = FindObjectsOfType<ArrowNote>();

        if (Input.GetKeyDown(KeyCode.LeftArrow)) TryHit(notes, TrickInput.Left);
        if (Input.GetKeyDown(KeyCode.RightArrow)) TryHit(notes, TrickInput.Right);
        if (Input.GetKeyDown(KeyCode.UpArrow)) TryHit(notes, TrickInput.Up);
        if (Input.GetKeyDown(KeyCode.DownArrow)) TryHit(notes, TrickInput.Down);
    }

    void TryHit(ArrowNote[] notes, TrickInput input)
    {
        foreach (ArrowNote note in notes)
        {
            if (note.canBeHit && note.direction == input)
            {
                Debug.Log("HIT!");

                Destroy(note.gameObject);

                BallHealth bh = FindFirstObjectByType<BallHealth>();
                if (bh != null) bh.Gain();

                return;
            }
        }

        Debug.Log("FAIL - no valid note");
        BallHealth bhFail = FindFirstObjectByType<BallHealth>();
        if (bhFail != null) bhFail.Lose();
    }

    // ================= SPAWNING =================

    IEnumerator SpawnLoop()
    {
        while (isTrickActive)
        {
            SpawnSingleArrow();

            spawnInterval = Mathf.Max(
                minSpawnInterval,
                spawnInterval - intervalDecrease
            );

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnSingleArrow()
    {
        GameObject arrow = Instantiate(arrowPrefab, arrowParent);
        RectTransform rt = arrow.GetComponent<RectTransform>();

        // Spawn relative to hitline (same space)
        float spawnX = hitLine.localPosition.x + 600f;
        rt.localPosition = new Vector2(spawnX, hitLine.localPosition.y);

        ArrowNote note = arrow.GetComponent<ArrowNote>();

        TrickInput dir = (TrickInput)Random.Range(0, 4);
        note.SetDirection(dir);

        note.hitLineX = hitLine.localPosition.x;
        note.hitWindow = hitWindow;
        note.speed = 300f;
    }

}
