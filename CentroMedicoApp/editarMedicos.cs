using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CentroMedicoApp
{
    public partial class editarMedicos : Form
    {
        private verMedicos _formularioPadre;
        private int _idMedico; // ⬅️ 1. Variable privada para guardar el ID

        public editarMedicos(verMedicos formularioPadre)
        {
            InitializeComponent();
            _formularioPadre = formularioPadre;
        }

        // Método que ahora recibe el ID (como string) y lo convierte/guarda.
        public void CargarDatosMedico(string nombre, string apellido, string dni, string especialidad, string telefono, string email, string id)
        {
            // 2. Guardar el ID en la variable de clase
            if (int.TryParse(id, out int medicoId))
            {
                _idMedico = medicoId;
            }
            else
            {
                MessageBox.Show("Error al cargar el ID del médico.", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtNombre.Text = nombre;
            txtApellido.Text = apellido;
            txtDni.Text = dni;
            txtTelefono.Text = telefono;

            // Opcional: Si no quieres que el DNI se pueda editar, bloquéalo aquí
            // txtDni.ReadOnly = true; 

            if (cmbEspecialidades.Items.Count > 0)
            {
                // Usa FindStringExact para buscar y seleccionar el texto exacto de la especialidad
                int index = cmbEspecialidades.FindStringExact(especialidad);

                if (index != -1)
                {
                    cmbEspecialidades.SelectedIndex = index; // Selecciona el ítem
                }
                else
                {
                    cmbEspecialidades.SelectedIndex = -1; // Deseleccionar
                }
            }
            txtEmail.Text = email;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string cadenaConexion = "Data Source=DESKTOP-SLVBUDI\\SQLEXPRESS;Initial Catalog=CentroMedico;Integrated Security=True";

            // --- 1. RECOLECCIÓN Y VALIDACIÓN DE DATOS ---
            // Ya no necesitas el dniOriginal para el WHERE, pero sí para el campo de la tabla
            string nuevoDni = txtDni.Text.Trim();
            string nuevoNombre = txtNombre.Text.Trim();
            string nuevoApellido = txtApellido.Text.Trim();
            string nuevoTelefono = txtTelefono.Text.Trim();
            string nuevoEmail = txtEmail.Text.Trim();
            string nuevaEspecialidad = cmbEspecialidades.SelectedItem != null ? cmbEspecialidades.SelectedItem.ToString() : string.Empty;

            // Validación básica
            if (string.IsNullOrEmpty(nuevoNombre) || string.IsNullOrEmpty(nuevoApellido) || string.IsNullOrEmpty(nuevoDni))
            {
                MessageBox.Show("DNI, Nombre y Apellido son campos obligatorios.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Asegúrate de tener un ID válido
            if (_idMedico <= 0)
            {
                MessageBox.Show("Error: ID de médico no cargado correctamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // --- 2. COMANDO SQL DE ACTUALIZACIÓN ---
            string sql = @"
                UPDATE Medicos 
                SET Nombre = @Nombre, 
                    Apellido = @Apellido, 
                    Dni = @Dni,                   -- ⬅️ Incluimos el DNI para permitir su cambio
                    Especialidad = @Especialidad, 
                    Telefono = @Telefono, 
                    Email = @Email 
                WHERE id_medico = @id_medico";   // ⬅️ CLAVE: Usamos el ID en la cláusula WHERE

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
                        command.Parameters.AddWithValue("@Dni", nuevoDni);             // ⬅️ Nuevo parámetro
                        command.Parameters.AddWithValue("@Especialidad", nuevaEspecialidad);
                        command.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(nuevoTelefono) ? (object)DBNull.Value : nuevoTelefono);
                        command.Parameters.AddWithValue("@Email", nuevoEmail);

                        // ⬅️ El DNI original ya NO se usa aquí. Usamos el ID guardado.
                        command.Parameters.AddWithValue("@id_medico", _idMedico);

                        connection.Open();
                        int filasAfectadas = command.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Médico actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                            _formularioPadre.CargarDataGridView();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el médico para actualizar o no se realizaron cambios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Capturar errores específicos de SQL (ej. clave única duplicada en DNI o Email)
                MessageBox.Show($"Error de Base de Datos: {ex.Message}", "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Este código de Load no fue modificado
        private void editarMedicos_Load(object sender, EventArgs e)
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
    }
}