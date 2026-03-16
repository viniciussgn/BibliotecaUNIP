using System;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaPIM.Data;

namespace BibliotecaPIM.Forms
{
    public class FrmRelatorios : Form
    {
        private DataGridView dgvRelatorio;
        private readonly EmprestimoDAO emprestimoDAO = new EmprestimoDAO();

        public FrmRelatorios()
        {
            Text = "Relatórios";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(820, 430);

            Label lbl = new Label
            {
                Text = "Relatório simples de empréstimos em aberto",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            dgvRelatorio = new DataGridView
            {
                Location = new Point(20, 60),
                Width = 760,
                Height = 300,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            Button btnCarregar = new Button { Text = "Carregar", Location = new Point(20, 370), Width = 120 };
            btnCarregar.Click += (s, e) => dgvRelatorio.DataSource = emprestimoDAO.ListarEmprestimosAtivos();

            Controls.Add(lbl);
            Controls.Add(dgvRelatorio);
            Controls.Add(btnCarregar);
        }
    }
}
