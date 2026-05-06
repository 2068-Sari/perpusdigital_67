// ABSTRACT
public abstract class Koleksi
{
    public string Judul { get; set; }
    public int TahunTerbit { get; set; }

    public Koleksi(string judul, int tahunTerbit)
    {
        Judul = judul;
        TahunTerbit = tahunTerbit;
    }

    public void TampilkanData()
    {
        Console.WriteLine($"Judul: {Judul}, Tahun: {TahunTerbit}");
    }

    public abstract void TampilkanInfo();
}

// TURUNAN
public class Buku : Koleksi
{
    public Buku(string judul, int tahun) : base(judul, tahun) { }

    public override void TampilkanInfo()
    {
        Console.WriteLine("Jenis: Buku");
    }
}

public class Majalah : Koleksi
{
    public Majalah(string judul, int tahun) : base(judul, tahun) { }

    public override void TampilkanInfo()
    {
        Console.WriteLine("Jenis: Majalah");
    }
}

// INTERFACE
public interface IPinjam
{
    void Pinjam();
    void Kembalikan();
}

// ASSOCIATION
public class Anggota
{
    public string Nama { get; set; }

    public Anggota(string nama)
    {
        Nama = nama;
    }
}

// COMPOSITION
public class DetailPeminjaman
{
    public Koleksi Item { get; set; }

    public DetailPeminjaman(Koleksi item)
    {
        Item = item;
    }
}

// AGGREGATION + COMPOSITION
public class Peminjaman : IPinjam
{
    public Anggota Anggota { get; set; }
    public List<DetailPeminjaman> Details { get; set; }

    public Peminjaman(Anggota anggota)
    {
        Anggota = anggota;
        Details = new List<DetailPeminjaman>();
    }

    public void TambahItem(Koleksi item)
    {
        Details.Add(new DetailPeminjaman(item));
    }

    public void Pinjam()
    {
        Console.WriteLine($"{Anggota.Nama} meminjam:\n");

        foreach (var d in Details)
        {
            d.Item.TampilkanData();
            d.Item.TampilkanInfo();
            Console.WriteLine("------------------");
        }
    }

    public void Kembalikan()
    {
        Console.WriteLine($"{Anggota.Nama} mengembalikan semua item.");
        Details.Clear();
    }
}

// MAIN
class Program
{
    static void Main()
    {
        Anggota anggota = new Anggota("Budi");

        Buku buku1 = new Buku("Pemrograman C#", 2022);
        Majalah majalah1 = new Majalah("Teknologi AI", 2023);

        Peminjaman pinjam = new Peminjaman(anggota);

        pinjam.TambahItem(buku1);
        pinjam.TambahItem(majalah1);

        pinjam.Pinjam();
        pinjam.Kembalikan();
    }
}