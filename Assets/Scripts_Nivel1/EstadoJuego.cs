using UnityEngine;

// Datos que viajan entre niveles (vida, inventario, progreso).
public static class EstadoJuego
{
    public const int VidaMaxima = 100;

    public static int vida = VidaMaxima;
    public static bool tieneBidon;
    public static bool generadorActivo;
    public static int coca;
    public static int alcohol;
    public static int cigarros;

    public static int TotalOfrendas => coca + alcohol + cigarros;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Iniciar() => Reiniciar();

    public static void Reiniciar()
    {
        vida = VidaMaxima;
        tieneBidon = false;
        generadorActivo = false;
        coca = alcohol = cigarros = 0;
    }

    public static void QuitarVida(int cantidad) => vida = Mathf.Max(0, vida - cantidad);
    public static void Curar(int cantidad) => vida = Mathf.Min(VidaMaxima, vida + cantidad);
}
