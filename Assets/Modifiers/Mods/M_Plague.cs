using System.Collections.Generic;
using System.Threading.Tasks;

public class M_Plague : ModifierBase
{
    int valor;
    public M_Plague(ModifierData so) : base(so)
    {
        this.valor = (int)so.numParameters["valor"];
    }
    public override string GetDescription()
    {
        //<+1 valor> por cada carta descartada con este modificador
        return TextUtils.ValueText(valor) + ParseDescriptionString(new List<string>());
    }

    public override async Task EfectoCartaDescartada(ScoreManager sm)
    {
        //No puntua si la mano pierde
        await base.EfectoCartaDescartada(sm);

        int contadorPlaga = sm.discardedCards.FindAll(x =>
            x.GetMod(ModifierType.Alpha).Data.modName == "Plaga").Count;
        //Por defecto, incValor = contadorPlaga
        int incValor = valor * contadorPlaga;
        sm.valorJugada += incValor;
        await sm.InvokeValueScore(ParentReference.drag, incValor, false);
    }
}
