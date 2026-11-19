
public class M_Encore : ModifierBase
{
    public M_Encore(ModifierData so) : base(so)
    {

    }

    public override bool ModificadorAplicable(CardInstance card)
    {
        return card.cartaBase.EsCartaFigura();
    }

    public override void AntesDePuntuarCarta(ScoreManager sm, string posicion)
    {
        if (posicion == "cante")
            ParentReference.replay++;
    }
}
