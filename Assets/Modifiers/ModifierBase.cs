using NUnit.Framework;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;

public abstract class ModifierBase
{
    //Los datos de los modificadores se guardan en un SO
    public ModifierData Data { get; set; }
    //Para que el modificador tenga acceso a la carta que lo contiene
    public CardInstance ParentReference { get; set; }

    public ModifierBase(ModifierData so)
    {
        this.Data = so;
    }

    //En cada modificador, se espera sobrecargar este método utilizando el método auxiliar de más abajo
    public virtual string GetDescription()
    {
        return Data.descriptionString;
    }

    //La descripción es dinámica al depender de variables
    //Este método intercala dichos valores y strings formateados
    //El texto a sustituir <es denotado así> en los datos del SO
    protected string ParseDescriptionString(List<string> inputValues)
    {
        string res = string.Empty;
        var splits = Regex.Split(Data.descriptionString, TextUtils.DescriptionRegex);
        //Se asume que los valores a formatear estan intercalados en el string original
        //texto <valor> texto <valor> texto
        //TODO: revisar este metodo en caso de que esto no se cumpla
        for (int i = 0; i <= inputValues.Count; i++)
        {
            res += splits[i];
            res += inputValues[i];
        }
        res += splits[inputValues.Count];

        return res;
    }

    //Para aquellos modificadores que solo funcionen con ciertos tipos de cartas
    public virtual bool ModificadorAplicable(CardInstance card)
    {
        return true;
    }
    public virtual int CompararContraCartaRival(CardInstance rival, Palo paloMuestra)
    {
        //-1 indica que la función no está definida
        return -1;
    }

    public virtual int CompararPaloConCartaCante(CardInstance card)
    {
        //-1 indica que la función no está definida
        return -1;
    }

    public virtual int CompararPaloConOtroPalo(Palo palo)
    {
        //-1 indica que la función no está definida
        return -1;
    }


    public virtual int CompararValorConOtroValor(Valor otroValor)
    {
        //-1 indica que la función no está definida
        return -1;
    }

    public virtual void AntesDeEvaluarCante(ScoreManager sm)
    {

    }

    public virtual void AntesDePuntuarCarta(ScoreManager sm, string posicion)
    {

    }

    public virtual void DespuesDePuntuarCarta(ScoreManager sm)
    {

    }

    public virtual void Activate(ScoreManager sm)
    {

    }

    public virtual void PuntuarCarta(ScoreManager sm, string posicion)
    {
        //Por defecto, los modificadores puntuan en cualquier situacion donde la carta original puntue
        switch (posicion)
        {
            case "baza":
                Activate(sm);
                break;

            case "cante":
                Activate(sm);
                break;

            case "rival":
                Activate(sm);
                break;

            default:
                break;
        }
    }

    public virtual async Task EfectoCartaMano(ScoreManager sm)
    {
        await Task.CompletedTask;
    }

    public virtual async Task EfectoCartaDescartada(ScoreManager sm)
    {
        //Si la baza no se gana, no se deberia de puntuar por defecto
        if (!sm.bazaGanada)
            return;

        await Task.CompletedTask;
    }
}
