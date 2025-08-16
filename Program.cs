using DEMO04;
using DEMOCC01;
using dua1C_;
using duan1_cuahangtienloi;
using System.Windows.Controls;

namespace Nhom02_CircleK_DA01
{
	internal static class Program
	{
		/// <summary>
		///  The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			// To customize application configuration such as set high DPI settings or default font,
			// see https://aka.ms/applicationconfiguration.
			ApplicationConfiguration.Initialize();
			Application.Run(new FormHome());
		}
	}
}