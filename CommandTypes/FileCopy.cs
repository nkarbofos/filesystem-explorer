namespace NamespaceLab4;

public class FileCopy : ConnectedHandler
{
    public FileCopy()
    {
        CommandStr = "file copy";
    }

    public override void Execute(string[] args)
    {
        AssertConnection();
        AssertArgsValid(args.Length == 2);

        string srcPath = args[0];
        string destPath = args[1];

        File.Copy(srcPath, destPath);
    }
}