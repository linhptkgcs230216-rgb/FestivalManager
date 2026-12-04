using FestivalManager.Model.Enums;

namespace FestivalManager.Model.Entities;

public abstract class Person
{
    // Private setters keep the shared contact data valid after construction.
    public int PersonId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Telephone { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public abstract PersonRole Role { get; }
    public abstract string Details { get; }

    // New records use ID zero; the database assigns a real ID when saved.
    protected Person(string name, string telephone, string email, int personId = 0)
    {
        PersonId = personId;
        UpdateContact(name, telephone, email);
    }

    // The repository calls this after an insert returns the generated key.
    public void SetId(int id) => PersonId = id;

    // Reuse the same checks for new and edited contact details.
    public void UpdateContact(string name, string telephone, string email)
    {
        Name = Required(name, "Name");
        Telephone = Required(telephone, "Telephone");
        Email = Required(email, "Email");
        if (!System.Net.Mail.MailAddress.TryCreate(Email, out var address) || address.Address != Email)
            throw new ArgumentException("Enter a valid email address.");
    }

    // Trim input and reject empty strings before storing them.
    protected static string Required(string? value, string label) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException($"{label} is required.") : value.Trim();
}
