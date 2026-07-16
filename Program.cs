/*
 * Created by SharpDevelop.
 * User: nedik
 * Date: 24.06.2024
 * Time: 20:06
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Windows.Forms;

namespace PDFTk_Gui
{
	/// <summary>
	/// Class with program entry point.
	/// </summary>
	internal sealed class Program
	{

        // ***also dllimport of that function***
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

		/// <summary>
		/// Program entry point.
		/// </summary>
		[STAThread]
		private static void Main(string[] args)
		{
			
        if (Environment.OSVersion.Version.Major >= 6)
            SetProcessDPIAware();

	        Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new MainForm());
		}
		
	}
}
