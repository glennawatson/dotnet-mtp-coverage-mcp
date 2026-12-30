// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using UnitTestMcp.Core.Services;

var builder = Host.CreateApplicationBuilder(args);

_ = builder.Logging.AddConsole(static options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

_ = builder.Services.AddSingleton<ICoverageService, CoverageService>();

_ = builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync().ConfigureAwait(false);
