using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RezultatFinansiranjeController : ControllerBase
    {
        private static string? ValidirajRezultatFinansiranje(RezultatFinansiranjeUpsertDto dto)
        {
            if (dto.IdRezultata <= 0)
            {
                return "ID rezultata mora biti veći od 0.";
            }

            if (dto.IdFinansijskogIzvora <= 0)
            {
                return "ID finansijskog izvora mora biti veći od 0.";
            }

            if (dto.Iznos.HasValue && dto.Iznos.Value < 0)
            {
                return "Iznos ne može biti negativan.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<RezultatFinansiranjeDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var finansiranja = session.Query<RezultatFinansiranje>()
                    .ToList()
                    .Select(rf => new RezultatFinansiranjeDto
                    {
                        IdRezultata = rf.Rezultat.IdRezultata,
                        NazivRezultata = rf.Rezultat.Naziv,

                        IdFinansijskogIzvora = rf.FinansijskiIzvor.IdFinansijskogIzvora,
                        NazivFinansijskogIzvora = rf.FinansijskiIzvor.Naziv,

                        Iznos = rf.Iznos,
                        Napomena = rf.Napomena
                    })
                    .ToList();

                return Ok(finansiranja);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idRezultata}/{idFinansijskogIzvora}")]
        public ActionResult<RezultatFinansiranjeDto> GetById(int idRezultata, int idFinansijskogIzvora)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var finansiranje = session.Query<RezultatFinansiranje>()
                    .FirstOrDefault(rf =>
                        rf.Rezultat.IdRezultata == idRezultata &&
                        rf.FinansijskiIzvor.IdFinansijskogIzvora == idFinansijskogIzvora);

                if (finansiranje == null)
                {
                    return NotFound("Finansiranje rezultata ne postoji.");
                }

                var dto = new RezultatFinansiranjeDto
                {
                    IdRezultata = finansiranje.Rezultat.IdRezultata,
                    NazivRezultata = finansiranje.Rezultat.Naziv,

                    IdFinansijskogIzvora = finansiranje.FinansijskiIzvor.IdFinansijskogIzvora,
                    NazivFinansijskogIzvora = finansiranje.FinansijskiIzvor.Naziv,

                    Iznos = finansiranje.Iznos,
                    Napomena = finansiranje.Napomena
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] RezultatFinansiranjeUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajRezultatFinansiranje(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var rezultat = session.Get<Rezultat>(dto.IdRezultata);

                if (rezultat == null)
                {
                    return BadRequest($"Rezultat sa ID {dto.IdRezultata} ne postoji.");
                }

                var finansijskiIzvor = session.Get<FinansijskiIzvor>(dto.IdFinansijskogIzvora);

                if (finansijskiIzvor == null)
                {
                    return BadRequest($"Finansijski izvor sa ID {dto.IdFinansijskogIzvora} ne postoji.");
                }

                bool vecPostoji = session.Query<RezultatFinansiranje>()
                    .Any(rf =>
                        rf.Rezultat.IdRezultata == dto.IdRezultata &&
                        rf.FinansijskiIzvor.IdFinansijskogIzvora == dto.IdFinansijskogIzvora);

                if (vecPostoji)
                {
                    return BadRequest("Ovaj finansijski izvor je već povezan sa datim rezultatom.");
                }

                var finansiranje = new RezultatFinansiranje
                {
                    Rezultat = rezultat,
                    FinansijskiIzvor = finansijskiIzvor,
                    Iznos = dto.Iznos,
                    Napomena = dto.Napomena
                };

                session.Save(finansiranje);
                transaction.Commit();

                return Ok("Finansiranje rezultata je dodato.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idRezultata}/{idFinansijskogIzvora}")]
        public ActionResult Update(
            int idRezultata,
            int idFinansijskogIzvora,
            [FromBody] RezultatFinansiranjeUpsertDto dto)
        {
            try
            {
                dto.IdRezultata = idRezultata;
                dto.IdFinansijskogIzvora = idFinansijskogIzvora;

                var greskaValidacije = ValidirajRezultatFinansiranje(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var finansiranje = session.Query<RezultatFinansiranje>()
                    .FirstOrDefault(rf =>
                        rf.Rezultat.IdRezultata == idRezultata &&
                        rf.FinansijskiIzvor.IdFinansijskogIzvora == idFinansijskogIzvora);

                if (finansiranje == null)
                {
                    return NotFound("Finansiranje rezultata ne postoji.");
                }

                finansiranje.Iznos = dto.Iznos;
                finansiranje.Napomena = dto.Napomena;

                session.Update(finansiranje);
                transaction.Commit();

                return Ok("Finansiranje rezultata je ažurirano.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idRezultata}/{idFinansijskogIzvora}")]
        public ActionResult Delete(int idRezultata, int idFinansijskogIzvora)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var finansiranje = session.Query<RezultatFinansiranje>()
                    .FirstOrDefault(rf =>
                        rf.Rezultat.IdRezultata == idRezultata &&
                        rf.FinansijskiIzvor.IdFinansijskogIzvora == idFinansijskogIzvora);

                if (finansiranje == null)
                {
                    return NotFound("Finansiranje rezultata ne postoji.");
                }

                session.Delete(finansiranje);
                transaction.Commit();

                return Ok("Finansiranje rezultata je obrisano.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}