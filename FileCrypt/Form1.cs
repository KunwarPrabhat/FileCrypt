using System;
using System.Windows.Forms;
using System.IO;

namespace FileCrypt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ================= TAB 1: FILE ENCRYPTION =================

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK) txtFile.Text = ofd.FileName;
            }
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFile.Text) || string.IsNullOrEmpty(txtPass1.Text))
            {
                MessageBox.Show("Please select a file and enter a password.");
                return;
            }

            try
            {
                string outputFile = txtFile.Text + ".encrypted";
                outputFile = GetUniqueFilePath(outputFile); // Handle _1 duplicates

                AesService.FileEncrypt(txtFile.Text, outputFile, txtPass1.Text);
                MessageBox.Show("File Encrypted!\nSaved as: " + Path.GetFileName(outputFile), "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFile.Text) || string.IsNullOrEmpty(txtPass1.Text)) return;

            try
            {
                string inputFile = txtFile.Text;
                string outputFile;

                // FIX: Restore original extension (remove .encrypted)
                if (inputFile.EndsWith(".encrypted"))
                {
                    outputFile = inputFile.Substring(0, inputFile.Length - 10);
                }
                else
                {
                    outputFile = inputFile + ".decrypted";
                }

                // FIX: Handle duplicates (add _1, _2)
                outputFile = GetUniqueFilePath(outputFile);

                AesService.FileDecrypt(inputFile, outputFile, txtPass1.Text);
                MessageBox.Show("File Decrypted!\nSaved as: " + Path.GetFileName(outputFile), "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // Helper to add _1, _2, _3 if file exists
        private string GetUniqueFilePath(string path)
        {
            if (!File.Exists(path)) return path;

            string dir = Path.GetDirectoryName(path);
            string name = Path.GetFileNameWithoutExtension(path);
            string ext = Path.GetExtension(path);
            int count = 1;

            string newPath;
            do
            {
                newPath = Path.Combine(dir, $"{name}_{count}{ext}");
                count++;
            } while (File.Exists(newPath));

            return newPath;
        }

        // ================= TAB 2: LOCKING (FILES & FOLDERS) =================

        // Pick a FOLDER
        private void btnBrowseFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK) txtFolder.Text = fbd.SelectedPath;
            }
        }

        // NEW: Pick a FILE to lock
        private void btnBrowseLockFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK) txtFolder.Text = ofd.FileName;
            }
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFolder.Text) || string.IsNullOrEmpty(txtPass2.Text))
            {
                MessageBox.Show("Please select a File or Folder and set a password.");
                return;
            }

            try
            {
                FolderLockService.LockContent(txtFolder.Text, txtPass2.Text);
                MessageBox.Show("Item Locked!\nAccess will be denied until unlocked.", "Locked");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFolder.Text) || string.IsNullOrEmpty(txtPass2.Text)) return;

            try
            {
                bool success = FolderLockService.UnlockContent(txtFolder.Text, txtPass2.Text);
                if (success)
                    MessageBox.Show("Unlocked successfully!", "Success");
                else
                    MessageBox.Show("Wrong Password! Item remains locked.", "Access Denied");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}