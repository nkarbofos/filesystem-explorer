namespace NamespaceLab4;

public class FileRename : ConnectedHandler
{
    public FileRename()
    {
        CommandStr = "file rename";
    }

    public override void Execute(string[] args)
    {
        AssertConnection();
        AssertArgsValid(args.Length == 2);

        string path = args[0];
        string newName = args[1];

        File.Move(path, Path.GetDirectoryName(path) + "/" + newName);
    }
}