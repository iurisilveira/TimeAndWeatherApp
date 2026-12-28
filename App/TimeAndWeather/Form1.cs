using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static TimeAndWeather.AppData;
using static TimeAndWeather.Tooling;

namespace TimeAndWeather
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.Refresh();
            int progress = 0;
            progressBar1.Value = 0;
            DateTime tIni = DateTime.Now;
            while (progressBar1.Value < 100) 
            { 
                progressBar1.Value = progress;
                progressBar1.Refresh();
                this.Refresh();
                while (DateTime.Now < tIni.AddMilliseconds(100)) 
                { 
                    //wait
                }
                progress = progress + 10;
                tIni = DateTime.Now;
            }

            Tooling tooling = new Tooling();
            var data = tooling.GetData();
            if (data == null || data.ZipCode == null || data.ZipCode.Length == 0 || data.WeatherDataFolder == null || data.WeatherDataFolder.Length < 3)
            {
                var F = new Settings();
                F.ShowDialog();
                this.Close();
            }
            else
            {
                //var F = new TimeAndWeather();
                var F = new TimeAndWeatherV2();
                F.ShowDialog();
                this.Close();

            }


        }
    }
}
