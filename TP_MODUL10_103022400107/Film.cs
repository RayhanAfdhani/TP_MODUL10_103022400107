namespace TP_MODUL10_103022400107
{
    public class film
    {
        public string Judul { get; set; }
        public string Sutradara { get; set; }
        public string Tahun { get; set; }
        public string Genre { get; set; }
        public string Rating { get; set; }

        public film(string judul, string sutradara, string tahun, string genre, string rating)
        {
            Judul = judul;
            Sutradara = sutradara;
            Tahun = tahun;
            Genre = genre;
            Rating = rating;
        }
    }
}