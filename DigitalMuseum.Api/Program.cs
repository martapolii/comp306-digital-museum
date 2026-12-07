using Amazon;
using Amazon.S3;
using DigitalMuseum.Data.DynamoDb;
using DigitalMuseum.Data.Repositories;
using DigitalMuseum.Api.Profiles;

namespace DigitalMuseum.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        // AWS S3 client for storing and retrieving images
        builder.Services.AddSingleton<IAmazonS3>(_ =>
        {
            var region = builder.Configuration["MuseumImages:Region"];
            if (string.IsNullOrWhiteSpace(region))
            {
                return new AmazonS3Client();
            }

            return new AmazonS3Client(RegionEndpoint.GetBySystemName(region));
        });
        builder.Services.AddSingleton<SubmissionRepository>();

        // Storage:Provider chooses where the data is kept: "InMemory" (default) or "DynamoDb"
        var useDynamoDb = string.Equals(builder.Configuration["Storage:Provider"], "DynamoDb", StringComparison.OrdinalIgnoreCase);

        if (useDynamoDb)
        {
            var dynamoDbSettings = builder.Configuration.GetSection(DynamoDbSettings.SectionName).Get<DynamoDbSettings>() ?? new DynamoDbSettings();
            builder.Services.AddSingleton(dynamoDbSettings);
            builder.Services.AddSingleton(DynamoDbClientFactory.Create(dynamoDbSettings));
            builder.Services.AddSingleton<IExhibitRepository, DynamoDbExhibitRepository>();
            builder.Services.AddSingleton<IExhibitItemRepository, DynamoDbExhibitItemRepository>();
            builder.Services.AddSingleton<ISubmissionStore, DynamoDbSubmissionStore>();
        }
        else
        {
            builder.Services.AddSingleton<IExhibitRepository, ExhibitRepository>(); // when controller asks for IExhibitRepository, ASP.NET Core will supply a ExhibitRepository
            builder.Services.AddSingleton<IExhibitItemRepository, ExhibitItemRepository>(); // same for exhibit items
            builder.Services.AddSingleton<ISubmissionStore, InMemorySubmissionStore>(); // where SubmissionRepository saves submissions
        }

        builder.Services.AddAutoMapper(_ => { }, typeof(ExhibitProfile)); // registers automapper + associated profile
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        if (useDynamoDb)
        {
            // creates any missing DynamoDB tables before the API starts taking requests
            DynamoDbTableSetup.CreateMissingTablesAsync(
                app.Services.GetRequiredService<Amazon.DynamoDBv2.IAmazonDynamoDB>(),
                app.Services.GetRequiredService<DynamoDbSettings>()).GetAwaiter().GetResult();

            // adds the sample exhibits and items that are not in the tables yet
            SampleData.AddMissingAsync(
                app.Services.GetRequiredService<IExhibitRepository>(),
                app.Services.GetRequiredService<IExhibitItemRepository>()).GetAwaiter().GetResult();
        }

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}