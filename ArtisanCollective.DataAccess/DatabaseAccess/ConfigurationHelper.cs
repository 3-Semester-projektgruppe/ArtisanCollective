using Microsoft.Extensions.Configuration;

namespace DatabaseAccess {
    public class ConfigurationHelper {

        // IConfigurationRoot implements IConfiguration
        public static IConfigurationRoot GetIConfigurationRoot() {
            IConfigurationRoot configRoot = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .Build();
            return configRoot;
        }

    }
}