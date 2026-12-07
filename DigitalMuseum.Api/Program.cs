using Amazon;
using Amazon.S3;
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
        builder.Services.AddSingleton<IExhibitRepository, ExhibitRepository>(); // when controller asks for IExhibitRepository, ASP.NET Core will supply a ExhibitRepository
        builder.Services.AddSingleton<IExhibitItemRepository, ExhibitItemRepository>(); // same for exhibit items
        builder.Services.AddAutoMapper(_ => { }, typeof(ExhibitProfile)); // registers automapper + associated profile
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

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