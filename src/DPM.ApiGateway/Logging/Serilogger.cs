using Elastic.Ingest.Elasticsearch;
using Elastic.Ingest.Elasticsearch.DataStreams;
using Elastic.Serilog.Sinks;
using Elastic.Transport;
using Serilog;

namespace DPM.ApiGateway.Logging;

public static class Serilogger
{
	public static Action<HostBuilderContext, LoggerConfiguration> Configure =>
		(context, configuration) =>
		{
			var appName = context.HostingEnvironment.ApplicationName?.ToLower().Replace(".", "-") ?? "unknown";
			var env = context.HostingEnvironment.EnvironmentName ?? "Development";

			// --- ĐỌC CẤU HÌNH TỪ APPSETTINGS.JSON ---
			var elasticSection = context.Configuration.GetSection("Elasticsearch");
			var elasticUri = elasticSection["Uri"];
			var elasticApiKey = elasticSection["ApiKey"];

			// Cấu hình cơ bản cho Serilog (Enrich, Console, v.v.)
			configuration
				.ReadFrom.Configuration(context.Configuration)
				.Enrich.FromLogContext()
				.Enrich.WithMachineName()
				.Enrich.WithProperty("Application", appName)
				.Enrich.WithProperty("Environment", env);

			if (!string.IsNullOrEmpty(elasticUri) && !string.IsNullOrEmpty(elasticApiKey))
			{
				try
				{
					// 1. Tạo Pool
					var node = new Uri(elasticUri);
					var pool = new SingleNodePool(node);

					// 2. Tạo Config + Auth (Cách cũ cho bản 0.4.22)
					var transportConfig = new TransportConfiguration(pool)
					{
						Authentication = new ApiKey(elasticApiKey)
						// ServerCertificateValidationCallback = (o, cert, chain, errors) => true
					};

					// 3. Tạo Transport
					var transport = new DistributedTransport(transportConfig);

					// 4. Tạo Options
					var options = new ElasticsearchSinkOptions(transport)
					{
						DataStream = new DataStreamName("dpm-gateway-api"),
						// Quan trọng: None để tránh lỗi Template (hoặc nâng elastic lên >= 8.15)
						BootstrapMethod = BootstrapMethod.None,
						ConfigureChannel = channelOpts =>
						{
							channelOpts.BufferOptions = new Elastic.Channels.BufferOptions
							{
								ExportMaxConcurrency = 1
							};
						}
					};

					// Gắn Elasticsearch Sink vào Logger
					configuration.WriteTo.Elasticsearch(options);
				}
				catch (Exception ex)
				{
					// Nếu cấu hình sai URL hoặc lỗi setup, ghi ra Console để debug chứ không crash app
					Console.WriteLine($"[Serilog Setup Error] Failed to configure Elasticsearch sink: {ex.Message}");
				}
			}
			else
			{
				Console.WriteLine("[Serilog Warning] Elasticsearch configuration is missing or empty. Logs will only go to Console.");
			}
		};
}