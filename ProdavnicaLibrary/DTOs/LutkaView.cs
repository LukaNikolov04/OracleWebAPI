using ProdavnicaLibrary.Entiteti;

namespace ProdavnicaLibrary.DTOs
{
    public class LutkaView : ProizvodView
    {
        public string Ime { get; set; }
        public string Govori { get; set; }
        public string OsetljivaDodir { get; set; }

        public LutkaView()
        {
        }

        public LutkaView(Lutka l) : base(l)
        {
            Ime = l.Ime;
            Govori = l.Govori;
            OsetljivaDodir = l.OsetljivaDodir;
        }
    }
}
