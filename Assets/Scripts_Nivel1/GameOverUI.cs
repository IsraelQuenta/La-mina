using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [Header("Textos")]
    public string titulo = "GAME OVER";
    public string subtitulo = "La mina te consumio.";
    public string textoReintentar = "REINTENTAR";
    public string textoMenu = "MENU PRINCIPAL";

    [Header("Navegacion")]
    public string escenaMenu = "MenuPrincipal";
    public float retardoMostrar = 0.25f;

    GameObject panel;
    bool visible;
    float tiempoMuerte = -1f;
    TMP_FontAsset fuente;

    void Awake()
    {
        CrearUI();
    }

    void Update()
    {
        if (visible || EstadoJuego.vida > 0) return;

        if (tiempoMuerte < 0f)
            tiempoMuerte = Time.unscaledTime;

        if (Time.unscaledTime - tiempoMuerte >= retardoMostrar)
            Mostrar();
    }

    void CrearUI()
    {
        AsegurarEventSystem();

        var canvasGo = new GameObject("Canvas_GameOver", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        canvasGo.layer = LayerMask.NameToLayer("UI");

        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;
        canvasGo.transform.localScale = Vector3.one;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        fuente = TMP_Settings.defaultFontAsset;
        if (fuente == null)
            fuente = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

        panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.layer = LayerMask.NameToLayer("UI");
        panel.transform.SetParent(canvasGo.transform, false);

        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        var fondo = panel.GetComponent<Image>();
        fondo.color = new Color(0.035f, 0.015f, 0.01f, 0.96f);
        fondo.raycastTarget = true;

        CrearTexto(panel.transform, "Titulo", titulo,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 150f), new Vector2(1200f, 150f),
            TextAlignmentOptions.Center, 78f, new Color(1f, 0.28f, 0.18f, 1f));

        CrearTexto(panel.transform, "Subtitulo", subtitulo,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 45f), new Vector2(1200f, 90f),
            TextAlignmentOptions.Center, 30f, new Color(0.9f, 0.82f, 0.7f, 1f));

        Button reintentar = CrearBoton(panel.transform, "Boton_Reintentar", textoReintentar,
            new Vector2(0f, -80f), new Vector2(420f, 78f));
        reintentar.onClick.AddListener(Reintentar);

        Button menu = CrearBoton(panel.transform, "Boton_Menu", textoMenu,
            new Vector2(0f, -180f), new Vector2(420f, 78f));
        menu.onClick.AddListener(VolverAlMenu);

        panel.SetActive(false);
    }

    void Mostrar()
    {
        visible = true;
        panel.SetActive(true);
        Time.timeScale = 0f;

        PlayerController3D jugador = Object.FindFirstObjectByType<PlayerController3D>();
        if (jugador != null)
            jugador.Bloqueado = true;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        EstadoJuego.Reiniciar();

        Scene escena = SceneManager.GetActiveScene();
        if (escena.buildIndex >= 0)
            SceneManager.LoadScene(escena.buildIndex);
        else
            SceneManager.LoadScene(escena.name);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        EstadoJuego.Reiniciar();

        if (Transicion.Ir(escenaMenu, 0.6f)) return;

        if (Transicion.PuedeCargar(escenaMenu))
            SceneManager.LoadScene(escenaMenu);
        else
            Debug.LogError("[GameOverUI] Escena no registrada en Build Settings: " + escenaMenu);
    }

    static void AsegurarEventSystem()
    {
        if (EventSystem.current != null) return;

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    TMP_Text CrearTexto(
        Transform padre, string nombre, string texto,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 posicion, Vector2 tamano,
        TextAlignmentOptions alineacion, float fontSize, Color color)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(padre, false);

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.font = fuente;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alineacion;
        tmp.raycastTarget = false;

        return tmp;
    }

    Button CrearBoton(Transform padre, string nombre, string texto, Vector2 posicion, Vector2 tamano)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(padre, false);

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        var imagen = go.GetComponent<Image>();
        imagen.color = new Color(0.22f, 0.12f, 0.06f, 0.96f);

        var boton = go.GetComponent<Button>();
        boton.targetGraphic = imagen;
        boton.transition = Selectable.Transition.ColorTint;

        var colores = boton.colors;
        colores.normalColor = new Color(0.22f, 0.12f, 0.06f, 0.96f);
        colores.highlightedColor = new Color(0.42f, 0.23f, 0.1f, 1f);
        colores.pressedColor = new Color(0.58f, 0.32f, 0.12f, 1f);
        colores.selectedColor = colores.highlightedColor;
        boton.colors = colores;

        CrearTexto(go.transform, "Texto", texto,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero,
            TextAlignmentOptions.Center, 28f, new Color(1f, 0.9f, 0.72f, 1f));

        var textoRect = go.transform.Find("Texto").GetComponent<RectTransform>();
        textoRect.offsetMin = new Vector2(16f, 8f);
        textoRect.offsetMax = new Vector2(-16f, -8f);

        return boton;
    }
}
