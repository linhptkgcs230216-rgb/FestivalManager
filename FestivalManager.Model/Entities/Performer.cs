using FestivalManager.Model.Enums;

namespace FestivalManager.Model.Entities;

public sealed class Performer : Person
{
    // A performer has one fee and the two genres required by the business rules.
    public decimal Fee { get; private set; }
    public IReadOnlyList<string> Genres { get; private set; } = [];
    public override PersonRole Role => PersonRole.Performer;
    public override string Details => $"Fee: {Fee:0.00}; Genres: {string.Join(", ", Genres)}";

    public Performer(string name, string telephone, string email, decimal fee,
        IEnumerable<string> genres, int personId = 0) : base(name, telephone, email, personId)
    {
        UpdateDetails(fee, genres);
    }

    // Validate money and normalize genre names before changing the object.
    public void UpdateDetails(decimal fee, IEnumerable<string> genres)
    {
        if (fee < 0) throw new ArgumentException("Fee cannot be negative.");
        Fee = fee;
        Genres = CleanList(genres);
    }

    // Remove blanks and case-insensitive duplicates from comma-separated form input.
    internal static string[] CleanList(IEnumerable<string> values) => values
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .Select(value => value.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToArray();
}
