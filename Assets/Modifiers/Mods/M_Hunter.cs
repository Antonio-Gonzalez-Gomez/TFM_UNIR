using System.Collections.Generic;
using UnityEngine;

public class M_Hunter : ModifierBase
{
    int valor;
    int incValor;
    public M_Hunter(ModifierData so) : base(so)
    {
        this.valor = (int)so.numParameters["valor"];
        this.incValor = (int)so.numParameters["incValor"];
    }

    public override string GetDescription()
    {
        List<string> inputs = new List<string>();
        inputs.Add(TextUtils.ValueText(valor));
        inputs.Add(TextUtils.AddColorTag(incValor.ToString(), TextUtils.Value));
        //<+1 valor> al ganar la baza con esta carta, incrementa en <1> cada vez que se active
        return ParseDescriptionString(inputs);
    }

    public override async void PuntuarCarta(ScoreManager sm, string posicion)
    {
        switch (posicion)
        {
            case "baza":
                sm.valorJugada += valor;
                await sm.InvokeValueScore(ParentReference.drag, valor, false);
                valor += incValor;
                break;

            default:
                break;
        }
    }
}
