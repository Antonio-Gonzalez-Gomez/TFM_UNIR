using UnityEngine;

public class A_567Cantes : AugmentData
{
    public A_567Cantes()
    {
        this.Name = "5, 6, 7 = Sota, Caballo, Rey";
        this.Description = "Los Cinco, Seis y Siete puntuados cuentan como Sota, Caballo y Rey respectivamente";
        this.Rarity = AugmentRarity.Legendary;
    }

    public override int CompararValorConOtroValor(CardInstance card, Valor otroValor, ScoreManager sm)
    {
        Valor valorBase = card.cartaBase.Valor;
        if (valorBase == Valor.Cinco && otroValor == Valor.Sota) { return 0; }
        if (valorBase == Valor.Seis && otroValor == Valor.Caballo) { return 0; }
        if (valorBase == Valor.Siete && otroValor == Valor.Rey) { return 0; }

        return -1;
    }
}
