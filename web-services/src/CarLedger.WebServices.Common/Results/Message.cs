namespace CarLedger.WebServices.Common.Results;

public sealed class Message
{
    public Message(string code, string text)
    {
        Code = code;
        Text = text;
    }

    public string Code { get; }

    public string Text { get; }
}
