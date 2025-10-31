using ProdavnicaLibrary.Entiteti;

namespace ProdavnicaLibrary.DTOs
{
    public class DodatakZaLutkuView : ProizvodView
    {
        public string NazivDodatka { get; set; }
        public string TipDodatka { get; set; }

        public DodatakZaLutkuView()
        {
        }

        public DodatakZaLutkuView(DodatakZaLutku dzl) : base(dzl)
        {
            NazivDodatka = dzl.NazivDodatka;
            TipDodatka = dzl.TipDodatka;
        }
    }
}
