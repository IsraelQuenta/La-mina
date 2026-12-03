using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudNivel : MonoBehaviour
{
    public static HudNivel Instancia { get; private set; }

    public TMP_Text textoVida;
    public TMP_Text textoOfrendas;
    public TMP_Text textoAviso;
    public TMP_Text textoMensaje;
    public TMP_Text textoBateria;
    public TMP_Text textoSubtitulo;
    public Image imagenDanio;

    Coroutine rutina;
    Coroutine rutinaSubtitulo;
    Coroutine rutinaDanio;

    void Awake()
    {
        Instancia = this;

        SetText(textoAviso, "");
        SetText(textoMensaje, "");
        SetText(textoBateria, FormatearBateria());
        SetText(textoSubtitulo, "");
        SetAlphaDanio(0f);
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    void Update()
    {
        SetText(textoVida, "Vida: " + EstadoJuego.vida + "/" + EstadoJuego.VidaMaxima);
        SetText(textoOfrendas, "Ofrendas: " + EstadoJuego.TotalOfrendas);
        SetText(textoBateria, FormatearBateria());
    }

    static string FormatearBateria()
    {
        return "Bateria: " + Mathf.RoundToInt(EstadoJuego.bateria) + "%";
    }

    static void SetText(TMP_Text campo, string valor)
    {
        if (campo != null)
            campo.text = valor;
    }

    public static void Aviso(string texto)
    {
        if (Instancia != null)
            SetText(Instancia.textoAviso, texto);
    }

    public static void Mensaje(string texto, float segundos = 3f)
    {
        if (Instancia == null || Instancia.textoMensaje == null) return;

        if (Instancia.rutina != null)
            Instancia.StopCoroutine(Instancia.rutina);

        Instancia.rutina = Instancia.StartCoroutine(Instancia.Mostrar(texto, segundos));
    }

    public static void Bateria(float valor)
    {
        if (Instancia != null)
            SetText(Instancia.textoBateria, "Bateria: " + Mathf.RoundToInt(valor) + "%");
    }

    public static void Subtitulo(string texto, float segundos = 3f)
    {
        if (Instancia == null || Instancia.textoSubtitulo == null) return;

        if (Instancia.rutinaSubtitulo != null)
            Instancia.StopCoroutine(Instancia.rutinaSubtitulo);

        Instancia.rutinaSubtitulo = Instancia.StartCoroutine(Instancia.MostrarSubtitulo(texto, segundos));
    }

    public static void Danio(string texto, float segundos = 1.4f)
    {
        if (Instancia == null) return;

        Mensaje(texto, segundos);

        if (Instancia.imagenDanio == null) return;
        if (Instancia.rutinaDanio != null)
            Instancia.StopCoroutine(Instancia.rutinaDanio);

        Instancia.rutinaDanio = Instancia.StartCoroutine(Instancia.FlashDanio());
    }

    void SetAlphaDanio(float alfa)
    {
        if (imagenDanio == null) return;

        Color color = imagenDanio.color;
        color.a = alfa;
        imagenDanio.color = color;
    }

    IEnumerator FlashDanio()
    {
        float t = 0f;
        while (t < 0.12f)
        {
            t += Time.unscaledDeltaTime;
            SetAlphaDanio(Mathf.Lerp(0f, 0.38f, t / 0.12f));
            yield return null;
        }

        t = 0f;
        while (t < 0.45f)
        {
            t += Time.unscaledDeltaTime;
            SetAlphaDanio(Mathf.Lerp(0.38f, 0f, t / 0.45f));
            yield return null;
        }

        SetAlphaDanio(0f);
        rutinaDanio = null;
    }

    IEnumerator Mostrar(string texto, float segundos)
    {
        if (textoMensaje == null) yield break;

        textoMensaje.text = texto;
        yield return new WaitForSeconds(segundos);
        textoMensaje.text = "";
        rutina = null;
    }

    IEnumerator MostrarSubtitulo(string texto, float segundos)
    {
        if (textoSubtitulo == null) yield break;

        textoSubtitulo.text = texto;
        yield return new WaitForSeconds(segundos);
        textoSubtitulo.text = "";
        rutinaSubtitulo = null;
    }
}
