using System;
using System.IO;
using System.Text.Json;

public class CovidConfig
{
    public Config config;
    private const string filePath = "covid_config.json";

    public CovidConfig()
    {
        ReadConfig();
    }

    private void ReadConfig()
    {
        if (File.Exists(filePath))
        {
            string jsonString = File.ReadAllText(filePath);
            config = JsonSerializer.Deserialize<Config>(jsonString);
        }
        else
        {
            config = new Config(
                "celcius",
                14,
                "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                "Anda dipersilahkan untuk masuk ke dalam gedung ini"
            );
            WriteConfig();
        }
    }

    private void WriteConfig()
    {
        JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(config, options);
        File.WriteAllText(filePath, jsonString);
    }

    public void UbahSatuan()
    { 
        if (config.satuan_suhu == "celcius")
        {
            config.satuan_suhu = "fahrenheit";
        }
        else
        {
            config.satuan_suhu = "celcius";
        }

        WriteConfig();
    }
}