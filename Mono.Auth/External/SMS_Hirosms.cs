using System.Text.RegularExpressions;

namespace Mono.Auth.External
{
    public class SMS_Hirosms
    {
        private HttpClient Client => new HttpClient();
        private string From { get; set; } = "50004007894";
        private string User { get; set; } = "kojamouz";
        private string Pass { get; set; } = "7763828";
        public bool SendSms(string Message, params string[] To)
        {
            var url = $"https://my.hiro-sms.com/webservice/url/send.php?method=sendsms&format=json&from={From}&to={string.Join(",", To)}&text={Message}&type=0&username={User}&password={Pass}";
            var r = Client.Send(new HttpRequestMessage(HttpMethod.Get, url) { });
            return Regex.IsMatch(r.Content.ReadAsStringAsync().Result, @"\[\d+\]");
        }
    }
}
