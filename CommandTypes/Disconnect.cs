namespace NamespaceLab4;

public class Disconnect : CommandHandler
{
    public Disconnect()
    {
        CommandStr = "disconnect";
    }

    public override void Execute(string[] args)
    {
        AssertArgsValid(args.Length == 0);

        GlobalVariables.FileSys = null;
    }
}