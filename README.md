# Orchestrator.NET

[English](#english) · [简体中文](#简体中文)

## English

Orchestrator.NET is a .NET API client for Spotify Soloist. It connects to a Soloist server over WebSocket, sends strongly typed commands, and exposes server events as an observable stream.

### Projects

- [Orchestrator.NET](Orchestrator.NET/) is the client library and targets .NET Standard 2.0. It includes models for commands, playback state, tracks, and queues.
- [Orchestrator.NET.WinUI.Demo](Orchestrator.NET.WinUI.Demo/) is an unpackaged WinUI 3 sample for Windows x64 that targets .NET 10. It shows the current track, album cover, playback device, and upcoming queue. It supports play and pause, previous and next track, seeking, and volume control.

### Run the WinUI demo

1. Use Windows x64 (build 19041 or later) and install a .NET SDK that supports .NET 10, the .NET 10 Runtime, and Windows SDK 10.0.26100.0. The .NET 10 SDK includes the matching runtime.
2. Start a Spotify Soloist server and sign in to Spotify through your Soloist setup.
3. Run the following command from the repository root.

   ```powershell
   dotnet run --project .\Orchestrator.NET.WinUI.Demo\Orchestrator.NET.WinUI.Demo.csproj
   ```

4. In the demo, enter the server's `ws://` or `wss://` address and select **Connect**. The default endpoint is `ws://127.0.0.1:9090`.
5. Once Soloist reports that you're signed in, the demo loads the playback state and queue and enables playback controls.

### Use the client library

Reference [Orchestrator.NET.csproj](Orchestrator.NET/Orchestrator.NET.csproj) from your .NET project. Subscribe to `Events` before calling `ConnectAsync()` so you can receive events sent immediately after the WebSocket handshake. See the [client example](#client-example--客户端示例) below.

## 简体中文

Orchestrator.NET 是 Spotify Soloist 的 .NET API 客户端。它通过 WebSocket 连接 Soloist 服务端，发送强类型命令，并以可观察序列的形式提供服务端事件。

### 项目结构

- [Orchestrator.NET](Orchestrator.NET/) 是面向 .NET Standard 2.0 的客户端库，包含命令、播放状态、曲目和队列模型。
- [Orchestrator.NET.WinUI.Demo](Orchestrator.NET.WinUI.Demo/) 是面向 Windows x64 的非打包 WinUI 3 示例，目标框架为 .NET 10。它可显示当前曲目、专辑封面、播放设备和待播队列，并支持播放、暂停、切歌、调整播放进度和音量。

### 运行 WinUI 示例

1. 使用 Windows x64（内部版本 19041 或更高），并安装支持 .NET 10 的 .NET SDK、.NET 10 运行时以及 Windows SDK 10.0.26100.0。.NET 10 SDK 已包含对应的运行时。
2. 启动 Spotify Soloist 服务端，并通过 Soloist 登录 Spotify。
3. 在仓库根目录运行以下命令。

   ```powershell
   dotnet run --project .\Orchestrator.NET.WinUI.Demo\Orchestrator.NET.WinUI.Demo.csproj
   ```

4. 在示例中输入服务端的 `ws://` 或 `wss://` 地址，点击 **Connect**。默认地址为 `ws://127.0.0.1:9090`。
5. Soloist 确认登录后，示例会加载播放状态和队列，并启用播放控件。

### 使用客户端库

在你的 .NET 项目中引用 [Orchestrator.NET.csproj](Orchestrator.NET/Orchestrator.NET.csproj)。在调用 `ConnectAsync()` 前订阅 `Events`，即可接收 WebSocket 握手完成后立即推送的事件。参见下方的[客户端示例](#client-example--客户端示例)。

## Client example / 客户端示例

```csharp
using System;
using Orchestrator.NET.API;
using Orchestrator.NET.Models.Commands;

using var client = new SoloistWebSocketClient(new Uri("ws://127.0.0.1:9090"));
using var subscription = client.Events.Subscribe(message => Console.WriteLine(message.GetType().Name));

await client.ConnectAsync();
await client.SendCommandAsync(new SoloistGetAuthStateCommand());

Console.ReadLine();
await client.CloseAsync();
```
