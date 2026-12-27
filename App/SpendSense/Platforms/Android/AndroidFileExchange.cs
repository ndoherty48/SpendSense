using Android.App;
using Android.Content;

using Microsoft.Maui.ApplicationModel.DataTransfer;

using SpendSense.Common.Services;

namespace SpendSense.Platforms.Android;

/// <summary>
/// Android's share sheet, waiting for the user's choice. MAUI's own share returns as soon as the sheet opens, so a
/// cancelled backup would count as made (ADR 0003 decision 4).
/// </summary>
public sealed class AndroidFileExchange(IShare share, IFilePicker picker, IFileSystem fileSystem) : MauiFileExchange(share, picker, fileSystem)
{
    const int RequestCode = 0x5553;

    /// <summary>The sheet's result can arrive just before the broadcast saying what was chosen.</summary>
    static readonly TimeSpan ChoiceGrace = TimeSpan.FromSeconds(1);

    static TaskCompletionSource<bool>? pending;

    public override async Task<bool> Share(string path, string title)
    {
        var activity = Platform.CurrentActivity ?? throw new InvalidOperationException("The app isn't on screen.");

        var uri = AndroidX.Core.Content.FileProvider.GetUriForFile(activity, $"{activity.PackageName}.exports", new Java.IO.File(path))!;
        var send = new Intent(Intent.ActionSend);
        send.SetType(path.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) ? "text/csv" : "application/zip");
        send.PutExtra(Intent.ExtraStream, uri);
        send.PutExtra(Intent.ExtraTitle, Path.GetFileName(path));
        send.ClipData = ClipData.NewRawUri(Path.GetFileName(path), uri);
        send.AddFlags(ActivityFlags.GrantReadUriPermission);

        // Mutable so the system can add the chosen app; explicit, so only our receiver can get it.
        var chosen = PendingIntent.GetBroadcast(activity, RequestCode, new Intent(activity, typeof(ShareChosenReceiver)),
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Mutable)!;
        var chooser = Intent.CreateChooser(send, title, chosen.IntentSender)!;
        chooser.AddFlags(ActivityFlags.GrantReadUriPermission);

        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        Interlocked.Exchange(ref pending, completion)?.TrySetResult(false);
        activity.StartActivityForResult(chooser, RequestCode);
        return await completion.Task;
    }

    /// <summary>The user picked an app in the sheet.</summary>
    internal static void OnChosen() => pending?.TrySetResult(true);

    /// <summary>The sheet closed (called by <see cref="MainActivity"/>): without a choice, nothing was shared.</summary>
    internal static async void OnActivityResult(int requestCode)
    {
        if (requestCode != RequestCode || pending is not { } closing)
            return;
        await Task.Delay(ChoiceGrace);
        closing.TrySetResult(false);
    }
}

/// <summary>Told by the system which app was picked in the share sheet.</summary>
[BroadcastReceiver(Exported = false)]
public sealed class ShareChosenReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent) => AndroidFileExchange.OnChosen();
}

/// <summary>Lets the chosen app read the exported file; see <c>Resources/xml/export_paths.xml</c>.</summary>
[ContentProvider(["${applicationId}.exports"], Exported = false, GrantUriPermissions = true)]
[MetaData("android.support.FILE_PROVIDER_PATHS", Resource = "@xml/export_paths")]
public sealed class ExportFileProvider : AndroidX.Core.Content.FileProvider;