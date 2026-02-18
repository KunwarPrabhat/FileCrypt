using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Security.Cryptography;

namespace FileCrypt
{
    public class FolderLockService
    {
        // ================= LOCKING LOGIC =================
        public static void LockContent(string path, string password)
        {
            bool isFolder = Directory.Exists(path);
            bool isFile = File.Exists(path);

            if (!isFolder && !isFile) throw new Exception("File or Folder not found.");

            try
            {
                // 1. Create a hidden lock file (the "Tag")
                // If it's a folder, put .lock inside. If file, make a separate .lock file.
                string lockFilePath = isFolder
                    ? Path.Combine(path, ".folderlock")
                    : path + ".lock";

                string passwordHash = HashPassword(password);

                // Save the password hash (hidden)
                File.WriteAllText(lockFilePath, passwordHash);
                File.SetAttributes(lockFilePath, FileAttributes.Hidden | FileAttributes.System);

                // 2. Lock permissions
                if (isFolder) SetAccess(path, AccessControlType.Deny);
                else SetAccessFile(path, AccessControlType.Deny);
            }
            catch (Exception ex)
            {
                throw new Exception("Lock Failed: " + ex.Message + "\n(Run App as Administrator!)");
            }
        }

        public static bool UnlockContent(string path, string password)
        {
            bool isFolder = Directory.Exists(path);
            bool isFile = File.Exists(path); // Note: Even if locked, File.Exists often returns true

            try
            {
                // 1. Temporarily Unlock to check password
                if (isFolder) RemoveAccess(path);
                else RemoveAccessFile(path);

                string lockFilePath = isFolder
                    ? Path.Combine(path, ".folderlock")
                    : path + ".lock";

                if (File.Exists(lockFilePath))
                {
                    string storedHash = File.ReadAllText(lockFilePath);
                    if (storedHash != HashPassword(password))
                    {
                        // Wrong Password -> Re-lock immediately
                        if (isFolder) SetAccess(path, AccessControlType.Deny);
                        else SetAccessFile(path, AccessControlType.Deny);
                        return false;
                    }

                    // Correct Password -> Delete lock file and stay unlocked
                    File.SetAttributes(lockFilePath, FileAttributes.Normal);
                    File.Delete(lockFilePath);
                    return true;
                }
                return true; // Was locked but had no password file
            }
            catch (Exception ex)
            {
                throw new Exception("Unlock Failed: " + ex.Message);
            }
        }

        // ================= PERMISSION HELPERS =================
        private static void SetAccess(string path, AccessControlType type)
        {
            DirectoryInfo dInfo = new DirectoryInfo(path);
            DirectorySecurity dSecurity = dInfo.GetAccessControl();
            dSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, type));
            dInfo.SetAccessControl(dSecurity);
        }

        private static void RemoveAccess(string path)
        {
            DirectoryInfo dInfo = new DirectoryInfo(path);
            DirectorySecurity dSecurity = dInfo.GetAccessControl();
            dSecurity.RemoveAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, AccessControlType.Deny));
            dInfo.SetAccessControl(dSecurity);
        }

        private static void SetAccessFile(string path, AccessControlType type)
        {
            FileInfo fInfo = new FileInfo(path);
            FileSecurity fSecurity = fInfo.GetAccessControl();
            fSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, type));
            fInfo.SetAccessControl(fSecurity);
        }

        private static void RemoveAccessFile(string path)
        {
            FileInfo fInfo = new FileInfo(path);
            FileSecurity fSecurity = fInfo.GetAccessControl();
            fSecurity.RemoveAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, AccessControlType.Deny));
            fInfo.SetAccessControl(fSecurity);
        }

        private static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++) builder.Append(bytes[i].ToString("x2"));
                return builder.ToString();
            }
        }
    }
}