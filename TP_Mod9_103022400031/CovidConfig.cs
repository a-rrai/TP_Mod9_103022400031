using System;
using System.IO;
using System.Text.Json;

public class Config
{
    public string satuan_suhu { get; set; }
    public int batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }

    public Config() { }

    public Config(string satuan, int batas, string ditolak, string diterima)
    {
        satuan_suhu = satuan;
        batas_hari_demam = batas;
        pesan_ditolak = ditolak;
        pesan_diterima = diterima;
    }
}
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
        config.satuan_suhu = config.satuan_suhu == "celcius" ? "fahrenheit" : "celcius";
        WriteConfig();
    }
}
