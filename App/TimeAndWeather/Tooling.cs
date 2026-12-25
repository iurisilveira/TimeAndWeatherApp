using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static TimeAndWeather.AppData;

namespace TimeAndWeather
{
    class Tooling
    {
        public AppData GetData()
        {
            AppData data = new AppData();
            string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dataFile = Path.Combine(userFolder, "TimeAndWeather.data");
            if (File.Exists(dataFile))
            {
                string json = File.ReadAllText(dataFile);
                data = JsonConvert.DeserializeObject<AppData>(json);
            }

            return data;
        }

        public bool SaveData(AppData data)
        {
            string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dataFile = Path.Combine(userFolder, "TimeAndWeather.data");
            if (File.Exists(dataFile))
            {
                File.Delete(dataFile);
            }
            var jsonData = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            File.WriteAllText(dataFile, jsonData);
            return true;
        }

        public CurrWeather GetCurrWeather(string folder) 
        {
            string filename = Path.Combine(folder, "WeatherCurrent.dta");
            var currWeather = new CurrWeather();
            if (File.Exists(filename))
            {
                string json = File.ReadAllText(filename);
                currWeather = JsonConvert.DeserializeObject<CurrWeather>(json);
            }
            return currWeather;
        }
    }
}
