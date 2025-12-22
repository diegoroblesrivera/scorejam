using UnityEngine;
using UnityEngine.InputSystem; // Usamos el nuevo Input System
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [Header("Movimiento")]
    public float respawnX = 10f;       // posición inicial en X (editable en Inspector)
    public float speed = 2f;           // velocidad hacia la izquierda

    [Header("Desaparición")]
    public float blinkDuration = 2f;   // tiempo total de parpadeo
    public float blinkInterval = 0.2f; // intervalo de parpadeo

    private Animator animator;
    private InputSystem_Actions controls;
    private SpriteRenderer spriteRenderer;
    private bool isBurlado = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        controls = new InputSystem_Actions();
    }

    void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.Burlado.performed += OnBurlado;
        
        // Respawn en la posición configurada
        Vector3 startPos = transform.position;
        startPos.x = respawnX;
        transform.position = startPos;

        TrickManager trickManager = FindObjectOfType<TrickManager>();
        if (trickManager != null)
        {
            trickManager.StartNextEncounter();
        }
    }

    void OnDisable()
    {
        controls.Player.Burlado.performed -= OnBurlado;
        controls.Player.Disable();
    }

    void Update()
    {
        // Movimiento continuo hacia la izquierda mientras no esté burlado
        if (!isBurlado)
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
    }

    private void OnBurlado(InputAction.CallbackContext context)
    {
        if (!isBurlado)
        {
            isBurlado = true;
            animator.SetTrigger("burlado");
            StartCoroutine(BlinkAndDisappear());
        }
    }

    public void TriggerBurladoEffect()
    {
        if (!isBurlado)
        {
            isBurlado = true;
            animator.SetTrigger("burlado");
            StartCoroutine(BlinkAndDisappear());
        }
    }

    private IEnumerator BlinkAndDisappear()
    {
        float elapsed = 0f;

        while (elapsed < blinkDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        Destroy(gameObject); // El enemigo desaparece definitivamente
    }
}