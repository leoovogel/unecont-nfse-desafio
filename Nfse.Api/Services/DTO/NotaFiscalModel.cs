namespace Nfse.Api.Services.DTO;

public class NotaFiscalModel
{
    public string Numero { get; set; }
    public string CnpjPrestador { get; set; }
    public string CnpjTomador { get; set; }
    public string DataEmissao { get; set; }
    public string DescricaoServico { get; set; }
    public string ValorTotal { get; set; }
}