namespace EgyptianId;

/// <summary>Gender encoded in digit 13 of the national ID.</summary>
public enum Gender
{
    /// <summary>Not specified. Never produced by the validator; the default value.</summary>
    Unknown = 0,

    /// <summary>Odd digit.</summary>
    Male = 1,

    /// <summary>Even digit.</summary>
    Female = 2
}
