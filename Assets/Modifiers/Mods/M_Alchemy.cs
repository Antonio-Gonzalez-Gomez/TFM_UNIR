using System.Collections.Generic;
using UnityEngine;

public class M_Alchemy : ModifierBase
{
    Fraction valueRate;
    int valor;
    public M_Alchemy(ModifierData so) : base(so)
    {
        this.valueRate = new Fraction((int)so.numParameters["rateNum"], (int)so.numParameters["rateDen"]);
    }

    //TODO: para hacer que la descripcion se adapte bien, hay que hacer que los puntos de la carta sean fijos entre rondas
    //Y que los mods aumenten los puntos al ser añadidos a la carta (no al inicio de cada ronda)
    //(no hay ningun mod con puntos variables de momento, en tal caso se sumarian/restarian conforme sea necesario)
    private void UpdateValue()
    {
        valor = Mathf.CeilToInt(ParentReference.puntos * valueRate.GetValue());
    }

    public override string GetDescription()
    {
        List<string> inputs = new List<string>();
        UpdateValue();
        inputs.Add(valueRate.ToString());
        inputs.Add(TextUtils.AddColorTag("puntos", TextUtils.Points));
        inputs.Add(TextUtils.ValueText(valor));
        //Convierte {1/4} de los {puntos} de esta carta en {+X valor} al puntuar
        return ParseDescriptionString(inputs);
    }

    public override bool ModificadorAplicable(CardInstance card)
    {
        return card.cartaBase.Rango == Rangos.As || card.cartaBase.Rango == Rangos.Tres;
    }

    public override void AntesDePuntuarCarta(ScoreManager sm, string posicion)
    {
        //Es necesario actualizar este valor ya que los puntos pueden variar al añadir o eliminar modificadores a la carta
        UpdateValue();
        ParentReference.puntos = 0;
    }

    public override async void Activate(ScoreManager sm)
    {
        sm.valorJugada += valor;
        await sm.InvokeValueScore(ParentReference.drag, valor, false);
    }



}
