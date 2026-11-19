using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class CardInstance : MonoBehaviour
{
    public CardData cartaBase;

    private List<ModifierBase> modifiers;
    private SpriteRenderer spriteRenderer;
    public DragController drag;

    private SpriteRenderer alphaModSprite;
    private SpriteRenderer betaModSprite;
    private SpriteRenderer gammaModSprite;
    //Indice del sprite con el reverso de las cartas
    private const int reversoIndex = 41;
    //Estos valores son dinámicos (se espera que los modificadores/aumentos los modifiquen)
    //Número de veces que la carta es puntuada
    public int replay = 1;
    //Puntos de la carta
    public int puntos = 0;

    private void Awake()
    {
        modifiers = new List<ModifierBase>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        drag = GetComponent<DragController>();

        SpriteRenderer[] modSprites = GetComponentsInChildren<SpriteRenderer>();
        alphaModSprite = modSprites.First(x => x.name == "ModAlphaSprite");
        betaModSprite = modSprites.First(x => x.name == "ModBetaSprite");
        gammaModSprite = modSprites.First(x => x.name == "ModGammaSprite");
    }

    //Inicializa la carta con el sprite del reverso (para que quede sobre el mazo)
    public void InitCard(CardData cartaBase)
    {
        this.cartaBase = cartaBase;
        puntos = cartaBase.Puntos;
        //Le da la "vuelta" a la carta al quedar inicializada en el mazo de robo
        //Al robar la carta, se llama a UpdateSprite para obtener el sprite de verdad
        spriteRenderer.sprite = SpriteSelector.GetSpriteByIndex(reversoIndex);
    }



    //Actualiza la carta al sprite correspondiente
    public void UpdateSprite()
    {
        //Al convertir los datos de la carta a int, se obtiene la ordenacion del enum
        //Oros -> 0, Copas -> 1, As -> 0, Sota -> 7, etc
        int spriteIndex = (int)cartaBase.Palo * 10 + (int)cartaBase.Valor;
        spriteRenderer.sprite = SpriteSelector.GetSpriteByIndex(spriteIndex);

        //Se actualizan los sprites de los modificadores
        alphaModSprite.sprite = TryGetModSprite(ModifierType.Alpha);
        betaModSprite.sprite = TryGetModSprite(ModifierType.Beta);
        gammaModSprite.sprite = TryGetModSprite(ModifierType.Gamma);
    }

    private Sprite TryGetModSprite(ModifierType type)
    {
        ModifierBase mod = GetMod(type);
        //Si no hay mod de ese tipo, no habra sprite
        if (mod == null)
            return null;
        
        return SpriteSelector.GetModSpriteByIndex(mod.Data.index);
    }

    public ModifierBase GetMod(ModifierType type)
    {
        try
        {
            return modifiers.Find(x => x.Data.type == type);
        }
        catch(NullReferenceException)
        {
            return null;
        }
    }

    //Añade un modificador, sustituyendo el anterior del mismo tipo
    public void AddModifier(ModifierBase mod)
    {
        ModifierBase alphaMod = mod.Data.type == ModifierType.Alpha ? mod : GetMod(ModifierType.Alpha);
        ModifierBase betaMod = mod.Data.type == ModifierType.Beta ? mod : GetMod(ModifierType.Beta);
        ModifierBase gammaMod = mod.Data.type == ModifierType.Gamma ? mod : GetMod(ModifierType.Gamma);

        //Es necesario rehacer la lista de modificadores para que guarden el orden correcto
        modifiers = new List<ModifierBase>();
        if (alphaMod != null && alphaMod.ModificadorAplicable(this))
        {
            alphaMod.ParentReference = this;
            modifiers.Add(alphaMod);
        }
        if (betaMod != null && betaMod.ModificadorAplicable(this))
        {
            betaMod.ParentReference = this;
            modifiers.Add(betaMod);
        }
        if (gammaMod != null && gammaMod.ModificadorAplicable(this))
        {
            gammaMod.ParentReference = this;
            modifiers.Add(gammaMod);
        }
        //Se actualizan los sprites de la carta
        UpdateSprite();
    }
    //Funcion que cambia el palo/valor de esta carta pero no sus modificadores
    public void TransformCard(Valor newValor, Palo newPalo)
    {
        //Se actualizan los puntos para tener en cuenta el nuevo valor de la carta
        this.puntos -= cartaBase.Puntos;

        int puntosBase = PuntuacionesCartas.cardPoints[newValor];
        cartaBase.Valor = newValor;
        cartaBase.Palo = newPalo;
        cartaBase.Puntos = puntosBase;

        this.puntos += cartaBase.Puntos;
        //Algun efectillo
        UpdateSprite();
    }

    public void DestroyCard()
    {
        //TODO: es necesario borrar de los spots y demas listas de DeckManager/ScoreManager?

        Destroy(this);
    }

    //Método base que compara dos palos
    public bool CompararPaloBase(Palo otroPalo)
    {
        if (this.cartaBase.Palo == otroPalo)
            return true;

        return false;
    }

    //Para inyectar dependencias con modificadores/aumentos
    //De momento, este metodo solo se usa en la evaluacion del cante
    public bool CompararPaloConCarta(CardInstance otraCarta)
    {
        //Se usa un int para comprobar si algun mod modifica el valor
        int result = -1;

        //Solo los mods beta (M_Polivalence) afectan al palo en este caso
        ModifierBase betaMod = GetMod(ModifierType.Beta);
        if (betaMod != null)
            result = betaMod.CompararPaloConCartaCante(otraCarta);

        //Se comprueba el modificador de la otra carta
        if (result == -1)
        {
            ModifierBase otroMod = otraCarta.GetMod(ModifierType.Beta);
            if (otroMod != null)
                result = otroMod.CompararPaloConCartaCante(this);
        }

        //Si sigue valiendo -1, entonces ambos mods no afectan al palo
        if (result == -1)
            result = CompararPaloBase(otraCarta.cartaBase.Palo) ? 0 : 1;

        return result == 0 ? true : false;
    }

    //Para inyectar dependencias con modificadores/aumentos
    public bool CompararPaloConOtroPalo(Palo otroPalo, bool evaluaCante, ScoreManager sm)
    {
        //Se usa un int para comprobar si algun mod modifica el valor
        int result = -1;

        //Solo los mods beta (M_Polivalence) afectan al palo en este caso
        ModifierBase betaMod = GetMod(ModifierType.Beta);
        if (betaMod != null)
            result = betaMod.CompararPaloConOtroPalo(otroPalo);

        //Si sigue valiendo -1, entonces reviso los aumentos
        if (result == -1)
        {
            foreach(AugmentInstance ai in sm.augmentSpot.augmentList)
            {
                //Se asume que solo puede haber un aumento que afecte en este caso
                //En caso de que haya varios, se debera decidir si todos tienen efecto o solo el primero (como en este caso)
                AugmentData aug = ai.data;
                result = aug.CompararPaloConOtroPalo(this, otroPalo, evaluaCante, sm);
                if (result != -1) { break; }
            }
        }

        //Si sigue valiendo -1, entonces el ni el mod ni los aumentos modifican el palo
        if (result == -1)
        result = CompararPaloBase(otroPalo) ? 0 : 1;

        return result == 0 ? true : false;
    }

    //Método base que compara y devuelve un entero en función del valor de ambas
    //0: el valor de ambas es equivalente
    //1: esta carta es superior
    //2: la otra carta es superior
    public int CompararValorBase(Valor otroValor)
    {
        //Este diccionario ordena las cartas en funcion de su poder (As = 1, 3 = 2, Rey = 3, etc)
        PuntuacionesCartas.cardWinOrder.TryGetValue(this.cartaBase.Valor, out int playerOrder);
        PuntuacionesCartas.cardWinOrder.TryGetValue(otroValor, out int rivalOrder);
        if (playerOrder == rivalOrder)
        {
            return 0;
        }
        else if (playerOrder > rivalOrder)
            return 2;
        else
            return 1;
    }

    /// En caso de que haya modificadores de distintos tipo que afecten al valor de la carta,
    /// seria posible recorrer la lista y buscar la primera ocurrencia de valor distinto a -1.
    /// Esto daría prioridad a los modificadores Alpha (o los Gamma si se recorre al revés) sobre dichos efectos.
    /// Intentar que varios modificadores afecten al valor de forma simultánea es posible pero
    /// requeriría refactorizar todo al respecto para que los modificadores no se fijen en la carta base.

    public int CompararValorConOtroValor(Valor otroValor, ScoreManager sm)
    {
        int result = -1;

        //Solo los modificadores alpha (M_Solitude) afectan al valor en este caso
        ModifierBase alphaMod = GetMod(ModifierType.Alpha);
        if (alphaMod != null)
            result = alphaMod.CompararValorConOtroValor(otroValor);

        foreach (AugmentInstance ai in sm.augmentSpot.augmentList)
        {
            AugmentData aug = ai.data;
            result = aug.CompararValorConOtroValor(this, otroValor, sm);
            if (result != -1) { break; }
        }

        //Si sigue valiendo -1, entonces el ni el mod ni los aumentos modifican el valor
        if (result == -1)
            result = this.CompararValorBase(otroValor);

        return result;
    }

    //Método que añade a la puntuación del cante los puntos de la carta
    //Además de invocar a los modificadores/aumentos correspondientes
    //Y mandar el evento correspondiente de UI
    public async Task PuntuarCarta(ScoreManager sm, String posicion)
    {
        //Se actualiza el valor de replay u otros efectos previos a la puntuacion
        foreach (ModifierBase mod in modifiers)
            mod.AntesDePuntuarCarta(sm, posicion);

        for (int i = 0; i < replay; i++)
        {
            sm.puntosJugada += this.puntos;
            await sm.InvokePointScore(this.drag, this.puntos, false);

            foreach (ModifierBase mod in modifiers)
                mod.PuntuarCarta(sm, posicion);

            foreach (AugmentInstance aug in sm.augmentSpot.augmentList)
            {
                await aug.data.PuntuarCarta(this, sm, posicion);
            }
        }

        foreach (ModifierBase mod in modifiers)
            mod.DespuesDePuntuarCarta(sm);

        //Se resetea al final para evitar que efectos anteriores al puntuaje de esta carta interfieran
        puntos = cartaBase.Puntos;
        replay = 1;
    }

    public async Task EfectoCartaMano(ScoreManager sm)
    {
        //Por defecto, las cartas en mano no puntuan

        foreach (ModifierBase mod in modifiers)
            await mod.EfectoCartaMano(sm);
    }

    public async Task EfectoCartaDescartada(ScoreManager sm)
    {
        //Las cartas descartadas tampoco puntúan

        foreach (ModifierBase mod in modifiers)
            await mod.EfectoCartaDescartada(sm);

        foreach (AugmentInstance aug in sm.augmentSpot.augmentList)
            aug.data.EfectoCartaDescartada(this, sm);
    }
}
