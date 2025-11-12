using System.Security.Cryptography;
using System.Text;

namespace SmartNurseStation.Common
{
    public class MD5Helper : IDisposable
    {
        private MD5 md5 = MD5.Create();


        public string Encypt(string str)
        {
            var encByte = md5.ComputeHash(Encoding.UTF8.GetBytes(str));
            return BitConverter.ToString(encByte);
        }

        public void Dispose()
        {
            md5.Dispose();
        }

    }
}
