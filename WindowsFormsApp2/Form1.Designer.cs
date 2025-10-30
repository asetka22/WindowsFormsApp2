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
            ((System.ComponentModel.ISupportInitialize)(this.Nuplspit)).BeginInit();
            this.SuspendLayout();
            // 
            // LbFakultet
            // 
            this.LbFakultet.FormattingEnabled = true;
            this.LbFakultet.Items.AddRange(new object[] {
            "FESB",
            "PMF",
            "Ekonomski",
            "Pravni",
            "Građevinski",
            "Medicinski",
            "DIF"});
            this.LbFakultet.Location = new System.Drawing.Point(66, 189);
            this.LbFakultet.Name = "LbFakultet";
            this.LbFakultet.Size = new System.Drawing.Size(124, 69);
            this.LbFakultet.TabIndex = 39;
            // 
            // Label8
            // 
            this.Label8.AutoSize = true;
            this.Label8.Location = new System.Drawing.Point(12, 186);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(48, 13);
            this.Label8.TabIndex = 38;
            this.Label8.Text = "Fakultet:";
            // 
            // rbMusko
            // 
            this.rbMusko.AutoSize = true;
            this.rbMusko.Location = new System.Drawing.Point(119, 166);
            this.rbMusko.Name = "rbMusko";
            this.rbMusko.Size = new System.Drawing.Size(57, 17);
            this.rbMusko.TabIndex = 37;
            this.rbMusko.TabStop = true;
            this.rbMusko.Text = "Muško";
            this.rbMusko.UseVisualStyleBackColor = true;
            // 
            // rbZensko
            // 
            this.rbZensko.AutoSize = true;
            this.rbZensko.Location = new System.Drawing.Point(52, 166);
            this.rbZensko.Name = "rbZensko";
            this.rbZensko.Size = new System.Drawing.Size(61, 17);
            this.rbZensko.TabIndex = 36;
            this.rbZensko.TabStop = true;
            this.rbZensko.Text = "Žensko";
            this.rbZensko.UseVisualStyleBackColor = true;
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Location = new System.Drawing.Point(15, 166);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(31, 13);
            this.Label7.TabIndex = 35;
            this.Label7.Text = "Spol:";
            // 
            // MaskedTextBox1
            // 
            this.MaskedTextBox1.Location = new System.Drawing.Point(61, 136);
            this.MaskedTextBox1.Mask = "(900) 000-00-00";
            this.MaskedTextBox1.Name = "MaskedTextBox1";
            this.MaskedTextBox1.Size = new System.Drawing.Size(100, 20);
            this.MaskedTextBox1.TabIndex = 34;
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Location = new System.Drawing.Point(12, 139);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(43, 13);
            this.Label6.TabIndex = 33;
            this.Label6.Text = "Mobilni:";
            // 
            // Nuplspit
            // 
            this.Nuplspit.Location = new System.Drawing.Point(109, 113);
            this.Nuplspit.Name = "Nuplspit";
            this.Nuplspit.Size = new System.Drawing.Size(68, 20);
            this.Nuplspit.TabIndex = 32;
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Location = new System.Drawing.Point(11, 113);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(95, 13);
            this.Label5.TabIndex = 31;
            this.Label5.Text = "Ukupan broj ispita:";
            // 
            // CbC
            // 
            this.CbC.AutoSize = true;
            this.CbC.Location = new System.Drawing.Point(187, 89);
            this.CbC.Name = "CbC";
            this.CbC.Size = new System.Drawing.Size(33, 17);
            this.CbC.TabIndex = 30;
            this.CbC.Text = "C";
            this.CbC.UseVisualStyleBackColor = true;
            // 
            // CbB
            // 
            this.CbB.AutoSize = true;
            this.CbB.Location = new System.Drawing.Point(148, 89);
            this.CbB.Name = "CbB";
            this.CbB.Size = new System.Drawing.Size(33, 17);
            this.CbB.TabIndex = 29;
            this.CbB.Text = "B";
            this.CbB.UseVisualStyleBackColor = true;
            // 
            // CbA
            // 
            this.CbA.AutoSize = true;
            this.CbA.Location = new System.Drawing.Point(109, 88);
            this.CbA.Name = "CbA";
            this.CbA.Size = new System.Drawing.Size(33, 17);
            this.CbA.TabIndex = 28;
            this.CbA.Text = "A";
            this.CbA.UseVisualStyleBackColor = true;
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Location = new System.Drawing.Point(11, 88);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(92, 13);
            this.Label4.TabIndex = 27;
            this.Label4.Text = "Vozačka dozvola:";
            // 
            // DateTimePicker1
            // 
            this.DateTimePicker1.Location = new System.Drawing.Point(88, 60);
            this.DateTimePicker1.Name = "DateTimePicker1";
            this.DateTimePicker1.Size = new System.Drawing.Size(202, 20);
            this.DateTimePicker1.TabIndex = 26;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Location = new System.Drawing.Point(11, 60);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(80, 13);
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
            this.cbMjestoRodenja.Location = new System.Drawing.Point(89, 32);
            this.cbMjestoRodenja.Name = "cbMjestoRodenja";
            this.cbMjestoRodenja.Size = new System.Drawing.Size(201, 21);
            this.cbMjestoRodenja.TabIndex = 24;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(11, 35);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(79, 13);
            this.Label2.TabIndex = 23;
            this.Label2.Text = "Mjesto rodenja:";
            // 
            // TxtIme
            // 
            this.TxtIme.Location = new System.Drawing.Point(89, 6);
            this.TxtIme.Name = "TxtIme";
            this.TxtIme.Size = new System.Drawing.Size(200, 20);
            this.TxtIme.TabIndex = 22;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(12, 9);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(71, 13);
            this.Label1.TabIndex = 21;
            this.Label1.Text = "Ime i prezime:";
            // 
            // btnPotvrdi
            // 
            this.btnPotvrdi.Location = new System.Drawing.Point(187, 189);
            this.btnPotvrdi.Name = "btnPotvrdi";
            this.btnPotvrdi.Size = new System.Drawing.Size(75, 69);
            this.btnPotvrdi.TabIndex = 40;
            this.btnPotvrdi.Text = "Potvrdi";
            this.btnPotvrdi.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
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
    }
}

