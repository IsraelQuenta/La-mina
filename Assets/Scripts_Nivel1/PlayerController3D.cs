using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController3D : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadAvance = 2.4f;
    public float velocidadRetroceso = 1.6f;
    public float velocidadGiro = 140f;
    public float gravedad = -24f;
    public float velocidadMaximaCaida = 40f;

    [Header("Salto")]
    public float alturaSalto = 1.7f;
    public float tiempoCoyote = 0.12f;
    public float bufferSalto = 0.12f;

    [Header("Interaccion 3D")]
    public float radioInteraccion = 1.2f;
    public float alturaInteraccion = 0.9f;
    public LayerMask capaInteraccion = ~0;

    [Header("Modelo")]
    public Transform giro;
    public float correccionGiro;

    CharacterController controlador;
    Interactuable cercano;
    float velocidadVertical;
    float ultimoSuelo = -999f;
    float ultimoSalto = -999f;
    bool bloqueado;

    public bool Bloqueado
    {
        get => bloqueado;
        set
        {
            if (bloqueado == value) return;
            bloqueado = value;

            if (bloqueado)
            {
                cercano = null;
                HudNivel.Aviso("");
            }
        }
    }

    void Awake()
    {
        controlador = GetComponent<CharacterController>();

        if (giro != null)
            giro.localRotation = Quaternion.Euler(0f, correccionGiro, 0f);
    }

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null || bloqueado) return;

        bool enSuelo = controlador.isGrounded;
        if (enSuelo)
            ultimoSuelo = Time.time;

        if (teclado.spaceKey.wasPressedThisFrame)
            ultimoSalto = Time.time;

        float giroEntrada = (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed ? 1f : 0f)
                          - (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed ? 1f : 0f);

        float avanceEntrada = (teclado.wKey.isPressed || teclado.upArrowKey.isPressed ? 1f : 0f)
                            - (teclado.sKey.isPressed || teclado.downArrowKey.isPressed ? 1f : 0f);

        if (Mathf.Abs(giroEntrada) > 0.01f)
            transform.Rotate(0f, giroEntrada * velocidadGiro * Time.deltaTime, 0f, Space.World);

        float velocidad = avanceEntrada >= 0f
            ? avanceEntrada * velocidadAvance
            : avanceEntrada * velocidadRetroceso;

        Vector3 movimiento = transform.forward * velocidad;

        bool saltoSolicitado = Time.time - ultimoSalto <= bufferSalto
                            && Time.time - ultimoSuelo <= tiempoCoyote
                            && velocidadVertical <= 0.1f;

        if (saltoSolicitado)
        {
            velocidadVertical = Mathf.Sqrt(2f * Mathf.Abs(gravedad) * Mathf.Max(0.1f, alturaSalto));
            ultimoSalto = -999f;
            ultimoSuelo = -999f;
        }
        else if (enSuelo && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }
        else
        {
            velocidadVertical = Mathf.Max(
                velocidadVertical + gravedad * Time.deltaTime,
                -velocidadMaximaCaida);
        }

        movimiento.y = velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);

        Interactuable nuevo = BuscarCercano();
        if (nuevo != cercano)
        {
            cercano = nuevo;
            HudNivel.Aviso(cercano != null ? cercano.aviso : "");
        }

        if (cercano != null && teclado.eKey.wasPressedThisFrame)
            cercano.Interactuar(this);
    }

    Interactuable BuscarCercano()
    {
        Vector3 centro = transform.position + Vector3.up * alturaInteraccion;
        Collider[] colliders = Physics.OverlapSphere(
            centro, radioInteraccion, capaInteraccion, QueryTriggerInteraction.Collide);

        Interactuable mejor = null;
        float mejorDistancia = float.MaxValue;

        foreach (Collider collider in colliders)
        {
            Interactuable interactuable = collider.GetComponentInParent<Interactuable>();
            if (interactuable == null) continue;

            float distancia = (interactuable.transform.position - transform.position).sqrMagnitude;
            if (distancia < mejorDistancia)
            {
                mejorDistancia = distancia;
                mejor = interactuable;
            }
        }

        return mejor;
    }
}
