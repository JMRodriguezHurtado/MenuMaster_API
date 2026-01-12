using System.Net;
using System.Net.Security;
using Newtonsoft.Json;
using RestSharp;
using GSUPAXRADARMainMenu.API.DTO;
using GSUPAXRADARMainMenu.Core.Entities;
using GSUPAXRADARMainMenu.Core.Interfaces;

namespace GSUPAXRADARMainMenu.Infraestructure.Services
{
    public class SecurityServiceAgent : ISecurityServiceAgent
    {
        private readonly IConfiguration _configuration;

        public SecurityServiceAgent(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<Response<string>> GenerateToken(GenerateTokenRequest generateTokenRequest)
        {
            Response<string> responseToken = new();
            var endpointSecurity = _configuration["EndpointSecurity"];
            var endpointSecurityToken = _configuration["EndpointSecurityToken"];
            var url = string.Format("{0}{1}", endpointSecurity, endpointSecurityToken);

            RestClientOptions options = new()
            {
                BaseUrl = new Uri(url),
                RemoteCertificateValidationCallback = new RemoteCertificateValidationCallback((sender, certificate, chain, policyErrors) => {
                    if (!string.IsNullOrEmpty(certificate?.GetCertHashString()))
                    {
                        return true;
                    }
                    else
                    {
                        return policyErrors == SslPolicyErrors.None;
                    }
                })
            };
            RestClient clientRest = new(options);
            RestRequest restRequest = RestGenerateTokenRequest(generateTokenRequest);
            var response = await clientRest.ExecuteAsync(restRequest);
            if (response.StatusCode == HttpStatusCode.OK ||
                response.StatusCode == HttpStatusCode.BadRequest)
            {
                string jsonResult = string.IsNullOrEmpty(response.Content) ? string.Empty : response.Content;
                var jsonObject = JsonConvert.DeserializeObject<Response<string>>(jsonResult);
                return jsonObject ?? responseToken;
            }

            return responseToken;
        }

        private RestRequest RestGenerateTokenRequest(GenerateTokenRequest generateTokenRequest)
        {
            var settingParameterHeader = _configuration.GetSection("ParameterHeader").Get<ParameterHeader>();

            RestRequest restRequest = new();
            restRequest.AddHeader(string.IsNullOrEmpty(settingParameterHeader?.Accept) ? string.Empty : settingParameterHeader.Accept,
                  string.IsNullOrEmpty(settingParameterHeader?.AcceptContent) ? string.Empty : settingParameterHeader.AcceptContent);
            restRequest.AddHeader(string.IsNullOrEmpty(settingParameterHeader?.AcceptEncoding) ? string.Empty : settingParameterHeader.AcceptEncoding,
                string.IsNullOrEmpty(settingParameterHeader?.AcceptEncodingContent) ? string.Empty : settingParameterHeader.AcceptEncodingContent);
            restRequest.AddHeader(string.IsNullOrEmpty(settingParameterHeader?.Connection) ? string.Empty : settingParameterHeader.Connection,
                string.IsNullOrEmpty(settingParameterHeader?.ConnectionContent) ? string.Empty : settingParameterHeader.ConnectionContent);
            restRequest.Method = Method.Post;
            restRequest.RequestFormat = DataFormat.Json;
            restRequest.AddJsonBody(generateTokenRequest);

            return restRequest;
        }
    }
}