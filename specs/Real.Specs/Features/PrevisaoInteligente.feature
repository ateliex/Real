#language: pt-br

Funcionalidade: Previsão Inteligente

A previsão diz quanto se espera gastar ou receber na categoria em cada mês.
O restante é o que ainda falta; o excedente só aparece quando a previsão estoura ou o mês encerra.

Cenário de Fundo:
	Dado que existem as seguintes categorias:
		| Nome     | Tipo    |
		| Comissão | Receita |
		| Mercado  | Despesa |
		| Padaria  | Despesa |
		| Refeição | Despesa |
	E que existem as seguintes contas:
		| Nome     | Tipo            |
		| Carteira | Débito          |
		| Cartão   | Crédito a pagar |

Regra: As finanças da categoria no mês consomem a previsão

Cenário: Antes da primeira compra
	Dado que hoje é 01/02/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor   |
		| Padaria   | 02/2025 | -120,00 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração da categoria 'Padaria' deverá ser:
		| Previsto | Realizado | Restante | Excedente | Valor   |
		| -120,00  | 0,00      | -120,00  | 0,00      | -120,00 |

Cenário: Depois de três compras, em contas diferentes
	Dado que hoje é 15/02/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor   |
		| Padaria   | 02/2025 | -120,00 |
	E que existem as seguintes transações:
		| Descrição | Categoria | Competência | Valor | Conta    | Data       |
		| Pão       | Padaria   | 02/2025     | -6,00 | Carteira | 03/02/2025 |
		| Pão       | Padaria   | 02/2025     | -6,00 | Carteira | 04/02/2025 |
		| Bolo      | Padaria   | 02/2025     | -8,00 | Cartão   | 05/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração da categoria 'Padaria' deverá ser:
		| Previsto | Realizado | Restante | Excedente | Valor   |
		| -120,00  | -20,00    | -100,00  | 0,00      | -120,00 |

Cenário: Estorno de uma compra devolve saldo à previsão
	Dado que hoje é 15/02/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor     |
		| Mercado   | 02/2025 | -1.000,00 |
	E que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 02/2025     | -200,00 | Carteira | 10/02/2025 |
		| Estorno       | Mercado   | 02/2025     | 50,00   | Carteira | 12/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração da categoria 'Mercado' deverá ser:
		| Previsto  | Realizado | Restante | Excedente | Valor     |
		| -1.000,00 | -150,00   | -850,00  | 0,00      | -1.000,00 |

Cenário: Compra de outra categoria ou de outro mês não consome a previsão
	Dado que hoje é 15/02/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor     |
		| Mercado   | 02/2025 | -1.000,00 |
	E que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 01/2025     | -400,00 | Carteira | 10/01/2025 |
		| Almoço        | Refeição  | 02/2025     | -50,00  | Carteira | 12/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração da categoria 'Mercado' deverá ser:
		| Previsto  | Realizado | Restante  | Excedente | Valor     |
		| -1.000,00 | 0,00      | -1.000,00 | 0,00      | -1.000,00 |
	E a apuração de cada categoria deverá ser:
		| Categoria | Valor     |
		| Comissão  | 0,00      |
		| Mercado   | -1.000,00 |
		| Padaria   | 0,00      |
		| Refeição  | -50,00    |

Regra: O restante vale até o último dia do mês; depois, o que sobrou vira excedente negativo

Esquema do Cenário: Previsão de despesa
	Dado que hoje é <hoje>
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor     |
		| Mercado   | 02/2025 | -1.000,00 |
	E que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 02/2025     | <gasto> | Carteira | 10/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração da categoria 'Mercado' deverá ser:
		| Previsto  | Realizado | Restante   | Excedente   | Valor   |
		| -1.000,00 | <gasto>   | <restante> | <excedente> | <valor> |

	Exemplos:
		| situação                | hoje       | gasto     | restante | excedente | valor     |
		| dentro do previsto      | 15/02/2025 | -200,00   | -800,00  | 0,00      | -1.000,00 |
		| último dia do mês       | 28/02/2025 | -200,00   | -800,00  | 0,00      | -1.000,00 |
		| estourou                | 15/02/2025 | -1.200,00 | 0,00     | 200,00    | -1.200,00 |
		| mês encerrado com sobra | 01/03/2025 | -200,00   | 0,00     | -800,00   | -200,00   |
		| mês encerrado, estourou | 01/03/2025 | -1.200,00 | 0,00     | 200,00    | -1.200,00 |

