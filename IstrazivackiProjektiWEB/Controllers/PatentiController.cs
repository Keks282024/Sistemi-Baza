using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatentiController : ControllerBase
    {
        private static void NormalizujPatent(PatentUpsertDto dto)
        {
            dto.StatusPatenta = dto.StatusPatenta?.Trim().ToUpper();
            dto.BrojPatenta = dto.BrojPatenta?.Trim();
        }

        private static string? ValidirajPatent(PatentUpsertDto dto)
        {
            if (dto.IdRezultata <= 0)
            {
                return "ID rezultata mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.BrojPatenta))
            {
                return "Broj patenta je obavezan.";
            }

            if (string.IsNullOrWhiteSpace(dto.StatusPatenta))
            {
                return "Status patenta je obavezan.";
            }

            if (dto.DatumPrijave.HasValue &&
                dto.DatumOdobrenja.HasValue &&
                dto.DatumOdobrenja.Value < dto.DatumPrijave.Value)
            {
                return "Datum odobrenja ne može biti pre datuma prijave.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<PatentDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var patenti = session.Query<Patent>()
                    .ToList()
                    .Select(p =>
                    {
                        var rezultat = session.Get<Rezultat>(p.IdRezultata);

                        return new PatentDto
                        {
                            IdRezultata = p.IdRezultata,
                            NazivRezultata = rezultat?.Naziv,
                            BrojPatenta = p.BrojPatenta,
                            DatumPrijave = p.DatumPrijave,
                            DatumOdobrenja = p.DatumOdobrenja,
                            StatusPatenta = p.StatusPatenta
                        };
                    })
                    .ToList();

                return Ok(patenti);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idRezultata}")]
        public ActionResult<PatentDto> GetById(int idRezultata)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var patent = session.Get<Patent>(idRezultata);

                if (patent == null)
                {
                    return NotFound($"Patent za rezultat sa ID {idRezultata} ne postoji.");
                }

                var rezultat = session.Get<Rezultat>(idRezultata);

                var dto = new PatentDto
                {
                    IdRezultata = patent.IdRezultata,
                    NazivRezultata = rezultat?.Naziv,
                    BrojPatenta = patent.BrojPatenta,
                    DatumPrijave = patent.DatumPrijave,
                    DatumOdobrenja = patent.DatumOdobrenja,
                    StatusPatenta = patent.StatusPatenta
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] PatentUpsertDto dto)
        {
            try
            {
                NormalizujPatent(dto);

                var greskaValidacije = ValidirajPatent(dto);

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

                if (rezultat.TipRezultata != "PATENT")
                {
                    return BadRequest("Rezultat mora imati tip PATENT da bi se dodali detalji patenta.");
                }

                var vecPostoji = session.Get<Patent>(dto.IdRezultata);

                if (vecPostoji != null)
                {
                    return BadRequest($"Patent za rezultat sa ID {dto.IdRezultata} već postoji.");
                }

                bool brojPatentaPostoji = session.Query<Patent>()
                    .Any(p => p.BrojPatenta == dto.BrojPatenta);

                if (brojPatentaPostoji)
                {
                    return BadRequest($"Patent sa brojem '{dto.BrojPatenta}' već postoji.");
                }

                var patent = new Patent
                {
                    IdRezultata = dto.IdRezultata,
                    BrojPatenta = dto.BrojPatenta,
                    DatumPrijave = dto.DatumPrijave,
                    DatumOdobrenja = dto.DatumOdobrenja,
                    StatusPatenta = dto.StatusPatenta
                };

                session.Save(patent);
                transaction.Commit();

                return Ok("Patent je dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idRezultata}")]
        public ActionResult Update(int idRezultata, [FromBody] PatentUpsertDto dto)
        {
            try
            {
                dto.IdRezultata = idRezultata;

                NormalizujPatent(dto);

                var greskaValidacije = ValidirajPatent(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var patent = session.Get<Patent>(idRezultata);

                if (patent == null)
                {
                    return NotFound($"Patent za rezultat sa ID {idRezultata} ne postoji.");
                }

                bool brojPatentaPostoji = session.Query<Patent>()
                    .Any(p => p.BrojPatenta == dto.BrojPatenta &&
                              p.IdRezultata != idRezultata);

                if (brojPatentaPostoji)
                {
                    return BadRequest($"Drugi patent sa brojem '{dto.BrojPatenta}' već postoji.");
                }

                patent.BrojPatenta = dto.BrojPatenta;
                patent.DatumPrijave = dto.DatumPrijave;
                patent.DatumOdobrenja = dto.DatumOdobrenja;
                patent.StatusPatenta = dto.StatusPatenta;

                session.Update(patent);
                transaction.Commit();

                return Ok("Patent je ažuriran.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idRezultata}")]
        public ActionResult Delete(int idRezultata)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var patent = session.Get<Patent>(idRezultata);

                if (patent == null)
                {
                    return NotFound($"Patent za rezultat sa ID {idRezultata} ne postoji.");
                }

                session.Delete(patent);
                transaction.Commit();

                return Ok("Patent je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}