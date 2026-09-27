using System.Threading.Tasks;
using UnityEngine;

public class A_PaloUnicoMuestra : AugmentData
{
    bool paloUnico;
    public A_PaloUnicoMuestra()
    {
        this.Name = "Mismo palo = muestra";
        this.Description = "Al jugar un cante con cartas de un único palo, las cartas del cante se consideran de la muestra";
        this.Rarity = AugmentRarity.Rare;
    }

    public override void AntesDeEvaluarCante(ScoreManager sm)
    {
        paloUnico = false;
    }

    public override int CompararPaloConOtroPalo(CardInstance card, Palo otroPalo, bool evaluaCante, ScoreManager sm)
    {
        //Si esta comparacion se invoca al evaluar el cante, entonces ya se que es un socare/las 20
        //Por lo que siempre devuelve true (0) para que se considere un socare real/las 40
        if (evaluaCante)
        {
            paloUnico = true;
            return 0;
        }

        //Ademas, devolvera true en otros contextos (evaluaCante == false) si el otroPalo es la muestra
        //Por ejemplo, si A_PaloValor concede un bonus a la muestra, este aumento deberia permitir dicho bonus
        CardInstance cartaMuestra = sm.muestraSpot.cardList[0];
        if (paloUnico && cartaMuestra.CompararPaloBase(otroPalo))
        {
            return 0;
        }

        return -1;
    }
}
