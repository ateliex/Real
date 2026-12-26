using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;
using Real.Infrastructure;
using Real.Models;

namespace Real.Data;

public static partial class SeedData
{
    public static void Execute(ModelBuilder modelBuilder)
    {
        SeedIcons(modelBuilder);
        SeedCategorias(modelBuilder);
        SeedContas(modelBuilder);
    }

    public static void SeedIcons(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "shop", Name = "Shop", FaClass = "shop", BiClass = "shop", FaUnicode = "\uf54f", BiUnicode = "\uf543" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "cart4", Name = "Cart Shopping", FaClass = "cart-shopping", BiClass = "cart4", FaUnicode = "\uf07a", BiUnicode = "\uf245" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "cash-coin", Name = "Cash Coin", FaClass = "money-bills", BiClass = "cash-coin", FaUnicode = "\ue1f3", BiUnicode = "\uf246" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "currency-dollar", Name = "Currency Dollar", FaClass = "dollar-sign", BiClass = "currency-dollar", FaUnicode = "\u0024", BiUnicode = "\uf636" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "coin", Name = "Coin", FaClass = "coins", BiClass = "coin", FaUnicode = "\uf51e", BiUnicode = "\uf634" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "cash", Name = "Cash", FaClass = "money-bill", BiClass = "cash", FaUnicode = "\uf0d6", BiUnicode = "\uf247" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "house-lock", Name = "House Lock", FaClass = "house-lock", BiClass = "house-lock", FaUnicode = "\ue510", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "piggy-bank", Name = "Piggy Bank", FaClass = "piggy-bank", BiClass = "piggy-bank", FaUnicode = "\uf4d3", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "house-heart", Name = "House Heart", FaClass = "house-circle-check", BiClass = "house-heart", FaUnicode = "\ue509", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "building", Name = "Building", FaClass = "building", BiClass = "building", FaUnicode = "\uf1ad", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "droplet", Name = "Droplet", FaClass = "droplet", BiClass = "droplet", FaUnicode = "\uf043", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "lightbulb", Name = "Lightbulb", FaClass = "lightbulb", BiClass = "lightbulb", FaUnicode = "\uf0eb", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "fire", Name = "Fire", FaClass = "fire", BiClass = "fire", FaUnicode = "\uf06d", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "telephone", Name = "Telephone", FaClass = "phone", BiClass = "telephone", FaUnicode = "\uf095", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "router", Name = "Router", FaClass = "wifi", BiClass = "router", FaUnicode = "\uf1eb", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "capsule", Name = "Capsule", FaClass = "capsules", BiClass = "capsule", FaUnicode = "\uf46b", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "taxi-front", Name = "Taxi Front", FaClass = "taxi", BiClass = "taxi-front", FaUnicode = "\uf1ba", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "film", Name = "Film", FaClass = "film", BiClass = "film", FaUnicode = "\uf008", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "phone", Name = "Phone", FaClass = "mobile-screen", BiClass = "phone", FaUnicode = "\uf3cf", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "music-player", Name = "Music Player", FaClass = "music", BiClass = "music-player", FaUnicode = "\uf001", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "cloud-arrow-up", Name = "Cloud Arrow Up", FaClass = "cloud-arrow-up", BiClass = "cloud-arrow-up", FaUnicode = "\uf0ee", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "cloud", Name = "Cloud", FaClass = "cloud", BiClass = "cloud", FaUnicode = "\uf0c2", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "briefcase", Name = "Briefcase", FaClass = "briefcase", BiClass = "briefcase", FaUnicode = "\uf0b1", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "globe-americas", Name = "Globe Americas", FaClass = "earth-americas", BiClass = "globe-americas", FaUnicode = "\uf57d", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "backpack", Name = "Backpack", FaClass = "graduation-cap", BiClass = "backpack", FaUnicode = "\uf19d", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "book", Name = "Book", FaClass = "book", BiClass = "book", FaUnicode = "\uf02d", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "heart-pulse", Name = "Heart Pulse", FaClass = "heart-pulse", BiClass = "heart-pulse", FaUnicode = "\uf21e", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "bag", Name = "Bag", FaClass = "bag-shopping", BiClass = "bag", FaUnicode = "\uf290", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "egg-fried", Name = "Egg Fied", FaClass = "utensils", BiClass = "egg-fried", FaUnicode = "\uf2e7", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "car-front", Name = "Car Front", FaClass = "car", BiClass = "car-front", FaUnicode = "\uf1b9", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "fuel-pump", Name = "Fuel Pump", FaClass = "gas-pump", BiClass = "fuel-pump", FaUnicode = "\uf52f", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "p-circle", Name = "P Circle", FaClass = "square-parking", BiClass = "p-circle", FaUnicode = "\uf540", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "bus-front", Name = "Bus Front", FaClass = "bus", BiClass = "bus-front", FaUnicode = "\uf207", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "emoji-sunglasses", Name = "Emoji Sunglasses", FaClass = "champagne-glasses", BiClass = "emoji-sunglasses", FaUnicode = "\uf79f", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "flower1", Name = "Flower1", FaClass = "spray-can-sparkles", BiClass = "flower1", FaUnicode = "\uf5d0", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "bookmarks", Name = "Bookmarks", FaClass = "book-bookmark", BiClass = "bookmarks", FaUnicode = "\ue0bb", BiUnicode = "" });
        modelBuilder.Entity<Icon>().HasData(new Icon { Id = "bookmark", Name = "Bookmark", FaClass = "bookmark", BiClass = "bookmark", FaUnicode = "\uf02e", BiUnicode = "" });
    }

    public static void SeedCategorias(ModelBuilder modelBuilder)
    {
        var ordem = 0;

        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = true, AplicaDespesa = false, Ordem = ordem++, Ativa = true, Id = "salario               ", Nome = "Salário", IconId = "cash-coin" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = true, AplicaDespesa = false, Ordem = ordem++, Ativa = true, Id = "bonus                 ", Nome = "Bônus", IconId = "cash-coin" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = true, AplicaDespesa = false, Ordem = ordem++, Ativa = true, Id = "balanco               ", Nome = "Balanço", IconId = "currency-dollar" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "imposto               ", Nome = "Imposto", IconId = "coin" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "multa                 ", Nome = "Multa", IconId = "currency-dollar" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "juros                 ", Nome = "Juros", IconId = "currency-dollar" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "taxa                  ", Nome = "Taxa", IconId = "currency-dollar" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = true, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "emprestimo            ", Nome = "Empréstimo", IconId = "cash" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "seguro                ", Nome = "Seguro", IconId = "house-lock" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "reserva               ", Nome = "Reserva", IconId = "piggy-bank" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "casa                  ", Nome = "Casa", IconId = "house-heart" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "moradia               ", Nome = "Moradia", CategoriaPaiId = "casa                  ", IconId = "house-heart" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "aluguel               ", Nome = "Aluguel", CategoriaPaiId = "moradia               ", IconId = "house-heart" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "condominio            ", Nome = "Condomínio", CategoriaPaiId = "moradia               ", IconId = "building" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "agua                  ", Nome = "Água", CategoriaPaiId = "casa                  ", IconId = "droplet" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "luz                   ", Nome = "Luz", CategoriaPaiId = "casa                  ", IconId = "lightbulb" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "gas                   ", Nome = "Gás", CategoriaPaiId = "casa                  ", IconId = "fire" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "telefone              ", Nome = "Telefone", CategoriaPaiId = "casa                  ", IconId = "telephone" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "internet              ", Nome = "Internet", CategoriaPaiId = "casa                  ", IconId = "router" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "celular               ", Nome = "Celular", IconId = "phone" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "stream                ", Nome = "Stream", IconId = "music-player" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "storage               ", Nome = "Storage", IconId = "cloud-arrow-up" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "assinatura            ", Nome = "Assinatura", IconId = "cloud" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "profissional          ", Nome = "Profissional", IconId = "briefcase" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "dominio               ", Nome = "Domínio", IconId = "globe-americas" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "contabilidade         ", Nome = "Contabilidade", IconId = "briefcase" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "educacao              ", Nome = "Educação", IconId = "backpack" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "livro                 ", Nome = "Livro", IconId = "book" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "saude                 ", Nome = "Saúde", IconId = "heart-pulse" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "plano-de-saude        ", Nome = "Plano de Saúde", CategoriaPaiId = "saude                 ", IconId = "heart-pulse" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "plano-odontologico    ", Nome = "Plano Odontológico", CategoriaPaiId = "saude                 ", IconId = "heart-pulse" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "medico                ", Nome = "Médico", CategoriaPaiId = "saude                 ", IconId = "heart-pulse" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "dentista              ", Nome = "Dentista", CategoriaPaiId = "saude                 ", IconId = "heart-pulse" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "pscicologo            ", Nome = "Pscicólogo", CategoriaPaiId = "saude                 ", IconId = "heart-pulse" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "academia              ", Nome = "Academia", IconId = "heart-pulse" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "farmacia              ", Nome = "Farmácia", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "medicamento           ", Nome = "Medicamento", CategoriaPaiId = "saude                 ", IconId = "capsule" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "suplemento            ", Nome = "Suplemento", CategoriaPaiId = "saude                 ", IconId = "capsule" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "compra                ", Nome = "Compra", IconId = "bag" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "mercado               ", Nome = "Mercado", IconId = "cart4" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "leite-de-formula      ", Nome = "Leite de Fórmula", IconId = "cart4" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "refeicao              ", Nome = "Refeição", IconId = "egg-fried" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "restaurante           ", Nome = "Restaurante", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "padaria               ", Nome = "Padaria", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "lanche                ", Nome = "Lanche", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "hamburger             ", Nome = "Hamburger", CategoriaPaiId = "lanche                ", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "pizza                 ", Nome = "Pizza", CategoriaPaiId = "lanche                ", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "cafe                  ", Nome = "Café", CategoriaPaiId = "lanche                ", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "sorvete               ", Nome = "Sorvete", CategoriaPaiId = "lanche                ", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "pet                   ", Nome = "Pet", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "roupa                 ", Nome = "Roupa", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "presente              ", Nome = "Presente", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "brinquedo             ", Nome = "Brinquedo", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "beleza                ", Nome = "Beleza", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "salao-de-beleza       ", Nome = "Salão de Beleza", CategoriaPaiId = "beleza                ", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "barbeiro              ", Nome = "Barbeiro", CategoriaPaiId = "beleza                ", IconId = "shop" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "carro                 ", Nome = "Carro", IconId = "car-front" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "combustivel           ", Nome = "Combustível", IconId = "fuel-pump" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "estacionamento        ", Nome = "Estacionamento", IconId = "p-circle" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "pedagio               ", Nome = "Pedágio", IconId = "car-front" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "lavajato              ", Nome = "Lavajato", IconId = "car-front" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "transporte            ", Nome = "Transporte", IconId = "bus-front" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "passagem              ", Nome = "Passagem", CategoriaPaiId = "transporte            ", IconId = "bus-front" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "taxi                  ", Nome = "Taxi", CategoriaPaiId = "transporte            ", IconId = "taxi-front" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "lazer                 ", Nome = "Lazer", IconId = "emoji-sunglasses" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "cinema                ", Nome = "Cinema", CategoriaPaiId = "lazer                 ", IconId = "film" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "perfume               ", Nome = "Perfume", IconId = "flower1" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "diversos              ", Nome = "Diversos", IconId = "bookmarks" });
        modelBuilder.Entity<Categoria>().HasData(new Categoria { AplicaReceita = false, AplicaDespesa = true, Ordem = ordem++, Ativa = true, Id = "outros                ", Nome = "Outros", IconId = "bookmark" });
    }

    public static void SeedContas(ModelBuilder modelBuilder)
    {
        var ordem = 0;

        int t = 0, r = 0;

        t = 1; r = 0;

        ordem = 0;

        var conta_Carteira = new Conta { Id = NewId(t, r++), Ordem = ordem++, Ativa = true, TipoContaId = TipoContaEnum.ContaDebito, Nome = "Carteira" };

        modelBuilder.Entity<Conta>().HasData(conta_Carteira);
    }

    public static DbContextOptionsBuilder UseSeedData(this DbContextOptionsBuilder optionsBuilder, SeedMode seedMode)
    {
        return optionsBuilder.UseSeeding((context, seed) =>
        {
            var db = (RealDbContext)context;

            if (db.Transacoes.Any())
            {
                return;
            }

            if (seedMode == SeedMode.Cenario1)
            {
                SeedCenario1(db);
            }
            else
            {
                SeedCenario2(db);
            }

            // As descrições são preenchidas com espaços só para alinhar o arquivo do cenário.
            foreach (var entry in db.ChangeTracker.Entries())
            {
                if (entry.Metadata.FindProperty("Descricao") is not null
                    && entry.Property("Descricao").CurrentValue is string descricao)
                {
                    entry.Property("Descricao").CurrentValue = descricao.TrimEnd();
                }
            }

            db.SaveChanges();

            LogDivergencias(db);
        });
    }

    // Dados fictícios. Partem do mês em que o banco é criado, para a demonstração abrir com o mês atual preenchido.
    private static void SeedCenario1(RealDbContext db)
    {
        var mesAtual = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
        var mesAnterior = mesAtual.AddMonths(-1);
        var mesSeguinte = mesAtual.AddMonths(1);

        var salario = db.Categorias.Single(x => x.Nome == "Salário");
        var casa = db.Categorias.Single(x => x.Nome == "Casa");
        var padaria = db.Categorias.Single(x => x.Nome == "Padaria");
        var lazer = db.Categorias.Single(x => x.Nome == "Lazer");
        var stream = db.Categorias.Single(x => x.Nome == "Stream");
        var restaurante = db.Categorias.Single(x => x.Nome == "Restaurante");

        var carteira = db.Contas.Single(x => x.Nome == "Carteira");
        var empresa = new Conta { Id = NewId(1, 1), Ordem = 1, Ativa = true, TipoContaId = TipoContaEnum.ContaCreditoAReceber, Nome = "Empresa" };
        var cartao = new Conta { Id = NewId(1, 2), Ordem = 2, Ativa = true, TipoContaId = TipoContaEnum.ContaCreditoAPagar, Nome = "Cartão" };

        db.Contas.AddRange(empresa, cartao);

        db.Transacoes.AddRange(
            NewTransacao("Pão", mesAnterior.AddDays(4),
                [NewFinanca("Pão francês", padaria, mesAnterior, -90)],
                [NewLancamento(carteira, mesAnterior.AddDays(4), -90)]),

            // Passa da previsão do mês.
            NewTransacao("Festa", mesAnterior.AddDays(11),
                [NewFinanca("Ingresso", lazer, mesAnterior, -130)],
                [NewLancamento(carteira, mesAnterior.AddDays(11), -130)]),

            // Dois itens em duas parcelas: cada parcela é rateada entre as categorias.
            NewTransacao("Loja", mesAnterior.AddDays(19),
                [
                    NewFinanca("Panela", casa, mesAnterior, -112),
                    NewFinanca("Café", padaria, mesAnterior, -48)
                ],
                [
                    NewLancamento(cartao, mesAtual.AddDays(9), -80, "Loja 1/2"),
                    NewLancamento(cartao, mesSeguinte.AddDays(9), -80, "Loja 2/2")
                ]),

            NewTransacao("Geladeira", mesAnterior.AddDays(20),
                [NewFinanca("Geladeira", casa, mesAnterior, -300)],
                [
                    NewLancamento(cartao, mesAtual.AddDays(9), -100, "Geladeira 1/3"),
                    NewLancamento(cartao, mesSeguinte.AddDays(9), -100, "Geladeira 2/3"),
                    NewLancamento(cartao, mesSeguinte.AddMonths(1).AddDays(9), -100, "Geladeira 3/3")
                ]),

            NewTransacao("Mercado", mesAtual.AddDays(2),
                [
                    NewFinanca("Bolo", padaria, mesAtual, -20),
                    NewFinanca("Vassoura", casa, mesAtual, -30)
                ],
                [NewLancamento(carteira, mesAtual.AddDays(2), -50)]),

            NewTransacao("Salário", mesAtual.AddDays(4),
                [NewFinanca("Salário", salario, mesAtual, 1000)],
                [NewLancamento(empresa, mesAtual.AddDays(4), 1000)]),

            // Um pagamento só, por dois meses: em competência, cada mês fica com a sua parte.
            NewTransacao("Filmes, 2 meses", mesAtual.AddDays(6),
                [
                    NewFinanca("Filmes", stream, mesAtual, -30),
                    NewFinanca("Filmes", stream, mesSeguinte, -30)
                ],
                [NewLancamento(carteira, mesAtual.AddDays(6), -60)]),

            // Pago com duas contas: parte na hora, parte na próxima fatura.
            NewTransacao("Jantar", mesAtual.AddDays(7),
                [NewFinanca("Jantar", restaurante, mesAtual, -100)],
                [
                    NewLancamento(carteira, mesAtual.AddDays(7), -40),
                    NewLancamento(cartao, mesSeguinte.AddDays(9), -60)
                ]),

            // Só muda o dinheiro de conta, por isso não tem finança.
            NewTransacao("Pagamento da fatura", mesAtual.AddDays(9),
                [],
                [
                    NewLancamento(carteira, mesAtual.AddDays(9), -180),
                    NewLancamento(cartao, mesAtual.AddDays(9), 180)
                ]));

        db.Previsoes.AddRange(
            NewPrevisao(mesAnterior, padaria, -120),
            NewPrevisao(mesAnterior, lazer, -100),
            NewPrevisao(mesAtual, salario, 1500),
            NewPrevisao(mesAtual, padaria, -120),
            NewPrevisao(mesAtual, casa, -250));
    }

    // Dados do usuário, no SeedData.Cenarios.cs. Sem esse arquivo, a chamada não faz nada.
    static partial void SeedCenario2(RealDbContext db);

    // Só avisa: o que não fecha entra como está, para ser corrigido no arquivo do cenário.
    private static void LogDivergencias(RealDbContext db)
    {
        var logger = db.GetService<ILoggerFactory>().CreateLogger(typeof(SeedData));

        foreach (var divergencia in new ConferenciaService().ConferirTransacoes(db.Transacoes.Local))
        {
            logger.LogWarning("A transação '{Descricao}' não fecha: {Motivo}.", divergencia.Transacao.Descricao, divergencia.Motivo);
        }
    }

    private static Transacao NewTransacao(string descricao, DateOnly data, Financa[] financas, Lancamento[] lancamentos)
    {
        return new Transacao { Descricao = descricao, Data = data, Financas = financas, Lancamentos = lancamentos };
    }

    private static Financa NewFinanca(string descricao, Categoria categoria, DateOnly competencia, decimal valor)
    {
        return new Financa { Descricao = descricao, CategoriaId = categoria.Id!, Competencia = competencia, TipoFinancaId = categoria.ObtemTipoFinanca(valor), Valor = valor };
    }

    private static Lancamento NewLancamento(Conta conta, DateOnly data, decimal valor, string? descricao = null)
    {
        return new Lancamento { ContaId = conta.Id, Data = data, Valor = valor, Descricao = descricao };
    }

    private static Previsao NewPrevisao(DateOnly mes, Categoria categoria, decimal valor)
    {
        return new Previsao { Mes = mes, CategoriaId = categoria.Id!, TipoFinancaId = categoria.ObtemTipoFinanca(valor), Valor = valor };
    }

    private static Guid NewId(int t, int r)
    {
        return new Guid($"{t:00000000}-0000-4000-8000-{r:000000000000}");
    }
}
