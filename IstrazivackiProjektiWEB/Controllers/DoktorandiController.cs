using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoktorandiController : ControllerBase
    {
        private static string? ValidirajDoktoranda(DoktorandUpsertDto dto)
        {
            if (dto.IdOsobe <= 0)
            {
                return "ID osobe mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.StudijskiProgram))
            {
                return "Studijski program je obavezan.";
            }

            if (string.IsNullOrWhiteSpace(dto.TemaRada))
            {
                return "Tema rada je obavezna.";
            }

            if (dto.IdMentora.HasValue && dto.IdMentora.Value <= 0)
            {
                return "ID mentora mora biti veći od 0.";
            }

            if (dto.IdMentora.HasValue && dto.IdMentora.Value == dto.IdOsobe)
            {
                return "Doktorand ne može biti sam sebi mentor.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<DoktorandDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var doktorandi = session.Query<Doktorand>()
                    .ToList()
                    .Select(d =>
                    {
                        var osoba = session.Get<Osoba>(d.IdOsobe);

                        Osoba? mentorOsoba = null;

                        if (d.Mentor != null)
                        {
                            mentorOsoba = session.Get<Osoba>(d.Mentor.IdOsobe);
                        }

                        return new DoktorandDto
                        {
                            IdOsobe = d.IdOsobe,

                            ImePrezime = osoba != null
                                ? $"{osoba.Ime} {osoba.Prezime}"
                                : null,

                            StudijskiProgram = d.StudijskiProgram,
                            TemaRada = d.TemaRada,

                            IdMentora = d.Mentor?.IdOsobe,

                            ImePrezimeMentora = mentorOsoba != null
                                ? $"{mentorOsoba.Ime} {mentorOsoba.Prezime}"
                                : null
                        };
                    })
                    .ToList();

                return Ok(doktorandi);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idOsobe}")]
        public ActionResult<DoktorandDto> GetById(int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var doktorand = session.Get<Doktorand>(idOsobe);

                if (doktorand == null)
                {
                    return NotFound($"Doktorand sa ID osobe {idOsobe} ne postoji.");
                }

                var osoba = session.Get<Osoba>(idOsobe);

                Osoba? mentorOsoba = null;

                if (doktorand.Mentor != null)
                {
                    mentorOsoba = session.Get<Osoba>(doktorand.Mentor.IdOsobe);
                }

                var dto = new DoktorandDto
                {
                    IdOsobe = doktorand.IdOsobe,

                    ImePrezime = osoba != null
                        ? $"{osoba.Ime} {osoba.Prezime}"
                        : null,

                    StudijskiProgram = doktorand.StudijskiProgram,
                    TemaRada = doktorand.TemaRada,

                    IdMentora = doktorand.Mentor?.IdOsobe,

                    ImePrezimeMentora = mentorOsoba != null
                        ? $"{mentorOsoba.Ime} {mentorOsoba.Prezime}"
                        : null
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] DoktorandUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajDoktoranda(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var osoba = session.Get<Osoba>(dto.IdOsobe);

                if (osoba == null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} ne postoji.");
                }

                var vecPostoji = session.Get<Doktorand>(dto.IdOsobe);

                if (vecPostoji != null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} već postoji kao doktorand.");
                }

                Istrazivac? mentor = null;

                if (dto.IdMentora.HasValue)
                {
                    mentor = session.Get<Istrazivac>(dto.IdMentora.Value);

                    if (mentor == null)
                    {
                        return BadRequest($"Mentor sa ID {dto.IdMentora.Value} ne postoji kao istraživač.");
                    }
                }

                var doktorand = new Doktorand
                {
                    IdOsobe = dto.IdOsobe,
                    StudijskiProgram = dto.StudijskiProgram,
                    TemaRada = dto.TemaRada,
                    Mentor = mentor
                };

                session.Save(doktorand);
                transaction.Commit();

                return Ok("Doktorand je dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idOsobe}")]
        public ActionResult Update(int idOsobe, [FromBody] DoktorandUpsertDto dto)
        {
            try
            {
                dto.IdOsobe = idOsobe;

                var greskaValidacije = ValidirajDoktoranda(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var doktorand = session.Get<Doktorand>(idOsobe);

                if (doktorand == null)
                {
                    return NotFound($"Doktorand sa ID osobe {idOsobe} ne postoji.");
                }

                Istrazivac? mentor = null;

                if (dto.IdMentora.HasValue)
                {
                    mentor = session.Get<Istrazivac>(dto.IdMentora.Value);

                    if (mentor == null)
                    {
                        return BadRequest($"Mentor sa ID {dto.IdMentora.Value} ne postoji kao istraživač.");
                    }
                }

                doktorand.StudijskiProgram = dto.StudijskiProgram;
                doktorand.TemaRada = dto.TemaRada;
                doktorand.Mentor = mentor;

                session.Update(doktorand);
                transaction.Commit();

                return Ok("Doktorand je ažuriran.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idOsobe}")]
        public ActionResult Delete(int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var doktorand = session.Get<Doktorand>(idOsobe);

                if (doktorand == null)
                {
                    return NotFound($"Doktorand sa ID osobe {idOsobe} ne postoji.");
                }

                session.Delete(doktorand);
                transaction.Commit();

                return Ok("Doktorand je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}