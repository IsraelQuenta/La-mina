using UnityEngine;

public abstract class Interactuable : MonoBehaviour
{
    public string aviso = "E - Interactuar";

    public abstract void Interactuar(PlayerController3D jugador);

    protected virtual void OnValidate()
    {
        Collider collider = GetComponentInChildren<Collider>();
        if (collider == null)
        {
            Debug.LogWarning($"[{name}] Interactuable sin Collider 3D. Agrega uno y activa Is Trigger.", this);
            return;
        }

        if (!collider.isTrigger)
            Debug.LogWarning($"[{name}] El Collider de interaccion deberia tener Is Trigger activado.", this);
    }
}
