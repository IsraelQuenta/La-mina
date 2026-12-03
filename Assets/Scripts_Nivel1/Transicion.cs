using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Transicion : MonoBehaviour
{
    static Transicion instancia;
    CanvasGroup grupo;
    bool ocupado;

    static void Asegurar()
    {
        if (instancia != null) return;

        var go = new GameObject("Transicion", typeof(RectTransform));
        DontDestroyOnLoad(go);

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        go.transform.localScale = Vector3.one;

        var negro = new GameObject("Negro", typeof(RectTransform));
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

    public static bool PuedeCargar(string escena)
    {
        if (string.IsNullOrWhiteSpace(escena)) return false;
        if (Application.CanStreamedLevelBeLoaded(escena)) return true;

        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string ruta = SceneUtility.GetScenePathByBuildIndex(i);
            if (string.IsNullOrEmpty(ruta)) continue;
            if (ruta == escena || Path.GetFileNameWithoutExtension(ruta) == escena)
                return true;
        }

        return false;
    }

    public static bool Ir(string escena, float duracion = 0.8f, Action<bool> alTerminar = null)
    {
        if (!PuedeCargar(escena))
        {
            Debug.LogWarning("[Transicion] La escena no existe o no esta en Build Settings: " + escena);
            alTerminar?.Invoke(false);
            return false;
        }

        Asegurar();

        if (instancia == null || instancia.ocupado)
        {
            alTerminar?.Invoke(false);
            return false;
        }

        instancia.StartCoroutine(instancia.Rutina(escena, Mathf.Max(0.01f, duracion), alTerminar));
        return true;
    }

    IEnumerator Rutina(string escena, float duracion, Action<bool> alTerminar)
    {
        ocupado = true;
        grupo.blocksRaycasts = true;
        yield return Fundido(0f, 1f, duracion);

        AsyncOperation op = null;
        try
        {
            op = SceneManager.LoadSceneAsync(escena);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }

        if (op == null)
        {
            Debug.LogError("[Transicion] No se pudo iniciar la carga de: " + escena);
            yield return Fundido(1f, 0f, duracion);
            grupo.blocksRaycasts = false;
            ocupado = false;
            alTerminar?.Invoke(false);
            yield break;
        }

        while (!op.isDone) yield return null;

        yield return Fundido(1f, 0f, duracion);
        grupo.blocksRaycasts = false;
        ocupado = false;
        alTerminar?.Invoke(true);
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
