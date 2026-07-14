using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdministrativnoOsobljeController : ControllerBase
    {
        private static string? ValidirajAdministrativnoOsoblje(AdministrativnoOsobljeUpsertDto dto)
        {
            if (dto.IdOsobe <= 0)
            {
                return "ID osobe mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Pozicija))
            {
                return "Pozicija je obavezna.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<AdministrativnoOsobljeDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var osoblje = session.Query<AdministrativnoOsoblje>()
                    .ToList()
                    .Select(a =>
                    {
                        var osoba = session.Get<Osoba>(a.IdOsobe);

                        return new AdministrativnoOsobljeDto
                        {
                            IdOsobe = a.IdOsobe,

                            ImePrezime = osoba != null
                                ? $"{osoba.Ime} {osoba.Prezime}"
                                : null,

                            Pozicija = a.Pozicija
                        };
                    })
                    .ToList();

                return Ok(osoblje);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idOsobe}")]
        public ActionResult<AdministrativnoOsobljeDto> GetById(int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var admin = session.Get<AdministrativnoOsoblje>(idOsobe);

                if (admin == null)
                {
                    return NotFound($"Administrativno osoblje sa ID osobe {idOsobe} ne postoji.");
                }

                var osoba = session.Get<Osoba>(idOsobe);

                var dto = new AdministrativnoOsobljeDto
                {
                    IdOsobe = admin.IdOsobe,

                    ImePrezime = osoba != null
                        ? $"{osoba.Ime} {osoba.Prezime}"
                        : null,

                    Pozicija = admin.Pozicija
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] AdministrativnoOsobljeUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajAdministrativnoOsoblje(dto);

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

                var vecPostoji = session.Get<AdministrativnoOsoblje>(dto.IdOsobe);

                if (vecPostoji != null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} već postoji kao administrativno osoblje.");
                }

                var admin = new AdministrativnoOsoblje
                {
                    IdOsobe = dto.IdOsobe,
                    Pozicija = dto.Pozicija
                };

                session.Save(admin);
                transaction.Commit();

                return Ok("Administrativno osoblje je dodato.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idOsobe}")]
        public ActionResult Update(int idOsobe, [FromBody] AdministrativnoOsobljeUpsertDto dto)
        {
            try
            {
                dto.IdOsobe = idOsobe;

                var greskaValidacije = ValidirajAdministrativnoOsoblje(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var admin = session.Get<AdministrativnoOsoblje>(idOsobe);

                if (admin == null)
                {
                    return NotFound($"Administrativno osoblje sa ID osobe {idOsobe} ne postoji.");
                }

                admin.Pozicija = dto.Pozicija;

                session.Update(admin);
                transaction.Commit();

                return Ok("Administrativno osoblje je ažurirano.");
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

                var admin = session.Get<AdministrativnoOsoblje>(idOsobe);

                if (admin == null)
                {
                    return NotFound($"Administrativno osoblje sa ID osobe {idOsobe} ne postoji.");
                }

                session.Delete(admin);
                transaction.Commit();

                return Ok("Administrativno osoblje je obrisano.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}