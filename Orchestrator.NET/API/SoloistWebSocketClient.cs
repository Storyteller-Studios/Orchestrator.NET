using Orchestrator.NET.Models.Bases;
using Orchestrator.NET.Serialization;
using System;
using System.Net.WebSockets;
using System.Reactive.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Websocket.Client;

namespace Orchestrator.NET.API
{
    public sealed class SoloistWebSocketClient : IDisposable
    {
        private readonly WebsocketClient _client;

        public SoloistWebSocketClient(Uri endpoint)
        {
            _client = new WebsocketClient(endpoint) { IsReconnectionEnabled = false };
            Events = _client.MessageReceived
                .Where(message => message.Text is not null)
                .Select(message => JsonSerializer.Deserialize(message.Text!, SoloistJsonSerializerContext.Default.SoloistEventBase)
                    ?? throw new JsonException("Expected a Soloist event."));
        }

        /// <summary>Subscribe before connecting to receive events sent immediately after the handshake.</summary>
        public IObservable<SoloistEventBase> Events { get; }

        public IObservable<DisconnectionInfo> Disconnections => _client.DisconnectionHappened;

        public WebSocketState State => _client.NativeClient?.State ?? WebSocketState.None;

        public WebSocketCloseStatus? CloseStatus => _client.NativeClient?.CloseStatus;

        public string? CloseStatusDescription => _client.NativeClient?.CloseStatusDescription;

        public Task ConnectAsync() => _client.StartOrFail();

        public Task SendCommandAsync(SoloistCommandBase command)
        {
            if (command is null)
                throw new ArgumentNullException(nameof(command));

            var json = JsonSerializer.Serialize(command, SoloistJsonSerializerContext.Default.SoloistCommandBase);
            return _client.SendInstant(json);
        }

        public Task<bool> CloseAsync() => _client.StopOrFail(WebSocketCloseStatus.NormalClosure, string.Empty);

        public void Dispose() => _client.Dispose();
    }
}
