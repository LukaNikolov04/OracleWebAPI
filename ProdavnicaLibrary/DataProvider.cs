using NHibernate;
using ProdavnicaLibrary.DTOs;
using ProdavnicaLibrary.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProdavnicaLibrary
{
    public class DataProvider
    {
        #region Odeljenja
        #region OdeljenjaDo5
        public static void ObrisiOdeljenje(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeDo5 odeljenje = s.Load<OdeljenjeDo5>(id);

                s.Delete(odeljenje);
                s.Flush();

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static OdeljenjeDo5View VratiOdeljenjaDo5(int id)
        {
            OdeljenjeDo5View o = new OdeljenjeDo5View();

            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeDo5 odeljenje = s.Load<OdeljenjeDo5>(id);

                o.OdeljenjeId = odeljenje.Id;
                o.Lokacija = odeljenje.Lokacija;
                o.BrojKasa = odeljenje.BrojKasa;
                o.InfoPult = odeljenje.InfoPult;

                s.Close();

            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return o;
        }

        public static List<OdeljenjeView> GetOdInfos(int prodavnicaId)
        {
            List<OdeljenjeView> odInfos = new List<OdeljenjeView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Odeljenje> odeljenja = from o in s.Query<Odeljenje>()
                                                   where o.PripadaProdavnici.Id == prodavnicaId
                                                   select o;

                foreach (Odeljenje o in odeljenja)
                {
                    odInfos.Add(new OdeljenjeView(o));
                }

                s.Close();

            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return odInfos;
        }

        public static List<OdeljenjeDo5View> VratiOdeljenjaDo5Prodavnice(int prodavnicaId)
        {
            List<OdeljenjeDo5View> odInfos = new List<OdeljenjeDo5View>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<OdeljenjeDo5> odeljenja = from o in s.Query<OdeljenjeDo5>()
                                                      where o.PripadaProdavnici.Id == prodavnicaId
                                                      select o;

                foreach (OdeljenjeDo5 o in odeljenja)
                {
                    var od5 = new OdeljenjeDo5View(o)
                    {
                        Prodavnica = new ProdavnicaView(o.PripadaProdavnici)
                    };

                    odInfos.Add(od5);
                }

                s.Close();

            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return odInfos;
        }

        public static void IzmeniOdeljenjeDo5(OdeljenjeDo5View odeljenje)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeDo5 o = s.Load<OdeljenjeDo5>(odeljenje.OdeljenjeId);

                o.Lokacija = odeljenje.Lokacija;
                o.BrojKasa = odeljenje.BrojKasa;
                o.InfoPult = odeljenje.InfoPult;

                s.SaveOrUpdate(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void SacuvajOdeljenjeDo5BezProdavnice(OdeljenjeDo5View odeljenje)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeDo5 o = new OdeljenjeDo5
                {
                    Lokacija = odeljenje.Lokacija,
                    BrojKasa = odeljenje.BrojKasa,
                    InfoPult = odeljenje.InfoPult
                };

                s.Save(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void PoveziOdeljenjeDo5IProdavnicu(int odeljenjeID, int prodavnicaID)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeDo5 odeljenje = s.Load<OdeljenjeDo5>(odeljenjeID);
                Prodavnica prodavnica = s.Load<Prodavnica>(prodavnicaID);

                odeljenje.PripadaProdavnici = prodavnica;

                s.Update(odeljenje);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void SacuvajOdeljenjeDo5(OdeljenjeDo5View odeljenje)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeDo5 o = new OdeljenjeDo5();
                Prodavnica p = s.Load<Prodavnica>(odeljenje.Prodavnica.Id);

                o.Lokacija = odeljenje.Lokacija;
                o.BrojKasa = odeljenje.BrojKasa;
                o.InfoPult = odeljenje.InfoPult;
                o.PripadaProdavnici = p;

                s.Save(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }
        #endregion

        #region OdeljenjaOd6Do15
        public static void ObrisiOdeljenjeOd6Do15(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOd6Do15 odeljenje = s.Load<OdeljenjeOd6Do15>(id);

                s.Delete(odeljenje);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static OdeljenjeOd6Do15View VratiOdeljenjaOd6Do15(int id)
        {
            OdeljenjeOd6Do15View o = new OdeljenjeOd6Do15View();

            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOd6Do15 odeljenje = s.Load<OdeljenjeOd6Do15>(id);

                o.OdeljenjeId = odeljenje.Id;
                o.Lokacija = odeljenje.Lokacija;
                o.BrojKasa = odeljenje.BrojKasa;
                o.InfoPult = odeljenje.InfoPult;

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return o;
        }

        public static List<OdeljenjeOd6Do15View> VratiOdeljenjaOd6Do15Prodavnice(int prodavnicaId)
        {
            List<OdeljenjeOd6Do15View> odInfos = new List<OdeljenjeOd6Do15View>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<OdeljenjeOd6Do15> odeljenja = from o in s.Query<OdeljenjeOd6Do15>()
                                                          where o.PripadaProdavnici.Id == prodavnicaId
                                                          select o;

                foreach (OdeljenjeOd6Do15 o in odeljenja)
                {
                    odInfos.Add(new OdeljenjeOd6Do15View(o));
                }

                s.Close();

            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return odInfos;
        }

        public static void IzmeniOdeljenjeOd6Do15(OdeljenjeOd6Do15View odeljenje)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOd6Do15 o = s.Load<OdeljenjeOd6Do15>(odeljenje.OdeljenjeId);

                o.Lokacija = odeljenje.Lokacija;
                o.BrojKasa = odeljenje.BrojKasa;
                o.InfoPult = odeljenje.InfoPult;

                s.SaveOrUpdate(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void SacuvajOdeljenjeOd6Do15(OdeljenjeOd6Do15View odeljenje)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOd6Do15 o = new OdeljenjeOd6Do15();
                Prodavnica p = s.Load<Prodavnica>(odeljenje.Prodavnica.Id);

                o.Lokacija = odeljenje.Lokacija;
                o.BrojKasa = odeljenje.BrojKasa;
                o.InfoPult = odeljenje.InfoPult;
                o.PripadaProdavnici = p;

                s.SaveOrUpdate(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }
        #endregion

        #region OdeljenjeZaOdrasle
        public static void ObrisiOdeljenjeZaOdrsla(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOdrasli odeljenje = s.Load<OdeljenjeOdrasli>(id);

                s.Delete(odeljenje);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static OdeljenjeOdrasliView VratiOdeljenjaOdrasli(int id)
        {
            OdeljenjeOdrasliView o = new OdeljenjeOdrasliView();

            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOdrasli odeljenje = s.Load<OdeljenjeOdrasli>(id);

                o.OdeljenjeId = odeljenje.Id;
                o.Lokacija = odeljenje.Lokacija;
                o.BrojKasa = odeljenje.BrojKasa;
                o.InfoPult = odeljenje.InfoPult;

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return o;
        }

        public static List<OdeljenjeOdrasliView> VratiOdeljenjaOdrasliProdavnice(int prodavnicaId)
        {
            List<OdeljenjeOdrasliView> odInfos = new List<OdeljenjeOdrasliView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<OdeljenjeOdrasli> odeljenja = from o in s.Query<OdeljenjeOdrasli>()
                                                          where o.PripadaProdavnici.Id == prodavnicaId
                                                          select o;

                foreach (OdeljenjeOdrasli o in odeljenja)
                {
                    odInfos.Add(new OdeljenjeOdrasliView(o));
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return odInfos;
        }

        public static void IzmeniOdeljenjeOdrasli(OdeljenjeOdrasliView odeljenje)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOdrasli o = s.Load<OdeljenjeOdrasli>(odeljenje.OdeljenjeId);

                o.Lokacija = odeljenje.Lokacija;
                o.BrojKasa = odeljenje.BrojKasa;
                o.InfoPult = odeljenje.InfoPult;

                s.SaveOrUpdate(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void SacuvajOdeljenjeOdrasli(OdeljenjeOdrasliView odeljenje)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOdrasli o = new OdeljenjeOdrasli();
                Prodavnica p = s.Load<Prodavnica>(odeljenje.Prodavnica.Id);

                o.Lokacija = odeljenje.Lokacija;
                o.BrojKasa = odeljenje.BrojKasa;
                o.InfoPult = odeljenje.InfoPult;
                o.PripadaProdavnici = p;

                s.Save(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }
        #endregion
        #endregion

        #region Prodavnica
        public static List<ProdavnicaView> VratiSveProdavnice()
        {
            List<ProdavnicaView> prodavnice = new List<ProdavnicaView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Prodavnica> sveProdavnice = from o in s.Query<Prodavnica>()
                                                                 select o;

                foreach (Prodavnica p in sveProdavnice)
                {
                    prodavnice.Add(new ProdavnicaView(p));
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return prodavnice;
        }

        public static void DodajProdavnicu(ProdavnicaView p)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Prodavnica o = new Prodavnica
                {
                    Naziv = p.Naziv,
                    Adresa = p.Adresa,
                    BrojTelefona = p.BrojTelefona,
                    RadniDan = p.RadniDan,
                    Subota = p.Subota,
                    Nedelja = p.Nedelja
                };

                s.SaveOrUpdate(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static ProdavnicaView AzurirajProdavnicu(ProdavnicaView p)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Prodavnica o = s.Load<Prodavnica>(p.Id);
                o.Naziv = p.Naziv;
                o.Adresa = p.Adresa;
                o.BrojTelefona = p.BrojTelefona;
                o.RadniDan = p.RadniDan;
                o.Subota = p.Subota;
                o.Nedelja = p.Nedelja;

                s.Update(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return p;
        }

        public static ProdavnicaView VratiProdavnicu(int id)
        {
            ProdavnicaView prodavnicaView;

            try
            {
                ISession s = DataLayer.GetSession();

                Prodavnica o = s.Load<Prodavnica>(id);
                prodavnicaView = new ProdavnicaView(o);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return prodavnicaView;
        }

        public static void ObrisiProdavnicu(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Prodavnica o = s.Load<Prodavnica>(id);

                s.Delete(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }
        #endregion

        #region Radnici
        public static void DodajRadniOdnos(RadiUView radi)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                RadiU r = new RadiU
                {
                    Id = new RadiUId
                    {
                        RadiUProdavnica = s.Load<Prodavnica>(radi.Id.RadiUProdavnica.Id),
                        RadnikRadiU = s.Load<Radnik>(radi.Id.RadnikRadiU.Jbr)
                    },
                    DatumOd = radi.DatumOd,
                    DatumDo = radi.DatumDo
                };

                s.SaveOrUpdate(r);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static List<RadnikView> VratiSveRadnike()
        {
            List<RadnikView> radnici = new List<RadnikView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Radnik> sviRadnici = from o in s.Query<Radnik>()
                                                 select o;
                
                foreach (Radnik r in sviRadnici)
                {
                    // Radnici bez prodavnica
                    // radnici.Add(new RadnikView(r));

                    // Sa prodavnicama u kojima rade
                    var prodavnice = r.RadiUProdavnice;
                    var radnik = new RadnikView(r)
                    {
                        RadiUProdavnice = prodavnice.Select(p => new RadiUView(p)).ToList()
                    };
                    radnici.Add(radnik);
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return radnici;
        }

        public static List<RadnikView> VratiSveRadnikeProdavnice(int id)
        {
            List<RadnikView> radnici = new List<RadnikView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<RadiU> sviRadnici = from o in s.Query<RadiU>()
                                                where o.Id.RadiUProdavnica.Id == id
                                                select o;

                foreach (RadiU r in sviRadnici)
                {
                    radnici.Add(new RadnikView(r.Id.RadnikRadiU));
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return radnici;
        }

        public static void DodajRadnika(RadnikView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Radnik o = new Radnik
                {
                    Mbr = r.Mbr,
                    Ime = r.Ime,
                    SrednjeSlovo = r.SrednjeSlovo,
                    Prezime = r.Prezime,
                    DatumRodjenja = r.DatumRodjenja,
                    StrucnaSprema = r.StrucnaSpema
                };

                s.SaveOrUpdate(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static RadnikView AzurirajRadnika(RadnikView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Radnik o = s.Load<Radnik>(r.Jbr);

                o.Ime = r.Ime;
                o.SrednjeSlovo = r.SrednjeSlovo;
                o.Prezime = r.Prezime;
                o.DatumRodjenja = r.DatumRodjenja;
                o.StrucnaSprema = r.StrucnaSpema;
                // o.Sef = r.Sef;

                s.Update(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return r;
        }

        public static RadnikView VratiRadnika(int id)
        {
            RadnikView radnikView;

            try
            {
                ISession s = DataLayer.GetSession();

                Radnik r = s.Load<Radnik>(id);
                radnikView = new RadnikView(r);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return radnikView;
        }

        public static void ObrisiRadnikaIzSistema(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Radnik r = s.Load<Radnik>(id);
                r.Prodavnice.Clear();
                r.RadiUProdavnice.Clear(); //jedan radnik moze da radi i u vise prodavnica 

                s.Delete(r);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void ObrisiRadnika(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Radnik r = s.Load<Radnik>(id);
                r.Prodavnice.Clear();
                // r.RadiUProdavnice.Clear(); jedan radnik moze da radi i u vise prodavnica //ovo mozda nece biti potrebno

                s.Delete(r);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }
        #endregion

        #region RadiU
        public static List<RadiUView> VratiRadniOdnos(int idZaposlenog, int idProdavnice)
        {
            List<RadiUView> radi = new List<RadiUView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<RadiU> rad = from o in s.Query<RadiU>()
                                         where o.Id.RadnikRadiU.Jbr == idZaposlenog
                                         where o.Id.RadiUProdavnica.Id == idProdavnice
                                         select o;

                foreach (RadiU r in rad)
                {
                    radi.Add(new RadiUView(r));
                }

                s.Close();

            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return radi;
        }

        public static void IzmeniRadniOdnos(RadiUView rad)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                RadiUId id = new RadiUId
                {
                    RadnikRadiU = s.Load<Radnik>(rad.Id.RadnikRadiU.Jbr),
                    RadiUProdavnica = s.Load<Prodavnica>(rad.Id.RadiUProdavnica.Id)
                };

                RadiU o = s.Load<RadiU>(id);

                o.DatumOd = rad.DatumOd;
                o.DatumDo = rad.DatumDo;

                s.SaveOrUpdate(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }
        #endregion

        #region Proizvodi
        public static List<ProizvodView> VratiSveProizvode()
        {
            List<ProizvodView> proizvodi = new List<ProizvodView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Proizvod> sviProizvodi = from o in s.Query<Proizvod>()
                                                     select o;

                foreach (Proizvod p in sviProizvodi)
                {
                    proizvodi.Add(new ProizvodView(p));
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return proizvodi;
        }
        #endregion

        #region Sef
        public static List<SefView> VratiSveSefove()
        {
            List<SefView> radnici = new List<SefView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Sef> sviSefovi = from o in s.Query<Sef>()
                                             select o;

                foreach (Sef r in sviSefovi)
                {
                    radnici.Add(new SefView(r));
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return radnici;
        }

        public static List<SefujeView> VratiSveSefoveProdavnice(int id)
        {
            List<SefujeView> sefovanje = new List<SefujeView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Sefuje> sviSefovi = from o in s.Query<Sefuje>()
                                                where o.Upravlja.Id == id
                                                select o;

                foreach (Sefuje r in sviSefovi)
                {
                    SefView upravnik = VratiSefa(r.Upravnik.Jbr);
                    ProdavnicaView upravlja = VratiProdavnicu(r.Upravlja.Id);
                    sefovanje.Add(new SefujeView(r));
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return sefovanje;
        }

        public static void DodajSefOdnos(SefujeView sefuje)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Sefuje r = new Sefuje
                {
                    Upravlja = s.Load<Prodavnica>(sefuje.Upravlja.Id),
                    Upravnik = s.Load<Sef>(sefuje.Upravnik.Jbr), // OVDE JE GRESKA
                    DatumPostavljenja = sefuje.DatumPostavljenja
                };

                s.SaveOrUpdate(r);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void DodajSefa(SefView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Sef o = new Sef
                {
                    Mbr = r.Mbr,
                    Ime = r.Ime,
                    SrednjeSlovo = r.SrednjeSlovo,
                    Prezime = r.Prezime,
                    DatumRodjenja = r.DatumRodjenja,
                    StrucnaSprema = r.StrucnaSpema
                };

                s.SaveOrUpdate(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static SefView VratiSefa(int id)
        {
            SefView sefView;

            try
            {
                ISession s = DataLayer.GetSession();

                Sef sef = s.Load<Sef>(id);
                sefView = new SefView(sef);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return sefView;
        }

        public static RadnikView AzurirajSefa(RadnikView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Radnik o = s.Load<Radnik>(r.Jbr);

                o.Ime = r.Ime;
                o.SrednjeSlovo = r.SrednjeSlovo;
                o.Prezime = r.Prezime;
                o.DatumRodjenja = r.DatumRodjenja;
                o.StrucnaSprema = r.StrucnaSpema;
                // o.Sef = r.Sef;

                s.Update(o);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return r;
        }

        public static void ObrisiSefa(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Sefuje r = s.Load<Sefuje>(id);

                //r.RadiUProdavnice.Clear();
                //r.SefujeProdavnice.Clear();
                s.Delete(r);
                s.Flush();

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }
        #endregion

        #region Proizvodi
        public static List<ProizvodView> VratiSveProizvodeView()
        {
            List<ProizvodView> prodaja = new List<ProizvodView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Proizvod> proizvodi = from o in s.Query<Proizvod>()
                                                  select o;

                foreach (Proizvod p in proizvodi)
                {
                    ProizvodView proizvod = VratiProizvod(p.BarKod);
                    prodaja.Add(proizvod);
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return prodaja;
        }

        public static List<ProdajeSeView> VratiProizvodeOdeljenjaDo5(int odeljenjeId)
        {
            List<ProdajeSeView> prodaja = new List<ProdajeSeView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<ProdajeSe> proizvodi = from o in s.Query<ProdajeSe>()
                                                   where o.ProdajeOdeljenje.Id == odeljenjeId
                                                   select o;

                foreach (ProdajeSe p in proizvodi)
                {
                    ProizvodView proizvod = VratiProizvod(p.ProdajeProzivod.BarKod);
                    OdeljenjeDo5View odeljenje = VratiOdeljenjeDo5(p.ProdajeOdeljenje.Id);
                    prodaja.Add(new ProdajeSeView(p));
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return prodaja;
        }

        public static List<ProdajeSeView> VratiProizvodeOdeljenjaOd6Do15(int odeljenjeId)
        {
            List<ProdajeSeView> prodaja = new List<ProdajeSeView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<ProdajeSe> proizvodi = from o in s.Query<ProdajeSe>()
                                                   where o.ProdajeOdeljenje.Id == odeljenjeId
                                                   select o;

                foreach (ProdajeSe p in proizvodi)
                {
                    ProizvodView proizvod = VratiProizvod(p.ProdajeProzivod.BarKod);
                    OdeljenjeOd6Do15View odeljenje = VratiOdeljenjeOd6Do15(p.ProdajeOdeljenje.Id);
                    prodaja.Add(new ProdajeSeView(p));
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return prodaja;
        }

        public static List<ProdajeSeView> VratiProizvodeOdeljenjaOdraslih(int odeljenjeId)
        {
            List<ProdajeSeView> prodaja = new List<ProdajeSeView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<ProdajeSe> proizvodi = from o in s.Query<ProdajeSe>()
                                                   where o.ProdajeOdeljenje.Id == odeljenjeId
                                                   select o;

                foreach (ProdajeSe p in proizvodi)
                {
                    ProizvodView proizvod = VratiProizvod(p.ProdajeProzivod.BarKod);
                    OdeljenjeOdrasliView odeljenje = VratiOdeljenjeOdrasli(p.ProdajeOdeljenje.Id);
                    prodaja.Add(new ProdajeSeView(p));
                }

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return prodaja;
        }

        public static void ObrisiProizvod(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                ProdajeSe r = s.Load<ProdajeSe>(id);

                s.Delete(r);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static ProizvodView VratiProizvod(int id)
        {
            ProizvodView proizvodView;

            try
            {
                ISession s = DataLayer.GetSession();

                Proizvod p = s.Load<Proizvod>(id);
                proizvodView = new ProizvodView(p);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return proizvodView;
        }

        public static OdeljenjeDo5View VratiOdeljenjeDo5(int id)
        {
            OdeljenjeDo5View odeljenjeDo5View;

            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeDo5 o = s.Load<OdeljenjeDo5>(id);
                odeljenjeDo5View = new OdeljenjeDo5View(o);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return odeljenjeDo5View;
        }

        public static OdeljenjeOd6Do15View VratiOdeljenjeOd6Do15(int id)
        {
            OdeljenjeOd6Do15View odeljenjeOd6Do15View;

            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOd6Do15 o = s.Load<OdeljenjeOd6Do15>(id);
                odeljenjeOd6Do15View = new OdeljenjeOd6Do15View(o);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return odeljenjeOd6Do15View;
        }

        public static OdeljenjeOdrasliView VratiOdeljenjeOdrasli(int id)
        {
            OdeljenjeOdrasliView odeljenjeOdrasliView;

            try
            {
                ISession s = DataLayer.GetSession();

                OdeljenjeOdrasli o = s.Load<OdeljenjeOdrasli>(id);
                odeljenjeOdrasliView = new OdeljenjeOdrasliView(o);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return odeljenjeOdrasliView;
        }

        public static void SacuvajAutomobil(AutomobilView automobil)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Automobil a = new Automobil
                {
                    Tip = automobil.Tip,
                    Naziv = automobil.Naziv,
                    Proizvodjac = automobil.Proizvodjac,
                    NazivSerije = automobil.NazivSerije,
                    Baterije = automobil.Baterije
                };

                s.Save(a);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void SacuvajIgrackuPlastika(IgrackaPlastikaView igracka)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                IgrackaPlastika ip = new IgrackaPlastika
                {
                    Tip = igracka.Tip,
                    Naziv = igracka.Naziv,
                    Proizvodjac = igracka.Proizvodjac,
                    Uzrast = igracka.Uzrast,
                    Vodootporna = igracka.Vodootporna,
                    Lomljiva = igracka.Lomljiva
                };

                s.Save(ip);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void SacuvajVojnika(VojnikView vojnik)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Vojnik v = new Vojnik
                {
                    Tip = vojnik.Tip,
                    Naziv = vojnik.Naziv,
                    Proizvodjac = vojnik.Proizvodjac,
                    NazivSerije = vojnik.NazivSerije,
                    Baterije = vojnik.Baterije,
                    Metal = vojnik.Metal,
                    Plastika = vojnik.Plastika
                };

                s.Save(v);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static int SacuvajSlagalicu(SlagalicaView slagalica)
        {
            int id;

            try
            {
                ISession s = DataLayer.GetSession();

                Slagalica sl = new Slagalica
                {
                    Tip = slagalica.Tip,
                    Naziv = slagalica.Naziv,
                    Proizvodjac = slagalica.Proizvodjac,
                    BrojDelova = slagalica.BrojDelova,
                    Turisticka = slagalica.Turisticka,
                    Umetnicka = slagalica.Umetnicka,
                    Ilustracija = slagalica.Ilustracija
                };

                id = (int)s.Save(sl);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return id;
        }

        public static void SacuvajLutku(LutkaView lutka)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Lutka l = new Lutka
                {
                    Tip = lutka.Tip,
                    Naziv = lutka.Naziv,
                    Proizvodjac = lutka.Proizvodjac,
                    Ime = lutka.Ime,
                    Govori = lutka.Govori,
                    OsetljivaDodir = lutka.OsetljivaDodir
                };

                s.Save(l);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static void SacuvajDodatakZaLutku(DodatakZaLutkuView dodatak)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                DodatakZaLutku dzl = new DodatakZaLutku
                {
                    Tip = dodatak.Tip,
                    Naziv = dodatak.Naziv,
                    Proizvodjac = dodatak.Proizvodjac,
                    NazivDodatka = dodatak.NazivDodatka,
                    TipDodatka = dodatak.TipDodatka
                };

                s.Save(dzl);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }

        public static IgrackaPlastikaView VratiIgrackuPlastika(int id)
        {
            IgrackaPlastikaView igrackaPlastikaView;

            try
            {
                ISession s = DataLayer.GetSession();

                IgrackaPlastika ip = s.Load<IgrackaPlastika>(id);
                igrackaPlastikaView = new IgrackaPlastikaView(ip);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return igrackaPlastikaView;
        }

        public static IgrackaPlastikaView AzurirajIgrackuPlastika(IgrackaPlastikaView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                IgrackaPlastika ip = s.Load<IgrackaPlastika>(r.BarKod);

                ip.Naziv = r.Naziv;
                ip.Proizvodjac = r.Proizvodjac;
                ip.Uzrast = r.Uzrast;
                ip.Vodootporna = r.Vodootporna;
                ip.Lomljiva = r.Lomljiva;

                s.Update(ip);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return r;
        }

        public static AutomobilView VratiAutomobil(int id)
        {
            AutomobilView automobilView;

            try
            {
                ISession s = DataLayer.GetSession();

                Automobil a = s.Load<Automobil>(id);
                automobilView = new AutomobilView(a);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return automobilView;
        }

        public static AutomobilView AzurirajAutomobil(AutomobilView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Automobil a = s.Load<Automobil>(r.BarKod);

                a.Naziv = r.Naziv;
                a.Proizvodjac = r.Proizvodjac;
                a.NazivSerije = r.NazivSerije;
                a.Baterije = r.Baterije;

                s.Update(a);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return r;
        }

        public static VojnikView VratiVojnika(int id)
        {
            VojnikView vojnikView;

            try
            {
                ISession s = DataLayer.GetSession();

                Vojnik v = s.Load<Vojnik>(id);
                vojnikView = new VojnikView(v);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return vojnikView;
        }

        public static VojnikView AzurirajVojnika(VojnikView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Vojnik v = s.Load<Vojnik>(r.BarKod);

                v.Naziv = r.Naziv;
                v.Proizvodjac = r.Proizvodjac;
                v.NazivSerije = r.NazivSerije;
                v.Baterije = r.Baterije;
                v.Metal = r.Metal;
                v.Plastika = r.Plastika;

                s.Update(v);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return r;
        }

        public static LutkaView VratiLutku(int id)
        {
            LutkaView lutkaView;

            try
            {
                ISession s = DataLayer.GetSession();

                Lutka l = s.Load<Lutka>(id);
                lutkaView = new LutkaView(l);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return lutkaView;
        }

        public static LutkaView AzurirajLutku(LutkaView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Lutka l = s.Load<Lutka>(r.BarKod);

                l.Naziv = r.Naziv;
                l.Proizvodjac = r.Proizvodjac;
                l.Ime = r.Ime;
                l.Govori = r.Govori;
                l.OsetljivaDodir = r.OsetljivaDodir;

                s.Update(l);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return r;
        }

        public static DodatakZaLutkuView VratiDodatakZaLutku(int id)
        {
            DodatakZaLutkuView dodatakZaLutkuView;

            try
            {
                ISession s = DataLayer.GetSession();

                DodatakZaLutku dzl = s.Load<DodatakZaLutku>(id);
                dodatakZaLutkuView = new DodatakZaLutkuView(dzl);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return dodatakZaLutkuView;
        }

        public static DodatakZaLutkuView AzurirajDodatakZaLutku(DodatakZaLutkuView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                DodatakZaLutku dzl = s.Load<DodatakZaLutku>(r.BarKod);

                dzl.Naziv = r.Naziv;
                dzl.Proizvodjac = r.Proizvodjac;
                dzl.NazivDodatka = r.NazivDodatka;
                dzl.TipDodatka = r.TipDodatka;

                s.Update(dzl);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return r;
        }

        public static SlagalicaView VratiSlagalicu(int id)
        {
            SlagalicaView slagalicaView;

            try
            {
                ISession s = DataLayer.GetSession();

                Slagalica sl = s.Load<Slagalica>(id);
                slagalicaView = new SlagalicaView(sl);

                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return slagalicaView;
        }

        public static SlagalicaView AzurirajSlagalicu(SlagalicaView r)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Slagalica sl = s.Load<Slagalica>(r.BarKod);

                sl.Naziv = r.Naziv;
                sl.Proizvodjac = r.Proizvodjac;
                sl.BrojDelova = r.BrojDelova;
                sl.Turisticka = r.Turisticka;
                sl.Umetnicka = r.Umetnicka;
                sl.Ilustracija = r.Ilustracija;

                s.Update(sl);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }

            return r;
        }

        public static void ObrisiIgrackuIzSistema(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Proizvod p = s.Load<Proizvod>(id);

                s.Delete(p);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }
        #endregion

        #region ProdajeSe
        public static void SacuvajProdajeSe(ProdajeSeView p)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                ProdajeSe a = new ProdajeSe
                {
                    ProdajeOdeljenje = s.Load<Odeljenje>(p.ProdajeOdeljenje.OdeljenjeId),
                    ProdajeProzivod = s.Load<Proizvod>(p.ProdajeProzivod.BarKod)
                };

                s.Save(a);
                s.Flush();
                s.Close();
            }
            catch (Exception)
            {
                //handle exceptions
                throw;
            }
        }
        #endregion
    }
}
