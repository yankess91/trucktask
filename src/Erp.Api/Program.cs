using Erp.Api.Middleware;
using Erp.Application.Commands;
using Erp.Application.Queries;
using Erp.Application.Services;
using Erp.Application.Validation;
using Erp.Infrastructure;
using Erp.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=erp.db");
builder.Services.AddScoped<TruckCommandService>();
builder.Services.AddScoped<TruckQueryService>();
builder.Services.AddScoped<IValidator<CreateTruckCommand>, CreateTruckCommandValidator>();
builder.Services.AddScoped<IValidator<UpdateTruckCommand>, UpdateTruckCommandValidator>();
builder.Services.AddScoped<IValidator<GetTrucksQuery>, GetTrucksQueryValidator>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseGlobalExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();