using Microsoft.Maui.ApplicationModel.DataTransfer;

using SpendSense.Common.Data;

namespace SpendSense.Common.Services;

/// <summary>The share sheet and file picker of the platform.</summary>
public class MauiFileExchange(IShare share, IFilePicker picker, IFileSystem fileSystem) : IFileExchange
{
    public virtual async Task<bool> Share(string path, string title)
    {
        await share.RequestAsync(new ShareFileRequest { Title = title, File = new ShareFile(path) });
        return true;
    }

    public async Task<string?> Pick(string title)
    {
        var file = await picker.PickAsync(new PickOptions { PickerTitle = title });
        if (file is null)
            return null;

        // Pickers can hand back a content URI (Android) or a security-scoped file (iOS): copy it locally.
        var directory = PickedFiles.Folder(fileSystem);
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, Path.GetFileName(file.FileName));
        try
        {
            await using var source = await file.OpenReadAsync();
            await using var target = File.Create(path);
            await source.CopyToAsync(target);
        }
        finally
        {
            PickedFiles.DeletePickerCopies(fileSystem);
        }
        return path;
    }
}
