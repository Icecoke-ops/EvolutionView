using OpenCvSharp;
using System;

class Utils
{
    private static Random random = new Random();
    public static int RandomInt(int min, int max)
    {
        return random.Next(min, max + 1);
    }
    public static int NextGaussian(double mean, double stdDev, int min, int max)
    {
        double u1 = 1.0 - random.NextDouble();
        double u2 = 1.0 - random.NextDouble();
        double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);

        double randNormal = mean + stdDev * randStdNormal;

        int res = (int)Math.Round(randNormal);
        res = res < min ? min : res;
        res = res > max ? max : res;
        return res;
    }

    public static Mat CreateBlackImage(int width, int height)
    {
        return Mat.Zeros(height, width, MatType.CV_8UC3);
    }
    public static void DrawRectangle(Mat frame, int x, int y, int w, int h, int r, int g, int b)
    {
        Rect rect = new Rect(x, y, w, h);
        Scalar color = new Scalar(b, g, r);
        Cv2.Rectangle(frame, rect, color, thickness: -1);
        Cv2.Rectangle(frame, rect, new Scalar(255, 255, 255), thickness: 1);
    }

    public static Gene CrossOver(Gene bg, Gene g1, Gene g2, int type, double p)
    {
        int loss1 = g1 - bg;
        int loss2 = g2 - bg;
        int r = SelectGeneChannel(g1.R, g2.R, loss1, loss2);
        int g = SelectGeneChannel(g1.G, g2.G, loss1, loss2);
        int b = SelectGeneChannel(g1.B, g2.B, loss1, loss2);

        if (type == 0)
        {
            r = RandomInt(0, 1000) < p ? RandomInt(0, 255) : r;
            g = RandomInt(0, 1000) < p ? RandomInt(0, 255) : g;
            b = RandomInt(0, 1000) < p ? RandomInt(0, 255) : b;
        }
        else if (type == 1)
        {
            r = RandomInt(0, 100) < p ? NextGaussian(r, 10, 0, 255) : r;
            g = RandomInt(0, 100) < p ? NextGaussian(g, 10, 0, 255) : g;
            b = RandomInt(0, 100) < p ? NextGaussian(b, 10, 0, 255) : b;
        }

        return new Gene(r, g, b);
    }
    private static int SelectGeneChannel(int val1, int val2, int loss1, int loss2)
    {
        loss1 += 1;
        loss2 += 1;
        return RandomInt(0, loss1 + loss2) < loss1 ? val2 : val1;
    }
}
