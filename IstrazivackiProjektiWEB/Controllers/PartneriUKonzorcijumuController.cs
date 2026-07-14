using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartneriUKonzorcijumuController : ControllerBase
    {
        private static string? ValidirajPartneraUKonzorcijumu(PartnerUKonzorcijumuUpsertDto dto)
        {
            if (dto.IdUgovora <= 0)
            {
                return "ID ugovora mora biti veći od 0.";
            }

            if (dto.IdPartnera <= 0)
            {
                return "ID partnera mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.UlogaUKonzorcijumu))
            {
                return "Uloga u konzorcijumu je obavezna.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<PartnerUKonzorcijumuDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var partneri = session.Query<PartnerUKonzorcijumu>()
                    .ToList()
                    .Select(p => new PartnerUKonzorcijumuDto
                    {
                        IdUgovora = p.KonzorcioniUgovor.IdUgovora,
                        BrojUgovora = p.KonzorcioniUgovor.BrojUgovora,

                        IdPartnera = p.Partner.IdPartnera,
                        NazivPartnera = p.Partner.Naziv,

                        UlogaUKonzorcijumu = p.UlogaUKonzorcijumu
                    })
                    .ToList();

                return Ok(partneri);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idUgovora}/{idPartnera}")]
        public ActionResult<PartnerUKonzorcijumuDto> GetById(int idUgovora, int idPartnera)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var partnerUKonzorcijumu = session.Query<PartnerUKonzorcijumu>()
                    .FirstOrDefault(p =>
                        p.KonzorcioniUgovor.IdUgovora == idUgovora &&
                        p.Partner.IdPartnera == idPartnera);

                if (partnerUKonzorcijumu == null)
                {
                    return NotFound("Partner u konzorcijumu ne postoji.");
                }

                var dto = new PartnerUKonzorcijumuDto
                {
                    IdUgovora = partnerUKonzorcijumu.KonzorcioniUgovor.IdUgovora,
                    BrojUgovora = partnerUKonzorcijumu.KonzorcioniUgovor.BrojUgovora,

                    IdPartnera = partnerUKonzorcijumu.Partner.IdPartnera,
                    NazivPartnera = partnerUKonzorcijumu.Partner.Naziv,

                    UlogaUKonzorcijumu = partnerUKonzorcijumu.UlogaUKonzorcijumu
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] PartnerUKonzorcijumuUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajPartneraUKonzorcijumu(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var ugovor = session.Get<KonzorcioniUgovor>(dto.IdUgovora);

                if (ugovor == null)
                {
                    return BadRequest($"Konzorcioni ugovor sa ID {dto.IdUgovora} ne postoji.");
                }

                var partner = session.Get<Partner>(dto.IdPartnera);

                if (partner == null)
                {
                    return BadRequest($"Partner sa ID {dto.IdPartnera} ne postoji.");
                }

                bool vecPostoji = session.Query<PartnerUKonzorcijumu>()
                    .Any(p =>
                        p.KonzorcioniUgovor.IdUgovora == dto.IdUgovora &&
                        p.Partner.IdPartnera == dto.IdPartnera);

                if (vecPostoji)
                {
                    return BadRequest("Ovaj partner je već dodat u dati konzorcioni ugovor.");
                }

                var partnerUKonzorcijumu = new PartnerUKonzorcijumu
                {
                    KonzorcioniUgovor = ugovor,
                    Partner = partner,
                    UlogaUKonzorcijumu = dto.UlogaUKonzorcijumu
                };

                session.Save(partnerUKonzorcijumu);
                transaction.Commit();

                return Ok("Partner je dodat u konzorcijum.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idUgovora}/{idPartnera}")]
        public ActionResult Update(int idUgovora, int idPartnera, [FromBody] PartnerUKonzorcijumuUpsertDto dto)
        {
            try
            {
                dto.IdUgovora = idUgovora;
                dto.IdPartnera = idPartnera;

                var greskaValidacije = ValidirajPartneraUKonzorcijumu(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var partnerUKonzorcijumu = session.Query<PartnerUKonzorcijumu>()
                    .FirstOrDefault(p =>
                        p.KonzorcioniUgovor.IdUgovora == idUgovora &&
                        p.Partner.IdPartnera == idPartnera);

                if (partnerUKonzorcijumu == null)
                {
                    return NotFound("Partner u konzorcijumu ne postoji.");
                }

                partnerUKonzorcijumu.UlogaUKonzorcijumu = dto.UlogaUKonzorcijumu;

                session.Update(partnerUKonzorcijumu);
                transaction.Commit();

                return Ok("Partner u konzorcijumu je ažuriran.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idUgovora}/{idPartnera}")]
        public ActionResult Delete(int idUgovora, int idPartnera)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var partnerUKonzorcijumu = session.Query<PartnerUKonzorcijumu>()
                    .FirstOrDefault(p =>
                        p.KonzorcioniUgovor.IdUgovora == idUgovora &&
                        p.Partner.IdPartnera == idPartnera);

                if (partnerUKonzorcijumu == null)
                {
                    return NotFound("Partner u konzorcijumu ne postoji.");
                }

                session.Delete(partnerUKonzorcijumu);
                transaction.Commit();

                return Ok("Partner je uklonjen iz konzorcijuma.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}