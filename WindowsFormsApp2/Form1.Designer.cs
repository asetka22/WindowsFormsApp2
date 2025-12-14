namespace WindowsFormsApp2
{
    partial class Form1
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
            this.LbFakultet = new System.Windows.Forms.ListBox();
            this.Label8 = new System.Windows.Forms.Label();
            this.rbMusko = new System.Windows.Forms.RadioButton();
            this.rbZensko = new System.Windows.Forms.RadioButton();
            this.Label7 = new System.Windows.Forms.Label();
            this.MaskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.Nuplspit = new System.Windows.Forms.NumericUpDown();
            this.Label5 = new System.Windows.Forms.Label();
            this.CbC = new System.Windows.Forms.CheckBox();
            this.CbB = new System.Windows.Forms.CheckBox();
            this.CbA = new System.Windows.Forms.CheckBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.Label3 = new System.Windows.Forms.Label();
            this.cbMjestoRodenja = new System.Windows.Forms.ComboBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.TxtIme = new System.Windows.Forms.TextBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.btnPotvrdi = new System.Windows.Forms.Button();
            this.mcKalendar = new System.Windows.Forms.MonthCalendar();
            ((System.ComponentModel.ISupportInitialize)(this.Nuplspit)).BeginInit();
            this.SuspendLayout();
            // 
            // LbFakultet
            // 
            this.LbFakultet.FormattingEnabled = true;
            this.LbFakultet.ItemHeight = 16;
            this.LbFakultet.Items.AddRange(new object[] {
            "FESB",
            "PMF",
            "Ekonomski",
            "Pravni",
            "Građevinski",
            "Medicinski",
            "DIF"});
            this.LbFakultet.Location = new System.Drawing.Point(88, 233);
            this.LbFakultet.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.LbFakultet.Name = "LbFakultet";
            this.LbFakultet.Size = new System.Drawing.Size(164, 84);
            this.LbFakultet.TabIndex = 39;
            // 
            // Label8
            // 
            this.Label8.AutoSize = true;
            this.Label8.Location = new System.Drawing.Point(16, 229);
            this.Label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(57, 16);
            this.Label8.TabIndex = 38;
            this.Label8.Text = "Fakultet:";
            // 
            // rbMusko
            // 
            this.rbMusko.AutoSize = true;
            this.rbMusko.Location = new System.Drawing.Point(159, 204);
            this.rbMusko.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbMusko.Name = "rbMusko";
            this.rbMusko.Size = new System.Drawing.Size(68, 20);
            this.rbMusko.TabIndex = 37;
            this.rbMusko.TabStop = true;
            this.rbMusko.Text = "Muško";
            this.rbMusko.UseVisualStyleBackColor = true;
            // 
            // rbZensko
            // 
            this.rbZensko.AutoSize = true;
            this.rbZensko.Location = new System.Drawing.Point(69, 204);
            this.rbZensko.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbZensko.Name = "rbZensko";
            this.rbZensko.Size = new System.Drawing.Size(73, 20);
            this.rbZensko.TabIndex = 36;
            this.rbZensko.TabStop = true;
            this.rbZensko.Text = "Žensko";
            this.rbZensko.UseVisualStyleBackColor = true;
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Location = new System.Drawing.Point(20, 204);
            this.Label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(38, 16);
            this.Label7.TabIndex = 35;
            this.Label7.Text = "Spol:";
            // 
            // MaskedTextBox1
            // 
            this.MaskedTextBox1.Location = new System.Drawing.Point(81, 167);
            this.MaskedTextBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaskedTextBox1.Mask = "(900) 000-00-00";
            this.MaskedTextBox1.Name = "MaskedTextBox1";
            this.MaskedTextBox1.Size = new System.Drawing.Size(132, 22);
            this.MaskedTextBox1.TabIndex = 34;
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Location = new System.Drawing.Point(16, 171);
            this.Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(53, 16);
            this.Label6.TabIndex = 33;
            this.Label6.Text = "Mobilni:";
            // 
            // Nuplspit
            // 
            this.Nuplspit.Location = new System.Drawing.Point(145, 139);
            this.Nuplspit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Nuplspit.Name = "Nuplspit";
            this.Nuplspit.Size = new System.Drawing.Size(91, 22);
            this.Nuplspit.TabIndex = 32;
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Location = new System.Drawing.Point(15, 139);
            this.Label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(118, 16);
            this.Label5.TabIndex = 31;
            this.Label5.Text = "Ukupan broj ispita:";
            // 
            // CbC
            // 
            this.CbC.AutoSize = true;
            this.CbC.Location = new System.Drawing.Point(249, 110);
            this.CbC.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CbC.Name = "CbC";
            this.CbC.Size = new System.Drawing.Size(38, 20);
            this.CbC.TabIndex = 30;
            this.CbC.Text = "C";
            this.CbC.UseVisualStyleBackColor = true;
            // 
            // CbB
            // 
            this.CbB.AutoSize = true;
            this.CbB.Location = new System.Drawing.Point(197, 110);
            this.CbB.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CbB.Name = "CbB";
            this.CbB.Size = new System.Drawing.Size(38, 20);
            this.CbB.TabIndex = 29;
            this.CbB.Text = "B";
            this.CbB.UseVisualStyleBackColor = true;
            // 
            // CbA
            // 
            this.CbA.AutoSize = true;
            this.CbA.Location = new System.Drawing.Point(145, 108);
            this.CbA.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CbA.Name = "CbA";
            this.CbA.Size = new System.Drawing.Size(38, 20);
            this.CbA.TabIndex = 28;
            this.CbA.Text = "A";
            this.CbA.UseVisualStyleBackColor = true;
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Location = new System.Drawing.Point(15, 108);
            this.Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(114, 16);
            this.Label4.TabIndex = 27;
            this.Label4.Text = "Vozačka dozvola:";
            // 
            // DateTimePicker1
            // 
            this.DateTimePicker1.Location = new System.Drawing.Point(117, 74);
            this.DateTimePicker1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DateTimePicker1.Name = "DateTimePicker1";
            this.DateTimePicker1.Size = new System.Drawing.Size(268, 22);
            this.DateTimePicker1.TabIndex = 26;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Location = new System.Drawing.Point(15, 74);
            this.Label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(98, 16);
            this.Label3.TabIndex = 25;
            this.Label3.Text = "Datum rođenja:";
            // 
            // cbMjestoRodenja
            // 
            this.cbMjestoRodenja.FormattingEnabled = true;
            this.cbMjestoRodenja.Items.AddRange(new object[] {
            "Split",
            "Solin",
            "Dugopolje",
            "Zadar",
            "Imotski",
            "Sinj"});
            this.cbMjestoRodenja.Location = new System.Drawing.Point(119, 39);
            this.cbMjestoRodenja.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbMjestoRodenja.Name = "cbMjestoRodenja";
            this.cbMjestoRodenja.Size = new System.Drawing.Size(267, 24);
            this.cbMjestoRodenja.TabIndex = 24;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(15, 43);
            this.Label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(99, 16);
            this.Label2.TabIndex = 23;
            this.Label2.Text = "Mjesto rodenja:";
            // 
            // TxtIme
            // 
            this.TxtIme.Location = new System.Drawing.Point(119, 7);
            this.TxtIme.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TxtIme.Name = "TxtIme";
            this.TxtIme.Size = new System.Drawing.Size(265, 22);
            this.TxtIme.TabIndex = 22;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(16, 11);
            this.Label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(89, 16);
            this.Label1.TabIndex = 21;
            this.Label1.Text = "Ime i prezime:";
            // 
            // btnPotvrdi
            // 
            this.btnPotvrdi.Location = new System.Drawing.Point(260, 233);
            this.btnPotvrdi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPotvrdi.Name = "btnPotvrdi";
            this.btnPotvrdi.Size = new System.Drawing.Size(100, 85);
            this.btnPotvrdi.TabIndex = 40;
            this.btnPotvrdi.Text = "Potvrdi";
            this.btnPotvrdi.UseVisualStyleBackColor = true;
            this.btnPotvrdi.Click += new System.EventHandler(this.btnPotvrdi_Click);
            // 
            // mcKalendar
            // 
            this.mcKalendar.CalendarDimensions = new System.Drawing.Size(1, 2);
            this.mcKalendar.Dock = System.Windows.Forms.DockStyle.Right;
            this.mcKalendar.Location = new System.Drawing.Point(833, 0);
            this.mcKalendar.Name = "mcKalendar";
            this.mcKalendar.TabIndex = 41;
            this.mcKalendar.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.mcKalendar_DateChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.mcKalendar);
            this.Controls.Add(this.btnPotvrdi);
            this.Controls.Add(this.LbFakultet);
            this.Controls.Add(this.Label8);
            this.Controls.Add(this.rbMusko);
            this.Controls.Add(this.rbZensko);
            this.Controls.Add(this.Label7);
            this.Controls.Add(this.MaskedTextBox1);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.Nuplspit);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.CbC);
            this.Controls.Add(this.CbB);
            this.Controls.Add(this.CbA);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.DateTimePicker1);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.cbMjestoRodenja);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.TxtIme);
            this.Controls.Add(this.Label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.Nuplspit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.ListBox LbFakultet;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.RadioButton rbMusko;
        internal System.Windows.Forms.RadioButton rbZensko;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.MaskedTextBox MaskedTextBox1;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.NumericUpDown Nuplspit;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.CheckBox CbC;
        internal System.Windows.Forms.CheckBox CbB;
        internal System.Windows.Forms.CheckBox CbA;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.DateTimePicker DateTimePicker1;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.ComboBox cbMjestoRodenja;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.TextBox TxtIme;
        internal System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Button btnPotvrdi;
        private System.Windows.Forms.MonthCalendar mcKalendar;
    }
}

