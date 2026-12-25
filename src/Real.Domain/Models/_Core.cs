using Real.Repositories;
using System.DomainModel;
using System.Text.Json.Serialization;

namespace Real.Models;

public enum TipoContaEnum
{
    ContaDebito,
    ContaCreditoAPagar,
    ContaCreditoAReceber
}

public enum TipoLancamentoEnum
{
    Financa,
    Boleto,
    FinancaComum,
    PrevisaoIndeterminada,
    PrevisaoInteligente,
    PagamentoFatura
}

[Flags]
public enum TipoRegistroEnum
{
    DeCompetencia = 1,
    DeCaixa = 2,
    Misto = 3
}

public class Conta : Entity
{
    public Guid Id { get; set; }

    public required string Nome { get; set; }

    public TipoContaEnum TipoContaId { get; set; }

    public int? Ordem { get; set; }

    public bool Ativa { get; set; }

    public virtual ICollection<Lancamento> Lancamentos { get; set; } = new HashSet<Lancamento>();

    public string? Pessoa { get; set; }
}

public abstract class Lancamento : Entity
{
    public Guid Id { get; set; }

    public TipoLancamentoEnum TipoLancamentoId { get; set; }

    public TipoRegistroEnum TipoRegistroId { get; set; }

    public virtual Conta Conta { get; set; }

    public Guid? ContaId { get; set; }

    /// <summary>
    /// Data que vai ocorrer ou ocorreu o lançamento.
    /// </summary>
    public virtual DateTime Data { get; set; }

    public required string Descricao { get; set; }

    public string? TransacaoId { get; set; }

    public string? Transacao { get; set; }

    /// <summary>
    /// Valor previsto ou realizado do lançamento.
    /// </summary>
    public virtual decimal Valor { get; set; }

    public int Nivel { get; set; }

    public int? Ordem { get; set; }

    #region Grupamento

    public bool EhGrupo { get; set; }

    public Grupo? Grupo { get; set; }

    public Guid? GrupoId { get; set; }

    #endregion

    #region Recorrência

    public bool EhRecorrente { get; set; }

    public Recorrencia? Recorrencia { get; set; }

    public Guid? RecorrenciaId { get; set; }

    #endregion
}

public class Grupo : Lancamento
{
    public virtual ICollection<Lancamento> Lancamentos { get; set; } = new HashSet<Lancamento>();

    public Grupo()
    {
        TipoRegistroId = TipoRegistroEnum.Misto;
        EhGrupo = true;
    }
}
