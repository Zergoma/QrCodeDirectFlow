using QrCodeDirectFlow.MVVM.ViewModels;

namespace QrCodeDirectFlow.MVVM.Views;

public partial class GenerateQrCodeView : ContentPage
{
	public GenerateQrCodeView(GenerateQrCodeViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        vm.QrCodeDataChanged += Vm_QrCodeDataChanged; 
	}

	private void Vm_QrCodeDataChanged(byte[]? qrcodeData)
	{
        if (qrcodeData is null)
            return;

        // To avoid csWinRT1030 warning 
        if (DeviceInfo.Current.Platform == DevicePlatform.WinUI)
        {
            string path = Path.Combine(FileSystem.CacheDirectory, "qr.png");
            File.WriteAllBytes(path, qrcodeData);

            QrImage.Source = ImageSource.FromFile(path);
            return;
        }

        QrImage.Source = ImageSource.FromStream(() => new MemoryStream(qrcodeData));
    }
}