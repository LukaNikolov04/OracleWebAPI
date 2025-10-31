using ProdavnicaLibrary.Entiteti;

namespace ProdavnicaLibrary.DTOs
{
    public class AutomobilView : ProizvodView
    {
        public string NazivSerije { get; set; }
        public string Baterije { get; set; }

        public AutomobilView()
        {
        }

        public AutomobilView(Automobil a) : base(a)
        {
            NazivSerije = a.NazivSerije;
            Baterije = a.Baterije;
        }
    }
}
