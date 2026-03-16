using System;
using System.Data;
using BibliotecaPIM.Models;
using Microsoft.Data.SqlClient;

namespace BibliotecaPIM.Data
{
    public class EmprestimoDAO
    {
        public void Registrar(Emprestimo emprestimo)
        {
            using (SqlConnection con = Conexao.ObterConexao())
            {
                con.Open();
                SqlTransaction transacao = con.BeginTransaction();

                try
                {
                    string sqlEmprestimo = @"INSERT INTO Emprestimos
                                             (IdLivro, IdUsuario, DataEmprestimo, DataPrevistaDevolucao, Status)
                                             VALUES (@IdLivro, @IdUsuario, @DataEmprestimo, @DataPrevistaDevolucao, @Status)";

                    using (SqlCommand cmd = new SqlCommand(sqlEmprestimo, con, transacao))
                    {
                        cmd.Parameters.AddWithValue("@IdLivro", emprestimo.IdLivro);
                        cmd.Parameters.AddWithValue("@IdUsuario", emprestimo.IdUsuario);
                        cmd.Parameters.AddWithValue("@DataEmprestimo", emprestimo.DataEmprestimo);
                        cmd.Parameters.AddWithValue("@DataPrevistaDevolucao", emprestimo.DataPrevistaDevolucao);
                        cmd.Parameters.AddWithValue("@Status", emprestimo.Status);
                        cmd.ExecuteNonQuery();
                    }

                    string sqlAtualizaLivro = @"UPDATE Livros SET Quantidade = Quantidade - 1,
                                               Disponivel = CASE WHEN Quantidade - 1 > 0 THEN 1 ELSE 0 END
                                               WHERE IdLivro = @IdLivro AND Quantidade > 0";

                    using (SqlCommand cmd = new SqlCommand(sqlAtualizaLivro, con, transacao))
                    {
                        cmd.Parameters.AddWithValue("@IdLivro", emprestimo.IdLivro);
                        int linhas = cmd.ExecuteNonQuery();
                        if (linhas == 0)
                        {
                            throw new Exception("Livro sem exemplares disponíveis.");
                        }
                    }

                    transacao.Commit();
                }
                catch
                {
                    transacao.Rollback();
                    throw;
                }
            }
        }

        public void RegistrarDevolucao(int idEmprestimo, int idLivro)
        {
            using (SqlConnection con = Conexao.ObterConexao())
            {
                con.Open();
                SqlTransaction transacao = con.BeginTransaction();

                try
                {
                    string sqlDevolucao = @"UPDATE Emprestimos
                                            SET DataDevolucao = @DataDevolucao, Status = 'Devolvido'
                                            WHERE IdEmprestimo = @IdEmprestimo";

                    using (SqlCommand cmd = new SqlCommand(sqlDevolucao, con, transacao))
                    {
                        cmd.Parameters.AddWithValue("@DataDevolucao", DateTime.Now);
                        cmd.Parameters.AddWithValue("@IdEmprestimo", idEmprestimo);
                        cmd.ExecuteNonQuery();
                    }

                    string sqlLivro = @"UPDATE Livros SET Quantidade = Quantidade + 1, Disponivel = 1
                                        WHERE IdLivro = @IdLivro";

                    using (SqlCommand cmd = new SqlCommand(sqlLivro, con, transacao))
                    {
                        cmd.Parameters.AddWithValue("@IdLivro", idLivro);
                        cmd.ExecuteNonQuery();
                    }

                    transacao.Commit();
                }
                catch
                {
                    transacao.Rollback();
                    throw;
                }
            }
        }

        public DataTable ListarEmprestimosAtivos()
        {
            DataTable tabela = new DataTable();
            string sql = @"SELECT E.IdEmprestimo, U.Nome AS Usuario, L.Titulo AS Livro,
                                  E.DataEmprestimo, E.DataPrevistaDevolucao, E.IdLivro
                           FROM Emprestimos E
                           INNER JOIN Usuarios U ON U.IdUsuario = E.IdUsuario
                           INNER JOIN Livros L ON L.IdLivro = E.IdLivro
                           WHERE E.Status = 'Aberto'
                           ORDER BY E.DataEmprestimo DESC";

            using (SqlConnection con = Conexao.ObterConexao())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(tabela);
            }

            return tabela;
        }
    }
}
