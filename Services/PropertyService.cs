using MVC_injection.Data;
using MVC_injection.Services;
using MVC_injection.Models;


namespace MVC_injection.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly ApplicationDbContext _context;

        public PropertyService(ApplicationDbContext context)
        {
            _context = context;
            Console.WriteLine("PropertyService Created");
        }

        public IEnumerable<Property> GetAll()
        {
            return _context.Properties.ToList();
        }

        public Property GetById(int id)
        {
            return _context.Properties.Find(id);
        }

        public void Add(Property property)
        {
            _context.Properties.Add(property);
            _context.SaveChanges();
        }

        // UPDATE
        public void Update(Property property)
        {
            _context.Properties.Update(property);
            _context.SaveChanges();
        }

        // DELETE
        public void Delete(int id)
        {
            var property = _context.Properties.Find(id);
            if (property != null)
            {
                _context.Properties.Remove(property);
                _context.SaveChanges();
            }
        }
    }
}
