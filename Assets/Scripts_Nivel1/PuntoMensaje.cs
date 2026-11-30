using UnityEngine;

// Para altares, notas, carteles: muestra un texto al presionar E.
public class PuntoMensaje : Interactuable
{
    [TextArea] public string texto;
    public float segundos = 4f;

    public override void Interactuar(PlayerController2D jugador)
    {
        HudNivel.Mensaje(texto, segundos);
    }
}
