namespace NamespaceLab4;

public abstract class ConnectedHandler : CommandHandler
{
    public void AssertConnection()
    {
        if (GlobalVariables.FileSys == null)
        {
            throw new ArgumentException("Error: no connection");
        }
    }
}