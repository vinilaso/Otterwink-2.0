using Otterwink.Application;
using Otterwink.Infrastructure;
using Otterwink.WebApp;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("teste");

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddWebServices(builder.Configuration);

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseCors("AllowReactApp");

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();        

        app.Run();
    }
}