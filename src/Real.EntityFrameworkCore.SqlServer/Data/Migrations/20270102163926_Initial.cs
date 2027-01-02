using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Real.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Apuracoes",
                schema: "dbo",
                columns: table => new
                {
                    Competencia = table.Column<DateOnly>(type: "date", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    ValorPorCompetencia = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ValorPorData = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Observacao = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Apuracoes", x => x.Competencia);
                });

            migrationBuilder.CreateTable(
                name: "Contas",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoContaId = table.Column<int>(type: "int", nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: true),
                    Ativa = table.Column<bool>(type: "bit", nullable: false),
                    Pessoa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Version = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Icons",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FaClass = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FaUnicode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BiClass = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BiUnicode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Icons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categorias",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AplicaReceita = table.Column<bool>(type: "bit", nullable: false),
                    AplicaDespesa = table.Column<bool>(type: "bit", nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: true),
                    Ativa = table.Column<bool>(type: "bit", nullable: true),
                    IconId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CategoriaPaiId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Version = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categorias_Categorias_CategoriaPaiId",
                        column: x => x.CategoriaPaiId,
                        principalSchema: "dbo",
                        principalTable: "Categorias",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Categorias_Icons_IconId",
                        column: x => x.IconId,
                        principalSchema: "dbo",
                        principalTable: "Icons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Previsoes",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Mes = table.Column<DateOnly>(type: "date", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TipoFinancaId = table.Column<int>(type: "int", nullable: false),
                    CategoriaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Version = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Previsoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Previsoes_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalSchema: "dbo",
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Recorrencias",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoLancamentoId = table.Column<int>(type: "int", nullable: false),
                    ContaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Competencia = table.Column<DateOnly>(type: "date", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Nivel = table.Column<int>(type: "int", nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: true),
                    TipoFinancaId = table.Column<int>(type: "int", nullable: false),
                    CategoriaId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TipoRecorrenciaId = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recorrencias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recorrencias_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalSchema: "dbo",
                        principalTable: "Categorias",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Recorrencias_Contas_ContaId",
                        column: x => x.ContaId,
                        principalSchema: "dbo",
                        principalTable: "Contas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Transacoes",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    RecorrenciaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Version = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transacoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transacoes_Recorrencias_RecorrenciaId",
                        column: x => x.RecorrenciaId,
                        principalSchema: "dbo",
                        principalTable: "Recorrencias",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Financas",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Competencia = table.Column<DateOnly>(type: "date", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TipoFinancaId = table.Column<int>(type: "int", nullable: false),
                    CategoriaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TransacaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Version = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Financas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Financas_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalSchema: "dbo",
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Financas_Transacoes_TransacaoId",
                        column: x => x.TransacaoId,
                        principalSchema: "dbo",
                        principalTable: "Transacoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Lancamentos",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ContaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransacaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExtratoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExtratoDescricao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Version = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lancamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lancamentos_Contas_ContaId",
                        column: x => x.ContaId,
                        principalSchema: "dbo",
                        principalTable: "Contas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lancamentos_Transacoes_TransacaoId",
                        column: x => x.TransacaoId,
                        principalSchema: "dbo",
                        principalTable: "Transacoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Contas",
                columns: new[] { "Id", "Ativa", "CreationDate", "Nome", "Ordem", "Pessoa", "TipoContaId", "Version" },
                values: new object[] { new Guid("00000001-0000-4000-8000-000000000000"), true, null, "Carteira", 0, null, 0, null });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Icons",
                columns: new[] { "Id", "BiClass", "BiUnicode", "FaClass", "FaUnicode", "Name" },
                values: new object[,]
                {
                    { "backpack", "backpack", "", "graduation-cap", "", "Backpack" },
                    { "bag", "bag", "", "bag-shopping", "", "Bag" },
                    { "book", "book", "", "book", "", "Book" },
                    { "bookmark", "bookmark", "", "bookmark", "", "Bookmark" },
                    { "bookmarks", "bookmarks", "", "book-bookmark", "", "Bookmarks" },
                    { "briefcase", "briefcase", "", "briefcase", "", "Briefcase" },
                    { "building", "building", "", "building", "", "Building" },
                    { "bus-front", "bus-front", "", "bus", "", "Bus Front" },
                    { "capsule", "capsule", "", "capsules", "", "Capsule" },
                    { "car-front", "car-front", "", "car", "", "Car Front" },
                    { "cart4", "cart4", "", "cart-shopping", "", "Cart Shopping" },
                    { "cash", "cash", "", "money-bill", "", "Cash" },
                    { "cash-coin", "cash-coin", "", "money-bills", "", "Cash Coin" },
                    { "cloud", "cloud", "", "cloud", "", "Cloud" },
                    { "cloud-arrow-up", "cloud-arrow-up", "", "cloud-arrow-up", "", "Cloud Arrow Up" },
                    { "coin", "coin", "", "coins", "", "Coin" },
                    { "currency-dollar", "currency-dollar", "", "dollar-sign", "$", "Currency Dollar" },
                    { "droplet", "droplet", "", "droplet", "", "Droplet" },
                    { "egg-fried", "egg-fried", "", "utensils", "", "Egg Fied" },
                    { "emoji-sunglasses", "emoji-sunglasses", "", "champagne-glasses", "", "Emoji Sunglasses" },
                    { "film", "film", "", "film", "", "Film" },
                    { "fire", "fire", "", "fire", "", "Fire" },
                    { "flower1", "flower1", "", "spray-can-sparkles", "", "Flower1" },
                    { "fuel-pump", "fuel-pump", "", "gas-pump", "", "Fuel Pump" },
                    { "globe-americas", "globe-americas", "", "earth-americas", "", "Globe Americas" },
                    { "heart-pulse", "heart-pulse", "", "heart-pulse", "", "Heart Pulse" },
                    { "house-heart", "house-heart", "", "house-circle-check", "", "House Heart" },
                    { "house-lock", "house-lock", "", "house-lock", "", "House Lock" },
                    { "lightbulb", "lightbulb", "", "lightbulb", "", "Lightbulb" },
                    { "music-player", "music-player", "", "music", "", "Music Player" },
                    { "p-circle", "p-circle", "", "square-parking", "", "P Circle" },
                    { "phone", "phone", "", "mobile-screen", "", "Phone" },
                    { "piggy-bank", "piggy-bank", "", "piggy-bank", "", "Piggy Bank" },
                    { "router", "router", "", "wifi", "", "Router" },
                    { "shop", "shop", "", "shop", "", "Shop" },
                    { "taxi-front", "taxi-front", "", "taxi", "", "Taxi Front" },
                    { "telephone", "telephone", "", "phone", "", "Telephone" }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Categorias",
                columns: new[] { "Id", "AplicaDespesa", "AplicaReceita", "Ativa", "CategoriaPaiId", "CreationDate", "IconId", "Nome", "Ordem", "Version" },
                values: new object[,]
                {
                    { "academia              ", true, false, true, null, null, "heart-pulse", "Academia", 34, null },
                    { "assinatura            ", true, false, true, null, null, "cloud", "Assinatura", 22, null },
                    { "balanco               ", false, true, true, null, null, "currency-dollar", "Balanço", 2, null },
                    { "beleza                ", true, false, true, null, null, "shop", "Beleza", 53, null },
                    { "bonus                 ", false, true, true, null, null, "cash-coin", "Bônus", 1, null },
                    { "brinquedo             ", true, false, true, null, null, "shop", "Brinquedo", 52, null },
                    { "carro                 ", true, false, true, null, null, "car-front", "Carro", 56, null },
                    { "casa                  ", true, false, true, null, null, "house-heart", "Casa", 10, null },
                    { "celular               ", true, false, true, null, null, "phone", "Celular", 19, null },
                    { "combustivel           ", true, false, true, null, null, "fuel-pump", "Combustível", 57, null },
                    { "compra                ", true, false, true, null, null, "bag", "Compra", 38, null },
                    { "contabilidade         ", true, false, true, null, null, "briefcase", "Contabilidade", 25, null },
                    { "diversos              ", true, false, true, null, null, "bookmarks", "Diversos", 67, null },
                    { "dominio               ", true, false, true, null, null, "globe-americas", "Domínio", 24, null },
                    { "educacao              ", true, false, true, null, null, "backpack", "Educação", 26, null },
                    { "emprestimo            ", true, true, true, null, null, "cash", "Empréstimo", 7, null },
                    { "estacionamento        ", true, false, true, null, null, "p-circle", "Estacionamento", 58, null },
                    { "farmacia              ", true, false, true, null, null, "shop", "Farmácia", 35, null },
                    { "imposto               ", true, false, true, null, null, "coin", "Imposto", 3, null },
                    { "juros                 ", true, false, true, null, null, "currency-dollar", "Juros", 5, null },
                    { "lanche                ", true, false, true, null, null, "shop", "Lanche", 44, null },
                    { "lavajato              ", true, false, true, null, null, "car-front", "Lavajato", 60, null },
                    { "lazer                 ", true, false, true, null, null, "emoji-sunglasses", "Lazer", 64, null },
                    { "leite-de-formula      ", true, false, true, null, null, "cart4", "Leite de Fórmula", 40, null },
                    { "livro                 ", true, false, true, null, null, "book", "Livro", 27, null },
                    { "mercado               ", true, false, true, null, null, "cart4", "Mercado", 39, null },
                    { "multa                 ", true, false, true, null, null, "currency-dollar", "Multa", 4, null },
                    { "outros                ", true, false, true, null, null, "bookmark", "Outros", 68, null },
                    { "padaria               ", true, false, true, null, null, "shop", "Padaria", 43, null },
                    { "pedagio               ", true, false, true, null, null, "car-front", "Pedágio", 59, null },
                    { "perfume               ", true, false, true, null, null, "flower1", "Perfume", 66, null },
                    { "pet                   ", true, false, true, null, null, "shop", "Pet", 49, null },
                    { "presente              ", true, false, true, null, null, "shop", "Presente", 51, null },
                    { "profissional          ", true, false, true, null, null, "briefcase", "Profissional", 23, null },
                    { "refeicao              ", true, false, true, null, null, "egg-fried", "Refeição", 41, null },
                    { "reserva               ", true, false, true, null, null, "piggy-bank", "Reserva", 9, null },
                    { "restaurante           ", true, false, true, null, null, "shop", "Restaurante", 42, null },
                    { "roupa                 ", true, false, true, null, null, "shop", "Roupa", 50, null },
                    { "salario               ", false, true, true, null, null, "cash-coin", "Salário", 0, null },
                    { "saude                 ", true, false, true, null, null, "heart-pulse", "Saúde", 28, null },
                    { "seguro                ", true, false, true, null, null, "house-lock", "Seguro", 8, null },
                    { "storage               ", true, false, true, null, null, "cloud-arrow-up", "Storage", 21, null },
                    { "stream                ", true, false, true, null, null, "music-player", "Stream", 20, null },
                    { "taxa                  ", true, false, true, null, null, "currency-dollar", "Taxa", 6, null },
                    { "transporte            ", true, false, true, null, null, "bus-front", "Transporte", 61, null },
                    { "agua                  ", true, false, true, "casa                  ", null, "droplet", "Água", 14, null },
                    { "barbeiro              ", true, false, true, "beleza                ", null, "shop", "Barbeiro", 55, null },
                    { "cafe                  ", true, false, true, "lanche                ", null, "shop", "Café", 47, null },
                    { "cinema                ", true, false, true, "lazer                 ", null, "film", "Cinema", 65, null },
                    { "dentista              ", true, false, true, "saude                 ", null, "heart-pulse", "Dentista", 32, null },
                    { "gas                   ", true, false, true, "casa                  ", null, "fire", "Gás", 16, null },
                    { "hamburger             ", true, false, true, "lanche                ", null, "shop", "Hamburger", 45, null },
                    { "internet              ", true, false, true, "casa                  ", null, "router", "Internet", 18, null },
                    { "luz                   ", true, false, true, "casa                  ", null, "lightbulb", "Luz", 15, null },
                    { "medicamento           ", true, false, true, "saude                 ", null, "capsule", "Medicamento", 36, null },
                    { "medico                ", true, false, true, "saude                 ", null, "heart-pulse", "Médico", 31, null },
                    { "moradia               ", true, false, true, "casa                  ", null, "house-heart", "Moradia", 11, null },
                    { "passagem              ", true, false, true, "transporte            ", null, "bus-front", "Passagem", 62, null },
                    { "pizza                 ", true, false, true, "lanche                ", null, "shop", "Pizza", 46, null },
                    { "plano-de-saude        ", true, false, true, "saude                 ", null, "heart-pulse", "Plano de Saúde", 29, null },
                    { "plano-odontologico    ", true, false, true, "saude                 ", null, "heart-pulse", "Plano Odontológico", 30, null },
                    { "pscicologo            ", true, false, true, "saude                 ", null, "heart-pulse", "Pscicólogo", 33, null },
                    { "salao-de-beleza       ", true, false, true, "beleza                ", null, "shop", "Salão de Beleza", 54, null },
                    { "sorvete               ", true, false, true, "lanche                ", null, "shop", "Sorvete", 48, null },
                    { "suplemento            ", true, false, true, "saude                 ", null, "capsule", "Suplemento", 37, null },
                    { "taxi                  ", true, false, true, "transporte            ", null, "taxi-front", "Taxi", 63, null },
                    { "telefone              ", true, false, true, "casa                  ", null, "telephone", "Telefone", 17, null },
                    { "aluguel               ", true, false, true, "moradia               ", null, "house-heart", "Aluguel", 12, null },
                    { "condominio            ", true, false, true, "moradia               ", null, "building", "Condomínio", 13, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_CategoriaPaiId",
                schema: "dbo",
                table: "Categorias",
                column: "CategoriaPaiId");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_IconId",
                schema: "dbo",
                table: "Categorias",
                column: "IconId");

            migrationBuilder.CreateIndex(
                name: "IX_Financas_CategoriaId",
                schema: "dbo",
                table: "Financas",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Financas_TransacaoId",
                schema: "dbo",
                table: "Financas",
                column: "TransacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Lancamentos_ContaId",
                schema: "dbo",
                table: "Lancamentos",
                column: "ContaId");

            migrationBuilder.CreateIndex(
                name: "IX_Lancamentos_TransacaoId",
                schema: "dbo",
                table: "Lancamentos",
                column: "TransacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Previsoes_CategoriaId_Mes",
                schema: "dbo",
                table: "Previsoes",
                columns: new[] { "CategoriaId", "Mes" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recorrencias_CategoriaId",
                schema: "dbo",
                table: "Recorrencias",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Recorrencias_ContaId",
                schema: "dbo",
                table: "Recorrencias",
                column: "ContaId");

            migrationBuilder.CreateIndex(
                name: "IX_Transacoes_RecorrenciaId",
                schema: "dbo",
                table: "Transacoes",
                column: "RecorrenciaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Apuracoes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Financas",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Lancamentos",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Previsoes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Transacoes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Recorrencias",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Categorias",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Contas",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Icons",
                schema: "dbo");
        }
    }
}
