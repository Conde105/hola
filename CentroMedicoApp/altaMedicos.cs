using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace CentroMedicoApp
{
    public partial class altaMedicos : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=DESKTOP-SLVBUDI\\SQLEXPRESS;Initial Catalog=CentroMedico;Integrated Security=True");
        public altaMedicos()
        {
            InitializeComponent();
        }
        public bool CaracteresProhibidos(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            return texto.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string dni = txtDni.Text.Trim();
            // Evitar acceder a SelectedItem.ToString() si es null
            string especialidad = cmbEspecialidades.SelectedItem != null ? cmbEspecialidades.SelectedItem.ToString() : string.Empty;
            string telefono = txtTelefono.Text.Trim();
            string email = txtEmail.Text.Trim();

            // DEBUG temporal: mostrar el valor y el resultado de la comprobación
            MessageBox.Show($"DEBUG: nombre='{nombre}'\nCaracteresProhibidos(nombre)={CaracteresProhibidos(nombre)}", "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // comprobaciones o validaciones
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || string.IsNullOrWhiteSpace(dni)
                || string.IsNullOrWhiteSpace(especialidad) || string.IsNullOrWhiteSpace(telefono)
                || string.IsNullOrWhiteSpace(email) || cmbEspecialidades.SelectedItem == null)
                {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }
            if (CaracteresProhibidos(nombre) || CaracteresProhibidos(apellido))
            {
                MessageBox.Show("El nombre y apellido no deben contener caracteres especiales o números.");
                return;
            }
            if (dni.Length != 8 || !dni.All(char.IsDigit))
            {
                MessageBox.Show("El DNI debe tener 8 dígitos numéricos.");
                return;
            }
            if (!telefono.All(char.IsDigit))
            {
                MessageBox.Show("El teléfono debe contener solo números.");
                return;
            }
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("El correo electrónico no es válido.");
                return;
            }
            conexion.Open();
            Medicos nuevoMedico = new Medicos(nombre, apellido, dni, especialidad, telefono, email);
            string consulta = "INSERT INTO Medicos (Nombre, Apellido, Dni, Especialidad, Telefono, Email) " +
                              "VALUES (@Nombre, @Apellido, @Dni, @Especialidad, @Telefono, @Email)";
            SqlCommand comando = new SqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@Nombre", nuevoMedico.Nombre);
            comando.Parameters.AddWithValue("@Apellido", nuevoMedico.Apellido);
            comando.Parameters.AddWithValue("@Dni", nuevoMedico.Dni);
            comando.Parameters.AddWithValue("@Especialidad", nuevoMedico.Especialidad);
            comando.Parameters.AddWithValue("@Telefono", nuevoMedico.Telefono);
            comando.Parameters.AddWithValue("@Email", nuevoMedico.Email);
            comando.ExecuteNonQuery();
            conexion.Close();
            MessageBox.Show("Médico guardado con éxito.");
            Borrar();
        }

        private void Borrar()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDni.Clear();
            cmbEspecialidades.SelectedIndex = -1;
            txtTelefono.Clear();
            txtEmail.Clear();
        }
        private void altaMedicos_Load(object sender, EventArgs e)
        {
            cmbEspecialidades.Items.AddRange(new string[]
            {
                "Cardiología",
                "Dermatología",
                "Neurología",
                "Pediatría",
                "Psiquiatría",
                "Radiología",
                "Ginecología",
                "Oncología"
            });
            cmbEspecialidades.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Borrar();
        }
    }
}
