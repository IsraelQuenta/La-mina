using UnityEngine;

public class NotaTio : Interactuable
{
    [TextArea] public string texto;
    public float segundos = 8f;

    public override void Interactuar(PlayerController3D jugador)
    {
        EstadoJuego.tioConocido = true;
        HudNivel.Mensaje(texto, segundos);
        HudNivel.Aviso("La salida de la camara del Tio esta desbloqueada.");
    }
}
