using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CentroMedicoApp
{
    public partial class FichaMedicaForm : Form
    {
        private int _idPaciente;
        private string _nombrePaciente;
        private string cadenaConexion = "Data Source=DESKTOP-SLVBUDI\\SQLEXPRESS;Initial Catalog=CentroMedico;Integrated Security=True";

        // Asume que tienes un DataGridView llamado dgvConsultas y TextBox/RichTextBox:
        // txtDiagnostico, txtPrescripciones, txtObservaciones

        public FichaMedicaForm(int idPaciente, string nombrePacienteCompleto)
        {
            InitializeComponent();
            _idPaciente = idPaciente;
            _nombrePaciente = nombrePacienteCompleto;
            this.Text = $"Ficha Médica: {nombrePacienteCompleto}";

            // Opcional: Bloquear la edición de los campos de texto
            // dgvConsultas.ReadOnly = true; 
        }

        private void FichaMedicaForm_Load(object sender, EventArgs e)
        {
            CargarMedicos();
            CargarHistorialConsultas();
        }

        private void CargarMedicos()
        {
            string sql = "SELECT id_medico, nombre, apellido, especialidad FROM Medicos ORDER BY apellido, nombre";

            try
            {
                using (SqlConnection connection = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        
                        DataTable dt = new DataTable();
                        dt.Columns.Add("id_medico", typeof(int));
                        dt.Columns.Add("nombre_completo", typeof(string));

                        while (reader.Read())
                        {
                            int idMedico = Convert.ToInt32(reader["id_medico"]);
                            string nombreCompleto = $"Dr. {reader["nombre"]} {reader["apellido"]} - {reader["especialidad"]}";
                            dt.Rows.Add(idMedico, nombreCompleto);
                        }

                        cmbMedico.DisplayMember = "nombre_completo";
                        cmbMedico.ValueMember = "id_medico";
                        cmbMedico.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los médicos: {ex.Message}", "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarHistorialConsultas()
        {
            string sql = "SELECT id_consulta, fecha_consulta, medico, diagnostico, prescripciones, observaciones FROM Consultas WHERE id_paciente = @id_paciente ORDER BY fecha_consulta DESC";

            try
            {
                using (SqlConnection connection = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id_paciente", _idPaciente);
                        SqlDataAdapter da = new SqlDataAdapter(command);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Asume que tu DataGridView se llama dgvConsultas
                        dgvConsultas.DataSource = dt;
                        dgvConsultas.Columns["id_consulta"].Visible = false;

                        // Opcional: Renombrar columnas para la vista
                        dgvConsultas.Columns["fecha_consulta"].HeaderText = "Fecha";
                        // ...
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el historial de consultas: {ex.Message}", "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardarConsulta_Click(object sender, EventArgs e)
        {
            string diagnostico = txtDiagnostico.Text.Trim();
            string prescripciones = txtPrescripciones.Text.Trim();
            string observaciones = txtObservaciones.Text.Trim();

            if (cmbMedico.SelectedValue == null)
            {
                MessageBox.Show("Por favor, seleccione un médico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(diagnostico))
            {
                MessageBox.Show("El diagnóstico es obligatorio para guardar una consulta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string medicoSeleccionado = cmbMedico.Text;

            try
            {
                using (SqlConnection connection = new SqlConnection(cadenaConexion))
                {
                    SqlCommand command;
                    
                    // Verificar si estamos editando (Tag contiene el ID) o insertando
                    if (btnGuardarConsulta.Tag != null)
                    {
                        // ACTUALIZAR
                        int idConsulta = (int)btnGuardarConsulta.Tag;
                        string sql = @"
                            UPDATE Consultas 
                            SET medico = @medico, 
                                diagnostico = @diagnostico, 
                                prescripciones = @prescripciones, 
                                observaciones = @observaciones
                            WHERE id_consulta = @id_consulta";

                        command = new SqlCommand(sql, connection);
                        command.Parameters.AddWithValue("@id_consulta", idConsulta);
                        command.Parameters.AddWithValue("@medico", medicoSeleccionado);
                        command.Parameters.AddWithValue("@diagnostico", diagnostico);
                        command.Parameters.AddWithValue("@prescripciones", string.IsNullOrEmpty(prescripciones) ? (object)DBNull.Value : prescripciones);
                        command.Parameters.AddWithValue("@observaciones", string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Consulta actualizada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Restaurar el botón a su estado original
                        btnGuardarConsulta.Text = "✔ Guardar Consulta";
                        btnGuardarConsulta.Tag = null;
                    }
                    else
                    {
                        // INSERTAR
                        string sql = @"
                            INSERT INTO Consultas (id_paciente, medico, diagnostico, prescripciones, observaciones)
                            VALUES (@id_paciente, @medico, @diagnostico, @prescripciones, @observaciones)";

                        command = new SqlCommand(sql, connection);
                        command.Parameters.AddWithValue("@id_paciente", _idPaciente);
                        command.Parameters.AddWithValue("@medico", medicoSeleccionado);
                        command.Parameters.AddWithValue("@diagnostico", diagnostico);
                        command.Parameters.AddWithValue("@prescripciones", string.IsNullOrEmpty(prescripciones) ? (object)DBNull.Value : prescripciones);
                        command.Parameters.AddWithValue("@observaciones", string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Nueva consulta registrada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Recargar el DataGridView para ver los cambios
                    CargarHistorialConsultas();

                    // Limpiar campos
                    txtDiagnostico.Clear();
                    txtPrescripciones.Clear();
                    txtObservaciones.Clear();
                    cmbMedico.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar la consulta: {ex.Message}", "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarConsulta_Click(object sender, EventArgs e)
        {
            if (dgvConsultas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una consulta para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow row = dgvConsultas.SelectedRows[0];
                
                // Cargar los datos de la consulta seleccionada en los campos
                string medico = row.Cells["medico"].Value?.ToString() ?? "";
                string diagnostico = row.Cells["diagnostico"].Value?.ToString() ?? "";
                string prescripciones = row.Cells["prescripciones"].Value?.ToString() ?? "";
                string observaciones = row.Cells["observaciones"].Value?.ToString() ?? "";

                // Buscar el médico en el combo
                for (int i = 0; i < cmbMedico.Items.Count; i++)
                {
                    DataRowView item = (DataRowView)cmbMedico.Items[i];
                    if (item["nombre_completo"].ToString() == medico)
                    {
                        cmbMedico.SelectedIndex = i;
                        break;
                    }
                }

                txtDiagnostico.Text = diagnostico;
                txtPrescripciones.Text = prescripciones;
                txtObservaciones.Text = observaciones;

                // Cambiar el texto del botón guardar y almacenar el ID
                int idConsulta = Convert.ToInt32(row.Cells["id_consulta"].Value);
                btnGuardarConsulta.Text = "✔ Actualizar Consulta";
                btnGuardarConsulta.Tag = idConsulta; // Guardamos el ID en el Tag

                MessageBox.Show("Consulta cargada. Modifique los campos y presione 'Actualizar Consulta'.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la consulta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarConsulta_Click(object sender, EventArgs e)
        {
            if (dgvConsultas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una consulta para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("¿Está seguro de que desea eliminar esta consulta?", 
                "Confirmar Eliminación", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int idConsulta = Convert.ToInt32(dgvConsultas.SelectedRows[0].Cells["id_consulta"].Value);
                string sql = "DELETE FROM Consultas WHERE id_consulta = @id_consulta";

                using (SqlConnection connection = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id_consulta", idConsulta);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Consulta eliminada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarHistorialConsultas();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar la consulta: {ex.Message}", "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}