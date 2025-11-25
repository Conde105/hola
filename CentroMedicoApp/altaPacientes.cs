using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CentroMedicoApp
{
    public partial class altaPacientes : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=DESKTOP-SLVBUDI\\SQLEXPRESS;Initial Catalog=CentroMedico;Integrated Security=True");
        public altaPacientes()
        {
            InitializeComponent();
        }
        private bool CaracteresProhibidos(string texto)
        {
            string caracteresProhibidos = @"[@#\$%&*_-";
            return Regex.IsMatch(texto, "[" + Regex.Escape(caracteresProhibidos) + "]");

        }
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string dni = txtDni.Text;
            string telefono = txtTelefono.Text;
            DateTime fechaNacimiento = dtpFechaNac.Value.Date;
            string email = txtEmail.Text;

            // comprobaciones o validaciones
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || string.IsNullOrWhiteSpace(dni)
                || string.IsNullOrWhiteSpace(telefono) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }
            if (CaracteresProhibidos(nombre) || CaracteresProhibidos(apellido))
            {
                MessageBox.Show("El nombre y apellido no deben contener caracteres especiales.");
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
            Pacientes nuevoPaciente = new Pacientes(nombre, apellido, dni, fechaNacimiento, telefono, email);
            string consulta = "INSERT INTO Pacientes (Nombre, Apellido, Dni, fechaNacimiento, Telefono, Email) " +
                              "VALUES (@Nombre, @Apellido, @Dni, @FechaNacimiento, @Telefono, @Email)";
            SqlCommand comando = new SqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@Nombre", nuevoPaciente.Nombre);
            comando.Parameters.AddWithValue("@Apellido", nuevoPaciente.Apellido);
            comando.Parameters.AddWithValue("@Dni", nuevoPaciente.Dni);
            comando.Parameters.AddWithValue("@FechaNacimiento", nuevoPaciente.FechaNacimiento);
            comando.Parameters.AddWithValue("@Telefono", nuevoPaciente.Telefono);
            comando.Parameters.AddWithValue("@Email", nuevoPaciente.Email);
            comando.ExecuteNonQuery();
            conexion.Close();
            MessageBox.Show("Paciente guardado con éxito.");
            Borrar();
        }
        private void Borrar()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDni.Clear();
            dtpFechaNac.Value = DateTime.Now;
            txtTelefono.Clear();
            txtEmail.Clear();
        }
    }
}
