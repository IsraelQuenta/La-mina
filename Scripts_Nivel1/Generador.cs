using UnityEngine;

public class Generador : Interactuable
{
    [Tooltip("Objetos que se encienden al arrancar (luz, brillo, etc.)")]
    public GameObject[] activarAlEncender;

    public override void Interactuar(PlayerController2D jugador)
    {
        if (EstadoJuego.generadorActivo)
        {
            HudNivel.Mensaje("El generador ya esta funcionando.");
            return;
        }
        if (!EstadoJuego.tieneBidon)
        {
            HudNivel.Mensaje("No tiene combustible. Debe haber un bidon por aqui.");
            return;
        }

        EstadoJuego.tieneBidon = false;
        EstadoJuego.generadorActivo = true;
        foreach (var g in activarAlEncender)
            if (g != null) g.SetActive(true);

        aviso = "Generador encendido";
        HudNivel.Aviso(aviso);
        HudNivel.Mensaje("El generador ruge y la jaula empieza a vibrar.");
    }
}
