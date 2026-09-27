using System.Threading.Tasks;
using UnityEngine;

public class A_CartaMultiplicaValor : AugmentData
{
    //Por si quiero hacerlo para otras cartas, de momento solo para reyes
    Valor carta = Valor.Rey;
    float multiplo = 1.5f;
    public A_CartaMultiplicaValor()
    {
        this.Name = "x1.5 al valor por " + carta;
        this.Description = ct.Color("x" + multiplo.ToString() + " al valor", "value") +
            " por cada " + carta + " que puntúa en el cante";
        this.Rarity = AugmentRarity.Epic;
    }
    public override async Task PuntuarCarta(CardInstance card, ScoreManager sm, string posicion)
    {
        if (posicion == "cante" && card.CompararValorConOtroValor(carta, sm) == 0)
        {
            int incValue = Mathf.CeilToInt(sm.valorJugada * multiplo) - sm.valorJugada;
            sm.valorJugada += incValue;
            await sm.InvokeValueScore(ParentReference.drag, incValue, true);
        }
    }
}
