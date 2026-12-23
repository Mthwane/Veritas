using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using Veritas.Application.Common.Interfaces;
using Veritas.Application.Common.Models;
using Veritas.Domain.Entities;
using Veritas.Domain.Enums;

namespace Veritas.Application.Common.Services;



public sealed class RegexInfomationExtractor : IInformationExtractor
{
    
    private const int MaxMatches = 50;
    private static readonly TimeSpan _timeout = TimeSpan.FromMilliseconds(250);
    private const RegexOptions _Options = RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase;
    private static readonly string[] _dateFormats =
        ["yyyy-M-d", "d-M-yyyy", "d-M-yy", "MMMM d yyyy", "MMM d yyyy", "d MMMM yyyy", "d MMM yyyy"];
    // Optional thousands separators (space, comma, dot) and optional 1-2 decimals.
    private const string MoneyNumber = @"(?:\d{1,3}(?:[ ,.]\d{3})+|\d+)(?:[.,]\d{1,2})?(?!\d)";
    private const string Month =
        @"(?:Jan(?:uary)?|Feb(?:ruary)?|Mar(?:ch)?|Apr(?:il)?|May|June?|July?|Aug(?:ust)?|Sep(?:tember)?|Oct(?:ober)?|Nov(?:ember)?|Dec(?:ember)?)";
    // PhoneNumbers outside this are likelely dates,Ids or noise
    //a number with an optional thousand separator,space or commma ,symmbol or dot 
    private static readonly char[] _trailingPunctuation =
        ['.', ',', ';', ':', '!', '?', '[', ']', '{', '}', '<', '>', '(', ')', '/', '\'', '"', '|'];

    public static readonly Regex EmailRegex = new
      (@"\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}\b",
        _Options,
        TimeSpan.FromMilliseconds(250));
    public static readonly Regex UrlRegex = new
        (@"\b(?:https?://|www\.)[^\s<>""']+",
         _Options,
         _timeout
        );

    public static readonly Regex DateRegex = new Regex(
          @"\b(?<currency>R|ZAR|USD|EUR|GBP)[ \t]?(?<number>" + MoneyNumber + ")" +
        @"|(?<currency>[$€£])[ \t]?(?<number>" + MoneyNumber + ")" +
        @"|\b(?<number>" + MoneyNumber + @")[ \t]?(?<currency>ZAR|USD|EUR|GBP)\b",
         _Options,
         _timeout
         );

    private static readonly Regex BareAmountRegex = new (
        @"^(?<number>" + MoneyNumber + ")"
        , _Options
        ,_timeout

        );


    private static readonly Regex MoneyRegex = new
        (
        @"(?i)(?:" +
         @"\b(?<currency>:R|ZAR|USD|EUR|GBP)\s?(?<number>" + MoneyNumber + @")" +
        @"|(?<currency>[$€£]\s?<number>" + MoneyNumber + @")" +
        @"|\b(?<number>" + MoneyNumber + @")\s?(?<currency>ZAR|USD|EUR|GBP)\b" +
        @")",
        _Options,
        _timeout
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
        @"^[ \t]*(?<label>billing address|shipping address|full name|company(?: name)?|organi[sz]ation|customer(?: name| number)?|supplier(?: name)?|vendor(?: name)?|client(?: name)?|account number|account no\.?|student number|tax number|vat number|date of birth|due date|invoice date|issue date|name|address)[ \t]*[:\-][ \t]*(?<value>[^\r\n]{2,160})\r?$",
        _Options,
        _timeout
        );

    private static readonly Regex LabeledAmountRegex = new(
        @"(?im)^\s*(?<label>grand\s*total|total\s*due|amount\s*due|balance\s*due|total\s*payable)\s*[:\-]?\s*(?<value>.*)$",
        _Options,
        _timeout
        );


    private static readonly Regex PhoneRegex = new(
        @"(?<![\w+])(?<!\d[ .-])(?:\+\d(?:[ .()-]{0,2}\d){7,14}|\(?0\d{2}\)?(?:[ .-]?\d){7})(?![ .-]?\d)(?!\w)",
        _Options,
        _timeout
        );

