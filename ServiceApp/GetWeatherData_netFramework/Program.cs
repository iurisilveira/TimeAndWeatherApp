using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace GetWeatherData_netFramework
{
    class Program
    {
        private static readonly string myKey = "768a62d9100b6fead4d67f0179b56281";
        private static readonly string currentWeatherFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WeatherCurrent.dta");
        private static readonly string htmlFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WeatherCurrent.html");
        public static bool verbose = false;
        static async Task Main(string[] args)
        {
            bool readFromApi = true;
            bool createHtml = true;
            string zip = "30066";
            if (args.Length > 0)
            {
                zip = args[0];

                foreach (var item in args)
                {
                    if (item.ToLower() == "skipapi")
                    {
                        readFromApi = false;
                    }
                    else if (item.ToLower() == "skiphtml")
                    {
                        createHtml = false;
                    }
                    else if (item.ToLower() == "verbose")
                    {
                        verbose = true;
                    }
                }
            }
            else
            {
                Console.WriteLine("Syntax: ");
                Console.WriteLine("   GetWeatherData.exe {zipcode} <skipApi> <skipHtml> <verbose>");
                Console.WriteLine("      zipcode - inform the 5 digit zip code in US ");
                Console.WriteLine("      skipApi - if you inform this parameter the application will skip reading weather from API ");
                Console.WriteLine("      skipHtml - if you inform this parameter the application will skip creating the Html ");
                Console.WriteLine("      verbose - if you inform this parameter the application will display more detailed information ");
            }

            if (readFromApi)
            {
                Console.WriteLine("Reading from API.");

                // _ = getWeather(zip);
                await getWeather(zip);
            }
            if (createHtml)
            {
                Console.WriteLine("Reading creating HTML.");
                //await CreateHtml(currentWeatherFile, htmlFile);
                await CreateHtml2(currentWeatherFile, htmlFile);
            }

        }

        static async Task getWeather(string zipCode)
        {
            string siteAddress = "https://api.openweathermap.org/data/2.5/weather";
            var client = new HttpClient();
            var response = await client.GetAsync(string.Format("{0}?zip={1}&appid={2}&units=imperial", siteAddress, zipCode, myKey));
            var content = await response.Content.ReadAsStringAsync();
            if (verbose)
            {
                Console.WriteLine(content);
            }

            WriteToFile(currentWeatherFile, content);

        }

        static void getWeather2(string zipCode)
        {
            string siteAddress = "https://api.openweathermap.org/data/2.5/weather";
            var client = new HttpClient();
            var taskResponse = Task.Run(() => client.GetAsync(string.Format("{0}?zip={1}&appid={2}&units=imperial", siteAddress, zipCode, myKey)));
            taskResponse.Wait();
            var content = taskResponse.Result;
            Console.WriteLine(content.Content);

            WriteToFile(currentWeatherFile, content.ToString());

        }


        static void WriteToFile(string fileName, string content)
        {
            //string path = Path.Combine(Directory.GetCurrentDirectory(), fileName);
            using (StreamWriter sw = File.CreateText(fileName))
            {
                sw.Write(content);
            }
            if (verbose)
            {
                Console.WriteLine(string.Format("File {0} created.", fileName));
            }
        }

        static async Task CreateHtml(string dataFileName, string htmlFileName)
        {
            string data = File.ReadAllText(dataFileName);
            //dynamic json = JsonConvert.DeserializeObject(data);
            CurrWeather currWeather = JsonConvert.DeserializeObject<CurrWeather>(data);

            string myJs = File.ReadAllText(@"Scripts\JavaScript1.js");

            string template = @"<html><head><title>YGS Weather</title>";
            template += string.Format("<link rel=\"stylesheet\" href=\"https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css\">");
            template += @"<link href='https://fonts.googleapis.com/css?family=Orbitron' rel='stylesheet' type='text/css'>";
            template += string.Format("<script>{0}</script>", myJs);
            template += string.Format("</head>");
            template += string.Format("<body>");
            template += string.Format("<center>");
            template += string.Format("<div id=\"todaysDate\" style=\"font-family:monospace; color:green; font-size:70px;\"></div>");
            template += string.Format("<div style=\"background-color:black; font-family:'Orbitron'; color:#03fc5a; font-size:120px; font-weight:bold; \">{0}°F</div>", currWeather.main.temp);
            template += string.Format("<div style=\"font-family:monospace; color:green; font-size:10px;\">░░░   Feels like {0}°F  ░  Min {1}°F  ░  Max {2}°F   ░░░</div>", currWeather.main.feels_like, currWeather.main.temp_min, currWeather.main.temp_max);
            template += string.Format("<div style=\"font-family:'Orbitron'; color:green; font-size:20px;\">Conditions: {0}</div>", currWeather.weather[0].description);
            template += string.Format("<div>Wind speed: {0}mph Direction {1}° ({2})</div>", currWeather.wind.speed, currWeather.wind.deg, WindDirection(currWeather.wind.deg));
            template += string.Format("<div>Sunrise: {0:hh:mm:ss tt} Sunset: {1:hh:mm:ss tt}</h4>", UnixTimeStampToDateTime(currWeather.sys.sunrise), UnixTimeStampToDateTime(currWeather.sys.sunset));
            template += string.Format("<div style=\"font-family:monospace;font-size:10px;\">Location: {0} Updated: {1}</div>", currWeather.name, UnixTimeStampToDateTime(currWeather.dt));
            template += string.Format("</center>");

            template += @"</body></html>";

            WriteToFile(htmlFileName, template);

            //json2.main.temp;
        }

        static async Task CreateHtml2(string dataFileName, string htmlFileName)
        {
            string data = File.ReadAllText(dataFileName);
            //dynamic json = JsonConvert.DeserializeObject(data);
            CurrWeather currWeather = JsonConvert.DeserializeObject<CurrWeather>(data);

            string myJs = File.ReadAllText(@"Scripts\JavaScript1.js");
            string myHtmlTemplate = File.ReadAllText(@"Templates\TemplatePage1.html");
            myHtmlTemplate = myHtmlTemplate.Replace("{script-location}", myJs);
            myHtmlTemplate = myHtmlTemplate.Replace("{image-id}", currWeather.weather[0].icon);
            myHtmlTemplate = myHtmlTemplate.Replace("{weather-description}", currWeather.weather[0].description);
            myHtmlTemplate = myHtmlTemplate.Replace("{current-temp}", currWeather.main.temp.ToString());
            myHtmlTemplate = myHtmlTemplate.Replace("{max-temp}", currWeather.main.temp_max.ToString());
            myHtmlTemplate = myHtmlTemplate.Replace("{min-temp}", currWeather.main.temp_min.ToString());

            WriteToFile(htmlFileName, myHtmlTemplate);

        }


        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        public static string WindDirection(int degree)
        {
            string direction = "unknown";

            if ((degree >= 348 && degree < 11) || degree == 0)
            {
                direction = "N";
            }
            else if (degree >= 11 && degree < 33)
            {
                direction = "NNE";
            }
            else if (degree >= 33 && degree < 56)
            {
                direction = "NE";
            }
            else if (degree >= 56 && degree < 78)
            {
                direction = "ENE";
            }
            else if (degree >= 78 && degree < 101)
            {
                direction = "E";
            }
            else if (degree >= 101 && degree < 123)
            {
                direction = "ESE";
            }
            else if (degree >= 123 && degree < 146)
            {
                direction = "SE";
            }
            else if (degree >= 146 && degree < 168)
            {
                direction = "SSE";
            }
            else if (degree >= 168 && degree < 191)
            {
                direction = "S";
            }
            else if (degree >= 191 && degree < 213)
            {
                direction = "SSW";
            }
            else if (degree >= 213 && degree < 236)
            {
                direction = "SW";
            }
            else if (degree >= 236 && degree < 258)
            {
                direction = "WSW";
            }
            else if (degree >= 258 && degree < 281)
            {
                direction = "W";
            }
            else if (degree >= 281 && degree < 303)
            {
                direction = "WNW";
            }
            else if (degree >= 303 && degree < 326)
            {
                direction = "NW";
            }
            else if (degree >= 326 && degree < 348)
            {
                direction = "NNW";
            }


            return direction;
        }
    }

}
