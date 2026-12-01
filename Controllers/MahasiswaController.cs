using SistemAkademik.Models;

namespace SistemAkademik.Controllers;

public class MahasiswaController
{
    public static List<Mahasiswa> ListMahasiswa { get; } = new();

    public void MenuUtama()
    {
        throw new NotImplementedException();
    }

    public void Tampilkan()
    {
        throw new NotImplementedException();
    }

    public void TampilkanPerProdi(string kodeProdi)
    {
        throw new NotImplementedException();
    }

    // Gunakan tahun penuh, misalnya 2026 untuk NIM yang diawali 26.
    public void TampilkanPerAngkatan(int tahunAngkatan)
    {
        throw new NotImplementedException();
    }

    public void Tambah()
    {
        throw new NotImplementedException();
    }

    public void Ubah(string nim)
    {
        throw new NotImplementedException();
    }

    // Catatan KRS dengan nilai yang masih kosong juga mencegah penghapusan.
    public void Hapus(string nim)
    {
        throw new NotImplementedException();
    }
}
