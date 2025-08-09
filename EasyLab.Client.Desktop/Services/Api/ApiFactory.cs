using Refit;
using System;
using System.Net.Http;

namespace EasyLab.Client.Desktop.Services.Api
{
    public static class ApiFactory
    {
        public static T Create<T>(string baseUrl, Func<HttpClient>? configure = null)
        {
            var client = configure?.Invoke() ?? new HttpClient();
            client.BaseAddress = new Uri(baseUrl);
            return RestService.For<T>(client);
        }
    }
}


