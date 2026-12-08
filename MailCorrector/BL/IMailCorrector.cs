using MailCorrector.Models;

namespace MailCorrector.BL;

public interface IMailCorrector
{
    void CorrectMail(MailModel mail);
}