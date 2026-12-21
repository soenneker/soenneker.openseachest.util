using System;
using System.Collections.Generic;
using Soenneker.Utils.PooledStringBuilders;
namespace Soenneker.OpenSeaChest.Util;

internal static class ProcessArguments
{
    internal static string Join(IReadOnlyList<string> arguments)
    {
        using var result = new PooledStringBuilder();
        for (int i = 0; i < arguments.Count; i++)
        {
            string argument = arguments[i];
            ArgumentNullException.ThrowIfNull(argument);
            if (argument.Contains('\0'))
                throw new ArgumentException("Process arguments cannot contain null characters.", nameof(arguments));
            if (result.Length != 0)
                result.Append(' ');
            result.Append('"');
            if (argument.AsSpan().IndexOfAny('\\', '"') < 0)
            {
                result.Append(argument);
                result.Append('"');
                continue;
            }
            int backslashes = 0;
            foreach (char character in argument)
            {
                if (character == '\\')
                {
                    backslashes++;
                    continue;
                }
                result.Append('\\', character == '"' ? backslashes * 2 + 1 : backslashes);
                result.Append(character);
                backslashes = 0;
            }
            result.Append('\\', backslashes * 2);
            result.Append('"');
        }
        return result.ToString();
    }
}
