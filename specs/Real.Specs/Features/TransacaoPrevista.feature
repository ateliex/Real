#language: pt-br

Funcionalidade: Transação Prevista

É uma transação com data futura, como o aluguel que vence no fim do mês.
Quando o dia chega, ela passa a contar como realizada, sem ninguém precisar confirmar.

Cenário de Fundo:
	Dado que existem as seguintes categorias:
		| Nome    | Tipo    |
		| Salário | Receita |
		| Mercado | Despesa |
		| Moradia | Despesa |
	E que existem as seguintes contas:
		| Nome           | Tipo            |
		| Conta corrente | Débito          |
		| Cartão         | Crédito a pagar |

Regra: Sem previsão na categoria, a transação prevista entra pelo próprio valor

@ignore
Cenário: Salário no fim do mês
	Dado que hoje é 15/02/2025
	E que existem as seguintes transações:
		| Descrição            | Categoria | Competência | Valor    | Conta          | Data       |
		| Salário de fevereiro | Salário   | 02/2025     | 3.000,00 | Conta corrente | 28/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração da categoria 'Salário' deverá ser:
		| Previsto | Realizado | Transações Previstas | Restante | Excedente | Valor    |
		| 0,00     | 0,00      | 3.000,00             | 0,00     | 0,00      | 3.000,00 |

Regra: Com previsão na categoria, ela consome a previsão antes de ser realizada

@ignore
Esquema do Cenário: Aluguel no fim do mês
	Dado que hoje é <hoje>
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor     |
		| Moradia   | 02/2025 | -2.000,00 |
	E que existem as seguintes transações:
		| Descrição | Categoria | Competência | Valor      | Conta          | Data       |
		| Conserto  | Moradia   | 02/2025     | <conserto> | Conta corrente | 05/02/2025 |
		| Aluguel   | Moradia   | 02/2025     | -1.500,00  | Conta corrente | 25/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração da categoria 'Moradia' deverá ser:
		| Previsto  | Realizado   | Transações Previstas | Restante   | Excedente   | Valor   |
		| -2.000,00 | <realizado> | <previstas>          | <restante> | <excedente> | <valor> |

	Exemplos:
		| situação                 | hoje       | conserto | realizado | previstas | restante | excedente | valor     |
		| antes do dia             | 15/02/2025 | -200,00  | -200,00   | -1.500,00 | -300,00  | 0,00      | -2.000,00 |
		| antes do dia, vai passar | 15/02/2025 | -700,00  | -700,00   | -1.500,00 | 0,00     | 200,00    | -2.200,00 |
		| no dia                   | 25/02/2025 | -200,00  | -1.700,00 | 0,00      | -300,00  | 0,00      | -2.000,00 |
		| mês encerrado            | 01/03/2025 | -200,00  | -1.700,00 | 0,00      | 0,00     | -300,00   | -1.700,00 |

Regra: Cada conta mostra o que já se moveu e o que ainda vai se mover

@ignore
Cenário: Conserto pago e aluguel a pagar
	Dado que hoje é 15/02/2025
	E que existem as seguintes transações:
		| Descrição | Categoria | Competência | Valor     | Conta          | Data       |
		| Conserto  | Moradia   | 02/2025     | -200,00   | Conta corrente | 05/02/2025 |
		| Aluguel   | Moradia   | 02/2025     | -1.500,00 | Conta corrente | 25/02/2025 |
	Quando eu apurar fevereiro de 2025 por conta, em regime de caixa
	Então a apuração de cada conta deverá ser:
		| Conta          | Realizado | Transações Previstas | Valor     |
		| Cartão         | 0,00      | 0,00                 | 0,00      |
		| Conta corrente | -200,00   | -1.500,00            | -1.700,00 |

Regra: Em competência vale a data da transação; em caixa, a do lançamento

@ignore
Esquema do Cenário: Compra no cartão que ainda vai vencer
	Dado que hoje é 15/02/2025
	E que existe a transação 'Compra do mês', de 05/02/2025, com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Comida    | Mercado   | 02/2025     | -400,00 |
	E que a transação 'Compra do mês' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -400,00 |
	Quando eu apurar <mês> de 2025 por categoria, em regime de <regime>
	Então a apuração da categoria 'Mercado' deverá ser:
		| Realizado   | Transações Previstas | Valor   |
		| <realizado> | <previstas>          | -400,00 |

	Exemplos:
		| regime      | mês       | realizado | previstas |
		| competência | fevereiro | -400,00   | 0,00      |
		| caixa       | março     | 0,00      | -400,00   |
