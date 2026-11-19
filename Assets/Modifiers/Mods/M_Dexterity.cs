using Unity.VisualScripting;
using UnityEngine;

public class M_Dexterity : ModifierBase
{
    int valor;
    public M_Dexterity(ModifierData so) : base(so)
    {
        this.valor = (int) so.numParameters["valor"];
    }

    public override string GetDescription()
    {
        //<+ 3 valor>
        return TextUtils.ValueText(valor);
    }

    public override async void Activate(ScoreManager sm)
    {
        sm.valorJugada += valor;
        await sm.InvokeValueScore(ParentReference.drag, valor, false);
    }
}
