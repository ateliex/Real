#language: pt-br

Funcionalidade: Apuração Mensal por Categoria

Mostra quanto entrou, quanto saiu e quanto sobrou no mês, categoria por categoria.

Cenário de Fundo:
	Dado que existem as seguintes categorias:
		| Nome     | Tipo    |
		| Salário  | Receita |
		| Mercado  | Despesa |
		| Refeição | Despesa |
		| Roupa    | Despesa |
	E que existem as seguintes contas:
		| Nome     | Tipo            |
		| Carteira | Débito          |
		| Cartão   | Crédito a pagar |

Regra: Cada categoria soma as suas finanças, e o saldo soma todas

Cada linha da tabela é uma transação com uma finança e um lançamento.

Cenário: Um mês com receita e despesas
	Dado que existem as seguintes transações:
		| Descrição            | Categoria | Competência | Valor    | Conta    | Data       |
		| Salário de fevereiro | Salário   | 02/2025     | 3.000,00 | Carteira | 05/02/2025 |
		| Compra do mês        | Mercado   | 02/2025     | -400,00  | Cartão   | 10/02/2025 |
		| Compra da semana     | Mercado   | 02/2025     | -90,00   | Carteira | 17/02/2025 |
		| Almoço               | Refeição  | 02/2025     | -50,00   | Carteira | 18/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração por categoria deverá ser:
		| Receitas | Despesas | Saldo    | Acumulado | Total    |
		| 3.000,00 | -540,00  | 2.460,00 | 0,00      | 2.460,00 |
	E a apuração de cada categoria deverá ser:
		| Categoria | Valor    |
		| Salário   | 3.000,00 |
		| Mercado   | -490,00  |
		| Refeição  | -50,00   |
		| Roupa     | 0,00     |

Regra: Em competência vale o mês a que a finança pertence; em caixa, o mês do lançamento

Esquema do Cenário: Receber e pagar no mês seguinte
	Dado que existem as seguintes transações:
		| Descrição          | Categoria | Competência | Valor    | Conta    | Data       |
		| Salário de janeiro | Salário   | 01/2025     | 3.000,00 | Carteira | 05/02/2025 |
		| Compra do mês      | Mercado   | 01/2025     | -400,00  | Cartão   | 10/02/2025 |
		| Almoço             | Refeição  | 02/2025     | -50,00   | Carteira | 12/02/2025 |
	Quando eu apurar <mês> de 2025 por categoria, em regime de <regime>
	Então a apuração por categoria deverá ser:
		| Receitas   | Despesas   | Saldo   | Acumulado   | Total   |
		| <receitas> | <despesas> | <saldo> | <acumulado> | <total> |

	Exemplos:
		| regime      | mês       | receitas | despesas | saldo    | acumulado | total    |
		| competência | janeiro   | 3.000,00 | -400,00  | 2.600,00 | 0,00      | 2.600,00 |
		| competência | fevereiro | 0,00     | -50,00   | -50,00   | 2.600,00  | 2.550,00 |
		| caixa       | janeiro   | 0,00     | 0,00     | 0,00     | 0,00      | 0,00     |
		| caixa       | fevereiro | 3.000,00 | -450,00  | 2.550,00 | 0,00      | 2.550,00 |

Regra: O total de um mês é o acumulado do mês seguinte

Esquema do Cenário: Mês em andamento, com parte da previsão ainda não gasta
	Dado que hoje é 15/01/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor     |
		| Mercado   | 01/2025 | -1.000,00 |
	E que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 01/2025     | -800,00 | Carteira | 10/01/2025 |
	Quando eu apurar <mês> de 2025 por categoria, em regime de competência
	Então a apuração por categoria deverá ser:
		| Despesas   | Acumulado   | Total   |
		| <despesas> | <acumulado> | <total> |

	Exemplos:
		| mês       | despesas  | acumulado | total     |
		| janeiro   | -1.000,00 | 0,00      | -1.000,00 |
		| fevereiro | 0,00      | -1.000,00 | -1.000,00 |

Regra: Uma compra pode ter itens de várias categorias

Esquema do Cenário: Compra com itens de várias categorias
	Dado que existe a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor  |
		| Comida    | Mercado   | 02/2025     | -80,00 |
		| Camiseta  | Roupa     | 02/2025     | -40,00 |
		| Lanche    | Refeição  | 02/2025     | -10,00 |
	E que a transação 'Compra no atacado' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -130,00 |
	Quando eu apurar <mês> de 2025 por categoria, em regime de <regime>
	Então a apuração de cada categoria deverá ser:
		| Categoria | Valor  |
		| Salário   | 0,00   |
		| Mercado   | -80,00 |
		| Refeição  | -10,00 |
		| Roupa     | -40,00 |

	Exemplos:
		| regime      | mês       |
		| competência | fevereiro |
		| caixa       | março     |

Regra: Em competência, a compra parcelada entra inteira no mês da compra

Esquema do Cenário: Compra em três parcelas
	Dado que existe a transação 'Casaco' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Casaco    | Roupa     | 02/2025     | -300,00 |
	E que a transação 'Casaco' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -100,00 |
		| Cartão | 10/04/2025 | -100,00 |
		| Cartão | 10/05/2025 | -100,00 |
	Quando eu apurar <mês> de 2025 por categoria, em regime de competência
	Então a apuração por categoria deverá ser:
		| Despesas   | Acumulado   | Total   |
		| <despesas> | <acumulado> | <total> |

	Exemplos:
		| mês       | despesas | acumulado | total   |
		| fevereiro | -300,00  | 0,00      | -300,00 |
		| março     | 0,00     | -300,00   | -300,00 |

