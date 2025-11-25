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

namespace CentroMedicoApp
{
    public partial class verPacientes : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=DESKTOP-SLVBUDI\\SQLEXPRESS;Initial Catalog=CentroMedico;Integrated Security=True");
        public verPacientes()
        {
            InitializeComponent();
        }

        private void verPacientes_Load(object sender, EventArgs e)
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
            cmbCampo.SelectedIndex = 0; // Seleccionar el primer elemento por defecto
            CargarDataGridView();
        }

        public void CargarDataGridView()
        {
            conexion.Open();
            SqlCommand comando = new SqlCommand("SELECT id_paciente, Nombre, Apellido, Dni, FechaNacimiento, Telefono, Email FROM Pacientes", conexion);
            SqlDataAdapter adaptador = new SqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            dataGridView1.DataSource = tabla;
            dataGridView1.Columns["id_paciente"].Visible = false;
            conexion.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int RowIndex = dataGridView1.SelectedRows[0].Index;
                int pacienteId = Convert.ToInt32(dataGridView1.Rows[RowIndex].Cells["id_paciente"].Value);
                DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas eliminar este paciente?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultado == DialogResult.Yes)
                {
                    conexion.Open();
                    string eliminarConsulta = "DELETE FROM Pacientes WHERE id_paciente = @PacienteId";
                    SqlCommand eliminarComando = new SqlCommand(eliminarConsulta, conexion);
                    eliminarComando.Parameters.AddWithValue("@PacienteId", pacienteId);
                    eliminarComando.ExecuteNonQuery();
                    conexion.Close();
                    dataGridView1.Rows.RemoveAt(RowIndex);
                }
            }
        }
         
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];
                string nombre = filaSeleccionada.Cells["Nombre"].Value.ToString();
                string apellido = filaSeleccionada.Cells["Apellido"].Value.ToString();
                string dni = filaSeleccionada.Cells["Dni"].Value.ToString();
                string fechaNacimiento = filaSeleccionada.Cells["FechaNacimiento"].Value.ToString();
                string telefono = filaSeleccionada.Cells["Telefono"].Value.ToString();
                string email = filaSeleccionada.Cells["Email"].Value.ToString();
                string id = filaSeleccionada.Cells["id_paciente"].Value.ToString();

                editarPacientes editarpacientes = new editarPacientes(this);
                editarpacientes.CargarDatosPaciente(nombre, apellido, dni, fechaNacimiento, telefono, email, id);
                editarpacientes.ShowDialog();
            }
            else
            {
                // Mensaje de error si no hay selección
                MessageBox.Show("Por favor, selecciona una fila para editar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dataGridView1.SelectedRows[0];

                // Asegúrate de que tu DataGridView tiene estas columnas
                int idPaciente = Convert.ToInt32(fila.Cells["id_paciente"].Value);
                string nombre = fila.Cells["Nombre"].Value.ToString();
                string apellido = fila.Cells["Apellido"].Value.ToString();
                string nombreCompleto = $"{nombre} {apellido}";

                // Abrir el nuevo formulario
                FichaMedicaForm fichaForm = new FichaMedicaForm(idPaciente, nombreCompleto);
                fichaForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Selecciona un paciente para ver su Ficha Médica.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            BuscarPacientes();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            cmbCampo.SelectedIndex = 0;
            CargarDataGridView();
        }

        private void BuscarPacientes()
        {
            string terminoBusqueda = txtBuscar.Text.Trim();
            string campoSeleccionado = cmbCampo.SelectedItem?.ToString() ?? "Nombre";

            if (string.IsNullOrEmpty(terminoBusqueda))
            {
                CargarDataGridView();
                return;
            }

            try
            {
                conexion.Open();
                string query = $"SELECT id_paciente, Nombre, Apellido, Dni, FechaNacimiento, Telefono, Email FROM Pacientes WHERE {campoSeleccionado} LIKE @termino";
                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@termino", "%" + terminoBusqueda + "%");
                
                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dataGridView1.DataSource = tabla;
                dataGridView1.Columns["id_paciente"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();
            }
        }
    }
}
