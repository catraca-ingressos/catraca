namespace ArchitectureTests;

internal static class Repositorio
{
    public static string Raiz()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Catraca.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Catraca.slnx nao encontrado.");
    }
}
