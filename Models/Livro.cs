namespace BibliotecaPIM.Models
{
    public class Livro
    {
        public int IdLivro { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Categoria { get; set; }
        public string ISBN { get; set; }
        public int AnoPublicacao { get; set; }
        public int Quantidade { get; set; }
        public bool Disponivel { get; set; }
    }
}
