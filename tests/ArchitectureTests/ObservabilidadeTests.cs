namespace ArchitectureTests;

// ADR-001, regra 7: todo servico propaga o contexto de trace.
// Garante que nenhum servico novo fique fora da configuracao comum do BuildingBlocks.
public class ObservabilidadeTests
{
    private static readonly string[] Services = ["Catalogo", "Fila", "Reservas", "Pagamento"];

    [Theory]
    [MemberData(nameof(Servicos))]
    public void Api_do_servico_usa_a_observabilidade_do_BuildingBlocks(string service)
    {
        var apiDir = Path.Combine(Repositorio.Raiz(), "src", "Services", service, $"{service}.Api");

        var csproj = File.ReadAllText(Path.Combine(apiDir, $"{service}.Api.csproj"));
        Assert.Contains("BuildingBlocks.csproj", csproj);

        var program = File.ReadAllText(Path.Combine(apiDir, "Program.cs"));
        Assert.Contains("builder.AddObservabilidade()", program);
    }

    public static TheoryData<string> Servicos() => new(Services);
}
