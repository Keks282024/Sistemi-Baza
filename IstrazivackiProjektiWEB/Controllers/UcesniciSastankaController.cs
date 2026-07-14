using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UcesniciSastankaController : ControllerBase
    {
        private static void NormalizujUcesnika(UcesnikSastankaUpsertDto dto)
        {
            dto.Prisustvovao = (dto.Prisustvovao ?? string.Empty).Trim().ToUpper();
        }

        private static string? ValidirajUcesnika(UcesnikSastankaUpsertDto dto)
        {
            if (dto.IdSastanka <= 0)
            {
                return "ID sastanka mora biti veći od 0.";
            }

            if (dto.IdOsobe <= 0)
            {
                return "ID osobe mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.UlogaNaSastanku))
            {
                return "Uloga na sastanku je obavezna.";
            }

            if (string.IsNullOrWhiteSpace(dto.Prisustvovao))
            {
                return "Polje prisustvovao je obavezno.";
            }

            if (dto.Prisustvovao != "D" && dto.Prisustvovao != "N")
            {
                return "Prisustvovao mora biti D ili N.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<UcesnikSastankaDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var ucesnici = session.Query<UcesnikSastanka>()
                    .ToList()
                    .Select(u => new UcesnikSastankaDto
                    {
                        IdSastanka = u.Sastanak.IdSastanka,
                        DatumSastanka = u.Sastanak.Datum,
                        LokacijaSastanka = u.Sastanak.Lokacija,

                        IdOsobe = u.Osoba.IdOsobe,
                        ImePrezimeOsobe = $"{u.Osoba.Ime} {u.Osoba.Prezime}",

                        UlogaNaSastanku = u.UlogaNaSastanku,
                        Prisustvovao = u.Prisustvovao
                    })
                    .ToList();

                return Ok(ucesnici);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idSastanka}/{idOsobe}")]
        public ActionResult<UcesnikSastankaDto> GetById(int idSastanka, int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var ucesnik = session.Query<UcesnikSastanka>()
                    .FirstOrDefault(u =>
                        u.Sastanak.IdSastanka == idSastanka &&
                        u.Osoba.IdOsobe == idOsobe);

                if (ucesnik == null)
                {
                    return NotFound("Učesnik sastanka ne postoji.");
                }

                var dto = new UcesnikSastankaDto
                {
                    IdSastanka = ucesnik.Sastanak.IdSastanka,
                    DatumSastanka = ucesnik.Sastanak.Datum,
                    LokacijaSastanka = ucesnik.Sastanak.Lokacija,

                    IdOsobe = ucesnik.Osoba.IdOsobe,
                    ImePrezimeOsobe = $"{ucesnik.Osoba.Ime} {ucesnik.Osoba.Prezime}",

                    UlogaNaSastanku = ucesnik.UlogaNaSastanku,
                    Prisustvovao = ucesnik.Prisustvovao
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] UcesnikSastankaUpsertDto dto)
        {
            try
            {
                NormalizujUcesnika(dto);

                var greskaValidacije = ValidirajUcesnika(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var sastanak = session.Get<Sastanak>(dto.IdSastanka);

                if (sastanak == null)
                {
                    return BadRequest($"Sastanak sa ID {dto.IdSastanka} ne postoji.");
                }

                var osoba = session.Get<Osoba>(dto.IdOsobe);

                if (osoba == null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} ne postoji.");
                }

                bool vecPostoji = session.Query<UcesnikSastanka>()
                    .Any(u =>
                        u.Sastanak.IdSastanka == dto.IdSastanka &&
                        u.Osoba.IdOsobe == dto.IdOsobe);

                if (vecPostoji)
                {
                    return BadRequest("Ova osoba je već dodata kao učesnik datog sastanka.");
                }

                var ucesnik = new UcesnikSastanka
                {
                    Sastanak = sastanak,
                    Osoba = osoba,
                    UlogaNaSastanku = dto.UlogaNaSastanku,
                    Prisustvovao = dto.Prisustvovao
                };

                session.Save(ucesnik);
                transaction.Commit();

                return Ok("Učesnik sastanka je dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idSastanka}/{idOsobe}")]
        public ActionResult Update(int idSastanka, int idOsobe, [FromBody] UcesnikSastankaUpsertDto dto)
        {
            try
            {
                dto.IdSastanka = idSastanka;
                dto.IdOsobe = idOsobe;

                NormalizujUcesnika(dto);

                var greskaValidacije = ValidirajUcesnika(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var ucesnik = session.Query<UcesnikSastanka>()
                    .FirstOrDefault(u =>
                        u.Sastanak.IdSastanka == idSastanka &&
                        u.Osoba.IdOsobe == idOsobe);

                if (ucesnik == null)
                {
                    return NotFound("Učesnik sastanka ne postoji.");
                }

                ucesnik.UlogaNaSastanku = dto.UlogaNaSastanku;
                ucesnik.Prisustvovao = dto.Prisustvovao;

                session.Update(ucesnik);
                transaction.Commit();

                return Ok("Učesnik sastanka je ažuriran.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idSastanka}/{idOsobe}")]
        public ActionResult Delete(int idSastanka, int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var ucesnik = session.Query<UcesnikSastanka>()
                    .FirstOrDefault(u =>
                        u.Sastanak.IdSastanka == idSastanka &&
                        u.Osoba.IdOsobe == idOsobe);

                if (ucesnik == null)
                {
                    return NotFound("Učesnik sastanka ne postoji.");
                }

                session.Delete(ucesnik);
                transaction.Commit();

                return Ok("Učesnik sastanka je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}