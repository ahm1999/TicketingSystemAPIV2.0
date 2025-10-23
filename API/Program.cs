

using APPLICATION.Abstractions;
using APPLICATION.UseCases.Organizations.Commands;
using FluentValidation;
using INFRASTRUCTURE;
using INFRASTRUCTURE.Common;
using INFRASTRUCTURE.validators;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.RegisterDB(builder.Configuration);





builder.Services.AddIdentityApiEndpoints<AuthUser>()
                .AddEntityFrameworkStores<ApplicationDBcontext>();

builder.Services.AddAuthorization();



var applicationAssembly = typeof(AddOrganizationCommand).Assembly;
builder.Services.Scan(scan =>
{
    scan.FromAssembliesOf(typeof(ICommandHandler<,>))
        .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<,>)))
        .AsImplementedInterfaces()
        .WithScopedLifetime();


    scan.FromAssembliesOf(typeof(CreateOrganizationValidator))
        .AddClasses(classes => classes.AssignableTo(typeof(IValidator<>))
            .Where(type => !type.Namespace!.StartsWith("FluentValidation")))
        .AsImplementedInterfaces()
        .WithScopedLifetime();

});
builder.Services.AddScoped<IDispatcher, Dispatcher>();
builder.Services.EntitiesServices();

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

app.MapIdentityApi<AuthUser>();

app.Run();
