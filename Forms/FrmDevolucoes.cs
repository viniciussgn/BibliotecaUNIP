using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaPIM.Data;

namespace BibliotecaPIM.Forms
{
    public class FrmDevolucoes : Form
    {
        private DataGridView dgvEmprestimos;
        private readonly EmprestimoDAO emprestimoDAO = new EmprestimoDAO();

        public FrmDevolucoes()
        {
            Text = "Devoluções";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(820, 430);

            dgvEmprestimos = new DataGridView
            {
                Location = new Point(15, 15),
                Width = 770,
                Height = 300,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            Button btnAtualizar = new Button { Text = "Atualizar lista", Location = new Point(15, 330), Width = 140 };
            btnAtualizar.Click += (s, e) => CarregarEmprestimos();

            Button btnDevolver = new Button { Text = "Registrar devolução", Location = new Point(170, 330), Width = 160 };
            btnDevolver.Click += BtnDevolver_Click;

            Controls.Add(dgvEmprestimos);
            Controls.Add(btnAtualizar);
            Controls.Add(btnDevolver);

            CarregarEmprestimos();
        }

        private void CarregarEmprestimos()
        {
            dgvEmprestimos.DataSource = emprestimoDAO.ListarEmprestimosAtivos();
        }

        private void BtnDevolver_Click(object sender, EventArgs e)
        {
            if (dgvEmprestimos.CurrentRow == null)
            {
                MessageBox.Show("Selecione um empréstimo.");
                return;
            }

            int idEmprestimo = Convert.ToInt32(dgvEmprestimos.CurrentRow.Cells["IdEmprestimo"].Value);
            int idLivro = Convert.ToInt32(dgvEmprestimos.CurrentRow.Cells["IdLivro"].Value);

            try
            {
                emprestimoDAO.RegistrarDevolucao(idEmprestimo, idLivro);
                MessageBox.Show("Devolução registrada com sucesso.");
                CarregarEmprestimos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao registrar devolução: " + ex.Message);
            }
        }
    }
}
