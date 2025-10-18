using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;

namespace IoTCarDashboard
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly Random _rand = new Random();
        private readonly DispatcherTimer _timer;

        // Real-time car data properties
        private double _speed;
        public double Speed { get => _speed; set { _speed = value; OnPropertyChanged(nameof(Speed)); } }

        private int _rpm;
        public int RPM { get => _rpm; set { _rpm = value; OnPropertyChanged(nameof(RPM)); } }

        private double _coolantTemp;
        public double CoolantTemp { get => _coolantTemp; set { _coolantTemp = value; OnPropertyChanged(nameof(CoolantTemp)); } }

        private double _fuelLevel;
        public double FuelLevel { get => _fuelLevel; set { _fuelLevel = value; OnPropertyChanged(nameof(FuelLevel)); } }

        public ObservableCollection<string> DTCs { get; set; } = new ObservableCollection<string>();

        // OxyPlot model
        public PlotModel SpeedPlotModel { get; private set; }
        private LineSeries speedSeries;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            // Setup OxyPlot model
            SpeedPlotModel = new PlotModel { Title = "Speed over Time" };

            // X-axis: DateTime
            var dateAxis = new DateTimeAxis
            {
                Position = AxisPosition.Bottom,
                StringFormat = "HH:mm:ss",
                Title = "Time",
                IntervalType = DateTimeIntervalType.Seconds,
                MinorIntervalType = DateTimeIntervalType.Seconds,
                IsZoomEnabled = false,
                IsPanEnabled = false
            };
            SpeedPlotModel.Axes.Add(dateAxis);

            // Y-axis: Speed
            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Left,
                Minimum = 0,
                Maximum = 200,
                Title = "Speed (km/h)"
            };
            SpeedPlotModel.Axes.Add(valueAxis);

            // Line series
            speedSeries = new LineSeries { Title = "Speed (km/h)" };
            SpeedPlotModel.Series.Add(speedSeries);

            // Assign to PlotView
            SpeedPlotView.Model = SpeedPlotModel;

            // Setup timer
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Simulated OBD-II data
            Speed = Math.Round(_rand.NextDouble() * 200, 1);
            RPM = _rand.Next(800, 5000);
            CoolantTemp = Math.Round(70 + _rand.NextDouble() * 50, 1);
            FuelLevel = Math.Round(_rand.NextDouble() * 100, 1);

            // Simulated DTCs
            DTCs.Clear();
            if (_rand.NextDouble() > 0.7) DTCs.Add("P0300");
            if (_rand.NextDouble() > 0.8) DTCs.Add("P0171");

            // Update speed chart (last 20 points)
            if (speedSeries.Points.Count > 20) speedSeries.Points.RemoveAt(0);
            speedSeries.Points.Add(new DataPoint(DateTimeAxis.ToDouble(DateTime.Now), Speed));

            SpeedPlotModel.InvalidatePlot(true);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
