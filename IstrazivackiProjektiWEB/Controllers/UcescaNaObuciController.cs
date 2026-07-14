using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UcescaNaObuciController : ControllerBase
    {
        private static readonly string[] DozvoljeneUloge =
        {
            "PREDAVAC",
            "UCESNIK"
        };

        private static void NormalizujUcesce(UcesceNaObuciUpsertDto dto)
        {
            dto.Uloga = (dto.Uloga ?? string.Empty).Trim().ToUpper();
        }

        private static string? ValidirajUcesce(UcesceNaObuciUpsertDto dto)
        {
            if (dto.IdObuke <= 0)
            {
                return "ID obuke mora biti veći od 0.";
            }

            if (dto.IdOsobe <= 0)
            {
                return "ID osobe mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Uloga))
            {
                return "Uloga na obuci je obavezna.";
            }

            if (!DozvoljeneUloge.Contains(dto.Uloga))
            {
                return $"Neispravna uloga. Dozvoljeno: {string.Join(", ", DozvoljeneUloge)}";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<UcesceNaObuciDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var ucesca = session.Query<UcesceNaObuci>()
                    .ToList()
                    .Select(u => new UcesceNaObuciDto
                    {
                        IdObuke = u.Obuka.IdObuke,
                        TemaObuke = u.Obuka.Tema,

                        IdOsobe = u.Osoba.IdOsobe,
                        ImePrezimeOsobe = $"{u.Osoba.Ime} {u.Osoba.Prezime}",

                        Uloga = u.Uloga
                    })
                    .ToList();

                return Ok(ucesca);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idObuke}/{idOsobe}")]
        public ActionResult<UcesceNaObuciDto> GetById(int idObuke, int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var ucesce = session.Query<UcesceNaObuci>()
                    .FirstOrDefault(u =>
                        u.Obuka.IdObuke == idObuke &&
                        u.Osoba.IdOsobe == idOsobe);

                if (ucesce == null)
                {
                    return NotFound("Učešće na obuci ne postoji.");
                }

                var dto = new UcesceNaObuciDto
                {
                    IdObuke = ucesce.Obuka.IdObuke,
                    TemaObuke = ucesce.Obuka.Tema,

                    IdOsobe = ucesce.Osoba.IdOsobe,
                    ImePrezimeOsobe = $"{ucesce.Osoba.Ime} {ucesce.Osoba.Prezime}",

                    Uloga = ucesce.Uloga
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] UcesceNaObuciUpsertDto dto)
        {
            try
            {
                NormalizujUcesce(dto);

                var greskaValidacije = ValidirajUcesce(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var obuka = session.Get<ObukaRadionica>(dto.IdObuke);

                if (obuka == null)
                {
                    return BadRequest($"Obuka/radionica sa ID {dto.IdObuke} ne postoji.");
                }

                var osoba = session.Get<Osoba>(dto.IdOsobe);

                if (osoba == null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} ne postoji.");
                }

                bool vecPostoji = session.Query<UcesceNaObuci>()
                    .Any(u =>
                        u.Obuka.IdObuke == dto.IdObuke &&
                        u.Osoba.IdOsobe == dto.IdOsobe);

                if (vecPostoji)
                {
                    return BadRequest("Ova osoba je već dodata na datu obuku.");
                }

                var ucesce = new UcesceNaObuci
                {
                    Obuka = obuka,
                    Osoba = osoba,
                    Uloga = dto.Uloga
                };

                session.Save(ucesce);
                transaction.Commit();

                return Ok("Učešće na obuci je dodato.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idObuke}/{idOsobe}")]
        public ActionResult Update(int idObuke, int idOsobe, [FromBody] UcesceNaObuciUpsertDto dto)
        {
            try
            {
                dto.IdObuke = idObuke;
                dto.IdOsobe = idOsobe;

                NormalizujUcesce(dto);

                var greskaValidacije = ValidirajUcesce(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var ucesce = session.Query<UcesceNaObuci>()
                    .FirstOrDefault(u =>
                        u.Obuka.IdObuke == idObuke &&
                        u.Osoba.IdOsobe == idOsobe);

                if (ucesce == null)
                {
                    return NotFound("Učešće na obuci ne postoji.");
                }

                ucesce.Uloga = dto.Uloga;

                session.Update(ucesce);
                transaction.Commit();

                return Ok("Učešće na obuci je ažurirano.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idObuke}/{idOsobe}")]
        public ActionResult Delete(int idObuke, int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var ucesce = session.Query<UcesceNaObuci>()
                    .FirstOrDefault(u =>
                        u.Obuka.IdObuke == idObuke &&
                        u.Osoba.IdOsobe == idOsobe);

                if (ucesce == null)
                {
                    return NotFound("Učešće na obuci ne postoji.");
                }

                session.Delete(ucesce);
                transaction.Commit();

                return Ok("Učešće na obuci je obrisano.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}