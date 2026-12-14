using System;
using System.Threading.Tasks;
using UnityEngine;

public class M_Relief : ModifierBase
{
    public M_Relief(ModifierData so) : base(so)
    {

    }
    public override bool ModificadorAplicable(CardInstance card)
    {
        return card.cartaBase.Rango == Rangos.Siete;
    }

    public override async Task EfectoCartaDescartada(ScoreManager sm)
    {
        CardInstance muestra = sm.muestraSpot.cardList[0];
        sm.muestraSpot.ClearSpot();
        //Añade la carta de la muestra a la mano
        sm.deckManager.InitDrawnCard(sm.manoSpot, muestra);
        //Evita que la carta se descarte
        sm.canteSpot.RemoveCard(ParentReference);
        sm.discardedCards.Remove(ParentReference);
        //Y se añade al spot de la muestra
        sm.muestraSpot.AddCard(ParentReference);

        await Task.CompletedTask;
    }
}
