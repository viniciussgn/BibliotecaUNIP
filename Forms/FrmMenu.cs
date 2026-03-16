using System;
using System.Drawing;
using System.Windows.Forms;

namespace BibliotecaPIM.Forms
{
    public class FrmMenu : Form
    {
        public FrmMenu()
        {
            Text = "Menu Principal";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(600, 380);

            Label lbl = new Label
            {
                Text = "Sistema de Gerenciamento de Biblioteca",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(100, 25)
            };

            Button btnLivros = CriarBotao("Cadastro de Livros", 60, 90, (s, e) => new FrmLivros().ShowDialog());
            Button btnUsuarios = CriarBotao("Cadastro de Usuários", 300, 90, (s, e) => new FrmUsuarios().ShowDialog());
            Button btnEmprestimos = CriarBotao("Empréstimos", 60, 160, (s, e) => new FrmEmprestimos().ShowDialog());
            Button btnDevolucoes = CriarBotao("Devoluções", 300, 160, (s, e) => new FrmDevolucoes().ShowDialog());
            Button btnConsulta = CriarBotao("Consulta de Acervo", 60, 230, (s, e) => new FrmConsultaAcervo().ShowDialog());
            Button btnRelatorios = CriarBotao("Relatórios", 300, 230, (s, e) => new FrmRelatorios().ShowDialog());

            Controls.Add(lbl);
            Controls.AddRange(new Control[] { btnLivros, btnUsuarios, btnEmprestimos, btnDevolucoes, btnConsulta, btnRelatorios });
        }

        private Button CriarBotao(string texto, int x, int y, EventHandler evento)
        {
            Button botao = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(200, 45)
            };
            botao.Click += evento;
            return botao;
        }
    }
}
