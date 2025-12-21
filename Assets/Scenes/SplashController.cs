using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashController : MonoBehaviour
{
    public Image splashImage;            // Arrástralo desde el inspector
    public float fadeInDuration = 1.5f;
    public float displayDuration = 2f;
    public float fadeOutDuration = 1.5f;
    public string nextScene = "MainMenu"; // Cambia por el nombre de tu escena

    public AudioSource audioSource;      // Asigna tu AudioSource aquí

    private void Start()
    {
        StartCoroutine(PlaySplash());
    }

    IEnumerator PlaySplash()
    {
        Color color = splashImage.color;

        // Fade In
        float t = 0f;
        // Reproducir sonido de fondo
        audioSource.Play();
        while (t < fadeInDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(t / fadeInDuration);
            splashImage.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }



        // Esperar mientras está visible
        yield return new WaitForSeconds(displayDuration);

        // Fade Out
        t = 0f;
        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(1 - (t / fadeOutDuration));
            splashImage.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        // Cargar siguiente escena
        SceneManager.LoadScene(nextScene);
    }
}
