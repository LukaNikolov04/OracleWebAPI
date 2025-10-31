using ProdavnicaLibrary.Entiteti;

namespace ProdavnicaLibrary.DTOs
{
    public class ProdajeSeView
    {
        public int Id { get; set; }
        public ProizvodView ProdajeProzivod { get; set; }
        public OdeljenjeView ProdajeOdeljenje { get; set; }

        public ProdajeSeView()
        {
        }

        public ProdajeSeView(ProdajeSe p)
        {
            Id = p.Id;
            ProdajeProzivod = new ProizvodView(p.ProdajeProzivod);
            ProdajeOdeljenje = new OdeljenjeView(p.ProdajeOdeljenje);
        }
    }
}
