using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CreditosUI : MonoBehaviour
{
    [Header("Equipo (editable en Inspector)")]
    public string integrante1 = "Integrante 1 - Nombre y apellido";
    public string integrante2 = "Integrante 2 - Nombre y apellido";

    [Header("Curso (editable en Inspector)")]
    public string curso = "Proyecto de Multimedia";
    public string institucion = "Universidad";
    public string agradecimiento = "Gracias por jugar El Ultimo Turno.";

    [Header("Referencias UI")]
    public TMP_Text textoEquipo;
    public TMP_Text textoCurso;
    public TMP_Text textoAgradecimiento;

    [Header("Navegacion")]
    public Button botonVolver;
    public string escenaMenu = "MenuPrincipal";

    void Awake()
    {
        ActualizarTextos();

        if (botonVolver != null)
            botonVolver.onClick.AddListener(VolverAlMenu);
    }

    public void ActualizarTextos()
    {
        if (textoEquipo != null)
            textoEquipo.text = integrante1 + "\n" + integrante2;

        if (textoCurso != null)
            textoCurso.text = curso + "\n" + institucion;

        if (textoAgradecimiento != null)
            textoAgradecimiento.text = agradecimiento;
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;

        if (Transicion.Ir(escenaMenu, 0.6f)) return;

        if (Transicion.PuedeCargar(escenaMenu))
            SceneManager.LoadScene(escenaMenu);
        else
            Debug.LogError("[CreditosUI] Escena no registrada en Build Settings: " + escenaMenu);
    }

    void OnValidate()
    {
        ActualizarTextos();
    }
}
