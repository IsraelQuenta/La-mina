using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Cambio de pantalla con fundido a negro. Uso: Transicion.Ir("Nivel2");
// Se crea sola, no hace falta ponerla en la escena.
public class Transicion : MonoBehaviour
{
    static Transicion instancia;
    CanvasGroup grupo;
    bool ocupado;

    static void Asegurar()
    {
        if (instancia != null) return;

        var go = new GameObject("Transicion");
        DontDestroyOnLoad(go);

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        var negro = new GameObject("Negro");
        negro.transform.SetParent(go.transform, false);
        var img = negro.AddComponent<Image>();
        img.color = Color.black;
        var rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        instancia = go.AddComponent<Transicion>();
        instancia.grupo = go.AddComponent<CanvasGroup>();
        instancia.grupo.alpha = 0f;
        instancia.grupo.blocksRaycasts = false;
    }

    public static void Ir(string escena, float duracion = 0.8f)
    {
        Asegurar();
        if (!instancia.ocupado)
            instancia.StartCoroutine(instancia.Rutina(escena, duracion));
    }

    IEnumerator Rutina(string escena, float duracion)
    {
        ocupado = true;
        grupo.blocksRaycasts = true;
        yield return Fundido(0f, 1f, duracion);

        var op = SceneManager.LoadSceneAsync(escena);
        while (!op.isDone) yield return null;

        yield return Fundido(1f, 0f, duracion);
        grupo.blocksRaycasts = false;
        ocupado = false;
    }

    IEnumerator Fundido(float desde, float hasta, float duracion)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.Lerp(desde, hasta, t / duracion);
            yield return null;
        }
        grupo.alpha = hasta;
    }
}
