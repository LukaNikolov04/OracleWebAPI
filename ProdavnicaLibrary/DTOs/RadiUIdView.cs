using ProdavnicaLibrary.Entiteti;

namespace ProdavnicaLibrary.DTOs
{
    public class RadiUIdView
    {
        public RadnikView RadnikRadiU { get; set; }
        public ProdavnicaView RadiUProdavnica { get; set; }

        public RadiUIdView()
        {
        }

        public RadiUIdView(RadiUId r)
        {
            RadnikRadiU = new RadnikView(r.RadnikRadiU);
            RadiUProdavnica = new ProdavnicaView(r.RadiUProdavnica);
        }
    }
}
