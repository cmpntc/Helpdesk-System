
using System;
using System.IO;
using System.Security.Cryptography;

class Auth
{
    static string folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "HelpdeskApp"
    );

    static string path = Path.Combine(folder, "users.txt");

    const int HashSize = 32;
    const int Iterations = 100000;

    public static void PrepareUsers()
    {
        Directory.CreateDirectory(folder);

        if (!File.Exists(path))
        {
            string oldPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "data",
                "users.txt"
            );

            if (File.Exists(oldPath))
                File.Copy(oldPath, path);
            else
                File.WriteAllText(path, "");
        }
    }

    public static string GetUserFilePath()
    {
        return path;
    }

    public static bool Check(string username, string password)
    {
        if (!File.Exists(path))
            return false;

        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Trim().Split(':');

            if (parts.Length != 3)
                continue;

            if (!parts[0].Trim().Equals(
                username.Trim(),
                StringComparison.OrdinalIgnoreCase))
                continue;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[1].Trim());
                byte[] storedHash = Convert.FromBase64String(parts[2].Trim());

                byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    HashSize
                );

                if (CryptographicOperations.FixedTimeEquals(
                    storedHash,
                    enteredHash))
                {
                    return true;
                }
            }
            catch
            {
                continue;
            }
        }

        return false;
    }
}
