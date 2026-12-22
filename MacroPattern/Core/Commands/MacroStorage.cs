namespace MacroPattern.Core.Commands;

public sealed class MacroStorage
{
    public static MacroStorage Instance { get; } = new();
    private readonly List<Macro> macros = [];
    private MacroStorage() { }

    public Macro CreateMacro(IEnumerable<ICommand> commands)
    {
        ArgumentNullException.ThrowIfNull(commands);
        var macro = new Macro(macros.Count + 1, commands);
        macros.Add(macro);
        return macro;
    }

    public IReadOnlyList<Macro> GetMacros() => macros.AsReadOnly();
    public Macro GetMacro(int id) => macros.FirstOrDefault(m => m.Id == id)
        ?? throw new InvalidOperationException($"Macro #{id} was not found.");
}
