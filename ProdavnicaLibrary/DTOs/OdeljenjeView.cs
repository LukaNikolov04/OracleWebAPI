using ProdavnicaLibrary.Entiteti;

namespace ProdavnicaLibrary.DTOs
{
    public class OdeljenjeView
    {
        public int OdeljenjeId { get; set; }
        public string Lokacija { get; set; }
        public string NazivProdavnice { get; set; }
        public ProdavnicaView Prodavnica { get; set; }
        public int BrojProizvoda { get; set; }
        public int BrojKasa { get; set; }
        public string InfoPult { get; set; }

        public OdeljenjeView()
        {
        }

        public OdeljenjeView(Odeljenje o)
        {
            OdeljenjeId = o.Id;
            Lokacija = o.Lokacija;
            NazivProdavnice = o.PripadaProdavnici.Naziv;
            BrojProizvoda = o.ProdajeSeProizvod.Count;
            InfoPult = o.InfoPult;
        }
    }
}
