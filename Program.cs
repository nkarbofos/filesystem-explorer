namespace NamespaceLab4;

public class Program
{
    public static void Main(string[] args)
    {
        var argp = new ArgParser();
        var con = new Connect();
        var discon = new Disconnect();
        var gt = new TreeGoto();
        var l = new TreeList();
        var fs = new FileShow();
        var fm = new FileMove();
        var fr = new FileRename();

        argp.Successor = con;
        con.Successor = discon;
        discon.Successor = gt;
        gt.Successor = l;
        l.Successor = fs;
        fs.Successor = fm;
        fm.Successor = fr;

        string[] a = [".", "-m", "local"];
        string[] b = ["TestFolder"];
        string[] c = ["-d", "10"];
        string[] d = ["./test1.txt", "-m", "console"];
        string[] e = ["./test1.txt", "folder1/test1.txt"];
        string[] f = ["./test2.txt", "new_test2.txt"];

        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null || input == "end")
            {
                return;
            }

            argp.Parse(input);
        }
    }
}