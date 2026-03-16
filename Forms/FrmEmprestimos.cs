using System;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaPIM.Data;
using BibliotecaPIM.Models;

namespace BibliotecaPIM.Forms
{
    public class FrmEmprestimos : Form
    {
        private NumericUpDown numIdLivro;
        private NumericUpDown numIdUsuario;
        private DateTimePicker dtpPrevista;
        private readonly EmprestimoDAO emprestimoDAO = new EmprestimoDAO();

        public FrmEmprestimos()
        {
            Text = "Registro de Empréstimos";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(430, 280);

            Label lblLivro = new Label { Text = "ID do livro:", Location = new Point(30, 35) };
            numIdLivro = new NumericUpDown { Location = new Point(160, 30), Width = 180, Minimum = 1, Maximum = 99999 };

            Label lblUsuario = new Label { Text = "ID do usuário:", Location = new Point(30, 75) };
            numIdUsuario = new NumericUpDown { Location = new Point(160, 70), Width = 180, Minimum = 1, Maximum = 99999 };

            Label lblPrevista = new Label { Text = "Devolução prevista:", Location = new Point(30, 115) };
            dtpPrevista = new DateTimePicker { Location = new Point(160, 110), Width = 180, Value = DateTime.Now.AddDays(7) };

            Button btnRegistrar = new Button { Text = "Registrar", Location = new Point(160, 160), Width = 120 };
            btnRegistrar.Click += BtnRegistrar_Click;

            Controls.AddRange(new Control[] { lblLivro, numIdLivro, lblUsuario, numIdUsuario, lblPrevista, dtpPrevista, btnRegistrar });
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            Emprestimo emprestimo = new Emprestimo
            {
                IdLivro = (int)numIdLivro.Value,
                IdUsuario = (int)numIdUsuario.Value,
                DataEmprestimo = DateTime.Now,
                DataPrevistaDevolucao = dtpPrevista.Value,
                Status = "Aberto"
            };

            try
            {
                emprestimoDAO.Registrar(emprestimo);
                MessageBox.Show("Empréstimo registrado com sucesso.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao registrar empréstimo: " + ex.Message);
            }
        }
    }
}
