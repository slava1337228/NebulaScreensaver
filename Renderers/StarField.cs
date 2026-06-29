using System;
using System.Windows.Media;
using NebulaScreensaver.Math;

namespace NebulaScreensaver.Renderers
{
    public class StarField
    {
        private readonly Random _random = new Random();

        private enum StarType
        {
            Normal,
            Cross,
            Ring,
            Double,
            Glowing
        }

        private struct Star
        {
            public double X;
            public double Y;
            public double Size;
            public double Brightness;
            public double Speed;
            public double Phase;
            public StarType Type;
            public double Rotation;
            public double PulseSpeed;
            public double ColorShift;
            public double DirectionX; 
            public double DirectionY; 
        }

        private Star[] _stars;
        private int _starCount;

        public StarField(int width, int height, int starCount)
        {
            _starCount = starCount;
            GenerateStars(width, height);
        }

        private void GenerateStars(int width, int height)
        {
            _stars = new Star[_starCount];

            for (int i = 0; i < _starCount; i++)
            {
                double x = _random.NextDouble() * width;
                double y = _random.NextDouble() * height;

                Array types = Enum.GetValues(typeof(StarType));
                StarType type = (StarType)types.GetValue(_random.Next(types.Length));

                double size = 1.0;
                switch (type)
                {
                    case StarType.Normal:
                        size = _random.NextDouble() < 0.7 ? 1.0 : 2.0;
                        break;
                    case StarType.Cross:
                        size = 2.0 + _random.NextDouble() * 2.0;
                        break;
                    case StarType.Ring:
                        size = 2.0 + _random.NextDouble() * 3.0;
                        break;
                    case StarType.Double:
                        size = 2.0 + _random.NextDouble() * 1.5;
                        break;
                    case StarType.Glowing:
                        size = 2.0 + _random.NextDouble() * 4.0;
                        break;
                }

                double brightness = 0.6 + _random.NextDouble() * 0.4;

                double speed = 0.3 + _random.NextDouble() * 0.9;

                double phase = _random.NextDouble() * System.Math.PI * 2;
                double rotation = _random.NextDouble() * System.Math.PI * 2;
                double pulseSpeed = 0.5 + _random.NextDouble() * 2.0;
                double colorShift = _random.NextDouble() * 0.3;

                double dirX = (_random.NextDouble() - 0.5) * 0.3; 
                double dirY = 0.8 + _random.NextDouble() * 0.4; 

                _stars[i] = new Star
                {
                    X = x,
                    Y = y,
                    Size = size,
                    Brightness = brightness,
                    Speed = speed,
                    Phase = phase,
                    Type = type,
                    Rotation = rotation,
                    PulseSpeed = pulseSpeed,
                    ColorShift = colorShift,
                    DirectionX = dirX,
                    DirectionY = dirY
                };
            }
        }

        public void Update(double time, double speedMultiplier, int width, int height)
        {
            double baseSpeed = 1.5;
            double finalMultiplier = baseSpeed * speedMultiplier;

            for (int i = 0; i < _stars.Length; i++)
            {
                Star star = _stars[i];

                double moveX = star.DirectionX * star.Speed * finalMultiplier * 0.5;
                double moveY = star.DirectionY * star.Speed * finalMultiplier * 0.5;

                star.X += moveX;
                star.Y += moveY;

                if (star.Y > height + 20)
                {
                    star.Y = -20;
                    star.X = _random.NextDouble() * width;
                    star.Phase = _random.NextDouble() * System.Math.PI * 2;
                    star.Rotation = _random.NextDouble() * System.Math.PI * 2;
                }

                if (star.X > width + 20)
                {
                    star.X = -20;
                    star.Y = _random.NextDouble() * height;
                }
                else if (star.X < -20)
                {
                    star.X = width + 20;
                    star.Y = _random.NextDouble() * height;
                }

                _stars[i] = star;
            }
        }

        public void Regenerate(int starCount)
        {
            _starCount = starCount;
            GenerateStars(1920, 1080);
        }

        private void SetPixel(byte[] pixels, int stride, int x, int y, Color color, double alpha = 1.0)
        {
            if (x < 0 || x >= stride / 4 || y < 0 || y >= pixels.Length / stride) return;

            int index = y * stride + x * 4;
            if (index + 3 < pixels.Length)
            {
                pixels[index] = (byte)(color.B * alpha);
                pixels[index + 1] = (byte)(color.G * alpha);
                pixels[index + 2] = (byte)(color.R * alpha);
                pixels[index + 3] = (byte)(color.A * alpha);
            }
        }

