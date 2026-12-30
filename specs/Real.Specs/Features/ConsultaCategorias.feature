#language: pt-br

Funcionalidade: Consulta de Categorias

As categorias que podem ser escolhidas ao preencher uma transação.

Regra: Só as categorias ativas podem ser escolhidas

Cenário: Categoria que deixou de ser usada
	Dado que existem as seguintes categorias:
		| Nome    | Tipo    | Situação |
		| Mercado | Despesa | Ativa    |
		| Moradia | Despesa | Inativa  |
	Quando eu consultar as categorias
	Então as categorias deverão ser:
		| Nome    |
		| Mercado |

Regra: As categorias vêm na ordem do cadastro e, no empate, pelo nome

Cenário: Categorias cadastradas fora de ordem
	Dado que existem as seguintes categorias:
		| Nome    | Tipo    | Ordem |
		| Mercado | Despesa | 2     |
		| Roupa   | Despesa | 1     |
		| Moradia | Despesa | 1     |
	Quando eu consultar as categorias
	Então as categorias deverão ser:
		| Nome    |
		| Moradia |
		| Roupa   |
		| Mercado |
