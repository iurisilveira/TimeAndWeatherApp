
namespace TimeAndWeather
{
    partial class Settings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtZipCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cboInterfaceColor = new System.Windows.Forms.ComboBox();
            this.txtWeatherDataFolder = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.chkDimDisplay = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtDimStart = new System.Windows.Forms.DateTimePicker();
            this.dtDimEnd = new System.Windows.Forms.DateTimePicker();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.btnPickColor = new System.Windows.Forms.Button();
            this.lblExample = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Location Zip Code:";
            // 
            // txtZipCode
            // 
            this.txtZipCode.Location = new System.Drawing.Point(142, 31);
            this.txtZipCode.Name = "txtZipCode";
            this.txtZipCode.Size = new System.Drawing.Size(100, 20);
            this.txtZipCode.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Interface color:";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(791, 514);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(872, 514);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cboInterfaceColor
            // 
            this.cboInterfaceColor.FormattingEnabled = true;
            this.cboInterfaceColor.Items.AddRange(new object[] {
            "Default",
            "Dark"});
            this.cboInterfaceColor.Location = new System.Drawing.Point(142, 88);
            this.cboInterfaceColor.Name = "cboInterfaceColor";
            this.cboInterfaceColor.Size = new System.Drawing.Size(114, 21);
            this.cboInterfaceColor.TabIndex = 5;
            // 
            // txtWeatherDataFolder
            // 
            this.txtWeatherDataFolder.Location = new System.Drawing.Point(142, 127);
            this.txtWeatherDataFolder.Name = "txtWeatherDataFolder";
            this.txtWeatherDataFolder.Size = new System.Drawing.Size(307, 20);
            this.txtWeatherDataFolder.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 134);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Weather Data Folder:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 196);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Dim Start Time:";
            // 
            // chkDimDisplay
            // 
            this.chkDimDisplay.AutoSize = true;
            this.chkDimDisplay.Location = new System.Drawing.Point(146, 167);
            this.chkDimDisplay.Name = "chkDimDisplay";
            this.chkDimDisplay.Size = new System.Drawing.Size(81, 17);
            this.chkDimDisplay.TabIndex = 9;
            this.chkDimDisplay.Text = "Dim Display";
            this.chkDimDisplay.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 235);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Dim End Time:";
            // 
            // dtDimStart
            // 
            this.dtDimStart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtDimStart.Location = new System.Drawing.Point(142, 190);
            this.dtDimStart.Name = "dtDimStart";
            this.dtDimStart.ShowUpDown = true;
            this.dtDimStart.Size = new System.Drawing.Size(132, 20);
            this.dtDimStart.TabIndex = 11;
            // 
            // dtDimEnd
            // 
            this.dtDimEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtDimEnd.Location = new System.Drawing.Point(142, 229);
            this.dtDimEnd.Name = "dtDimEnd";
            this.dtDimEnd.ShowUpDown = true;
            this.dtDimEnd.Size = new System.Drawing.Size(132, 20);
            this.dtDimEnd.TabIndex = 12;
            // 
            // btnPickColor
            // 
            this.btnPickColor.Location = new System.Drawing.Point(298, 167);
            this.btnPickColor.Name = "btnPickColor";
            this.btnPickColor.Size = new System.Drawing.Size(78, 23);
            this.btnPickColor.TabIndex = 13;
            this.btnPickColor.Text = "Pick Color";
            this.btnPickColor.UseVisualStyleBackColor = true;
            this.btnPickColor.Click += new System.EventHandler(this.btnPickColor_Click);
            // 
            // lblExample
            // 
            this.lblExample.BackColor = System.Drawing.Color.Black;
            this.lblExample.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblExample.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExample.ForeColor = System.Drawing.Color.Silver;
            this.lblExample.Location = new System.Drawing.Point(298, 196);
            this.lblExample.Name = "lblExample";
            this.lblExample.Size = new System.Drawing.Size(132, 34);
            this.lblExample.TabIndex = 14;
            this.lblExample.Text = "Example";
            this.lblExample.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(959, 564);
            this.Controls.Add(this.lblExample);
            this.Controls.Add(this.btnPickColor);
            this.Controls.Add(this.dtDimEnd);
            this.Controls.Add(this.dtDimStart);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.chkDimDisplay);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtWeatherDataFolder);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboInterfaceColor);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtZipCode);
            this.Controls.Add(this.label1);
            this.Name = "Settings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.Settings_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtZipCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ComboBox cboInterfaceColor;
        private System.Windows.Forms.TextBox txtWeatherDataFolder;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkDimDisplay;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtDimStart;
        private System.Windows.Forms.DateTimePicker dtDimEnd;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button btnPickColor;
        private System.Windows.Forms.Label lblExample;
    }
}