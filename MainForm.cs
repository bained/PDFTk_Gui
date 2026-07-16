/*
 * Created by SharpDevelop.
 * User: nedik
 * Date: 24.06.2024
 * Time: 20:06
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.IO;

namespace PDFTk_Gui
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		// Helpers
		// ================================
        public static String getColumnNameFromIndex(int column)
        {
            column--;
            String col = Convert.ToString((char)('A' + (column % 26)));
            while (column >= 26)
            {
                column = (column / 26) - 1;
                col = Convert.ToString((char)('A' + (column % 26))) + col;
            }
            return col;
        }

        public static String[] letterArr(int num)
        {
            string[] lArr = new String[num];
            for (int x = 1; x <= num; x++)
            {
                lArr[x-1] = getColumnNameFromIndex(x);
            }
            return lArr;
        }
        
        // Get the path to pdftk.exe located in the same directory as the application
        private string PdftkPath
        {
            get { return System.IO.Path.Combine(Application.StartupPath, "pdftk.exe"); }
        }

        // Get the total page count of a PDF file using pdftk
        private string GetPdfPageCount(string filePath)
        {
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.CreateNoWindow = true;
                startInfo.UseShellExecute = false;
                startInfo.RedirectStandardOutput = true;
                startInfo.FileName = PdftkPath;
                startInfo.Arguments = filePath + " dump_data";
                
                using (Process exeProcess = Process.Start(startInfo))
                {
                    string output = exeProcess.StandardOutput.ReadToEnd();
                    exeProcess.WaitForExit();
                    
                    // Parse "NumberOfPages: X" from the output
                    foreach (string line in output.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None))
                    {
                        if (line.StartsWith("NumberOfPages:"))
                        {
                            return line.Substring("NumberOfPages:".Length).Trim();
                        }
                    }
                }
            }
            catch
            {
                // pdftk not available or error - leave empty
            }
            return "";
        }
        
	    public void LaunchCommandLineApp()
	    {
	    	if (this.textBox2.Text == "")
	    	{
	    		MessageBox.Show("No command to run. Click 'Generate' first to generate a command.", "No Command", MessageBoxButtons.OK, MessageBoxIcon.Warning);
	    		return;
	    	}

	    	string tmp_cmd = this.textBox2.Text;
	    	string args = tmp_cmd.Replace("pdftk ", "");

	        // Use ProcessStartInfo class
	        ProcessStartInfo startInfo = new ProcessStartInfo();
	        startInfo.CreateNoWindow = false;
	        startInfo.UseShellExecute = false;
	        startInfo.FileName = PdftkPath;
	        startInfo.WindowStyle = ProcessWindowStyle.Hidden;
	        startInfo.Arguments = args;
	
	        try
	        {
	            // Start the process with the info we specified.
	            // Call WaitForExit and then the using statement will close.
	            using (Process exeProcess = Process.Start(startInfo))
	            {
	                exeProcess.WaitForExit();
	                
	                if (exeProcess.ExitCode == 0)
	                {
	                	MessageBox.Show("Operation completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
	                }
	                else
	                {
	                	MessageBox.Show("pdftk finished with exit code: " + exeProcess.ExitCode + "\nCheck the command for errors.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
	                }
	            }
	        }
	        catch (Exception ex)
	        {
	             MessageBox.Show("Failed to run pdftk.exe:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
	        }
	    }
		// End Helpers
		// ================================
        
        // Button Generate - builds a single pdftk command for all files in the list
        // For each file:
        //   - If Pages Range is empty -> include all pages (handle + rotation suffix)
        //   - If Pages Range is set -> include only those pages with rotation
		void ButtonGenerateClick(object sender, EventArgs e)
		{
			if (listView1.Items.Count == 0)
			{
				MessageBox.Show("Please add at least one PDF file to the list.", "Missing Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (String.IsNullOrEmpty(textBox1.Text))
			{
				MessageBox.Show("Please select an output PDF file.", "Missing Output File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			
			string[] labels = letterArr(listView1.Items.Count);
			int x = 0;

			// Build handle assignments: A="file1.pdf" B="file2.pdf"
			string[] handleAssignments = new String[listView1.Items.Count];
			// Build cat parts for each file
			string[] catParts = new String[listView1.Items.Count];
			
			foreach (ListViewItem item in listView1.Items)
			{
				string filePath = item.SubItems[0].Text;
				string degr = item.SubItems[1].Text;
				string pagesRange = item.SubItems[3].Text.Trim();
				int degr_int = Int32.Parse(degr);
				
				// Determine rotation suffix
				string rotSuffix = "";
				if (degr_int == 90)
					rotSuffix = "east";
				else if (degr_int == 180)
					rotSuffix = "south";
				else if (degr_int == 270)
					rotSuffix = "west";
				
				handleAssignments[x] = labels[x] + "=\"" + filePath + "\"";
				
				if (string.IsNullOrEmpty(pagesRange))
				{
					// No pages range -> include all pages with optional rotation
					catParts[x] = labels[x] + rotSuffix;
				}
				else
				{
					// Has pages range -> include only specified pages with rotation
					string[] parts = pagesRange.Split(',');
					List<string> rangedPages = new List<string>();
					foreach (string part in parts)
					{
						string trimmed = part.Trim();
						if (trimmed.Length > 0)
						{
							rangedPages.Add(labels[x] + trimmed + rotSuffix);
						}
					}
					catParts[x] = string.Join(" ", rangedPages);
				}
				
				x++;
			}

			string command = "pdftk " + string.Join(" ", handleAssignments)
			               + " cat " + string.Join(" ", catParts)
			               + " output \"" + textBox1.Text + "\"";

			textBox2.Text = command;
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			textBox2.Text = "";
            DialogResult dr = this.openFileDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                foreach (String file in openFileDialog1.FileNames)
                {
                    try
                    {
                        ListViewItem item = listView1.Items.Add(file);
                        item.SubItems.Add("0");         // SubItems[1] = Rotate
                        
                        // Get page count via pdftk in hidden mode
                        string pageCount = GetPdfPageCount(file);
                        item.SubItems.Add(pageCount);   // SubItems[2] = Pages (total)
                        
                        item.SubItems.Add("");          // SubItems[3] = Pages Range
                    }
                    catch (Exception ex)
                    {
                        // Could not load the image - probably related to Windows file system permissions.
                        MessageBox.Show("Cannot display the pdf file: " + file.Substring(file.LastIndexOf('\\'))
                            + ". You may not have permission to read the file, or " +
                            "it may be corrupt.\n\nReported error: " + ex.Message);
                    }
                }
            }			
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			textBox2.Text = "";
            if (listView1.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in listView1.SelectedItems)
                {
                    listView1.Items.Remove(item);
                }
            }			
		}
		
		void Button4Click(object sender, EventArgs e)
		{
		   textBox2.Text = "";
           SaveFileDialog saveFileDialog1 = new SaveFileDialog();
           saveFileDialog1.Filter = "PDF File|*.pdf";
           saveFileDialog1.Title = "Save an PDF File";
           saveFileDialog1.ShowDialog();

           if (saveFileDialog1.FileName != "")
           {
               textBox1.Text = saveFileDialog1.FileName;
           }			
		}
		
		void Button3Click(object sender, EventArgs e)
		{
			textBox2.Text = "";
            if (listView1.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in listView1.SelectedItems)
                {
                    string degr = item.SubItems[1].Text;
                    //MessageBox.Show(degr);
                    if (degr == "0")
                    {
                        item.SubItems[1].Text = "90";
                    }
                    else if (degr == "270")
                    {
                        item.SubItems[1].Text = "0";
                    }
                    else
                    {
                        int numVal = Int32.Parse(degr) + 90;
                        item.SubItems[1].Text = numVal.ToString();
                    }
                }
            }			
		}
		
		void Button6Click(object sender, EventArgs e)
		{
			LaunchCommandLineApp();
		}
		
		// Set Pages Range for selected file
		void Button7Click(object sender, EventArgs e)
		{
			if (listView1.SelectedItems.Count > 0)
			{
				string pages = textBox3.Text.Trim();
				foreach (ListViewItem item in listView1.SelectedItems)
				{
					item.SubItems[3].Text = pages;
				}
			}
			else
			{
				MessageBox.Show("Please select a file from the list first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}
	}
}