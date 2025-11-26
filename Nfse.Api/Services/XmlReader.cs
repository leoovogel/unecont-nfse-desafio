using System.Xml.Linq;
using FluentValidation;
using Nfse.Api.Services.DTO;

namespace Nfse.Api.Services;

public class XmlReader : IXmlReader
{
    private readonly IValidator<NotaFiscalModel> _validator;

    public XmlReader(IValidator<NotaFiscalModel> validator)
    {
        _validator = validator;
    }

    public NotaFiscalModel ReadXml()
    {
        string fileName = "nota_fiscal_01.xml";
        string path = Path.Combine(Environment.CurrentDirectory, @"notas-fiscais/", fileName);
        
        XDocument doc = XDocument.Load(path);

        var notaFiscal = doc.Element("NotaFiscal");

        var numero = notaFiscal.Element("Numero");
        var cnpjPrestador = notaFiscal.Element("Prestador").Element("CNPJ");
        var cnpjTomador = notaFiscal.Element("Tomador").Element("CNPJ");
        var dataEmissao = notaFiscal.Element("DataEmissao");
        var descricaoServico = notaFiscal.Element("Servico").Element("Descricao");
        var valorServico = notaFiscal.Element("Servico").Element("Valor");

        var notaFiscalModel = new NotaFiscalModel
        {
            Numero = numero.Value,
            CnpjPrestador = cnpjPrestador.Value,
            CnpjTomador = cnpjTomador.Value,
            DataEmissao = dataEmissao.Value,
            DescricaoServico = descricaoServico.Value,
            ValorTotal = valorServico.Value
        };

        Console.WriteLine(notaFiscalModel);
        
        var validationResult = _validator.Validate(notaFiscalModel);

        if (validationResult.IsValid)
            return notaFiscalModel;
        
        // foreach (var error in validationResult.Errors)
        // {
        //     Console.WriteLine($"Validation Error: {error.PropertyName} - {error.ErrorMessage}");
        // }

        throw new ValidationException(validationResult.Errors);
    }
}