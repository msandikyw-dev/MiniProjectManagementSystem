using Microsoft.EntityFrameworkCore;
using MiniProjectManagementSystem.Database.Entities;
using MiniProjectManagementSystem.Domain.Features.Project;
using MiniProjectManagementSystem.Domain.Features.Task;
using MiniProjectManagementSystem.Domain.Features.TaskAssignment;
using MiniProjectManagementSystem.Domain.Features.TimeTracking;
using MiniProjectManagementSystem.Domain.Features.User;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<MiniProjectManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection")));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ITaskAssignmentService, TaskAssignmentService>();
builder.Services.AddScoped<ITimeTrackingService, TimeTrackingService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
