using UnityEngine;

[CreateAssetMenu]
public class CardData : ScriptableObject
{
    public Rango Rango { get; set; }
    public Palo Palo { get; set; }
    public int Puntos { get; set; }

    public bool EsCartaFigura()
    {
        return Rango == Rangos.Sota || Rango == Rangos.Caballo || Rango == Rangos.Rey;
    }

    public string StringNombre()
    {
        //As de Oros
        return Rango + " de " + Palo;
    }

    public string StringPuntos()
    {
        //+ 11 puntos
        return "+" + Puntos.ToString() + " puntos";
    }
    public override string ToString()
    {
        //As de Oros (+ 11 puntos)
        return StringNombre() + " (" + StringPuntos() + ")";
    }

}
