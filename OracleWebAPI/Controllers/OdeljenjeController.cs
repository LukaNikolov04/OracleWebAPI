using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProdavnicaLibrary;
using ProdavnicaLibrary.DTOs;

namespace OracleWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OdeljenjeController : ControllerBase
    {
        [HttpGet]
        [Route("PreuzmiOdeljenjaDo5/{prodavnicaID}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetOdeljenjaDo5(int prodavnicaID)
        {
            try
            {
                return new JsonResult(DataProvider.VratiOdeljenjaDo5Prodavnice(prodavnicaID));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        [Route("DodajOdeljenjeDo5/{prodavnicaID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddOdeljenjeDo5WithProdavnica([FromRoute(Name = "prodavnicaID")]int prodavnicaID, [FromBody]OdeljenjeDo5View o)
        {
            try
            {
                var prod = DataProvider.VratiProdavnicu(prodavnicaID);
                o.Prodavnica = prod;
                DataProvider.SacuvajOdeljenjeDo5(o);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut]
        [Route("PromeniOdeljenjeDo5")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ChangeOdeljenjeDo5([FromBody]OdeljenjeDo5View o)
        {
            try
            {
                DataProvider.IzmeniOdeljenjeDo5(o);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete]
        [Route("IzbrisiOdeljenjeDo5/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult DeleteOdeljenjeDo5(int id)
        {
            try
            {
                DataProvider.ObrisiOdeljenje(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}