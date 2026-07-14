using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinansijskiIzvoriController : ControllerBase
    {
        private static readonly string[] DozvoljeniTipovi =
        {
            "PROGRAM_FINANSIRANJA",
            "INDUSTRIJSKI_PARTNER",
            "UNIVERZITET",
            "DRZAVNI_FOND",
            "EU_FOND",
            "DRUGO"
        };

        private static void NormalizujFinansijskiIzvor(FinansijskiIzvorUpsertDto dto)
        {
            dto.TipIzvora = (dto.TipIzvora ?? string.Empty).Trim().ToUpper();
        }

        private static string? ValidirajFinansijskiIzvor(FinansijskiIzvorUpsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Naziv))
            {
                return "Naziv finansijskog izvora je obavezan.";
            }

            if (string.IsNullOrWhiteSpace(dto.TipIzvora))
            {
                return "Tip finansijskog izvora je obavezan.";
            }

            if (!DozvoljeniTipovi.Contains(dto.TipIzvora))
            {
                return $"Neispravan tip izvora. Dozvoljeno: {string.Join(", ", DozvoljeniTipovi)}";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<FinansijskiIzvorDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var izvori = session.Query<FinansijskiIzvor>()
                    .Select(f => new FinansijskiIzvorDto
                    {
                        IdFinansijskogIzvora = f.IdFinansijskogIzvora,
                        Naziv = f.Naziv,
                        TipIzvora = f.TipIzvora,
                        Opis = f.Opis
                    })
                    .ToList();

                return Ok(izvori);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<FinansijskiIzvorDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var f = session.Get<FinansijskiIzvor>(id);

                if (f == null)
                {
                    return NotFound($"Finansijski izvor sa ID {id} ne postoji.");
                }

                var dto = new FinansijskiIzvorDto
                {
                    IdFinansijskogIzvora = f.IdFinansijskogIzvora,
                    Naziv = f.Naziv,
                    TipIzvora = f.TipIzvora,
                    Opis = f.Opis
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] FinansijskiIzvorUpsertDto dto)
        {
            try
            {
                NormalizujFinansijskiIzvor(dto);

                var greskaValidacije = ValidirajFinansijskiIzvor(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                int noviId = session.Query<FinansijskiIzvor>().Any()
                    ? session.Query<FinansijskiIzvor>().Max(f => f.IdFinansijskogIzvora) + 1
                    : 1;

                var izvor = new FinansijskiIzvor
                {
                    IdFinansijskogIzvora = noviId,
                    Naziv = dto.Naziv,
                    TipIzvora = dto.TipIzvora,
                    Opis = dto.Opis
                };

                session.Save(izvor);
                transaction.Commit();

                return Ok($"Finansijski izvor je dodat. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] FinansijskiIzvorUpsertDto dto)
        {
            try
            {
                NormalizujFinansijskiIzvor(dto);

                var greskaValidacije = ValidirajFinansijskiIzvor(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var izvor = session.Get<FinansijskiIzvor>(id);

                if (izvor == null)
                {
                    return NotFound($"Finansijski izvor sa ID {id} ne postoji.");
                }

                izvor.Naziv = dto.Naziv;
                izvor.TipIzvora = dto.TipIzvora;
                izvor.Opis = dto.Opis;

                session.Update(izvor);
                transaction.Commit();

                return Ok("Finansijski izvor je ažuriran.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var izvor = session.Get<FinansijskiIzvor>(id);

                if (izvor == null)
                {
                    return NotFound($"Finansijski izvor sa ID {id} ne postoji.");
                }

                session.Delete(izvor);
                transaction.Commit();

                return Ok("Finansijski izvor je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}