    public IReadOnlyList<ExtractedValue> Extract(string text)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace( text );
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<ExtractedValue>();
        }

        var results = new List<ExtractedValue>();
        //Includes Kind,So email and phone can never collide.
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var claimed = new List<(int Start, int End)>();

        // Order is priority
        AddMatches(results, seen, claimed, FieldKind.Url, UrlRegex, text, NormaliseUrl);
        AddMatches(results, seen, claimed, FieldKind.Email, EmailRegex, text, NormaliseEmail);
        AddLabeledAmounts(results, seen, claimed, text);
        AddMetadata(results, seen, claimed, text);
        AddMatches(results, seen, claimed, FieldKind.Date, DateRegex, text, NormaliseDate);
        AddMoney(results, seen, claimed, text);
        AddMatches(results, seen, claimed, FieldKind.Phone, PhoneRegex, text, NormalisePhone);

        return results;
    }


    private static void AddMatches(
        List<ExtractedValue> results,
        HashSet<string> seen,
        List<(int Start, int End)> claimed,
        FieldKind kind,
        Regex regex,
        string text,
        Func<string, string?> normalise)
    {
        try
        {
            foreach (Match match in regex.Matches(text).Cast<Match>().Take(MaxMatches))
            {
                var raw = match.Value.TrimEnd(_trailingPunctuation);
                var canonical = normalise(raw);
                if (canonical is null || !TryClaim(claimed, match.Index, raw.Length))
                {
                    continue;
                }

                Add(results, seen, new ExtractedValue(kind, raw, canonical));
            }
        }
        catch (RegexMatchTimeoutException)
        {
            // TODO: quarantine instead of skipping.
        }
    }

    private static void AddMoney(
        List<ExtractedValue> results,
        HashSet<string> seen,
        List<(int Start, int End)> claimed,
        string text)
    {
        try
        {
            foreach (Match match in MoneyRegex.Matches(text).Cast<Match>().Take(MaxMatches))
            {
                var canonical = NormaliseMoney(match);
                if (canonical is null || !TryClaim(claimed, match.Index, match.Length))
                {
                    continue;
                }

                Add(results, seen, new ExtractedValue(FieldKind.Amount, match.Value, canonical));
            }
        }
        catch (RegexMatchTimeoutException)
        {
            // TODO: quarantine instead of skipping.
        }

    }


    private static void AddLabeledAmounts(
        List<ExtractedValue> results,
        HashSet<string> seen,
        List<(int Start, int End)> claimed,
        string text)
    {
        try
        {
            foreach (Match match in LabeledAmountRegex.Matches(text).Cast<Match>().Take((MaxMatches)))
            {
                var value = match.Groups["value"];
                var amount = MoneyRegex.Match(value.Value);
                if (!amount.Success)
                {
                    amount = BareAmountRegex.Match(value.Value);

                }

                if (!amount.Success)
                {
                    continue;
                }
                var canonical = NormaliseMoney(amount);
                if (canonical is null || !TryClaim(claimed, value.Index + amount.Index, amount.Length))
                {
                    continue;
                }
                var label = ToLabel(match.Groups["label"].Value);
                    Add(results, seen, new ExtractedValue(FieldKind.Amount, amount.Value, canonical, label));

            }
        }
        catch(RegexMatchTimeoutException)
        {

        }




    }
    private static void AddMetadata(
        List<ExtractedValue> results,
        HashSet<string> seen,
        List<(int Start, int End)> claimed,
        string text)
    {
        try
        {
            foreach (Match match in LabeledMetadataRegex.Matches(text).Cast<Match>().Take(MaxMatches))
            {
                var group = match.Groups["value"];
                var raw = group.Value.Trim();
                if (raw.Length == 0)
                {
                    continue;
                }

                var label = ToLabel(match.Groups["label"].Value);

                // Stop account, VAT etc. numbers also being read as phone numbers.
                if (label.EndsWith("number", StringComparison.Ordinal) ||
                    label.StartsWith("Account no", StringComparison.Ordinal))
                {
                    TryClaim(claimed, group.Index, group.Length);
                }

                var canonical = string.Join(' ', raw.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
                Add(results, seen, new ExtractedValue(FieldKind.Metadata, raw, canonical, label));
            }
        }
        catch (RegexMatchTimeoutException)
                {
            // TODO: quarantine instead of skipping.
                }
            }


    /// <summary>
    /// Adds the item to results unless an equivilent one is already added
    /// Returns true if it was added , false if it was duplicatedor invalid
    /// </summary>
    ///
    private static bool TryClaim(List<(int Start, int End)> claimed , int start ,int length)
    {
        var end = start + length;
        if (claimed.Any(span=> start < span.End && span.Start < end))
        {
            return false;
        }

        claimed.Add((start,end));
        return true;
        }


    private static void Add(List<ExtractedValue> results, HashSet<string> seen, ExtractedValue item)
    {
        ArgumentNullException.ThrowIfNull(results);
        ArgumentNullException.ThrowIfNull(seen);
        ArgumentNullException.ThrowIfNull(item);

        if (!string.IsNullOrWhiteSpace(item.Canonical) &&
           seen.Add($"{item.Kind}\u001f{item.Label}\u001f{item.Canonical}"))
        {
            results.Add(item);
        }
    }


    private static string? NormaliseEmail(string raw) => raw.ToLowerInvariant();
    private static string? NormaliseUrl(string raw)
    {
        var scheme = raw.IndexOf("://", StringComparison.Ordinal);
        var hostStart = scheme < 0 ? 0 : scheme + 3;
        var hostEnd = raw.IndexOfAny(['/', '?', '#'], hostStart);
        return hostEnd < 0
            ? raw.ToLowerInvariant()
            : raw[..hostEnd].ToLowerInvariant() + raw[hostEnd..];
    }
    private static string? NormaliseDate (string raw)
    {
        var cleaned = string.Join(' ', raw.Replace(",", " ").Replace('/', '-').Replace('.', '-')
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        return DateOnly.TryParseExact(cleaned, _dateFormats, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date)
            ? date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            : null;
    }



    private static string? NormalisePhone(string raw)
    {
        var cleaned = raw.StartsWith('+') ? raw.Replace("(0)", "") : null;
        var digits = new string (cleaned.Where(char.IsAsciiDigit).ToArray());
        if (!raw.StartsWith('+'))
        {
            return digits.Length == 10 && digits[0] == '0' ? digits : null;
        }
        var valid = digits.StartsWith("27", StringComparison.Ordinal)
            ? digits.Length == 11
            : digits.Length is >= 8 and <= 15;

        return valid ? "+" + digits : null;
    }


    private static string NormaliseMoney(Match match)
        {
        var currency = MapCurrency(match.Groups["currency"].Value);
        var number = match.Groups["number"].Value.Replace(" ", "");

        // A final separator followed by 1-2 digits is the decimal point.
        var separator = number.LastIndexOfAny(['.', ',']);
        var hasFraction = separator >= 0 && number.Length - separator - 1 is 1 or 2;
        var integer = (hasFraction ? number[..separator] : number).Replace(".", "").Replace(",", "");
        var fraction = hasFraction ? number[(separator + 1)..] : "00";

        if (!decimal.TryParse($"{integer}.{fraction}", NumberStyles.Number,
            CultureInfo.InvariantCulture, out var amount))
            {
            return null;
            }

        var normalised = amount.ToString("0.00", CultureInfo.InvariantCulture);
        return currency is null ? normalised : $"{currency} {normalised}";
        }

    /// <summary>
    /// Turns whatever the regex captured into a standered code
    /// maps symbols to real world currency 
    /// </summary>

    private static string? MapCurrency(string currency) => currency.Trim().ToUpperInvariant() switch
    {
        "R" or "ZAR" => "ZAR",
        "$" or "USD" => "USD",
        "€" or "EUR" => "EUR",
        "£" or "GBP" => "GBP",
        _ => null


    };

    private static string ToLabel(string value)
    {
        var collapsed = string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return collapsed.Length == 0
            ? collapsed
            : char.ToUpperInvariant(collapsed[0]) + collapsed[1..].ToLowerInvariant();
    }

}





    




