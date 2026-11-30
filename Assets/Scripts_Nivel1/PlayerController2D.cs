using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 3.5f;

    [Header("Interaccion")]
    public float radioInteraccion = 1.0f;

    [Header("Modelo 3D")]
    public Transform giro;              // hijo que rota segun la direccion
    public float velocidadGiro = 14f;
    public float correccionGiro = 0f;   // si el modelo mira al reves, prueba 180

    Rigidbody2D rb;
    Vector2 entrada;
    Interactuable cercano;
    float anguloObjetivo;
    bool bloqueado;

    public bool Bloqueado { set { bloqueado = value; } }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null) return;

        if (bloqueado)
        {
            entrada = Vector2.zero;
            return;
        }

        float x = (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed ? 1f : 0f)
                - (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed ? 1f : 0f);
        float y = (teclado.wKey.isPressed || teclado.upArrowKey.isPressed ? 1f : 0f)
                - (teclado.sKey.isPressed || teclado.downArrowKey.isPressed ? 1f : 0f);
        entrada = new Vector2(x, y).normalized;

        // Girar el modelo hacia donde camina
        if (entrada.sqrMagnitude > 0.01f)
            anguloObjetivo = Mathf.Atan2(entrada.x, entrada.y) * Mathf.Rad2Deg + correccionGiro;
        if (giro != null)
            giro.localRotation = Quaternion.Slerp(giro.localRotation,
                Quaternion.Euler(0f, anguloObjetivo, 0f), velocidadGiro * Time.deltaTime);

        // Interaccion
        Interactuable nuevo = BuscarCercano();
        if (nuevo != cercano)
        {
            cercano = nuevo;
            HudNivel.Aviso(cercano != null ? cercano.aviso : "");
        }
        if (cercano != null && teclado.eKey.wasPressedThisFrame)
            cercano.Interactuar(this);

        // SOLO PRUEBAS: H quita vida para ver el cambio en tiempo real. Borrar al final.
        if (teclado.hKey.wasPressedThisFrame)
            EstadoJuego.QuitarVida(10);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = entrada * velocidad;
    }

    Interactuable BuscarCercano()
    {
        Interactuable mejor = null;
        float mejorDist = float.MaxValue;
        foreach (var c in Physics2D.OverlapCircleAll(transform.position, radioInteraccion))
        {
            var i = c.GetComponentInParent<Interactuable>();
            if (i == null) continue;
            float d = (c.transform.position - transform.position).sqrMagnitude;
            if (d < mejorDist) { mejorDist = d; mejor = i; }
        }
        return mejor;
    }
}
