namespace apbd_cw8_s32823.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message = "Resource not found") : base(message)
    {
    }
}