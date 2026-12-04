using FestivalManager.BusinessLogic.Controllers;
using FestivalManager.BusinessLogic.Services;
using FestivalManager.DataAccess.Repositories;
using FestivalManager.Presentation.Forms;
using Microsoft.Data.SqlClient;

namespace FestivalManager.Presentation;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // Load WinForms/High-DPI defaults before any form is created.
        ApplicationConfiguration.Initialize();

        // Allow a complete connection string, or build one from the SQL Server password.
        var connectionString = Environment.GetEnvironmentVariable("FESTIVAL_DB");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            var password = Environment.GetEnvironmentVariable("MSSQL_SA_PASSWORD");
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException(
                    "Set FESTIVAL_DB or MSSQL_SA_PASSWORD to connect to SQL Server at localhost,1433.");

            connectionString = new SqlConnectionStringBuilder
            {
                DataSource = "127.0.0.1,1433",
                InitialCatalog = "festival_ops",
                UserID = "sa",
                Password = password,
                Encrypt = true,
                TrustServerCertificate = true
            }.ConnectionString;
        }

        // Compose the layers: Repository (data access) -> Manager (business rules)
        // -> Controller -> MainForm (presentation). The form only sees the controller.
        var repository = new PersonRepository(connectionString);
        var controller = new PersonController(new PersonManager(repository));
        Application.Run(new MainForm(controller));
    }
}
