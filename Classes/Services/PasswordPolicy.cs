using System;
using System.Collections.Generic;
using System.Linq;

namespace L_HApparel.Classes
{
    /// <summary>
    /// Central password rules for L&amp;H Apparel.
    /// Used by PasswordChangeForm and UsersForm so every screen enforces the same policy.
    /// </summary>
    public static class PasswordPolicy
    {
        public const int MinLength = 8;
        public const int RecommendedLength = 12;
        public const int MaxLength = 64;

        // Passwords this long are accepted as passphrases without needing symbols/numbers.
        private const int PassphraseLength = 16;

        private static readonly HashSet<string> CommonPasswords = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase)
        {
            "password", "password1", "password123", "passw0rd", "p@ssw0rd", "p@ssword",
            "12345678", "123456789", "1234567890", "11111111", "00000000", "87654321",
            "qwerty123", "qwertyuiop", "qwerty12", "iloveyou", "admin123", "administrator",
            "welcome1", "welcome123", "letmein1", "abc12345", "abcd1234", "changeme",
            "default", "user1234", "test1234", "lhapparel", "lh_apparel", "lhapparel123",
            "cashier123", "owner123", "staff123", "admin1234", "pinka123"
        };

        public static string RequirementsText
        {
            get
            {
                return "Password requirements:\r\n" +
                       "• At least " + MinLength + " characters (" + RecommendedLength + "+ recommended)\r\n" +
                       "• Mix of at least 3: uppercase, lowercase, number, symbol\r\n" +
                       "   (or use a passphrase of " + PassphraseLength + "+ characters)\r\n" +
                       "• Must not contain your username\r\n" +
                       "• No common passwords (e.g. password123)\r\n" +
                       "• No repeated or sequential patterns (aaaa, 1234)\r\n" +
                       "• No spaces at the start or end";
            }
        }

        /// <summary>Returns a list of problems. Empty list means the password is acceptable.</summary>
        public static List<string> Validate(string password, string username = null, string currentPassword = null)
        {
            var errors = new List<string>();

            if (string.IsNullOrEmpty(password))
            {
                errors.Add("Password is required.");
                return errors;
            }

            if (password.Length < MinLength)
                errors.Add("Must be at least " + MinLength + " characters long.");

            if (password.Length > MaxLength)
                errors.Add("Must be no more than " + MaxLength + " characters long.");

            // The login form trims the password, so leading/trailing spaces would lock the user out.
            if (password != password.Trim())
                errors.Add("Must not start or end with a space.");

            if (password.Length < PassphraseLength && CountCharacterClasses(password) < 3)
                errors.Add("Use at least 3 of: uppercase, lowercase, number, symbol (or a " + PassphraseLength + "+ character passphrase).");

            if (!string.IsNullOrWhiteSpace(username) && username.Trim().Length >= 3 &&
                password.IndexOf(username.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                errors.Add("Must not contain your username.");

            if (IsCommonPassword(password))
                errors.Add("This password is too common. Choose something less predictable.");

            if (HasLongRun(password, 3))
                errors.Add("Avoid repeating the same character 3+ times (e.g. aaa, 111).");

            if (HasSequence(password, 4))
                errors.Add("Avoid sequences like 1234 or abcd.");

            if (!string.IsNullOrEmpty(currentPassword) && password == currentPassword)
                errors.Add("New password must be different from the current password.");

            return errors;
        }

        /// <summary>0 = none, 1 = weak, 2 = fair, 3 = good, 4 = strong.</summary>
        public static int GetStrength(string password, string username = null)
        {
            if (string.IsNullOrEmpty(password)) return 0;
            if (password.Length < MinLength) return 1;
            if (IsCommonPassword(password) || HasLongRun(password, 3) || HasSequence(password, 4)) return 1;
            if (!string.IsNullOrWhiteSpace(username) && username.Trim().Length >= 3 &&
                password.IndexOf(username.Trim(), StringComparison.OrdinalIgnoreCase) >= 0) return 1;

            int classes = CountCharacterClasses(password);
            int points = 0;
            if (password.Length >= RecommendedLength) points++;
            if (password.Length >= PassphraseLength) points++;
            if (password.Length >= 20) points++;
            if (password.Length >= 24) points++;
            if (classes >= 3) points++;
            if (classes == 4) points++;

            // 1 = Weak, 2 = Fair, 3 = Good, 4 = Strong
            return Math.Max(1, Math.Min(4, points));
        }

        public static string GetStrengthLabel(int strength)
        {
            string[] labels = { "None", "Weak", "Fair", "Good", "Strong" };
            return labels[Math.Max(0, Math.Min(4, strength))];
        }

        public static string FormatErrors(IEnumerable<string> errors)
        {
            return string.Join("\r\n", errors.Select(e => "• " + e));
        }

        private static int CountCharacterClasses(string p)
        {
            int n = 0;
            if (p.Any(char.IsLower)) n++;
            if (p.Any(char.IsUpper)) n++;
            if (p.Any(char.IsDigit)) n++;
            if (p.Any(c => !char.IsLetterOrDigit(c))) n++;
            return n;
        }

        private static bool IsCommonPassword(string p)
        {
            if (CommonPasswords.Contains(p)) return true;

            // Catch trivial variations: "Password1!" -> "password1", "P@ssw0rd" -> "password"
            string normalized = new string(p.ToLowerInvariant()
                .Replace('@', 'a').Replace('0', 'o').Replace('$', 's').Replace('!', 'i').Replace('3', 'e')
                .Where(char.IsLetterOrDigit).ToArray());
            string lettersOnly = new string(normalized.Where(char.IsLetter).ToArray());

            return CommonPasswords.Contains(normalized) || CommonPasswords.Contains(lettersOnly);
        }

        private static bool HasLongRun(string p, int runLength)
        {
            int run = 1;
            for (int i = 1; i < p.Length; i++)
            {
                run = p[i] == p[i - 1] ? run + 1 : 1;
                if (run >= runLength) return true;
            }
            return false;
        }

        private static bool HasSequence(string p, int seqLength)
        {
            string s = p.ToLowerInvariant();
            int up = 1, down = 1;
            for (int i = 1; i < s.Length; i++)
            {
                up = s[i] == s[i - 1] + 1 ? up + 1 : 1;
                down = s[i] == s[i - 1] - 1 ? down + 1 : 1;
                if (up >= seqLength || down >= seqLength) return true;
            }
            return false;
        }
    }
}