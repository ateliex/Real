#language: pt-br

Funcionalidade: Apuração Mensal por Conta

Mostra os créditos a receber, os créditos a pagar e os débitos do mês, conta por conta.

Cenário de Fundo:
	Dado que existem as seguintes categorias:
		| Nome      | Tipo    |
		| Salário   | Receita |
		| Reembolso | Receita |
		| Mercado   | Despesa |
		| Refeição  | Despesa |
		| Roupa     | Despesa |
	E que existem as seguintes contas:
		| Nome     | Tipo              |
		| Carteira | Débito            |
		| Cartão   | Crédito a pagar   |
		| Empresa  | Crédito a receber |

Regra: Cada conta soma os seus lançamentos, e o saldo soma as contas de crédito

Cada linha da tabela é uma transação com uma finança e um lançamento.

Cenário: Um mês com contas de todos os tipos
	Dado que existem as seguintes transações:
		| Descrição            | Categoria | Competência | Valor    | Conta    | Data       |
		| Salário de fevereiro | Salário   | 02/2025     | 3.000,00 | Carteira | 05/02/2025 |
		| Compra do mês        | Mercado   | 02/2025     | -400,00  | Cartão   | 10/02/2025 |
		| Compra da semana     | Mercado   | 02/2025     | -90,00   | Cartão   | 17/02/2025 |
		| Almoço               | Refeição  | 02/2025     | -50,00   | Carteira | 18/02/2025 |
		| Viagem a trabalho    | Reembolso | 02/2025     | 250,00   | Empresa  | 20/02/2025 |
	Quando eu apurar fevereiro de 2025 por conta, em regime de competência
	Então a apuração por conta deverá ser:
		| Créditos a Receber | Créditos a Pagar | Saldo   | Débitos  | Saldo + Débitos |
		| 250,00             | -490,00          | -240,00 | 2.950,00 | 2.710,00        |
	E a apuração de cada conta deverá ser:
		| Conta    | Valor    |
		| Empresa  | 250,00   |
		| Cartão   | -490,00  |
		| Carteira | 2.950,00 |

Regra: Em competência vale o mês a que a finança pertence; em caixa, o mês do lançamento

Esquema do Cenário: Receber e pagar no mês seguinte
	Dado que existem as seguintes transações:
		| Descrição          | Categoria | Competência | Valor    | Conta    | Data       |
		| Salário de janeiro | Salário   | 01/2025     | 3.000,00 | Carteira | 05/02/2025 |
		| Compra do mês      | Mercado   | 01/2025     | -400,00  | Cartão   | 10/02/2025 |
		| Viagem a trabalho  | Reembolso | 01/2025     | 250,00   | Empresa  | 20/02/2025 |
	Quando eu apurar <mês> de 2025 por conta, em regime de <regime>
	Então a apuração por conta deverá ser:
		| Créditos a Receber | Créditos a Pagar | Saldo   | Débitos   | Saldo + Débitos     |
		| <a receber>        | <a pagar>        | <saldo> | <débitos> | <saldo com débitos> |

	Exemplos:
		| regime      | mês       | a receber | a pagar | saldo   | débitos  | saldo com débitos |
		| competência | janeiro   | 250,00    | -400,00 | -150,00 | 3.000,00 | 2.850,00          |
		| competência | fevereiro | 0,00      | 0,00    | 0,00    | 0,00     | 0,00              |
		| caixa       | janeiro   | 0,00      | 0,00    | 0,00    | 0,00     | 0,00              |
		| caixa       | fevereiro | 250,00    | -400,00 | -150,00 | 3.000,00 | 2.850,00          |

Regra: O total de um mês é o acumulado do mês seguinte

