using System.Xml.Linq;

namespace ArchitectureTests;

// ADR-001, regra 5: um servico nao pode referenciar o Domain de outro.
// Le o grafo de ProjectReference dos .csproj, entao funciona mesmo com projetos sem codigo.
public class ServiceBoundaryTests
{
    private static readonly string[] Services = ["Catalogo", "Fila", "Reservas", "Pagamento"];

    [Fact]
    public void Servico_nao_referencia_o_Domain_de_outro_servico()
    {
        var violations = new List<string>();

        foreach (var service in Services)
        {
            var otherDomains = Services
                .Where(s => s != service)
                .Select(s => $"{s}.Domain")
                .ToArray();

            foreach (var project in ProjectsOf(service))
            {
                foreach (var reference in ProjectReferencesOf(project))
                {
                    if (otherDomains.Contains(reference))
                        violations.Add($"{Path.GetFileNameWithoutExtension(project)} -> {reference}");
                }
            }
        }

        Assert.True(violations.Count == 0, "Referencias proibidas:\n" + string.Join("\n", violations));
    }

    [Fact]
    public void Todos_os_servicos_foram_encontrados()
    {
        foreach (var service in Services)
            Assert.NotEmpty(ProjectsOf(service));
    }

    private static IEnumerable<string> ProjectsOf(string service) =>
        Directory.GetFiles(Path.Combine(RepoRoot(), "src", "Services", service), "*.csproj", SearchOption.AllDirectories);

    private static IEnumerable<string> ProjectReferencesOf(string csproj) =>
        XDocument.Load(csproj)
            .Descendants("ProjectReference")
            .Select(e => (string?)e.Attribute("Include") ?? "")
            .Select(path => Path.GetFileNameWithoutExtension(path.Replace('\\', '/')));

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Catraca.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Catraca.slnx nao encontrado.");
    }
}
