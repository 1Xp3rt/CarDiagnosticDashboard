using CarDiagnosticDashboard.Models;
using System;
using System.Collections.ObjectModel;
using System.Threading;

namespace CarDiagnosticDashboard.Services
{
    public class DataSimulator
    {
        private readonly Random _rand = new Random();
        public event Action<CarData> OnDataUpdated;

        private Timer _timer;

        public void Start()
        {
            _timer = new Timer(GenerateData, null, 0, 1000);
        }

        private void GenerateData(object state)
        {
            var data = new CarData
            {
                Speed = Math.Round(_rand.NextDouble() * 200, 1),
                RPM = _rand.Next(800, 5000),
                CoolantTemp = Math.Round(70 + _rand.NextDouble() * 50, 1),
                FuelLevel = Math.Round(_rand.NextDouble() * 100, 1),
                DTCs = (_rand.Next(0, 10) > 7)
                    ? new ObservableCollection<string> { "P0300", "P0171" }
                    : new ObservableCollection<string>()
            };

            OnDataUpdated?.Invoke(data);
        }

        public void Stop() => _timer?.Dispose();
    }
}
