using System;

namespace NebulaScreensaver.Math
{
    public static class PerlinNoise
    {
        private static readonly int[] _permutation;
        private static readonly Random _random = new Random();

        static PerlinNoise()
        {
            _permutation = new int[512];
            int[] p = new int[256];

            for (int i = 0; i < 256; i++)
                p[i] = i;

            for (int i = 255; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                int temp = p[i];
                p[i] = p[j];
                p[j] = temp;
            }

            for (int i = 0; i < 512; i++)
                _permutation[i] = p[i & 255];
        }

        public static double Noise(double x, double y)
        {

            int X = (int)System.Math.Floor(x) & 255;
            int Y = (int)System.Math.Floor(y) & 255;

            double xf = x - System.Math.Floor(x);
            double yf = y - System.Math.Floor(y);

            double u = Fade(xf);
            double v = Fade(yf);

            int aa = _permutation[_permutation[X] + Y];
            int ab = _permutation[_permutation[X] + Y + 1];
            int ba = _permutation[_permutation[X + 1] + Y];
            int bb = _permutation[_permutation[X + 1] + Y + 1];

            double val = Lerp(
                Lerp(Grad(aa, xf, yf), Grad(ba, xf - 1, yf), u),
                Lerp(Grad(ab, xf, yf - 1), Grad(bb, xf - 1, yf - 1), u),
                v
            );

            return (val + 1.0) / 2.0;
        }

        public static double Fbm(double x, double y, int octaves = 4, double lacunarity = 2.0, double gain = 0.5)
        {
            double value = 0.0;
            double amplitude = 1.0;
            double frequency = 1.0;
            double maxValue = 0.0;

            for (int i = 0; i < octaves; i++)
            {
                value += amplitude * Noise(x * frequency, y * frequency);
                maxValue += amplitude;
                amplitude *= gain;
                frequency *= lacunarity;
            }

            return value / maxValue;
        }

        private static double Fade(double t)
        {
            return t * t * t * (t * (t * 6 - 15) + 10);
        }

        private static double Lerp(double a, double b, double t)
        {
            return a + t * (b - a);
        }

        private static double Grad(int hash, double x, double y)
        {
            int h = hash & 3;
            double u = h < 2 ? x : y;
            double v = h < 2 ? y : x;
            return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
        }

        public static double FbmWithTime(double x, double y, double time, int octaves = 4)
        {
            double timeOffset = time * 0.1;
            return Fbm(x + timeOffset, y + timeOffset * 0.7, octaves);
        }
    }
}