using System;
using System.Linq;

namespace TABIBK.Application.Features.Authentication;

public static class PhoneNumber
{
    public static string? NormalizeEgyptianMobile(string? value)
    {
        if (value is null || value.Length > 40)
        {
            return null;
        }

        var number = string.Concat(NormalizeDigits(value)
            .Where(character => !char.IsWhiteSpace(character) && character is not ('-' or '(' or ')')));
        number = number switch
        {
            _ when number.StartsWith("+20", StringComparison.Ordinal) => number[3..],
            _ when number.StartsWith("0020", StringComparison.Ordinal) => number[4..],
            _ when number.StartsWith("20", StringComparison.Ordinal) && number.Length == 12 => number[2..],
            _ => number
        };
        if (number.Length == 11 && number[0] == '0')
        {
            number = number[1..];
        }

        return number.Length == 10 && number[0] == '1' && number.All(char.IsAsciiDigit)
            ? "+20" + number
            : null;
    }

    public static string NormalizeDigits(string value) => string.Concat(value.Select(character => character switch
    {
        >= '٠' and <= '٩' => (char)('0' + character - '٠'),
        >= '۰' and <= '۹' => (char)('0' + character - '۰'),
        _ => character
    }));
}
