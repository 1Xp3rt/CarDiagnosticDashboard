using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace CarDiagnosticDashboard.Models
{
    public class CarData
    {
        public double Speed { get; set; }            // km/h
        public int RPM { get; set; }                 // engine revolutions per min
        public double CoolantTemp { get; set; }     // °C
        public double FuelLevel { get; set; }       // %
        public ObservableCollection<string> DTCs { get; set; } = new ObservableCollection<string>();     // trouble codes
    }
}
