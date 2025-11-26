using FluentValidation;

namespace Nfse.Api.Services.DTO;

public class NotaFiscalModelValitator : AbstractValidator<NotaFiscalModel>
{
    public NotaFiscalModelValitator()
    {
        RuleFor(x => x.Numero)
            .NotNull()
            .WithMessage("Teste");
        
        RuleFor(x => x.CnpjPrestador)
            .NotNull()
            // TODO:
            .Must(c => c.Length == 14)
            .WithMessage("Teste");
        
        RuleFor(x => x.CnpjTomador)
            .NotNull()
            .Must(c => c.Length == 14)
            .WithMessage("Teste");
        
        RuleFor(x => x.DataEmissao)
            .NotNull()
            .Must(d => DateTime.TryParse(d, out _))
            .WithMessage("Teste");
        
        RuleFor(x => x.DescricaoServico)
            .NotNull()
            .WithMessage("Teste");
        
        RuleFor(x => x.ValorTotal)
            .NotNull()
            .Must(v => decimal.TryParse(v, out var result) && result > 0)
            .WithMessage("Teste");
    }
}