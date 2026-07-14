using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OsobeController : ControllerBase
    {
        private static readonly string[] DozvoljeniStatusi =
        {
            "AKTIVAN",
            "NEAKTIVAN",
            "ZAVRSEN_ANGAZMAN"
        };

        private static void NormalizujOsobu(OsobaUpsertDto dto)
        {
            dto.StatusAngazovanja = (dto.StatusAngazovanja ?? string.Empty).Trim().ToUpper();
        }

        private static string? ValidirajOsobu(OsobaUpsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Ime))
            {
                return "Ime osobe je obavezno.";
            }

            if (string.IsNullOrWhiteSpace(dto.Prezime))
            {
                return "Prezime osobe je obavezno.";
            }

            if (string.IsNullOrWhiteSpace(dto.StatusAngazovanja))
            {
                return "Status angažovanja je obavezan.";
            }

            if (!DozvoljeniStatusi.Contains(dto.StatusAngazovanja))
            {
                return $"Neispravan status angažovanja. Dozvoljeno: {string.Join(", ", DozvoljeniStatusi)}";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<OsobaDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var osobe = session.Query<Osoba>()
                    .Select(o => new OsobaDto
                    {
                        IdOsobe = o.IdOsobe,
                        Ime = o.Ime,
                        Prezime = o.Prezime,
                        Email = o.Email,
                        Telefon = o.Telefon,
                        ZvanjeIliUloga = o.ZvanjeIliUloga,
                        OblastEkspertize = o.OblastEkspertize,
                        IdAfilijacije = o.Afilijacija != null ? o.Afilijacija.IdPartnera : null,
                        NazivAfilijacije = o.Afilijacija != null ? o.Afilijacija.Naziv : null,
                        StatusAngazovanja = o.StatusAngazovanja
                    })
                    .ToList();

                return Ok(osobe);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<OsobaDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var o = session.Get<Osoba>(id);

                if (o == null)
                {
                    return NotFound($"Osoba sa ID {id} ne postoji.");
                }

                var dto = new OsobaDto
                {
                    IdOsobe = o.IdOsobe,
                    Ime = o.Ime,
                    Prezime = o.Prezime,
                    Email = o.Email,
                    Telefon = o.Telefon,
                    ZvanjeIliUloga = o.ZvanjeIliUloga,
                    OblastEkspertize = o.OblastEkspertize,
                    IdAfilijacije = o.Afilijacija != null ? o.Afilijacija.IdPartnera : null,
                    NazivAfilijacije = o.Afilijacija != null ? o.Afilijacija.Naziv : null,
                    StatusAngazovanja = o.StatusAngazovanja
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] OsobaUpsertDto dto)
        {
            try
            {
                NormalizujOsobu(dto);

                var greskaValidacije = ValidirajOsobu(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                Partner? afilijacija = null;

                if (dto.IdAfilijacije.HasValue)
                {
                    afilijacija = session.Get<Partner>(dto.IdAfilijacije.Value);

                    if (afilijacija == null)
                    {
                        return BadRequest($"Partner sa ID {dto.IdAfilijacije.Value} ne postoji.");
                    }
                }

                if (!string.IsNullOrWhiteSpace(dto.Email))
                {
                    bool emailPostoji = session.Query<Osoba>()
                        .Any(o => o.Email == dto.Email);

                    if (emailPostoji)
                    {
                        return BadRequest($"Osoba sa email adresom '{dto.Email}' već postoji.");
                    }
                }

                int noviId = session.Query<Osoba>().Any()
                    ? session.Query<Osoba>().Max(o => o.IdOsobe) + 1
                    : 1;

                var osoba = new Osoba
                {
                    IdOsobe = noviId,
                    Ime = dto.Ime,
                    Prezime = dto.Prezime,
                    Email = dto.Email,
                    Telefon = dto.Telefon,
                    ZvanjeIliUloga = dto.ZvanjeIliUloga,
                    OblastEkspertize = dto.OblastEkspertize,
                    Afilijacija = afilijacija,
                    StatusAngazovanja = dto.StatusAngazovanja
                };

                session.Save(osoba);
                transaction.Commit();

                return Ok($"Osoba je dodata. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] OsobaUpsertDto dto)
        {
            try
            {
                NormalizujOsobu(dto);

                var greskaValidacije = ValidirajOsobu(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var osoba = session.Get<Osoba>(id);

                if (osoba == null)
                {
                    return NotFound($"Osoba sa ID {id} ne postoji.");
                }

                Partner? afilijacija = null;

                if (dto.IdAfilijacije.HasValue)
                {
                    afilijacija = session.Get<Partner>(dto.IdAfilijacije.Value);

                    if (afilijacija == null)
                    {
                        return BadRequest($"Partner sa ID {dto.IdAfilijacije.Value} ne postoji.");
                    }
                }

                if (!string.IsNullOrWhiteSpace(dto.Email))
                {
                    bool emailPostoji = session.Query<Osoba>()
                        .Any(o => o.Email == dto.Email && o.IdOsobe != id);

                    if (emailPostoji)
                    {
                        return BadRequest($"Druga osoba sa email adresom '{dto.Email}' već postoji.");
                    }
                }

                osoba.Ime = dto.Ime;
                osoba.Prezime = dto.Prezime;
                osoba.Email = dto.Email;
                osoba.Telefon = dto.Telefon;
                osoba.ZvanjeIliUloga = dto.ZvanjeIliUloga;
                osoba.OblastEkspertize = dto.OblastEkspertize;
                osoba.Afilijacija = afilijacija;
                osoba.StatusAngazovanja = dto.StatusAngazovanja;

                session.Update(osoba);
                transaction.Commit();

                return Ok("Osoba je ažurirana.");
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

                var osoba = session.Get<Osoba>(id);

                if (osoba == null)
                {
                    return NotFound($"Osoba sa ID {id} ne postoji.");
                }

                session.Delete(osoba);
                transaction.Commit();

                return Ok("Osoba je obrisana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}