using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace PrintToImage.Shared
{
    internal static class JobFiles
    {
        internal static string Key(string sessionId)
        {
            using (var hash = SHA256.Create())
                return "job-" + BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(sessionId))).Replace("-", "");
        }

        internal static Task<StorageFolder> OpenAsync(string sessionId)
        {
            return ApplicationData.Current.TemporaryFolder.GetFolderAsync(Key(sessionId)).AsTask();
        }
    }
}
