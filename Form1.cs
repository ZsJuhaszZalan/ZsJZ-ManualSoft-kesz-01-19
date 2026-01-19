using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZsJZ_ManualSoft
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ControlBox = false;
            this.ResumeLayout(false);
            BackColor = Color.LightBlue;
            button1.BackColor = Color.Red;


            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Mikro")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("mikro.pdf") { UseShellExecute = true });

            else if (comboBox1.Text == "Laptop")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("laptop.pdf") { UseShellExecute = true });

            else if (comboBox1.Text == "Hűtő")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("huto.pdf") { UseShellExecute = true });

            else if (comboBox1.Text == "Légkondi")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("legkondi.pdf") { UseShellExecute = true });

            else if (comboBox1.Text == "Monitor")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("monitor.pdf") { UseShellExecute = true });

            else if (comboBox1.Text == "Mosogatógép")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("mosogatogep.pdf") { UseShellExecute = true });

            else if (comboBox1.Text == "Projektor")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("projektor.pdf") { UseShellExecute = true });

            else if (comboBox1.Text == "Tablet")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("tablet.pdf") { UseShellExecute = true });

            else if (comboBox1.Text == "Telefon")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("telefon.pdf") { UseShellExecute = true });

            else if (comboBox1.Text == "TV")
                System.Diagnostics.Process.Start(
                    new ProcessStartInfo("tv.pdf") { UseShellExecute = true });
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void label3_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("hutokep.jpg");
        }
        private void label4_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("laptopkep.jpg");
        }
        private void label5_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("legkondikep.jpg");
        }
        private void label6_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("mikrokep.jpg");
        }
        private void label12_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("tvkep.jpg");
        }
        private void label7_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("monitorkep.jpg");
        }
        private void label14_Click(object sender, EventArgs e)
        {
            MessageBox.Show("A nevekre!");
        }
        private void label15_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("projektorkep.jpg");
        }
        private void label16_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("mosogepkep.jpg");
        }
        private void label17_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("tabletkep.jpg");
        }
        private void label18_Click(object sender, EventArgs e)
        {
            pictureBox1.Load("telefonkep.jpg");
        }
    }
}
