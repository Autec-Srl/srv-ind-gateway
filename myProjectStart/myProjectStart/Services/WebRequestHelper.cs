using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace myProjectStart.Services
{
    public static class WebRequestHelper
    {
        public static T MakeRequest<T>(string requestUrl) where T : class
        {
            try
            {
                HttpWebRequest request = WebRequest.Create(requestUrl) as HttpWebRequest;
                request.UseDefaultCredentials = true;
                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                {
                    if (response.StatusCode != HttpStatusCode.OK)
                        throw new Exception(String.Format(
                        "Server error (HTTP {0}: {1}).",
                        response.StatusCode,
                        response.StatusDescription));

                    var stream = new StreamReader(response.GetResponseStream());

                    var result = JsonConvert.DeserializeObject<T>(stream.ReadToEnd());

                    return result;
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
