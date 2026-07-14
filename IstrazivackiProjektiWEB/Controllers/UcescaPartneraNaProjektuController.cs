using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UcescaPartneraNaProjektuController : ControllerBase
    {
        private static string? ValidirajUcesce(UcescePartneraNaProjektuUpsertDto dto)
        {
            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (dto.IdPartnera <= 0)
            {
                return "ID partnera mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.UlogaNaProjektu))
            {
                return "Uloga partnera na projektu je obavezna.";
            }

            if (dto.DatumOd.HasValue &&
                dto.DatumDo.HasValue &&
                dto.DatumDo.Value < dto.DatumOd.Value)
            {
                return "Datum završetka ne može biti pre datuma početka.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<UcescePartneraNaProjektuDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var ucesca = session.Query<UcescePartneraNaProjektu>()
                    .ToList()
                    .Select(u => new UcescePartneraNaProjektuDto
                    {
                        IdProjekta = u.Projekat.IdProjekta,
                        NazivProjekta = u.Projekat.Akronim ?? u.Projekat.Naziv,

                        IdPartnera = u.Partner.IdPartnera,
                        NazivPartnera = u.Partner.Naziv,

                        UlogaNaProjektu = u.UlogaNaProjektu,
                        DatumOd = u.DatumOd,
                        DatumDo = u.DatumDo
                    })
                    .ToList();

                return Ok(ucesca);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idProjekta}/{idPartnera}")]
        public ActionResult<UcescePartneraNaProjektuDto> GetById(int idProjekta, int idPartnera)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var ucesce = session.Query<UcescePartneraNaProjektu>()
                    .FirstOrDefault(u =>
                        u.Projekat.IdProjekta == idProjekta &&
                        u.Partner.IdPartnera == idPartnera);

                if (ucesce == null)
                {
                    return NotFound("Učešće partnera na projektu ne postoji.");
                }

                var dto = new UcescePartneraNaProjektuDto
                {
                    IdProjekta = ucesce.Projekat.IdProjekta,
                    NazivProjekta = ucesce.Projekat.Akronim ?? ucesce.Projekat.Naziv,

                    IdPartnera = ucesce.Partner.IdPartnera,
                    NazivPartnera = ucesce.Partner.Naziv,

                    UlogaNaProjektu = ucesce.UlogaNaProjektu,
                    DatumOd = ucesce.DatumOd,
                    DatumDo = ucesce.DatumDo
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] UcescePartneraNaProjektuUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajUcesce(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var projekat = session.Get<Projekat>(dto.IdProjekta);

                if (projekat == null)
                {
                    return BadRequest($"Projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                var partner = session.Get<Partner>(dto.IdPartnera);

                if (partner == null)
                {
                    return BadRequest($"Partner sa ID {dto.IdPartnera} ne postoji.");
                }

                bool vecPostoji = session.Query<UcescePartneraNaProjektu>()
                    .Any(u =>
                        u.Projekat.IdProjekta == dto.IdProjekta &&
                        u.Partner.IdPartnera == dto.IdPartnera);

                if (vecPostoji)
                {
                    return BadRequest("Ovaj partner već učestvuje na datom projektu.");
                }

                var ucesce = new UcescePartneraNaProjektu
                {
                    Projekat = projekat,
                    Partner = partner,
                    UlogaNaProjektu = dto.UlogaNaProjektu,
                    DatumOd = dto.DatumOd,
                    DatumDo = dto.DatumDo
                };

                session.Save(ucesce);
                transaction.Commit();

                return Ok("Učešće partnera na projektu je dodato.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idProjekta}/{idPartnera}")]
        public ActionResult Update(int idProjekta, int idPartnera, [FromBody] UcescePartneraNaProjektuUpsertDto dto)
        {
            try
            {
                dto.IdProjekta = idProjekta;
                dto.IdPartnera = idPartnera;

                var greskaValidacije = ValidirajUcesce(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var ucesce = session.Query<UcescePartneraNaProjektu>()
                    .FirstOrDefault(u =>
                        u.Projekat.IdProjekta == idProjekta &&
                        u.Partner.IdPartnera == idPartnera);

                if (ucesce == null)
                {
                    return NotFound("Učešće partnera na projektu ne postoji.");
                }

                ucesce.UlogaNaProjektu = dto.UlogaNaProjektu;
                ucesce.DatumOd = dto.DatumOd;
                ucesce.DatumDo = dto.DatumDo;

                session.Update(ucesce);
                transaction.Commit();

                return Ok("Učešće partnera na projektu je ažurirano.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idProjekta}/{idPartnera}")]
        public ActionResult Delete(int idProjekta, int idPartnera)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var ucesce = session.Query<UcescePartneraNaProjektu>()
                    .FirstOrDefault(u =>
                        u.Projekat.IdProjekta == idProjekta &&
                        u.Partner.IdPartnera == idPartnera);

                if (ucesce == null)
                {
                    return NotFound("Učešće partnera na projektu ne postoji.");
                }

                session.Delete(ucesce);
                transaction.Commit();

                return Ok("Učešće partnera na projektu je obrisano.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}