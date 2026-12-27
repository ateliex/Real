namespace Real.Models;

[TestClass]
public class ApuracaoContaTests
{
    private static readonly DateOnly Hoje = new(2025, 3, 15);

    [TestMethod]
    [DataRow(180, null, DisplayName = "Pagou tudo")]
    [DataRow(100, -180, DisplayName = "Pagou uma parte")]
    [DataRow(200, -180, DisplayName = "Pagou mais")]
    public void Deve_dizer_quanto_foi_pago_da_fatura(int pago, int? valorAntesDosPagamentos)
    {
        var apuracao = Apura(TipoContaEnum.ContaCreditoAPagar, ApuraCompra(-180), ApuraTransferencia(pago));

        apuracao.ValorPago.Should().Be(pago);
        apuracao.ValorAntesDosPagamentos.Should().Be(valorAntesDosPagamentos);
    }

    [TestMethod]
    public void Deve_dizer_quanto_foi_recebido_quando_a_conta_e_a_receber()
    {
        var apuracao = Apura(TipoContaEnum.ContaCreditoAReceber, ApuraCompra(900), ApuraTransferencia(-600));

        apuracao.ValorPago.Should().Be(-600);
        apuracao.ValorAntesDosPagamentos.Should().Be(900);
    }

    [TestMethod]
    public void Deve_ficar_previsto_o_pagamento_com_data_futura()
    {
        var apuracao = Apura(
            TipoContaEnum.ContaCreditoAPagar,
            ApuraCompra(-180),
            ApuraTransferencia(100, Hoje),
            ApuraTransferencia(80, Hoje.AddDays(1)));

        apuracao.ValorPago.Should().Be(100);
        apuracao.ValorPagamentosPrevistos.Should().Be(80);
        apuracao.ValorAntesDosPagamentos.Should().BeNull();
    }

    [TestMethod]
    public void Deve_descontar_o_estorno_do_valor_da_fatura()
    {
        var apuracao = Apura(TipoContaEnum.ContaCreditoAPagar, ApuraCompra(-180), ApuraCompra(30), ApuraTransferencia(100));

        apuracao.ValorPago.Should().Be(100);
        apuracao.ValorAntesDosPagamentos.Should().Be(-150);
    }

    [TestMethod]
    [DataRow(0, DisplayName = "Fatura de outro mês")]
    [DataRow(30, DisplayName = "Só um estorno no mês")]
    public void Deve_omitir_o_valor_da_fatura_quando_nada_havia_a_pagar(int compras)
    {
        var apuracao = Apura(TipoContaEnum.ContaCreditoAPagar, ApuraCompra(compras), ApuraTransferencia(100));

        apuracao.ValorPago.Should().Be(100);
        apuracao.ValorAntesDosPagamentos.Should().BeNull();
    }

    [TestMethod]
    [DataRow(TipoContaEnum.ContaCreditoAPagar, -50, DisplayName = "Retirada no cartão")]
    [DataRow(TipoContaEnum.ContaCreditoAReceber, 50, DisplayName = "Empréstimo a alguém")]
    [DataRow(TipoContaEnum.ContaDebito, 50, DisplayName = "Entrada na carteira")]
    [DataRow(TipoContaEnum.ContaDebito, -50, DisplayName = "Saída da carteira")]
    public void Deve_ficar_sem_pagamento_quando_a_transferencia_nao_abate_a_divida(TipoContaEnum tipoContaId, int valor)
    {
        var apuracao = Apura(tipoContaId, ApuraTransferencia(valor, Hoje), ApuraTransferencia(valor, Hoje.AddDays(1)));

        apuracao.ValorPago.Should().Be(0);
        apuracao.ValorPagamentosPrevistos.Should().Be(0);
        apuracao.ValorAntesDosPagamentos.Should().BeNull();
    }

    private static ApuracaoConta Apura(TipoContaEnum tipoContaId, params ApuracaoLancamento[] lancamentos)
    {
        var conta = new Conta { Id = Guid.NewGuid(), Nome = "Conta", TipoContaId = tipoContaId };

        return new ApuracaoConta
        {
            Competencia = new DateOnly(Hoje.Year, Hoje.Month, 1),
            Conta = conta,
            ContaId = conta.Id,
            Hoje = Hoje,
            Lancamentos = lancamentos
        };
    }

    private static ApuracaoLancamento ApuraCompra(decimal valor)
    {
        return ApuraUltimoLancamento(TransacaoMother.Cria(financas: [valor], lancamentos: [valor]), Hoje);
    }

    // Só muda o dinheiro de conta, por isso não tem finança.
    private static ApuracaoLancamento ApuraTransferencia(decimal valor, DateOnly? data = null)
    {
        return ApuraUltimoLancamento(TransacaoMother.Cria(financas: [], lancamentos: [-valor, valor]), data ?? Hoje);
    }

    private static ApuracaoLancamento ApuraUltimoLancamento(Transacao transacao, DateOnly data)
    {
        var lancamento = transacao.Lancamentos.Last();

        return new ApuracaoLancamento
        {
            Lancamento = lancamento,
            ValoresPorCategoria = [],
            Mes = data,
            Data = data,
            Valor = lancamento.Valor
        };
    }
}
