using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace Dating
{
    public static class Config
    {
        private static Dictionary<string, string> _environmentVariables = new Dictionary<string, string>();

        static Config()
        {
            LoadEnvironmentVariables();
            
            // Установка значений по умолчанию, если они не определены
            if (!_environmentVariables.ContainsKey("DEFAULT_PHOTO_URL"))
            {
                _environmentVariables["DEFAULT_PHOTO_URL"] = "https://example.com/default-photo.jpg";
            }
            
            if (!_environmentVariables.ContainsKey("README_URL"))
            {
                _environmentVariables["README_URL"] = "https://example.com/readme.pdf";
            }
        }

        private static void LoadEnvironmentVariables()
        {
            try
            {
                // Попытка загрузить переменные из .env файла
                string envPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env");
                if (File.Exists(envPath))
                {
                    foreach (var line in File.ReadAllLines(envPath))
                    {
                        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                            continue;

                        var parts = line.Split(new[] { '=' }, 2);
                        if (parts.Length != 2)
                            continue;

                        var key = parts[0].Trim();
                        var value = parts[1].Trim();
                        _environmentVariables[key] = value;
                    }
                }
                
                // Загрузка переменных из системных переменных окружения
                foreach (var key in Environment.GetEnvironmentVariables().Keys)
                {
                    var value = Environment.GetEnvironmentVariable(key.ToString());
                    if (!string.IsNullOrEmpty(value))
                    {
                        _environmentVariables[key.ToString()] = value;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке переменных окружения: {ex.Message}");
            }
        }

        public static string GetConnectionString()
        {
            return GetValue("DB_CONNECTION_STRING", "");
        }

        public static string GetDefaultPhotoUrl()
        {
            return GetValue("DEFAULT_PHOTO_URL");
        }

        public static string GetReadmeUrl()
        {
            return GetValue("README_URL");
        }

        public static string GetValue(string key, string defaultValue = null)
        {
            if (_environmentVariables.TryGetValue(key, out string value))
            {
                return value;
            }
            
            return defaultValue;
        }
    }
}