using System.Collections.Generic;
using UnityEngine;

public class M_Counter : ModifierBase
{
    bool contraActivada = false;
    int puntos;
    public M_Counter(ModifierData so) : base(so)
    {
        this.puntos = (int)so.numParameters["puntos"];
    }

    public override string GetDescription()
    {
        List<string> inputs = new List<string>();
        inputs.Add(TextUtils.PointsText(puntos));
        //Si la carta rival es un As o 3, esta carta gana la baza y puntúa <+31 puntos>
        return ParseDescriptionString(inputs);
    }

    public override bool ModificadorAplicable(CardInstance card)
    {
        return card.cartaBase.Rango == Rangos.Dos || card.cartaBase.Rango == Rangos.Cuatro;
    }

    public override int CompararContraCartaRival(CardInstance rival, Palo paloMuestra)
    {
        if (rival.cartaBase.Rango == Rangos.As || rival.cartaBase.Rango == Rangos.Tres)
        {
            contraActivada = true;
            //0 == ganar la baza
            return 0;
        }

        contraActivada = false;
        return -1;
    }

    public override void AntesDePuntuarCarta(ScoreManager sm, string posicion)
    {
        //Puede ocurrir que el bool quede a true y luego la carta puntúe en otro lado (carta del rival)
        if (contraActivada && sm.bazaSpot.cardList.Contains(ParentReference))
            ParentReference.puntos += puntos;
    }

}
