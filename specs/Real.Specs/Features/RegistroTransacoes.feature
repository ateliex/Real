#language: pt-br

Funcionalidade: Registro de Transações

A transação liga o que foi comprado ou recebido, nas finanças, a quando e em qual conta o dinheiro se move, nos lançamentos.

Cenário de Fundo:
	Dado que existem as seguintes categorias:
		| Nome    | Tipo    |
		| Mercado | Despesa |
		| Roupa   | Despesa |
	E que existem as seguintes contas:
		| Nome     | Tipo            |
		| Carteira | Débito          |
		| Cartão   | Crédito a pagar |

Regra: A soma das finanças é igual à soma dos lançamentos

@ignore
Cenário: Somas iguais
	Dado que vou registrar a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor  |
		| Comida    | Mercado   | 02/2025     | -80,00 |
		| Camiseta  | Roupa     | 02/2025     | -40,00 |
	E que a transação 'Compra no atacado' tem os seguintes lançamentos:
		| Conta  | Data       | Valor  |
		| Cartão | 10/03/2025 | -60,00 |
		| Cartão | 10/04/2025 | -60,00 |
	Quando eu registrar a transação 'Compra no atacado'
	Então a transação deverá ser aceita

@ignore
Cenário: Somas diferentes
	Dado que vou registrar a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor  |
		| Comida    | Mercado   | 02/2025     | -80,00 |
		| Camiseta  | Roupa     | 02/2025     | -40,00 |
	E que a transação 'Compra no atacado' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -110,00 |
	Quando eu registrar a transação 'Compra no atacado'
	Então a transação deverá ser recusada, porque as finanças somam -120,00 e os lançamentos, -110,00

Regra: O lançamento vale o que está na conta; a diferença vira uma finança

@ignore
Cenário: Compra com desconto no caixa
	Dado que vou registrar a transação 'Compra do mês' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Comida    | Mercado   | 02/2025     | -200,00 |
		| Desconto  | Mercado   | 02/2025     | 10,00   |
	E que a transação 'Compra do mês' tem os seguintes lançamentos:
		| Conta    | Data       | Valor   |
		| Carteira | 10/02/2025 | -190,00 |
	Quando eu registrar a transação 'Compra do mês'
	Então a transação deverá ser aceita

Regra: Sem finanças, os lançamentos somam zero

@ignore
Cenário: Pagamento da fatura só com a linha do banco
	Quando eu registrar a transação 'Pagamento da fatura' sem finanças e com os seguintes lançamentos:
		| Conta    | Data       | Valor   |
		| Carteira | 10/03/2025 | -130,00 |
	Então a transação deverá ser recusada, porque as finanças somam 0,00 e os lançamentos, -130,00
