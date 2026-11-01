using Microsoft.Extensions.Configuration;

namespace MoneySaver.System.Infrastructure;

public static class ConfigurationExtensions
{
	public const string DatabaseProviderKey = "DatabaseProvider";
	public const string MigrationsAssemblyKey = "DatabaseMigrationsAssembly";

	public static string GetDefaultConnectionString(this IConfiguration configuration)
	{
		return configuration.GetConnectionString("DefaultConnection");
	}

	public static DatabaseProvider GetDatabaseProvider(this IConfiguration configuration)
	{
		var value = configuration[DatabaseProviderKey];
		if (string.IsNullOrWhiteSpace(value))
		{
			return DatabaseProvider.SqlServer;
		}

		return Enum.TryParse<DatabaseProvider>(value, ignoreCase: true, out var provider)
			? provider
			: throw new InvalidOperationException($"Unsupported {DatabaseProviderKey} '{value}'. Use 'SqlServer' or 'PostgreSql'.");
	}
}

public enum DatabaseProvider
{
	SqlServer,
	PostgreSql
}
