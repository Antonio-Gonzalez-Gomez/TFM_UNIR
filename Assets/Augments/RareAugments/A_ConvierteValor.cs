using System;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class A_ConvierteValor : AugmentData
{
    //Por si quiero hacerlo para otras cartas, de momento solo para reyes
    Valor valorTransform = Valor.Rey;
    bool ready = false;
    CardInstance cartaTransform;
    public A_ConvierteValor()
    {
        this.Name = "Transforma en " + valorTransform.ToString();
        this.Description = "Tras la primera baza ganada, la primera carta del cante que no sea un rey se transforma en uno";
        this.Rarity = AugmentRarity.Epic;
    }

    //Al puntuar las cartas, se busca la primera carta del cante que cumpla con las restricciones
    public override Task PuntuarCarta(CardInstance card, ScoreManager sm, string posicion)
    {
        if (ready == false &&                                           //Si el aumento aun no esta preparado
            sm.maxHands == sm.remainingHands &&                         //Si esta es la primera baza
            sm.bazaGanada &&                                            //Si esta baza se va a ganar
            posicion == "cante" &&                                      //Si la carta puntua en el cante
            card.CompararValorConOtroValor(valorTransform, sm) != 0)    //Si la carta puntuada NO es un rey
        {
            ready = true;
            cartaTransform = card;
        }
        return Task.CompletedTask;
    }

    public override Task PuntuarCante(Cante cante, ScoreManager sm)
    {
        //Si se ha encontrado una carta para transformar, se realiza la transformacion al puntuar el cante
        if (ready)
        {
            cartaTransform.TransformCard(valorTransform, cartaTransform.cartaBase.Palo);
            ready = false;
        }
        return Task.CompletedTask;
    }
}
