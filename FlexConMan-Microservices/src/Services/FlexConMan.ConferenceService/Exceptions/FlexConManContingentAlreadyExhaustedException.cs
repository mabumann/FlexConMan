namespace FlexConMan.ConferenceService.Exceptions;

[Serializable]
public class FlexConManContingentAlreadyExhaustedException : Exception
{
    public FlexConManContingentAlreadyExhaustedException()
    {
    }

    public FlexConManContingentAlreadyExhaustedException(string? message) : base(message)
    {
    }

    public FlexConManContingentAlreadyExhaustedException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
