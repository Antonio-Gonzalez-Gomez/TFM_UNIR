using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class M_Solitude : ModifierBase
{
    int bonus;
    public M_Solitude(ModifierData so) : base(so)
    {
        this.bonus = (int)so.numParameters["bonus"];
    }

    public override string GetDescription()
    {
        List<string> inputs = new List<string>();
        inputs.Add(TextUtils.BonusText(bonus));
        //No puede formar cantes, <+150 bonus> al descartar
        return ParseDescriptionString(inputs);
    }
    public override bool ModificadorAplicable(CardInstance card)
    {
        return card.cartaBase.EsCartaFigura();
    }
    public override int CompararRangoConOtroRango(Rango otroValor)
    {
        //Siempre es distinta a las sotas, caballos y reyes, impidiendo que forme cantes
        if (otroValor == Rangos.Sota || otroValor == Rangos.Caballo || otroValor == Rangos.Rey) { return 1; }

        return -1;
    }

    public override async Task EfectoCartaDescartada(ScoreManager sm)
    {
        //No puntua si pierde
        await base.EfectoCartaDescartada(sm);

        sm.bonusJugada += bonus;
        await sm.InvokeBonusScore(ParentReference.drag, bonus, false);
    }
}
