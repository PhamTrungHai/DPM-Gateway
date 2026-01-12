namespace DPM.ApiGateway.Configuration;

public static class ConfigurationExtensions
{
	public static void AddYarpConfiguration(this IConfigurationBuilder config, IHostEnvironment env)
	{
		config.AddJsonFile("yarp.json", optional: false, reloadOnChange: true);

		// 2. Load file theo môi trường (Override)
		config.AddJsonFile($"yarp.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);
	}
}