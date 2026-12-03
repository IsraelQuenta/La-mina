using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class CamaraTopDown : MonoBehaviour
{
    public Transform objetivo;
    public Vector3 desplazamiento = new Vector3(0f, 10.5f, -7.5f);
    public Vector3 puntoMiradaOffset = new Vector3(0f, 0.7f, 0f);
    public float suavizado = 7f;
    public bool mirarAlObjetivo = true;

    void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 destino = objetivo.position + desplazamiento;

        if (suavizado <= 0f)
            transform.position = destino;
        else
            transform.position = Vector3.Lerp(
                transform.position, destino, 1f - Mathf.Exp(-suavizado * Time.deltaTime));

        if (!mirarAlObjetivo) return;

        Vector3 puntoMirada = objetivo.position + puntoMiradaOffset;
        Vector3 direccion = puntoMirada - transform.position;
        if (direccion.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direccion, Vector3.up);
    }
}
