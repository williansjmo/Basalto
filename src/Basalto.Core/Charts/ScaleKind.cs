namespace Basalto.Core.Charts;

/// <summary>
/// Scale family used to map chart values between a data domain and a pixel/DIP range.
/// </summary>
public enum ScaleKind
{
    /// <summary>Continuous linear scale over finite values.</summary>
    Linear,

    /// <summary>Linear scale whose domain is expressed in Unix epoch milliseconds.</summary>
    Time,

    /// <summary>Discrete band scale over an ordered list of category labels.</summary>
    Category,

    /// <summary>Logarithmic scale over strictly positive finite values.</summary>
    Log,
}
