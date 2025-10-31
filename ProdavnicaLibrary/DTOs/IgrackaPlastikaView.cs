using ProdavnicaLibrary.Entiteti;

namespace ProdavnicaLibrary.DTOs
{
    public class IgrackaPlastikaView : ProizvodView
    {
        public int Uzrast { get; set; }
        public string Vodootporna { get; set; }
        public string Lomljiva { get; set; }

        public IgrackaPlastikaView()
        {
        }

        public IgrackaPlastikaView(IgrackaPlastika i) : base(i)
        {
            Uzrast = i.Uzrast;
            Vodootporna = i.Vodootporna;
            Lomljiva = i.Lomljiva;
        }
    }
}
