using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProdavnicaLibrary;
using ProdavnicaLibrary.DTOs;
using System;

namespace OracleWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RadnikController : ControllerBase
    {
        [HttpGet]
        [Route("PreuzmiSveRadnike")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetRadnici()
        {
            try
            {
                return new JsonResult(DataProvider.VratiSveRadnike());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet]
        [Route("PreuzmiSveRadnikeProdavnice/{prodavnicaID}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetRadniciProdavnice(int prodavnicaID)
        {
            try
            {
                return new JsonResult(DataProvider.VratiSveRadnikeProdavnice(prodavnicaID));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        [Route("DodajRadnika")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddRadnik([FromBody]RadnikView r)
        {
            try
            {
                DataProvider.DodajRadnika(r);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        [Route("PoveziRadnika/{radnikID}/{prodavnicaID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult LinkRadnik(int radnikID, int prodavnicaID)
        {
            try
            {
                var radnik = DataProvider.VratiRadnika(radnikID);
                var prodavnica = DataProvider.VratiProdavnicu(prodavnicaID);

                DataProvider.DodajRadniOdnos(new RadiUView
                {
                    DatumOd = DateTime.Now,

                    Id = new RadiUIdView
                    {
                        RadiUProdavnica = prodavnica,
                        RadnikRadiU = radnik
                    }
                });

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete]
        [Route("IzbrisiRadnika/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult DeleteRadnik(int id)
        {
            try
            {
                DataProvider.ObrisiRadnikaIzSistema(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}
