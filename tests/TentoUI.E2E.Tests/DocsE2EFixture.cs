using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;

namespace TentoUI.E2E.Tests;

[CollectionDefinition("DocsE2E")]
public class DocsE2ECollection : ICollectionFixture<DocsE2EFixture>
{
}

public sealed class DocsE2EFixture : IAsyncLifetime
{
    private WebApplication? _app;
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private string? _tempPublishDir;

    public string BaseUrl { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        var wwwrootPath = ResolveWwwrootPath();
        var fileProvider = new PhysicalFileProvider(wwwrootPath);

        var contentTypeProvider = new FileExtensionContentTypeProvider();
        contentTypeProvider.Mappings[".wasm"] = "application/wasm";
        contentTypeProvider.Mappings[".mjs"] = "application/javascript";
        contentTypeProvider.Mappings[".dat"] = "application/octet-stream";
        contentTypeProvider.Mappings[".blat"] = "application/octet-stream";
        contentTypeProvider.Mappings[".pdb"] = "application/octet-stream";
        contentTypeProvider.Mappings[".json"] = "application/json";
        contentTypeProvider.Mappings[".wav"] = "audio/wav";
        contentTypeProvider.Mappings[".css"] = "text/css";
        contentTypeProvider.Mappings[".js"] = "application/javascript";
        contentTypeProvider.Mappings[".svg"] = "image/svg+xml";

        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0));

        _app = builder.Build();
        _app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = fileProvider,
            ContentTypeProvider = contentTypeProvider,
            ServeUnknownFileTypes = true
        });
        _app.MapFallbackToFile("index.html", new StaticFileOptions
        {
            FileProvider = fileProvider
        });

        await _app.StartAsync();

        var addresses = _app.Services
            .GetRequiredService<IServer>()
            .Features
            .Get<IServerAddressesFeature>();

        BaseUrl = addresses?.Addresses.FirstOrDefault()?.TrimEnd('/')
            ?? throw new InvalidOperationException("Failed to determine Kestrel listening address.");

        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
    }

    public async Task<PageSession> CreatePageContextAsync()
    {
        if (_browser is null)
        {
            throw new InvalidOperationException("Playwright browser has not been initialized.");
        }

        var context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1440, Height = 900 }
        });

        var page = await context.NewPageAsync();
        var consoleErrors = new List<string>();
        var pageErrors = new List<string>();

        page.Console += (_, msg) =>
        {
            if (string.Equals(msg.Type, "error", StringComparison.OrdinalIgnoreCase))
            {
                consoleErrors.Add(msg.Text);
            }
        };

        page.PageError += (_, error) =>
        {
            pageErrors.Add(error);
        };

        return new PageSession(context, page, consoleErrors, pageErrors);
    }

    public async Task DisposeAsync()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
            _browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;

        if (_app is not null)
        {
            await _app.StopAsync();
            await _app.DisposeAsync();
            _app = null;
        }

        if (!string.IsNullOrEmpty(_tempPublishDir) && Directory.Exists(_tempPublishDir))
        {
            try
            {
                Directory.Delete(_tempPublishDir, recursive: true);
            }
            catch
            {
                // Best-effort cleanup for temporary publish output
            }
        }
    }

    private string ResolveWwwrootPath()
    {
        var envWwwroot = Environment.GetEnvironmentVariable("TENTO_E2E_WWWROOT");
        if (!string.IsNullOrWhiteSpace(envWwwroot))
        {
            var fullEnvPath = Path.GetFullPath(envWwwroot);
            if (!File.Exists(Path.Combine(fullEnvPath, "index.html")))
            {
                throw new DirectoryNotFoundException(
                    $"TENTO_E2E_WWWROOT '{fullEnvPath}' does not contain index.html.");
            }
            return fullEnvPath;
        }

        var repoRoot = FindRepoRoot();
        var publishedDefault = Path.Combine(repoRoot, "output", "wwwroot", "wwwroot");
        if (File.Exists(Path.Combine(publishedDefault, "index.html")))
        {
            return publishedDefault;
        }

        _tempPublishDir = Path.Combine(Path.GetTempPath(), $"tentoui-e2e-{Guid.NewGuid():N}");
        var docsProject = Path.Combine(repoRoot, "src", "TentoUI.Docs", "TentoUI.Docs.csproj");

        var startInfo = new ProcessStartInfo("dotnet", $"publish \"{docsProject}\" -c Release -o \"{_tempPublishDir}\" --nologo -v q")
        {
            WorkingDirectory = repoRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Failed to start dotnet publish for TentoUI.Docs.");
        var stdout = process.StandardOutput.ReadToEnd();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"On-demand 'dotnet publish' for TentoUI.Docs failed (exit {process.ExitCode}).\n{stdout}\n{stderr}");
        }

        var tempWwwroot = Path.Combine(_tempPublishDir, "wwwroot");
        if (!File.Exists(Path.Combine(tempWwwroot, "index.html")))
        {
            throw new DirectoryNotFoundException(
                $"Published TentoUI.Docs wwwroot at '{tempWwwroot}' does not contain index.html.");
        }

        return tempWwwroot;
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "TentoUI.slnx")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate TentoUI.slnx from AppContext.BaseDirectory.");
    }

    public sealed class PageSession(
        IBrowserContext context,
        IPage page,
        List<string> consoleErrors,
        List<string> pageErrors) : IAsyncDisposable
    {
        public IBrowserContext Context { get; } = context;
        public IPage Page { get; } = page;
        public IReadOnlyList<string> ConsoleErrors => consoleErrors;
        public IReadOnlyList<string> PageErrors => pageErrors;

        public void AssertNoErrors()
        {
            ConsoleErrors.Should().BeEmpty("no console.error messages should be emitted");
            PageErrors.Should().BeEmpty("no uncaught pageerror exceptions should occur");
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
        }
    }
}
