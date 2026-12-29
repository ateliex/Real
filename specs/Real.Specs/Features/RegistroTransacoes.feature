#language: pt-br

Funcionalidade: Registro de Transações

A transação liga o que foi comprado ou recebido, nas finanças, a quando e em qual conta o dinheiro se move, nos lançamentos.

Cenário de Fundo:
	Dado que existem as seguintes categorias:
		| Nome       | Tipo    |
		| Mercado    | Despesa |
		| Roupa      | Despesa |
		| Empréstimo | Ambos   |
	E que existem as seguintes contas:
		| Nome     | Tipo            |
		| Carteira | Débito          |
		| Cartão   | Crédito a pagar |

Regra: Uma transação simples tem uma finança e um lançamento

Cenário: Compra à vista
	Quando eu registrar a seguinte transação:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 02/2025     | -200,00 | Carteira | 10/02/2025 |
	Então a transação registrada deverá ser:
		| Descrição     | Categoria | Tipo    | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | Despesa | 02/2025     | -200,00 | Carteira | 10/02/2025 |

Regra: A soma das finanças é igual à soma dos lançamentos

Cenário: Somas iguais
	Dado que preenchi a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor  |
		| Comida    | Mercado   | 02/2025     | -80,00 |
		| Camiseta  | Roupa     | 02/2025     | -40,00 |
	E que preenchi a transação 'Compra no atacado' com os seguintes lançamentos:
		| Conta  | Data       | Valor  |
		| Cartão | 10/03/2025 | -60,00 |
		| Cartão | 10/04/2025 | -60,00 |
	Quando eu registrar a transação 'Compra no atacado'
	Então a transação deverá ser aceita

Cenário: Somas diferentes
	Dado que preenchi a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor  |
		| Comida    | Mercado   | 02/2025     | -80,00 |
		| Camiseta  | Roupa     | 02/2025     | -40,00 |
	E que preenchi a transação 'Compra no atacado' com os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -110,00 |
	Quando eu registrar a transação 'Compra no atacado'
	Então a transação deverá ser recusada, porque as finanças somam -120,00 e os lançamentos, -110,00

Regra: O lançamento vale o que está na conta; a diferença vira uma finança

Cenário: Compra com desconto no caixa
	Dado que preenchi a transação 'Compra do mês' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Comida    | Mercado   | 02/2025     | -200,00 |
		| Desconto  | Mercado   | 02/2025     | 10,00   |
	E que preenchi a transação 'Compra do mês' com os seguintes lançamentos:
		| Conta    | Data       | Valor   |
		| Carteira | 10/02/2025 | -190,00 |
	Quando eu registrar a transação 'Compra do mês'
	Então a transação deverá ser aceita

Regra: Quem diz se é receita ou despesa é a categoria

Cenário: Devolução de uma compra
	Quando eu registrar a seguinte transação:
		| Descrição             | Categoria | Competência | Valor | Conta    | Data       |
		| Devolução da camiseta | Roupa     | 02/2025     | 40,00 | Carteira | 12/02/2025 |
	Então a transação registrada deverá ser:
		| Descrição             | Categoria | Tipo    | Competência | Valor | Conta    | Data       |
		| Devolução da camiseta | Roupa     | Despesa | 02/2025     | 40,00 | Carteira | 12/02/2025 |

Regra: Se a categoria aceita os dois, vale o sinal

Esquema do Cenário: Empréstimo
	Quando eu registrar a seguinte transação:
		| Descrição  | Categoria  | Competência | Valor   | Conta    | Data       |
		| Empréstimo | Empréstimo | 02/2025     | <valor> | Carteira | 10/02/2025 |
	Então a transação registrada deverá ser:
		| Descrição  | Categoria  | Tipo   | Competência | Valor   | Conta    | Data       |
		| Empréstimo | Empréstimo | <tipo> | 02/2025     | <valor> | Carteira | 10/02/2025 |

	Exemplos:
		| situação            | valor     | tipo    |
		| dinheiro que entrou | 1.000,00  | Receita |
		| dinheiro que saiu   | -1.000,00 | Despesa |

Regra: Sem finanças, os lançamentos somam zero

Cenário: Pagamento da fatura só com a linha do banco
	Quando eu registrar a transação 'Pagamento da fatura' sem finanças e com os seguintes lançamentos:
		| Conta    | Data       | Valor   |
		| Carteira | 10/03/2025 | -130,00 |
	Então a transação deverá ser recusada, porque as finanças somam 0,00 e os lançamentos, -130,00

Regra: A transação tem ao menos uma finança ou um lançamento

Cenário: Transação vazia
	Quando eu registrar a transação 'Compra do mês' sem finanças nem lançamentos
	Então a transação deverá ser recusada, porque não tem finanças nem lançamentos
