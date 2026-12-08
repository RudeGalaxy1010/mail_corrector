using MailCorrector.BL;
using MailCorrector.Models;

namespace MailCorrector;

class Program
{
    private readonly static Dictionary<string, string[]> Includes = new Dictionary<string, string[]>
    {
        { "tbank.ru", ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"] },
        { "alfa.com", ["v.vladislavovich@alfa.com"] },
        { "vtb.ru", ["a.aleksandrov@vtb.ru"] },
    };

    private readonly static Dictionary<string, string[]> Excludes = new Dictionary<string, string[]>
    {
        { "tbank.ru", ["i.ivanov@tbank.ru"] },
        { "alfa.com", ["s.sergeev@alfa.com", "a.andreev@alfa.com"] },
    };

    static void Main(string[] args)
    {
        MailModel mail = new MailModel
        {
            To = ["q.qweshnikov@batut.com", "w.petrov@alfa.com"],
            Copy = ["f.patit@buisness.com"],
        };

        IMailCorrector mailCorrector = new BL.MailCorrector(Includes, Excludes);
        mailCorrector.CorrectMail(mail);

        Console.WriteLine($"To: {FormatAddresses(mail.To)}");
        Console.WriteLine($"Copy: {FormatAddresses(mail.Copy)}");
    }

    private static string FormatAddresses(string[] addresses)
    {
        return addresses.Length switch
        {
            0 => string.Empty,
            1 => addresses[0],
            _ => $"{string.Join("; ", addresses)};",
        };
    }
}