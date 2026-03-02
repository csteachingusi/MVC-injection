using MVC_injection.Models;

namespace MVC_injection.Services
{
    public interface IPropertyService
    {
        IEnumerable<Property> GetAll();
        Property GetById(int id);
        void Add(Property property);
        void Update(Property property);
        void Delete(int id);

    }
}
