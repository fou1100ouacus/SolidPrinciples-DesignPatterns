namespace CommandPattern.Core.Commands;

internal class CommandInvoker
{
    private readonly Queue<ICommand> _commands = new();

    public void AddCommand(ICommand command) => _commands.Enqueue(command);

    public void ExecuteCommands()
    {
        while (_commands.Count > 0)
        {
            _commands.Peek().Execute();
            _commands.Dequeue();
        }
    }
}
