namespace ProdavnicaLibrary.Entiteti
{
    public class Lutka : Proizvod
    {
        public virtual string Ime { get; set; }
        public virtual string Govori { get; set; }
        public virtual string OsetljivaDodir { get; set; }
    }
}
