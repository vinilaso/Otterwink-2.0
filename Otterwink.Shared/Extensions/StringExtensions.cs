using Otterwink.Shared.RegularExpressions;

namespace Otterwink.Shared.Extensions
{
    public static class StringExtensions
    {
        public static string ToSnakeCaseUpper(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return str;

            string snakeCase = RegexHelper.CamelToSnakeCase().Replace(str, "$1_$2");
            return snakeCase.ToUpperInvariant();
        }
    }
}
