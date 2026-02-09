namespace NamespaceLab4;

public class FileMove : ConnectedHandler
{
    public FileMove()
    {
        CommandStr = "file move";
    }

    public override void Execute(string[] args)
    {
        AssertConnection();
        AssertArgsValid(args.Length == 2);

        string srcPath = args[0];
        string destPath = args[1];

        File.Move(srcPath, destPath);
    }
}