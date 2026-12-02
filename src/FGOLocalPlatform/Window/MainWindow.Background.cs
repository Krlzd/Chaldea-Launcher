using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace FGOLocalPlatform;

public partial class MainWindow
{
	private void ApplyLocalBrandingAssets()
	{
		string iconPath = Path.Combine(AppContext.BaseDirectory, "LocalAssets", "FGOAC-Arcade.ico");
		if (!File.Exists(iconPath))
		{
			return;
		}
		BitmapImage icon = new BitmapImage();
		icon.BeginInit();
		icon.CacheOption = BitmapCacheOption.OnLoad;
		icon.UriSource = new Uri(iconPath, UriKind.Absolute);
		icon.EndInit();
		Icon = icon;
		HeaderBrandImage.Source = icon;
	}

	private void StartBackgroundVideo()
	{
		string videoPath = Path.Combine(AppContext.BaseDirectory, "FGOAC_Background.mp4");
		if (!File.Exists(videoPath))
		{
			AppendServerControlLog("The optional launcher background video is missing; using the solid background: " + videoPath);
			return;
		}
		LauncherBackgroundVideo.Source = new Uri(videoPath, UriKind.Absolute);
		LauncherBackgroundVideo.Play();
	}

	private void LauncherBackgroundVideo_OnMediaEnded(object sender, RoutedEventArgs e)
	{
		LauncherBackgroundVideo.Position = TimeSpan.Zero;
		LauncherBackgroundVideo.Play();
	}

	private void LauncherBackgroundVideo_OnMediaFailed(object sender, ExceptionRoutedEventArgs e)
	{
		LauncherBackgroundVideo.Stop();
		AppendServerControlLog("The launcher background video could not be played: " + e.ErrorException.Message);
	}
}
