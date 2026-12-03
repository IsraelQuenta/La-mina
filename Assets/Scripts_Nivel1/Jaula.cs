using UnityEngine;

public class Jaula : Interactuable
{
    public string escenaSiguiente = "Nivel2_CamaraTio";

    public override void Interactuar(PlayerController3D jugador)
    {
        if (!EstadoJuego.generadorActivo)
        {
            HudNivel.Mensaje("La jaula no tiene energia.");
            return;
        }

        if (!Transicion.PuedeCargar(escenaSiguiente))
        {
            HudNivel.Mensaje("La escena de destino no esta configurada en Build Settings.");
            HudNivel.Aviso("");
            return;
        }

        jugador.Bloqueado = true;
        HudNivel.Aviso("");

        bool iniciada = Transicion.Ir(escenaSiguiente, 0.8f, exito =>
        {
            if (!exito) jugador.Bloqueado = false;
        });

        if (!iniciada)
            jugador.Bloqueado = false;
    }
}
