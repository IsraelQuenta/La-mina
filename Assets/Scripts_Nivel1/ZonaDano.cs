using UnityEngine;

public class ZonaDano : MonoBehaviour
{
    [Header("Dano")]
    public string nombreDano = "Gas toxico";
    public int danoPorGolpe = 10;
    public float intervalo = 0.8f;
    public bool activa = true;

    [Header("Area de deteccion")]
    public Vector3 centro = Vector3.zero;
    public Vector3 tamano = new Vector3(2f, 1.8f, 2f);
    public LayerMask capaJugador = ~0;

    float siguienteDano;

    void OnEnable()
    {
        siguienteDano = 0f;
    }

    void Update()
    {
        if (!activa || EstadoJuego.vida <= 0) return;
        if (Time.time < siguienteDano) return;

        siguienteDano = Time.time + Mathf.Max(0.1f, intervalo);

        Collider[] detectados = Physics.OverlapBox(
            transform.position + centro,
            tamano * 0.5f,
            transform.rotation,
            capaJugador,
            QueryTriggerInteraction.Ignore);

        foreach (Collider detectado in detectados)
        {
            PlayerController3D jugador = detectado.GetComponentInParent<PlayerController3D>();
            if (jugador == null) continue;

            EstadoJuego.QuitarVida(danoPorGolpe);
            HudNivel.Danio(nombreDano + " -" + danoPorGolpe + " vida");
            break;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.25f, 1f, 0.35f, 0.3f);
        Gizmos.matrix = Matrix4x4.TRS(transform.position + centro, transform.rotation, Vector3.one);
        Gizmos.DrawCube(Vector3.zero, tamano);
    }
}
