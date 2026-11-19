using System.Collections.Generic;
using UnityEngine;

public class M_Polivalence : ModifierBase
{
    public M_Polivalence(ModifierData so) : base(so)
    {

    }

    public override int CompararPaloConCartaCante(CardInstance otraCarta)
    {
        //Siempre es igual al palo de la otra carta
        return 0;
    }

    public override int CompararPaloConOtroPalo(Palo muestra)
    {
        //Siempre es de la muestra al jugar como cante
        return 0;
    }

}
