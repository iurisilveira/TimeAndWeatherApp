using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeAndWeather
{
    public class AppData
    {
        public string ZipCode;
        public string InterfaceColor;
        public string WeatherDataFolder;
        public bool DimDisplay;
        public DateTime DimStartTime;
        public DateTime DimEndTime;
        public Color DimColor;
        public string SystemMessage;
    }

    public class WeatherData
    {
        public string CurrentTemperature;

    }
}
