using System;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaPIM.Data;
using BibliotecaPIM.Models;

namespace BibliotecaPIM.Forms
{
    public class FrmUsuarios : Form
    {
        private TextBox txtNome;
        private TextBox txtCPF;
        private TextBox txtEmail;
        private TextBox txtTelefone;
        private ComboBox cboTipo;
        private DataGridView dgvUsuarios;
        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();

        public FrmUsuarios()
        {
            Text = "Cadastro de Usuários";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 520);

            CriarComponentes();
            CarregarUsuarios();
        }

        private void CriarComponentes()
        {
            Label lblNome = new Label { Text = "Nome:", Location = new Point(20, 20) };
            txtNome = new TextBox { Location = new Point(100, 15), Width = 250 };

            Label lblCPF = new Label { Text = "CPF:", Location = new Point(20, 55) };
            txtCPF = new TextBox { Location = new Point(100, 50), Width = 250 };

            Label lblEmail = new Label { Text = "E-mail:", Location = new Point(20, 90) };
            txtEmail = new TextBox { Location = new Point(100, 85), Width = 250 };

            Label lblTelefone = new Label { Text = "Telefone:", Location = new Point(20, 125) };
            txtTelefone = new TextBox { Location = new Point(100, 120), Width = 250 };

            Label lblTipo = new Label { Text = "Tipo:", Location = new Point(20, 160) };
            cboTipo = new ComboBox { Location = new Point(100, 155), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTipo.Items.AddRange(new string[] { "Aluno", "Professor", "Funcionário" });
            cboTipo.SelectedIndex = 0;

            Button btnSalvar = new Button { Text = "Salvar", Location = new Point(100, 200), Width = 120 };
            btnSalvar.Click += BtnSalvar_Click;

            dgvUsuarios = new DataGridView
            {
                Location = new Point(390, 15),
                Width = 480,
                Height = 430,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            Controls.AddRange(new Control[]
            {
                lblNome, txtNome, lblCPF, txtCPF, lblEmail, txtEmail,
                lblTelefone, txtTelefone, lblTipo, cboTipo, btnSalvar, dgvUsuarios
            });
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtCPF.Text))
            {
                MessageBox.Show("Preencha nome e CPF.");
                return;
            }

            Usuario usuario = new Usuario
            {
                Nome = txtNome.Text,
                CPF = txtCPF.Text,
                Email = txtEmail.Text,
                Telefone = txtTelefone.Text,
                TipoUsuario = cboTipo.Text,
                Ativo = true
            };

            try
            {
                usuarioDAO.Inserir(usuario);
                MessageBox.Show("Usuário cadastrado com sucesso.");
                LimparCampos();
                CarregarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar usuário: " + ex.Message);
            }
        }

        private void CarregarUsuarios()
        {
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = usuarioDAO.ListarTodos();
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtCPF.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();
            cboTipo.SelectedIndex = 0;
        }
    }
}
