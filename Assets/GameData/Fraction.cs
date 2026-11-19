using UnityEngine;


public class Fraction
{
    private int numerator;
    private int denominator;
    private float value;

    public Fraction(int numerator, int denominator)
    {
        this.numerator = numerator;
        this.denominator = denominator;
        value = (float)numerator / denominator;
    }

    public float GetValue()
    {
        return value;
    }

    public override string ToString()
    {
        return numerator.ToString() + "/" + denominator.ToString();
    }
}
