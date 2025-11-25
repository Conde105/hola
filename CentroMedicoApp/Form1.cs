using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CentroMedicoApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            altaMedicos prueba =  new altaMedicos();
            prueba.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            altaPacientes altaPacientes = new altaPacientes();
            altaPacientes.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            verMedicos verMedicos = new verMedicos();
            verMedicos.ShowDialog();
        }
        private void button4_Click_1(object sender, EventArgs e)
        {
            verPacientes verPacientes = new verPacientes();
            verPacientes.ShowDialog();
        }

        // Efectos hover para botones
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                btn.Font = new Font(btn.Font.FontFamily, btn.Font.Size + 1, btn.Font.Style);
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            }
        }
    }
}