        private void DrawNormalStar(byte[] pixels, int stride, int width, int height,
                                    Star star, Color color, int x, int y)
        {
            SetPixel(pixels, stride, x, y, color);

            if (star.Size > 1.5)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        double dist = System.Math.Sqrt(dx * dx + dy * dy);
                        if (dist < 1.5)
                        {
                            double alpha = 0.3 * (1 - dist / 1.5);
                            SetPixel(pixels, stride, x + dx, y + dy, color, alpha);
                        }
                    }
                }
            }
        }

        private void DrawCrossStar(byte[] pixels, int stride, int width, int height,
                                   Star star, Color color, int x, int y)
        {
            double rot = star.Rotation + star.Phase * 0.1;
            int length = (int)(star.Size * 1.5);

            for (int i = -length; i <= length; i++)
            {
                if (System.Math.Abs(i) < 2) continue;

                int px = x + (int)(i * System.Math.Cos(rot));
                int py = y + (int)(i * System.Math.Sin(rot));
                double alpha = 1.0 - System.Math.Abs(i) / (double)length;
                SetPixel(pixels, stride, px, py, color, alpha * 0.8);

                px = x + (int)(i * System.Math.Cos(rot + System.Math.PI / 2));
                py = y + (int)(i * System.Math.Sin(rot + System.Math.PI / 2));
                SetPixel(pixels, stride, px, py, color, alpha * 0.8);
            }

            SetPixel(pixels, stride, x, y, color);
            SetPixel(pixels, stride, x + 1, y, color);
            SetPixel(pixels, stride, x - 1, y, color);
            SetPixel(pixels, stride, x, y + 1, color);
            SetPixel(pixels, stride, x, y - 1, color);
        }

        private void DrawRingStar(byte[] pixels, int stride, int width, int height,
                                  Star star, Color color, int x, int y)
        {
            int radius = (int)star.Size;

            for (int dy = -radius; dy <= radius; dy++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    double dist = System.Math.Sqrt(dx * dx + dy * dy);
                    if (dist > radius - 0.5 && dist < radius + 0.5)
                    {
                        double alpha = 0.7 + 0.3 * System.Math.Sin(dist * 3 + star.Phase);
                        SetPixel(pixels, stride, x + dx, y + dy, color, alpha);
                    }
                    else if (dist < 1)
                    {
                        SetPixel(pixels, stride, x + dx, y + dy, color, 0.3);
                    }
                }
            }
        }

        private void DrawDoubleStar(byte[] pixels, int stride, int width, int height,
                                    Star star, Color color, int x, int y)
        {
            int offset = (int)(star.Size * 0.5);

            DrawNormalStar(pixels, stride, width, height, star, color, x - offset, y);

            Color color2 = Color.FromArgb(255,
                (byte)System.Math.Min(255, color.R * 1.2),
                (byte)(color.G * 0.8),
                (byte)(color.B * 0.6));
            DrawNormalStar(pixels, stride, width, height, star, color2, x + offset, y);
        }

        private void DrawGlowingStar(byte[] pixels, int stride, int width, int height,
                                     Star star, Color color, int x, int y)
        {
            int radius = (int)(star.Size * 1.5);

            for (int dy = -radius; dy <= radius; dy++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    double dist = System.Math.Sqrt(dx * dx + dy * dy);
                    if (dist <= radius)
                    {
                        double pulse = 0.7 + 0.3 * System.Math.Sin(star.Phase + star.PulseSpeed * 0.5);
                        double alpha = (1 - dist / radius) * 0.6 * pulse;
                        SetPixel(pixels, stride, x + dx, y + dy, color, alpha);
                    }
                }
            }

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    double dist = System.Math.Sqrt(dx * dx + dy * dy);
                    if (dist <= 1)
                    {
                        double alpha = 1.0 - dist * 0.3;
                        SetPixel(pixels, stride, x + dx, y + dy, color, alpha);
                    }
                }
            }
        }

        public void DrawToArray(byte[] pixels, int stride, int width, int height, double time)
        {
            foreach (var star in _stars)
            {
                int x = (int)System.Math.Round(star.X);
                int y = (int)System.Math.Round(star.Y);

                if (x < 0 || x >= width || y < 0 || y >= height)
                    continue;

                double twinkle = 0.7 + 0.3 * System.Math.Sin(time * star.PulseSpeed + star.Phase);
                double brightness = star.Brightness * twinkle;
                brightness = System.Math.Max(0.3, brightness);

                Color starColor = ColorHelper.GetStarColor(brightness, time + star.ColorShift);

                switch (star.Type)
                {
                    case StarType.Normal:
                        DrawNormalStar(pixels, stride, width, height, star, starColor, x, y);
                        break;
                    case StarType.Cross:
                        DrawCrossStar(pixels, stride, width, height, star, starColor, x, y);
                        break;
                    case StarType.Ring:
                        DrawRingStar(pixels, stride, width, height, star, starColor, x, y);
                        break;
                    case StarType.Double:
                        DrawDoubleStar(pixels, stride, width, height, star, starColor, x, y);
                        break;
                    case StarType.Glowing:
                        DrawGlowingStar(pixels, stride, width, height, star, starColor, x, y);
                        break;
                }
            }
        }
    }
}