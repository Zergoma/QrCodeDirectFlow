using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using QRCoder;


namespace QrCodeDirectFlow.MVVM.ViewModels;

public partial class GenerateQrCodeViewModel : ObservableObject
{
    public event Action<byte[]?>? QrCodeDataChanged;

    [ObservableProperty]
    public partial string Text { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial byte[] PngBytes { get; set; } = [];

    [ObservableProperty]
    public partial bool IsDataProvided { get; set; } = false;

    [ObservableProperty]
    public partial bool IsQrCodeGenerated { get; set; } = false;

    partial void OnTextChanged(String value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            IsDataProvided = false;
        }
        else
        {
            IsDataProvided = true;
        }
        IsQrCodeGenerated = false;
    }


    [RelayCommand]
    public async Task GenerateQrCode()
    {
        if (string.IsNullOrWhiteSpace(Text))
            return;

        using QRCodeGenerator qrGenerator = new();
        using QRCodeData qrCodeData = 
            qrGenerator.CreateQrCode(
                Text,
                QRCodeGenerator.ECCLevel.Q);

        using PngByteQRCode qrCode = new(qrCodeData);

        PngBytes = qrCode.GetGraphic(20);
    }


    

    partial void OnPngBytesChanged(byte[] value)
    {
        if(value.LongLength == 0)
        {
            IsQrCodeGenerated = false;
        }
        else
        {
            IsQrCodeGenerated = true;
            QrCodeDataChanged?.Invoke(value);
        }
    }


    [RelayCommand]
    public async Task SaveQrCode()
    {
        string fileName =
        DateTime.Now.ToString("yyyy_MM_dd-HH-mm-ss") + ".png";

        using MemoryStream stream = new(PngBytes);

        FileSaverResult result =
            await FileSaver.Default.SaveAsync(
                fileName,
                stream,
                CancellationToken.None);

        if (result.IsSuccessful)
        {
            // Enforce file extension to png
            string finalPath = result.FilePath;

            if (!string.IsNullOrEmpty(finalPath) &&
                !finalPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            {
                File.Move(finalPath, finalPath + ".png");
            }
        }
    }

    [RelayCommand]
    private async Task OpenRepo()
    {
        await Launcher.OpenAsync("https://github.com/Zergoma/QrCodeDirectFlow");
    }
}