Regra: Em caixa, cada parcela entra no mês em que é paga

Esquema do Cenário: Três parcelas em meses seguidos
	Dado que existe a transação 'Casaco' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Casaco    | Roupa     | 02/2025     | -300,00 |
	E que a transação 'Casaco' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -100,00 |
		| Cartão | 10/04/2025 | -100,00 |
		| Cartão | 10/05/2025 | -100,00 |
	Quando eu apurar <mês> de 2025 por categoria, em regime de caixa
	Então a apuração por categoria deverá ser:
		| Despesas   | Acumulado   | Total   |
		| <despesas> | <acumulado> | <total> |

	Exemplos:
		| mês       | despesas | acumulado | total   |
		| fevereiro | 0,00     | 0,00      | 0,00    |
		| março     | -100,00  | 0,00      | -100,00 |
		| maio      | -100,00  | -200,00   | -300,00 |

Regra: Em caixa, cada parcela é dividida entre os itens da compra

A divisão é proporcional ao valor de cada item e feita sobre o total já pago, descontando o que já foi dividido.
O centavo que sobra vai para o item mais caro.

Esquema do Cenário: Compra com três itens em duas parcelas
	Dado que existe a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor  |
		| Comida    | Mercado   | 02/2025     | -80,00 |
		| Camiseta  | Roupa     | 02/2025     | -40,00 |
		| Lanche    | Refeição  | 02/2025     | -10,00 |
	E que a transação 'Compra no atacado' tem os seguintes lançamentos:
		| Conta  | Data       | Valor  |
		| Cartão | 10/03/2025 | -65,00 |
		| Cartão | 10/04/2025 | -65,00 |
	Quando eu apurar <mês> de 2025 por categoria, em regime de caixa
	Então a apuração de cada categoria deverá ser:
		| Categoria | Valor  |
		| Salário   | 0,00   |
		| Mercado   | -40,00 |
		| Refeição  | -5,00  |
		| Roupa     | -20,00 |

	Exemplos:
		| mês   |
		| março |
		| abril |

Esquema do Cenário: Compra com estorno no mês seguinte
	Dado que existe a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição           | Categoria | Competência | Valor   |
		| Comida              | Mercado   | 02/2025     | -100,00 |
		| Camiseta            | Roupa     | 02/2025     | -90,00  |
		| Estorno da camiseta | Roupa     | 02/2025     | 90,00   |
	E que a transação 'Compra no atacado' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -190,00 |
		| Cartão | 10/04/2025 | 90,00   |
	Quando eu apurar <mês> de 2025 por categoria, em regime de caixa
	Então a apuração de cada categoria deverá ser:
		| Categoria | Valor     |
		| Salário   | 0,00      |
		| Mercado   | <mercado> |
		| Refeição  | 0,00      |
		| Roupa     | <roupa>   |

	Exemplos:
		| mês   | mercado | roupa  |
		| março | -100,00 | -90,00 |
		| abril | 0,00    | 90,00  |

Esquema do Cenário: Compra que não se divide em centavos exatos
	Dado que existe a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor  |
		| Comida    | Mercado   | 02/2025     | -79,95 |
		| Camiseta  | Roupa     | 02/2025     | -20,05 |
	E que a transação 'Compra no atacado' tem os seguintes lançamentos:
		| Conta  | Data       | Valor  |
		| Cartão | 10/03/2025 | -50,00 |
		| Cartão | 10/04/2025 | -50,00 |
	Quando eu apurar <mês> de 2025 por categoria, em regime de caixa
	Então a apuração de cada categoria deverá ser:
		| Categoria | Valor     |
		| Salário   | 0,00      |
		| Mercado   | <mercado> |
		| Refeição  | 0,00      |
		| Roupa     | <roupa>   |

	Exemplos:
		| mês   | mercado | roupa  |
		| março | -39,98  | -10,02 |
		| abril | -39,97  | -10,03 |

Esquema do Cenário: Item barato numa compra em doze parcelas
	Dado que existe a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Comida    | Mercado   | 02/2025     | -100,95 |
		| Lanche    | Refeição  | 02/2025     | -1,05   |
	E que a transação 'Compra no atacado' tem os seguintes lançamentos:
		| Conta  | Data       | Valor |
		| Cartão | 10/03/2025 | -8,50 |
		| Cartão | 10/04/2025 | -8,50 |
		| Cartão | 10/05/2025 | -8,50 |
		| Cartão | 10/06/2025 | -8,50 |
		| Cartão | 10/07/2025 | -8,50 |
		| Cartão | 10/08/2025 | -8,50 |
		| Cartão | 10/09/2025 | -8,50 |
		| Cartão | 10/10/2025 | -8,50 |
		| Cartão | 10/11/2025 | -8,50 |
		| Cartão | 10/12/2025 | -8,50 |
		| Cartão | 10/01/2026 | -8,50 |
		| Cartão | 10/02/2026 | -8,50 |
	Quando eu apurar <mês> de <ano> por categoria, em regime de caixa
	Então a apuração de cada categoria deverá ser:
		| Categoria | Valor      |
		| Salário   | 0,00       |
		| Mercado   | <mercado>  |
		| Refeição  | <refeição> |
		| Roupa     | 0,00       |

	Exemplos:
		| mês       | ano  | mercado | refeição |
		| março     | 2025 | -8,42   | -0,08    |
		| abril     | 2025 | -8,41   | -0,09    |
		| fevereiro | 2026 | -8,41   | -0,09    |
