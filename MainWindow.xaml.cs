using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NebulaScreensaver.Models;
using NebulaScreensaver.Renderers;

namespace NebulaScreensaver
{
    public partial class MainWindow : Window
    {
        private NebulaRenderer _renderer;
        private WriteableBitmap _bitmap;
        private DispatcherTimer _timer;
        private double _time = 0;
        private bool _isPanelVisible = true;
        private DateTime _lastMouseMoveTime;
        private DateTime _lastRenderTime;
        private double _deltaTime;

        private const int AUTO_HIDE_DELAY_SECONDS = 5;
        private const int TARGET_FPS = 120;
        private const double TARGET_DELTA_TIME = 1.0 / TARGET_FPS;

        public MainWindow()
        {
            InitializeComponent();
            InitializeScreensaver();
            SubscribeEvents();
            StartRendering();
        }

        private void InitializeScreensaver()
        {
            int width = (int)SystemParameters.PrimaryScreenWidth;
            int height = (int)SystemParameters.PrimaryScreenHeight;

            _bitmap = new WriteableBitmap(width, height, 96, 96,
                                          System.Windows.Media.PixelFormats.Bgra32, null);
            NebulaImage.Source = _bitmap;

            _renderer = new NebulaRenderer(width, height);

            _renderer.UpdateParameters(
                SpeedSlider.Value,
                DensitySlider.Value,
                ScaleSlider.Value,
                GetSelectedPalette(),
                (int)StarCountSlider.Value,
                StarSpeedSlider.Value
            );

            UpdateValueLabels();
            _lastRenderTime = DateTime.Now;
        }

        private void SubscribeEvents()
        {
            SpeedSlider.ValueChanged += OnParameterChanged;
            DensitySlider.ValueChanged += OnParameterChanged;
            ScaleSlider.ValueChanged += OnParameterChanged;
            StarCountSlider.ValueChanged += OnParameterChanged;
            StarSpeedSlider.ValueChanged += OnParameterChanged;
            PaletteComboBox.SelectionChanged += OnPaletteChanged;
            HidePanelButton.Click += OnHidePanelClick;
            this.MouseMove += OnMouseMove;
            this.MouseDown += OnMouseDown;
            this.KeyDown += OnKeyDown;
        }

        private void StartRendering()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(1000.0 / TARGET_FPS);
            _timer.Tick += OnRenderTick;
            _timer.Start();
            _lastMouseMoveTime = DateTime.Now;
            _lastRenderTime = DateTime.Now;
        }

        private void OnRenderTick(object sender, EventArgs e)
        {
            try
            {
                DateTime now = DateTime.Now;
                _deltaTime = (now - _lastRenderTime).TotalSeconds;
                _lastRenderTime = now;

                if (_deltaTime > 0.05) _deltaTime = TARGET_DELTA_TIME;

                _time += _deltaTime * SpeedSlider.Value;

                _renderer.UpdateParameters(
                    SpeedSlider.Value,
                    DensitySlider.Value,
                    ScaleSlider.Value,
                    GetSelectedPalette(),
                    (int)StarCountSlider.Value,
                    StarSpeedSlider.Value
                );

                _renderer.Render(_bitmap, _deltaTime, _time);
                NebulaImage.InvalidateVisual();

                if (_isPanelVisible && (DateTime.Now - _lastMouseMoveTime).TotalSeconds > AUTO_HIDE_DELAY_SECONDS)
                {
                    HideControlPanel();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Render error: {ex.Message}");
            }
        }

        private void OnParameterChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            _renderer.UpdateParameters(
                SpeedSlider.Value,
                DensitySlider.Value,
                ScaleSlider.Value,
                GetSelectedPalette(),
                (int)StarCountSlider.Value,
                StarSpeedSlider.Value
            );
            UpdateValueLabels();
            ShowControlPanel();
        }

        private void OnPaletteChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _renderer.UpdateParameters(
                SpeedSlider.Value,
                DensitySlider.Value,
                ScaleSlider.Value,
                GetSelectedPalette(),
                (int)StarCountSlider.Value,
                StarSpeedSlider.Value
            );
        }

        private PaletteType GetSelectedPalette()
        {
            if (PaletteComboBox.SelectedItem is System.Windows.Controls.ComboBoxItem item)
            {
                string tag = item.Tag.ToString();
                switch (tag)
                {
                    case "Galaxy": return PaletteType.Galaxy;
                    case "Aurora": return PaletteType.Aurora;
                    case "Golden": return PaletteType.Golden;
                    case "Mystic": return PaletteType.Mystic;
                    default: return PaletteType.Galaxy;
                }
            }
            return PaletteType.Galaxy;
        }

        private void UpdateValueLabels()
        {
            SpeedValueLabel.Content = SpeedSlider.Value.ToString("F1");
            DensityValueLabel.Content = DensitySlider.Value.ToString("F1");
            ScaleValueLabel.Content = ScaleSlider.Value.ToString("F0");
            StarCountValueLabel.Content = ((int)StarCountSlider.Value).ToString();
            StarSpeedValueLabel.Content = StarSpeedSlider.Value.ToString("F1");
        }

        private void HideControlPanel()
        {
            if (_isPanelVisible)
            {
                _isPanelVisible = false;
                ControlPanel.Visibility = Visibility.Collapsed;
                this.Cursor = Cursors.None;
            }
        }

        private void ShowControlPanel()
        {
            if (!_isPanelVisible)
            {
                _isPanelVisible = true;
                ControlPanel.Visibility = Visibility.Visible;
                this.Cursor = Cursors.Arrow;
                _lastMouseMoveTime = DateTime.Now;
            }
        }

        private void OnHidePanelClick(object sender, RoutedEventArgs e)
        {
            HideControlPanel();
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            _lastMouseMoveTime = DateTime.Now;
            ShowControlPanel();
        }

        private void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            CloseScreensaver();
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            CloseScreensaver();
        }

        private void CloseScreensaver()
        {
            _timer?.Stop();
            Application.Current.Shutdown();
        }

        protected override void OnClosed(EventArgs e)
        {
            _timer?.Stop();
            base.OnClosed(e);
        }
    }
}