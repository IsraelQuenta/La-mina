using UnityEngine;

public static class EstadoJuego
{
    public const int VidaMaxima = 100;
    public const float BateriaMaxima = 100f;

    public static int vida = VidaMaxima;
    public static bool tieneBidon;
    public static bool generadorActivo;
    public static int coca;
    public static int alcohol;
    public static int cigarros;

    public static float bateria = BateriaMaxima;
    public static bool linternaEncendida;
    public static bool tomoPlata;
    public static bool radioEscuchada;
    public static bool companeroEncontrado;
    public static bool tioConocido;
    public static bool juegoCompletado;

    public static int TotalOfrendas => coca + alcohol + cigarros;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Iniciar() => Reiniciar();

    public static void Reiniciar()
    {
        vida = VidaMaxima;
        tieneBidon = false;
        generadorActivo = false;
        coca = alcohol = cigarros = 0;
        bateria = BateriaMaxima;
        linternaEncendida = false;
        tomoPlata = false;
        radioEscuchada = false;
        companeroEncontrado = false;
        tioConocido = false;
        juegoCompletado = false;
    }

    public static void QuitarVida(int cantidad) => vida = Mathf.Max(0, vida - cantidad);
    public static void Curar(int cantidad) => vida = Mathf.Min(VidaMaxima, vida + cantidad);
}
