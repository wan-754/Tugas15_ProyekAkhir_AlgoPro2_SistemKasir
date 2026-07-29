using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SistemKasir
{
        public interface IDiskon
    {
        decimal HitungDiskon(int qty);
    }

    public abstract class Produk
    {
        public string Kode { get; set; }
        public string Nama { get; set; }
        public decimal Harga { get; set; }
        public int Stok { get; set; }

        protected Produk(string kode, string nama, decimal harga, int stok)
        {
            Kode = kode;
            Nama = nama;
            Harga = harga;
            Stok = stok;
        }

        public abstract string InfoProduk();

        public virtual string Kategori() => "Umum";

        public override string ToString()
        {
            return $"{Kode,-6} | {Nama,-20} | Rp{Harga,10:N0} | Stok: {Stok,3} | {Kategori()}";
        }
    }

    public class ProdukMakanan : Produk, IDiskon
    {
        public ProdukMakanan(string kode, string nama, decimal harga, int stok)
            : base(kode, nama, harga, stok) { }

        public override string InfoProduk()
        {
            return $"[MAKANAN] {Nama} - Rp{Harga:N0}/pcs (Beli >=5 diskon 10%)";
        }

        public override string Kategori() => "Makanan";

        public decimal HitungDiskon(int qty)
        {
            if (qty >= 5)
                return Harga * qty * 0.10m;
            return 0m;
        }
    }

    public class ProdukMinuman : Produk, IDiskon
    {
        public ProdukMinuman(string kode, string nama, decimal harga, int stok)
            : base(kode, nama, harga, stok) { }

        public override string InfoProduk()
        {
            return $"[MINUMAN] {Nama} - Rp{Harga:N0}/pcs (Beli >=3 diskon 5%)";
        }

        public override string Kategori() => "Minuman";

        public decimal HitungDiskon(int qty)
        {
            if (qty >= 3)
                return Harga * qty * 0.05m;
            return 0m;
        }
    }

    public class ProdukKebutuhan : Produk
    {
        public ProdukKebutuhan(string kode, string nama, decimal harga, int stok)
            : base(kode, nama, harga, stok) { }

        public override string InfoProduk()
        {
            return $"[KEBUTUHAN] {Nama} - Rp{Harga:N0}/pcs (Tanpa diskon)";
        }

        public override string Kategori() => "Kebutuhan Harian";
    }

    public class ItemTransaksi
    {
        public Produk ProdukDibeli { get; }
        public int Jumlah { get; }

        public ItemTransaksi(Produk produk, int jumlah)
        {
            ProdukDibeli = produk;
            Jumlah = jumlah;
        }

        public decimal SubtotalKotor => ProdukDibeli.Harga * Jumlah;
        public decimal Diskon
        {
            get
            {
                if (ProdukDibeli is IDiskon produkDiskon)
                    return produkDiskon.HitungDiskon(Jumlah);
                return 0m;
            }
        }

        public decimal SubtotalBersih => SubtotalKotor - Diskon;
    }
    public class MesinKasir
    {
        private readonly List<Produk> _daftarProduk = new List<Produk>();
        private readonly List<ItemTransaksi> _keranjang = new List<ItemTransaksi>();

        private const string LOG_FILE = "riwayat_transaksi.txt";

        public MesinKasir()
        {
            SeedProduk();
        }
        private void SeedProduk()
        {
            _daftarProduk.Add(new ProdukMakanan("MK01", "Roti Coklat", 8000, 50));
            _daftarProduk.Add(new ProdukMakanan("MK02", "Keripik Singkong", 12000, 40));
            _daftarProduk.Add(new ProdukMinuman("MN01", "Teh Botol", 5000, 60));
            _daftarProduk.Add(new ProdukMinuman("MN02", "Kopi Kaleng", 9000, 35));
            _daftarProduk.Add(new ProdukKebutuhan("KB01", "Sabun Mandi", 6000, 25));
            _daftarProduk.Add(new ProdukKebutuhan("KB02", "Sikat Gigi", 4000, 30));
        }

        public void Jalankan()
        {
            bool berjalan = true;
            while (berjalan)
            {
                TampilkanMenu();
                string pilihan = Console.ReadLine();

                try
                {
                    switch (pilihan)
                    {
                        case "1": TampilkanDaftarProduk(); break;
                        case "2": TambahKeKeranjang(); break;
                        case "3": TampilkanKeranjang(); break;
                        case "4": Checkout(); break;
                        case "5": TampilkanRiwayat(); break;
                        case "6":
                            berjalan = false;
                            Console.WriteLine("Terima kasih! Sampai jumpa.");
                            break;
                        default:
                            Console.WriteLine(">> Pilihan tidak dikenali, coba lagi.\n");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($">> Terjadi kesalahan tak terduga: {ex.Message}");
                    Console.WriteLine(">> Silakan coba lagi.\n");
                }
            }
        }

        private void TampilkanMenu()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("        SISTEM INFORMASI KASIR");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Lihat Daftar Produk");
            Console.WriteLine("2. Tambah Produk ke Keranjang");
            Console.WriteLine("3. Lihat Keranjang Belanja");
            Console.WriteLine("4. Checkout / Bayar");
            Console.WriteLine("5. Lihat Riwayat Transaksi");
            Console.WriteLine("6. Keluar");
            Console.Write("Pilih menu (1-6): ");
        }

        private void TampilkanDaftarProduk()
        {
            Console.WriteLine("\n--- DAFTAR PRODUK ---");
            foreach (Produk p in _daftarProduk)
            {
                Console.WriteLine($"{p.Kode} | {p.InfoProduk()} | Stok: {p.Stok}");
            }
            Console.WriteLine();
        }

        private void TambahKeKeranjang()
        {
            TampilkanDaftarProduk();
            Console.Write("Masukkan kode produk: ");
            string kode = Console.ReadLine()?.Trim().ToUpper();

            Produk produk = _daftarProduk.FirstOrDefault(p => p.Kode == kode);
            if (produk == null)
            {
                Console.WriteLine(">> Kode produk tidak ditemukan.\n");
                return;
            }

            Console.Write($"Masukkan jumlah beli untuk {produk.Nama}: ");
            string inputJumlah = Console.ReadLine();

            try
            {
                int jumlah = int.Parse(inputJumlah);

                if (jumlah <= 0)
                    throw new ArgumentException("Jumlah harus lebih besar dari 0.");

                if (jumlah > produk.Stok)
                    throw new InvalidOperationException(
                        $"Stok tidak cukup. Stok tersedia: {produk.Stok}.");

                _keranjang.Add(new ItemTransaksi(produk, jumlah));
                produk.Stok -= jumlah;
                Console.WriteLine($">> {jumlah}x {produk.Nama} ditambahkan ke keranjang.\n");
            }
            catch (FormatException)
            {
                Console.WriteLine(">> Input jumlah harus berupa angka. Silakan coba lagi.\n");
            }
            catch (OverflowException)
            {
                Console.WriteLine(">> Angka yang dimasukkan terlalu besar.\n");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($">> {ex.Message}\n");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($">> {ex.Message}\n");
            }
        }

        private void TampilkanKeranjang()
        {
            if (_keranjang.Count == 0)
            {
                Console.WriteLine(">> Keranjang masih kosong.\n");
                return;
            }

            Console.WriteLine("\n--- KERANJANG BELANJA ---");
            decimal totalKotor = 0, totalDiskon = 0;

            foreach (var item in _keranjang)
            {
                Console.WriteLine(
                    $"{item.ProdukDibeli.Nama,-20} x{item.Jumlah,-3} " +
                    $"Rp{item.SubtotalKotor,10:N0}  Diskon: Rp{item.Diskon,8:N0}  " +
                    $"= Rp{item.SubtotalBersih,10:N0}");

                totalKotor += item.SubtotalKotor;
                totalDiskon += item.Diskon;
            }

            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Total sebelum diskon : Rp{totalKotor:N0}");
            Console.WriteLine($"Total diskon         : Rp{totalDiskon:N0}");
            Console.WriteLine($"Total bayar          : Rp{(totalKotor - totalDiskon):N0}\n");
        }

        private void Checkout()
        {
            if (_keranjang.Count == 0)
            {
                Console.WriteLine(">> Keranjang kosong, tidak ada yang bisa dibayar.\n");
                return;
            }

            TampilkanKeranjang();

            decimal totalBayar = _keranjang.Sum(i => i.SubtotalBersih);

            Console.Write("Masukkan uang bayar: Rp");
            string inputBayar = Console.ReadLine();

            try
            {
                decimal uangBayar = decimal.Parse(inputBayar);

                if (uangBayar < totalBayar)
                    throw new ArgumentException(
                        $"Uang tidak cukup. Kurang Rp{(totalBayar - uangBayar):N0}.");

                decimal kembalian = uangBayar - totalBayar;

                Console.WriteLine($">> Pembayaran berhasil! Kembalian: Rp{kembalian:N0}\n");

                SimpanLogTransaksi(totalBayar, uangBayar, kembalian);
                _keranjang.Clear();
            }
            catch (FormatException)
            {
                Console.WriteLine(">> Input uang harus berupa angka.\n");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($">> {ex.Message}\n");
            }
        }
        private void SimpanLogTransaksi(decimal total, decimal bayar, decimal kembalian)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(LOG_FILE, append: true))
                {
                    sw.WriteLine($"===== TRANSAKSI {DateTime.Now:dd-MM-yyyy HH:mm:ss} =====");
                    foreach (var item in _keranjang)
                    {
                        sw.WriteLine(
                            $"{item.ProdukDibeli.Nama} x{item.Jumlah} " +
                            $"= Rp{item.SubtotalBersih:N0} (diskon Rp{item.Diskon:N0})");
                    }
                    sw.WriteLine($"Total Bayar : Rp{total:N0}");
                    sw.WriteLine($"Uang Diberikan : Rp{bayar:N0}");
                    sw.WriteLine($"Kembalian : Rp{kembalian:N0}");
                    sw.WriteLine();
                }
                Console.WriteLine(">> Struk transaksi berhasil disimpan ke " + LOG_FILE + "\n");
            }
            catch (IOException ex)
            {
                Console.WriteLine($">> Gagal menyimpan log transaksi: {ex.Message}\n");
            }
        }

        private void TampilkanRiwayat()
        {
            try
            {
                if (!File.Exists(LOG_FILE))
                {
                    Console.WriteLine(">> Belum ada riwayat transaksi.\n");
                    return;
                }

                Console.WriteLine("\n--- RIWAYAT TRANSAKSI ---");
                string isi = File.ReadAllText(LOG_FILE);
                Console.WriteLine(isi);
            }
            catch (IOException ex)
            {
                Console.WriteLine($">> Gagal membaca file riwayat: {ex.Message}\n");
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            MesinKasir kasir = new MesinKasir();
            kasir.Jalankan();
        }
    }
}
