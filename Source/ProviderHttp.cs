using System;
using System.IO;
using System.Net;
using System.Text;

namespace ShowTimes
{
    internal static class ProviderHttp
    {
        public static string GetString(string url, string bearerToken)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "ShowTimes-MP1/1.1";
            request.Timeout = 20000;
            request.ReadWriteTimeout = 20000;
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            if (!string.IsNullOrEmpty(bearerToken))
            {
                request.Headers[HttpRequestHeader.Authorization] = "Bearer " + bearerToken;
            }
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }

        public static string ErrorBody(WebException error)
        {
            try
            {
                if (error == null || error.Response == null)
                {
                    return string.Empty;
                }
                using (Stream stream = error.Response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string StatusText(WebException error)
        {
            if (error == null)
            {
                return "request failed";
            }
            HttpWebResponse response = error.Response as HttpWebResponse;
            if (response != null)
            {
                return "HTTP " + (int)response.StatusCode + " " + response.StatusDescription;
            }
            return error.Status.ToString();
        }
    }
}
