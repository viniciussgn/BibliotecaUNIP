using System;
using System.Drawing;
using System.Windows.Forms;

namespace BibliotecaPIM.Forms
{
    public class FrmLogin : Form
    {
        private TextBox txtUsuario;
        private TextBox txtSenha;
        private Button btnEntrar;

        public FrmLogin()
        {
            Text = "Login - Sistema de Biblioteca";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(420, 260);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label lblTitulo = new Label
            {
                Text = "Sistema de Biblioteca",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(110, 20)
            };

            Label lblUsuario = new Label { Text = "Usuário:", Location = new Point(60, 80), AutoSize = true };
            txtUsuario = new TextBox { Location = new Point(140, 75), Width = 180 };

            Label lblSenha = new Label { Text = "Senha:", Location = new Point(60, 120), AutoSize = true };
            txtSenha = new TextBox { Location = new Point(140, 115), Width = 180, PasswordChar = '*' };

            btnEntrar = new Button { Text = "Entrar", Location = new Point(140, 160), Width = 100 };
            btnEntrar.Click += BtnEntrar_Click;

            Controls.Add(lblTitulo);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(lblSenha);
            Controls.Add(txtSenha);
            Controls.Add(btnEntrar);
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "admin" && txtSenha.Text == "123")
            {
                Hide();
                FrmMenu menu = new FrmMenu();
                menu.FormClosed += (s, args) => Close();
                menu.Show();
            }
            else
            {
                MessageBox.Show("Usuário ou senha inválidos.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
