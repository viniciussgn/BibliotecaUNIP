using System.Collections.Generic;
using BibliotecaPIM.Models;
using Microsoft.Data.SqlClient;

namespace BibliotecaPIM.Data
{
    public class LivroDAO
    {
        public void Inserir(Livro livro)
        {
            string sql = @"INSERT INTO Livros
                           (Titulo, Autor, Categoria, ISBN, AnoPublicacao, Quantidade, Disponivel)
                           VALUES (@Titulo, @Autor, @Categoria, @ISBN, @AnoPublicacao, @Quantidade, @Disponivel)";

            using (SqlConnection con = Conexao.ObterConexao())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Titulo", livro.Titulo);
                cmd.Parameters.AddWithValue("@Autor", livro.Autor);
                cmd.Parameters.AddWithValue("@Categoria", livro.Categoria);
                cmd.Parameters.AddWithValue("@ISBN", livro.ISBN);
                cmd.Parameters.AddWithValue("@AnoPublicacao", livro.AnoPublicacao);
                cmd.Parameters.AddWithValue("@Quantidade", livro.Quantidade);
                cmd.Parameters.AddWithValue("@Disponivel", livro.Disponivel);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Livro> ListarTodos()
        {
            List<Livro> lista = new List<Livro>();
            string sql = "SELECT * FROM Livros ORDER BY Titulo";

            using (SqlConnection con = Conexao.ObterConexao())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Livro
                        {
                            IdLivro = (int)dr["IdLivro"],
                            Titulo = dr["Titulo"].ToString(),
                            Autor = dr["Autor"].ToString(),
                            Categoria = dr["Categoria"].ToString(),
                            ISBN = dr["ISBN"].ToString(),
                            AnoPublicacao = (int)dr["AnoPublicacao"],
                            Quantidade = (int)dr["Quantidade"],
                            Disponivel = (bool)dr["Disponivel"]
                        });
                    }
                }
            }

            return lista;
        }

        public List<Livro> BuscarPorTitulo(string texto)
        {
            List<Livro> lista = new List<Livro>();
            string sql = "SELECT * FROM Livros WHERE Titulo LIKE @Texto ORDER BY Titulo";

            using (SqlConnection con = Conexao.ObterConexao())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Texto", "%" + texto + "%");
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Livro
                        {
                            IdLivro = (int)dr["IdLivro"],
                            Titulo = dr["Titulo"].ToString(),
                            Autor = dr["Autor"].ToString(),
                            Categoria = dr["Categoria"].ToString(),
                            ISBN = dr["ISBN"].ToString(),
                            AnoPublicacao = (int)dr["AnoPublicacao"],
                            Quantidade = (int)dr["Quantidade"],
                            Disponivel = (bool)dr["Disponivel"]
                        });
                    }
                }
            }

            return lista;
        }
    }
}
