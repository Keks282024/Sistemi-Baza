using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartneriRadniPaketiController : ControllerBase
    {
        private static string? ValidirajPartnerRadniPaket(PartnerRadniPaketUpsertDto dto)
        {
            if (dto.IdPartnera <= 0)
            {
                return "ID partnera mora biti veći od 0.";
            }

            if (dto.IdRadnogPaketa <= 0)
            {
                return "ID radnog paketa mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Uloga))
            {
                return "Uloga partnera na radnom paketu je obavezna.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<PartnerRadniPaketDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var veze = session.Query<PartnerRadniPaket>()
                    .ToList()
                    .Select(v => new PartnerRadniPaketDto
                    {
                        IdPartnera = v.Partner.IdPartnera,
                        NazivPartnera = v.Partner.Naziv,

                        IdRadnogPaketa = v.RadniPaket.IdRadnogPaketa,
                        NazivRadnogPaketa = v.RadniPaket.Naziv,

                        IdProjekta = v.RadniPaket.Projekat.IdProjekta,
                        NazivProjekta = v.RadniPaket.Projekat.Akronim ?? v.RadniPaket.Projekat.Naziv,

                        Uloga = v.Uloga
                    })
                    .ToList();

                return Ok(veze);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idPartnera}/{idRadnogPaketa}")]
        public ActionResult<PartnerRadniPaketDto> GetById(int idPartnera, int idRadnogPaketa)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var veza = session.Query<PartnerRadniPaket>()
                    .FirstOrDefault(v =>
                        v.Partner.IdPartnera == idPartnera &&
                        v.RadniPaket.IdRadnogPaketa == idRadnogPaketa);

                if (veza == null)
                {
                    return NotFound("Veza partnera i radnog paketa ne postoji.");
                }

                var dto = new PartnerRadniPaketDto
                {
                    IdPartnera = veza.Partner.IdPartnera,
                    NazivPartnera = veza.Partner.Naziv,

                    IdRadnogPaketa = veza.RadniPaket.IdRadnogPaketa,
                    NazivRadnogPaketa = veza.RadniPaket.Naziv,

                    IdProjekta = veza.RadniPaket.Projekat.IdProjekta,
                    NazivProjekta = veza.RadniPaket.Projekat.Akronim ?? veza.RadniPaket.Projekat.Naziv,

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
        public ActionResult Create([FromBody] PartnerRadniPaketUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajPartnerRadniPaket(dto);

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

                var radniPaket = session.Get<RadniPaket>(dto.IdRadnogPaketa);

                if (radniPaket == null)
                {
                    return BadRequest($"Radni paket sa ID {dto.IdRadnogPaketa} ne postoji.");
                }

                bool vecPostoji = session.Query<PartnerRadniPaket>()
                    .Any(v =>
                        v.Partner.IdPartnera == dto.IdPartnera &&
                        v.RadniPaket.IdRadnogPaketa == dto.IdRadnogPaketa);

                if (vecPostoji)
                {
                    return BadRequest("Ovaj partner je već povezan sa datim radnim paketom.");
                }

                var veza = new PartnerRadniPaket
                {
                    Partner = partner,
                    RadniPaket = radniPaket,
                    Uloga = dto.Uloga
                };

                session.Save(veza);
                transaction.Commit();

                return Ok("Partner je dodat na radni paket.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idPartnera}/{idRadnogPaketa}")]
        public ActionResult Update(int idPartnera, int idRadnogPaketa, [FromBody] PartnerRadniPaketUpsertDto dto)
        {
            try
            {
                dto.IdPartnera = idPartnera;
                dto.IdRadnogPaketa = idRadnogPaketa;

                var greskaValidacije = ValidirajPartnerRadniPaket(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var veza = session.Query<PartnerRadniPaket>()
                    .FirstOrDefault(v =>
                        v.Partner.IdPartnera == idPartnera &&
                        v.RadniPaket.IdRadnogPaketa == idRadnogPaketa);

                if (veza == null)
                {
                    return NotFound("Veza partnera i radnog paketa ne postoji.");
                }

                veza.Uloga = dto.Uloga;

                session.Update(veza);
                transaction.Commit();

                return Ok("Veza partnera i radnog paketa je ažurirana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idPartnera}/{idRadnogPaketa}")]
        public ActionResult Delete(int idPartnera, int idRadnogPaketa)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var veza = session.Query<PartnerRadniPaket>()
                    .FirstOrDefault(v =>
                        v.Partner.IdPartnera == idPartnera &&
                        v.RadniPaket.IdRadnogPaketa == idRadnogPaketa);

                if (veza == null)
                {
                    return NotFound("Veza partnera i radnog paketa ne postoji.");
                }

                session.Delete(veza);
                transaction.Commit();

                return Ok("Partner je uklonjen sa radnog paketa.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}