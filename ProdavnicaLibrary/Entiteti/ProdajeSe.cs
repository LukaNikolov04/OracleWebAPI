namespace ProdavnicaLibrary.Entiteti
{
    public class ProdajeSe
    {
        public virtual int Id { get; set; }

        public virtual Proizvod ProdajeProzivod { get; set; }
        public virtual Odeljenje ProdajeOdeljenje { get; set; }
    }
}
