using ProdavnicaLibrary.Entiteti;
using System;

namespace ProdavnicaLibrary.DTOs
{
    public class SefujeView
    {
        public int Id { get; set; }
        public DateTime DatumPostavljenja { get; set; }
        public SefView Upravnik { get; set; }
        public ProdavnicaView Upravlja { get; set; }

        public SefujeView()
        {
        }

        public SefujeView(Sefuje s)
        {
            Id = s.Id;
            DatumPostavljenja = s.DatumPostavljenja;
            Upravnik = new SefView(s.Upravnik);
            Upravlja = new ProdavnicaView(s.Upravlja);
        }
    }
}
