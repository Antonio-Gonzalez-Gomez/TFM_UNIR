using System.Collections.Generic;
using UnityEngine;

public class M_Clone : ModifierBase
{
    public M_Clone(ModifierData so) : base(so)
    {

    }

    public override bool ModificadorAplicable(CardInstance card)
    {
        return card.cartaBase.EsCartaFigura();
    }

    public override void PuntuarCarta(ScoreManager sm, string posicion)
    {
        if (posicion == "cante")
        {
            int currentCardIndex = sm.scoringCards.IndexOf(ParentReference);
            //Si no es la última carta del cante
            if (sm.scoringCards.Count > currentCardIndex + 1) 
            {
                CardInstance nextCard = sm.scoringCards[currentCardIndex + 1];
                nextCard.replay++;
            }
        }
    }

}
