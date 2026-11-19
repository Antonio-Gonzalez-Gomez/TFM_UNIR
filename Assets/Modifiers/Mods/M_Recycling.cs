using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class M_Recycling : ModifierBase
{
    int recycleCounter;
    public M_Recycling(ModifierData so) : base(so)
    {
        this.recycleCounter = (int)so.numParameters["counter"];
    }

    public override string GetDescription()
    {
        List<string> inputs = new List<string>();
        inputs.Add(recycleCounter.ToString());
        //Elimina esta carta del mazo al ser descartada <5> veces;
        return ParseDescriptionString(inputs);
    }

    public override async Task EfectoCartaDescartada(ScoreManager sm)
    {
        recycleCounter--;
        if (recycleCounter == 0)
        {
            ParentReference.DestroyCard();
        }
        await Task.CompletedTask;
    }
}
