using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RezultatIstrazivaciController : ControllerBase
    {
        private static string? ValidirajRezultatIstrazivac(RezultatIstrazivacUpsertDto dto)
        {
            if (dto.IdRezultata <= 0)
            {
                return "ID rezultata mora biti veći od 0.";
            }

            if (dto.IdOsobe <= 0)
            {
                return "ID istraživača mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.UlogaNaRezultatu))
            {
                return "Uloga istraživača na rezultatu je obavezna.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<RezultatIstrazivacDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var veze = session.Query<RezultatIstrazivac>()
                    .ToList()
                    .Select(ri =>
                    {
                        var osoba = session.Get<Osoba>(ri.Istrazivac.IdOsobe);

                        return new RezultatIstrazivacDto
                        {
                            IdRezultata = ri.Rezultat.IdRezultata,
                            NazivRezultata = ri.Rezultat.Naziv,

                            IdOsobe = ri.Istrazivac.IdOsobe,
                            ImePrezimeIstrazivaca = osoba != null
                                ? $"{osoba.Ime} {osoba.Prezime}"
                                : null,

                            UlogaNaRezultatu = ri.UlogaNaRezultatu
                        };
                    })
                    .ToList();

                return Ok(veze);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idRezultata}/{idOsobe}")]
        public ActionResult<RezultatIstrazivacDto> GetById(int idRezultata, int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var veza = session.Query<RezultatIstrazivac>()
                    .FirstOrDefault(ri =>
                        ri.Rezultat.IdRezultata == idRezultata &&
                        ri.Istrazivac.IdOsobe == idOsobe);

                if (veza == null)
                {
                    return NotFound("Veza rezultata i istraživača ne postoji.");
                }

                var osoba = session.Get<Osoba>(idOsobe);

                var dto = new RezultatIstrazivacDto
                {
                    IdRezultata = veza.Rezultat.IdRezultata,
                    NazivRezultata = veza.Rezultat.Naziv,

                    IdOsobe = veza.Istrazivac.IdOsobe,
                    ImePrezimeIstrazivaca = osoba != null
                        ? $"{osoba.Ime} {osoba.Prezime}"
                        : null,

                    UlogaNaRezultatu = veza.UlogaNaRezultatu
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] RezultatIstrazivacUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajRezultatIstrazivac(dto);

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

                var istrazivac = session.Get<Istrazivac>(dto.IdOsobe);

                if (istrazivac == null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} ne postoji kao istraživač u tabeli ISTRAZIVAC.");
                }

                bool vecPostoji = session.Query<RezultatIstrazivac>()
                    .Any(ri =>
                        ri.Rezultat.IdRezultata == dto.IdRezultata &&
                        ri.Istrazivac.IdOsobe == dto.IdOsobe);

                if (vecPostoji)
                {
                    return BadRequest("Ovaj istraživač je već povezan sa datim rezultatom.");
                }

                var veza = new RezultatIstrazivac
                {
                    Rezultat = rezultat,
                    Istrazivac = istrazivac,
                    UlogaNaRezultatu = dto.UlogaNaRezultatu
                };

                session.Save(veza);
                transaction.Commit();

                return Ok("Istraživač je dodat na rezultat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idRezultata}/{idOsobe}")]
        public ActionResult Update(int idRezultata, int idOsobe, [FromBody] RezultatIstrazivacUpsertDto dto)
        {
            try
            {
                dto.IdRezultata = idRezultata;
                dto.IdOsobe = idOsobe;

                var greskaValidacije = ValidirajRezultatIstrazivac(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var veza = session.Query<RezultatIstrazivac>()
                    .FirstOrDefault(ri =>
                        ri.Rezultat.IdRezultata == idRezultata &&
                        ri.Istrazivac.IdOsobe == idOsobe);

                if (veza == null)
                {
                    return NotFound("Veza rezultata i istraživača ne postoji.");
                }

                veza.UlogaNaRezultatu = dto.UlogaNaRezultatu;

                session.Update(veza);
                transaction.Commit();

                return Ok("Veza rezultata i istraživača je ažurirana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idRezultata}/{idOsobe}")]
        public ActionResult Delete(int idRezultata, int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var veza = session.Query<RezultatIstrazivac>()
                    .FirstOrDefault(ri =>
                        ri.Rezultat.IdRezultata == idRezultata &&
                        ri.Istrazivac.IdOsobe == idOsobe);

                if (veza == null)
                {
                    return NotFound("Veza rezultata i istraživača ne postoji.");
                }

                session.Delete(veza);
                transaction.Commit();

                return Ok("Istraživač je uklonjen sa rezultata.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}