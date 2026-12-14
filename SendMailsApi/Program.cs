
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SendMailsApi.Data;
using SendMailsApi.Services;
using SendMailsApi.Services.Interfaces;

namespace SendMailsApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddScoped<ISend, Send>();
            // Add services to the container.

            builder.Services.AddScoped<ISaveMail, SaveMail>();

            builder.Services.AddDbContext<SendmailContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("DefaultConnection")!
    )
);
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
