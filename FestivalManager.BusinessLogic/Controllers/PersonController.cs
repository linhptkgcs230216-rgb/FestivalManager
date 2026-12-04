using FestivalManager.BusinessLogic.Services;
using FestivalManager.Model.Entities;
using FestivalManager.Model.Enums;

namespace FestivalManager.BusinessLogic.Controllers;

public sealed class PersonController
{
    private readonly PersonManager _manager;

    public PersonController(PersonManager manager) => _manager = manager;
    // These methods keep form event handlers away from repository details.
    public List<Person> GetAll() => _manager.GetAll();
    public List<Person> GetByRole(PersonRole role) => _manager.GetByRole(role);
    public void Add(Person person) => _manager.Add(person);
    public void Update(Person person) => _manager.Update(person);
    public bool Delete(int id) => _manager.Delete(id);
}
