namespace ErrorProducingResourceServer.Infrastructure.Kestrel;

/// <summary>
/// Provides extension methods for string manipulation related to validation and property path formatting.
/// </summary>
/// <remarks>This static class includes methods for converting strings to camel case and for transforming
/// dot-separated property paths into JSON Pointer format using camel case. These utilities are commonly used when
/// working with JSON serialization or validation scenarios that require consistent property naming
/// conventions.</remarks>
internal static class ValidationExtentions
{

    /// <summary>
    /// Converts the first character or group of leading uppercase characters in the specified string to lowercase,
    /// producing a camel case representation.
    /// </summary>
    /// <remarks>This method is typically used to convert PascalCase identifiers to camelCase. Only the
    /// initial contiguous sequence of uppercase characters is affected; the remainder of the string is left
    /// unchanged.</remarks>
    /// <param name="str">The string to convert to camel case. If the string is null or empty, the original value is returned.</param>
    /// <returns>A new string with the first character or group of leading uppercase characters converted to lowercase. Returns
    /// the original string if it is null, empty, or does not start with an uppercase letter.</returns>
    internal static string ToCamelCase(this string str)
    {
        if (string.IsNullOrEmpty(str) || !char.IsUpper(str[0]))
            return str;
        char[] chars = str.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (i == 1 && !char.IsUpper(chars[i]))
                break;
            bool hasNext = (i + 1 < chars.Length);
            if (i > 0 && hasNext && !char.IsUpper(chars[i + 1]))
                break;
            chars[i] = char.ToLowerInvariant(chars[i]);
        }
        return new string(chars);
    }

    /// <summary>
    /// Converts a dot-separated property path to a JSON Pointer string using camel case for each segment.
    /// </summary>
    /// <remarks>This method transforms property paths such as "Address.City" or "Items[0].Name" into JSON
    /// Pointer format (e.g., "/address/city" or "/items/0/name"). Each segment is converted to camel case to match
    /// typical JSON naming conventions.</remarks>
    /// <param name="propertyName">The dot-separated property path to convert. May include array indices in square brackets (e.g.,
    /// "Items[0].Name"). If null or empty, represents the root.</param>
    /// <returns>A JSON Pointer string representing the specified property path, with each segment in camel case. Returns "/" if
    /// <paramref name="propertyName"/> is null or empty.</returns>
    internal static string ToJsonPointer(this string propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
            return "/";

        var segments = propertyName
            .Replace("[", ".")
            .Replace("]", "")
            .Split('.')
            .Select(s => s.ToCamelCase());

        return "/" + string.Join("/", segments);
    }
}


