using System.Collections;
using System.Collections.Generic;
using System.Linq;
namespace DynamoDBGenerator.Internal;

/// <summary>
///     This is an internal API that supports the source generator and not subject to
///     the same compatibility standards as public APIs. It may be changed or removed without notice in
///     any release. You should only use it directly in your code with extreme caution and knowing that
///     doing so can result in application failures when updating to a new version.
/// </summary>
public sealed class DistinctNames(IEnumerable<KeyValuePair<string, string>> names) : IEnumerable<KeyValuePair<string, string>>
{
#pragma warning disable CS1591
    // Names with the same placeholder are equal, so a dictionary can take them all.
    internal IEnumerable<KeyValuePair<string, string>> WithDuplicates => names;
    public IEnumerator<KeyValuePair<string, string>> GetEnumerator() => names.DistinctBy(static x => x.Key).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
#pragma warning restore CS1591
}
