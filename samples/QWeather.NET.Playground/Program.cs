using System.Reflection;
using Microsoft.Extensions.Configuration;
using QWeather.NET.Core.Options;
using QWeather.NET.Models.Common;
using Spectre.Console;

namespace QWeather.NET.Playground;

/// <summary>
///     QWeather.NET SDK Playground - 交互式测试和调试工具
/// </summary>
internal static class Program
{
    private static IQWeatherClient? _client;
    private static QWeatherOptions? _options;

    public static async Task Main(string[] args)
    {
        AnsiConsole.Write(new FigletText("QWeather.NET").Color(Color.Cyan1));
        AnsiConsole.MarkupLine("[grey]SDK Playground - 交互式测试和调试工具[/]");
        AnsiConsole.WriteLine();

        // 加载配置
        if (!await InitializeClientAsync()) return;

        // 主循环
        while (true)
            try
            {
                var choice = ShowMainMenu();

                if (choice == "退出")
                {
                    AnsiConsole.MarkupLine("[yellow]再见！[/]");
                    break;
                }

                await HandleMenuChoiceAsync(choice);
            }
            catch (Exception ex)
            {
                AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);
                AnsiConsole.WriteLine();
            }

        _client?.Dispose();
    }

    private static async Task<bool> InitializeClientAsync()
    {
        await Task.CompletedTask; // Make method async-compatible

        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", true)
            .AddJsonFile("appsettings.Development.json", true)
            .AddUserSecrets(Assembly.GetExecutingAssembly(), true)
            .Build();

        _options = new QWeatherOptions();
        config.GetSection(QWeatherOptions.SectionName).Bind(_options);

        // 如果没有配置 JWT 凭据，提示用户输入
        if (string.IsNullOrWhiteSpace(_options.CredentialId) || _options.CredentialId == "YOUR_CREDENTIAL_ID")
        {
            AnsiConsole.MarkupLine("[yellow]未找到有效的 JWT 认证配置[/]");

            var credentialId = AnsiConsole.Prompt(
                new TextPrompt<string>("请输入你的 [green]Credential ID[/]:")
                    .PromptStyle("cyan")
                    .ValidationErrorMessage("[red]Credential ID 不能为空[/]")
                    .Validate(key => !string.IsNullOrWhiteSpace(key)));

            var projectId = AnsiConsole.Prompt(
                new TextPrompt<string>("请输入你的 [green]Project ID[/]:")
                    .PromptStyle("cyan")
                    .ValidationErrorMessage("[red]Project ID 不能为空[/]")
                    .Validate(key => !string.IsNullOrWhiteSpace(key)));

            var privateKeyPath = AnsiConsole.Prompt(
                new TextPrompt<string>("请输入你的 [green]Ed25519 私钥文件路径[/]:")
                    .PromptStyle("cyan")
                    .ValidationErrorMessage("[red]私钥文件路径不能为空[/]")
                    .Validate(path => !string.IsNullOrWhiteSpace(path) && File.Exists(path)));

            _options.CredentialId = credentialId;
            _options.ProjectId = projectId;
            _options.PrivateKeyPath = privateKeyPath;

            // 询问是否使用免费API
            var useFreeApi = AnsiConsole.Confirm("是否使用免费 API (devapi.qweather.com)?", true);
            _options.ApiHost = useFreeApi ? "devapi.qweather.com" : "api.qweather.com";
        }

        // 显示当前配置
        ShowCurrentConfig();

        try
        {
            _client = new QWeatherClient(_options);
            AnsiConsole.MarkupLine("[green]✓ 客户端初始化成功！[/]");
            AnsiConsole.WriteLine();
            return true;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]客户端初始化失败: {ex.Message}[/]");
            return false;
        }
    }

    private static void ShowCurrentConfig()
    {
        if (_options is null) return;

        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold cyan]当前配置[/]")
            .AddColumn("配置项")
            .AddColumn("值");

        table.AddRow("认证方式", "JWT");
        table.AddRow("Credential ID", MaskValue(_options.CredentialId));
        table.AddRow("Project ID", MaskValue(_options.ProjectId));
        table.AddRow("Private Key Path", _options.PrivateKeyPath ?? "(内嵌私钥)");
        table.AddRow("API Host", _options.ApiHost);
        table.AddRow("GEO API Host", _options.GeoApiHost);
        table.AddRow("默认语言", _options.DefaultLanguage.ToString());
        table.AddRow("默认单位", _options.DefaultUnit.ToString());
        table.AddRow("使用 HTTPS", _options.UseHttps ? "是" : "否");

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }

    private static string MaskValue(string? value)
    {
        if (string.IsNullOrEmpty(value) || value.Length < 8)
            return "***";
        return $"{value[..4]}...{value[^4..]}";
    }

    private static string ShowMainMenu()
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold cyan]请选择要测试的功能:[/]")
                .PageSize(15)
                .HighlightStyle(new Style(Color.Cyan1))
                .AddChoiceGroup("[bold green]地理位置服务 (Geo)[/]",
                    "城市搜索",
                    "热门城市")
                .AddChoiceGroup("[bold green]天气服务 (Weather)[/]",
                    "实时天气",
                    "每日天气预报",
                    "逐小时天气预报")
                .AddChoiceGroup("[bold green]预警服务 (Warning)[/]",
                    "天气预警")
                .AddChoiceGroup("[bold yellow]工具[/]",
                    "查看当前配置",
                    "重新初始化客户端")
                .AddChoices("退出"));
    }

    private static async Task HandleMenuChoiceAsync(string choice)
    {
        switch (choice)
        {
            case "城市搜索":
                await DemoCityLookupAsync();
                break;
            case "热门城市":
                await DemoTopCitiesAsync();
                break;
            case "实时天气":
                await DemoWeatherNowAsync();
                break;
            case "每日天气预报":
                await DemoWeatherDailyAsync();
                break;
            case "逐小时天气预报":
                await DemoWeatherHourlyAsync();
                break;
            case "天气预警":
                await DemoWarningAsync();
                break;
            case "查看当前配置":
                ShowCurrentConfig();
                break;
            case "重新初始化客户端":
                _client?.Dispose();
                await InitializeClientAsync();
                break;
        }

        if (choice != "查看当前配置" && choice != "重新初始化客户端")
        {
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[grey]按任意键继续...[/]");
            Console.ReadKey(true);
        }
    }

    #region Warning Service Demos

    private static async Task DemoWarningAsync()
    {
        AnsiConsole.MarkupLine("[bold cyan]═══ 天气预警 ═══[/]");

        var location = GetLocationInput();

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync("正在获取天气预警...", async ctx =>
            {
                var result = await _client!.Warning.GetWarningAsync(location);

                AnsiConsole.WriteLine();

                if (result.Code != "200")
                {
                    AnsiConsole.MarkupLine($"[red]请求失败: {result.Code}[/]");
                    return;
                }

                if (result.Warning is null || result.Warning.Count == 0)
                {
                    AnsiConsole.MarkupLine("[green]✓ 当前地区无天气预警[/]");
                    return;
                }

                foreach (var warning in result.Warning)
                {
                    var color = warning.SeverityColor?.ToLowerInvariant() switch
                    {
                        "red" => "red",
                        "orange" => "orange1",
                        "yellow" => "yellow",
                        "blue" => "blue",
                        _ => "white"
                    };

                    var panel = new Panel(new Rows(
                        new Markup($"[bold {color}]{warning.TypeName} - {warning.Level}[/]"),
                        new Text(""),
                        new Markup($"[grey]发布单位:[/] {warning.Sender}"),
                        new Markup($"[grey]发布时间:[/] {warning.PubTime}"),
                        new Markup($"[grey]开始时间:[/] {warning.StartTime}"),
                        new Markup($"[grey]结束时间:[/] {warning.EndTime}"),
                        new Text(""),
                        new Text(warning.Text ?? "无详细内容")
                    ))
                    {
                        Header = new PanelHeader($"[bold {color}]⚠️ 预警信息[/]"),
                        Border = BoxBorder.Double,
                        Padding = new Padding(2, 1)
                    };

                    AnsiConsole.Write(panel);
                    AnsiConsole.WriteLine();
                }
            });
    }

    #endregion

    #region Helpers

    private static Location GetLocationInput()
    {
        var inputType = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("选择位置输入方式:")
                .AddChoices("LocationID (如: 101010100)", "经纬度坐标"));

        if (inputType.StartsWith("LocationID", StringComparison.Ordinal))
        {
            var locationId = AnsiConsole.Ask<string>("请输入 LocationID:");
            return Location.FromLocationId(locationId);
        }

        var lon = AnsiConsole.Ask<double>("请输入经度 (Longitude):");
        var lat = AnsiConsole.Ask<double>("请输入纬度 (Latitude):");
        return Location.FromCoordinate(lon, lat);
    }

    #endregion

    #region Geo Service Demos

    private static async Task DemoCityLookupAsync()
    {
        AnsiConsole.MarkupLine("[bold cyan]═══ 城市搜索 ═══[/]");

        var location = AnsiConsole.Ask<string>("请输入城市名称或经纬度 (例如: 北京 / 116.41,39.92):");

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync("正在搜索...", async ctx =>
            {
                var result = await _client!.Geo.CityLookupAsync(location);

                AnsiConsole.WriteLine();

                if (result.Code != "200")
                {
                    AnsiConsole.MarkupLine($"[red]请求失败: {result.Code}[/]");
                    return;
                }

                if (result.Location is null || result.Location.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]未找到匹配的城市[/]");
                    return;
                }

                var table = new Table()
                    .Border(TableBorder.Rounded)
                    .Title($"[bold green]找到 {result.Location.Count} 个结果[/]")
                    .AddColumn("LocationID")
                    .AddColumn("名称")
                    .AddColumn("所属区域")
                    .AddColumn("国家")
                    .AddColumn("经度")
                    .AddColumn("纬度")
                    .AddColumn("时区");

                foreach (var city in result.Location)
                    table.AddRow(
                        city.Id ?? "-",
                        city.Name ?? "-",
                        $"{city.Adm2} / {city.Adm1}",
                        city.Country ?? "-",
                        city.Lon ?? "-",
                        city.Lat ?? "-",
                        city.Tz ?? "-");

                AnsiConsole.Write(table);
            });
    }

    private static async Task DemoTopCitiesAsync()
    {
        AnsiConsole.MarkupLine("[bold cyan]═══ 热门城市 ═══[/]");

        var range = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("选择范围:")
                .AddChoices("world", "cn"));

        var number = AnsiConsole.Prompt(
            new SelectionPrompt<int>()
                .Title("返回数量:")
                .AddChoices(10, 20));

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync("正在获取热门城市...", async ctx =>
            {
                var options = new TopCityOptions { Range = range, Number = number };
                var result = await _client!.Geo.GetTopCitiesAsync(options);

                AnsiConsole.WriteLine();

                if (result.Code != "200")
                {
                    AnsiConsole.MarkupLine($"[red]请求失败: {result.Code}[/]");
                    return;
                }

                if (result.TopCityList is null || result.TopCityList.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]未获取到热门城市[/]");
                    return;
                }

                var table = new Table()
                    .Border(TableBorder.Rounded)
                    .Title($"[bold green]热门城市 ({range})[/]")
                    .AddColumn("排名")
                    .AddColumn("LocationID")
                    .AddColumn("名称")
                    .AddColumn("所属区域")
                    .AddColumn("国家");

                var rank = 1;
                foreach (var city in result.TopCityList)
                    table.AddRow(
                        rank++.ToString(),
                        city.Id ?? "-",
                        city.Name ?? "-",
                        $"{city.Adm2} / {city.Adm1}",
                        city.Country ?? "-");

                AnsiConsole.Write(table);
            });
    }

    #endregion

    #region Weather Service Demos

    private static async Task DemoWeatherNowAsync()
    {
        AnsiConsole.MarkupLine("[bold cyan]═══ 实时天气 ═══[/]");

        var location = GetLocationInput();

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync("正在获取实时天气...", async ctx =>
            {
                var result = await _client!.Weather.GetNowAsync(location);

                AnsiConsole.WriteLine();

                if (result.Code != "200")
                {
                    AnsiConsole.MarkupLine($"[red]请求失败: {result.Code}[/]");
                    return;
                }

                if (result.Now is null)
                {
                    AnsiConsole.MarkupLine("[yellow]未获取到天气数据[/]");
                    return;
                }

                var now = result.Now;
                var panel = new Panel(new Rows(
                    new Markup($"[bold]{now.Text}[/]"),
                    new Text(""),
                    new Markup($"🌡️ 温度: [cyan]{now.Temp}°C[/] (体感: {now.FeelsLike}°C)"),
                    new Markup($"💧 湿度: [cyan]{now.Humidity}%[/]"),
                    new Markup($"🌬️ 风向: [cyan]{now.WindDir}[/] {now.WindScale}级 ({now.WindSpeed} km/h)"),
                    new Markup($"☁️ 云量: [cyan]{now.Cloud}%[/]"),
                    new Markup($"👁️ 能见度: [cyan]{now.Vis} km[/]"),
                    new Markup($"🔽 气压: [cyan]{now.Pressure} hPa[/]"),
                    new Text(""),
                    new Markup($"[grey]观测时间: {now.ObsTime}[/]")
                ))
                {
                    Header = new PanelHeader($"[bold green]实时天气 - {location}[/]"),
                    Border = BoxBorder.Rounded,
                    Padding = new Padding(2, 1)
                };

                AnsiConsole.Write(panel);
            });
    }

    private static async Task DemoWeatherDailyAsync()
    {
        AnsiConsole.MarkupLine("[bold cyan]═══ 每日天气预报 ═══[/]");

        var location = GetLocationInput();

        var days = AnsiConsole.Prompt(
            new SelectionPrompt<int>()
                .Title("选择预报天数:")
                .AddChoices(3, 7, 10, 15, 30));

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync($"正在获取 {days} 天天气预报...", async ctx =>
            {
                var result = await _client!.Weather.GetDailyAsync(location, days);

                AnsiConsole.WriteLine();

                if (result.Code != "200")
                {
                    AnsiConsole.MarkupLine($"[red]请求失败: {result.Code}[/]");
                    return;
                }

                if (result.Daily is null || result.Daily.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]未获取到预报数据[/]");
                    return;
                }

                var table = new Table()
                    .Border(TableBorder.Rounded)
                    .Title($"[bold green]{days} 天天气预报[/]")
                    .AddColumn("日期")
                    .AddColumn("白天")
                    .AddColumn("夜间")
                    .AddColumn("温度")
                    .AddColumn("风向")
                    .AddColumn("日出/日落");

                foreach (var day in result.Daily)
                    table.AddRow(
                        day.FxDate.ToString("yyyy-MM-dd"),
                        day.TextDay,
                        day.TextNight,
                        $"{day.TempMin}°C ~ {day.TempMax}°C",
                        $"{day.WindDirDay} {day.WindScaleDay}级",
                        $"{day.Sunrise} / {day.Sunset}");

                AnsiConsole.Write(table);
            });
    }

    private static async Task DemoWeatherHourlyAsync()
    {
        AnsiConsole.MarkupLine("[bold cyan]═══ 逐小时天气预报 ═══[/]");

        var location = GetLocationInput();

        var hours = AnsiConsole.Prompt(
            new SelectionPrompt<int>()
                .Title("选择预报小时数:")
                .AddChoices(24, 72, 168));

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync($"正在获取 {hours} 小时天气预报...", async ctx =>
            {
                var result = await _client!.Weather.GetHourlyAsync(location, hours);

                AnsiConsole.WriteLine();

                if (result.Code != "200")
                {
                    AnsiConsole.MarkupLine($"[red]请求失败: {result.Code}[/]");
                    return;
                }

                if (result.Hourly is null || result.Hourly.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]未获取到预报数据[/]");
                    return;
                }

                var table = new Table()
                    .Border(TableBorder.Rounded)
                    .Title($"[bold green]{hours} 小时天气预报[/]")
                    .AddColumn("时间")
                    .AddColumn("天气")
                    .AddColumn("温度")
                    .AddColumn("湿度")
                    .AddColumn("风向")
                    .AddColumn("降水概率");

                // 只显示前24条数据，避免表格过长
                var displayCount = Math.Min(result.Hourly.Count, 24);
                for (var i = 0; i < displayCount; i++)
                {
                    var hour = result.Hourly[i];
                    table.AddRow(
                        hour.FxTime.ToString("MM-dd HH:mm"),
                        hour.Text,
                        $"{hour.Temp}°C",
                        $"{hour.Humidity}%",
                        $"{hour.WindDir} {hour.WindScale}级",
                        $"{hour.Pop ?? "-"}%");
                }

                if (result.Hourly.Count > 24) table.Caption($"[grey]显示前 24 条，共 {result.Hourly.Count} 条数据[/]");

                AnsiConsole.Write(table);
            });
    }

    #endregion
}
