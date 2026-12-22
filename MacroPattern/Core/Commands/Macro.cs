namespace MacroPattern.Core.Commands;

// A macro is itself a command containing an ordered sequence of commands.
public sealed class Macro : ICommand
{
    public int Id { get; }
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;
    public IReadOnlyList<ICommand> Commands { get; }
    public string Description => $"Macro #{Id}";

    internal Macro(int id, IEnumerable<ICommand> commands)
    {
        Id = id;
        Commands = Array.AsReadOnly(commands.ToArray());
        if (Commands.Count == 0 || Commands.Any(command => command is null))
            throw new ArgumentException("A macro requires at least one non-null command.", nameof(commands));
    }

    public void Execute(Shop shop)
    {
        foreach (var command in Commands)
            command.Execute(shop);
    }
}
