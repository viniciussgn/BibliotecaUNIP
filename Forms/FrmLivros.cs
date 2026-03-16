using System;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaPIM.Data;
using BibliotecaPIM.Models;

namespace BibliotecaPIM.Forms
{
    public class FrmLivros : Form
    {
        private TextBox txtTitulo;
        private TextBox txtAutor;
        private TextBox txtCategoria;
        private TextBox txtISBN;
        private NumericUpDown numAno;
        private NumericUpDown numQuantidade;
        private DataGridView dgvLivros;
        private readonly LivroDAO livroDAO = new LivroDAO();

        public FrmLivros()
        {
            Text = "Cadastro de Livros";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 520);

            CriarComponentes();
            CarregarLivros();
        }

        private void CriarComponentes()
        {
            Label lblTitulo = new Label { Text = "Título:", Location = new Point(20, 20) };
            txtTitulo = new TextBox { Location = new Point(100, 15), Width = 250 };

            Label lblAutor = new Label { Text = "Autor:", Location = new Point(20, 55) };
            txtAutor = new TextBox { Location = new Point(100, 50), Width = 250 };

            Label lblCategoria = new Label { Text = "Categoria:", Location = new Point(20, 90) };
            txtCategoria = new TextBox { Location = new Point(100, 85), Width = 250 };

            Label lblISBN = new Label { Text = "ISBN:", Location = new Point(20, 125) };
            txtISBN = new TextBox { Location = new Point(100, 120), Width = 250 };

            Label lblAno = new Label { Text = "Ano:", Location = new Point(20, 160) };
            numAno = new NumericUpDown { Location = new Point(100, 155), Width = 100, Minimum = 1900, Maximum = 2100, Value = 2024 };

            Label lblQuantidade = new Label { Text = "Quantidade:", Location = new Point(20, 195) };
            numQuantidade = new NumericUpDown { Location = new Point(100, 190), Width = 100, Minimum = 1, Maximum = 999, Value = 1 };

            Button btnSalvar = new Button { Text = "Salvar", Location = new Point(100, 230), Width = 120 };
            btnSalvar.Click += BtnSalvar_Click;

            dgvLivros = new DataGridView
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
                lblTitulo, txtTitulo, lblAutor, txtAutor, lblCategoria, txtCategoria,
                lblISBN, txtISBN, lblAno, numAno, lblQuantidade, numQuantidade,
                btnSalvar, dgvLivros
            });
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                MessageBox.Show("Preencha ao menos título e autor.");
                return;
            }

            Livro livro = new Livro
            {
                Titulo = txtTitulo.Text,
                Autor = txtAutor.Text,
                Categoria = txtCategoria.Text,
                ISBN = txtISBN.Text,
                AnoPublicacao = (int)numAno.Value,
                Quantidade = (int)numQuantidade.Value,
                Disponivel = true
            };

            try
            {
                livroDAO.Inserir(livro);
                MessageBox.Show("Livro cadastrado com sucesso.");
                LimparCampos();
                CarregarLivros();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar livro: " + ex.Message);
            }
        }

        private void CarregarLivros()
        {
            dgvLivros.DataSource = null;
            dgvLivros.DataSource = livroDAO.ListarTodos();
        }

        private void LimparCampos()
        {
            txtTitulo.Clear();
            txtAutor.Clear();
            txtCategoria.Clear();
            txtISBN.Clear();
            numAno.Value = 2024;
            numQuantidade.Value = 1;
        }
    }
}
