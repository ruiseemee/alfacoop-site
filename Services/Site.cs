namespace Alfacoop.Web.Services;

/// <summary>As duas "escolas" do site e a respetiva navegação.</summary>
public sealed record School(string Slug, string Name, string Tagline, string Logo, string Suffix, IReadOnlyList<NavGroup> Menu)
{
    public bool IsPro => Slug == "profissional";
    public string Url(string path = "") => path.Length == 0 ? $"/{Slug}" : $"/{Slug}/{path}";
}

public sealed record NavGroup(string Label, string Href, IReadOnlyList<NavLink>? Links = null);
public sealed record NavLink(string Label, string Href, string Note = "");

/// <summary>Página de nível de ensino ou de oferta: liga o endereço à chave do backoffice.</summary>
public sealed record Topic(string Slug, string Key, string Title, string Note = "", string Body = "");

public static class Site
{
    public const string Phone = "253 959 000";
    public const string Email = "info@alfacoop.pt";
    public const string Address = "Avenida Comendador Padre David, 4709-008 Ruílhe";
    public const string Map = "https://maps.app.goo.gl/NPHf3iBcap2tQX7q9";

    public static readonly IReadOnlyList<Topic> Levels =
    [
        new("pre-escolar", "pre_school", "Pré-Escolar", "Dos 3 aos 5 anos", "pre_school"),
        new("1-ciclo", "cycle1", "1º Ciclo", "1º ao 4º ano", "cycle1"),
        new("2-ciclo", "cycle2", "2º Ciclo", "5º e 6º ano", "cycle2"),
        new("3-ciclo", "cycle3", "3º Ciclo", "7º ao 9º ano", "cycle3"),
        new("secundario", "secondary", "Secundário", "10º ao 12º ano", "secondary"),
    ];

    public static readonly IReadOnlyList<Topic> Support =
    [
        new("artistico-musica", "artistic_music_teaching", "Ensino Artístico de Música", "", "music"),
        new("cambridge-english", "cambridge_english", "Cambridge English", "", "cambridge_english"),
        new("erasmus", "erasmus", "Erasmus+", "", "erasmus"),
        new("cidadania-desenvolvimento", "citizenship_development", "Cidadania e Desenvolvimento", "", "psychology_service"),
        new("servico-psicologia-orientacao", "psychology_guidance_service", "Serviço de Psicologia e Orientação", "", "psychology_service"),
        new("centro-apoio-a-aprendizagem", "learning_support_center", "Centro de Apoio à Aprendizagem", "", "learning_center"),
        new("emaei", "emaei", "EMAEI", "", "emaei"),
    ];

    public static readonly IReadOnlyList<Topic> Courses =
    [
        new("desporto", "pro_sports", "Desporto", "Planeia, organiza e dinamiza atividades físicas e desportivas."),
        new("multimedia", "pro_multimedia", "Multimédia", "Concebe e desenvolve sistemas e produtos multimédia."),
        new("qualidade-alimentar", "pro_food_quality", "Qualidade Alimentar", "Realiza análises e ensaios a produtos alimentares."),
    ];

    public static readonly School Colegio = new("colegio", "Colégio Alfacoop", "Ensino privado · Pré-escolar ao Secundário",
        "/logo-colegio.png", "",
    [
        new("O Colégio", "/colegio/o-colegio"),
        new("Educação", "/colegio/educacao",
        [
            .. Levels.Select(l => new NavLink(l.Title, $"/colegio/educacao/{l.Slug}", l.Note)),
            .. Support.Select(l => new NavLink(l.Title, $"/colegio/educacao/{l.Slug}")),
        ]),
        new("Vida Escolar", "/colegio/vida-escolar",
        [
            new("Alimentação", "/colegio/vida-escolar/alimentacao"),
            new("Transportes", "/colegio/vida-escolar/transporte"),
            new("Calendário escolar", "/colegio/vida-escolar/calendario-escolar"),
            new("Uniformes", "/colegio/vida-escolar/uniformes"),
            new("Provas e exames", "/colegio/vida-escolar/provas-exames"),
            new("Atividades extracurriculares", "/colegio/vida-escolar/atividades-complemento-curricular"),
            new("Plano anual de atividades", "/colegio/vida-escolar/plano-anual-actividades"),
        ]),
        new("Educação 5.0", "/colegio/educacao5"),
        new("Música", "/colegio/musica"),
        new("Notícias", "/colegio/noticias-e-eventos"),
    ]);

    public static readonly School Profissional = new("profissional", "Externato Infante D. Henrique", "Ensino profissional gratuito",
        "/logo-profissional.png", "_pro",
    [
        new("O Externato", "/profissional/colegio"),
        new("Cursos", "/profissional/educacao",
        [
            .. Courses.Select(c => new NavLink(c.Title, $"/profissional/educacao/{c.Slug}")),
            new("Cidadania e Desenvolvimento", "/profissional/educacao/cidadania-desenvolvimento"),
            new("Erasmus+", "/profissional/educacao/erasmus"),
        ]),
        new("Vida Escolar", "/profissional/vida-escolar",
        [
            new("Alimentação", "/profissional/vida-escolar/alimentacao"),
            new("Transportes", "/profissional/vida-escolar/transporte"),
            new("Calendário escolar", "/profissional/vida-escolar/calendario-escolar"),
            new("Provas e exames", "/profissional/vida-escolar/provas-exames"),
        ]),
        new("Notícias", "/profissional/noticias-e-eventos"),
    ]);

    public static School For(string? slug) => slug == "profissional" ? Profissional : Colegio;
}
