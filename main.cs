namespace AzureCloudMigration
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Azure Cloud Migration Application
        }
    }

    public class AzureMigrationService
    {
        public void MigrateApplication()
        {
            // Migration logic will go here
        }
    }
}

public class Application
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int DurationWeeks { get; set; }
    public string[] TechStack { get; set; }
}