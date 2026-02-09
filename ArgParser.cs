namespace NamespaceLab4;

public class ArgParser
{
    public CommandHandler? Successor { get; set; } = null;

    public void Parse(string input)
    {
        string[] input_parts = input.Split(' ');
        var words = new List<string>();
        foreach (string w in input_parts)
        {
            if (w.Length > 0)
            {
                words.Add(w);
            }
        }

        if (words.Count == 0)
        {
            return;
        }

        string reqCommand = words[0];
        string[] args;
        if (reqCommand == "tree" || reqCommand == "file")
        {
            if (words.Count <= 1)
            {
                throw new ArgumentException("Error: Wrong input");
            }

            reqCommand += " " + words[1];
            args = words.GetRange(2, words.Count - 2).ToArray();
        }
        else
        {
            args = words.GetRange(1, words.Count - 1).ToArray();
        }

        if (Successor != null)
            Successor.HandleRequest(reqCommand, args);
    }
}