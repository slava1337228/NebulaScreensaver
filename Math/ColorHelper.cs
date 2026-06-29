using System;
using System.Windows.Media;
using NebulaScreensaver.Models;

namespace NebulaScreensaver.Math
{
    public static class ColorHelper
    {
        private static readonly Random _random = new Random();

        private static double HueToRgb(double p, double q, double t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1.0 / 6.0) return p + (q - p) * 6 * t;
            if (t < 1.0 / 2.0) return q;
            if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6;
            return p;
        }

        public static Color HslToRgb(double h, double s, double l)
        {
            double r, g, b;

            if (s == 0)
            {
                r = g = b = l;
            }
            else
            {
                double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
                double p = 2 * l - q;
                r = HueToRgb(p, q, h + 1.0 / 3.0);
                g = HueToRgb(p, q, h);
                b = HueToRgb(p, q, h - 1.0 / 3.0);
            }

            return Color.FromArgb(255, (byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
        }

        public static Color GetNebulaColor(double value, double time, PaletteType palette)
        {
            double hueShift = time * 0.015;
            double brightness = 0.15 + value * 0.6;

            double h, s, l;

            switch (palette)
            {
                case PaletteType.Galaxy:
                    h = 0.7 + value * 0.2 + hueShift * 0.08;
                    s = 0.4 + value * 0.4;
                    l = 0.1 + value * 0.4;
                    break;

                case PaletteType.Aurora:
                    h = 0.4 + value * 0.3 + hueShift * 0.08;
                    s = 0.3 + value * 0.5;
                    l = 0.08 + value * 0.35;
                    break;

                case PaletteType.Golden:
                    h = 0.0 + value * 0.1 + hueShift * 0.05;
                    s = 0.5 + value * 0.4;
                    l = 0.1 + value * 0.35;
                    break;

                case PaletteType.Mystic:
                    h = 0.75 + value * 0.2 + hueShift * 0.1;
                    s = 0.4 + value * 0.4;
                    l = 0.08 + value * 0.4;
                    break;

                default:
                    h = 0.7 + value * 0.2;
                    s = 0.5;
                    l = 0.15 + value * 0.35;
                    break;
            }

            h = h % 1.0;
            if (h < 0) h += 1.0;
            s = System.Math.Max(0, System.Math.Min(1, s));
            l = System.Math.Max(0, System.Math.Min(1, l));

            return HslToRgb(h, s, l);
        }

        public static Color GetStarColor(double brightness, double time)
        {

            double warmth = 0.15 * System.Math.Sin(time * 0.2 + brightness * 3);

            double r = 0.9 + warmth * 0.3;
            double g = 0.9 + warmth * 0.1;
            double b = 0.9 - warmth * 0.2;

            r *= brightness;
            g *= brightness;
            b *= brightness;

            r = System.Math.Max(0.5, r);
            g = System.Math.Max(0.5, g);
            b = System.Math.Max(0.5, b);

            return Color.FromArgb(
                255,
                (byte)(r * 255),
                (byte)(g * 255),
                (byte)(b * 255)
            );
        }

        public static Color GetBackgroundColor(double time)
        {
            double ashShift = 0.01 * System.Math.Sin(time * 0.005);
            return Color.FromArgb(
                255,
                (byte)(3 + ashShift * 5),
                (byte)(3 + ashShift * 8),
                (byte)(5 + ashShift * 10)
            );
        }

        public static Color ApplyPixelEffect(Color color, double x, double y, double time)
        {
            double noise = ((System.Math.Sin(x * 137.5 + y * 97.3 + time * 0.5) * 0.5 + 0.5) * 0.15);
            noise *= 0.5 + 0.5 * System.Math.Sin(time * 0.3 + x * 0.1 + y * 0.1);
            noise = System.Math.Min(0.15, noise);

            byte r = (byte)System.Math.Max(0, System.Math.Min(255, color.R - color.R * noise));
            byte g = (byte)System.Math.Max(0, System.Math.Min(255, color.G - color.G * noise));
            byte b = (byte)System.Math.Max(0, System.Math.Min(255, color.B - color.B * noise));

            return Color.FromArgb(255, r, g, b);
        }
    }
}