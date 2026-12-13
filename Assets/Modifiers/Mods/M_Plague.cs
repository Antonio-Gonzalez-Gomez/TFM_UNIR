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
        List<string> inputs = new List<string>();
        inputs.Add(TextUtils.ValueText(valor));
        //<+1 valor> por cada carta descartada con este modificador
        return ParseDescriptionString(inputs);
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
