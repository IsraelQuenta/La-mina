using UnityEngine;
using UnityEngine.Events;

public class Generador : Interactuable
{
    [Tooltip("Objetos que se encienden al arrancar (luz, brillo, etc.)")]
    public GameObject[] activarAlEncender;

    [Tooltip("Hook para la siguiente iteracion: abrir jaula, radio, etc.")]
    public UnityEvent alEncender;

    public override void Interactuar(PlayerController3D jugador)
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

        if (activarAlEncender != null)
        {
            foreach (var g in activarAlEncender)
                if (g != null) g.SetActive(true);
        }

        if (alEncender != null) alEncender.Invoke();

        aviso = "Generador encendido";
        HudNivel.Aviso(aviso);
        HudNivel.Mensaje("El generador ruge y la jaula empieza a vibrar.");
    }
}
