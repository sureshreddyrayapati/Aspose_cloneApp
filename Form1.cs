using clonePDF;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace WordPdfConverterApp
{
    public partial class Form1 : Form
    {
        private string selectedFile = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Documents|*.doc;*.docx;*.pdf";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedFile = openFileDialog1.FileName;
                lblSelectedFile.Text = selectedFile;
            }
        }

        private void btnWordToPdf_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFile) ||
                !selectedFile.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Please select a Word file (.docx)");
                return;
            }

            string outputDir = Path.GetDirectoryName(selectedFile);
            RunLibreOffice($"--headless --convert-to pdf \"{selectedFile}\" --outdir \"{outputDir}\"", outputDir);
        }

        
        private void RunLibreOffice(string arguments, string outputDir)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = @"C:\Program Files\LibreOffice\program\soffice.exe", // full path to LibreOffice
                    Arguments = arguments,
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using (Process process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (string.IsNullOrEmpty(error))
                    {
                        MessageBox.Show("Conversion successful!\n\nFile saved in:\n" + outputDir);
                        // open the folder automatically
                        Process.Start("explorer.exe", outputDir);
                    }
                    else
                    {
                        MessageBox.Show($"Output:\n{output}\n\nError:\n{error}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error running LibreOffice: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainFom mainFom = new MainFom();
            mainFom.Show();
            this.Close();
        }
    }
}
