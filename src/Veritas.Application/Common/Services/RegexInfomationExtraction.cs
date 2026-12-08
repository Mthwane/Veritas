using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using Veritas.Application.Common.Interfaces;
using Veritas.Application.Common.Models;
using Veritas.Domain.Entities;
using Veritas.Domain.Enums;

namespace Veritas.Application.Common.Services;



public sealed class RegexInfomationExtraction : IInformationExtractor
{
    private static readonly TimeSpan _Timeout = TimeSpan.FromMilliseconds(250);
    private const RegexOptions _Options = RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase;
    // PhoneNumbers outside this are likelely dates,Ids or noise
    private const int MaxPhoneDigits = 15;
    private const int MinPhoneDigits = 9;
    private static readonly char[] _TrailingPunctuation = ['.', ',', ';', '[', ']', '{', '}', ':', '<', '>', '/', '\'', '|', '(', ')', '>', '<', '"', '/',];

    public static readonly Regex EmailRegex = new
      (@"(?i)\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}\b",
        _Options,
        TimeSpan.FromMilliseconds(250));
    public static readonly Regex UrlRegex = new
        (@"(?i)\b(?:https?://\.|www.|http?://)[\s<>""']+",
         _Options,
         _Timeout
        );

    public static readonly Regex DateRegex = new Regex
         (@"(?i)\b(?:\d{4}[-/]\d{1,2}[-/]\d{1,2}|\d{1,2}[-/.]\d{1,2}[-/.]\d{2,4}|(?:Jan(?:uary)?|Feb(?:ruary)?|Mar(?:ch)?|Apr(?:il)?|May|Jun(?:e)?|Jul(?:y)?|Aug(?:ust)?|Sep(?:tember)?|Oct(?:ober)?|Nov(?:ember)?|Dec(?:ember)?)\s+\d{1,2},?\s+\d{4})\b",
         _Options,
         _Timeout
         );
    private static readonly Regex MoneyRegex = new
        (
        @"(?i)(?:\b(?:R|ZAR|USD|EUR|GBP)\s?\d{1,3}(?:[ ,]\d{3})*(?:[.,]\d{2})?|[$€£]\s?\d{1,3}(?:[ ,]\d{3})*(?:[.,]\d{2})?|\b\d{1,3}(?:[ ,]\d{3})*[.,]\d{2}\s?(?:ZAR|USD|EUR|GBP)\b)",
        _Options,
        _Timeout
        );
    private static readonly Regex InvoiceNumberRegex = new(
        @"(?im)\b(?:invoice\s*(?:number|no\.?|#)|inv\.?\s*#)\s*[:#-]?\s*(?<value>[A-Z0-9][A-Z0-9/-]{2,})",
        _Options,
        _Timeout
        );

    private static readonly Regex ReferenceRegex = new(
        @"(?im)\b(?:reference|ref\.?|order\s*(?:number|no\.?|#)|transaction\s*(?:id|number|no\.?))\s*[:#-]?\s*(?<value>[A-Z0-9][A-Z0-9/-]{2,})",
        _Options,
        _Timeout
        );

    private static readonly Regex LabeledMetadataRegex = new(
        @"(?im)^[ \t]*(?<label>billing address|shipping address|full name|company(?: name)?|organization|organisation|customer(?: name| number)?|supplier(?: name)?|vendor(?: name)?|client(?: name)?|account number|account no\.?|student number|tax number|vat number|date of birth|due date|invoice date|issue date|name|address)\s*[:\-]\s*(?<value>[^\r\n]{2,160})[ \t]*$",
        _Options,
        _Timeout
        );

    private static readonly Regex LabeledAmountRegex = new(
        @"(?im)^\s*(?<label>grand\s*total|total\s*due|amount\s*due|balance\s*due|total\s*payable)\s*[:\-]?\s*(?<value>.*)$",
        _Options,
        _Timeout
        );

    private static readonly Regex PhoneRegex = new(
        @"(?<!\w)(?:\+?\d{1,3}[\s.-]?)?(?:\(?\d{2,4}\)?[\s.-]?)\d{3,4}[\s.-]?\d{3,4}(?!\w)",
        _Options,
        _Timeout
        );

    public IReadOnlyList<ExtractedValue> Extract(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<ExtractedValue>();
        }

        var results = new List<ExtractedValue>();
        //Includes Kind,So email and phone can never collide.
        var seen = new HashSet<string>(StringComparer.Ordinal);

        AddMatches(results, seen, FeildKind.Email, EmailRegex, text, NormalizationForm)






    }
    private static void AddMatches(
        List<ExtractedValue> results,
        HashSet<string> seen,
        FeildKind kind,
        Regex regex,
        string text,
        Func<string, string?> normalise
        )
    {
        try
        {
            foreach (Match match in regex.Matches(text))
            {
                var raw = match.Value.Trim().TrimEnd(_TrailingPunctuation);
                var canonical = normalise(raw);
                //null means matched the pattern but not the kinnd value
                if (canonical is null)
                {
                    continue;
                }
                if (seen.Add($"{kind}:{canonical}"))
                {
                    results.Add(new ExtractedValue(kind, raw, canonical))
                }
            }


        }
        catch (RegexMatchTimeoutException ex)
        {
            //Later add Quarintine insted of skipp
        }
    }
    private static string? NormaliseEmail(string raw) => raw.ToLowerInvariant();
    private static string? NormalisePhone(string raw)
    {
        var sb = new StringBuilder(raw.Length); // count how many chars
        foreach(var ch in raw)
        {
            if (char.IsDigit(ch) || (ch == '+' && sb.Length == 0))
            {
                sb.Append(ch);
            }
        }
        var digits = sb.Length - (sb.Length > 0 && sb[0] == '+' ? 1 : 0);
        return digits is >= MinPhoneDigits and <= MaxPhoneDigits ? sb.ToString() : null;

    }
}





    
