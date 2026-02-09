namespace NamespaceLab4;

public class TreeGoto : ConnectedHandler
{
    public TreeGoto()
    {
        CommandStr = "tree goto";
    }

    public override void Execute(string[] args)
    {
        AssertConnection();
        AssertArgsValid(args.Length == 1);

        string path = args[0];

        Directory.SetCurrentDirectory(path);
    }
}