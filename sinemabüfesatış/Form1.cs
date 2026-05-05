using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sinemabüfesatış
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int Kasa = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            int misir, bilet, kola, su,toplam;

            misir = Convert.ToInt16(textBox1.Text);
            bilet = Convert.ToInt16(textBox4.Text);
            kola = Convert.ToInt16(textBox2.Text);
            su = Convert.ToInt16(textBox3.Text);

            toplam = misir * 10 + kola * 20 + su * 5 + bilet * 40;

            label10.Text = toplam.ToString() + "TL";

            Kasa = Kasa + toplam;

            label13.Text = Kasa.ToString() + "TL";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            textBox4.Text = " ";
            textBox1.Focus();
        }
    }
}
