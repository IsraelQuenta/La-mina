using UnityEngine;

public enum TipoRecogible { Bidon, Coca, Alcohol, Cigarros, Bateria, Plata }

public class Recogible : Interactuable
{
    public TipoRecogible tipo;

    bool recogido;

    public override void Interactuar(PlayerController3D jugador)
    {
        if (recogido) return;
        recogido = true;

        switch (tipo)
        {
            case TipoRecogible.Bidon:
                EstadoJuego.tieneBidon = true;
                HudNivel.Mensaje("Recogiste un bidon de combustible.");
                break;
            case TipoRecogible.Coca:
                EstadoJuego.coca++;
                HudNivel.Mensaje("Recogiste hojas de coca.");
                break;
            case TipoRecogible.Alcohol:
                EstadoJuego.alcohol++;
                HudNivel.Mensaje("Recogiste alcohol de 96 grados.");
                break;
            case TipoRecogible.Cigarros:
                EstadoJuego.cigarros++;
                HudNivel.Mensaje("Recogiste cigarros.");
                break;
            case TipoRecogible.Bateria:
                EstadoJuego.bateria = Mathf.Min(EstadoJuego.BateriaMaxima, EstadoJuego.bateria + 35f);
                HudNivel.Bateria(EstadoJuego.bateria);
                HudNivel.Mensaje("Recogiste una bateria. La linterna recupero carga.");
                break;
            case TipoRecogible.Plata:
                EstadoJuego.tomoPlata = true;
                HudNivel.Mensaje("Recogiste la placa de plata del Tio.");
                break;
        }

        HudNivel.Aviso("");
        Destroy(gameObject);
    }
}
