using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ucus_rez_uyg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("ROTA: " +  comboBox1.Text + " -" +  comboBox2.Text + " Tarih" +  dateTimePicker1.Text + " Saat" +  maskedTextBox1.Text + "Yolcu Bilgileri--Ad"+ textBox1.Text+ " T.C:"+ maskedTextBox2.Text + " Telefon:"+ maskedTextBox3.Text );
            MessageBox.Show("Yolcu Kaydınız Yapıldı :)");
        }
    }
}
