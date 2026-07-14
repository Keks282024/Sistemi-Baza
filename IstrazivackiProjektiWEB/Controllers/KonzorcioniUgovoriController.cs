using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KonzorcioniUgovoriController : ControllerBase
    {
        private static string? ValidirajUgovor(KonzorcioniUgovorUpsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.BrojUgovora))
            {
                return "Broj ugovora je obavezan.";
            }

            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (dto.DatumOd.HasValue &&
                dto.DatumDo.HasValue &&
                dto.DatumDo.Value < dto.DatumOd.Value)
            {
                return "Datum završetka ugovora ne može biti pre datuma početka.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<KonzorcioniUgovorDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var ugovori = session.Query<KonzorcioniUgovor>()
                    .ToList()
                    .Select(u => new KonzorcioniUgovorDto
                    {
                        IdUgovora = u.IdUgovora,
                        BrojUgovora = u.BrojUgovora,
                        DatumPotpisivanja = u.DatumPotpisivanja,
                        DatumOd = u.DatumOd,
                        DatumDo = u.DatumDo,

                        IdProjekta = u.Projekat.IdProjekta,
                        NazivProjekta = u.Projekat.Akronim ?? u.Projekat.Naziv
                    })
                    .ToList();

                return Ok(ugovori);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<KonzorcioniUgovorDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var u = session.Get<KonzorcioniUgovor>(id);

                if (u == null)
                {
                    return NotFound($"Konzorcioni ugovor sa ID {id} ne postoji.");
                }

                var dto = new KonzorcioniUgovorDto
                {
                    IdUgovora = u.IdUgovora,
                    BrojUgovora = u.BrojUgovora,
                    DatumPotpisivanja = u.DatumPotpisivanja,
                    DatumOd = u.DatumOd,
                    DatumDo = u.DatumDo,

                    IdProjekta = u.Projekat.IdProjekta,
                    NazivProjekta = u.Projekat.Akronim ?? u.Projekat.Naziv
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] KonzorcioniUgovorUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajUgovor(dto);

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

                bool brojPostoji = session.Query<KonzorcioniUgovor>()
                    .Any(u => u.BrojUgovora == dto.BrojUgovora);

                if (brojPostoji)
                {
                    return BadRequest($"Konzorcioni ugovor sa brojem '{dto.BrojUgovora}' već postoji.");
                }

                int noviId = session.Query<KonzorcioniUgovor>().Any()
                    ? session.Query<KonzorcioniUgovor>().Max(u => u.IdUgovora) + 1
                    : 1;

                var ugovor = new KonzorcioniUgovor
                {
                    IdUgovora = noviId,
                    BrojUgovora = dto.BrojUgovora,
                    DatumPotpisivanja = dto.DatumPotpisivanja,
                    DatumOd = dto.DatumOd,
                    DatumDo = dto.DatumDo,
                    Projekat = projekat
                };

                session.Save(ugovor);
                transaction.Commit();

                return Ok($"Konzorcioni ugovor je dodat. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] KonzorcioniUgovorUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajUgovor(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var ugovor = session.Get<KonzorcioniUgovor>(id);

                if (ugovor == null)
                {
                    return NotFound($"Konzorcioni ugovor sa ID {id} ne postoji.");
                }

                var projekat = session.Get<Projekat>(dto.IdProjekta);

                if (projekat == null)
                {
                    return BadRequest($"Projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                bool brojPostoji = session.Query<KonzorcioniUgovor>()
                    .Any(u => u.BrojUgovora == dto.BrojUgovora &&
                              u.IdUgovora != id);

                if (brojPostoji)
                {
                    return BadRequest($"Drugi konzorcioni ugovor sa brojem '{dto.BrojUgovora}' već postoji.");
                }

                ugovor.BrojUgovora = dto.BrojUgovora;
                ugovor.DatumPotpisivanja = dto.DatumPotpisivanja;
                ugovor.DatumOd = dto.DatumOd;
                ugovor.DatumDo = dto.DatumDo;
                ugovor.Projekat = projekat;

                session.Update(ugovor);
                transaction.Commit();

                return Ok("Konzorcioni ugovor je ažuriran.");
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

                var ugovor = session.Get<KonzorcioniUgovor>(id);

                if (ugovor == null)
                {
                    return NotFound($"Konzorcioni ugovor sa ID {id} ne postoji.");
                }

                session.Delete(ugovor);
                transaction.Commit();

                return Ok("Konzorcioni ugovor je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}