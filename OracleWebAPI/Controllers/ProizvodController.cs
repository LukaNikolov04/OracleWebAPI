using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProdavnicaLibrary;
using ProdavnicaLibrary.DTOs;
using System;

namespace OracleWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProizvodController : ControllerBase
    {
        [HttpGet]
        [Route("PreuzmiProizvode/{odeljenjeID}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetProizvod(int odeljenjeID)
        {
            try
            {
                return new JsonResult(DataProvider.VratiProizvodeOdeljenjaDo5(odeljenjeID));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        [Route("DodajSlagalicu/{odeljenjeID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddSlagalicaToOdeljenje(int odeljenjeID, [FromBody]SlagalicaView s)
        {
            try
            {
                var id = DataProvider.SacuvajSlagalicu(s);

                var slagalica = DataProvider.VratiSlagalicu(id);
                var odeljenje = DataProvider.VratiOdeljenjeDo5(odeljenjeID);
                var povezi = new ProdajeSeView { ProdajeOdeljenje = odeljenje, ProdajeProzivod = slagalica };
                DataProvider.SacuvajProdajeSe(povezi);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        [Route("DodajSlagalicu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddSlagalica([FromBody]SlagalicaView s)
        {
            try
            {
                DataProvider.SacuvajSlagalicu(s);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        [Route("PoveziSlagalicuIOdeljenje/{slagalicaID}/{odeljenjeID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult LinkSlagalicaToOdeljenje(int slagalicaID, int odeljenjeID)
        {
            try
            {
                var slagalica = DataProvider.VratiSlagalicu(slagalicaID);
                var odeljenje = DataProvider.VratiOdeljenjeDo5(odeljenjeID);
                var povezi = new ProdajeSeView { ProdajeOdeljenje = odeljenje, ProdajeProzivod = slagalica };
                DataProvider.SacuvajProdajeSe(povezi);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut]
        [Route("PromeniSlagalicu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ChangeProizvod([FromBody]SlagalicaView s)
        {
            try
            {
                DataProvider.AzurirajSlagalicu(s);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete]
        [Route("IzbrisiSlagalicu/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult DeleteSlagalica(int id)
        {
            try
            {
                DataProvider.ObrisiProizvod(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}
