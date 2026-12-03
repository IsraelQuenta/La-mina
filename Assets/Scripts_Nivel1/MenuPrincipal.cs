using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Escenas")]
    public string escenaJuego = "Nivel1_Bocamina";
    public string escenaCreditos = "Creditos";

    [Header("Botones")]
    public Button botonIniciar;
    public Button botonCreditos;

    void Awake()
    {
        if (botonIniciar != null)
            botonIniciar.onClick.AddListener(IniciarJuego);

        if (botonCreditos != null)
            botonCreditos.onClick.AddListener(AbrirCreditos);
    }

    public void IniciarJuego()
    {
        EstadoJuego.Reiniciar();
        Time.timeScale = 1f;
        Cargar(escenaJuego);
    }

    public void AbrirCreditos()
    {
        Time.timeScale = 1f;
        Cargar(escenaCreditos);
    }

    static void Cargar(string escena)
    {
        if (Transicion.Ir(escena, 0.6f)) return;

        if (Transicion.PuedeCargar(escena))
            SceneManager.LoadScene(escena);
        else
            Debug.LogError("[MenuPrincipal] Escena no registrada en Build Settings: " + escena);
    }
}
