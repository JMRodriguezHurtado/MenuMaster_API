using System.Net;
using System.Net.Security;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators.OAuth2;
using GSUPAXRADARMainMenu.API.DTO;
using GSUPAXRADARMainMenu.Core.Entities;
using GSUPAXRADARMainMenu.Core.Interfaces;

namespace GSUPAXRADARMainMenu.Infraestructure.Services
{
    public class EventLogServiceAgent : IEventLogServiceAgent
    {
        private readonly IConfiguration _configuration;
        private readonly ISecurityServiceAgent _securityServiceAgent;

        public EventLogServiceAgent(IConfiguration configuration, ISecurityServiceAgent securityServiceAgent)
        {
            _configuration = configuration;
            _securityServiceAgent = securityServiceAgent;
        }

        public async Task<Response<bool>> CreateErrorLog(ErrorLog errorLog, GenerateTokenRequest generateTokenRequest)
        {
            Response<bool> responseErrorLog = new();
            var responseToken = await _securityServiceAgent.GenerateToken(generateTokenRequest);
            if (responseToken != null && !string.IsNullOrEmpty(responseToken.Result))
            {

                var endpointEventLog = _configuration["EndpointEventLog"];
                var endpointEventLogError = _configuration["EndpointEventLogError"];
                var url = string.Format("{0}{1}", endpointEventLog, endpointEventLogError);

                RestClientOptions options = new()
                {
                    BaseUrl = new Uri(url),
                    RemoteCertificateValidationCallback = new RemoteCertificateValidationCallback((sender, certificate, chain, policyErrors) =>
                    {
                        if (!string.IsNullOrEmpty(certificate?.GetCertHashString()))
                        {
                            return true;
                        }
                        else
                        {
                            return policyErrors == SslPolicyErrors.None;
                        }
                    }),
                    Authenticator = new OAuth2AuthorizationRequestHeaderAuthenticator(responseToken.Result ?? string.Empty, "Bearer")
                };
                RestClient clientRest = new(options);
                RestRequest restRequest = RestErrorLogRequest(errorLog);
                var response = await clientRest.ExecuteAsync(restRequest);
                if (response.StatusCode == HttpStatusCode.OK ||
                    response.StatusCode == HttpStatusCode.BadRequest)
                {
                    string jsonResult = string.IsNullOrEmpty(response.Content) ? string.Empty : response.Content;
                    var jsonObject = JsonConvert.DeserializeObject<Response<bool>>(jsonResult);
                    return jsonObject ?? responseErrorLog;
                }
                else
                {
                    return new Response<bool>
                    {
                        Code = "404", //error
                        Message = "Fallo al ejecutar al conectarse al servicio",
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                }
            }
            else
            {
                return new Response<bool>
                {
                    Code = "404", //error
                    Message = responseToken.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
            }
        }

        public async Task<Response<bool>> CreateTransaction(Transaction transaction, GenerateTokenRequest generateTokenRequest)
        {
            Response<bool> responseErrorLog = new();
            var responseToken = await _securityServiceAgent.GenerateToken(generateTokenRequest);
            if (responseToken != null && !string.IsNullOrEmpty(responseToken.Result))
            {
                var endpointEventLog = _configuration["EndpointEventLog"];
                var endpointEventLogTransaction = _configuration["EndpointEventLogTransaction"];
                var url = string.Format("{0}{1}", endpointEventLog, endpointEventLogTransaction);

                RestClientOptions options = new()
                {
                    BaseUrl = new Uri(url),
                    RemoteCertificateValidationCallback = new RemoteCertificateValidationCallback((sender, certificate, chain, policyErrors) =>
                    {
                        if (!string.IsNullOrEmpty(certificate?.GetCertHashString()))
                        {
                            return true;
                        }
                        else
                        {
                            return policyErrors == SslPolicyErrors.None;
                        }
                    }),
                    Authenticator = new OAuth2AuthorizationRequestHeaderAuthenticator(responseToken.Result ?? string.Empty, "Bearer")
                };
                RestClient clientRest = new(options);
                RestRequest restRequest = RestTransactionRequest(transaction);
                var response = await clientRest.ExecuteAsync(restRequest);
                if (response.StatusCode == HttpStatusCode.OK ||
                    response.StatusCode == HttpStatusCode.BadRequest)
                {
                    string jsonResult = string.IsNullOrEmpty(response.Content) ? string.Empty : response.Content;
                    var jsonObject = JsonConvert.DeserializeObject<Response<bool>>(jsonResult);
                    return jsonObject ?? responseErrorLog;
                }
                else
                {
                    return new Response<bool>
                    {
                        Code = "404", //error
                        Message = "Fallo al ejecutar al conectarse al servicio",
                        Folio = Guid.NewGuid().ToString(),
                        Result = false
                    };
                }
            }
            else
            {
                return new Response<bool>
                {
                    Code = "404", //error
                    Message = responseToken.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = false
                };
            }
        }

        private RestRequest RestErrorLogRequest(ErrorLog errorLog)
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
            restRequest.AddJsonBody(errorLog);

            return restRequest;
        }

        private RestRequest RestTransactionRequest(Transaction transaction)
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
            restRequest.AddJsonBody(transaction);

            return restRequest;
        }

    }
}