namespace CentroMedicoApp
{
    partial class FichaMedicaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvConsultas = new System.Windows.Forms.DataGridView();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.groupBoxNuevaConsulta = new System.Windows.Forms.GroupBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnGuardarConsulta = new System.Windows.Forms.Button();
            this.txtObservaciones = new System.Windows.Forms.RichTextBox();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtPrescripciones = new System.Windows.Forms.RichTextBox();
            this.lblPrescripciones = new System.Windows.Forms.Label();
            this.txtDiagnostico = new System.Windows.Forms.RichTextBox();
            this.lblDiagnostico = new System.Windows.Forms.Label();
            this.cmbMedico = new System.Windows.Forms.ComboBox();
            this.lblMedico = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnEditarConsulta = new System.Windows.Forms.Button();
            this.btnEliminarConsulta = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).BeginInit();
            this.groupBoxNuevaConsulta.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvConsultas
            // 
            this.dgvConsultas.AllowUserToAddRows = false;
            this.dgvConsultas.AllowUserToDeleteRows = false;
            this.dgvConsultas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvConsultas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConsultas.BackgroundColor = System.Drawing.Color.White;
            this.dgvConsultas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvConsultas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvConsultas.ColumnHeadersHeight = 40;
            this.dgvConsultas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvConsultas.EnableHeadersVisualStyles = false;
            this.dgvConsultas.Location = new System.Drawing.Point(22, 98);
            this.dgvConsultas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvConsultas.Name = "dgvConsultas";
            this.dgvConsultas.ReadOnly = true;
            this.dgvConsultas.RowHeadersWidth = 51;
            this.dgvConsultas.RowTemplate.Height = 30;
            this.dgvConsultas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConsultas.Size = new System.Drawing.Size(780, 195);
            this.dgvConsultas.TabIndex = 0;
            // 
            // lblHistorial
            // 
            this.lblHistorial.AutoSize = true;
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHistorial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblHistorial.Location = new System.Drawing.Point(22, 73);
            this.lblHistorial.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Size = new System.Drawing.Size(176, 21);
            this.lblHistorial.TabIndex = 1;
            this.lblHistorial.Text = "Historial de Consultas";
            // 
            // groupBoxNuevaConsulta
            // 
            this.groupBoxNuevaConsulta.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxNuevaConsulta.BackColor = System.Drawing.Color.White;
            this.groupBoxNuevaConsulta.Controls.Add(this.btnCerrar);
            this.groupBoxNuevaConsulta.Controls.Add(this.btnGuardarConsulta);
            this.groupBoxNuevaConsulta.Controls.Add(this.txtObservaciones);
            this.groupBoxNuevaConsulta.Controls.Add(this.lblObservaciones);
            this.groupBoxNuevaConsulta.Controls.Add(this.txtPrescripciones);
            this.groupBoxNuevaConsulta.Controls.Add(this.lblPrescripciones);
            this.groupBoxNuevaConsulta.Controls.Add(this.txtDiagnostico);
            this.groupBoxNuevaConsulta.Controls.Add(this.lblDiagnostico);
            this.groupBoxNuevaConsulta.Controls.Add(this.cmbMedico);
            this.groupBoxNuevaConsulta.Controls.Add(this.lblMedico);
            this.groupBoxNuevaConsulta.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.groupBoxNuevaConsulta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.groupBoxNuevaConsulta.Location = new System.Drawing.Point(22, 309);
            this.groupBoxNuevaConsulta.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBoxNuevaConsulta.Name = "groupBoxNuevaConsulta";
            this.groupBoxNuevaConsulta.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBoxNuevaConsulta.Size = new System.Drawing.Size(780, 228);
            this.groupBoxNuevaConsulta.TabIndex = 2;
            this.groupBoxNuevaConsulta.TabStop = false;
            this.groupBoxNuevaConsulta.Text = "Nueva Consulta";
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(675, 183);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(90, 32);
            this.btnCerrar.TabIndex = 7;
            this.btnCerrar.Text = "✖ Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            // 
            // btnGuardarConsulta
            // 
            this.btnGuardarConsulta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardarConsulta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnGuardarConsulta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarConsulta.FlatAppearance.BorderSize = 0;
            this.btnGuardarConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarConsulta.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardarConsulta.ForeColor = System.Drawing.Color.White;
            this.btnGuardarConsulta.Location = new System.Drawing.Point(528, 183);
            this.btnGuardarConsulta.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnGuardarConsulta.Name = "btnGuardarConsulta";
            this.btnGuardarConsulta.Size = new System.Drawing.Size(135, 32);
            this.btnGuardarConsulta.TabIndex = 6;
            this.btnGuardarConsulta.Text = "✔ Guardar Consulta";
            this.btnGuardarConsulta.UseVisualStyleBackColor = false;
            this.btnGuardarConsulta.Click += new System.EventHandler(this.btnGuardarConsulta_Click);
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObservaciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtObservaciones.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtObservaciones.Location = new System.Drawing.Point(525, 81);
            this.txtObservaciones.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(241, 90);
            this.txtObservaciones.TabIndex = 5;
            this.txtObservaciones.Text = "";
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblObservaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblObservaciones.Location = new System.Drawing.Point(525, 61);
            this.lblObservaciones.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(108, 19);
            this.lblObservaciones.TabIndex = 4;
            this.lblObservaciones.Text = "Observaciones";
            // 
            // txtPrescripciones
            // 
            this.txtPrescripciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrescripciones.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrescripciones.Location = new System.Drawing.Point(270, 81);
            this.txtPrescripciones.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtPrescripciones.Name = "txtPrescripciones";
            this.txtPrescripciones.Size = new System.Drawing.Size(241, 90);
            this.txtPrescripciones.TabIndex = 3;
            this.txtPrescripciones.Text = "";
            // 
            // lblPrescripciones
            // 
            this.lblPrescripciones.AutoSize = true;
            this.lblPrescripciones.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrescripciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPrescripciones.Location = new System.Drawing.Point(270, 61);
            this.lblPrescripciones.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrescripciones.Name = "lblPrescripciones";
            this.lblPrescripciones.Size = new System.Drawing.Size(106, 19);
            this.lblPrescripciones.TabIndex = 2;
            this.lblPrescripciones.Text = "Prescripciones";
            // 
            // txtDiagnostico
            // 
            this.txtDiagnostico.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiagnostico.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDiagnostico.Location = new System.Drawing.Point(15, 81);
            this.txtDiagnostico.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDiagnostico.Name = "txtDiagnostico";
            this.txtDiagnostico.Size = new System.Drawing.Size(241, 90);
            this.txtDiagnostico.TabIndex = 1;
            this.txtDiagnostico.Text = "";
            // 
            // lblDiagnostico
            // 
            this.lblDiagnostico.AutoSize = true;
            this.lblDiagnostico.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiagnostico.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDiagnostico.Location = new System.Drawing.Point(15, 61);
            this.lblDiagnostico.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiagnostico.Name = "lblDiagnostico";
            this.lblDiagnostico.Size = new System.Drawing.Size(88, 19);
            this.lblDiagnostico.TabIndex = 0;
            this.lblDiagnostico.Text = "Diagnóstico";
            // 
            // cmbMedico
            // 
            this.cmbMedico.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMedico.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMedico.FormattingEnabled = true;
            this.cmbMedico.Location = new System.Drawing.Point(152, 25);
            this.cmbMedico.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbMedico.Name = "cmbMedico";
            this.cmbMedico.Size = new System.Drawing.Size(264, 25);
            this.cmbMedico.TabIndex = 9;
            // 
            // lblMedico
            // 
            this.lblMedico.AutoSize = true;
            this.lblMedico.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMedico.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblMedico.Location = new System.Drawing.Point(15, 28);
            this.lblMedico.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMedico.Name = "lblMedico";
            this.lblMedico.Size = new System.Drawing.Size(118, 19);
            this.lblMedico.TabIndex = 8;
            this.lblMedico.Text = "Médico Tratante";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(825, 65);
            this.panelHeader.TabIndex = 8;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(278, 15);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(276, 41);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📋 FICHA MÉDICA";
            // 
            // btnEditarConsulta
            // 
            this.btnEditarConsulta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnEditarConsulta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditarConsulta.FlatAppearance.BorderSize = 0;
            this.btnEditarConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditarConsulta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEditarConsulta.ForeColor = System.Drawing.Color.White;
            this.btnEditarConsulta.Location = new System.Drawing.Point(22, 298);
            this.btnEditarConsulta.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditarConsulta.Name = "btnEditarConsulta";
            this.btnEditarConsulta.Size = new System.Drawing.Size(120, 32);
            this.btnEditarConsulta.TabIndex = 9;
            this.btnEditarConsulta.Text = "✏️ Editar";
            this.btnEditarConsulta.UseVisualStyleBackColor = false;
            this.btnEditarConsulta.Click += new System.EventHandler(this.btnEditarConsulta_Click);
            // 
            // btnEliminarConsulta
            // 
            this.btnEliminarConsulta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnEliminarConsulta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarConsulta.FlatAppearance.BorderSize = 0;
            this.btnEliminarConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarConsulta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEliminarConsulta.ForeColor = System.Drawing.Color.White;
            this.btnEliminarConsulta.Location = new System.Drawing.Point(682, 298);
            this.btnEliminarConsulta.Margin = new System.Windows.Forms.Padding(2);
            this.btnEliminarConsulta.Name = "btnEliminarConsulta";
            this.btnEliminarConsulta.Size = new System.Drawing.Size(120, 32);
            this.btnEliminarConsulta.TabIndex = 10;
            this.btnEliminarConsulta.Text = "🗑️ Eliminar";
            this.btnEliminarConsulta.UseVisualStyleBackColor = false;
            this.btnEliminarConsulta.Click += new System.EventHandler(this.btnEliminarConsulta_Click);
            // 
            // FichaMedicaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(825, 552);
            this.Controls.Add(this.btnEliminarConsulta);
            this.Controls.Add(this.btnEditarConsulta);
            this.Controls.Add(this.groupBoxNuevaConsulta);
            this.Controls.Add(this.lblHistorial);
            this.Controls.Add(this.dgvConsultas);
            this.Controls.Add(this.panelHeader);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(841, 591);
            this.Name = "FichaMedicaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ficha Médica del Paciente";
            this.Load += new System.EventHandler(this.FichaMedicaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).EndInit();
            this.groupBoxNuevaConsulta.ResumeLayout(false);
            this.groupBoxNuevaConsulta.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvConsultas;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.GroupBox groupBoxNuevaConsulta;
        private System.Windows.Forms.RichTextBox txtDiagnostico;
        private System.Windows.Forms.Label lblDiagnostico;
        private System.Windows.Forms.RichTextBox txtPrescripciones;
        private System.Windows.Forms.Label lblPrescripciones;
        private System.Windows.Forms.RichTextBox txtObservaciones;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.Button btnGuardarConsulta;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.ComboBox cmbMedico;
        private System.Windows.Forms.Label lblMedico;
        private System.Windows.Forms.Button btnEditarConsulta;
        private System.Windows.Forms.Button btnEliminarConsulta;
    }
}