using UnityEngine;

// Base para todo lo que el jugador puede usar con la tecla E.
// El objeto necesita un Collider2D con "Is Trigger" activado.
public abstract class Interactuable : MonoBehaviour
{
    public string aviso = "E - Interactuar";

    public abstract void Interactuar(PlayerController2D jugador);
}
