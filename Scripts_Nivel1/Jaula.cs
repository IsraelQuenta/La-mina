using UnityEngine;

public class Jaula : Interactuable
{
    public string escenaSiguiente = "Nivel2";

    public override void Interactuar(PlayerController2D jugador)
    {
        if (!EstadoJuego.generadorActivo)
        {
            HudNivel.Mensaje("La jaula no tiene energia.");
            return;
        }

        jugador.Bloqueado = true;
        HudNivel.Aviso("");
        Transicion.Ir(escenaSiguiente);
    }
}
