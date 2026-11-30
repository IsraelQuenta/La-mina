using System.Collections;
using TMPro;
using UnityEngine;

public class HudNivel : MonoBehaviour
{
    public static HudNivel Instancia { get; private set; }

    public TMP_Text textoVida;
    public TMP_Text textoOfrendas;
    public TMP_Text textoAviso;
    public TMP_Text textoMensaje;

    Coroutine rutina;

    void Awake()
    {
        Instancia = this;
        if (textoAviso != null) textoAviso.text = "";
        if (textoMensaje != null) textoMensaje.text = "";
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    void Update()
    {
        if (textoVida != null)
            textoVida.text = "Vida: " + EstadoJuego.vida + "/" + EstadoJuego.VidaMaxima;
        if (textoOfrendas != null)
            textoOfrendas.text = "Ofrendas: " + EstadoJuego.TotalOfrendas;
    }

    public static void Aviso(string texto)
    {
        if (Instancia != null && Instancia.textoAviso != null)
            Instancia.textoAviso.text = texto;
    }

    public static void Mensaje(string texto, float segundos = 3f)
    {
        if (Instancia == null) return;
        if (Instancia.rutina != null) Instancia.StopCoroutine(Instancia.rutina);
        Instancia.rutina = Instancia.StartCoroutine(Instancia.Mostrar(texto, segundos));
    }

    IEnumerator Mostrar(string texto, float segundos)
    {
        textoMensaje.text = texto;
        yield return new WaitForSeconds(segundos);
        textoMensaje.text = "";
    }
}
