using Real.Data;
using Real.Models;

namespace Real.Support;

public static class TestData
{
    public const string Ano = "2030";

    public const string Mes = Ano + "-01";

    public const string MesRateado = Ano + "-08";

    public const string MesPago = "2020-03";

    public const string MesAPagar = Ano + "-10";

    public const string MesAntigo = "2019-05";

    public const string MesRegistrado = Ano + "-11";

    public const string DiaRegistrado = MesRegistrado + "-10";

    public const string Categoria = "Categoria fictícia";

    public const string OutraCategoria = "Outra categoria fictícia";

    public const string CategoriaEstourada = "Categoria estourada fictícia";

    public const string CategoriaEstornada = "Categoria estornada fictícia";

    public const string Conta = "Conta fictícia";

    public const string OutraConta = "Outra conta fictícia";

    public const string Cartao = "Cartão fictício";

    public const string OutroCartao = "Outro cartão fictício";

    public const string Cliente = "Cliente fictício";

    public const string CategoriaInativa = "Categoria inativa fictícia";

    public const string ContaInativa = "Conta inativa fictícia";

    public static void Adiciona(RealDbContext db)
    {
        var categoria = CriaCategoria("ficticia", Categoria);

        var outraCategoria = CriaCategoria("outra-ficticia", OutraCategoria);

        var categoriaEstourada = CriaCategoria("estourada-ficticia", CategoriaEstourada);

        var categoriaEstornada = CriaCategoria("estornada-ficticia", CategoriaEstornada);

        var conta = CriaConta(Conta);

        var outraConta = CriaConta(OutraConta);

        var cartao = CriaConta(Cartao, TipoContaEnum.ContaCreditoAPagar);

        var outroCartao = CriaConta(OutroCartao, TipoContaEnum.ContaCreditoAPagar);

        var cliente = CriaConta(Cliente, TipoContaEnum.ContaCreditoAReceber);

        db.Add(new Transacao
        {
            Id = Guid.NewGuid(),
            Descricao = "Transação fictícia",
            Data = DateOnly.Parse(Mes + "-10"),
            Financas =
            [
                CriaFinanca(1, "Finança fictícia", categoria, -100),
                CriaFinanca(2, "Outra finança fictícia", outraCategoria, -23.45m)
            ],
            Lancamentos =
            [
                CriaLancamento(Mes + "-10", conta, -61.73m),
                CriaLancamento(Ano + "-02-10", outraConta, -61.72m)
            ]
        });

        // Feita depois da primeira e paga antes dela.
        db.Add(new Transacao
        {
            Id = Guid.NewGuid(),
            Descricao = "Outra transação fictícia",
            Data = DateOnly.Parse(Mes + "-15"),
            Financas = [CriaFinanca(3, "Mais uma finança fictícia", categoria, -20)],
            Lancamentos = [CriaLancamento(Ano + "-02-05", outraConta, -20)]
        });

        // Passa da previsão do mês, mas só é paga dois meses depois.
        db.Add(new Transacao
        {
            Id = Guid.NewGuid(),
            Descricao = "Transação estourada fictícia",
            Data = DateOnly.Parse(Mes + "-20"),
            Financas = [CriaFinanca(4, "Finança estourada fictícia", categoriaEstourada, -150)],
            Lancamentos = [CriaLancamento(Ano + "-03-10", conta, -150)]
        });

        // O estorno sai no mês seguinte ao da compra, e a categoria soma zero no ano.
        db.Add(new Transacao
        {
            Id = Guid.NewGuid(),
            Descricao = "Transação estornada fictícia",
            Data = DateOnly.Parse(Ano + "-05-10"),
            Financas =
            [
                CriaFinanca(5, "Compra fictícia", categoriaEstornada, -80, mes: Ano + "-05"),
                CriaFinanca(6, "Estorno fictício", categoriaEstornada, 80, mes: Ano + "-06")
            ],
            Lancamentos =
            [
                CriaLancamento(Ano + "-05-10", conta, -80),
                CriaLancamento(Ano + "-06-10", conta, 80)
            ]
        });

        // Os itens são de meses diferentes, e as parcelas, iguais: cada mês fica só com uma parte de cada parcela.
        db.Add(new Transacao
        {
            Id = Guid.NewGuid(),
            Descricao = "Transação rateada fictícia",
            Data = DateOnly.Parse(MesRateado + "-10"),
            Financas =
            [
                CriaFinanca(7, "Finança rateada fictícia", categoria, -80, mes: MesRateado),
                CriaFinanca(8, "Outra finança rateada fictícia", outraCategoria, -40, mes: Ano + "-09")
            ],
            Lancamentos =
            [
                CriaLancamento(MesRateado + "-10", conta, -60),
                CriaLancamento(Ano + "-09-10", conta, -60)
            ],
            Recorrencia = new Recorrencia { Id = Guid.NewGuid(), Descricao = "Recorrência fictícia" }
        });

        // O primeiro mês já passou, e o segundo ainda vai chegar.
        db.AddRange(
            CriaTransacaoSimples(9, categoria, cartao, MesPago, -180),
            CriaTransacaoSimples(10, categoria, outroCartao, MesPago, -180),
            CriaTransacaoSimples(11, categoria, cliente, MesPago, 900),
            CriaTransferencia(conta, cartao, MesPago, 180),
            CriaTransferencia(conta, outroCartao, MesPago, 100),
            CriaTransferencia(cliente, conta, MesPago, 900),
            CriaTransacaoSimples(12, categoria, cartao, MesAPagar, -180),
            CriaTransacaoSimples(13, categoria, cliente, MesAPagar, 900),
            CriaTransferencia(conta, cartao, MesAPagar, 180),
            CriaTransferencia(cliente, conta, MesAPagar, 900));

        db.AddRange(
            CriaPrevisao(categoria, -200),
            CriaPrevisao(categoriaEstourada, -120));

        db.SaveChanges();
    }

