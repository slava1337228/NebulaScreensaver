using System.ComponentModel;

namespace NebulaScreensaver.Models
{

    public class RenderParams : INotifyPropertyChanged
    {
        private double _speed = 0.5;
        private double _density = 1.0;
        private double _scale = 8.0;
        private int _starCount = 300;
        private double _starSpeed = 0.5;
        private PaletteType _currentPalette = PaletteType.Galaxy;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public double Speed
        {
            get => _speed;
            set
            {
                if (_speed != value)
                {
                    _speed = value;
                    OnPropertyChanged(nameof(Speed));
                }
            }
        }

        public double Density
        {
            get => _density;
            set
            {
                if (_density != value)
                {
                    _density = value;
                    OnPropertyChanged(nameof(Density));
                }
            }
        }
        public double Scale
        {
            get => _scale;
            set
            {
                if (_scale != value)
                {
                    _scale = value;
                    OnPropertyChanged(nameof(Scale));
                }
            }
        }

        public int StarCount
        {
            get => _starCount;
            set
            {
                if (_starCount != value)
                {
                    _starCount = value;
                    OnPropertyChanged(nameof(StarCount));
                }
            }
        }

        public double StarSpeed
        {
            get => _starSpeed;
            set
            {
                if (_starSpeed != value)
                {
                    _starSpeed = value;
                    OnPropertyChanged(nameof(StarSpeed));
                }
            }
        }

        public PaletteType CurrentPalette
        {
            get => _currentPalette;
            set
            {
                if (_currentPalette != value)
                {
                    _currentPalette = value;
                    OnPropertyChanged(nameof(CurrentPalette));
                }
            }
        }
    }

    public enum PaletteType
    {
        Galaxy,        
        Aurora,        
        Golden,       
        Mystic         
    }
}