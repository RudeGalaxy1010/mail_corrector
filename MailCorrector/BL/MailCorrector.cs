using MailCorrector.Models;

namespace MailCorrector.BL;

public class MailCorrector : IMailCorrector
{
    private readonly Dictionary<string, string[]> _includes;
    private readonly Dictionary<string, string[]> _excludes;

    public MailCorrector(Dictionary<string, string[]> includes, Dictionary<string, string[]> excludes)
    {
        _includes = new Dictionary<string, string[]>(includes, StringComparer.OrdinalIgnoreCase);
        _excludes = new Dictionary<string, string[]>(excludes, StringComparer.OrdinalIgnoreCase);
    }

    public void CorrectMail(MailModel mail)
    {
        HashSet<string> domains = new(StringComparer.OrdinalIgnoreCase);
        bool hasException = false;

        foreach (string receiver in mail.To.Concat(mail.Copy))
        {
            string domain = ParseDomain(receiver);
            domains.Add(domain);

            if (!hasException &&
                _excludes.TryGetValue(domain, out string[]? excludes) &&
                excludes.Contains(receiver, StringComparer.OrdinalIgnoreCase))
            {
                hasException = true;
            }
        }

        HashSet<string> copies = new(mail.Copy, StringComparer.OrdinalIgnoreCase);
        HashSet<string> toAddresses = new(mail.To, StringComparer.OrdinalIgnoreCase);

        if (hasException)
        {
            foreach (string[] addresses in _includes.Values)
            {
                copies.ExceptWith(addresses);
            }
        }
        else
        {
            foreach (string domain in domains)
            {
                if (_includes.TryGetValue(domain, out string[]? addresses))
                {
                    foreach (string address in addresses)
                    {
                        if (!toAddresses.Contains(address))
                        {
                            copies.Add(address);
                        }
                    }
                }
            }
        }

        mail.Copy = copies.ToArray();
    }

    private static string ParseDomain(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new InvalidDataException("Email address cannot be empty");
        }

        int separator = address.IndexOf('@');

        if (separator <= 0 || separator == address.Length - 1)
        {
            throw new InvalidDataException("Email address must contain a non-empty local part and domain");
        }

        return address[(separator + 1)..];
    }
}
