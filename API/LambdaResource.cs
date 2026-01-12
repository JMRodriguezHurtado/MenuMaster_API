using Amazon.Lambda.Core;
using GSUPAXRADARMainMenu.API.DTO;
using GSUPAXRADARMainMenu.Application.Services;
using GSUPAXRADARMainMenu.Core.Entities;
using Microsoft.VisualBasic;
using System;
using System.ComponentModel;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.Json.JsonSerializer))]
namespace GSUPAXRADARMainMenu.API
{
    /// <summary>
    /// LambdaResource Class Lambda
    /// </summary>
    public class LambdaResource
    {
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// LambdaResource Constructor
        /// </summary>
        public LambdaResource()
        {
            _serviceProvider = Configure.CreateHostBuilder(null).Build().Services;
        }

        /// <summary>
        /// Este es el entry point de la Lambda
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<object> LambdaHandler(LambdaRequest request, ILambdaContext context)
        {
            try
            {
                if (request == null)
                {
                    return WarningResponse("Request Missing");
                }
                if (string.IsNullOrWhiteSpace(request.Token))
                    return WarningResponse("Token Missing");
                var service = _serviceProvider.GetRequiredService<GetMainMenuService>();

                switch (request.Action) 
                {
                    case "GetMainMenu":
                        {
                            string applicationUser = "";
                            if (request.Parameters != null && request.Parameters.TryGetValue("applicationUser", out var aUVal))
                            {
                                applicationUser = aUVal.ToString();
                            }
                            return await service.GetMainMenu(applicationUser, request.Token);
                        }
                    default:
                        return Response<string>.Transform(
                            StatusCodes.Status400BadRequest,
                            $"Unknown action: {request.Action}",
                            string.Empty);
                }             
              
            }
            catch (Exception ex)
            {
                return Response<string>.Transform(
                    StatusCodes.Status500InternalServerError,
                    ex.Message,
                    string.Empty
                );
            }
        }

        private object WarningResponse(string message)
        {
            return new
            {
                success = false,
                warning = true,
                message,
                timestamp = DateTime.UtcNow
            };
        }

    }
}