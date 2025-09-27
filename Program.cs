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

/*columnOptions.Store.Clear();

//columnOptions.Message.ColumnName = "Log";
columnOptions.TimeStamp.ColumnName = "CreatedAt";
columnOptions.AdditionalColumns = new Collection<SqlColumn>
{
   new SqlColumn("Log",SqlDbType.VarChar)
   {
       ColumnWriter=new SinglePropertyColumnWriter("Exception",PropertyWriteMethod.ToString,"1")
   },
    new SqlColumn("CreatedBy", System.Data.SqlDbType.VarChar, dataLength: 50)
};*/

columnOptions.Store.Clear();
columnOptions.Store.Add(StandardColumn.Message);
columnOptions.Store.Add(StandardColumn.TimeStamp);

columnOptions.Message.ColumnName = "Log";
columnOptions.TimeStamp.ColumnName = "CreatedAt";

columnOptions.AdditionalColumns = new Collection<SqlColumn>
    {
      //  new SqlColumn("Log", System.Data.SqlDbType.VarChar, dataLength: -1),
        //new SqlColumn("CreatedAt",System.Data.SqlDbType.DateTime),
        new SqlColumn("CreatedBy",System.Data.SqlDbType.VarChar,dataLength:50)
    };


// Add services to the container.
//builder.Host.UseSerilog((context, configuration) =>
//{
//        configuration.ReadFrom.Configuration(context.Configuration);

//});

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Error()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("CreatedBy", "API")
    .WriteTo.Console(outputTemplate: "{Timestamp:HH:mm:ss} [{Level}] {Message:lj} {NewLine}{Exception}")
    .WriteTo.MSSqlServer(
        connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
        sinkOptions: new MSSqlServerSinkOptions
        {
            TableName = "Logs",
            AutoCreateSqlTable = false
        },
    columnOptions: columnOptions,
    //formatProvider: null,
    restrictedToMinimumLevel:Serilog.Events.LogEventLevel.Error)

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