Esquema do Cenário: Dois meses de compras no cartão
	Dado que existem as seguintes transações:
		| Descrição        | Categoria | Competência | Valor   | Conta  | Data       |
		| Compra do mês    | Mercado   | 01/2025     | -200,00 | Cartão | 10/01/2025 |
		| Compra da semana | Mercado   | 02/2025     | -50,00  | Cartão | 10/02/2025 |
	Quando eu apurar <mês> de 2025 por conta, em regime de competência
	Então a apuração por conta deverá ser:
		| Saldo   | Acumulado   | Total   |
		| <saldo> | <acumulado> | <total> |

	Exemplos:
		| mês       | saldo   | acumulado | total   |
		| janeiro   | -200,00 | 0,00      | -200,00 |
		| fevereiro | -50,00  | -200,00   | -250,00 |

Esquema do Cenário: Compras no cartão e na carteira
	Dado que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 01/2025     | -200,00 | Cartão   | 10/01/2025 |
		| Almoço        | Refeição  | 01/2025     | -50,00  | Carteira | 12/01/2025 |
	Quando eu apurar <mês> de 2025 por conta, em regime de competência
	Então a apuração por conta deverá ser:
		| Saldo   | Débitos   | Acumulado   | Total   |
		| <saldo> | <débitos> | <acumulado> | <total> |

	Exemplos:
		| mês       | saldo   | débitos | acumulado | total   |
		| janeiro   | -200,00 | -50,00  | 0,00      | -250,00 |
		| fevereiro | 0,00    | 0,00    | -250,00   | -250,00 |

Regra: As previsões ficam numa linha sem conta, e o total é o mesmo da apuração por categoria

Esquema do Cenário: Previsão com parte já gasta no cartão
	Dado que hoje é 15/02/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor     |
		| Mercado   | 02/2025 | -1.000,00 |
	E que existem as seguintes transações:
		| Descrição        | Categoria | Competência | Valor   | Conta  | Data       |
		| Compra da semana | Mercado   | 02/2025     | -200,00 | Cartão | 10/03/2025 |
	Quando eu apurar fevereiro de 2025 por conta, em regime de <regime>
	Então a apuração por conta deverá ser:
		| Créditos a Pagar | Débitos | Sem Conta | Acumulado | Total   |
		| <cartão>         | 0,00    | -800,00   | 0,00      | <total> |
	E a apuração de cada conta deverá ser:
		| Conta     | Valor    |
		| Empresa   | 0,00     |
		| Cartão    | <cartão> |
		| Carteira  | 0,00     |
		| Sem conta | -800,00  |

	Exemplos:
		| regime      | cartão  | total     |
		| competência | -200,00 | -1.000,00 |
		| caixa       | 0,00    | -800,00   |

Regra: Cada conta recebe a sua parte da compra

Esquema do Cenário: Compra com itens de várias categorias
	Dado que existe a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor  |
		| Comida    | Mercado   | 02/2025     | -80,00 |
		| Camiseta  | Roupa     | 02/2025     | -40,00 |
		| Lanche    | Refeição  | 02/2025     | -10,00 |
	E que a transação 'Compra no atacado' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -130,00 |
	Quando eu apurar <mês> de 2025 por conta, em regime de <regime>
	Então a apuração de cada conta deverá ser:
		| Conta    | Valor   |
		| Empresa  | 0,00    |
		| Cartão   | -130,00 |
		| Carteira | 0,00    |

	Exemplos:
		| regime      | mês       |
		| competência | fevereiro |
		| caixa       | março     |

Esquema do Cenário: Compra em três parcelas
	Dado que existe a transação 'Casaco' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Casaco    | Roupa     | 02/2025     | -300,00 |
	E que a transação 'Casaco' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -100,00 |
		| Cartão | 10/04/2025 | -100,00 |
		| Cartão | 10/05/2025 | -100,00 |
	Quando eu apurar <mês> de 2025 por conta, em regime de <regime>
	Então a apuração de cada conta deverá ser:
		| Conta    | Valor   |
		| Empresa  | 0,00    |
		| Cartão   | <valor> |
		| Carteira | 0,00    |

	Exemplos:
		| regime      | mês       | valor   |
		| competência | fevereiro | -300,00 |
		| caixa       | março     | -100,00 |
		| caixa       | maio      | -100,00 |

