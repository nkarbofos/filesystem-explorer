namespace NamespaceLab4;

public class Connect : CommandHandler
{
    public Connect()
    {
        CommandStr = "connect";
    }

    public override void Execute(string[] args)
    {
        AssertArgsValid(args.Length == 3 && args[1] == "-m");

        string path = args[0];
        string mode = args[2];

        if (mode == "local")
        {
            GlobalVariables.FileSys = path;
            Directory.SetCurrentDirectory(path);
        }
        else
        {
            throw new ArgumentException("Error: Mode is incorrect");
        }
    }
}