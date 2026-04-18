using System;

class Program
{
    static void Main(string[] args)
    {
        int kodeBarang, jumlah;
        string namaBarang = "";
        int harga = 0;
        int total = 0;

        Console.WriteLine("=== APLIKASI KASIR SEDERHANA ===");
        Console.WriteLine("DAFTAR BARANG:");
        Console.WriteLine("001 - Beras (Rp12000)");
        Console.WriteLine("002 - Gula (Rp14000)");
        Console.WriteLine("003 - Telur (Rp20000)");
        Console.WriteLine("201 - Snack (Rp5000)");
        Console.WriteLine("202 - Es Krim (Rp8000)");
        Console.WriteLine("203 - Pulpen (Rp3000)");
        Console.WriteLine("204 - Pensil (Rp2000)");

        Console.Write("\nMasukkan kode barang: ");
        kodeBarang = int.Parse(Console.ReadLine());

        // SWITCH untuk menentukan barang
        switch (kodeBarang)
        {
            case 1:
                namaBarang = "Beras";
                harga = 12000;
                break;
            case 2:
                namaBarang = "Gula";
                harga = 14000;
                break;
            case 3:
                namaBarang = "Telur";
                harga = 20000;
                break;
            case 201:
                namaBarang = "Snack";
                harga = 5000;
                break;
            case 202:
                namaBarang = "Es Krim";
                harga = 8000;
                break;
            case 203:
                namaBarang = "Pulpen";
                harga = 3000;
                break;
            case 204:
                namaBarang = "Pensil";
                harga = 2000;
                break;
            default:
                Console.WriteLine("Kode tidak ditemukan!");
                return;
        }

        Console.Write("Masukkan jumlah beli: ");
        jumlah = int.Parse(Console.ReadLine());

        int subtotal = harga * jumlah;
        total += subtotal;

        Console.WriteLine("\n=== DETAIL PEMBELIAN ===");
        Console.WriteLine("Barang   : " + namaBarang);
        Console.WriteLine("Harga    : " + harga);
        Console.WriteLine("Jumlah   : " + jumlah);
        Console.WriteLine("Subtotal : " + subtotal);

        Console.WriteLine("\nTotal Pembelian: " + total);

        Console.Write("Masukkan pembayaran: ");
        int bayar = int.Parse(Console.ReadLine());

        int kembalian = bayar - total;

        Console.WriteLine("Kembalian: " + kembalian);

        Console.WriteLine("\n=== TERIMA KASIH ===");
    }
}