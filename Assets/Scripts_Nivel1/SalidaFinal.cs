using UnityEngine;

public class SalidaFinal : MonoBehaviour
{
    [Header("Destino")]
    public string escenaSiguiente = "Creditos";

    [Header("Area de salida")]
    public Vector3 centro = Vector3.zero;
    public Vector3 tamano = new Vector3(2.2f, 2.2f, 1.5f);
    public LayerMask capaJugador = ~0;

    [Header("Mensajes")]
    public string mensajeBloqueada = "La puerta esta trabada. Primero lee la nota del Tio.";
    public string mensajeCompletado = "Escapaste de la mina. Fin de la partida.";

    bool saliendo;
    bool avisoMostrado;

    void Update()
    {
        if (saliendo || EstadoJuego.vida <= 0) return;

        PlayerController3D jugador = BuscarJugador();
        if (jugador == null)
        {
            avisoMostrado = false;
            return;
        }

        if (!EstadoJuego.tioConocido)
        {
            if (!avisoMostrado)
            {
                HudNivel.Mensaje(mensajeBloqueada);
                avisoMostrado = true;
            }
            return;
        }

        IntentarSalir(jugador);
    }

    PlayerController3D BuscarJugador()
    {
        Collider[] detectados = Physics.OverlapBox(
            transform.position + centro,
            tamano * 0.5f,
            transform.rotation,
            capaJugador,
            QueryTriggerInteraction.Ignore);

        foreach (Collider detectado in detectados)
        {
            PlayerController3D jugador = detectado.GetComponentInParent<PlayerController3D>();
            if (jugador != null) return jugador;
        }

        return null;
    }

    void IntentarSalir(PlayerController3D jugador)
    {
        saliendo = true;

        if (!Transicion.PuedeCargar(escenaSiguiente))
        {
            HudNivel.Mensaje("La escena de creditos no esta configurada en Build Settings.");
            saliendo = false;
            return;
        }

        EstadoJuego.juegoCompletado = true;
        jugador.Bloqueado = true;
        HudNivel.Aviso("");
        HudNivel.Mensaje(mensajeCompletado, 2f);

        bool iniciada = Transicion.Ir(escenaSiguiente, 1f, exito =>
        {
            if (!exito)
            {
                saliendo = false;
                jugador.Bloqueado = false;
            }
        });

        if (!iniciada)
        {
            saliendo = false;
            jugador.Bloqueado = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.6f, 0.2f, 0.35f);
        Gizmos.matrix = Matrix4x4.TRS(transform.position + centro, transform.rotation, Vector3.one);
        Gizmos.DrawCube(Vector3.zero, tamano);
    }
}
