namespace NamespaceLab4;

public class TreeList : ConnectedHandler
{
    public TreeList()
    {
        CommandStr = "tree list";
    }

    public override void Execute(string[] args)
    {
        AssertConnection();
        AssertArgsValid(args.Length == 0 || (args.Length == 2 && args[0] == "-d"));

        int depth = 1;
        if (args.Length == 2)
        {
            depth = int.Parse(args[1]);
        }

        OutputCatalog(depth, 1, ".");
    }

    public void OutputCatalog(int depth, int currentDepth, string currentPath)
    {
        if (currentDepth > depth)
        {
            return;
        }

        string[] directories = Directory.GetDirectories(currentPath);
        foreach (string dir in directories)
        {
            Console.WriteLine(new string('|', currentDepth - 1) + "-" + Path.GetFileName(dir));
            OutputCatalog(depth, currentDepth + 1, dir);
        }

        string[] files = Directory.GetFiles(currentPath);
        foreach (string file in files)
        {
            Console.WriteLine(new string('|', currentDepth - 1) + Path.GetFileName(file));
        }
    }
}