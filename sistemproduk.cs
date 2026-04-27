using System;
using System.Collections.Generic;

namespace SistemProdukToko
{
    public class Produk
    {
        public string nama { get; set; }
        public double harga { get; set; }

        public Produk(string nama, double harga)
        {
            this.nama = nama;
            this.harga = harga;
        }
        public virtual void InfoProduk()
        {
            Console.WriteLine($"Nama Produk : {nama}");
            Console.WriteLine($"Harga       : Rp{harga}");
        }
        public virtual void Kategori()
        {
            Console.WriteLine("Kategori    : Produk Umum");
        }
    }

    public class Elektronik : Produk
    {
        public int garansi { get; set; }

        public Elektronik(string nama, double harga, int garansi) : base(nama, harga)
        {
            this.garansi = garansi;
        }

        public void CekGaransi()
        {
            Console.WriteLine($"Masa Garansi: {garansi} bulan");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori    : Elektronik");
        }
    }

    public class Makanan : Produk
    {
        public DateTime tanggalKadaluarsa { get; set; }

        public Makanan(string nama, double harga, DateTime tanggalKadaluarsa) : base(nama, harga)
        {
            this.tanggalKadaluarsa = tanggalKadaluarsa;
        }

        public void CekKadaluarsa()
        {
            Console.WriteLine($"Kadaluarsa  : {tanggalKadaluarsa.ToShortDateString()}");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori    : Makanan");
        }
    }

    public class Laptop : Elektronik
    {
        public Laptop(string nama, double harga, int garansi) : base(nama, harga, garansi) { }

        public void InstallSoftware()
        {
            Console.WriteLine($"[Sistem] Menginstall software pada laptop {nama}...");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori    : Elektronik -> Laptop");
        }
    }

    public class HP : Elektronik
    {
        public HP(string nama, double harga, int garansi) : base(nama, harga, garansi) { }

        public void Telepon()
        {
            Console.WriteLine($"[Sistem] Melakukan panggilan telepon dari HP {nama}...");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori    : Elektronik -> HP");
        }
    }

    public class Snack : Makanan
    {
        public Snack(string nama, double harga, DateTime tanggalKadaluarsa) : base(nama, harga, tanggalKadaluarsa) { }

        public void Makan()
        {
            Console.WriteLine($"[Sistem] Membuka dan memakan snack {nama}. nyam nyam yummie abis!");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori    : Makanan -> Snack");
        }
    }

    public class Minuman : Makanan
    {
        public Minuman(string nama, double harga, DateTime tanggalKadaluarsa) : base(nama, harga, tanggalKadaluarsa) { }

        public void Dinginkan()
        {
            Console.WriteLine($"[Sistem] Memasukkan minuman {nama} ke dalam kulkas.");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori    : Makanan -> Minuman");
        }
    }

    public class Toko
    {
        // Perubahan dilakukan di sini: mengubah public menjadi private
        private List<Produk> daftarProduk = new List<Produk>();

        public void TambahProduk(Produk produk)
        {
            daftarProduk.Add(produk);
            Console.WriteLine($"[INFO] {produk.nama} berhasil ditambahkan ke rak toko.");
        }

        public void DaftarProduk()
        {
            Console.WriteLine("\n=== DAFTAR PRODUK TOKO ===");
            foreach (var p in daftarProduk)
            {
                p.InfoProduk();
                p.Kategori();
                Console.WriteLine("--------------------------");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Toko tokoKita = new Toko();
            Console.WriteLine("--- Proses Penambahan Produk ---");

            Laptop laptopAsus = new Laptop("Asus ROG", 25000000, 24);
            HP hpSamsung = new HP("Samsung Galaxy S24", 15000000, 12);
            Snack chitato = new Snack("Chitato Sapi Panggang", 12000, new DateTime(2026, 12, 10));
            Minuman pocari = new Minuman("Pocari Sweat", 8000, new DateTime(2027, 5, 20));

            tokoKita.TambahProduk(laptopAsus);
            tokoKita.TambahProduk(hpSamsung);
            tokoKita.TambahProduk(chitato);
            tokoKita.TambahProduk(pocari);

            tokoKita.DaftarProduk();

            Console.WriteLine("\n--- Test Fitur Khusus ---");
            laptopAsus.InstallSoftware();
            laptopAsus.CekGaransi();
            hpSamsung.Telepon();
            chitato.Makan();
            chitato.CekKadaluarsa();
            pocari.Dinginkan();

            Console.WriteLine("\n--- Output Soal 5 ---");
            Produk produkRandom = new HP("iPhone 15", 14000000, 12);
            produkRandom.Kategori();

            Console.ReadLine();
        }
    }
}