namespace EcoFacility.Presentacion
{
    partial class FrLogin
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
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblClave = new Label();
            txtClave = new TextBox();
            lblError = new Label();
            btnIngresar = new Button();
            SuspendLayout();
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(22, 101, 52);
            lblTitulo.Location = new Point(40, 24);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(197, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "EcoFacility";
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitulo.Location = new Point(44, 74);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(290, 34);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Consumo energético en bloques académicos\r\nUniversidad Popular del Cesar · Seccional Aguachica";
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI Semibold", 10F);
            lblUsuario.Location = new Point(44, 125);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(57, 19);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            txtUsuario.Font = new Font("Segoe UI", 11F);
            txtUsuario.Location = new Point(44, 148);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(290, 27);
            txtUsuario.TabIndex = 3;
            lblClave.AutoSize = true;
            lblClave.Font = new Font("Segoe UI Semibold", 10F);
            lblClave.Location = new Point(44, 188);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(77, 19);
            lblClave.TabIndex = 4;
            lblClave.Text = "Contraseña";
            txtClave.Font = new Font("Segoe UI", 11F);
            txtClave.Location = new Point(44, 211);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(290, 27);
            txtClave.TabIndex = 5;
            txtClave.UseSystemPasswordChar = true;
            lblError.AutoSize = true;
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(44, 248);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);
            lblError.TabIndex = 6;
            btnIngresar.BackColor = Color.FromArgb(22, 101, 52);
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI Semibold", 10F);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(44, 272);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(290, 38);
            btnIngresar.TabIndex = 7;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            AcceptButton = btnIngresar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(380, 340);
            Controls.Add(btnIngresar);
            Controls.Add(lblError);
            Controls.Add(txtClave);
            Controls.Add(lblClave);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EcoFacility · Iniciar sesión";
            Shown += FrLogin_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblClave;
        private TextBox txtClave;
        private Label lblError;
        private Button btnIngresar;
    }
}
