using System;
using System.IO;
using System.Reflection;

namespace AllVerge.SystemPrimitives.Configuration
{
    using System.Configuration;

    public static class ConfigManager
    {
        private static Configuration configuration = null;

        public static KeyValueConfigurationCollection AppSettings
        {
            get
            {
                if (configuration != null)

                    return configuration.AppSettings.Settings;

                return new NameValueConfigurationCollection(ConfigurationManager.AppSettings);
            }
        }

        public static ConnectionStringSettingsCollection ConnectionStrings
        {
            get
            {
                if (configuration != null)

                    return configuration.ConnectionStrings.ConnectionStrings;

                return ConfigurationManager.ConnectionStrings;
            }
        }

        public static void OpenConfig()
        {
            if (configuration == null)
            {
                ExeConfigurationFileMap map = 
                    new ExeConfigurationFileMap
                    {
                        ExeConfigFilename = 
                        $"{Path.Combine(AppDomain.CurrentDomain.BaseDirectory, new FileInfo(Assembly.GetEntryAssembly().Location).Name)}.config"
                    };

                configuration = ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);
            }
        }

        public static bool TryGetConfigSection<ConfigSectionType>(String sectionName, out ConfigSectionType configSection, out Exception exception) where ConfigSectionType : ConfigurationSection
        {
            try
            {
                configSection = GetSection<ConfigSectionType>(sectionName);

                exception = null;

                return true;
            }
            catch (Exception e)
            {
                configSection = null;

                exception = e;

                return false;
            }
        }

        public static ConfigSectionType GetSection<ConfigSectionType>(string sectionName) where ConfigSectionType : ConfigurationSection
        {
            if (configuration != null)

                return (ConfigSectionType)configuration.GetSection(sectionName);

            else

                return (ConfigSectionType)ConfigurationManager.GetSection(sectionName);
        }

        public static bool CanSave()
        {
            return configuration != null;
        }

        public static void Save(ConfigurationSaveMode saveMode)
        {
            if (configuration != null)
            {
                configuration.Save(saveMode);
            }
        }

        public static void RefreshSection(String sectionName)
        {
            if (configuration != null)
            {
                configuration = null;
                
                OpenConfig();
            }
            
            ConfigurationManager.RefreshSection(sectionName);
        }
    }
}
