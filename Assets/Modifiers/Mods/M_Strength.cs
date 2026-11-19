using UnityEngine;

public class M_Strength : ModifierBase
{
    int puntos;
    public M_Strength(ModifierData so) : base(so)
    {
        this.puntos = (int)so.numParameters["puntos"];
    }

    public override string GetDescription()
    {
        //+ 30 puntos
        return TextUtils.PointsText(puntos);
    }

    public override void AntesDePuntuarCarta(ScoreManager sm, string posicion)
    {
        ParentReference.puntos += puntos;
    }
}
