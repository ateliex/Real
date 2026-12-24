using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real.Models;

public class Movimento : Lancamento
{
    public Financa? Financa { get; set; }

    public Guid? FinancaId { get; set; }

    public required int Numero { get; set; }

    public Movimento()
    {
        TipoRegistroId = TipoRegistroEnum.DeCaixa;
    }
}
