using FestivalManager.Model.Entities;
using FestivalManager.Model.Enums;

namespace FestivalManager.DataAccess.Common;

public interface IPersonRepository
{
    List<Person> GetAll();
    List<Person> GetByRole(PersonRole role);
    void Add(Person person);
    void Update(Person person);
    bool Delete(int personId);
    bool EmailExists(string email, int exceptPersonId = 0);
}
