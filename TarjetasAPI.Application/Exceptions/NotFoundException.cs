namespace TarjetasAPI.Application.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string name, object key)
        : base($"{name} con ID '{key}' no fue encontrado.")
    {
    }
}
