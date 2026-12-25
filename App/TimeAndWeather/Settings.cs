using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeAndWeather
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool valid = true;
            string msg = "";
            if (txtZipCode.Text.Length < 5)
            {
                valid = false;
                msg = "Invalid zip code";
            }
            if (cboInterfaceColor.SelectedIndex<0)
            {
                valid = false;
                msg = "Invalid interface color selection";
            }
            if (txtWeatherDataFolder.Text.Length < 3)
            {
                valid = false;
                msg = "Invalid weather Data Folder";
            }
            if (valid)
            {
                Tooling tooling = new Tooling();
                AppData appData = new AppData();
                appData.ZipCode = txtZipCode.Text;
                appData.InterfaceColor = cboInterfaceColor.SelectedItem.ToString();
                appData.WeatherDataFolder = txtWeatherDataFolder.Text;
                appData.DimDisplay = chkDimDisplay.Checked;
                appData.DimStartTime = default(DateTime).Add(dtDimStart.Value.TimeOfDay);
                appData.DimEndTime = default(DateTime).Add(dtDimEnd.Value.TimeOfDay);
                appData.DimColor = colorDialog1.Color;
                tooling.SaveData(appData);
                this.Close();
            } else
            {
                MessageBox.Show(msg, "Unable to save",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
            }
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            Tooling tooling = new Tooling();
            AppData appData = tooling.GetData();
            if (appData != null)
            {
                txtZipCode.Text = appData.ZipCode;
                cboInterfaceColor.SelectedItem = appData.InterfaceColor;
                txtWeatherDataFolder.Text = appData.WeatherDataFolder;
                chkDimDisplay.Checked = appData.DimDisplay;
                if (appData.DimStartTime < dtDimStart.MinDate)
                {
                    dtDimStart.Value = dtDimStart.MinDate.Add(appData.DimStartTime.TimeOfDay);
                }
                else
                {
                    dtDimStart.Value = appData.DimStartTime;
                }
                if (appData.DimEndTime < dtDimEnd.MinDate)
                {
                    dtDimEnd.Value = dtDimEnd.MinDate.Add(appData.DimEndTime.TimeOfDay);
                }
                else
                {
                    dtDimEnd.Value = appData.DimEndTime;
                }
                lblExample.ForeColor = appData.DimColor;
                colorDialog1.Color = appData.DimColor;
            }
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            var c = colorDialog1.Color;
            if (c != null) 
            {
                lblExample.ForeColor = c;
            }

        }
    }
}
