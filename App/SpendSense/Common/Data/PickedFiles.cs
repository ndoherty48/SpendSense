namespace SpendSense.Common.Data;

/// <summary>
/// Local copies of files the user picked to restore. One can be an unencrypted backup from before ADR 0005, so they
/// are deleted as soon as they've been used, and again at startup in case the app was closed first.
/// </summary>
public static class PickedFiles
{
    /// <summary>Where <c>MauiFileExchange</c> copies a picked file for the app to read.</summary>
    public static string Folder(IFileSystem fileSystem) => Path.Join(fileSystem.CacheDirectory, "imports");

    /// <summary>
    /// Where MAUI's own picker first copies the file on Android, which it never clears. The name is fixed in MAUI
    /// (<c>FileSystemUtils.EssentialsFolderHash</c>); check it still matches when updating MAUI.
    /// </summary>
    static string PickerFolder(IFileSystem fileSystem) => Path.Join(fileSystem.CacheDirectory, "2203693cc04e0be7f4f024d5f9499e13");

    /// <summary>Deletes the picker's copy, once the app has its own.</summary>
    public static void DeletePickerCopies(IFileSystem fileSystem) => TryDelete(() => DeleteFolder(PickerFolder(fileSystem)));

    /// <summary>Deletes every copy. Only call this when nothing is being restored.</summary>
    public static void DeleteAll(IFileSystem fileSystem)
    {
        DeletePickerCopies(fileSystem);
        TryDelete(() => DeleteFolder(Folder(fileSystem)));
    }

    /// <summary>Deletes the app's copy of one picked file, and the files SQLite leaves beside it once it's been opened.</summary>
    public static void Delete(string path)
    {
        foreach (var file in DatabasePaths.WithSidecars(path))
            TryDelete(() => File.Delete(file));
    }

    static void DeleteFolder(string folder)
    {
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
    }

    // A copy that can't be deleted now is retried at the next launch; it mustn't fail a restore or stop the app opening.
    static void TryDelete(Action delete)
    {
        try
        {
            delete();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"[PickedFiles] Couldn't delete a copy: {ex.Message}");
        }
    }
}
