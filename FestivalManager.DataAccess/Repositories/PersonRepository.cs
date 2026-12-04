using FestivalManager.DataAccess.Common;
using FestivalManager.Model.Entities;
using FestivalManager.Model.Enums;
using Microsoft.Data.SqlClient;

namespace FestivalManager.DataAccess.Repositories;

public sealed class PersonRepository : IPersonRepository
{
    private readonly string _connectionString;

    public PersonRepository(string connectionString) => _connectionString = connectionString;

    // Read every role, or add a role filter when the form requests one.
    public List<Person> GetAll() => ReadPeople(null);
    public List<Person> GetByRole(PersonRole role) => ReadPeople(role);

    // Fetch the shared rows first, then load each role's link-table values.
    private List<Person> ReadPeople(PersonRole? role)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        var people = new List<Person>();
        var sql = "SELECT person_id, name, telephone, email, role, fee, hourly_rate, employment_type, weekly_hours FROM people";
        if (role.HasValue) sql += " WHERE role=@role";
        sql += " ORDER BY person_id";
        using var command = new SqlCommand(sql, connection);
        if (role.HasValue) command.Parameters.AddWithValue("@role", role.Value.ToString());
        var rows = new List<(int Id, string Name, string Telephone, string Email, PersonRole Role,
            decimal? Fee, decimal? Rate, string? Employment, int? Hours)>();
        using (var reader = command.ExecuteReader())
        {
            var idIndex = reader.GetOrdinal("person_id");
            var nameIndex = reader.GetOrdinal("name");
            var telephoneIndex = reader.GetOrdinal("telephone");
            var emailIndex = reader.GetOrdinal("email");
            var roleIndex = reader.GetOrdinal("role");
            var feeIndex = reader.GetOrdinal("fee");
            var rateIndex = reader.GetOrdinal("hourly_rate");
            var employmentIndex = reader.GetOrdinal("employment_type");
            var hoursIndex = reader.GetOrdinal("weekly_hours");
            while (reader.Read())
                rows.Add((reader.GetInt32(idIndex), reader.GetString(nameIndex), reader.GetString(telephoneIndex),
                    reader.GetString(emailIndex), Enum.Parse<PersonRole>(reader.GetString(roleIndex)),
                    reader.IsDBNull(feeIndex) ? null : reader.GetDecimal(feeIndex),
                    reader.IsDBNull(rateIndex) ? null : reader.GetDecimal(rateIndex),
                    reader.IsDBNull(employmentIndex) ? null : reader.GetString(employmentIndex),
                    reader.IsDBNull(hoursIndex) ? null : Convert.ToInt32(reader.GetValue(hoursIndex))));
        }
        foreach (var row in rows)
        {
            if (row.Role == PersonRole.Performer)
                people.Add(new Performer(row.Name, row.Telephone, row.Email, row.Fee!.Value,
                    GetChildren(connection, "performer_genres", "genre", row.Id), row.Id));
            else if (row.Role == PersonRole.Crew)
                people.Add(new Crew(row.Name, row.Telephone, row.Email, row.Rate!.Value,
                    Enum.Parse<EmploymentType>(row.Employment!), row.Hours!.Value, row.Id));
            else
                people.Add(new Vendor(row.Name, row.Telephone, row.Email,
                    GetChildren(connection, "vendor_categories", "category", row.Id), row.Id));
        }
        return people;
    }

    // Save the person and its list fields together so a partial record is not left behind.
    public void Add(Person person)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(
            "INSERT INTO people (name, telephone, email, role, fee, hourly_rate, employment_type, weekly_hours) " +
            "OUTPUT INSERTED.person_id VALUES (@name,@telephone,@email,@role,@fee,@rate,@employment,@hours)",
            connection, transaction);
        AddSharedParameters(command, person);
        var id = Convert.ToInt32(command.ExecuteScalar());
        person.SetId(id);
        SaveChildren(connection, transaction, person, id);
        transaction.Commit();
    }

    // Update common fields and replace genres/categories within one transaction.
    public void Update(Person person)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(
            "UPDATE people SET name=@name,telephone=@telephone,email=@email,role=@role,fee=@fee," +
            "hourly_rate=@rate,employment_type=@employment,weekly_hours=@hours WHERE person_id=@id",
            connection, transaction);
        AddSharedParameters(command, person);
        command.Parameters.AddWithValue("@id", person.PersonId);
        if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException("That PersonID was not found.");
        DeleteChildren(connection, transaction, person.PersonId);
        SaveChildren(connection, transaction, person, person.PersonId);
        transaction.Commit();
    }

    // Foreign keys cascade removal to the person's genre or category rows.
    public bool Delete(int personId)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand("DELETE FROM people WHERE person_id=@id", connection);
        command.Parameters.AddWithValue("@id", personId);
        return command.ExecuteNonQuery() > 0;
    }

    // Skip the current row during edit so a person can keep their own email address.
    public bool EmailExists(string email, int exceptPersonId = 0)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand(
            "SELECT COUNT(*) FROM people WHERE LOWER(email)=LOWER(@email) AND person_id<>@id", connection);
        command.Parameters.AddWithValue("@email", email);
        command.Parameters.AddWithValue("@id", exceptPersonId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    // Keep parameters for role-specific columns null when they do not apply.
    private static void AddSharedParameters(SqlCommand command, Person person)
    {
        command.Parameters.AddWithValue("@name", person.Name);
        command.Parameters.AddWithValue("@telephone", person.Telephone);
        command.Parameters.AddWithValue("@email", person.Email);
        command.Parameters.AddWithValue("@role", person.Role.ToString());
        command.Parameters.AddWithValue("@fee", person is Performer performer ? performer.Fee : DBNull.Value);
        command.Parameters.AddWithValue("@rate", person is Crew crew ? crew.HourlyRate : DBNull.Value);
        command.Parameters.AddWithValue("@employment", person is Crew employee ? employee.EmploymentType.ToString() : DBNull.Value);
        command.Parameters.AddWithValue("@hours", person is Crew worker ? worker.WeeklyHours : DBNull.Value);
    }

    private static List<string> GetChildren(SqlConnection connection, string table, string column, int id)
    {
        // These identifiers come only from the fixed role branches above.
        using var command = new SqlCommand($"SELECT {column} FROM {table} WHERE person_id=@id ORDER BY {column}", connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();
        var values = new List<string>();
        while (reader.Read()) values.Add(reader.GetString(0));
        return values;
    }

    // Remove old link rows before saving an edited list of values.
    private static void DeleteChildren(SqlConnection connection, SqlTransaction transaction, int id)
    {
        using var command = new SqlCommand(
            "DELETE FROM performer_genres WHERE person_id=@id; DELETE FROM vendor_categories WHERE person_id=@id",
            connection, transaction);
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    // The fixed table names come from the person type, while values remain parameters.
    private static void SaveChildren(SqlConnection connection, SqlTransaction transaction, Person person, int id)
    {
        var table = person switch { Performer => "performer_genres", Vendor => "vendor_categories", _ => string.Empty };
        var column = person is Performer ? "genre" : "category";
        IEnumerable<string> values = person switch
        {
            Performer performer => performer.Genres,
            Vendor vendor => vendor.Categories,
            _ => []
        };
        if (table.Length == 0) return;
        foreach (var value in values)
        {
            using var command = new SqlCommand($"INSERT INTO {table} (person_id,{column}) VALUES (@id,@value)", connection, transaction);
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@value", value);
            command.ExecuteNonQuery();
        }
    }
}
