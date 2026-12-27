namespace SpendSense.Common.Services;

/// <summary>Hands files to and from the user. Abstracted so pages can be tested without the OS sheets.</summary>
public interface IFileExchange
{
    /// <summary>
    /// Opens the share sheet for a file (Files, iCloud, Drive, email…). False when the user closed it without choosing
    /// where to send the file. Only Android reports that; elsewhere this is always true.
    /// </summary>
    Task<bool> Share(string path, string title);

    /// <summary>
    /// Lets the user pick a file and copies it to a local path, or returns null if they cancelled. The caller deletes
    /// the copy when it's done.
    /// </summary>
    Task<string?> Pick(string title);
}
