#language: pt-br

Funcionalidade: Correção de Transações

Corrige a transação inteira de uma vez, com as suas finanças e os seus lançamentos.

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
	E que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 02/2025     | -200,00 | Carteira | 10/02/2025 |

Regra: A transação fica como foi corrigida

Cenário: Valor digitado errado
	Quando eu corrigir a transação 'Compra do mês' para:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 02/2025     | -210,00 | Carteira | 10/02/2025 |
	Então a correção deverá ser aceita

Cenário: Compra lançada no mês errado
	Quando eu corrigir a transação 'Compra do mês' para:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 01/2025     | -200,00 | Carteira | 10/02/2025 |
	Então a correção deverá ser aceita

Cenário: Compra que tinha dois itens e foi paga em duas parcelas
	Dado que preenchi a correção da transação 'Compra do mês' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Comida    | Mercado   | 02/2025     | -160,00 |
		| Camiseta  | Roupa     | 02/2025     | -40,00  |
	E que preenchi a correção da transação 'Compra do mês' com os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -100,00 |
		| Cartão | 10/04/2025 | -100,00 |
	Quando eu corrigir a transação 'Compra do mês'
	Então a correção deverá ser aceita

Cenário: Compra parcelada que foi paga à vista
	Dado que existe a transação 'Casaco' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor   |
		| Casaco    | Roupa     | 02/2025     | -300,00 |
	E que a transação 'Casaco' tem os seguintes lançamentos:
		| Conta  | Data       | Valor   |
		| Cartão | 10/03/2025 | -150,00 |
		| Cartão | 10/04/2025 | -150,00 |
	Quando eu corrigir a transação 'Casaco' para:
		| Descrição | Categoria | Competência | Valor   | Conta    | Data       |
		| Casaco    | Roupa     | 02/2025     | -300,00 | Carteira | 15/02/2025 |
	Então a correção deverá ser aceita

Regra: Se a categoria aceita os dois, vale o sinal

Cenário: Empréstimo registrado sem o sinal
	Dado que existem as seguintes transações:
		| Descrição  | Categoria  | Competência | Valor    | Conta    | Data       |
		| Empréstimo | Empréstimo | 02/2025     | 1.000,00 | Carteira | 10/02/2025 |
	Quando eu corrigir a transação 'Empréstimo' para:
		| Descrição  | Categoria  | Competência | Valor     | Conta    | Data       |
		| Empréstimo | Empréstimo | 02/2025     | -1.000,00 | Carteira | 10/02/2025 |
	Então a transação corrigida deverá ser:
		| Descrição  | Categoria  | Tipo    | Competência | Valor     | Conta    | Data       |
		| Empréstimo | Empréstimo | Despesa | 02/2025     | -1.000,00 | Carteira | 10/02/2025 |

Regra: A correção que não fecha é recusada, e a transação continua como estava

Cenário: Valor corrigido só na finança
	Quando eu corrigir só as finanças da transação 'Compra do mês' para:
		| Descrição     | Categoria | Competência | Valor   |
		| Compra do mês | Mercado   | 02/2025     | -210,00 |
	Então a correção deverá ser recusada, porque as finanças somam -210,00 e os lançamentos, -200,00

Regra: O que não foi corrigido continua na transação

Cenário: Lançamento que veio do extrato
	Dado que o lançamento da transação 'Compra do mês' tem o texto 'MERCADO CENTRAL' no extrato
	Quando eu corrigir a transação 'Compra do mês' para:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 02/2025     | -210,00 | Carteira | 10/02/2025 |
	Então a correção deverá ser aceita
	E o lançamento deverá continuar com o texto 'MERCADO CENTRAL' no extrato

Regra: Uma correção não desfaz o que mudou depois da consulta

Esquema do Cenário: Transação que mudou depois da consulta
	Dado que consultei a transação 'Compra do mês'
	E que, nesse meio-tempo, ela foi <mudança>
	Quando eu corrigir a transação 'Compra do mês'
	Então a correção deverá ser recusada, porque a transação foi <mudança> nesse meio-tempo

	Exemplos:
		| mudança   |
		| corrigida |
		| excluída  |
