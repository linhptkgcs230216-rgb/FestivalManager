using FestivalManager.DataAccess.Common;
using FestivalManager.Model.Entities;
using FestivalManager.Model.Enums;

namespace FestivalManager.BusinessLogic.Services;

public sealed class PersonManager
{
    private readonly IPersonRepository _repository;

    public PersonManager(IPersonRepository repository) => _repository = repository;
    public List<Person> GetAll() => _repository.GetAll();
    public List<Person> GetByRole(PersonRole role) => _repository.GetByRole(role);

    // Apply business rules before asking the repository to insert a record.
    public void Add(Person person)
    {
        Validate(person);
        if (_repository.EmailExists(person.Email)) throw new ArgumentException("That email address is already in use.");
        _repository.Add(person);
    }

    // Editing uses the same rules while excluding the selected ID from email checks.
    public void Update(Person person)
    {
        Validate(person);
        if (_repository.EmailExists(person.Email, person.PersonId)) throw new ArgumentException("That email address is already in use.");
        _repository.Update(person);
    }

    public bool Delete(int id) => id > 0 && _repository.Delete(id);

    // Enforce the requested number of genres and categories at the business layer.
    private static void Validate(Person person)
    {
        string phone = new(person.Telephone.Where(character =>
            !char.IsWhiteSpace(character) && character is not '-' and not '(' and not ')').ToArray());
        bool validVietnameseMobile = phone.Length == 10
            && phone[0] == '0'
            && "35789".Contains(phone[1])
            && phone[2..].All(char.IsDigit);
        validVietnameseMobile |= phone.Length == 12
            && phone.StartsWith("+84", StringComparison.Ordinal)
            && "35789".Contains(phone[3])
            && phone[3..].All(char.IsDigit);
        if (!validVietnameseMobile)
            throw new ArgumentException("Enter a Vietnamese mobile number, for example 0912345678 or +84912345678.");

        if (!person.Email.EndsWith("@gre.ac.uk", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Email must end with @gre.ac.uk.");

        if (person is Performer performer && performer.Genres.Count != 2)
            throw new ArgumentException("Enter exactly two genres for a performer.");
        if (person is Vendor vendor && vendor.Categories.Count != 3)
            throw new ArgumentException("Enter exactly three product categories for a vendor.");
    }
}
