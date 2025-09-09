using System.Security.Cryptography;
using System.Text;

namespace SinchMessagingAPISdk.Core
{
    public static class WebhookValidator
    {
        public static bool ValidateSignature(string payload, string authorizationHeader, string secret)
        {
            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Signature "))
                return false;

            var receivedSignature = authorizationHeader.Substring("Signature ".Length).Trim();

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var expectedSignature = BitConverter.ToString(computedHash).Replace("-", "").ToLowerInvariant();

            return AreEqual(expectedSignature, receivedSignature);
        }

        private static bool AreEqual(string a, string b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
