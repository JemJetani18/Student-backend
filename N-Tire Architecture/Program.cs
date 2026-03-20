using Microsoft.EntityFrameworkCore;
using N_Tire_Architecture.Data;
using N_Tire_Architecture.Repository.Implementation;
using N_Tire_Architecture.Repository.Interface;
using N_Tire_Architecture.Services.Implementation;
using N_Tire_Architecture.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<StudentDBContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("constr")));

builder.Services.AddScoped<IStudentRepo,StudentRepo>();
builder.Services.AddScoped<IStudentservices,StudentServices>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
