using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NebulaScreensaver.Math;
using NebulaScreensaver.Models;

namespace NebulaScreensaver.Renderers
{
    public class NebulaRenderer
    {
        private readonly StarField _starField;
        private double _time = 0;
        private double _speed = 0.5;
        private double _density = 1.0;
        private double _scale = 8.0;
        private PaletteType _palette = PaletteType.Galaxy;
        private int _starCount = 200;
        private double _starSpeed = 0.3;
        private bool _pixelArtMode = true;

        public NebulaRenderer(int width, int height)
        {
            _starField = new StarField(width, height, _starCount);
        }

        public void UpdateParameters(double speed, double density, double scale,
                                     PaletteType palette, int starCount, double starSpeed)
        {
            _speed = speed;
            _density = density;
            _scale = scale;
            _palette = palette;
            _starSpeed = starSpeed;

            if (starCount != _starCount)
            {
                _starCount = starCount;
                _starField.Regenerate(starCount);
            }
        }

        public void Render(WriteableBitmap bitmap, double deltaTime, double time)
        {
            _time = time;

            int width = bitmap.PixelWidth;
            int height = bitmap.PixelHeight;
            int stride = bitmap.BackBufferStride;

            byte[] pixels = new byte[stride * height];

            Color bgColor = ColorHelper.GetBackgroundColor(_time);
            FillBackground(pixels, stride, width, height, bgColor);

            RenderNebula(pixels, stride, width, height, _time);

            _starField.Update(_time, _starSpeed, width, height);
            _starField.DrawToArray(pixels, stride, width, height, _time);

            if (_pixelArtMode)
            {
                ApplyPixelArtEffect(pixels, stride, width, height);
            }

            bitmap.Lock();
            try
            {
                System.Runtime.InteropServices.Marshal.Copy(pixels, 0, bitmap.BackBuffer, pixels.Length);
                bitmap.AddDirtyRect(new Int32Rect(0, 0, width, height));
            }
            finally
            {
                bitmap.Unlock();
            }
        }

        private void FillBackground(byte[] pixels, int stride, int width, int height, Color color)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * stride + x * 4;
                    if (index + 3 < pixels.Length)
                    {
                        pixels[index] = color.B;
                        pixels[index + 1] = color.G;
                        pixels[index + 2] = color.R;
                        pixels[index + 3] = 255;
                    }
                }
            }
        }

        private void RenderNebula(byte[] pixels, int stride, int width, int height, double time)
        {
            double scale = _scale;
            double density = _density;
            int octaves = 4;
            int pixelSize = 2;

            for (int y = 0; y < height; y += pixelSize)
            {
                for (int x = 0; x < width; x += pixelSize)
                {
                    double nx = (double)x / width;
                    double ny = (double)y / height;

                    double noiseX = nx * scale;
                    double noiseY = ny * scale;

                    double noiseValue = PerlinNoise.FbmWithTime(noiseX, noiseY, time, octaves);
                    noiseValue = System.Math.Pow(noiseValue, 1.0 / density);

                    Color nebulaColor = ColorHelper.GetNebulaColor(noiseValue, time, _palette);
                    nebulaColor = ColorHelper.ApplyPixelEffect(nebulaColor, x, y, time);

                    double alpha = noiseValue * 0.8 + 0.1;
                    Color bgColor = ColorHelper.GetBackgroundColor(time);

                    byte r = (byte)(bgColor.R + (nebulaColor.R - bgColor.R) * alpha);
                    byte g = (byte)(bgColor.G + (nebulaColor.G - bgColor.G) * alpha);
                    byte b = (byte)(bgColor.B + (nebulaColor.B - bgColor.B) * alpha);

                    for (int dy = 0; dy < pixelSize && y + dy < height; dy++)
                    {
                        for (int dx = 0; dx < pixelSize && x + dx < width; dx++)
                        {
                            int index = (y + dy) * stride + (x + dx) * 4;
                            if (index + 3 < pixels.Length)
                            {
                                pixels[index] = b;
                                pixels[index + 1] = g;
                                pixels[index + 2] = r;
                                pixels[index + 3] = 255;
                            }
                        }
                    }
                }
            }
        }

        private void ApplyPixelArtEffect(byte[] pixels, int stride, int width, int height)
        {
            Random rand = new Random();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * stride + x * 4;
                    if (index + 3 < pixels.Length)
                    {
                        double noise = (rand.NextDouble() - 0.5) * 0.05;

                        pixels[index] = (byte)System.Math.Max(0, System.Math.Min(255, pixels[index] + pixels[index] * noise));
                        pixels[index + 1] = (byte)System.Math.Max(0, System.Math.Min(255, pixels[index + 1] + pixels[index + 1] * noise));
                        pixels[index + 2] = (byte)System.Math.Max(0, System.Math.Min(255, pixels[index + 2] + pixels[index + 2] * noise));
                    }
                }
            }
        }
    }
}