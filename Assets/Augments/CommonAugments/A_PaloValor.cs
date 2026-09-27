using System.Threading.Tasks;
using UnityEngine;

public class A_PaloValor : AugmentData
{
    Palo palo;
    int valor = 4;

    public A_PaloValor(Palo palo)
    {
        this.palo = palo;
        this.Name = "Valor en " + palo;
        this.Description = ct.ValueText(valor) + "al puntuar cartas de " + ct.Color(palo.ToString(), palo.ToString());
        this.Rarity = AugmentRarity.Common;
    }

    public override async Task PuntuarCarta(CardInstance card, ScoreManager sm, string posicion)
    {
        if (card.CompararPaloConOtroPalo(palo, false, sm))
        {
            sm.valorJugada += valor;
            //TODO: en este tipo de casos, el texto deberia de salir del aumento o de la carta (y que el aumento tengo otro efecto visual?)
            await sm.InvokeValueScore(ParentReference.drag, valor, true);
        }
    }
}
