#language: pt-br

Funcionalidade: Exclusão de Transações

Exclui a transação inteira. Para tirar só uma finança ou um lançamento, corrige-se a transação.

Cenário de Fundo:
	Dado que existem as seguintes categorias:
		| Nome    | Tipo    |
		| Mercado | Despesa |
		| Roupa   | Despesa |
	E que existem as seguintes contas:
		| Nome     | Tipo            |
		| Carteira | Débito          |
		| Cartão   | Crédito a pagar |

Regra: As finanças e os lançamentos saem junto com a transação

Cenário: Compra com dois itens, em duas parcelas
	Dado que existe a transação 'Compra no atacado' com as seguintes finanças:
		| Descrição | Categoria | Competência | Valor  |
		| Comida    | Mercado   | 02/2025     | -80,00 |
		| Camiseta  | Roupa     | 02/2025     | -40,00 |
	E que a transação 'Compra no atacado' tem os seguintes lançamentos:
		| Conta  | Data       | Valor  |
		| Cartão | 10/03/2025 | -60,00 |
		| Cartão | 10/04/2025 | -60,00 |
	Quando eu excluir a transação 'Compra no atacado'
	Então não deverá restar nada da transação 'Compra no atacado'

Regra: Só a transação pedida é excluída

Cenário: Compra lançada duas vezes
	Dado que existem as seguintes transações:
		| Descrição        | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês    | Mercado   | 02/2025     | -200,00 | Carteira | 10/02/2025 |
		| Compra duplicada | Mercado   | 02/2025     | -200,00 | Carteira | 10/02/2025 |
	Quando eu excluir a transação 'Compra duplicada'
	Então não deverá restar nada da transação 'Compra duplicada'
	E a transação 'Compra do mês' deverá continuar como estava

Regra: A exclusão vale mesmo se a transação mudou depois da consulta

Esquema do Cenário: Transação que mudou depois da consulta
	Dado que existem as seguintes transações:
		| Descrição     | Categoria | Competência | Valor   | Conta    | Data       |
		| Compra do mês | Mercado   | 02/2025     | -200,00 | Carteira | 10/02/2025 |
	E que consultei a transação 'Compra do mês'
	E que, nesse meio-tempo, ela foi <mudança>
	Quando eu excluir a transação 'Compra do mês'
	Então não deverá restar nada da transação 'Compra do mês'

	Exemplos:
		| mudança   |
		| corrigida |
		| excluída  |
