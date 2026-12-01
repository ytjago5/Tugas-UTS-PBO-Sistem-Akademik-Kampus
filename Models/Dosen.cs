namespace SistemAkademik.Models;

public class Dosen
{
    public string Nidn { get; set; } = string.Empty;
    public string NamaLengkap { get; set; } = string.Empty;
    public bool JenisKelamin { get; set; } 
    public DateTime TangalLahir { get; set; }
    public string KodeProdi { get; set; } = string.Empty;
}
