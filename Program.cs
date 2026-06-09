using System;
using System.Diagnostics;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using Ambient.Backend.Nodes;
using Ambient.Frontend.WindowsHybrid.Application;
using Ambient.Frontend.WindowsHybrid.Input;

namespace DesktopTerrarium;

public static class Program
{
	[STAThread]
	public static void Main()
	{
		ApplicationConfiguration.Initialize();

		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);

		var app = new AmbientApplication();
		var flowers = new Plant
		{
			MoveSpeed = 100f,
		};
		var bitmap = new BitmapImage();
		bitmap.BeginInit();

		const string path = @"C:\Users\miles\Downloads\flowers.png";
		bitmap.UriSource = new Uri(path, UriKind.Absolute);
		bitmap.CacheOption = BitmapCacheOption.OnLoad;
		bitmap.EndInit();
		bitmap.Freeze();

		flowers.Transform.Position = ScreenInformation.GetMousePosition();
		flowers.Transform.Scale = new(2f, 1f);
		flowers.Graphics.Image.Source = bitmap;

		var monitor = FrameRateMonitor.StartNew(1.0);
		monitor.Tick += (s, e) => Debug.Print($"FPS: {e.FramesPerSecond:F2}");

		app.World.Nodes.Add(flowers);
		app.World.Nodes.Add(monitor);
		app.Run();
	}
}
