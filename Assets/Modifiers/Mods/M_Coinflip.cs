using System.Collections.Generic;
using UnityEngine;

public class M_Coinflip : ModifierBase
{
    int mult;
    Fraction prob;

    public M_Coinflip(ModifierData so) : base(so)
    {
        this.mult = (int) so.numParameters["mult"];
        this.prob = new Fraction(1, (int)so.numParameters["probDen"]);
    }

    public override string GetDescription()
    {
        List<string> inputs = new List<string>();
        inputs.Add(TextUtils.ValueMultText(mult));
        inputs.Add(TextUtils.ChanceText(prob.ToString()));
        //<x2 al valor> al puntuar, pero con un <1/2 de probabilidad> de no puntuar la carta
        return ParseDescriptionString(inputs);
    }

    public override async void Activate(ScoreManager sm)
    {
        int valor = mult * sm.valorJugada;
        int valorInc = sm.valorJugada - valor;
        sm.valorJugada = valor;
        await sm.InvokeValueScore(ParentReference.drag, valorInc, false);
    }

    public override void AntesDePuntuarCarta(ScoreManager sm, string posicion)
    {
        if (RNG.RandomRange(prob.GetValue()))
        {
            //Esto evita que la carta puntue directamente
            ParentReference.replay = -9999;
        }
    }
}
