namespace PackMan.Control.Commands;

internal abstract class BaseCommand
{
    public abstract Task HandleAsync(string[] commands);
}
