// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        CovidConfig covidConfig = new CovidConfig();

        Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {covidConfig.config.satuan_suhu}: ");
        double suhu = Convert.ToDouble(Console.ReadLine());

        Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
        int hariDeman = Convert.ToInt32(Console.ReadLine());

        bool cekSuhu = false;
        if (covidConfig.config.satuan_suhu == "celcius")
        {
            if (suhu >= 36.5 && suhu <= 37.5) cekSuhu = true;
        }
        else if (covidConfig.config.satuan_suhu == "fahrenheit")
        {
            if (suhu >= 97.7 && suhu <= 99.5) cekSuhu = true;
        }

        bool cekHari = hariDeman < covidConfig.config.batas_hari_demam;

        if (cekSuhu && cekHari)
        {
            Console.WriteLine("\n" + covidConfig.config.pesan_diterima);
        }
        else
        {
            Console.WriteLine("\n" + covidConfig.config.pesan_ditolak);
        }

        Console.WriteLine("\n--- Mengubah Satuan Konfigurasi ---");
        covidConfig.UbahSatuan();
        Console.WriteLine($"Satuan sekarang telah diubah menjadi: {covidConfig.config.satuan_suhu}");
    }
}