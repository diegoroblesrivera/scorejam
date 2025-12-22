using UnityEngine;
using UnityEngine.SceneManagement;

public class TituloMenu : MonoBehaviour
{
    public string escenaJuego = "Juego";     // Nombre de la escena principal
    public GameObject panelCreditos;         // Panel que muestra créditos

    public void IniciarJuego()
    {
        SceneManager.LoadScene(escenaJuego);
    }

    public void MostrarCreditos()
    {
        if (panelCreditos != null)
            panelCreditos.SetActive(true);
    }

    public void OcultarCreditos()
    {
        if (panelCreditos != null)
            panelCreditos.SetActive(false);
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Salir del juego (solo visible en Editor)");
    }
}
