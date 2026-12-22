using MacroPattern.Core;

namespace MacroPattern.Core.Commands;

public interface ICommand
{
    string Description { get; }
    void Execute(Shop shop);
}