Esquema do Cenário: Previsão de receita
	Dado que hoje é <hoje>
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor    |
		| Comissão  | 02/2025 | 1.000,00 |
	E que existem as seguintes transações:
		| Descrição          | Categoria | Competência | Valor      | Conta    | Data       |
		| Comissão da semana | Comissão  | 02/2025     | <recebido> | Carteira | 10/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração da categoria 'Comissão' deverá ser:
		| Previsto | Realizado  | Restante   | Excedente   | Valor   |
		| 1.000,00 | <recebido> | <restante> | <excedente> | <valor> |

	Exemplos:
		| situação                | hoje       | recebido | restante | excedente | valor    |
		| dentro do previsto      | 15/02/2025 | 700,00   | 300,00   | 0,00      | 1.000,00 |
		| superou                 | 15/02/2025 | 1.200,00 | 0,00     | 200,00    | 1.200,00 |
		| mês encerrado, superou  | 01/03/2025 | 1.200,00 | 0,00     | 200,00    | 1.200,00 |

Cenário: Receita menor que a prevista, em mês encerrado
	Dado que hoje é 01/03/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor    |
		| Comissão  | 02/2025 | 1.000,00 |
	E que existem as seguintes transações:
		| Descrição          | Categoria | Competência | Valor  | Conta    | Data       |
		| Comissão da semana | Comissão  | 02/2025     | 700,00 | Carteira | 10/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de competência
	Então a apuração da categoria 'Comissão' deverá ser:
		| Previsto | Realizado | Restante | Excedente | Valor  |
		| 1.000,00 | 700,00    | 0,00     | -300,00   | 700,00 |

Regra: Nos dois regimes, a previsão é consumida no mês da competência

Esquema do Cenário: Compra no cartão que só vence no mês seguinte
	Dado que hoje é 15/02/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor   |
		| Padaria   | 02/2025 | -120,00 |
	E que existem as seguintes transações:
		| Descrição | Categoria | Competência | Valor   | Conta  | Data       |
		| Bolo      | Padaria   | 02/2025     | -100,00 | Cartão | 10/03/2025 |
	Quando eu apurar <mês> de 2025 por categoria, em regime de <regime>
	Então a apuração da categoria 'Padaria' deverá ser:
		| Previsto   | Restante   | Valor   |
		| <previsto> | <restante> | <valor> |
	E a apuração por categoria deverá ser:
		| Acumulado   | Total   |
		| <acumulado> | <total> |

	Exemplos:
		| regime      | mês       | previsto | restante | valor   | acumulado | total   |
		| competência | fevereiro | -120,00  | -20,00   | -120,00 | 0,00      | -120,00 |
		| competência | março     | 0,00     | 0,00     | 0,00    | -120,00   | -120,00 |
		| caixa       | fevereiro | -120,00  | -20,00   | -20,00  | 0,00      | -20,00  |
		| caixa       | março     | 0,00     | 0,00     | -100,00 | -20,00    | -120,00 |

Esquema do Cenário: Compra do mês anterior, com a fatura vencendo no mês da previsão
	Dado que hoje é 15/02/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor   |
		| Padaria   | 02/2025 | -120,00 |
	E que existem as seguintes transações:
		| Descrição | Categoria | Competência | Valor   | Conta  | Data       |
		| Bolo      | Padaria   | 01/2025     | -100,00 | Cartão | 10/02/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de <regime>
	Então a apuração da categoria 'Padaria' deverá ser:
		| Previsto | Realizado   | Restante | Valor   |
		| -120,00  | <realizado> | -120,00  | <valor> |
	E a apuração por categoria deverá ser:
		| Acumulado   | Total   |
		| <acumulado> | -220,00 |

	Exemplos:
		| regime      | realizado | valor   | acumulado |
		| competência | 0,00      | -120,00 | -100,00   |
		| caixa       | -100,00   | -220,00 | 0,00      |

Esquema do Cenário: Mês encerrado, com a fatura ainda por vencer
	Dado que hoje é 01/03/2025
	E que existem as seguintes previsões:
		| Categoria | Mês     | Valor   |
		| Padaria   | 02/2025 | -120,00 |
	E que existem as seguintes transações:
		| Descrição | Categoria | Competência | Valor   | Conta  | Data       |
		| Bolo      | Padaria   | 02/2025     | -100,00 | Cartão | 10/03/2025 |
	Quando eu apurar fevereiro de 2025 por categoria, em regime de <regime>
	Então a apuração da categoria 'Padaria' deverá ser:
		| Previsto | Restante | Excedente | Valor   |
		| -120,00  | 0,00     | -20,00    | <valor> |

	Exemplos:
		| regime      | valor   |
		| competência | -100,00 |
		| caixa       | 0,00    |

Regra: Cada categoria tem uma só previsão no mês

Cenário: Segunda previsão para a mesma categoria e o mesmo mês
	Dado que existem as seguintes previsões:
		| Categoria | Mês     | Valor   |
		| Mercado   | 02/2025 | -500,00 |
	Quando eu registrar uma previsão de -300,00 para 'Mercado' em 02/2025
	Então a previsão deverá ser recusada, porque 'Mercado' já tem uma previsão em 02/2025
