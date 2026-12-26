using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.DomainModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Real.Models;

public enum TipoFinancaEnum
{
    Receita,
    Despesa
}

/// <summary>
/// Diz o que foi comprado ou recebido e a que mês pertence. Quando e em qual conta, quem diz é o lançamento.
/// </summary>
[Author("Claude Opus 5.6")]
public class Financa : Entity
{
    public Guid Id { get; set; }

    public required string Descricao { get; set; }

    /// <summary>
    /// Mês a que a finança pertence, sempre no dia 1.
    /// </summary>
    public required DateOnly Competencia
    {
        get;
        set => field = new DateOnly(value.Year, value.Month, 1);
    }

    public required decimal Valor { get; set; }

    public required TipoFinancaEnum TipoFinancaId { get; set; }

    public Categoria Categoria { get; set; } = null!;

    public required string CategoriaId { get; set; }

    public Transacao Transacao { get; set; } = null!;

    public Guid TransacaoId { get; set; }
}

//public class FinancaAvulsa : Financa
//{
//    public FinancaAvulsa()
//        : base(TipoRegistroEnum.Misto)
//    {

//    }
//}

//public class GrupoFinancas : Lancamento
//{
//    public virtual ICollection<FinancaEmGrupo> Financas { get; set; }

//    public GrupoFinancas()
//    {

//    }
//}

//public class FinancaEmGrupo : Financa
//{
//    public virtual GrupoFinancas Grupo { get; set; }

//    public Guid? GrupoId { get; set; }

//    public FinancaEmGrupo()
//        : base(TipoRegistroEnum.Misto)
//    {

//    }
//}

//public class GrupoParcelamento : Lancamento
//{
//    public virtual ICollection<Parcelamento_> Parcelamentos { get; set; }

//    public GrupoParcelamento()
//    {

//    }
//}

//public class GrupoParcela : Lancamento
//{
//    public virtual ICollection<Parcelamento_> Parcelas { get; set; }

//    public GrupoParcela()
//    {

//    }
//}

//public class FinancaAVista : Financa
//{
//    public FinancaAVista()
//        : base(TipoRegistroEnum.Misto)
//    {

//    }
//}

//public class FinancaAPrazo : Financa
//{
//    //public bool EhParcelamento { get; set; }

//    //public virtual Prazo________ Prazo { get; set; }

//    //public virtual ICollection<Prazo________> Prazos { get; set; }

//    public FinancaAPrazo()
//        : base(TipoRegistroEnum.Misto) // : base(TipoRegistroEnum.DeCompetencia)
//    {

//    }
//}

//public class Prazo________ : Financa
//{
//    public bool EhParcela { get; set; }

//    public virtual FinancaAPrazo Referencia { get; set; }

//    public Guid? ReferenciaId { get; set; }

//    public Prazo________()
//        : base(TipoRegistroEnum.DeCaixa)
//    {

//    }
//}

//public class Parcelamento : Financa
//{
//    public int NumeroParcelas { get; set; }

//    public virtual ICollection<Parcela> Parcelas { get; set; }

//    public Parcelamento()
//        : base(TipoRegistroEnum.DeCompetencia)
//    {

//    }
//}

//public class Parcela : Financa
//{
//    public Parcelamento? Parcelamento { get; set; }

//    public Guid? ParcelamentoId { get; set; }

//    public int Numero { get; set; }

//    public Parcela()
//        : base(TipoRegistroEnum.DeCaixa)
//    {

//    }
//}

//public class PrevisaoIndeterminada : Financa
//{
//    public decimal ValorPrevisto { get; set; }

//    public bool EstaDentroPrevisto
//    {
//        get
//        {
//            if (TipoFinancaId == TipoFinancaEnum.Receita)
//            {
//                if (Math.Abs(Valor) > Math.Abs(ValorPrevisto))
//                {
//                    return true;
//                }
//                else
//                {
//                    return false;
//                }
//            }
//            else
//            {
//                if (Math.Abs(Valor) < Math.Abs(ValorPrevisto))
//                {
//                    return true;
//                }
//                else
//                {
//                    return false;
//                }
//            }
//        }
//    }

//    public bool EstaForaPrevisto { get => !EstaDentroPrevisto; }

//    public PrevisaoIndeterminada()
//        : base(TipoRegistroEnum.Misto)
//    {
//        EhPrevisao = true;
//    }
//}

public class FinancaProcessadaEvent
{
    public Financa Financa { get; set; }
}
