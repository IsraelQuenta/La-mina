using UnityEngine;

public class PuntoMensaje : Interactuable
{
    [TextArea] public string texto;
    public float segundos = 4f;

    public override void Interactuar(PlayerController3D jugador)
    {
        HudNivel.Mensaje(texto, segundos);
    }
}
