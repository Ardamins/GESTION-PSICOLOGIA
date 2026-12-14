namespace GESTIONES.Forms
{
    partial class FrmExpedientes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTemaActual = new System.Windows.Forms.Label();
            this.btnTema = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cbPaciente = new System.Windows.Forms.ComboBox();
            this.dgvExpedientes = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDiagnostico = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTituloSesion = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.rtbNotas = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpedientes)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Text = "📋 Expedientes Clínicos";

            // lblTemaActual
            this.lblTemaActual.AutoSize = true;
            this.lblTemaActual.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblTemaActual.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.lblTemaActual.Location = new System.Drawing.Point(500, 22);
            this.lblTemaActual.Text = "Tema: 🍥 Cinnamon Roll";

            // btnTema
            this.btnTema.Location = new System.Drawing.Point(680, 15);
            this.btnTema.Name = "btnTema";
            this.btnTema.Size = new System.Drawing.Size(100, 30);
            this.btnTema.Text = "🎨 Tema";
            this.btnTema.Click += new System.EventHandler(this.btnTema_Click);

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.label1.Location = new System.Drawing.Point(20, 60);
            this.label1.Text = "Seleccionar Paciente:";

            // cbPaciente
            this.cbPaciente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPaciente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbPaciente.Location = new System.Drawing.Point(180, 58);
            this.cbPaciente.Name = "cbPaciente";
            this.cbPaciente.Size = new System.Drawing.Size(300, 25);
            this.cbPaciente.SelectedIndexChanged += new System.EventHandler(this.cbPaciente_SelectedIndexChanged);

            // dgvExpedientes
            this.dgvExpedientes.AllowUserToAddRows = false;
            this.dgvExpedientes.AllowUserToDeleteRows = false;
            this.dgvExpedientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExpedientes.BackgroundColor = System.Drawing.Color.White;
            this.dgvExpedientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvExpedientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExpedientes.Location = new System.Drawing.Point(20, 100);
            this.dgvExpedientes.Name = "dgvExpedientes";
            this.dgvExpedientes.ReadOnly = true;
            this.dgvExpedientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExpedientes.Size = new System.Drawing.Size(350, 450);
            this.dgvExpedientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvExpedientes_CellClick);

            // groupBox1
            this.groupBox1.Controls.Add(this.txtDiagnostico);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtTituloSesion);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.rtbNotas);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.groupBox1.Location = new System.Drawing.Point(390, 100);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(390, 450);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Detalle de la Sesión";

            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.Location = new System.Drawing.Point(15, 30);
            this.label2.Text = "Notas de la sesión:";

            // rtbNotas
            this.rtbNotas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbNotas.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbNotas.Location = new System.Drawing.Point(18, 50);
            this.rtbNotas.Name = "rtbNotas";
            this.rtbNotas.Size = new System.Drawing.Size(350, 200);
            this.rtbNotas.Text = "";

            // label3
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.Location = new System.Drawing.Point(15, 265);
            this.label3.Text = "Título de la Sesión:";

            // txtTituloSesion
            this.txtTituloSesion.Location = new System.Drawing.Point(18, 285);
            this.txtTituloSesion.Name = "txtTituloSesion";
            this.txtTituloSesion.Size = new System.Drawing.Size(350, 23);

            // label4
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.Location = new System.Drawing.Point(15, 320);
            this.label4.Text = "Diagnóstico / CIE-10:";

            // txtDiagnostico
            this.txtDiagnostico.Location = new System.Drawing.Point(18, 340);
            this.txtDiagnostico.Name = "txtDiagnostico";
            this.txtDiagnostico.Size = new System.Drawing.Size(350, 23);

            // btnGuardar
            this.btnGuardar.Location = new System.Drawing.Point(390, 565);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(185, 40);
            this.btnGuardar.Text = "💾 Guardar Nota";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // btnNuevo
            this.btnNuevo.Location = new System.Drawing.Point(595, 565);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(185, 40);
            this.btnNuevo.Text = "📝 Nueva Nota";
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);

            // FrmExpedientes
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(224, 247, 255);
            this.ClientSize = new System.Drawing.Size(800, 620);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvExpedientes);
            this.Controls.Add(this.cbPaciente);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblTemaActual);
            this.Controls.Add(this.btnTema);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Expedientes";
            this.Load += new System.EventHandler(this.FrmExpedientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpedientes)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTemaActual;
        private System.Windows.Forms.Button btnTema;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbPaciente;
        private System.Windows.Forms.DataGridView dgvExpedientes;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox rtbNotas;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTituloSesion;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDiagnostico;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
    }
}