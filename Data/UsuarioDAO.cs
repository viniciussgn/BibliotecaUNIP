using System.Collections.Generic;
using BibliotecaPIM.Models;
using Microsoft.Data.SqlClient;

namespace BibliotecaPIM.Data
{
    public class UsuarioDAO
    {
        public void Inserir(Usuario usuario)
        {
            string sql = @"INSERT INTO Usuarios
                           (Nome, CPF, Email, Telefone, TipoUsuario, Ativo)
                           VALUES (@Nome, @CPF, @Email, @Telefone, @TipoUsuario, @Ativo)";

            using (SqlConnection con = Conexao.ObterConexao())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Nome", usuario.Nome);
                cmd.Parameters.AddWithValue("@CPF", usuario.CPF);
                cmd.Parameters.AddWithValue("@Email", usuario.Email);
                cmd.Parameters.AddWithValue("@Telefone", usuario.Telefone);
                cmd.Parameters.AddWithValue("@TipoUsuario", usuario.TipoUsuario);
                cmd.Parameters.AddWithValue("@Ativo", usuario.Ativo);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Usuario> ListarTodos()
        {
            List<Usuario> lista = new List<Usuario>();
            string sql = "SELECT * FROM Usuarios ORDER BY Nome";

            using (SqlConnection con = Conexao.ObterConexao())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            IdUsuario = (int)dr["IdUsuario"],
                            Nome = dr["Nome"].ToString(),
                            CPF = dr["CPF"].ToString(),
                            Email = dr["Email"].ToString(),
                            Telefone = dr["Telefone"].ToString(),
                            TipoUsuario = dr["TipoUsuario"].ToString(),
                            Ativo = (bool)dr["Ativo"]
                        });
                    }
                }
            }

            return lista;
        }
    }
}
