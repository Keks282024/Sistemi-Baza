using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RezultatPartneriController : ControllerBase
    {
        private static string? ValidirajRezultatPartner(RezultatPartnerUpsertDto dto)
        {
            if (dto.IdRezultata <= 0)
            {
                return "ID rezultata mora biti veći od 0.";
            }

            if (dto.IdPartnera <= 0)
            {
                return "ID partnera mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Uloga))
            {
                return "Uloga partnera na rezultatu je obavezna.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<RezultatPartnerDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var veze = session.Query<RezultatPartner>()
                    .ToList()
                    .Select(rp => new RezultatPartnerDto
                    {
                        IdRezultata = rp.Rezultat.IdRezultata,
                        NazivRezultata = rp.Rezultat.Naziv,

                        IdPartnera = rp.Partner.IdPartnera,
                        NazivPartnera = rp.Partner.Naziv,

                        Uloga = rp.Uloga
                    })
                    .ToList();

                return Ok(veze);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idRezultata}/{idPartnera}")]
        public ActionResult<RezultatPartnerDto> GetById(int idRezultata, int idPartnera)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var veza = session.Query<RezultatPartner>()
                    .FirstOrDefault(rp =>
                        rp.Rezultat.IdRezultata == idRezultata &&
                        rp.Partner.IdPartnera == idPartnera);

                if (veza == null)
                {
                    return NotFound("Veza rezultata i partnera ne postoji.");
                }

                var dto = new RezultatPartnerDto
                {
                    IdRezultata = veza.Rezultat.IdRezultata,
                    NazivRezultata = veza.Rezultat.Naziv,

                    IdPartnera = veza.Partner.IdPartnera,
                    NazivPartnera = veza.Partner.Naziv,

                    Uloga = veza.Uloga
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] RezultatPartnerUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajRezultatPartner(dto);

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

                var partner = session.Get<Partner>(dto.IdPartnera);

                if (partner == null)
                {
                    return BadRequest($"Partner sa ID {dto.IdPartnera} ne postoji.");
                }

                bool vecPostoji = session.Query<RezultatPartner>()
                    .Any(rp =>
                        rp.Rezultat.IdRezultata == dto.IdRezultata &&
                        rp.Partner.IdPartnera == dto.IdPartnera);

                if (vecPostoji)
                {
                    return BadRequest("Ovaj partner je već povezan sa datim rezultatom.");
                }

                var veza = new RezultatPartner
                {
                    Rezultat = rezultat,
                    Partner = partner,
                    Uloga = dto.Uloga
                };

                session.Save(veza);
                transaction.Commit();

                return Ok("Partner je dodat na rezultat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idRezultata}/{idPartnera}")]
        public ActionResult Update(int idRezultata, int idPartnera, [FromBody] RezultatPartnerUpsertDto dto)
        {
            try
            {
                dto.IdRezultata = idRezultata;
                dto.IdPartnera = idPartnera;

                var greskaValidacije = ValidirajRezultatPartner(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var veza = session.Query<RezultatPartner>()
                    .FirstOrDefault(rp =>
                        rp.Rezultat.IdRezultata == idRezultata &&
                        rp.Partner.IdPartnera == idPartnera);

                if (veza == null)
                {
                    return NotFound("Veza rezultata i partnera ne postoji.");
                }

                veza.Uloga = dto.Uloga;

                session.Update(veza);
                transaction.Commit();

                return Ok("Veza rezultata i partnera je ažurirana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idRezultata}/{idPartnera}")]
        public ActionResult Delete(int idRezultata, int idPartnera)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var veza = session.Query<RezultatPartner>()
                    .FirstOrDefault(rp =>
                        rp.Rezultat.IdRezultata == idRezultata &&
                        rp.Partner.IdPartnera == idPartnera);

                if (veza == null)
                {
                    return NotFound("Veza rezultata i partnera ne postoji.");
                }

                session.Delete(veza);
                transaction.Commit();

                return Ok("Partner je uklonjen sa rezultata.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}