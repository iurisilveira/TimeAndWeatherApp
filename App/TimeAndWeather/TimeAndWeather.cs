using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeAndWeather
{
    public partial class TimeAndWeather : Form
    {
        CurrWeather currentWeather = new CurrWeather();
        AppData appData = new AppData();
        Color defaultForeColor = Color.WhiteSmoke;

        public TimeAndWeather()
        {
            InitializeComponent();
        }

        private void TimeAndWeather_Load(object sender, EventArgs e)
        {
            GetWeatherData();
            RearrangeObjects();
            timer1.Interval = 1000;
            timer1.Enabled = true;
            btnClose.Focus();

        }

        private void GetWeatherData()
        {
            Tooling tooling = new Tooling();
            appData = tooling.GetData();
            //string filename = Path.Combine(appData.WeatherDataFolder, "WeatherCurrent.dta");
            //string json = File.ReadAllText(filename);
            //currentWeather = JsonConvert.DeserializeObject<CurrWeather>(json);
            currentWeather = tooling.GetCurrWeather(appData.WeatherDataFolder);
            if (currentWeather.main == null)
            {
                appData.SystemMessage = "Unable to obtain weather data.";
                currentWeather.main = new Main(){ feels_like = 0, humidity = 0, pressure = 0, temp = 0, temp_max = 0, temp_min = 0 };
                currentWeather.sys = new Sys() { country = "", id = 0, sunrise = 0, sunset = 0, type = 0 };
                currentWeather.weather = new List<Weather>();
                currentWeather.weather.Add(new Weather() { description = "", icon = "", id = 0, main = "" });
            } else
            {
                appData.SystemMessage = "";

            }
        }

        private void RearrangeObjects()
        {
            /* Form */
            //this.MaximumSize = Screen.PrimaryScreen.WorkingArea.Size;
            //this.Size = new Size(Screen.PrimaryScreen.Bounds.Width -500, Screen.PrimaryScreen.Bounds.Height - 500);
            //this.Refresh();

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;

            this.Height = Screen.PrimaryScreen.WorkingArea.Height;
            this.Width = Screen.PrimaryScreen.WorkingArea.Width;
            this.Location = new Point(0, 0);

            this.BackColor = Color.Black;

            /* Button Settings */
            btnSettings.Text = "Settings";
            btnSettings.Top = this.Height - btnSettings.Height - ((int)(btnSettings.Height * 0.5));
            btnSettings.Left = 40;
            btnSettings.BackColor = Color.FromArgb(0, 0, 50);
            btnSettings.ForeColor = defaultForeColor;

            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.FlatAppearance.BorderSize = 0;

            /* Button Close */
            btnClose.Text = "Close";
            btnClose.Top = this.Height - btnClose.Height - ((int)(btnClose.Height * 0.5));
            btnClose.Left = btnSettings.Left + btnSettings.Width + 50;
            btnClose.BackColor = Color.FromArgb(0, 0, 50);
            btnClose.ForeColor = defaultForeColor;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;


            /* Label Time*/
            Font font = new Font( Name = "Arial", Height = (int)(this.Height * 0.20), GraphicsUnit.Pixel);
            lblTime.Font = font;
            lblTime.Top = 5;
            lblTime.Left = 5;
            lblTime.BackColor = Color.Black;
            lblTime.ForeColor = defaultForeColor;

            /* Label Date*/
            Font font1 = new Font(Name = "Arial", Height = (int)(this.Height * 0.10), GraphicsUnit.Pixel);
            lblDate.Font = font1;
            lblDate.Top = lblTime.Top + lblTime.Height;
            lblDate.Left = lblTime.Left + (int)((lblTime.Width - lblDate.Width)/2);
            lblDate.BackColor = Color.Black;
            lblDate.ForeColor = defaultForeColor;

            /* Label Current Temperture*/
            Font font2 = new Font(Name = "Arial", Height = (int)(this.Height * 0.15), GraphicsUnit.Pixel);
            lblCurrTemprature.Font = font2;
            lblCurrTemprature.Top = lblTime.Top;
            lblCurrTemprature.Left = lblTime.Left + lblTime.Width + 20;
            lblCurrTemprature.BackColor = Color.Black;
            lblCurrTemprature.ForeColor = defaultForeColor;

            /* Label Min Temperture*/
            Font font3 = new Font(Name = "Arial", Height = (int)(this.Height * 0.05), GraphicsUnit.Pixel);
            lblMinTemp.Font = font3;
            lblMinTemp.Top = lblCurrTemprature.Top + lblCurrTemprature.Height + 10;
            lblMinTemp.Left = lblCurrTemprature.Left;
            lblMinTemp.BackColor = Color.Black;
            lblMinTemp.ForeColor = defaultForeColor;

            /* Label Max Temperture*/
            lblMaxTemp.Font = font3;
            lblMaxTemp.Top = lblMinTemp.Top;
            lblMaxTemp.Left = lblMinTemp.Left + lblMinTemp.Width + 10;
            lblMaxTemp.BackColor = Color.Black;
            lblMaxTemp.ForeColor = defaultForeColor;

            /* Label weather*/
            lblWeather.Font = font3;
            lblWeather.Top = lblMinTemp.Top + lblMinTemp.Height;
            lblWeather.Left = lblMinTemp.Left;
            lblWeather.BackColor = Color.Black;
            lblWeather.ForeColor = defaultForeColor;

            /* Label sunrise*/
            lblSunrise.Font = font3;
            lblSunrise.Top = lblWeather.Top + lblWeather.Height;
            lblSunrise.Left = lblWeather.Left;
            lblSunrise.BackColor = Color.Black;
            lblSunrise.ForeColor = defaultForeColor;

            /* Label sunset*/
            lblSunset.Font = font3;
            lblSunset.Top = lblSunrise.Top + lblSunrise.Height;
            lblSunset.Left = lblSunrise.Left;
            lblSunset.BackColor = Color.Black;
            lblSunset.ForeColor = defaultForeColor;

            /* Label System Message*/
            if (appData.SystemMessage.Length>0)
            {
                Font font4 = new Font(Name = "Arial", Height = (int)(this.Height * 0.10), GraphicsUnit.Pixel);

                lblSystemMessage.Font = font4;
                lblSystemMessage.Text = appData.SystemMessage;
                lblSystemMessage.Top = this.Height - lblSystemMessage.Height - 30;
                lblSystemMessage.Left = btnClose.Left + btnClose.Width + 40;
                lblSystemMessage.BackColor = Color.Black;
                lblSystemMessage.ForeColor = defaultForeColor;
                lblSystemMessage.Visible = true;
            }
            else
            {
                lblSystemMessage.Visible = false;
            }


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // reload data each 5 minutes
            int res;
            Math.DivRem(DateTime.Now.Minute, 5, out res);
            if (DateTime.Now.Minute == 0 || res == 0)
            {
                GetWeatherData();
            }

            lblDate.Text = DateTime.Today.ToString("ddd dd MMM").ToUpper();
            lblTime.Text = DateTime.Now.ToShortTimeString();
            lblCurrTemprature.Text = currentWeather.main.temp.ToString() + "\u00B0F";
            lblMaxTemp.Text = "\u21E7 " + currentWeather.main.temp_max.ToString("F1") + "\u00B0F";
            lblMinTemp.Text = "\u21E9 " + currentWeather.main.temp_min.ToString("F1") + "\u00B0F";
            lblWeather.Text = currentWeather.weather[0].description.ToUpper();
            var offsetSunrise = DateTimeOffset.FromUnixTimeSeconds(currentWeather.sys.sunrise);
            var offsetSunset = DateTimeOffset.FromUnixTimeSeconds(currentWeather.sys.sunset);

            var sSunrise = offsetSunrise.ToLocalTime().ToString("t");
            //sSunrise = sSunrise.Substring(sSunrise.IndexOf(" ")+1);
            lblSunrise.Text = "\u263C " + sSunrise;

            var sSunset = offsetSunset.ToLocalTime().ToString("t");
            //sSunset = sSunset.Substring(sSunset.IndexOf(" ") + 1);
            lblSunset.Text = "\u263E " + sSunset;

            RearrangeObjects();
            ChangeForeColor();

        }

        private void ChangeForeColor()
        {
            Color c = defaultForeColor;
            DateTime timeNow = default(DateTime).Add(DateTime.Now.TimeOfDay);
            if (appData.DimDisplay == true)
            {
                //same day times = 5pm to 6pm
                //consecutive day times  9pm to 7am
                if (appData.DimStartTime < appData.DimEndTime) //same day
                {
                    if ((timeNow >= appData.DimStartTime) && (timeNow < appData.DimEndTime))
                    {
                        c = appData.DimColor;
                    }
                }
                else // 21 to 7    22
                {
                    if ((timeNow >= appData.DimStartTime) && (timeNow > appData.DimEndTime) ||
                        (timeNow < appData.DimStartTime) && (timeNow < appData.DimEndTime)
                        )
                    {
                        c = appData.DimColor;
                    }
                }
            }

            foreach (var lbl in this.Controls.OfType<Label>())
            {
                lbl.ForeColor = c;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            var F = new Settings();
            F.ShowDialog();
            timer1.Enabled = true;
            GetWeatherData();
            ChangeForeColor();

        }
    }
}
