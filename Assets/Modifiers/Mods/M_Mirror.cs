using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class M_Mirror : ModifierBase
{
    Rango valorOrigen;
    Palo paloOrigen;
    public M_Mirror(ModifierData so) : base(so)
    {

    }

    public override bool ModificadorAplicable(CardInstance card)
    {
        return card.cartaBase.Rango == Rangos.Cinco;
    }

    public override void AntesDeEvaluarCante(ScoreManager sm)
    {
        valorOrigen = ParentReference.cartaBase.Rango;
        paloOrigen = ParentReference.cartaBase.Palo;
        int currentCardIndex = sm.canteSpot.cardList.IndexOf(ParentReference);
        //Si hay carta a la izquierda, se copia su palo/valor
        if (currentCardIndex != 0)
        {
            CardData leftCard = sm.canteSpot.cardList[--currentCardIndex].cartaBase;
            ParentReference.TransformCard(leftCard.Rango, leftCard.Palo);
        }

    }

    public override void DespuesDePuntuarCarta(ScoreManager sm)
    {
        ParentReference.TransformCard(valorOrigen, paloOrigen);
    }

}
