namespace NamespaceLab4;

public class FileDelete : ConnectedHandler
{
    public FileDelete()
    {
        CommandStr = "file delete";
    }

    public override void Execute(string[] args)
    {
        AssertConnection();
        AssertArgsValid(args.Length == 1);

        string path = args[0];

        File.Delete(path);
    }
}