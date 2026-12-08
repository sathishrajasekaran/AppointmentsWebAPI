using AppointmentBooking.Application.Services;
using AppointmentBooking.Application.Interfaces;
using AppointmentBooking.Infrastructure.Repositories;
using AppointmentBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Register repository
builder.Services.AddScoped<
    IAppointmentRepository,
    InMemoryAppointmentRepository>();

// Register application service
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "AppointmentBooking API v1"));
}

//app.UseHttpsRedirection();
app.MapControllers();
app.Run();

