using meninoNey_mvc.Contexts;
using meninoNey_mvc.Models;

namespace meninoNey_mvc.Repositories
{
    public class MotivoRepository
    {
        private readonly MotivoDBContext _context;

        public MotivoRepository(MotivoDBContext context)
        {
            _context = context;
        }

        public List<Motivo> ObterMotivos()
        {
            return _context.Motivo.ToList();
        }

        public void Adicionar(Motivo m)
        {
            _context.Motivo.Add(m);
            _context.SaveChanges();
        }

        public void Deletar(int id)
        {
            var motivo = _context.Motivo.Find(id);
            if (motivo != null)
            {
                _context.Motivo.Remove(motivo);
                _context.SaveChanges();
            }
        }
    }
}