using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class M_Bastion : ModifierBase
{
    int bonus;
    int bonusInc;
    public M_Bastion(ModifierData so) : base(so)
    {
        this.bonus = (int)so.numParameters["bonus"];
        this.bonusInc = (int)so.numParameters["bonusInc"];
    }

    public override string GetDescription()
    {
        List<string> inputs = new List<string>();
        inputs.Add(TextUtils.BonusText(bonus));
        inputs.Add(TextUtils.AddColorTag(bonusInc.ToString(), TextUtils.Bonus));
        //<+40 bonus> al ganar la baza con esta carta en mano, incrementa en <40> cada vez consecutiva que se active
        return ParseDescriptionString(inputs);
    }

    private void ResetMod()
    {
        //TODO: Algun efectillo
        Debug.Log("Bastion reset!");
        bonus = 0;
    }
    public override void PuntuarCarta(ScoreManager sm, string posicion)
    {
        switch (posicion)
        {
            case "baza":
                ResetMod();
                break;

            case "cante":
                ResetMod();
                break;

            default:
                break;
        }
    }

    public override async Task EfectoCartaDescartada(ScoreManager sm)
    {
        ResetMod();
        await Task.CompletedTask;
    }

    public override async Task EfectoCartaMano(ScoreManager sm)
    {
        sm.bonusJugada += bonus;
        await sm.InvokeBonusScore(ParentReference.drag, bonus, false);

        bonus += bonusInc;
    }
}
