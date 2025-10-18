using CarDiagnosticDashboard.Models;
using CarDiagnosticDashboard.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace CarDiagnosticDashboard.ViewModels
{
    public class CarDashboardViewModel : INotifyPropertyChanged
    {
        private readonly DataSimulator _simulator;

        private CarData _currentData;
        public CarData CurrentData
        {
            get => _currentData;
            set
            {
                _currentData = value;
                OnPropertyChanged(nameof(CurrentData));
                UpdateSpeedHistory(_currentData.Speed);
            }
        }

        public ObservableCollection<double> SpeedHistory { get; set; } = new ObservableCollection<double>();
        public ObservableCollection<ISeries> SpeedSeries { get; set; }

        public CarDashboardViewModel()
        {
            SpeedSeries = new ObservableCollection<ISeries>
            {
                new LineSeries<double> { Values = SpeedHistory, Name = "Speed (km/h)" }
            };

            _simulator = new DataSimulator();
            _simulator.OnDataUpdated += data =>
            {
                Application.Current.Dispatcher.Invoke(() => CurrentData = data);
            };
            _simulator.Start();
        }

        private void UpdateSpeedHistory(double speed)
        {
            if (SpeedHistory.Count >= 20) SpeedHistory.RemoveAt(0);
            SpeedHistory.Add(speed);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
