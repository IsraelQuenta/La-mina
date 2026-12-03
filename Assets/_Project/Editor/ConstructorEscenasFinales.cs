using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ConstructorEscenasFinales
{
    const string MenuPath = "Herramientas/El Ultimo Turno/Construir Escenas Finales";
    const string ScenesFolder = "Assets/_Project/Scenes";
    const string PrototipoPath = ScenesFolder + "/Prototipo_GaleriaMina.unity";
    const string MenuScenePath = ScenesFolder + "/MenuPrincipal.unity";
    const string Nivel1Path = ScenesFolder + "/Nivel1_Bocamina.unity";
    const string Nivel2Path = ScenesFolder + "/Nivel2_CamaraTio.unity";
    const string CreditosPath = ScenesFolder + "/Creditos.unity";
    const string SamplePath = "Assets/Scenes/SampleScene.unity";

    const string OldNivel1Path = ScenesFolder + "/Nivel1_Prueba3D.unity";
    const string OldNivel2Path = ScenesFolder + "/Nivel2_Prueba3D.unity";

    const string MaterialesFolder = "Assets/_Project/Prototype/Materials";
    const string TexturasFolder = "Assets/_Project/Prototype/Textures";
    const string RocaPath = MaterialesFolder + "/M_Roca_Mina.mat";
    const string MaderaPath = MaterialesFolder + "/M_Madera_Mina.mat";
    const string SueloPath = MaterialesFolder + "/M_Suelo_Mina.mat";
    const string RocaTexturizadaPath = MaterialesFolder + "/M_Roca_Texturizada.mat";
    const string MaderaTexturizadaPath = MaterialesFolder + "/M_Madera_Texturizada.mat";
    const string GasPath = MaterialesFolder + "/M_Gas_Toxico.mat";
    const string RutaFuenteTMP = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    const string RutaGLB = "Assets/_Project/art/models/fabricio 3d model.glb";

    static Material roca;
    static Material madera;
    static Material suelo;
    static Material gas;
    static TMP_FontAsset fuente;

    [MenuItem(MenuPath)]
    public static void ConstruirDesdeMenu()
    {
        Ejecutar(true);
    }

    public static void ConstruirDesdeBatch()
    {
        Ejecutar(false);
    }

    public static void ValidarDesdeBatch()
    {
        var errores = new List<string>();

        ValidarMenu(errores);
        ValidarNivel(Nivel1Path, true, errores);
        ValidarNivel(Nivel2Path, false, errores);
        ValidarCreditos(errores);

        string[] requeridas =
        {
            MenuScenePath,
            Nivel1Path,
            Nivel2Path,
            CreditosPath
        };

        foreach (string ruta in requeridas)
        {
            bool habilitada = false;
            foreach (EditorBuildSettingsScene escena in EditorBuildSettings.scenes)
            {
                if (escena.enabled && escena.path == ruta)
                {
                    habilitada = true;
                    break;
                }
            }

            if (!habilitada)
                errores.Add(Path.GetFileNameWithoutExtension(ruta) + " no esta habilitada en Build Settings.");
        }

        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            Debug.Log("[Validacion Final] Build index " + i + ": " + SceneUtility.GetScenePathByBuildIndex(i));

        string[] nombres = { "MenuPrincipal", "Nivel1_Bocamina", "Nivel2_CamaraTio", "Creditos" };
        foreach (string nombre in nombres)
        {
            bool puede = Transicion.PuedeCargar(nombre);
            Debug.Log("[Validacion Final] PuedeCargar(" + nombre + "): " + puede);
            if (!puede)
                errores.Add("Transicion no detecta la escena " + nombre + ".");
        }

        if (errores.Count > 0)
        {
            foreach (string error in errores)
                Debug.LogError("[Validacion Final] " + error);

            throw new InvalidOperationException("La validacion final fallo con " + errores.Count + " error(es).");
        }

        Debug.Log("[Validacion Final] Menu, niveles, creditos, Game Over, hazards, salto y Build Settings correctos.");
        EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);
    }

    static void ValidarMenu(List<string> errores)
    {
        Scene escena = EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);
        if (escena.GetRootGameObjects().Length == 0)
            errores.Add("MenuPrincipal no tiene objetos raiz.");

        var menu = UnityEngine.Object.FindFirstObjectByType<MenuPrincipal>();
        if (menu == null)
            errores.Add("MenuPrincipal no tiene el componente MenuPrincipal.");
        else
        {
            if (menu.botonIniciar == null) errores.Add("MenuPrincipal: falta botonIniciar.");
            if (menu.botonCreditos == null) errores.Add("MenuPrincipal: falta botonCreditos.");
            if (menu.escenaJuego != "Nivel1_Bocamina") errores.Add("MenuPrincipal no apunta a Nivel1_Bocamina.");
            if (menu.escenaCreditos != "Creditos") errores.Add("MenuPrincipal no apunta a Creditos.");
        }

        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
            errores.Add("MenuPrincipal no tiene EventSystem.");
    }

    static void ValidarCreditos(List<string> errores)
    {
        Scene escena = EditorSceneManager.OpenScene(CreditosPath, OpenSceneMode.Single);
        if (escena.GetRootGameObjects().Length == 0)
            errores.Add("Creditos no tiene objetos raiz.");

        var creditos = UnityEngine.Object.FindFirstObjectByType<CreditosUI>();
        if (creditos == null)
        {
            errores.Add("Creditos no tiene el componente CreditosUI.");
            return;
        }

        if (creditos.textoEquipo == null) errores.Add("Creditos: falta textoEquipo.");
        if (creditos.textoCurso == null) errores.Add("Creditos: falta textoCurso.");
        if (creditos.textoAgradecimiento == null) errores.Add("Creditos: falta textoAgradecimiento.");
        if (creditos.botonVolver == null) errores.Add("Creditos: falta botonVolver.");
        if (creditos.escenaMenu != "MenuPrincipal") errores.Add("Creditos no vuelve a MenuPrincipal.");

        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
            errores.Add("Creditos no tiene EventSystem.");
    }

    static void ValidarNivel(string ruta, bool esNivel1, List<string> errores)
    {
        string nombre = Path.GetFileNameWithoutExtension(ruta);
        Scene escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);

        if (escena.GetRootGameObjects().Length == 0)
            errores.Add(nombre + " no tiene objetos raiz.");

        var jugador = UnityEngine.Object.FindFirstObjectByType<PlayerController3D>();
        if (jugador == null)
        {
            errores.Add(nombre + " no tiene PlayerController3D.");
        }
        else
        {
            if (jugador.GetComponent<CharacterController>() == null)
                errores.Add(nombre + ": el jugador no tiene CharacterController.");
            if (jugador.giro == null)
                errores.Add(nombre + ": PlayerController3D.giro no esta asignado.");
            if (jugador.alturaSalto <= 0.1f)
                errores.Add(nombre + ": la altura de salto no esta configurada.");
        }

        var camara = UnityEngine.Object.FindFirstObjectByType<CamaraTopDown>();
        if (camara == null)
        {
            errores.Add(nombre + " no tiene CamaraTopDown.");
        }
        else
        {
            if (camara.objetivo == null)
                errores.Add(nombre + ": CamaraTopDown.objetivo no esta asignado.");
            if (camara.GetComponent<Camera>() == null)
                errores.Add(nombre + ": CamaraTopDown no esta en una Camera.");
            if (camara.desplazamiento.y < 9.5f)
                errores.Add(nombre + ": la camara no esta suficientemente elevada.");
        }

        var hud = UnityEngine.Object.FindFirstObjectByType<HudNivel>();
        if (hud == null)
        {
            errores.Add(nombre + " no tiene HudNivel.");
        }
        else
        {
            if (hud.textoVida == null) errores.Add(nombre + ": falta textoVida.");
            if (hud.textoOfrendas == null) errores.Add(nombre + ": falta textoOfrendas.");
            if (hud.textoAviso == null) errores.Add(nombre + ": falta textoAviso.");
            if (hud.textoMensaje == null) errores.Add(nombre + ": falta textoMensaje.");
            if (hud.textoBateria == null) errores.Add(nombre + ": falta textoBateria.");
            if (hud.textoSubtitulo == null) errores.Add(nombre + ": falta textoSubtitulo.");
            if (hud.imagenDanio == null) errores.Add(nombre + ": falta imagenDanio.");
        }

        if (UnityEngine.Object.FindFirstObjectByType<GameOverUI>() == null)
            errores.Add(nombre + " no tiene GameOverUI.");

        if (UnityEngine.Object.FindFirstObjectByType<ZonaDano>() == null)
            errores.Add(nombre + " no tiene ninguna ZonaDano.");

        if (esNivel1)
        {
            bool tieneBidon = false;
            foreach (Recogible recogible in UnityEngine.Object.FindObjectsByType<Recogible>(FindObjectsSortMode.None))
                if (recogible.tipo == TipoRecogible.Bidon) tieneBidon = true;

            if (!tieneBidon)
                errores.Add(nombre + ": falta el bidon Recogible.");

            if (UnityEngine.Object.FindFirstObjectByType<Generador>() == null)
                errores.Add(nombre + ": falta el Generador.");

            var jaula = UnityEngine.Object.FindFirstObjectByType<Jaula>();
            if (jaula == null || jaula.escenaSiguiente != "Nivel2_CamaraTio")
                errores.Add(nombre + ": la Jaula no apunta a Nivel2_CamaraTio.");

            if (GameObject.Find("Derrumbe_Salto") == null)
                errores.Add(nombre + ": falta el obstaculo de salto Derrumbe_Salto.");
        }
        else
        {
            if (UnityEngine.Object.FindFirstObjectByType<NotaTio>() == null)
                errores.Add(nombre + ": falta la NotaTio.");

            var salida = UnityEngine.Object.FindFirstObjectByType<SalidaFinal>();
            if (salida == null || salida.escenaSiguiente != "Creditos")
                errores.Add(nombre + ": falta la SalidaFinal hacia Creditos.");
        }
    }

    static void Ejecutar(bool interactivo)
    {
        try
        {
            AsegurarRecursosTMP();
            AsegurarMateriales();
            RevisarModeloGLB();

            int capaJugador = AsegurarCapa("Player");
            int capaEntorno = AsegurarCapa("Environment");
            int capaInteractuable = AsegurarCapa("Interactuable");

            bool existen = AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScenePath) != null
                        || AssetDatabase.LoadAssetAtPath<SceneAsset>(Nivel1Path) != null
                        || AssetDatabase.LoadAssetAtPath<SceneAsset>(Nivel2Path) != null
                        || AssetDatabase.LoadAssetAtPath<SceneAsset>(CreditosPath) != null;

            if (existen && interactivo)
            {
                bool reemplazar = EditorUtility.DisplayDialog(
                    "Construir escenas finales",
                    "Se reemplazaran MenuPrincipal, Nivel1_Bocamina, Nivel2_CamaraTio y Creditos. Continuar?",
                    "Reemplazar",
                    "Cancelar");

                if (!reemplazar) return;
            }

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            EliminarEscena(MenuScenePath);
            EliminarEscena(Nivel1Path);
            EliminarEscena(Nivel2Path);
            EliminarEscena(CreditosPath);
            EliminarEscena(OldNivel1Path);
            EliminarEscena(OldNivel2Path);
            AssetDatabase.Refresh();

            CrearMenuPrincipal();
            CrearNivel1(capaJugador, capaEntorno, capaInteractuable);
            CrearNivel2(capaJugador, capaEntorno, capaInteractuable);
            CrearCreditos();
            ConfigurarBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);

            Debug.Log("[El Ultimo Turno] Flujo final creado: MenuPrincipal, Nivel1_Bocamina, Nivel2_CamaraTio y Creditos.");
        }
        catch (Exception ex)
        {
            Debug.LogError("[El Ultimo Turno] Error al construir las escenas finales: " + ex);
        }
    }

    static void EliminarEscena(string ruta)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta) != null)
            AssetDatabase.DeleteAsset(ruta);
    }

    static void AsegurarRecursosTMP()
    {
        if (AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/TextMesh Pro/Resources/TMP Settings.asset") != null
            && AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(RutaFuenteTMP) != null)
        {
            fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(RutaFuenteTMP);
            return;
        }

        var info = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(TMP_Settings).Assembly);
        if (info == null)
        {
            Debug.LogWarning("[El Ultimo Turno] No se pudo localizar el paquete com.unity.ugui para importar TMP Essentials.");
            return;
        }

        string paquete = Path.Combine(info.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
        if (!File.Exists(paquete))
        {
            Debug.LogWarning("[El Ultimo Turno] No se encontro TMP Essential Resources: " + paquete);
            return;
        }

        AssetDatabase.ImportPackage(paquete, false);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        fuente = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(RutaFuenteTMP);
    }

    static void RevisarModeloGLB()
    {
        GameObject modelo = AssetDatabase.LoadAssetAtPath<GameObject>(RutaGLB);
        if (modelo == null)
        {
            Debug.LogWarning("[El Ultimo Turno] El GLB existe pero Unity no lo importa como modelo 3D. "
                + "Instala glTFast (com.unity.cloud.gltfast) y reimporta para usarlo como personaje. "
                + "El jugador tiene el punto limpio Jugador/Giro/Modelo.");
            return;
        }

        Debug.Log("[El Ultimo Turno] GLB detectado como modelo 3D: " + RutaGLB);
    }

    static void AsegurarMateriales()
    {
        AsegurarCarpeta(TexturasFolder);

        Texture2D texturaRoca = CrearTexturaPlaceholder(
            TexturasFolder + "/T_Roca_Placeholder.asset",
            new Color(0.34f, 0.32f, 0.3f, 1f), false);

        Texture2D texturaMadera = CrearTexturaPlaceholder(
            TexturasFolder + "/T_Madera_Placeholder.asset",
            new Color(0.33f, 0.2f, 0.1f, 1f), true);

        roca = CrearMaterialTexturizado(RocaTexturizadaPath, texturaRoca,
            new Color(0.55f, 0.53f, 0.5f, 1f), 0.18f, new Vector2(3f, 3f));

        madera = CrearMaterialTexturizado(MaderaTexturizadaPath, texturaMadera,
            new Color(0.62f, 0.4f, 0.22f, 1f), 0.25f, new Vector2(2f, 4f));

        suelo = CargarMaterial(SueloPath);
        gas = CrearMaterialGas();
    }

    static void AsegurarCarpeta(string ruta)
    {
        if (AssetDatabase.IsValidFolder(ruta)) return;

        string padre = Path.GetDirectoryName(ruta)?.Replace('\\', '/');
        string nombre = Path.GetFileName(ruta);
        if (string.IsNullOrEmpty(padre) || string.IsNullOrEmpty(nombre)) return;

        AsegurarCarpeta(padre);
        AssetDatabase.CreateFolder(padre, nombre);
    }

    static Texture2D CrearTexturaPlaceholder(string ruta, Color baseColor, bool vetas)
    {
        Texture2D existente = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        if (existente != null) return existente;

        var textura = new Texture2D(256, 256, TextureFormat.RGBA32, true);
        textura.name = Path.GetFileNameWithoutExtension(ruta);
        textura.wrapMode = TextureWrapMode.Repeat;
        textura.filterMode = FilterMode.Bilinear;

        float desfase = vetas ? 17.3f : 3.7f;
        for (int y = 0; y < 256; y++)
        {
            for (int x = 0; x < 256; x++)
            {
                float ruido = Mathf.PerlinNoise((x + desfase) * 0.055f, (y + desfase) * 0.055f);
                float detalle = Mathf.PerlinNoise((x + desfase) * 0.17f, (y + desfase) * 0.17f);
                float valor = Mathf.Lerp(0.55f, 1.15f, ruido * 0.75f + detalle * 0.25f);

                if (vetas)
                {
                    float veta = Mathf.Sin(x * 0.11f + ruido * 4.2f) * 0.5f + 0.5f;
                    valor *= Mathf.Lerp(0.75f, 1.08f, veta);
                }

                Color color = new Color(
                    Mathf.Clamp01(baseColor.r * valor),
                    Mathf.Clamp01(baseColor.g * valor),
                    Mathf.Clamp01(baseColor.b * valor),
                    1f);

                textura.SetPixel(x, y, color);
            }
        }

        textura.Apply(true, false);
        AssetDatabase.CreateAsset(textura, ruta);
        return textura;
    }

    static Material CrearMaterialTexturizado(
        string ruta, Texture2D textura, Color color, float suavidad, Vector2 tiling)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            material = new Material(shader);
            AssetDatabase.CreateAsset(material, ruta);
        }

        material.SetTexture("_BaseMap", textura);
        material.SetTextureScale("_BaseMap", tiling);
        material.SetColor("_BaseColor", color);
        material.SetColor("_Color", color);
        material.SetFloat("_Smoothness", suavidad);
        material.SetFloat("_Metallic", 0f);
        EditorUtility.SetDirty(material);
        return material;
    }

    static Material CrearMaterialGas()
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(GasPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            material = new Material(shader);
            AssetDatabase.CreateAsset(material, GasPath);
        }

        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 0f);
        material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.SetFloat("_AlphaClip", 0f);
        material.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Off);
        material.SetColor("_BaseColor", new Color(0.2f, 0.95f, 0.38f, 0.26f));
        material.SetColor("_Color", new Color(0.2f, 0.95f, 0.38f, 0.26f));
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetOverrideTag("RenderType", "Transparent");
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        EditorUtility.SetDirty(material);
        return material;
    }

    static void CrearMenuPrincipal()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var raiz = new GameObject("MenuPrincipal");
        CrearCamaraFondo(raiz.transform, new Color(0.025f, 0.014f, 0.01f, 1f));

        Canvas canvas = CrearCanvas("Canvas_Menu", 100);
        CrearFondo(canvas.transform, new Color(0.035f, 0.018f, 0.012f, 1f));

        var menu = canvas.gameObject.AddComponent<MenuPrincipal>();
        menu.escenaJuego = "Nivel1_Bocamina";
        menu.escenaCreditos = "Creditos";

        CrearTexto(canvas.transform, "Titulo", "EL ULTIMO TURNO",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 250f), new Vector2(1500f, 150f),
            TextAlignmentOptions.Center, 82f, new Color(1f, 0.62f, 0.24f, 1f), fuente);

        CrearTexto(canvas.transform, "Subtitulo", "Una mina. Dos niveles. Una salida.",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 145f), new Vector2(1200f, 70f),
            TextAlignmentOptions.Center, 30f, new Color(0.9f, 0.8f, 0.65f, 1f), fuente);

        menu.botonIniciar = CrearBoton(canvas.transform, "Boton_Iniciar", "INICIAR JUEGO",
            new Vector2(0f, 0f), new Vector2(460f, 84f), fuente);

        menu.botonCreditos = CrearBoton(canvas.transform, "Boton_Creditos", "CREDITOS",
            new Vector2(0f, -110f), new Vector2(460f, 84f), fuente);

        CrearTexto(canvas.transform, "Controles", "WASD / flechas para moverte   |   Espacio para saltar   |   E para interactuar",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 70f), new Vector2(1600f, 50f),
            TextAlignmentOptions.Center, 24f, new Color(0.78f, 0.7f, 0.6f, 1f), fuente);

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena, MenuScenePath);
    }

    static void CrearCreditos()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var raiz = new GameObject("Creditos");
        CrearCamaraFondo(raiz.transform, new Color(0.025f, 0.014f, 0.01f, 1f));

        Canvas canvas = CrearCanvas("Canvas_Creditos", 100);
        CrearFondo(canvas.transform, new Color(0.035f, 0.018f, 0.012f, 1f));

        var creditos = canvas.gameObject.AddComponent<CreditosUI>();
        creditos.integrante1 = "Integrante 1 - Nombre y apellido";
        creditos.integrante2 = "Integrante 2 - Nombre y apellido";
        creditos.curso = "Proyecto de Multimedia";
        creditos.institucion = "Universidad";
        creditos.agradecimiento = "Gracias por jugar El Ultimo Turno.";

        CrearTexto(canvas.transform, "Titulo", "CREDITOS",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 300f), new Vector2(1200f, 120f),
            TextAlignmentOptions.Center, 72f, new Color(1f, 0.62f, 0.24f, 1f), fuente);

        creditos.textoEquipo = CrearTexto(canvas.transform, "Equipo", creditos.integrante1 + "\n" + creditos.integrante2,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 150f), new Vector2(1200f, 150f),
            TextAlignmentOptions.Center, 34f, new Color(0.95f, 0.88f, 0.76f, 1f), fuente);

        creditos.textoCurso = CrearTexto(canvas.transform, "Curso", creditos.curso + "\n" + creditos.institucion,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 20f), new Vector2(1200f, 120f),
            TextAlignmentOptions.Center, 28f, new Color(0.82f, 0.76f, 0.66f, 1f), fuente);

        creditos.textoAgradecimiento = CrearTexto(canvas.transform, "Agradecimiento", creditos.agradecimiento,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -100f), new Vector2(1400f, 80f),
            TextAlignmentOptions.Center, 26f, new Color(0.75f, 0.68f, 0.58f, 1f), fuente);

        creditos.botonVolver = CrearBoton(canvas.transform, "Boton_Volver", "VOLVER AL MENU",
            new Vector2(0f, -260f), new Vector2(460f, 84f), fuente);

        creditos.ActualizarTextos();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena, CreditosPath);
    }

    static void CrearNivel1(int capaJugador, int capaEntorno, int capaInteractuable)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(PrototipoPath) == null)
            throw new InvalidOperationException("No existe la escena base: " + PrototipoPath);

        if (!AssetDatabase.CopyAsset(PrototipoPath, Nivel1Path))
            throw new InvalidOperationException("No se pudo copiar la escena base a: " + Nivel1Path);

        AssetDatabase.Refresh();
        Scene escena = EditorSceneManager.OpenScene(Nivel1Path, OpenSceneMode.Single);

        GameObject raiz = GameObject.Find("Prototipo_GaleriaMina");
        if (raiz != null) raiz.name = "Nivel1_Bocamina";

        ConfigurarEntorno(raiz != null ? raiz.transform : null, capaEntorno);

        Transform techo = BuscarHijo(raiz != null ? raiz.transform : null, "Techo");
        if (techo != null) techo.gameObject.SetActive(false);

        Transform padreNivel = raiz != null ? raiz.transform : null;

        CrearLuz("Luz_Emergencia", padreNivel, new Vector3(0f, 3f, -8f),
            new Color(1f, 0.55f, 0.3f, 1f), 0.9f, 7f);

        var lucesGenerador = new List<GameObject>
        {
            CrearLuzApagada("Luz_Bocamina_01", padreNivel, new Vector3(0f, 3f, -4f), 1.6f, 8f),
            CrearLuzApagada("Luz_Bocamina_02", padreNivel, new Vector3(0f, 3f, 2f), 1.8f, 9f),
            CrearLuzApagada("Luz_Bocamina_03", padreNivel, new Vector3(0f, 3f, 7f), 1.9f, 9f)
        };

        GameObject jugador = CrearJugador(new Vector3(0f, 0.2f, -7f), capaJugador, capaInteractuable);
        ConfigurarCamara(jugador.transform, new Vector3(0f, 10.5f, -7.5f));

        CrearHud();
        CrearGameOver(padreNivel);
        CrearBidon(new Vector3(0f, 0.1f, -4f), capaInteractuable);
        CrearObstaculoSalto(padreNivel, new Vector3(0f, 0.45f, 4.3f), capaEntorno);
        CrearZonaGas(padreNivel, "Gas_Toxico_Nivel1", new Vector3(1.25f, 0.9f, 2.3f),
            new Vector3(1.8f, 1.8f, 2.2f), capaJugador);

        CrearGenerador(new Vector3(0f, 0.1f, 1f), capaInteractuable, lucesGenerador.ToArray());
        CrearJaula(new Vector3(0f, 0.1f, 7.5f), capaInteractuable, "Nivel2_CamaraTio");

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena, Nivel1Path);
    }

    static void CrearNivel2(int capaJugador, int capaEntorno, int capaInteractuable)
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var raiz = new GameObject("Nivel2_CamaraTio");
        raiz.layer = capaEntorno;
        Transform padre = raiz.transform;

        CrearBloque("Suelo", padre, new Vector3(0f, -0.1f, 0f),
            new Vector3(14f, 0.2f, 14f), suelo, capaEntorno);
        CrearBloque("Pared_Norte", padre, new Vector3(0f, 1.75f, 7f),
            new Vector3(14f, 3.5f, 0.25f), roca, capaEntorno);
        CrearBloque("Pared_Sur", padre, new Vector3(0f, 1.75f, -7f),
            new Vector3(14f, 3.5f, 0.25f), roca, capaEntorno);
        CrearBloque("Pared_Este", padre, new Vector3(7f, 1.75f, 0f),
            new Vector3(0.25f, 3.5f, 14f), roca, capaEntorno);
        CrearBloque("Pared_Oeste", padre, new Vector3(-7f, 1.75f, 0f),
            new Vector3(0.25f, 3.5f, 14f), roca, capaEntorno);

        CrearSoportesMadera(padre, capaEntorno);
        CrearRocasDecorativas(padre, capaEntorno);

        CrearLuz("Luz_Camara_Centro", padre, new Vector3(0f, 3.2f, 0f),
            new Color(1f, 0.66f, 0.38f, 1f), 2.2f, 15f);
        CrearLuz("Luz_Altar", padre, new Vector3(-2.5f, 2.5f, 3.8f),
            new Color(1f, 0.5f, 0.28f, 1f), 1.4f, 8f);
        CrearLuz("Luz_Salida", padre, new Vector3(0f, 2.4f, 6.2f),
            new Color(0.5f, 1f, 0.65f, 1f), 1.6f, 8f);

        GameObject jugador = CrearJugador(new Vector3(0f, 0.2f, -5.5f), capaJugador, capaInteractuable);
        ConfigurarCamara(jugador.transform, new Vector3(0f, 10.5f, -7.5f));

        CrearHud();
        CrearGameOver(padre);
        CrearTioPlaceholder(padre, new Vector3(-2.5f, 0f, 4.2f), capaEntorno);
        CrearNotaTio(new Vector3(-2.5f, 0.1f, 3.1f), capaInteractuable);
        CrearPlata(new Vector3(2.4f, 0.1f, 2.4f), capaInteractuable);

        CrearZonaGas(padre, "Gas_Toxico_Nivel2_A", new Vector3(2.7f, 0.9f, 1.2f),
            new Vector3(2.1f, 1.8f, 2.2f), capaJugador);
        CrearZonaGas(padre, "Gas_Toxico_Nivel2_B", new Vector3(-2.8f, 0.9f, -1.4f),
            new Vector3(2.2f, 1.8f, 2.4f), capaJugador);

        CrearSalidaFinal(padre, new Vector3(0f, 0f, 6.1f), capaJugador);

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena, Nivel2Path);
    }

    static void CrearSoportesMadera(Transform padre, int capaEntorno)
    {
        Vector3[] postes =
        {
            new Vector3(-5f, 1.5f, -3f), new Vector3(5f, 1.5f, -3f),
            new Vector3(-5f, 1.5f, 3f), new Vector3(5f, 1.5f, 3f)
        };

        foreach (Vector3 poste in postes)
            CrearBloque("Soporte_Poste", padre, poste, new Vector3(0.35f, 3f, 0.35f), madera, capaEntorno);

        CrearBloque("Viga_Norte", padre, new Vector3(0f, 3f, 3f),
            new Vector3(10.3f, 0.35f, 0.35f), madera, capaEntorno);
        CrearBloque("Viga_Sur", padre, new Vector3(0f, 3f, -3f),
            new Vector3(10.3f, 0.35f, 0.35f), madera, capaEntorno);
    }

    static void CrearRocasDecorativas(Transform padre, int capaEntorno)
    {
        Vector3[] posiciones =
        {
            new Vector3(-5.8f, 0.55f, -5.5f), new Vector3(5.8f, 0.7f, -5.2f),
            new Vector3(-5.6f, 0.45f, 5.1f), new Vector3(5.5f, 0.6f, 4.8f),
            new Vector3(4.5f, 0.4f, 0f)
        };

        for (int i = 0; i < posiciones.Length; i++)
        {
            GameObject rocaGo = CrearVisual(PrimitiveType.Sphere, padre,
                posiciones[i], new Vector3(1.4f, 0.9f, 1.2f) * (0.8f + i * 0.06f), roca);
            rocaGo.name = "Roca_Decorativa_" + (i + 1);
            rocaGo.layer = capaEntorno;
            rocaGo.AddComponent<MeshCollider>();
        }
    }

    static void CrearTioPlaceholder(Transform padre, Vector3 posicion, int capaEntorno)
    {
        var tio = new GameObject("Tio_Placeholder");
        tio.layer = capaEntorno;
        tio.transform.SetParent(padre, false);
        tio.transform.localPosition = posicion;

        CrearVisual(PrimitiveType.Capsule, tio.transform,
            new Vector3(0f, 0.95f, 0f), new Vector3(0.65f, 0.95f, 0.65f), madera);
        CrearVisual(PrimitiveType.Sphere, tio.transform,
            new Vector3(0f, 1.95f, 0f), new Vector3(0.42f, 0.42f, 0.42f), roca);
        CrearVisual(PrimitiveType.Cube, tio.transform,
            new Vector3(0f, 0.85f, 0.36f), new Vector3(0.55f, 0.8f, 0.12f), roca);
    }

    static void CrearNotaTio(Vector3 posicion, int capaInteractuable)
    {
        var nota = new GameObject("Nota_Tio");
        nota.layer = capaInteractuable;
        nota.transform.position = posicion;

        var collider = nota.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.center = new Vector3(0f, 0.7f, 0f);
        collider.size = new Vector3(1.3f, 1.4f, 1.3f);

        var script = nota.AddComponent<NotaTio>();
        script.aviso = "E - Leer la nota del Tio";
        script.segundos = 10f;
        script.texto = "Tio: la mina se esta cerrando. Toma la salida del fondo y no mires atras. "
                     + "El gas verde quema los pulmones; rodealo.";

        CrearVisual(PrimitiveType.Cube, nota.transform,
            new Vector3(0f, 0.35f, 0f), new Vector3(0.8f, 0.7f, 0.8f), roca);
        CrearVisual(PrimitiveType.Cube, nota.transform,
            new Vector3(0f, 0.78f, 0f), new Vector3(0.55f, 0.18f, 0.05f), madera);
    }

    static void CrearPlata(Vector3 posicion, int capaInteractuable)
    {
        var plata = new GameObject("Plata_Del_Tio");
        plata.layer = capaInteractuable;
        plata.transform.position = posicion;

        var collider = plata.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.center = new Vector3(0f, 0.3f, 0f);
        collider.size = new Vector3(0.8f, 0.6f, 0.8f);

        var script = plata.AddComponent<Recogible>();
        script.tipo = TipoRecogible.Plata;
        script.aviso = "E - Recoger la placa de plata";

        CrearVisual(PrimitiveType.Cube, plata.transform,
            new Vector3(0f, 0.2f, 0f), new Vector3(0.55f, 0.08f, 0.55f), roca);
    }

    static void CrearSalidaFinal(Transform padre, Vector3 posicion, int capaJugador)
    {
        var salida = new GameObject("Salida_Final");
        salida.layer = LayerMask.NameToLayer("Environment");
        salida.transform.SetParent(padre, false);
        salida.transform.localPosition = posicion;

        var script = salida.AddComponent<SalidaFinal>();
        script.escenaSiguiente = "Creditos";
        script.centro = new Vector3(0f, 1.1f, 0f);
        script.tamano = new Vector3(2.2f, 2.2f, 1.5f);
        script.capaJugador = 1 << capaJugador;

        CrearVisual(PrimitiveType.Cube, salida.transform,
            new Vector3(-1f, 1.25f, 0f), new Vector3(0.22f, 2.5f, 0.22f), madera);
        CrearVisual(PrimitiveType.Cube, salida.transform,
            new Vector3(1f, 1.25f, 0f), new Vector3(0.22f, 2.5f, 0.22f), madera);
        CrearVisual(PrimitiveType.Cube, salida.transform,
            new Vector3(0f, 2.45f, 0f), new Vector3(2.25f, 0.22f, 0.22f), madera);
        CrearVisual(PrimitiveType.Cube, salida.transform,
            new Vector3(0f, 1.2f, 0.12f), new Vector3(1.7f, 2.35f, 0.12f), roca);
    }

    static GameObject CrearObstaculoSalto(Transform padre, Vector3 posicion, int capaEntorno)
    {
        var obstaculo = CrearVisual(PrimitiveType.Cube, padre, posicion,
            new Vector3(3.6f, 0.9f, 0.65f), roca);
        obstaculo.name = "Derrumbe_Salto";
        obstaculo.layer = capaEntorno;
        var collider = obstaculo.AddComponent<BoxCollider>();
        collider.center = Vector3.zero;

        CrearVisual(PrimitiveType.Cube, obstaculo.transform,
            new Vector3(-0.9f, 0.65f, 0f), new Vector3(0.12f, 0.35f, 0.9f), roca);
        CrearVisual(PrimitiveType.Cube, obstaculo.transform,
            new Vector3(0.8f, 0.55f, 0f), new Vector3(0.14f, 0.25f, 0.8f), roca);

        return obstaculo;
    }

    static void CrearZonaGas(
        Transform padre, string nombre, Vector3 posicion, Vector3 tamano, int capaJugador)
    {
        var zona = new GameObject(nombre);
        zona.layer = LayerMask.NameToLayer("Environment");
        zona.transform.SetParent(padre, false);
        zona.transform.localPosition = posicion;

        var script = zona.AddComponent<ZonaDano>();
        script.nombreDano = "Gas toxico";
        script.danoPorGolpe = 10;
        script.intervalo = 0.8f;
        script.centro = Vector3.zero;
        script.tamano = tamano;
        script.capaJugador = 1 << capaJugador;

        GameObject visual = CrearVisual(PrimitiveType.Cube, zona.transform,
            Vector3.zero, tamano, gas);
        visual.name = "Visual_Gas";

        CrearLuz("Luz_Gas", zona.transform, Vector3.zero,
            new Color(0.25f, 1f, 0.35f, 1f), 1.1f, 4f);
    }

    static void ConfigurarEntorno(Transform raiz, int capaEntorno)
    {
        if (raiz == null) return;

        raiz.gameObject.layer = capaEntorno;

        foreach (MeshRenderer renderer in raiz.GetComponentsInChildren<MeshRenderer>(true))
        {
            renderer.gameObject.layer = capaEntorno;

            if (renderer.GetComponent<Collider>() == null)
                renderer.gameObject.AddComponent<MeshCollider>();
        }
    }

    static GameObject CrearJugador(Vector3 posicion, int capaJugador, int capaInteractuable)
    {
        var jugador = new GameObject("Jugador");
        jugador.layer = capaJugador;
        jugador.transform.position = posicion;

        var controlador = jugador.AddComponent<CharacterController>();
        controlador.height = 1.8f;
        controlador.radius = 0.3f;
        controlador.center = new Vector3(0f, 0.9f, 0f);
        controlador.slopeLimit = 45f;
        controlador.stepOffset = 0.3f;
        controlador.skinWidth = 0.02f;

        var giro = new GameObject("Giro");
        giro.transform.SetParent(jugador.transform, false);

        var modelo = new GameObject("Modelo");
        modelo.transform.SetParent(giro.transform, false);

        var jugadorScript = jugador.AddComponent<PlayerController3D>();
        jugadorScript.giro = giro.transform;
        jugadorScript.correccionGiro = 0f;
        jugadorScript.capaInteraccion = 1 << capaInteractuable;

        CrearVisual(PrimitiveType.Capsule, modelo.transform,
            new Vector3(0f, 0.9f, 0f), new Vector3(0.6f, 0.9f, 0.6f), madera);
        CrearVisual(PrimitiveType.Cube, modelo.transform,
            new Vector3(0f, 1.15f, 0.32f), new Vector3(0.18f, 0.18f, 0.18f), roca);

        return jugador;
    }

    static void ConfigurarCamara(Transform objetivo, Vector3 desplazamiento)
    {
        Camera camara = UnityEngine.Object.FindFirstObjectByType<Camera>();
        if (camara == null)
        {
            var go = new GameObject("Camara_Principal");
            camara = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
        }

        camara.gameObject.name = "Camara_Principal";
        camara.gameObject.tag = "MainCamera";
        camara.fieldOfView = 60f;
        camara.nearClipPlane = 0.05f;
        camara.farClipPlane = 90f;
        camara.transform.position = objetivo.position + desplazamiento;
        camara.transform.LookAt(objetivo.position + Vector3.up * 0.7f);

        var topDown = camara.GetComponent<CamaraTopDown>();
        if (topDown == null) topDown = camara.gameObject.AddComponent<CamaraTopDown>();

        topDown.objetivo = objetivo;
        topDown.desplazamiento = desplazamiento;
        topDown.puntoMiradaOffset = new Vector3(0f, 0.7f, 0f);
        topDown.suavizado = 7f;
        topDown.mirarAlObjetivo = true;
    }

    static void CrearCamaraFondo(Transform padre, Color color)
    {
        var go = new GameObject("Camara_Fondo");
        go.transform.SetParent(padre, false);

        var camara = go.AddComponent<Camera>();
        camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = color;
        camara.fieldOfView = 60f;
        go.AddComponent<AudioListener>();
    }

    static void CrearHud()
    {
        var canvasGo = new GameObject("HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.layer = LayerMask.NameToLayer("UI");

        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        canvasGo.transform.localScale = Vector3.one;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var hud = canvasGo.AddComponent<HudNivel>();

        var danioGo = new GameObject("Imagen_Danio", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        danioGo.layer = LayerMask.NameToLayer("UI");
        danioGo.transform.SetParent(canvasGo.transform, false);

        var danioRect = danioGo.GetComponent<RectTransform>();
        danioRect.anchorMin = Vector2.zero;
        danioRect.anchorMax = Vector2.one;
        danioRect.offsetMin = Vector2.zero;
        danioRect.offsetMax = Vector2.zero;

        var danioImagen = danioGo.GetComponent<Image>();
        danioImagen.color = new Color(0.65f, 0.02f, 0.01f, 0f);
        danioImagen.raycastTarget = false;
        hud.imagenDanio = danioImagen;

        hud.textoVida = CrearTexto(canvasGo.transform, "Texto_Vida", "Vida",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -20f), new Vector2(380f, 42f),
            TextAlignmentOptions.Left, 28f, Color.white, fuente);

        hud.textoOfrendas = CrearTexto(canvasGo.transform, "Texto_Ofrendas", "Ofrendas",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -64f), new Vector2(380f, 42f),
            TextAlignmentOptions.Left, 24f, Color.white, fuente);

        hud.textoBateria = CrearTexto(canvasGo.transform, "Texto_Bateria", "Bateria",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -108f), new Vector2(380f, 42f),
            TextAlignmentOptions.Left, 24f, Color.white, fuente);

        hud.textoAviso = CrearTexto(canvasGo.transform, "Texto_Aviso", "",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 96f), new Vector2(900f, 44f),
            TextAlignmentOptions.Center, 24f, Color.white, fuente);

        hud.textoMensaje = CrearTexto(canvasGo.transform, "Texto_Mensaje", "",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 150f), new Vector2(1100f, 110f),
            TextAlignmentOptions.Center, 28f, Color.white, fuente);

        hud.textoSubtitulo = CrearTexto(canvasGo.transform, "Texto_Subtitulo", "",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 270f), new Vector2(1100f, 60f),
            TextAlignmentOptions.Center, 24f, Color.white, fuente);
    }

    static void CrearGameOver(Transform padre)
    {
        var go = new GameObject("GameOver");
        go.transform.SetParent(padre, false);

        var script = go.AddComponent<GameOverUI>();
        script.escenaMenu = "MenuPrincipal";
    }

    static void CrearBidon(Vector3 posicion, int capaInteractuable)
    {
        var bidon = new GameObject("Bidon_Combustible");
        bidon.layer = capaInteractuable;
        bidon.transform.position = posicion;

        var collider = bidon.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.center = new Vector3(0f, 0.4f, 0f);
        collider.size = new Vector3(0.7f, 0.8f, 0.7f);

        var recogible = bidon.AddComponent<Recogible>();
        recogible.tipo = TipoRecogible.Bidon;
        recogible.aviso = "E - Recoger bidon de combustible";

        CrearVisual(PrimitiveType.Cylinder, bidon.transform,
            new Vector3(0f, 0.35f, 0f), new Vector3(0.35f, 0.35f, 0.35f), roca);
    }

    static void CrearGenerador(Vector3 posicion, int capaInteractuable, GameObject[] lucesExtra)
    {
        var generador = new GameObject("Generador");
        generador.layer = capaInteractuable;
        generador.transform.position = posicion;

        var collider = generador.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.center = new Vector3(0f, 0.8f, 0f);
        collider.size = new Vector3(1.3f, 1.6f, 1.3f);

        var script = generador.AddComponent<Generador>();
        script.aviso = "E - Encender generador";

        CrearVisual(PrimitiveType.Cube, generador.transform,
            new Vector3(0f, 0.75f, 0f), new Vector3(0.8f, 1.5f, 0.8f), roca);

        var luzGo = new GameObject("Luz_Generador");
        luzGo.transform.SetParent(generador.transform, false);
        luzGo.transform.localPosition = new Vector3(0f, 1.9f, 0f);

        var luz = luzGo.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(1f, 0.65f, 0.35f, 1f);
        luz.intensity = 2.2f;
        luz.range = 9f;
        luz.shadows = LightShadows.Soft;
        luzGo.SetActive(false);

        var activar = new List<GameObject> { luzGo };
        if (lucesExtra != null) activar.AddRange(lucesExtra);
        script.activarAlEncender = activar.ToArray();
    }

    static void CrearJaula(Vector3 posicion, int capaInteractuable, string escenaSiguiente)
    {
        var jaula = new GameObject("Jaula");
        jaula.layer = capaInteractuable;
        jaula.transform.position = posicion;

        var collider = jaula.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.center = new Vector3(0f, 1.1f, 0f);
        collider.size = new Vector3(1.9f, 2.2f, 1.9f);

        var script = jaula.AddComponent<Jaula>();
        script.escenaSiguiente = escenaSiguiente;
        script.aviso = "E - Abrir la jaula";

        CrearVisual(PrimitiveType.Cube, jaula.transform,
            new Vector3(-0.8f, 1f, -0.8f), new Vector3(0.12f, 2f, 0.12f), madera);
        CrearVisual(PrimitiveType.Cube, jaula.transform,
            new Vector3(0.8f, 1f, -0.8f), new Vector3(0.12f, 2f, 0.12f), madera);
        CrearVisual(PrimitiveType.Cube, jaula.transform,
            new Vector3(-0.8f, 1f, 0.8f), new Vector3(0.12f, 2f, 0.12f), madera);
        CrearVisual(PrimitiveType.Cube, jaula.transform,
            new Vector3(0.8f, 1f, 0.8f), new Vector3(0.12f, 2f, 0.12f), madera);
        CrearVisual(PrimitiveType.Cube, jaula.transform,
            new Vector3(0f, 2f, -0.8f), new Vector3(1.7f, 0.1f, 0.1f), madera);
        CrearVisual(PrimitiveType.Cube, jaula.transform,
            new Vector3(0f, 2f, 0.8f), new Vector3(1.7f, 0.1f, 0.1f), madera);
    }

    static void CrearBloque(
        string nombre, Transform padre, Vector3 posicion, Vector3 escala,
        Material material, int capa)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.layer = capa;
        go.transform.SetParent(padre, false);
        go.transform.localPosition = posicion;
        go.transform.localScale = escala;

        if (material != null)
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    static void CrearLuz(
        string nombre, Transform padre, Vector3 posicion,
        Color color, float intensidad, float rango)
    {
        GameObject go = CrearLuzApagada(nombre, padre, posicion, intensidad, rango);
        go.GetComponent<Light>().color = color;
        go.SetActive(true);
    }

    static GameObject CrearLuzApagada(
        string nombre, Transform padre, Vector3 posicion, float intensidad, float rango)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = posicion;

        var luz = go.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(1f, 0.72f, 0.45f, 1f);
        luz.intensity = intensidad;
        luz.range = rango;
        luz.shadows = LightShadows.Soft;
        go.SetActive(false);
        return go;
    }

    static GameObject CrearVisual(
        PrimitiveType tipo, Transform padre, Vector3 posicionLocal,
        Vector3 escalaLocal, Material material)
    {
        var go = GameObject.CreatePrimitive(tipo);
        go.name = "Visual";
        go.transform.SetParent(padre, false);
        go.transform.localPosition = posicionLocal;
        go.transform.localScale = escalaLocal;

        var collider = go.GetComponent<Collider>();
        if (collider != null) UnityEngine.Object.DestroyImmediate(collider);

        if (material != null)
            go.GetComponent<MeshRenderer>().sharedMaterial = material;

        return go;
    }

    static Canvas CrearCanvas(string nombre, int orden)
    {
        AsegurarEventSystem();

        var go = new GameObject(nombre, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.layer = LayerMask.NameToLayer("UI");

        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = orden;
        go.transform.localScale = Vector3.one;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        return canvas;
    }

    static void AsegurarEventSystem()
    {
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    static Image CrearFondo(Transform padre, Color color)
    {
        var go = new GameObject("Fondo", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(padre, false);

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var imagen = go.GetComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = false;
        return imagen;
    }

    static TMP_Text CrearTexto(
        Transform padre, string nombre, string texto,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 anchoredPosition, Vector2 tamano,
        TextAlignmentOptions alineacion, float fontSize, Color color, TMP_FontAsset font)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(padre, false);

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = tamano;

        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.font = font;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alineacion;
        tmp.raycastTarget = false;

        return tmp;
    }

    static Button CrearBoton(
        Transform padre, string nombre, string texto,
        Vector2 posicion, Vector2 tamano, TMP_FontAsset font)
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

        TMP_Text etiqueta = CrearTexto(go.transform, "Texto", texto,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero,
            TextAlignmentOptions.Center, 28f, new Color(1f, 0.9f, 0.72f, 1f), font);

        var etiquetaRect = etiqueta.rectTransform;
        etiquetaRect.offsetMin = new Vector2(16f, 8f);
        etiquetaRect.offsetMax = new Vector2(-16f, -8f);

        return boton;
    }

    static Material CargarMaterial(string ruta)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
            Debug.LogWarning("[El Ultimo Turno] No se encontro el material: " + ruta);
        return material;
    }

    static Transform BuscarHijo(Transform raiz, string nombre)
    {
        if (raiz == null) return null;

        foreach (Transform hijo in raiz.GetComponentsInChildren<Transform>(true))
            if (hijo.name == nombre) return hijo;

        return null;
    }

    static int AsegurarCapa(string nombre)
    {
        int capa = LayerMask.NameToLayer(nombre);
        if (capa >= 0) return capa;

        UnityEngine.Object tagManagerAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0];
        var tagManager = new SerializedObject(tagManagerAsset);
        SerializedProperty layers = tagManager.FindProperty("layers");

        for (int i = 8; i < 32; i++)
        {
            SerializedProperty capaProp = layers.GetArrayElementAtIndex(i);
            if (!string.IsNullOrEmpty(capaProp.stringValue)) continue;

            capaProp.stringValue = nombre;
            tagManager.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            return i;
        }

        throw new InvalidOperationException("No hay capas libres para: " + nombre);
    }

    static void ConfigurarBuildSettings()
    {
        var escenas = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(Nivel1Path, true),
            new EditorBuildSettingsScene(Nivel2Path, true),
            new EditorBuildSettingsScene(CreditosPath, true)
        };

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SamplePath) != null)
            escenas.Add(new EditorBuildSettingsScene(SamplePath, false));

        EditorBuildSettings.scenes = escenas.ToArray();
    }
}
