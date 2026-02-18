using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public class AesService
{
    // We use a predefined block size for AES (128 bits)
    // and a key size of 256 bits for high security.

    public static void FileEncrypt(string inputFile, string outputFile, string password)
    {
        // 1. Generate a random salt
        byte[] salt = GenerateRandomBytes(16);

        // 2. Derive a key from the password + salt using PBKDF2
        // Iterations (100000) slow down brute-force attacks
        using (var keyDerivation = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
        {
            byte[] key = keyDerivation.GetBytes(32); // 256-bit key
            byte[] iv = GenerateRandomBytes(16);     // 128-bit IV

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;

                // 3. Write Salt and IV to the beginning of the file 
                // (We need these to decrypt later!)
                using (var fsOut = new FileStream(outputFile, FileMode.Create))
                {
                    fsOut.Write(salt, 0, salt.Length);
                    fsOut.Write(iv, 0, iv.Length);

                    using (var cryptoStream = new CryptoStream(fsOut, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    using (var fsIn = new FileStream(inputFile, FileMode.Open))
                    {
                        // 4. Copy the file data through the encryption stream
                        fsIn.CopyTo(cryptoStream);
                    }
                }
            }
        }
    }

    public static void FileDecrypt(string inputFile, string outputFile, string password)
    {
        using (var fsIn = new FileStream(inputFile, FileMode.Open))
        {
            // 1. Read the Salt (first 16 bytes)
            byte[] salt = new byte[16];
            fsIn.Read(salt, 0, salt.Length);

            // 2. Read the IV (next 16 bytes)
            byte[] iv = new byte[16];
            fsIn.Read(iv, 0, iv.Length);

            // 3. Regenerate the key using the password and the extracted salt
            using (var keyDerivation = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] key = keyDerivation.GetBytes(32);

                using (var aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;

                    // 4. Decrypt the rest of the file
                    using (var cryptoStream = new CryptoStream(fsIn, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    using (var fsOut = new FileStream(outputFile, FileMode.Create))
                    {
                        try
                        {
                            cryptoStream.CopyTo(fsOut);
                        }
                        catch (CryptographicException)
                        {
                            throw new Exception("Wrong Password or Corrupted File.");
                        }
                    }
                }
            }
        }
    }

    private static byte[] GenerateRandomBytes(int length)
    {
        byte[] randomBytes = new byte[length];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }
        return randomBytes;
    }
}