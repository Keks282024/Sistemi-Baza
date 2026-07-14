using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KontaktOsobePartneraController : ControllerBase
    {
        private static string? ValidirajKontaktOsobu(KontaktOsobaPartneraUpsertDto dto)
        {
            if (dto.IdPartnera <= 0)
            {
                return "ID partnera mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Ime))
            {
                return "Ime kontakt osobe je obavezno.";
            }

            if (string.IsNullOrWhiteSpace(dto.Prezime))
            {
                return "Prezime kontakt osobe je obavezno.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<KontaktOsobaPartneraDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var kontakti = session.Query<KontaktOsobaPartnera>()
                    .ToList()
                    .Select(k => new KontaktOsobaPartneraDto
                    {
                        IdKontaktOsobe = k.IdKontaktOsobe,

                        IdPartnera = k.Partner.IdPartnera,
                        NazivPartnera = k.Partner.Naziv,

                        Ime = k.Ime,
                        Prezime = k.Prezime,
                        Email = k.Email,
                        Telefon = k.Telefon,
                        Pozicija = k.Pozicija
                    })
                    .ToList();

                return Ok(kontakti);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<KontaktOsobaPartneraDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var k = session.Get<KontaktOsobaPartnera>(id);

                if (k == null)
                {
                    return NotFound($"Kontakt osoba partnera sa ID {id} ne postoji.");
                }

                var dto = new KontaktOsobaPartneraDto
                {
                    IdKontaktOsobe = k.IdKontaktOsobe,

                    IdPartnera = k.Partner.IdPartnera,
                    NazivPartnera = k.Partner.Naziv,

                    Ime = k.Ime,
                    Prezime = k.Prezime,
                    Email = k.Email,
                    Telefon = k.Telefon,
                    Pozicija = k.Pozicija
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] KontaktOsobaPartneraUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajKontaktOsobu(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var partner = session.Get<Partner>(dto.IdPartnera);

                if (partner == null)
                {
                    return BadRequest($"Partner sa ID {dto.IdPartnera} ne postoji.");
                }

                if (!string.IsNullOrWhiteSpace(dto.Email))
                {
                    bool emailPostoji = session.Query<KontaktOsobaPartnera>()
                        .Any(k => k.Email == dto.Email);

                    if (emailPostoji)
                    {
                        return BadRequest($"Kontakt osoba sa email adresom '{dto.Email}' već postoji.");
                    }
                }

                int noviId = session.Query<KontaktOsobaPartnera>().Any()
                    ? session.Query<KontaktOsobaPartnera>().Max(k => k.IdKontaktOsobe) + 1
                    : 1;

                var kontakt = new KontaktOsobaPartnera
                {
                    IdKontaktOsobe = noviId,
                    Partner = partner,
                    Ime = dto.Ime,
                    Prezime = dto.Prezime,
                    Email = dto.Email,
                    Telefon = dto.Telefon,
                    Pozicija = dto.Pozicija
                };

                session.Save(kontakt);
                transaction.Commit();

                return Ok($"Kontakt osoba partnera je dodata. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] KontaktOsobaPartneraUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajKontaktOsobu(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var kontakt = session.Get<KontaktOsobaPartnera>(id);

                if (kontakt == null)
                {
                    return NotFound($"Kontakt osoba partnera sa ID {id} ne postoji.");
                }

                var partner = session.Get<Partner>(dto.IdPartnera);

                if (partner == null)
                {
                    return BadRequest($"Partner sa ID {dto.IdPartnera} ne postoji.");
                }

                if (!string.IsNullOrWhiteSpace(dto.Email))
                {
                    bool emailPostoji = session.Query<KontaktOsobaPartnera>()
                        .Any(k => k.Email == dto.Email && k.IdKontaktOsobe != id);

                    if (emailPostoji)
                    {
                        return BadRequest($"Druga kontakt osoba sa email adresom '{dto.Email}' već postoji.");
                    }
                }

                kontakt.Partner = partner;
                kontakt.Ime = dto.Ime;
                kontakt.Prezime = dto.Prezime;
                kontakt.Email = dto.Email;
                kontakt.Telefon = dto.Telefon;
                kontakt.Pozicija = dto.Pozicija;

                session.Update(kontakt);
                transaction.Commit();

                return Ok("Kontakt osoba partnera je ažurirana.");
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

                var kontakt = session.Get<KontaktOsobaPartnera>(id);

                if (kontakt == null)
                {
                    return NotFound($"Kontakt osoba partnera sa ID {id} ne postoji.");
                }

                session.Delete(kontakt);
                transaction.Commit();

                return Ok("Kontakt osoba partnera je obrisana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}