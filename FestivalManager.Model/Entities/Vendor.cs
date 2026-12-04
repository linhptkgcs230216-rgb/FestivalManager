using FestivalManager.Model.Enums;

namespace FestivalManager.Model.Entities;

public sealed class Vendor : Person
{
    // Product categories are stored separately from common contact details.
    public IReadOnlyList<string> Categories { get; private set; } = [];
    public override PersonRole Role => PersonRole.Vendor;
    public override string Details => $"Categories: {string.Join(", ", Categories)}";

    public Vendor(string name, string telephone, string email,
        IEnumerable<string> categories, int personId = 0) : base(name, telephone, email, personId)
    {
        // The manager checks that exactly three distinct categories were supplied.
        Categories = Performer.CleanList(categories);
    }
}
