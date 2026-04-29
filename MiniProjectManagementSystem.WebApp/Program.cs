using Refit;
using MiniProjectManagementSystem.Domain.Features.User;
using MiniProjectManagementSystem.Domain.Features.Project;
using MiniProjectManagementSystem.Domain.Features.Task;
using MiniProjectManagementSystem.Domain.Features.TaskAssignment;
using MiniProjectManagementSystem.Domain.Features.TimeTracking;
using MiniProjectManagementSystem.WebApp.Service.User;
using MiniProjectManagementSystem.WebApp.Service.Project;
using MiniProjectManagementSystem.WebApp.Service.Task;
using MiniProjectManagementSystem.WebApp.Service.TaskAssignment;
using MiniProjectManagementSystem.WebApp.Service.TimeTracking;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7046";

// Register Refit Clients
builder.Services.AddRefitClient<IUserApiClient>().ConfigureHttpClient(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddRefitClient<IProjectApiClient>().ConfigureHttpClient(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddRefitClient<ITaskApiClient>().ConfigureHttpClient(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddRefitClient<ITaskAssignmentApiClient>().ConfigureHttpClient(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddRefitClient<ITimeTrackingApiClient>().ConfigureHttpClient(c => c.BaseAddress = new Uri(apiBaseUrl));

// Feature Services
builder.Services.AddScoped<IUserService, UserApiService>();
builder.Services.AddScoped<IProjectService, ProjectApiService>();
builder.Services.AddScoped<ITaskService, TaskApiService>();
builder.Services.AddScoped<ITaskAssignmentService, TaskAssignmentApiService>();
builder.Services.AddScoped<ITimeTrackingService, TimeTrackingApiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
