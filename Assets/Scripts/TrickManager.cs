using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TrickManager : MonoBehaviour
{
    [Header("--- ELEMENTOS VISUALES ---")]
    public GameObject arrowPrefab;
    public Transform arrowParent;     // El canvas/panel donde nacen las flechas
    public RectTransform hitLine;     // La línea donde el jugador debe pulsar

    [Header("--- CONFIGURACIÓN ARCADE (BASE) ---")]
    [Tooltip("Cuántas flechas tiene el primer enemigo")]
    public int baseArrowCount = 3;
    [Tooltip("Velocidad inicial de las flechas")]
    public float baseArrowSpeed = 300f;
    [Tooltip("Tiempo entre flecha y flecha inicial")]
    public float baseSpawnInterval = 0.8f;

    [Header("--- ESCALADO DE DIFICULTAD (PROGRESIÓN) ---")]
    [Tooltip("Cuántas flechas extra se añaden por cada ronda")]
    public float arrowsPerRoundMultiplier = 0.5f; // Implica que el total de flechas se multiplica con este. En este caso 0.5 significa: 1 flecha extra cada 2 rondas
    [Tooltip("Cuánto aumenta la velocidad por ronda")]
    public float speedIncreasePerRound = 20f;
    [Tooltip("Cuánto se reduce el tiempo entre flechas por ronda")]
    public float intervalDecreasePerRound = 0.02f;
    [Tooltip("Límite mínimo de tiempo entre flechas (para que no sea imposible)")]
    public float minSpawnInterval = 0.25f;

    [Header("--- ESTADO DE JUEGO ---")]
    public int currentRound = 1;      // Número de enemigo actual
    public bool isTrickActive = false;
    
    // Lista que gestiona las flechas activas. A diferencia del otro script no ocupa findObject.
    private List<ArrowNote> activeArrows = new List<ArrowNote>();
    private int arrowsHitInRound = 0;
    private int totalArrowsInCurrentRound = 0;
    private float currentSpeed; // Velocidad actual de las flechas

    public enum TrickInput { Up, Down, Left, Right }

    [Header("--- EVENTOS ---")]
    public UnityEvent OnNewEnemyAppears; //Sprite
    public UnityEvent OnEnemyDefeated;   
    public UnityEvent OnEnemyFailed;     
    public UnityEvent OnNoteHit;         
    public UnityEvent OnNoteMiss;        

    private void Start()
    {
        
        StartNextEncounter();
        
    }


    private void Update()
    {
        if (!isTrickActive) return;

        DetectInput();
        CleanUpArrows(); // Eliminar flechas que se pasaron
    }

    // ================= GENERACIÓN PROCEDIMENTAL =================

    public void StartNextEncounter()
    {
        
        activeArrows.Clear(); 
        foreach(Transform child in arrowParent) Destroy(child.gameObject);
        
        arrowsHitInRound = 0;
        
        // Esta es la formular que se ocupa para calcular la dificultad, los multiplicadores debieran estar disponibles en el inspector
        // Ronda X = 3 + (5*mult_flechas)
        totalArrowsInCurrentRound = Mathf.FloorToInt(baseArrowCount + (currentRound * arrowsPerRoundMultiplier));
        
        // Velocidad aumenta linealmente
        currentSpeed = baseArrowSpeed + (currentRound * speedIncreasePerRound);
        
        // Intervalo disminuye pero nunca baja del mínimo
        float currentInterval = Mathf.Max(minSpawnInterval, baseSpawnInterval - (currentRound * intervalDecreasePerRound));

        Debug.Log($"--- RONDA {currentRound} --- Flechas: {totalArrowsInCurrentRound} | Vel: {currentSpeed}");

        
        isTrickActive = true;
        OnNewEnemyAppears.Invoke(); 
        
        StartCoroutine(SpawnSequence(currentInterval));
    }

    IEnumerator SpawnSequence(float interval)
    {
        
        yield return new WaitForSeconds(1.0f);

        for (int i = 0; i < totalArrowsInCurrentRound; i++)
        {
            if (!isTrickActive) break; 

            SpawnSingleArrow();
            yield return new WaitForSeconds(interval);
        }
        
    }

    void SpawnSingleArrow() //Esto tiene que ver con que no supe encontrar la posicio de diferentes sprites, comentar si daña el codigo
    {
        GameObject arrowObj = Instantiate(arrowPrefab, arrowParent);
        RectTransform rt = arrowObj.GetComponent<RectTransform>();

        
        float spawnX = hitLine.localPosition.x + 800f; 
        rt.localPosition = new Vector2(spawnX, hitLine.localPosition.y);

        ArrowNote note = arrowObj.GetComponent<ArrowNote>();
        
        
        TrickInput dir = (TrickInput)Random.Range(0, 4);
        note.SetDirection(dir); 
        note.speed = currentSpeed; 
        note.hitLineX = hitLine.localPosition.x; 
        
        activeArrows.Add(note);
    }

    // ================= VERIFICACIÓN =================

    private void DetectInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow)) TryHit(TrickInput.Left);
        else if (Input.GetKeyDown(KeyCode.RightArrow)) TryHit(TrickInput.Right);
        else if (Input.GetKeyDown(KeyCode.UpArrow)) TryHit(TrickInput.Up);
        else if (Input.GetKeyDown(KeyCode.DownArrow)) TryHit(TrickInput.Down);
    }

    void TryHit(TrickInput input)
    {
        ArrowNote targetNote = null;
        float minDistance = float.MaxValue;
        float hitZoneSize = 60f; //Zona donde se verifica que el input es correcto

        
        foreach (ArrowNote note in activeArrows)
        {
            float distance = Mathf.Abs(note.transform.localPosition.x - hitLine.localPosition.x);
            
            if (distance <= hitZoneSize && note.direction == input)
            {
                if (distance < minDistance)
                {
                    minDistance = distance;
                    targetNote = note;
                }
            }
        }

        if (targetNote != null)
        {
            
            activeArrows.Remove(targetNote);
            Destroy(targetNote.gameObject);
            arrowsHitInRound++;
            OnNoteHit.Invoke();
            CheckRoundProgress(); 
        }
        else
        {
            
            Debug.Log("Input fallido / A destiempo");
            OnNoteMiss.Invoke();
            
        }
    }

    // ================= FINALIZAR RONDA =================

    void CleanUpArrows()
    {
        for (int i = activeArrows.Count - 1; i >= 0; i--)
        {
            ArrowNote note = activeArrows[i];
            
            if (note.transform.localPosition.x < hitLine.localPosition.x - 100f)
            {
                activeArrows.RemoveAt(i);
                Destroy(note.gameObject);
                
                // Aqui dependera de si ocupamos la idea de vidas en plural o si un fallo te lleva a perder
                // En cualquier caso se puede llamar a RoundFailed() directamente.
                // Comentar en caso de error
                OnNoteMiss.Invoke();
                CheckRoundProgress(); 
            }
        }
    }

    //Esto de aqui es pura IA, lo dejare comentado porque indica que hay un estado de "victoria" cuando el desarrollo deberia ser infinito
    void CheckRoundProgress() 
    {
        
        
        if (activeArrows.Count == 0 && arrowsHitInRound >= totalArrowsInCurrentRound)
        {
            RoundWon();
        }
        else if (activeArrows.Count == 0) 
        {
            // Se acabaron las flechas pero no acertó todas
            // Aquí decides: ¿Perdonas si falló una? 
            // Si es estricto:
            if (arrowsHitInRound < totalArrowsInCurrentRound) 
            {
                RoundFailed();
            }
        }
        
    }

    void RoundWon()
    {
        Debug.Log("¡ENEMIGO SUPERADO!");
        isTrickActive = false;
        OnEnemyDefeated.Invoke();
        
        currentRound++; // Aumentamos la dificultad para el siguiente
        
        // Esperamos 2 segundos y lanzamos el siguiente enemigo
        Invoke("StartNextEncounter", 2.0f);
    }

    void RoundFailed()
    {
        Debug.Log("¡TE HAN ROBADO EL BALÓN!");
        isTrickActive = false;
        OnEnemyFailed.Invoke();
        // Aquí NO llamamos a StartNextEncounter, el juego se detiene (Game Over)
    }
    
}