using System;
using System.Collections.Generic;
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
