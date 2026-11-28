namespace QuickBite.Application.Exceptions;

public sealed class DuplicateEmailException : Exception
{
    public DuplicateEmailException() : base("An account with this email already exists.")
    {
    }
}

public sealed class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() : base("Invalid email or password.")
    {
    }
}
