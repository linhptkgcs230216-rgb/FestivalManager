using FestivalManager.BusinessLogic.Controllers;
using FestivalManager.Model.Entities;
using FestivalManager.Model.Enums;

namespace FestivalManager.Presentation.Forms;

public sealed partial class MainForm : Form
{
    private readonly PersonController _controller = null!;
    private readonly BindingSource _binding = new();

    // The Designer uses this constructor to display the form.
    public MainForm()
    {
        InitializeComponent();
    }

    public MainForm(PersonController controller)
    {
        _controller = controller ?? throw new ArgumentNullException(nameof(controller));
        InitializeComponent();
        WireEvents();
        LoadPeople();
    }

    private void WireEvents()
    {
        cboRole.SelectedIndexChanged += (_, _) => ShowRoleFields();
        txtTelephone.TextChanged += (_, _) => LimitTelephoneLength();
        cboFilter.SelectedIndexChanged += (_, _) => LoadPeople();
        btnSearch.Click += (_, _) => LoadPeople();
        txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadPeople();
                e.SuppressKeyPress = true;
            }
        };
        btnLoad.Click += (_, _) => OnLoadById();
        btnAdd.Click += (_, _) => OnAdd();
        btnEdit.Click += (_, _) => OnUpdate();
        btnClear.Click += (_, _) => ClearInputs();
        btnDelete.Click += (_, _) => OnDelete();
        btnRefresh.Click += (_, _) => LoadPeople();
        btnExit.Click += (_, _) => Close();
        grdPeople.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
                LoadSelectedPerson();
        };
    }

    private void ShowRoleFields()
    {
        grpPerformer.Visible = cboRole.SelectedIndex == 0;
        grpCrew.Visible = cboRole.SelectedIndex == 1;
        grpVendor.Visible = cboRole.SelectedIndex == 2;
    }

    private void LimitTelephoneLength()
    {
        string text = txtTelephone.Text;
        int maxDigits = text.TrimStart().StartsWith("+84", StringComparison.Ordinal) ? 11 : 10;
        if (text.Count(char.IsDigit) <= maxDigits)
            return;

        int cursor = txtTelephone.SelectionStart;
        int remainingDigits = maxDigits;
        string limited = string.Empty;
        foreach (char character in text)
        {
            if (char.IsDigit(character))
            {
                if (remainingDigits-- <= 0)
                    continue;
            }
            limited += character;
        }

        txtTelephone.Text = limited;
        txtTelephone.SelectionStart = Math.Min(cursor, limited.Length);
    }

    private void LoadPeople()
    {
        try
        {
            List<Person> people = cboFilter.SelectedIndex switch
            {
                1 => _controller.GetByRole(PersonRole.Performer),
                2 => _controller.GetByRole(PersonRole.Crew),
                3 => _controller.GetByRole(PersonRole.Vendor),
                _ => _controller.GetAll(),
            };

            string search = txtSearch.Text.Trim();
            string searchDigits = new(search.Where(char.IsDigit).ToArray());
            string normalizedPhoneSearch = NormalizePhoneForSearch(searchDigits);
            var rows = people
                .Where(person => string.IsNullOrEmpty(search)
                    || person.PersonId.ToString().Contains(search, StringComparison.OrdinalIgnoreCase)
                    || person.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || person.Email.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || (normalizedPhoneSearch.Length > 0
                        && NormalizePhoneForSearch(person.Telephone).Contains(normalizedPhoneSearch,
                            StringComparison.Ordinal)))
                .Select(person => new PersonRow(person))
                .ToList();

            _binding.DataSource = rows;
            grdPeople.DataSource = _binding;
            grdPeople.ClearSelection();
            lblStatus.Text = $"{rows.Count} record(s)";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Festival Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblStatus.Text = "Could not load records.";
        }
    }

    private Person BuildPerson(int id)
    {
        string name = txtName.Text.Trim();
        string telephone = txtTelephone.Text.Trim();
        string email = txtEmail.Text.Trim();

        if (cboRole.SelectedIndex == 0)
        {
            if (!decimal.TryParse(txtFee.Text, out decimal fee) || fee < 0)
                throw new ArgumentException("Enter a valid non-negative fee.");
            return new Performer(name, telephone, email, fee, SplitValues(txtGenres.Text), id);
        }

        if (cboRole.SelectedIndex == 1)
        {
            if (!decimal.TryParse(txtRate.Text, out decimal rate) || rate < 0)
                throw new ArgumentException("Enter a valid non-negative hourly rate.");
            if (!int.TryParse(txtHours.Text, out int hours))
                throw new ArgumentException("Weekly hours must be a whole number.");
            if (cboEmployment.SelectedIndex < 0)
                throw new ArgumentException("Choose an employment type.");

            EmploymentType employment = cboEmployment.SelectedIndex == 0
                ? EmploymentType.FullTime
                : EmploymentType.PartTime;
            return new Crew(name, telephone, email, rate, employment, hours, id);
        }

        if (cboRole.SelectedIndex == 2)
            return new Vendor(name, telephone, email, SplitValues(txtCategories.Text), id);

        throw new ArgumentException("Choose a role.");
    }

    private static string[] SplitValues(string text) => text
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToArray();

    private static string NormalizePhoneForSearch(string value)
    {
        string digits = new(value.Where(char.IsDigit).ToArray());
        if (digits.StartsWith("84", StringComparison.Ordinal))
            return digits[2..];
        if (digits.StartsWith('0'))
            return digits[1..];
        return digits;
    }

    private void OnAdd()
    {
        try
        {
            _controller.Add(BuildPerson(0));
            ClearInputs();
            LoadPeople();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not add person", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void OnUpdate()
    {
        if (!int.TryParse(txtPersonId.Text, out int id) || id <= 0)
        {
            MessageBox.Show("Select a record from the results first.", "Update person",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _controller.Update(BuildPerson(id));
            ClearInputs();
            LoadPeople();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not update person", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void LoadSelectedPerson()
    {
        if (grdPeople.CurrentRow?.DataBoundItem is PersonRow row)
            ShowPersonInForm(row);
    }

    private void OnLoadById()
    {
        if (!int.TryParse(txtPersonId.Text, out int id) || id <= 0)
        {
            MessageBox.Show("Enter a valid Person ID first.", "Load person",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Person? person = _controller.GetAll().FirstOrDefault(item => item.PersonId == id);
            if (person is null)
            {
                MessageBox.Show("No person was found with that ID.", "Load person",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowPersonInForm(new PersonRow(person));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not load person", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowPersonInForm(PersonRow row)
    {
        txtPersonId.Text = row.PersonId.ToString();
        txtName.Text = row.Person.Name;
        txtTelephone.Text = row.Person.Telephone;
        txtEmail.Text = row.Person.Email;
        cboRole.SelectedIndex = row.Person.Role switch
        {
            PersonRole.Performer => 0,
            PersonRole.Crew => 1,
            PersonRole.Vendor => 2,
            _ => 0,
        };
        cboRole.Enabled = false;

        if (row.Person is Performer performer)
        {
            txtFee.Text = performer.Fee.ToString("0.00");
            txtGenres.Text = string.Join(", ", performer.Genres);
        }
        else if (row.Person is Crew crew)
        {
            txtRate.Text = crew.HourlyRate.ToString("0.00");
            cboEmployment.SelectedIndex = crew.EmploymentType == EmploymentType.FullTime ? 0 : 1;
            txtHours.Text = crew.WeeklyHours.ToString();
        }
        else if (row.Person is Vendor vendor)
        {
            txtCategories.Text = string.Join(", ", vendor.Categories);
        }
    }

    private void ClearInputs()
    {
        txtPersonId.Clear();
        txtName.Clear();
        txtTelephone.Clear();
        txtEmail.Clear();
        txtFee.Clear();
        txtGenres.Clear();
        txtRate.Clear();
        txtHours.Clear();
        txtCategories.Clear();
        cboRole.Enabled = true;
        cboRole.SelectedIndex = 0;
        cboEmployment.SelectedIndex = 0;
        ShowRoleFields();
    }

    private void OnDelete()
    {
        if (grdPeople.CurrentRow?.DataBoundItem is not PersonRow row)
        {
            MessageBox.Show("Select a record in the results first.", "Delete person",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show(
            $"Delete Person ID {row.PersonId} ({row.Name})?",
            "Confirm delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes)
            return;

        try
        {
            if (_controller.Delete(row.PersonId))
            {
                ClearInputs();
                LoadPeople();
            }
            else
            {
                MessageBox.Show("The selected record could not be found.", "Delete person",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not delete person", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed class PersonRow(Person person)
    {
        public int PersonId => person.PersonId;
        public Person Person => person;
        public string Name => person.Name;
        public string Telephone => person.Telephone;
        public string Email => person.Email;
        public string Role => person.Role.ToString();
        public string Details => person.Details;
    }
}
