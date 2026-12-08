using System.Collections.Generic;
using MailCorrector.Models;
using NUnit.Framework;
using Corrector = MailCorrector.BL.MailCorrector;

namespace MailCorrector.Tests;

public class MailCorrectorTests
{
    private readonly static Dictionary<string, string[]> Includes = new Dictionary<string, string[]>
    {
        ["tbank.ru"] = ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"],
        ["alfa.com"] = ["v.vladislavovich@alfa.com"],
        ["vtb.ru"] = ["a.aleksandrov@vtb.ru"],
    };

    private readonly static Dictionary<string, string[]> Excludes = new Dictionary<string, string[]>
    {
        ["tbank.ru"] = ["i.ivanov@tbank.ru"],
        ["alfa.com"] = ["s.sergeev@alfa.com", "a.andreev@alfa.com"],
    };

    private readonly static string[] SourceArray = ["f.patit@buisness.com", "v.vladislavovich@alfa.com"];

    [Test]
    public void CorrectMail_MatchingDomain_AddsSubstitutionAddress()
    {
        // Arrange
        MailModel mail = new MailModel
        {
            To = ["q.qweshnikov@batut.com", "w.petrov@alfa.com"],
            Copy = ["f.patit@buisness.com"],
        };

        // Act
        Create().CorrectMail(mail);

        // Assert
        Assert.That(mail.Copy, Is.EquivalentTo(SourceArray));
        Assert.That(
            mail.To,
            Is.EqualTo(new[] { "q.qweshnikov@batut.com", "w.petrov@alfa.com" }));
    }

    [Test]
    public void CorrectMail_ExceptionInRecipients_KeepsOriginalCopy()
    {
        // Arrange
        MailModel mail = new MailModel
        {
            To = ["t.kogni@acl.com"],
            Copy = ["i.ivanov@tbank.ru"],
        };

        // Act
        Create().CorrectMail(mail);

        // Assert
        Assert.That(mail.Copy, Is.EqualTo(new[] { "i.ivanov@tbank.ru" }));
    }

    [Test]
    public void CorrectMail_ExceptionInRecipients_RemovesSubstitutionAddresses()
    {
        // Arrange
        MailModel mail = new MailModel
        {
            To = ["t.kogni@acl.com", "i.ivanov@tbank.ru"],
            Copy = ["e.gras@tbank.ru", "t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"],
        };

        // Act
        Create().CorrectMail(mail);

        // Assert
        Assert.That(mail.Copy, Is.EqualTo(new[] { "e.gras@tbank.ru" }));
    }

    [Test]
    public void CorrectMail_NoMatchingDomain_LeavesCopyUnchanged()
    {
        // Arrange
        MailModel mail = new MailModel
        {
            To = ["z.xcy@email.com"],
            Copy = ["p.rivet@email.com"],
        };

        // Act
        Create().CorrectMail(mail);

        // Assert
        Assert.That(mail.Copy, Is.EqualTo(new[] { "p.rivet@email.com" }));
    }

    [Test]
    public void CorrectMail_SubstitutionAlreadyInCopy_DoesNotDuplicateAddress()
    {
        // Arrange
        MailModel mail = new MailModel
        {
            To = ["w.petrov@alfa.com"],
            Copy = ["V.VLADISLAVOVICH@ALFA.COM"],
        };

        // Act
        Create().CorrectMail(mail);

        // Assert
        Assert.That(mail.Copy, Is.EqualTo(new[] { "V.VLADISLAVOVICH@ALFA.COM" }));
    }

    [Test]
    public void CorrectMail_SubstitutionAlreadyInTo_DoesNotAddAddress()
    {
        // Arrange
        MailModel mail = new MailModel
        {
            To = ["w.petrov@alfa.com", "v.vladislavovich@alfa.com"],
            Copy = [],
        };

        // Act
        Create().CorrectMail(mail);

        // Assert
        Assert.That(mail.Copy, Is.Empty);
    }

    [Test]
    public void CorrectMail_MatchingDomainInCopy_AddsSubstitutionAddress()
    {
        // Arrange
        MailModel mail = new MailModel
        {
            To = ["q.qweshnikov@batut.com"],
            Copy = ["w.petrov@alfa.com"],
        };

        // Act
        Create().CorrectMail(mail);

        // Assert
        Assert.That(
            mail.Copy,
            Is.EquivalentTo(new[] { "w.petrov@alfa.com", "v.vladislavovich@alfa.com" }));
    }

    [Test]
    public void CorrectMail_MixedCaseException_SuppressesSubstitution()
    {
        // Arrange
        MailModel mail = new MailModel
        {
            To = ["t.kogni@acl.com"],
            Copy = ["I.IVANOV@TBANK.RU"],
        };

        // Act
        Create().CorrectMail(mail);

        // Assert
        Assert.That(mail.Copy, Is.EqualTo(new[] { "I.IVANOV@TBANK.RU" }));
    }

    private static Corrector Create(
        Dictionary<string, string[]>? includes = null,
        Dictionary<string, string[]>? excludes = null)
    {
        return new Corrector(includes ?? Includes, excludes ?? Excludes);
    }
}
