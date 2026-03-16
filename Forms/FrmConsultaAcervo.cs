using System;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaPIM.Data;

namespace BibliotecaPIM.Forms
{
    public class FrmConsultaAcervo : Form
    {
        private TextBox txtBusca;
        private DataGridView dgvAcervo;
        private readonly LivroDAO livroDAO = new LivroDAO();

        public FrmConsultaAcervo()
        {
            Text = "Consulta de Acervo";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(820, 450);

            Label lblBusca = new Label { Text = "Buscar por título:", Location = new Point(20, 20) };
            txtBusca = new TextBox { Location = new Point(130, 15), Width = 400 };
            Button btnBuscar = new Button { Text = "Buscar", Location = new Point(550, 14), Width = 90 };
            btnBuscar.Click += BtnBuscar_Click;

            dgvAcervo = new DataGridView
            {
                Location = new Point(20, 55),
                Width = 760,
                Height = 320,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            Controls.AddRange(new Control[] { lblBusca, txtBusca, btnBuscar, dgvAcervo });
            dgvAcervo.DataSource = livroDAO.ListarTodos();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            dgvAcervo.DataSource = livroDAO.BuscarPorTitulo(txtBusca.Text);
        }
    }
}
