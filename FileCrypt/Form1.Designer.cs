namespace FileCrypt
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabEncrypt = new System.Windows.Forms.TabPage();
            this.tabFolderLock = new System.Windows.Forms.TabPage();
            
            // --- Encrypt Tab ---
            this.lblFile = new System.Windows.Forms.Label();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.btnBrowseFile = new System.Windows.Forms.Button();
            this.lblPass1 = new System.Windows.Forms.Label();
            this.txtPass1 = new System.Windows.Forms.TextBox();
            this.btnEncrypt = new System.Windows.Forms.Button();
            this.btnDecrypt = new System.Windows.Forms.Button();

            // --- Lock Tab ---
            this.lblFolder = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowseFolder = new System.Windows.Forms.Button();
            this.btnBrowseLockFile = new System.Windows.Forms.Button(); // NEW
            this.lblPass2 = new System.Windows.Forms.Label();
            this.txtPass2 = new System.Windows.Forms.TextBox();
            this.btnLock = new System.Windows.Forms.Button();
            this.btnUnlock = new System.Windows.Forms.Button();

            this.tabControl1.SuspendLayout();
            this.tabEncrypt.SuspendLayout();
            this.tabFolderLock.SuspendLayout();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabEncrypt);
            this.tabControl1.Controls.Add(this.tabFolderLock);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(520, 320);

            // tabEncrypt
            this.tabEncrypt.Controls.Add(this.btnDecrypt);
            this.tabEncrypt.Controls.Add(this.btnEncrypt);
            this.tabEncrypt.Controls.Add(this.txtPass1);
            this.tabEncrypt.Controls.Add(this.lblPass1);
            this.tabEncrypt.Controls.Add(this.btnBrowseFile);
            this.tabEncrypt.Controls.Add(this.txtFile);
            this.tabEncrypt.Controls.Add(this.lblFile);
            this.tabEncrypt.Text = "Encryption (Hide Data)";
            this.tabEncrypt.UseVisualStyleBackColor = true;

            // Encrypt Controls
            this.lblFile.AutoSize = true; this.lblFile.Location = new System.Drawing.Point(20, 20); this.lblFile.Text = "Select File:";
            this.txtFile.Location = new System.Drawing.Point(20, 45); this.txtFile.Size = new System.Drawing.Size(350, 27); this.txtFile.ReadOnly = true;
            this.btnBrowseFile.Location = new System.Drawing.Point(380, 43); this.btnBrowseFile.Size = new System.Drawing.Size(50, 30); this.btnBrowseFile.Text = "..."; 
            this.btnBrowseFile.Click += new System.EventHandler(this.btnBrowseFile_Click);

            this.lblPass1.AutoSize = true; this.lblPass1.Location = new System.Drawing.Point(20, 90); this.lblPass1.Text = "Password:";
            this.txtPass1.Location = new System.Drawing.Point(20, 115); this.txtPass1.Size = new System.Drawing.Size(200, 27); this.txtPass1.PasswordChar = '*';

            this.btnEncrypt.Location = new System.Drawing.Point(20, 170); this.btnEncrypt.Size = new System.Drawing.Size(120, 40); this.btnEncrypt.Text = "Encrypt";
            this.btnEncrypt.Click += new System.EventHandler(this.btnEncrypt_Click);
            this.btnDecrypt.Location = new System.Drawing.Point(150, 170); this.btnDecrypt.Size = new System.Drawing.Size(120, 40); this.btnDecrypt.Text = "Decrypt";
            this.btnDecrypt.Click += new System.EventHandler(this.btnDecrypt_Click);

            // tabFolderLock
            this.tabFolderLock.Controls.Add(this.btnUnlock);
            this.tabFolderLock.Controls.Add(this.btnLock);
            this.tabFolderLock.Controls.Add(this.txtPass2);
            this.tabFolderLock.Controls.Add(this.lblPass2);
            this.tabFolderLock.Controls.Add(this.btnBrowseFolder);
            this.tabFolderLock.Controls.Add(this.btnBrowseLockFile);
            this.tabFolderLock.Controls.Add(this.txtFolder);
            this.tabFolderLock.Controls.Add(this.lblFolder);
            this.tabFolderLock.Text = "Lock File/Folder";
            this.tabFolderLock.UseVisualStyleBackColor = true;

            // Lock Controls
            this.lblFolder.AutoSize = true; this.lblFolder.Location = new System.Drawing.Point(20, 20); this.lblFolder.Text = "Select Target:";
            this.txtFolder.Location = new System.Drawing.Point(20, 45); this.txtFolder.Size = new System.Drawing.Size(300, 27); this.txtFolder.ReadOnly = true;
            
            // Browse Folder Button
            this.btnBrowseFolder.Location = new System.Drawing.Point(330, 43); this.btnBrowseFolder.Size = new System.Drawing.Size(80, 30); this.btnBrowseFolder.Text = "Folder...";
            this.btnBrowseFolder.Click += new System.EventHandler(this.btnBrowseFolder_Click);

            // Browse File Button (NEW)
            this.btnBrowseLockFile.Location = new System.Drawing.Point(415, 43); this.btnBrowseLockFile.Size = new System.Drawing.Size(80, 30); this.btnBrowseLockFile.Text = "File...";
            this.btnBrowseLockFile.Click += new System.EventHandler(this.btnBrowseLockFile_Click);

            this.lblPass2.AutoSize = true; this.lblPass2.Location = new System.Drawing.Point(20, 90); this.lblPass2.Text = "Lock Password:";
            this.txtPass2.Location = new System.Drawing.Point(20, 115); this.txtPass2.Size = new System.Drawing.Size(200, 27); this.txtPass2.PasswordChar = '*';

            this.btnLock.Location = new System.Drawing.Point(20, 170); this.btnLock.Size = new System.Drawing.Size(120, 40); this.btnLock.Text = "Lock";
            this.btnLock.Click += new System.EventHandler(this.btnLock_Click);
            this.btnUnlock.Location = new System.Drawing.Point(150, 170); this.btnUnlock.Size = new System.Drawing.Size(120, 40); this.btnUnlock.Text = "Unlock";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 320);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Pro File Protector";
            this.tabControl1.ResumeLayout(false);
            this.tabEncrypt.ResumeLayout(false);
            this.tabEncrypt.PerformLayout();
            this.tabFolderLock.ResumeLayout(false);
            this.tabFolderLock.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabEncrypt;
        private System.Windows.Forms.TabPage tabFolderLock;
        
        // Encrypt Tab
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.Button btnBrowseFile;
        private System.Windows.Forms.Label lblPass1;
        private System.Windows.Forms.TextBox txtPass1;
        private System.Windows.Forms.Button btnEncrypt;
        private System.Windows.Forms.Button btnDecrypt;

        // Lock Tab
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowseFolder;
        private System.Windows.Forms.Button btnBrowseLockFile; // NEW
        private System.Windows.Forms.Label lblPass2;
        private System.Windows.Forms.TextBox txtPass2;
        private System.Windows.Forms.Button btnLock;
        private System.Windows.Forms.Button btnUnlock;
    }
}