public static class TextUtils
{
    //Permite separar strings con texto insertados entre <>
    public static string DescriptionRegex = "<[^>]*>";
    //Etiquetas de color para los TMP
    public static string Negro = "<color=#000000>";
    public static string End = "</color>";
    //Modifier tiers
    public static string Alpha = "<color=#9c1cbf>";
    public static string Beta = "<color=#bf7f1c>";
    public static string Gamma = "<color=#1cbf7f>";
    //Puntuación
    public static string Points = "<color=#9e193f>";
    public static string Value = "<color=#1c199e>";
    public static string Bonus = "<color=#5d196e>";
    public static string Chance = "<color=#4f6e19>";
    //Palos
    public static string Oros = "<color=#d7ba13>";
    public static string Copas = "<color=#f31b1b>";
    public static string Espadas = "<color=#68b1d3>";
    public static string Bastos = "<color=#497d3e>";

    public static string AddColorTag(string text, string tag)
    {
        return tag + text + End;
    }
    public static string PointsText(int points)
    {
        return Points + "+" + points.ToString() + " puntos" + End;
    }

    public static string ValueText(int value)
    {
        return Value + "+" + value.ToString() + " valor" + End;
    }

    public static string ValueMultText(int value)
    {
        return Value + "x" + value.ToString() + " al valor" + End;
    }

    public static string BonusText(int value)
    {
        return Bonus + "+" + value.ToString() + " bonus" + End;
    }

    public static string ChanceText(string chance)
    {
        return Chance + chance + " de probabilidad </color>" + End;
    }
}
