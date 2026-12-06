namespace EcoFacility.Presentacion
{
    partial class FrPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelEncabezado = new Panel();
            lblApp = new Label();
            lblSistema = new Label();
            btnCerrarSesion = new Button();
            statusStrip = new StatusStrip();
            tabModulos = new TabControl();
            tabDashboard = new TabPage();
            tabInstalaciones = new TabPage();
            tabMapa = new TabPage();
            tabAlertas = new TabPage();
            tabHistoricos = new TabPage();
            tabConfiguracion = new TabPage();
            lblEstadoUsuario = new ToolStripStatusLabel();
            lblEstadoLecturas = new ToolStripStatusLabel();
            lblEstadoAlertas = new ToolStripStatusLabel();
            progresoCarga = new ToolStripProgressBar();
            timerEstado = new System.Windows.Forms.Timer(components);
            panelEncabezado.SuspendLayout();
            statusStrip.SuspendLayout();
            tabModulos.SuspendLayout();
            tabDashboard.SuspendLayout();
            tabInstalaciones.SuspendLayout();
            tabMapa.SuspendLayout();
            tabAlertas.SuspendLayout();
            tabHistoricos.SuspendLayout();
            tabConfiguracion.SuspendLayout();
            SuspendLayout();
            panelEncabezado.Controls.Add(btnCerrarSesion);
            panelEncabezado.Controls.Add(lblSistema);
            panelEncabezado.Controls.Add(lblApp);
            panelEncabezado.BackColor = Color.FromArgb(22, 101, 52);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Size = new Size(1280, 56);
            panelEncabezado.Name = "panelEncabezado";
            lblApp.AutoSize = true;
            lblApp.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblApp.ForeColor = Color.White;
            lblApp.Location = new Point(16, 10);
            lblApp.Text = "EcoFacility";
            lblApp.Name = "lblApp";
            lblSistema.AutoSize = true;
            lblSistema.Font = new Font("Segoe UI", 9.5F);
            lblSistema.ForeColor = Color.FromArgb(220, 252, 231);
            lblSistema.Location = new Point(180, 21);
            lblSistema.Text = "Sistema de gestión inteligente de energía · Universidad Popular del Cesar, Seccional Aguachica";
            lblSistema.Name = "lblSistema";
            btnCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarSesion.BackColor = Color.FromArgb(22, 101, 52);
            btnCerrarSesion.FlatAppearance.BorderColor = Color.White;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(1150, 13);
            btnCerrarSesion.Size = new Size(115, 30);
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            statusStrip.BackColor = Color.White;
            statusStrip.Items.AddRange(new ToolStripItem[] { lblEstadoUsuario, lblEstadoLecturas, lblEstadoAlertas, progresoCarga });
            statusStrip.Dock = DockStyle.Bottom;
            statusStrip.Name = "statusStrip";
            tabModulos.Controls.Add(tabDashboard);
            tabModulos.Controls.Add(tabInstalaciones);
            tabModulos.Controls.Add(tabMapa);
            tabModulos.Controls.Add(tabAlertas);
            tabModulos.Controls.Add(tabHistoricos);
            tabModulos.Controls.Add(tabConfiguracion);
            tabModulos.Dock = DockStyle.Fill;
            tabModulos.Font = new Font("Segoe UI", 9.5F);
            tabModulos.Padding = new Point(14, 6);
            tabModulos.Name = "tabModulos";
            tabModulos.Selecting += tabModulos_Selecting;
            tabModulos.SelectedIndexChanged += tabModulos_SelectedIndexChanged;
            tabDashboard.BackColor = Color.FromArgb(244, 246, 244);
            tabDashboard.Text = "Dashboard";
            tabDashboard.Name = "tabDashboard";
            tabInstalaciones.BackColor = Color.FromArgb(244, 246, 244);
            tabInstalaciones.Text = "Instalaciones";
            tabInstalaciones.Name = "tabInstalaciones";
            tabMapa.BackColor = Color.FromArgb(244, 246, 244);
            tabMapa.Text = "Mapa de consumo";
            tabMapa.Name = "tabMapa";
            tabAlertas.BackColor = Color.FromArgb(244, 246, 244);
            tabAlertas.Text = "Alertas";
            tabAlertas.Name = "tabAlertas";
            tabHistoricos.BackColor = Color.FromArgb(244, 246, 244);
            tabHistoricos.Text = "Históricos";
            tabHistoricos.Name = "tabHistoricos";
            tabConfiguracion.BackColor = Color.FromArgb(244, 246, 244);
            tabConfiguracion.Text = "Configuración";
            tabConfiguracion.Name = "tabConfiguracion";
            lblEstadoUsuario.Padding = new Padding(0, 0, 20, 0);
            lblEstadoUsuario.Text = "Usuario";
            lblEstadoLecturas.Padding = new Padding(0, 0, 20, 0);
            lblEstadoLecturas.Text = "Lecturas";
            lblEstadoAlertas.Text = "Alertas";
            progresoCarga.Size = new Size(220, 18);
            progresoCarga.Visible = false;
            timerEstado.Interval = 2000;
            timerEstado.Tick += timerEstado_Tick;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabModulos);
            Controls.Add(statusStrip);
            Controls.Add(panelEncabezado);
            BackColor = Color.FromArgb(244, 246, 244);
            ClientSize = new Size(1280, 780);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EcoFacility · Consumo energético en bloques académicos · UPC Seccional Aguachica";
            WindowState = FormWindowState.Maximized;
            Name = "FrPrincipal";
            FormClosing += FrPrincipal_FormClosing;
            Load += FrPrincipal_Load;
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            tabModulos.ResumeLayout(false);
            tabModulos.PerformLayout();
            tabDashboard.ResumeLayout(false);
            tabDashboard.PerformLayout();
            tabInstalaciones.ResumeLayout(false);
            tabInstalaciones.PerformLayout();
            tabMapa.ResumeLayout(false);
            tabMapa.PerformLayout();
            tabAlertas.ResumeLayout(false);
            tabAlertas.PerformLayout();
            tabHistoricos.ResumeLayout(false);
            tabHistoricos.PerformLayout();
            tabConfiguracion.ResumeLayout(false);
            tabConfiguracion.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelEncabezado;
        private Label lblApp;
        private Label lblSistema;
        private Button btnCerrarSesion;
        private StatusStrip statusStrip;
        private TabControl tabModulos;
        private TabPage tabDashboard;
        private TabPage tabInstalaciones;
        private TabPage tabMapa;
        private TabPage tabAlertas;
        private TabPage tabHistoricos;
        private TabPage tabConfiguracion;
        private ToolStripStatusLabel lblEstadoUsuario;
        private ToolStripStatusLabel lblEstadoLecturas;
        private ToolStripStatusLabel lblEstadoAlertas;
        private ToolStripProgressBar progresoCarga;
        private System.Windows.Forms.Timer timerEstado;
    }
}
