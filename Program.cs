using System;
using System.Windows.Forms;

namespace SecurityAppLR3
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new UI.MainForm());
		}
	}
}
