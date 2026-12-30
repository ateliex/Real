#language: pt-br

Funcionalidade: Consulta de Contas

As contas que podem ser escolhidas ao preencher uma transação.

Regra: Só as contas ativas podem ser escolhidas

Cenário: Conta que deixou de ser usada
	Dado que existem as seguintes contas:
		| Nome     | Tipo            | Situação |
		| Carteira | Débito          | Ativa    |
		| Cartão   | Crédito a pagar | Inativa  |
	Quando eu consultar as contas
	Então as contas deverão ser:
		| Nome     |
		| Carteira |

Regra: As contas vêm na ordem do cadastro e, no empate, pelo nome

Cenário: Contas cadastradas fora de ordem
	Dado que existem as seguintes contas:
		| Nome     | Tipo            | Ordem |
		| Cartão   | Crédito a pagar | 2     |
		| Poupança | Débito          | 1     |
		| Carteira | Débito          | 1     |
	Quando eu consultar as contas
	Então as contas deverão ser:
		| Nome     |
		| Carteira |
		| Poupança |
		| Cartão   |
