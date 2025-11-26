namespace Nfse.Api.Domain.Entity;

public class NotaFiscal
{
    public Guid Id { get; set; }
    public string Numero { get; set; }
    public string CnpjPrestador { get; set; }
    public string CnpjTomador { get; set; }
    public DateTime DataEmissao { get; set; }
    public string DescricaoServico { get; set; }
    public decimal ValorTotal { get; set; }
}