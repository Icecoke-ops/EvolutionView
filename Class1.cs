using System;

public struct Gene
{
    public int R { get; set; }
    public int G { get; set; }
    public int B { get; set; }

    public Gene(int r, int g, int b)
    {
        this.R = r;
        this.G = g;
        this.B = b;
    }
    public static int operator -(Gene g1, Gene g2)
    {
        return Math.Abs(g1.R - g2.R) +
               Math.Abs(g1.G - g2.G) +
               Math.Abs(g1.B - g2.B);
    }
}