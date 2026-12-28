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
    public partial class TimeAndWeatherV2 : Form
    {
        CurrWeather currentWeather = new CurrWeather();
        AppData appData = new AppData();
        Color defaultForeColor = Color.WhiteSmoke;
        private TableLayoutPanel _rootGrid;
        private TableLayoutPanel _leftGrid;
        private TableLayoutPanel _rightGrid;
        private TableLayoutPanel _tempRangeGrid;
        private TableLayoutPanel _sunGrid;
        private FlowLayoutPanel _buttonBar;
        private Size _lastLayoutSize = Size.Empty;
        private readonly Dictionary<string, Font> _fontCache = new Dictionary<string, Font>();

        public TimeAndWeatherV2()
        {
            InitializeComponent();
        }

        //lblTime.Font = GetFittedFont(lblTime.Text, "Segoe UI", lblTime.ClientSize.Width, lblTime.ClientSize.Height, FontStyle.Bold);
        private Font GetFittedFont(string text, string familyName, int maxWidth, int maxHeight, FontStyle style = FontStyle.Regular)
        {
            maxWidth = Math.Max(20, maxWidth);
            maxHeight = Math.Max(12, maxHeight);

            string safeText = string.IsNullOrWhiteSpace(text) ? "88:88 PM" : text;
            int minSize = 10;
            int bestSize = Math.Max(minSize, maxHeight);

            int low = minSize, high = bestSize;
            while (low <= high)
            {
                int mid = (low + high) / 2;
                using (var candidate = new Font(familyName, mid, style, GraphicsUnit.Pixel))
                {
                    Size measured = TextRenderer.MeasureText(
                        safeText,
                        candidate,
                        new Size(maxWidth, int.MaxValue),
                        TextFormatFlags.NoPadding | TextFormatFlags.WordBreak);

                    if (measured.Width <= maxWidth && measured.Height <= maxHeight)
                    {
                        bestSize = mid;
                        low = mid + 1;
                    }
                    else
                    {
                        high = mid - 1;
                    }
                }
            }

            string cacheKey = $"{familyName}|{style}|{bestSize}";
            if (!_fontCache.TryGetValue(cacheKey, out Font font))
            {
                font = new Font(familyName, bestSize, style, GraphicsUnit.Pixel);
                _fontCache[cacheKey] = font;
            }
            return font;
        }


        private void TimeAndWeatherV2_Load(object sender, EventArgs e)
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
                currentWeather.main = new Main() { feels_like = 0, humidity = 0, pressure = 0, temp = 0, temp_max = 0, temp_min = 0 };
                currentWeather.sys = new Sys() { country = "", id = 0, sunrise = 0, sunset = 0, type = 0 };
                currentWeather.weather = new List<Weather>();
                currentWeather.weather.Add(new Weather() { description = "", icon = "", id = 0, main = "" });
            }
            else
            {
                appData.SystemMessage = "";

            }
        }

        private void BuildLayoutPanels()
        {
            if (_rootGrid != null) return;

            _rootGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(10, 12, 16),
                Padding = new Padding(28, 22, 28, 18),
                ColumnCount = 2,
                RowCount = 2
            };
            _rootGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            _rootGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            _rootGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 86F));
            _rootGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));

            // Left column: Time + Date
            _leftGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 18, 0),
                ColumnCount = 1,
                RowCount = 2
            };
            _leftGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _leftGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 72F));
            _leftGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));

            PrepLabel(lblTime, ContentAlignment.MiddleLeft);
            PrepLabel(lblDate, ContentAlignment.TopLeft);
            _leftGrid.Controls.Add(lblTime, 0, 0);
            _leftGrid.Controls.Add(lblDate, 0, 1);

            // Right column: Current Temp, Min/Max, Condition, Sunrise/Sunset
            _rightGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(18, 0, 0, 0),
                ColumnCount = 1,
                RowCount = 4
            };
            _rightGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rightGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            _rightGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 19F));
            _rightGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            _rightGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 19F));

            _tempRangeGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
            _tempRangeGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _tempRangeGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            PrepLabel(lblMinTemp, ContentAlignment.MiddleLeft);
            PrepLabel(lblMaxTemp, ContentAlignment.MiddleLeft);
            _tempRangeGrid.Controls.Add(lblMinTemp, 0, 0);
            _tempRangeGrid.Controls.Add(lblMaxTemp, 1, 0);

            _sunGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
            _sunGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _sunGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            PrepLabel(lblSunrise, ContentAlignment.MiddleLeft);
            PrepLabel(lblSunset, ContentAlignment.MiddleLeft);
            _sunGrid.Controls.Add(lblSunrise, 0, 0);
            _sunGrid.Controls.Add(lblSunset, 1, 0);

            PrepLabel(lblCurrTemprature, ContentAlignment.MiddleLeft);
            PrepLabel(lblWeather, ContentAlignment.MiddleLeft);
            _rightGrid.Controls.Add(lblCurrTemprature, 0, 0);
            _rightGrid.Controls.Add(_tempRangeGrid, 0, 1);
            _rightGrid.Controls.Add(lblWeather, 0, 2);
            _rightGrid.Controls.Add(_sunGrid, 0, 3);

            // Bottom bar: buttons pinned left, system message right
            var bottomGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 10, 0, 0)
            };
            bottomGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottomGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            _buttonBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = false,
                Margin = Padding.Empty
            };
            ConfigureBottomButton(btnSettings);
            ConfigureBottomButton(btnClose);
            _buttonBar.Controls.Add(btnSettings);
            _buttonBar.Controls.Add(btnClose);

            PrepLabel(lblSystemMessage, ContentAlignment.MiddleLeft);
            lblSystemMessage.Margin = new Padding(24, 0, 0, 0);

            bottomGrid.Controls.Add(_buttonBar, 0, 0);
            bottomGrid.Controls.Add(lblSystemMessage, 1, 0);

            _rootGrid.Controls.Add(_leftGrid, 0, 0);
            _rootGrid.Controls.Add(_rightGrid, 1, 0);
            _rootGrid.Controls.Add(bottomGrid, 0, 1);
            _rootGrid.SetColumnSpan(bottomGrid, 2);

            Controls.Add(_rootGrid);
        }

        private void PrepLabel(Label lbl, ContentAlignment align)
        {
            lbl.AutoSize = false;
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = align;
            lbl.Margin = Padding.Empty;
            lbl.UseCompatibleTextRendering = false;
        }

        private void ConfigureBottomButton(Button btn)
        {
            btn.Size = new Size(120, 48);
            btn.Margin = new Padding(0, 0, 16, 0);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(65, 85, 120);
            btn.BackColor = Color.FromArgb(22, 32, 54);
            btn.ForeColor = defaultForeColor;
        }

        private void RearrangeObjects()
        {
            BuildLayoutPanels();

            var screen = Screen.FromControl(this);
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = screen.Bounds;

            if (ClientSize == _lastLayoutSize) return;
            _lastLayoutSize = ClientSize;

            lblTime.Font = GetFittedFont(" 99:99 AM ", "Segoe UI", lblTime.ClientSize.Width, lblTime.ClientSize.Height, FontStyle.Bold);
            lblDate.Font = GetFittedFont(lblDate.Text, "Segoe UI", lblDate.ClientSize.Width, lblDate.ClientSize.Height);
            lblCurrTemprature.Font = GetFittedFont(lblCurrTemprature.Text, "Segoe UI", lblCurrTemprature.ClientSize.Width, lblCurrTemprature.ClientSize.Height, FontStyle.Bold);
            lblMinTemp.Font = GetFittedFont(lblMinTemp.Text, "Segoe UI", lblMinTemp.ClientSize.Width, lblMinTemp.ClientSize.Height);
            lblMaxTemp.Font = GetFittedFont(lblMaxTemp.Text, "Segoe UI", lblMaxTemp.ClientSize.Width, lblMaxTemp.ClientSize.Height);
            lblWeather.Font = GetFittedFont(lblWeather.Text, "Segoe UI", lblWeather.ClientSize.Width, lblWeather.ClientSize.Height);
            lblSunrise.Font = GetFittedFont(lblSunrise.Text, "Segoe UI", lblSunrise.ClientSize.Width, lblSunrise.ClientSize.Height);
            lblSunset.Font = GetFittedFont(lblSunset.Text, "Segoe UI", lblSunset.ClientSize.Width, lblSunset.ClientSize.Height);

            lblSystemMessage.Visible = !string.IsNullOrWhiteSpace(appData.SystemMessage);
            if (lblSystemMessage.Visible)
            {
                lblSystemMessage.Text = appData.SystemMessage;
                lblSystemMessage.Font = GetFittedFont(lblSystemMessage.Text, "Segoe UI", lblSystemMessage.ClientSize.Width, lblSystemMessage.ClientSize.Height);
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

            if (_rootGrid != null)
            {
                SetForeColor(_rootGrid, c);
            }

        }

        private void SetForeColor(Control parent, Color color)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Label label)
                {
                    label.ForeColor = color;
                }

                if (control.HasChildren)
                {
                    SetForeColor(control, color);
                }
            }

        }

        private void xbtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void xbtnSettings_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            var F = new Settings();
            F.ShowDialog();
            timer1.Enabled = true;
            GetWeatherData();
            ChangeForeColor();

        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSettings_Click_1(object sender, EventArgs e)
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
