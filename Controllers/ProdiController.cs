using SistemAkademik.Models;

namespace SistemAkademik.Controllers;

public class ProdiController
{
    public static List<Prodi> ListProdi { get; } = new();

    public void MenuUtama()
    {
        throw new NotImplementedException();
    }

    public void Tampilkan()
    {
        throw new NotImplementedException();
    }

    public void Tambah()
    {
        throw new NotImplementedException();
    }

    public void Ubah(string kodeProdi)
    {
        throw new NotImplementedException();
    }

    // Tolak penghapusan bila prodi masih dipakai mahasiswa, dosen, atau mata kuliah.
    public void Hapus(string kodeProdi)
    {
        throw new NotImplementedException();
    }
}
