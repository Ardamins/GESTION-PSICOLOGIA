namespace GESTIONES.Forms
{
    partial class FrmDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnTema = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnPagos = new System.Windows.Forms.Button();
            this.btnExpedientes = new System.Windows.Forms.Button();
            this.btnCitas = new System.Windows.Forms.Button();
            this.btnPacientes = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblTemaActual = new System.Windows.Forms.Label();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.card1 = new System.Windows.Forms.Panel();
            this.lblCard1Valor = new System.Windows.Forms.Label();
            this.lblCard1Titulo = new System.Windows.Forms.Label();
            this.card2 = new System.Windows.Forms.Panel();
            this.lblCard2Valor = new System.Windows.Forms.Label();
            this.lblCard2Titulo = new System.Windows.Forms.Label();
            this.card3 = new System.Windows.Forms.Panel();
            this.lblCard3Valor = new System.Windows.Forms.Label();
            this.lblCard3Titulo = new System.Windows.Forms.Label();
            this.panelSidebar.SuspendLayout();
            this.card1.SuspendLayout();
            this.card2.SuspendLayout();
            this.card3.SuspendLayout();
            this.SuspendLayout();

            // panelSidebar
            this.panelSidebar.BackColor = System.Drawing.Color.White;
            this.panelSidebar.Controls.Add(this.btnTema);
            this.panelSidebar.Controls.Add(this.btnSalir);
            this.panelSidebar.Controls.Add(this.btnReportes);
            this.panelSidebar.Controls.Add(this.btnPagos);
            this.panelSidebar.Controls.Add(this.btnExpedientes);
            this.panelSidebar.Controls.Add(this.btnCitas);
            this.panelSidebar.Controls.Add(this.btnPacientes);
            this.panelSidebar.Controls.Add(this.lblLogo);
            this.panelSidebar.Controls.Add(this.lblTemaActual);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(220, 650);

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.lblLogo.Location = new System.Drawing.Point(15, 30);
            this.lblLogo.Text = "🍥 PsicoGestión";

            // lblTemaActual
            this.lblTemaActual.AutoSize = true;
            this.lblTemaActual.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblTemaActual.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.lblTemaActual.Location = new System.Drawing.Point(15, 75);
            this.lblTemaActual.Text = "Tema: 🍥 Cinnamon Roll";

            // btnPacientes
            this.btnPacientes.Location = new System.Drawing.Point(15, 120);
            this.btnPacientes.Name = "btnPacientes";
            this.btnPacientes.Size = new System.Drawing.Size(190, 45);
            this.btnPacientes.Text = "👤 Pacientes";
            this.btnPacientes.Click += new System.EventHandler(this.btnPacientes_Click);

            // btnCitas
            this.btnCitas.Location = new System.Drawing.Point(15, 175);
            this.btnCitas.Name = "btnCitas";
            this.btnCitas.Size = new System.Drawing.Size(190, 45);
            this.btnCitas.Text = "📅 Citas";
            this.btnCitas.Click += new System.EventHandler(this.btnCitas_Click);

            // btnExpedientes
            this.btnExpedientes.Location = new System.Drawing.Point(15, 230);
            this.btnExpedientes.Name = "btnExpedientes";
            this.btnExpedientes.Size = new System.Drawing.Size(190, 45);
            this.btnExpedientes.Text = "📋 Expedientes";
            this.btnExpedientes.Click += new System.EventHandler(this.btnExpedientes_Click);

            // btnPagos
            this.btnPagos.Location = new System.Drawing.Point(15, 285);
            this.btnPagos.Name = "btnPagos";
            this.btnPagos.Size = new System.Drawing.Size(190, 45);
            this.btnPagos.Text = "💰 Pagos";
            this.btnPagos.Click += new System.EventHandler(this.btnPagos_Click);

            // btnReportes
            this.btnReportes.Location = new System.Drawing.Point(15, 340);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(190, 45);
            this.btnReportes.Text = "📊 Reportes";
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);

            // btnTema
            this.btnTema.Location = new System.Drawing.Point(15, 500);
            this.btnTema.Name = "btnTema";
            this.btnTema.Size = new System.Drawing.Size(190, 45);
            this.btnTema.Text = "🎨 Cambiar Tema";
            this.btnTema.Click += new System.EventHandler(this.btnTema_Click);

            // btnSalir
            this.btnSalir.Location = new System.Drawing.Point(15, 560);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(190, 45);
            this.btnSalir.Text = "🚪 Cerrar Sesión";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // lblBienvenida
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.lblBienvenida.Location = new System.Drawing.Point(260, 30);
            this.lblBienvenida.Text = "Bienvenido/a";

            // card1
            this.card1.BackColor = System.Drawing.Color.White;
            this.card1.Controls.Add(this.lblCard1Valor);
            this.card1.Controls.Add(this.lblCard1Titulo);
            this.card1.Location = new System.Drawing.Point(260, 100);
            this.card1.Name = "card1";
            this.card1.Size = new System.Drawing.Size(240, 130);

            this.lblCard1Titulo.AutoSize = true;
            this.lblCard1Titulo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCard1Titulo.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.lblCard1Titulo.Location = new System.Drawing.Point(20, 20);
            this.lblCard1Titulo.Text = "👤 Pacientes Totales";

            this.lblCard1Valor.AutoSize = true;
            this.lblCard1Valor.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblCard1Valor.ForeColor = System.Drawing.Color.FromArgb(135, 206, 235);
            this.lblCard1Valor.Location = new System.Drawing.Point(15, 50);
            this.lblCard1Valor.Text = "0";

            // card2
            this.card2.BackColor = System.Drawing.Color.White;
            this.card2.Controls.Add(this.lblCard2Valor);
            this.card2.Controls.Add(this.lblCard2Titulo);
            this.card2.Location = new System.Drawing.Point(520, 100);
            this.card2.Name = "card2";
            this.card2.Size = new System.Drawing.Size(240, 130);

            this.lblCard2Titulo.AutoSize = true;
            this.lblCard2Titulo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCard2Titulo.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.lblCard2Titulo.Location = new System.Drawing.Point(20, 20);
            this.lblCard2Titulo.Text = "📅 Citas de Hoy";

            this.lblCard2Valor.AutoSize = true;
            this.lblCard2Valor.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblCard2Valor.ForeColor = System.Drawing.Color.FromArgb(135, 206, 235);
            this.lblCard2Valor.Location = new System.Drawing.Point(15, 50);
            this.lblCard2Valor.Text = "0";

            // card3
            this.card3.BackColor = System.Drawing.Color.White;
            this.card3.Controls.Add(this.lblCard3Valor);
            this.card3.Controls.Add(this.lblCard3Titulo);
            this.card3.Location = new System.Drawing.Point(780, 100);
            this.card3.Name = "card3";
            this.card3.Size = new System.Drawing.Size(240, 130);

            this.lblCard3Titulo.AutoSize = true;
            this.lblCard3Titulo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCard3Titulo.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.lblCard3Titulo.Location = new System.Drawing.Point(20, 20);
            this.lblCard3Titulo.Text = "💰 Ingresos del Mes";

            this.lblCard3Valor.AutoSize = true;
            this.lblCard3Valor.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblCard3Valor.ForeColor = System.Drawing.Color.FromArgb(135, 206, 235);
            this.lblCard3Valor.Location = new System.Drawing.Point(15, 50);
            this.lblCard3Valor.Text = "S/. 0.00";

            // FrmDashboard
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.card3);
            this.Controls.Add(this.card2);
            this.Controls.Add(this.card1);
            this.Controls.Add(this.lblBienvenida);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard - PsicoGestión";
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            this.card1.ResumeLayout(false);
            this.card1.PerformLayout();
            this.card2.ResumeLayout(false);
            this.card2.PerformLayout();
            this.card3.ResumeLayout(false);
            this.card3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblTemaActual;
        private System.Windows.Forms.Button btnPacientes;
        private System.Windows.Forms.Button btnCitas;
        private System.Windows.Forms.Button btnExpedientes;
        private System.Windows.Forms.Button btnPagos;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnTema;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Panel card1;
        private System.Windows.Forms.Label lblCard1Titulo;
        private System.Windows.Forms.Label lblCard1Valor;
        private System.Windows.Forms.Panel card2;
        private System.Windows.Forms.Label lblCard2Titulo;
        private System.Windows.Forms.Label lblCard2Valor;
        private System.Windows.Forms.Panel card3;
        private System.Windows.Forms.Label lblCard3Titulo;
        private System.Windows.Forms.Label lblCard3Valor;
    }
}