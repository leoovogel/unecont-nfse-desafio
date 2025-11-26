using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Nfse.Api.Domain.Entity;
using Nfse.Api.Infrastructure.Context;
using Nfse.Api.Services;
using Nfse.Api.Services.DTO;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<NfseDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddValidatorsFromAssemblyContaining<NotaFiscalModelValitator>();
builder.Services.AddScoped<IXmlReader, XmlReader>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok("OK"));

app.MapGet("/run", async (
    IXmlReader reader,
    NfseDbContext context
) =>
{
    // ler o xml
    var xmlDto = reader.ReadXml();
    
    // parse para banco
    var notaFiscal = new NotaFiscal
    {
        Id = Guid.NewGuid(),
        Numero = xmlDto.Numero,
        CnpjPrestador = xmlDto.CnpjPrestador,
        CnpjTomador = xmlDto.CnpjTomador,
        DataEmissao = DateTime.Parse(xmlDto.DataEmissao),
        DescricaoServico = xmlDto.DescricaoServico,
        ValorTotal = decimal.TryParse(xmlDto.ValorTotal, out var valorTotal) ? valorTotal : 0,
    };
    
    // salvar no banco
    await context.AddAsync(notaFiscal);
    await context.SaveChangesAsync();

    // return created
    return Results.Created();
});


app.MapGet("/list", async (
    NfseDbContext context
) =>
{
    var notasFiscais = await context.FindAsync<List<NotaFiscal>>();
    return Results.Ok(notasFiscais);
});

app.Run();