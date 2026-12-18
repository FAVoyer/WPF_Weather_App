using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Tests.Helpers
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Faux gestionnaire HTTP: renvoie une réponse prédéfinie sans toucher au réseau
    /// Date: 2026-12-18
    /// </summary>
    public class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        public int CallCount { get; private set; }

        public HttpRequestMessage? LastRequest { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
            )
        {
            CallCount++;
            LastRequest = request;
            return Task.FromResult(_responder(request));
        }
    }
}
