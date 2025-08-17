using PartnerTransactionAPI.Dtos;
using PartnerTransactionAPI.Middleware;
using PartnerTransactionAPI.Services;
using PartnerTransactionAPI.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddLog4Net("log4net.config");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ISubmitTransactionService, SubmitTransactionService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.UseMiddleware<LoggingMiddleware>();

app.Run();
