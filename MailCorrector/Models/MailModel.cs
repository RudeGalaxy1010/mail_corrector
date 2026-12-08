namespace MailCorrector.Models;

public class MailModel
{
    public string From { get; set; } = string.Empty;
    public string[] To { get; set; } = [];
    public string[] Copy { get; set; } = [];
    public string[] BlindCopy { get; set; } = [];
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}
