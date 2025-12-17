using System;
using System.Collections.Generic;
using System.IO;

namespace MiniFTP_Server
{
    public class AccountService
    {
        private readonly string storageFile;

        public List<UserAccount> Accounts { get; } = new List<UserAccount>();

        public AccountService(string storageFile = "users.txt")
        {
            this.storageFile = storageFile;
        }

        public void Load()
        {
            Accounts.Clear();
            if (!File.Exists(storageFile)) return;

            foreach (var line in File.ReadAllLines(storageFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                if (parts.Length < 4) continue;
                
                string password = parts[1];
                // Auto-convert plaintext passwords to hashed format
                if (!PasswordHelper.IsPasswordHashed(password))
                {
                    password = PasswordHelper.HashPassword(password);
                }
                
                Accounts.Add(new UserAccount
                {
                    Username = parts[0],
                    Password = password,
                    RootPath = parts[2],
                    Permission = parts[3]
                });
            }
        }

        public void Save()
        {
            using (var sw = new StreamWriter(storageFile))
            {
                foreach (var a in Accounts)
                {
                    sw.WriteLine($"{a.Username}|{a.Password}|{a.RootPath}|{a.Permission}");
                }
            }
        }

        public UserAccount? FindByCredentials(string username, string password)
        {
            foreach (var a in Accounts)
            {
                if (string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase) &&
                    PasswordHelper.VerifyPassword(password, a.Password))
                    return a;
            }
            return null;
        }
    }
}
