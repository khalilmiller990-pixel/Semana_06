namespace Semana_06
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var connectionString = Environment.GetEnvironmentVariable("ADVENTUREWORKS_CONNECTION_STRING")
                ?? "Server=localhost;Database=AdventureWorks2025;Trusted_Connection=True;TrustServerCertificate=True;";
            var contextFactory = new Infraestructura.AdventureWorksContextFactory(connectionString);
            var catalogService = new Aplicacion.CatalogService(contextFactory);
            System.Windows.Forms.Application.Run(new Presentacion.MainForm(catalogService));
        }
    }
}