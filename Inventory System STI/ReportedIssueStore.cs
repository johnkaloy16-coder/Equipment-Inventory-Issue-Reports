using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace Inventory_System_STI
{
    [BsonIgnoreExtraElements]
    internal sealed class ReportedIssue
    {
        public string EquipmentId { get; set; } = string.Empty;
        public string EquipmentName { get; set; } = string.Empty;
        public DateTime DateReported { get; set; }
        public string ReportedBy { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string IssueType { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
    }

    internal static class ReportedIssueStore
    {
        private static readonly Lazy<IMongoCollection<ReportedIssue>> Reports =
            new(CreateCollection);

        public static void Save(ReportedIssue report)
        {
            Reports.Value.InsertOne(report);
        }

        public static List<ReportedIssue> GetReports()
        {
            return Reports.Value.Find(FilterDefinition<ReportedIssue>.Empty)
                .SortByDescending(report => report.DateReported)
                .ToList();
        }

        private static IMongoCollection<ReportedIssue> CreateCollection()
        {
            string? connectionString = Environment.GetEnvironmentVariable("MONGODB_URI");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "The MONGODB_URI environment variable is not set. Set it in Windows and restart Visual Studio.");
            }

            var client = new MongoClient(connectionString);
            return client.GetDatabase("equipment_inventory")
                .GetCollection<ReportedIssue>("reported_issues");
        }
    }
}
