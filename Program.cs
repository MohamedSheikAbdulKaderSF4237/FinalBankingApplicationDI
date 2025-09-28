using BankingApplicationDI.Data;
using BankingApplicationDI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using System.Collections.ObjectModel;
using System.Data;
using Serilog.Sinks.MSSqlServer.Output;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
var columnOptions = new ColumnOptions();

// Remove all default columns
columnOptions.Store.Clear();


// Add your custom columns
columnOptions.AdditionalColumns = new Collection<SqlColumn>
{
    new SqlColumn { ColumnName = "Log", DataType = System.Data.SqlDbType.NVarChar, DataLength = -1 },
    new SqlColumn { ColumnName = "CreatedBy", DataType = System.Data.SqlDbType.NVarChar, DataLength = -1 },
    // CreatedAt will default automatically, so no need to provide value unless you want to

};

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning) // ignore info/debug from Microsoft
    .MinimumLevel.Override("System", LogEventLevel.Warning)    // ignore info/debug from System    
    .Enrich.FromLogContext()
    .Enrich.WithProperty("CreatedBy",Environment.MachineName)
    .WriteTo.MSSqlServer(
        connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
          sinkOptions: new MSSqlServerSinkOptions
          {
              TableName = "Logs",
              AutoCreateSqlTable = false
          },
    columnOptions: columnOptions
    )
    .CreateLogger();

builder.Host.UseSerilog();


// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IBankingoperations, BankingOperations>();
try
{
    //injecting DbContext with SQL Server provider
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
}
catch (Exception ex)
{
    throw new Exception("An error occurred while configuring the database context.", ex);
}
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
