namespace MacroPattern.Core.Commands;

public sealed class CommandInvoker
{
    private readonly List<ICommand> commands = [];
    public void AddCommand(ICommand command) => commands.Add(command ?? throw new ArgumentNullException(nameof(command)));
    public IReadOnlyList<ICommand> GetCommands() => commands.AsReadOnly();
    public void Clear() => commands.Clear();

    public void ExecuteCommands(Shop shop)
    {
        // Apply the batch only after every command succeeds.
        var working = shop.Copy();
        foreach (var command in commands)
            command.Execute(working);
        shop.Apply(working);
        commands.Clear();
    }
}
