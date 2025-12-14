using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void mcKalendar_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void btnPotvrdi_Click(object sender, EventArgs e)
        {
            string ImePrezime, mjestoRodjenja, vozackaDozvola, mobilni, spol, fakultet;
            DateTime datumRodjenja, danasnjiDatum;
            ImePrezime = TxtIme.Text;
            mjestoRodjenja = cbMjestoRodenja.SelectedItem.ToString();

            vozackaDozvola = CbB.Text;

            mobilni = MaskedTextBox1.Text;

            if (rbMusko.Checked == true)

                spol = "Muško";

            else

                spol = "Žensko";

            fakultet = LbFakultet.SelectedItem.ToString();

            datumRodjenja = DateTimePicker1.Value;

            danasnjiDatum = DateTime.Now;

            MessageBox.Show("Ime i Prezime:" + ImePrezime + "\ndatum rođenja:" + datumRodjenja.ToShortDateString() + "\nMjesto rođenja: " + mjestoRodjenja + "\nFakultet:" + fakultet + "\nSpol:" + spol +"\nMobilni:" + mobilni + "\nDanasnji datum:" + danasnjiDatum.ToShortDateString() );

        }


    }
}
