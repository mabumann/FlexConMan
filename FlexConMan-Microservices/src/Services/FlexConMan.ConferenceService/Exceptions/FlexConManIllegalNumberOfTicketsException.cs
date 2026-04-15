namespace FlexConMan.ConferenceService.Exceptions;

[Serializable]
public class FlexConManIllegalNumberOfTicketsException : Exception
{
    public FlexConManIllegalNumberOfTicketsException()
    {
    }

    public FlexConManIllegalNumberOfTicketsException(string? message) : base(message)
    {
    }

    public FlexConManIllegalNumberOfTicketsException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
