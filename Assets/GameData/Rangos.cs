using System.Collections.Generic;

//Ya que los rangos de las cartas tienen varias propiedades asociadas (puntos, orden de victoria en baza)
//Se opta por usar rangos estáticos para poder acceder a ellos cómodamente en lugar de un enum (que requería de diccionarios adicionales)
//No se ha usado SO porque no se prevee que se modifiquen estos valores y son pocos
public static class Rangos
{
    public static Rango As = new Rango("As", 11, 1);
    public static Rango Tres = new Rango("3", 10, 2);
    public static Rango Rey = new Rango("Rey", 9, 3);
    public static Rango Caballo = new Rango("Caballo", 9, 4);
    public static Rango Sota = new Rango("Sota", 8, 5);
    public static Rango Siete = new Rango("7", 7, 6);
    public static Rango Seis = new Rango("6", 6, 7);
    public static Rango Cinco = new Rango("5", 5, 8);
    public static Rango Cuatro = new Rango("4", 4, 9);
    public static Rango Dos = new Rango("2", 2, 10);

    private static Rango[] array = { As, Dos, Tres, Cuatro, Cinco, Seis, Siete, Sota, Caballo, Rey };
    public static List<Rango> Lista = new List<Rango>(array);
}
