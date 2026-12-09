using System;
using System.Windows.Forms;
using Autofac;
using DrivingSchool.Forms;
using DrivingSchool.Infrastructure; 
using PdfSharpCore.Fonts;
using Serilog;

namespace DrivingSchool
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			try
			{
				var container = ContainerConfig.CreateContainer();
				using (var scope = container.BeginLifetimeScope())
				{
					var mainForm = scope.Resolve<MainForm>();
					Application.Run(mainForm);
				}
			}
			catch (Exception ex)
			{
				Log.Fatal(ex, "Критическая ошибка приложения");
				MessageBox.Show($"Ошибка запуска: {ex.Message}", "Ошибка",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				Log.CloseAndFlush();
			}
		}
	}
}