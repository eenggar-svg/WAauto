using System.Runtime.InteropServices;

namespace WAuto
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			// Untuk menangani error yang bikin aplikasi langsung tutup (Silent Crash)
			Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
			AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowError((Exception)e.ExceptionObject);
			Application.ThreadException += (s, e) => ShowError(e.Exception);

			ApplicationConfiguration.Initialize();
			try
			{
				Application.Run(new Form1());
			}
			catch (Exception ex)
			{
				ShowError(ex);
			}
		}

		static void ShowError(Exception ex)
		{
			MessageBox.Show($"Aplikasi Error Fatal!\n\nPesan: {ex.Message}\n\nLokasi: {ex.StackTrace}",
				"Error Startup", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}
}