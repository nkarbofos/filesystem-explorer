namespace NamespaceLab4;

public abstract class CommandHandler
{
    public string CommandStr { get; init; } = "none";

    public CommandHandler? Successor { get; set; } = null;

    public abstract void Execute(string[] args);

    public void HandleRequest(string reqCommand, string[] args)
    {
        if (reqCommand == CommandStr)
            Execute(args);
        else if (Successor != null)
            Successor.HandleRequest(reqCommand, args);
        else
            throw new ArgumentException("Error: command is incorrect");
    }

    public void AssertArgsValid(bool argsValid)
    {
        if (!argsValid)
        {
            throw new ArgumentException("Error: args are incorrect");
        }
    }
}