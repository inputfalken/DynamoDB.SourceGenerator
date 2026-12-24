namespace DynamoDBGenerator.Options;

/// <summary>
/// Specifies how enums are stored and read.
/// </summary>
/// <remarks>
/// With <c>enum OrderStatus { New = 1, Paid = 2 }</c>, the value <c>OrderStatus.Paid</c> is stored like this:
/// <list type="table">
///   <listheader><term>Conversion</term><description>Stored as</description></listheader>
///   <item><term><see cref="Number"/></term><description>The number <c>2</c></description></item>
///   <item><term><see cref="Name"/>, <see cref="CaseInsensitiveName"/></term><description>The string <c>Paid</c></description></item>
///   <item><term><see cref="LowerCaseName"/></term><description>The string <c>paid</c></description></item>
///   <item><term><see cref="UpperCaseName"/></term><description>The string <c>PAID</c></description></item>
/// </list>
/// </remarks>
public enum EnumConversion
{
    /// <summary>
    /// Stores the underlying number, so names can be changed but numbers can not.
    /// </summary>
    Number = 1,

    /// <summary>
    /// Stores the name, such as <c>Paid</c>. Reading is case-sensitive.
    /// </summary>
    Name = 2,

    /// <summary>
    /// Stores the name, such as <c>Paid</c>. Reading ignores case.
    /// </summary>
    CaseInsensitiveName = 3,

    /// <summary>
    /// Stores the name in lower case, such as <c>paid</c>. Reading ignores case.
    /// </summary>
    LowerCaseName = 4,

    /// <summary>
    /// Stores the name in upper case, such as <c>PAID</c>. Reading ignores case.
    /// </summary>
    UpperCaseName = 5
}