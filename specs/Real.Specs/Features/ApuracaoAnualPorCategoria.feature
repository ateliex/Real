#language: pt-br

Funcionalidade: Apuração Anual por Categoria

Mostra quanto entrou, quanto saiu e quanto sobrou no ano, categoria por categoria e mês a mês.

Cenário de Fundo:
	Dado que existem as seguintes categorias:
		| Nome    | Tipo    |
		| Salário | Receita |
		| Mercado | Despesa |
		| Roupa   | Despesa |
	E que existem as seguintes contas:
		| Nome     | Tipo            |
		| Carteira | Débito          |
		| Cartão   | Crédito a pagar |

Regra: Cada categoria soma as suas finanças mês a mês, e o saldo soma todas

Cada linha da tabela é uma transação com uma finança e um lançamento.

Cenário: Um ano com receita e despesas
	Dado que existem as seguintes transações:
		| Descrição          | Categoria | Competência | Valor    | Conta    | Data       |
		| Salário de janeiro | Salário   | 01/2025     | 3.000,00 | Carteira | 05/01/2025 |
		| Compra do mês      | Mercado   | 01/2025     | -400,00  | Cartão   | 10/01/2025 |
		| Compra da semana   | Mercado   | 01/2025     | -90,00   | Carteira | 17/01/2025 |
		| Compra do mês      | Mercado   | 03/2025     | -350,00  | Cartão   | 08/03/2025 |
		| Camisa             | Roupa     | 03/2025     | -80,00   | Carteira | 20/03/2025 |
	Quando eu apurar o ano de 2025 por categoria, em regime de competência
	Então a apuração por categoria deverá ser:
		| Receitas | Despesas | Saldo    | Acumulado | Total    |
		| 3.000,00 | -920,00  | 2.080,00 | 0,00      | 2.080,00 |
	E a apuração de cada categoria deverá ser:
		| Categoria | Mês     | Valor    |
		| Salário   | janeiro | 3.000,00 |
		| Mercado   | janeiro | -490,00  |
		| Mercado   | março   | -350,00  |
		| Roupa     | março   | -80,00   |

Regra: Em competência vale o ano a que a finança pertence; em caixa, o ano do lançamento

Esquema do Cenário: Receber e pagar no ano seguinte
	Dado que existem as seguintes transações:
		| Descrição           | Categoria | Competência | Valor    | Conta    | Data       |
		| Salário de dezembro | Salário   | 12/2024     | 3.000,00 | Carteira | 05/01/2025 |
		| Compra de Natal     | Mercado   | 12/2024     | -400,00  | Cartão   | 10/01/2025 |
		| Compra do mês       | Mercado   | 03/2025     | -350,00  | Carteira | 08/03/2025 |
	Quando eu apurar o ano de <ano> por categoria, em regime de <regime>
	Então a apuração por categoria deverá ser:
		| Receitas   | Despesas   | Saldo   | Acumulado   | Total   |
		| <receitas> | <despesas> | <saldo> | <acumulado> | <total> |

	Exemplos:
		| regime      | ano  | receitas | despesas | saldo    | acumulado | total    |
		| competência | 2024 | 3.000,00 | -400,00  | 2.600,00 | 0,00      | 2.600,00 |
		| competência | 2025 | 0,00     | -350,00  | -350,00  | 2.600,00  | 2.250,00 |
		| caixa       | 2024 | 0,00     | 0,00     | 0,00     | 0,00      | 0,00     |
		| caixa       | 2025 | 3.000,00 | -750,00  | 2.250,00 | 0,00      | 2.250,00 |

Regra: O total de um ano é o acumulado do ano seguinte

Esquema do Cenário: Ano em andamento, com parte da previsão ainda não gasta
	Dado que hoje é 15/12/2024
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor     |
		| Mercado   | 12/2024 | -1.000,00 |
	E que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 12/2024     | -800,00 | Carteira | 10/12/2024 |
	Quando eu apurar o ano de <ano> por categoria, em regime de competência
	Então a apuração por categoria deverá ser:
		| Despesas   | Acumulado   | Total   |
		| <despesas> | <acumulado> | <total> |

	Exemplos:
		| ano  | despesas  | acumulado | total     |
		| 2024 | -1.000,00 | 0,00      | -1.000,00 |
		| 2025 | 0,00      | -1.000,00 | -1.000,00 |

Regra: Em competência, a compra parcelada entra inteira no ano da compra

Esquema do Cenário: Compra em três parcelas, com a última no ano seguinte
	Dado que existe a transação 'Casaco' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Casaco    | Roupa     | 10/2024     | -300,00 |
	E que a transação 'Casaco' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/11/2024 | -100,00 |
		| Cartão | 10/12/2024 | -100,00 |
		| Cartão | 10/01/2025 | -100,00 |
	Quando eu apurar o ano de <ano> por categoria, em regime de competência
	Então a apuração por categoria deverá ser:
		| Despesas   | Acumulado   | Total   |
		| <despesas> | <acumulado> | <total> |

	Exemplos:
		| ano  | despesas | acumulado | total   |
		| 2024 | -300,00  | 0,00      | -300,00 |
		| 2025 | 0,00     | -300,00   | -300,00 |

Regra: Em caixa, cada parcela entra no ano em que é paga

@ignore
Esquema do Cenário: Três parcelas, com a última no ano seguinte
	Dado que existe a transação 'Casaco' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Casaco    | Roupa     | 10/2024     | -300,00 |
	E que a transação 'Casaco' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/11/2024 | -100,00 |
		| Cartão | 10/12/2024 | -100,00 |
		| Cartão | 10/01/2025 | -100,00 |
	Quando eu apurar o ano de <ano> por categoria, em regime de caixa
	Então a apuração por categoria deverá ser:
		| Despesas   | Acumulado   | Total   |
		| <despesas> | <acumulado> | <total> |

	Exemplos:
		| ano  | despesas | acumulado | total   |
		| 2024 | -200,00  | 0,00      | -200,00 |
		| 2025 | -100,00  | -200,00   | -300,00 |

Regra: Cada mês consome só a sua previsão

Cenário: Previsão em dois meses, com gasto só no primeiro
	Dado que hoje é 15/01/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor     |
		| Mercado   | 01/2025 | -1.000,00 |
		| Mercado   | 02/2025 | -1.000,00 |
	E que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 01/2025     | -800,00 | Carteira | 10/01/2025 |
	Quando eu apurar o ano de 2025 por categoria, em regime de competência
	Então a apuração por categoria deverá ser:
		| Despesas  | Acumulado | Total     |
		| -2.000,00 | 0,00      | -2.000,00 |
	E a apuração de cada categoria deverá ser:
		| Categoria | Mês       | Valor     |
		| Mercado   | janeiro   | -1.000,00 |
		| Mercado   | fevereiro | -1.000,00 |