    /// <summary>
    /// A categoria e a conta saíram de uso, a transação se repete, e o lançamento, que é uma parcela, foi conferido com o
    /// extrato. Não entra com os outros dados porque só interessa à correção.
    /// </summary>
    public static Guid AdicionaTransacaoAntiga(RealDbContext db)
    {
        const int semIdFixo = 0;

        var categoria = CriaCategoria(Guid.NewGuid().ToString(), CategoriaInativa);

        categoria.Ativa = false;

        var conta = CriaConta(ContaInativa);

        conta.Ativa = false;

        var transacao = CriaTransacaoSimples(semIdFixo, categoria, conta, MesAntigo, -300);

        transacao.Recorrencia = new Recorrencia { Id = Guid.NewGuid(), Descricao = "Recorrência fictícia" };

        transacao.Lancamentos.Single().Descricao = "Parcela fictícia";

        transacao.Lancamentos.Single().ExtratoDescricao = "EXTRATO FICTICIO";

        db.Add(transacao);

        db.SaveChanges();

        return transacao.Id;
    }

    private static Categoria CriaCategoria(string id, string nome)
    {
        return new Categoria
        {
            Id = id,
            Nome = nome,
            AplicaDespesa = true,
            Ordem = 1000,
            Ativa = true,
            IconId = "shop"
        };
    }

    private static Conta CriaConta(string nome, TipoContaEnum tipoContaId = TipoContaEnum.ContaDebito)
    {
        return new Conta
        {
            Id = Guid.NewGuid(),
            Nome = nome,
            TipoContaId = tipoContaId,
            Ordem = 1000,
            Ativa = true
        };
    }

    private static Transacao CriaTransacaoSimples(int id, Categoria categoria, Conta conta, string mes, decimal valor)
    {
        return new Transacao
        {
            Id = Guid.NewGuid(),
            Descricao = "Transação simples fictícia",
            Data = DateOnly.Parse(mes + "-10"),
            Financas = [CriaFinanca(id, "Finança simples fictícia", categoria, valor, mes)],
            Lancamentos = [CriaLancamento(mes + "-10", conta, valor)]
        };
    }

    // Só muda o dinheiro de conta, por isso não tem finança.
    private static Transacao CriaTransferencia(Conta origem, Conta destino, string mes, decimal valor)
    {
        return new Transacao
        {
            Id = Guid.NewGuid(),
            Descricao = "Transferência fictícia",
            Data = DateOnly.Parse(mes + "-10"),
            Lancamentos =
            [
                CriaLancamento(mes + "-10", origem, -valor),
                CriaLancamento(mes + "-10", destino, valor)
            ]
        };
    }

    // O Id é fixo porque desempata a ordem das finanças, que decide onde caem os centavos do rateio.
    private static Financa CriaFinanca(int id, string descricao, Categoria categoria, decimal valor, string mes = Mes)
    {
        return new Financa
        {
            Id = new Guid(id, 0, 0, new byte[8]),
            Descricao = descricao,
            Competencia = DateOnly.Parse(mes + "-01"),
            Valor = valor,
            TipoFinancaId = TipoFinancaEnum.Despesa,
            Categoria = categoria,
            CategoriaId = categoria.Id
        };
    }

    private static Previsao CriaPrevisao(Categoria categoria, decimal valor)
    {
        return new Previsao
        {
            Id = Guid.NewGuid(),
            Mes = DateOnly.Parse(Mes + "-01"),
            Categoria = categoria,
            CategoriaId = categoria.Id!,
            TipoFinancaId = TipoFinancaEnum.Despesa,
            Valor = valor
        };
    }

    private static Lancamento CriaLancamento(string data, Conta conta, decimal valor)
    {
        return new Lancamento
        {
            Id = Guid.NewGuid(),
            Data = DateOnly.Parse(data),
            Valor = valor,
            Conta = conta,
            ContaId = conta.Id
        };
    }
}