Cenário: Compra paga com duas contas
	Dado que existe a transação 'Jantar' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Jantar    | Refeição  | 02/2025     | -200,00 |
	E que a transação 'Jantar' tem os seguintes lançamentos:
		| Conta    | Data       | Valor   |
		| Carteira | 14/02/2025 | -50,00  |
		| Cartão   | 14/02/2025 | -150,00 |
	Quando eu apurar fevereiro de 2025 por conta, em regime de caixa
	Então a apuração de cada conta deverá ser:
		| Conta    | Valor   |
		| Empresa  | 0,00    |
		| Cartão   | -150,00 |
		| Carteira | -50,00  |

Cenário: Compra paga com duas contas, em competência
	Dado que existe a transação 'Jantar' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Jantar    | Refeição  | 02/2025     | -200,00 |
	E que a transação 'Jantar' tem os seguintes lançamentos:
		| Conta    | Data       | Valor   |
		| Carteira | 14/02/2025 | -50,00  |
		| Cartão   | 10/03/2025 | -150,00 |
	Quando eu apurar fevereiro de 2025 por conta, em regime de competência
	Então a apuração de cada conta deverá ser:
		| Conta    | Valor   |
		| Empresa  | 0,00    |
		| Cartão   | -150,00 |
		| Carteira | -50,00  |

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
	Quando eu apurar <mês> de 2025 por conta, em regime de <regime>
	Então a apuração de cada conta deverá ser:
		| Conta    | Valor   |
		| Empresa  | 0,00    |
		| Cartão   | <valor> |
		| Carteira | 0,00    |

	Exemplos:
		| regime      | mês       | valor   |
		| competência | fevereiro | -130,00 |
		| caixa       | março     | -65,00  |
		| caixa       | abril     | -65,00  |

Regra: Mover dinheiro entre contas não é receita nem despesa

Esquema do Cenário: Pagamento da fatura do cartão
	Dado que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta  | Data       |
		| Compra do mês | Mercado   | 02/2025     | -130,00 | Cartão | 10/03/2025 |
	E que existe a transação 'Pagamento da fatura' sem finanças e com os seguintes lançamentos:
		| Conta    | Data       | Valor   |
		| Carteira | 10/03/2025 | -130,00 |
		| Cartão   | 10/03/2025 | 130,00  |
	Quando eu apurar <mês> de 2025 por conta, em regime de <regime>
	Então a apuração por conta deverá ser:
		| Créditos a Pagar | Débitos   | Saldo + Débitos     |
		| <a pagar>        | <débitos> | <saldo com débitos> |

	Exemplos:
		| regime      | mês       | a pagar | débitos | saldo com débitos |
		| competência | fevereiro | -130,00 | 0,00    | -130,00           |
		| competência | março     | 0,00    | 0,00    | 0,00              |
		| caixa       | março     | 0,00    | -130,00 | -130,00           |

Cenário: Recebimento do reembolso
	Dado que existem as seguintes transações:
		| Descrição         | Categoria | Competência | Valor  | Conta   | Data       |
		| Viagem a trabalho | Reembolso | 02/2025     | 250,00 | Empresa | 20/03/2025 |
	E que existe a transação 'Recebimento do reembolso' sem finanças e com os seguintes lançamentos:
		| Conta    | Data       | Valor   |
		| Empresa  | 20/03/2025 | -250,00 |
		| Carteira | 20/03/2025 | 250,00  |
	Quando eu apurar março de 2025 por conta, em regime de caixa
	Então a apuração por conta deverá ser:
		| Créditos a Receber | Débitos | Saldo + Débitos |
		| 0,00               | 250,00  | 250,00          |

Regra: Registrar o pagamento é opcional; sem ele, o total é o mesmo

Cenário: Fatura sem o pagamento registrado
	Dado que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta  | Data       |
		| Compra do mês | Mercado   | 02/2025     | -130,00 | Cartão | 10/03/2025 |
	Quando eu apurar março de 2025 por conta, em regime de caixa
	Então a apuração por conta deverá ser:
		| Créditos a Pagar | Débitos | Saldo + Débitos |
		| -130,00          | 0,00    | -130,00         |
