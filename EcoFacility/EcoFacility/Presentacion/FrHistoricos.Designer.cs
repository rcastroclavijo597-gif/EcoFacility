namespace EcoFacility.Presentacion
{
    partial class FrHistoricos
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
            lblZona = new Label();
            cmbZona = new ComboBox();
            lblOrden = new Label();
            cmbOrden = new ComboBox();
            btnOrdenar = new Button();
            panelFiltro = new Panel();
            rbUltimosDias = new RadioButton();
            nudDias = new NumericUpDown();
            lblDias = new Label();
            rbDia = new RadioButton();
            dtpDia = new DateTimePicker();
            chkHora = new CheckBox();
            cmbHora = new ComboBox();
            btnConsultar = new Button();
            panelInfo = new Panel();
            lblResultado = new Label();
            dgvLecturas = new DataGridView();
            panelBarra.SuspendLayout();
            panelFiltro.SuspendLayout();
            panelInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLecturas).BeginInit();
            SuspendLayout();
            panelBarra.Controls.Add(btnOrdenar);
            panelBarra.Controls.Add(cmbOrden);
            panelBarra.Controls.Add(lblOrden);
            panelBarra.Controls.Add(cmbZona);
            panelBarra.Controls.Add(lblZona);
            panelBarra.Controls.Add(lblTitulo);
            panelBarra.Dock = DockStyle.Top;
            panelBarra.Size = new Size(1000, 54);
            panelBarra.Name = "panelBarra";
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(22, 101, 52);
            lblTitulo.Location = new Point(12, 14);
            lblTitulo.Text = "Históricos";
            lblTitulo.Name = "lblTitulo";
            lblZona.AutoSize = true;
            lblZona.Location = new Point(130, 20);
            lblZona.Text = "Zona:";
            lblZona.Name = "lblZona";
            cmbZona.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbZona.Location = new Point(170, 16);
            cmbZona.Size = new Size(210, 23);
            cmbZona.Name = "cmbZona";
            lblOrden.AutoSize = true;
            lblOrden.Location = new Point(400, 20);
            lblOrden.Text = "Ordenar por:";
            lblOrden.Name = "lblOrden";
            cmbOrden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrden.Location = new Point(480, 16);
            cmbOrden.Size = new Size(190, 23);
            cmbOrden.Name = "cmbOrden";
            btnOrdenar.BackColor = Color.White;
            btnOrdenar.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnOrdenar.ForeColor = Color.FromArgb(22, 101, 52);
            btnOrdenar.FlatStyle = FlatStyle.Flat;
            btnOrdenar.Location = new Point(680, 12);
            btnOrdenar.Size = new Size(140, 30);
            btnOrdenar.Text = "Ordenar (QuickSort)";
            btnOrdenar.UseVisualStyleBackColor = false;
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Click += btnOrdenar_Click;
            panelFiltro.Controls.Add(btnConsultar);
            panelFiltro.Controls.Add(cmbHora);
            panelFiltro.Controls.Add(chkHora);
            panelFiltro.Controls.Add(dtpDia);
            panelFiltro.Controls.Add(rbDia);
            panelFiltro.Controls.Add(lblDias);
            panelFiltro.Controls.Add(nudDias);
            panelFiltro.Controls.Add(rbUltimosDias);
            panelFiltro.Dock = DockStyle.Top;
            panelFiltro.Size = new Size(1000, 44);
            panelFiltro.Name = "panelFiltro";
            rbUltimosDias.AutoSize = true;
            rbUltimosDias.Checked = true;
            rbUltimosDias.Location = new Point(12, 12);
            rbUltimosDias.Text = "Últimos";
            rbUltimosDias.Name = "rbUltimosDias";
            rbUltimosDias.CheckedChanged += Opcion_CheckedChanged;
            nudDias.Location = new Point(82, 10);
            nudDias.Size = new Size(55, 23);
            nudDias.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudDias.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDias.Value = new decimal(new int[] { 7, 0, 0, 0 });
            nudDias.Name = "nudDias";
            lblDias.AutoSize = true;
            lblDias.Location = new Point(142, 14);
            lblDias.Text = "días";
            lblDias.Name = "lblDias";
            rbDia.AutoSize = true;
            rbDia.Location = new Point(200, 12);
            rbDia.Text = "Día:";
            rbDia.Name = "rbDia";
            rbDia.CheckedChanged += Opcion_CheckedChanged;
            dtpDia.Format = DateTimePickerFormat.Short;
            dtpDia.Location = new Point(250, 10);
            dtpDia.Size = new Size(110, 23);
            dtpDia.Name = "dtpDia";
            chkHora.AutoSize = true;
            chkHora.Location = new Point(375, 12);
            chkHora.Text = "Hora:";
            chkHora.Name = "chkHora";
            chkHora.CheckedChanged += Opcion_CheckedChanged;
            cmbHora.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHora.Location = new Point(435, 10);
            cmbHora.Size = new Size(120, 23);
            cmbHora.Name = "cmbHora";
            btnConsultar.BackColor = Color.FromArgb(22, 101, 52);
            btnConsultar.FlatAppearance.BorderSize = 0;
            btnConsultar.ForeColor = Color.White;
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.Location = new Point(570, 7);
            btnConsultar.Size = new Size(100, 30);
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Click += btnConsultar_Click;
            panelInfo.Controls.Add(lblResultado);
            panelInfo.Dock = DockStyle.Top;
            panelInfo.Size = new Size(1000, 28);
            panelInfo.Name = "panelInfo";
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(12, 6);
            lblResultado.Text = "Presione Consultar para cargar las lecturas.";
            lblResultado.ForeColor = Color.FromArgb(107, 114, 128);
            lblResultado.Name = "lblResultado";
            dgvLecturas.AllowUserToAddRows = false;
            dgvLecturas.AllowUserToDeleteRows = false;
            dgvLecturas.AllowUserToResizeRows = false;
            dgvLecturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLecturas.BackgroundColor = Color.White;
            dgvLecturas.BorderStyle = BorderStyle.None;
            dgvLecturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLecturas.Dock = DockStyle.Fill;
            dgvLecturas.MultiSelect = false;
            dgvLecturas.ReadOnly = true;
            dgvLecturas.RowHeadersVisible = false;
            dgvLecturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLecturas.Name = "dgvLecturas";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvLecturas);
            Controls.Add(panelInfo);
            Controls.Add(panelFiltro);
            Controls.Add(panelBarra);
            BackColor = Color.FromArgb(244, 246, 244);
            ClientSize = new Size(1000, 650);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Text = "Históricos";
            Name = "FrHistoricos";
            Load += FrHistoricos_Load;
            ((System.ComponentModel.ISupportInitialize)nudDias).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLecturas).EndInit();
            panelBarra.ResumeLayout(false);
            panelBarra.PerformLayout();
            panelFiltro.ResumeLayout(false);
            panelFiltro.PerformLayout();
            panelInfo.ResumeLayout(false);
            panelInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelBarra;
        private Label lblTitulo;
        private Label lblZona;
        private ComboBox cmbZona;
        private Label lblOrden;
        private ComboBox cmbOrden;
        private Button btnOrdenar;
        private Panel panelFiltro;
        private RadioButton rbUltimosDias;
        private NumericUpDown nudDias;
        private Label lblDias;
        private RadioButton rbDia;
        private DateTimePicker dtpDia;
        private CheckBox chkHora;
        private ComboBox cmbHora;
        private Button btnConsultar;
        private Panel panelInfo;
        private Label lblResultado;
        private DataGridView dgvLecturas;
    }
}
