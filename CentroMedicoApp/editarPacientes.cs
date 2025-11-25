using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
// using System.Windows.Forms; // Línea duplicada, eliminada en la práctica

namespace CentroMedicoApp
{
    public partial class editarPacientes : Form
    {
        private verPacientes _formularioPadre;
        private int _idPaciente; // ⬅️ 1. Variable privada para guardar el ID del paciente

        public editarPacientes(verPacientes formularioPadre)
        {
            InitializeComponent();
            _formularioPadre = formularioPadre;
        }

        // Método CargarDatosPaciente modificado para recibir el ID
        public void CargarDatosPaciente(string nombre, string apellido, string dni, string fechaNacimiento, string telefono, string email, string id) // ⬅️ Recibe el ID
        {
            // 2. Guardar el ID en la variable de clase
            if (int.TryParse(id, out int pacienteId))
            {
                _idPaciente = pacienteId;
            }
            else
            {
                MessageBox.Show("Error al cargar el ID del paciente.", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtNombre.Text = nombre;
            txtApellido.Text = apellido;
            txtDni.Text = dni;
            txtTelefono.Text = telefono;
            dtpFechaNac.Value = Convert.ToDateTime(fechaNacimiento);
            txtEmail.Text = email;

            // Opcional: Para evitar confusiones, puedes bloquear el campo DNI:
            // txtDni.ReadOnly = true; 
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            string cadenaConexion = "Data Source=DESKTOP-SLVBUDI\\SQLEXPRESS;Initial Catalog=CentroMedico;Integrated Security=True";

            // --- 1. RECOLECCIÓN Y VALIDACIÓN DE DATOS ---
            string nuevoDni = txtDni.Text.Trim(); // El DNI ya no se usa para el WHERE, pero sí se puede actualizar.
            string nuevoNombre = txtNombre.Text.Trim();
            string nuevoApellido = txtApellido.Text.Trim();
            string nuevoTelefono = txtTelefono.Text.Trim();
            string nuevoEmail = txtEmail.Text.Trim();
            DateTime fechaNacimiento = dtpFechaNac.Value.Date;

            // Validación básica
            if (string.IsNullOrEmpty(nuevoNombre) || string.IsNullOrEmpty(nuevoApellido) || string.IsNullOrEmpty(nuevoDni))
            {
                MessageBox.Show("DNI, Nombre y Apellido son campos obligatorios.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_idPaciente <= 0)
            {
                MessageBox.Show("Error: ID de paciente no cargado correctamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // --- 2. COMANDO SQL DE ACTUALIZACIÓN ---
            string sql = @"
                UPDATE Pacientes 
                SET Nombre = @Nombre, 
                    Apellido = @Apellido, 
                    Dni = @Dni,                     -- ⬅️ Incluimos el DNI para permitir su cambio
                    FechaNacimiento = @FechaNacimiento, 
                    Telefono = @Telefono, 
                    Email = @Email 
                WHERE id_paciente = @id_paciente"; // ⬅️ CLAVE: Usamos el ID en la cláusula WHERE

            // --- 3. EJECUCIÓN DE LA BASE DE DATOS ---
            try
            {
                using (SqlConnection connection = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        // Asignación de Parámetros
                        command.Parameters.AddWithValue("@Nombre", nuevoNombre);
                        command.Parameters.AddWithValue("@Apellido", nuevoApellido);
                        command.Parameters.AddWithValue("@Dni", nuevoDni);             // ⬅️ Nuevo parámetro (para el campo Dni)
                        command.Parameters.AddWithValue("@FechaNacimiento", fechaNacimiento);

                        // Manejar posible valor NULL en Telefono
                        command.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(nuevoTelefono) ? (object)DBNull.Value : nuevoTelefono);

                        command.Parameters.AddWithValue("@Email", nuevoEmail);

                        // ⬅️ CLAVE: Nuevo parámetro para la condición WHERE
                        command.Parameters.AddWithValue("@id_paciente", _idPaciente);

                        connection.Open();
                        int filasAfectadas = command.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Paciente actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                            _formularioPadre.CargarDataGridView();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el paciente para actualizar o no se realizaron cambios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error de Base de Datos: {ex.Message}", "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}