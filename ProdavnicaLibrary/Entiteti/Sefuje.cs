using System;

namespace ProdavnicaLibrary.Entiteti
{
    public class Sefuje
    {
        public virtual int Id { get; set; }
        public virtual DateTime DatumPostavljenja { get; set; }

        public virtual Sef Upravnik { get; set; }
        public virtual Prodavnica Upravlja { get; set; }
    }
}
