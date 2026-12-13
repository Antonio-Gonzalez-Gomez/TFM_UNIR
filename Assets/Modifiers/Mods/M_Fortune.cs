using System.Collections.Generic;

public class M_Fortune : ModifierBase
{
    int puntos;
    int valor;
    int bonus;
    Fraction prob;
    public M_Fortune(ModifierData so) : base(so)
    {
        this.puntos = (int)so.numParameters["puntos"];
        this.valor = (int)so.numParameters["valor"];
        this.bonus = (int)so.numParameters["puntos"];
        this.prob = new Fraction(1, (int)so.numParameters["probDen"]);
    }
    public override string GetDescription()
    {
        List<string> inputs = new List<string>();
        inputs.Add(TextUtils.ChanceText(prob.ToString()));
        inputs.Add(TextUtils.ValueText(valor));
        inputs.Add(TextUtils.PointsText(puntos));
        inputs.Add(TextUtils.BonusText(bonus));
        //<1/7 de probabilidad> de <+7 valor>, <+ 77 puntos> o <+ 777 bonus>
        return ParseDescriptionString(inputs);
    }

    public override async void Activate(ScoreManager sm)
    {
        //Son 3 llamadas independientes al RNG
        if (RNG.RandomRange(prob.GetValue()))
        {
            sm.puntosJugada += puntos;
            await sm.InvokePointScore(ParentReference.drag, puntos, false);
        }

        if (RNG.RandomRange(prob.GetValue()))
        {
            sm.valorJugada += valor;
            await sm.InvokeValueScore(ParentReference.drag, valor, false);
        }

        if (RNG.RandomRange(prob.GetValue()))
        {
            sm.bonusJugada += bonus;
            await sm.InvokeBonusScore(ParentReference.drag, bonus, false);
        }
    }
}