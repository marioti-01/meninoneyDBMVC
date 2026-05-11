namespace meninoNey_mvc.Models
{
    public class Motivo
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Categoria { get; set; }

        public int Relevancia { get; set; }

        public DateTime DataRegistro { get; set; }

        public bool Favoravel { get; set; }

        public string? Descricao { get; set; }
    }
}