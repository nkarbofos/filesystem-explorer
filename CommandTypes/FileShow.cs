namespace NamespaceLab4;

public class FileShow : ConnectedHandler
{
    public FileShow()
    {
        CommandStr = "file show";
    }

    public override void Execute(string[] args)
    {
        AssertConnection();
        AssertArgsValid(args.Length == 1 || (args.Length == 3 && args[1] == "-m"));

        string path = args[0];
        string mode = "console";
        if (args.Length == 3)
        {
            mode = args[2];
        }

        string fileText = File.ReadAllText(path);
        if (mode == "console")
        {
            Console.WriteLine(fileText);
        }
        else
        {
            throw new ArgumentException("Error: Mode is incorrect");
        }
    }
}