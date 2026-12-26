using System;
using System.Collections.Generic;
using System.DomainModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real.Models;

public class Categoria : Entity
{
    public string? Id { get; set; }

    public string? Nome { get; set; }

    public bool AplicaReceita { get; set; }

    public bool AplicaDespesa { get; set; }

    public int? Ordem { get; set; }

    public bool? Ativa { get; set; }

    public Icon? Icon { get; set; }

    public string? IconId { get; set; }

    public Categoria? CategoriaPai { get; set; }

    public string? CategoriaPaiId { get; set; }

    public Categoria(string id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public Categoria()
    {

    }

    /// <summary>
    /// Quem diz o tipo é a categoria, e não o sinal: o estorno de uma compra é uma despesa positiva, e por isso devolve
    /// saldo à previsão. O sinal só decide quando a categoria aceita os dois tipos.
    /// </summary>
    [Author("Claude Opus 5.6")]
    public TipoFinancaEnum ObtemTipoFinanca(decimal valor)
    {
        if (AplicaReceita == AplicaDespesa)
        {
            return valor > 0 ? TipoFinancaEnum.Receita : TipoFinancaEnum.Despesa;
        }

        return AplicaReceita ? TipoFinancaEnum.Receita : TipoFinancaEnum.Despesa;
    }
}
