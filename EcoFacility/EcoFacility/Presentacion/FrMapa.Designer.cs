namespace EcoFacility.Presentacion
{
    partial class FrMapa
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
            panelBarra = new Panel();
            lblTitulo = new Label();
            lblPiso = new Label();
            cmbPiso = new ComboBox();
            lblPeriodo = new Label();
            cmbPeriodo = new ComboBox();
            lblAyuda = new Label();
            txtDetalle = new TextBox();
            planoPiso = new EcoFacility.Presentacion.Controles.PlanoPiso();
            panelBarra.SuspendLayout();
            SuspendLayout();
            panelBarra.Controls.Add(lblAyuda);
            panelBarra.Controls.Add(cmbPeriodo);
            panelBarra.Controls.Add(lblPeriodo);
            panelBarra.Controls.Add(cmbPiso);
            panelBarra.Controls.Add(lblPiso);
            panelBarra.Controls.Add(lblTitulo);
            panelBarra.Dock = DockStyle.Top;
            panelBarra.Size = new Size(1000, 54);
            panelBarra.Name = "panelBarra";
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(22, 101, 52);
            lblTitulo.Location = new Point(12, 14);
            lblTitulo.Text = "Mapa de consumo";
            lblTitulo.Name = "lblTitulo";
            lblPiso.AutoSize = true;
            lblPiso.Location = new Point(210, 20);
            lblPiso.Text = "Piso:";
            lblPiso.Name = "lblPiso";
            cmbPiso.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPiso.Location = new Point(248, 16);
            cmbPiso.Size = new Size(230, 23);
            cmbPiso.Name = "cmbPiso";
            cmbPiso.SelectedIndexChanged += cmbPiso_SelectedIndexChanged;
            lblPeriodo.AutoSize = true;
            lblPeriodo.Location = new Point(495, 20);
            lblPeriodo.Text = "Periodo:";
            lblPeriodo.Name = "lblPeriodo";
            cmbPeriodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriodo.Location = new Point(553, 16);
            cmbPeriodo.Size = new Size(150, 23);
            cmbPeriodo.Name = "cmbPeriodo";
            cmbPeriodo.SelectedIndexChanged += cmbPeriodo_SelectedIndexChanged;
            lblAyuda.AutoSize = true;
            lblAyuda.Location = new Point(720, 20);
            lblAyuda.Text = "Haga clic en una zona para ver su detalle.";
            lblAyuda.ForeColor = Color.FromArgb(107, 114, 128);
            lblAyuda.Name = "lblAyuda";
            txtDetalle.BackColor = Color.White;
            txtDetalle.Dock = DockStyle.Right;
            txtDetalle.Font = new Font("Consolas", 9.5F);
            txtDetalle.Multiline = true;
            txtDetalle.ReadOnly = true;
            txtDetalle.Size = new Size(300, 596);
            txtDetalle.Name = "txtDetalle";
            planoPiso.Dock = DockStyle.Fill;
            planoPiso.Name = "planoPiso";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(planoPiso);
            Controls.Add(txtDetalle);
            Controls.Add(panelBarra);
            BackColor = Color.FromArgb(244, 246, 244);
            ClientSize = new Size(1000, 650);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Text = "Mapa de consumo";
            Name = "FrMapa";
            Load += FrMapa_Load;
            panelBarra.ResumeLayout(false);
            panelBarra.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelBarra;
        private Label lblTitulo;
        private Label lblPiso;
        private ComboBox cmbPiso;
        private Label lblPeriodo;
        private ComboBox cmbPeriodo;
        private Label lblAyuda;
        private TextBox txtDetalle;
        private EcoFacility.Presentacion.Controles.PlanoPiso planoPiso;
    }
}
