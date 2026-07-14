using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoftverController : ControllerBase
    {
        private static string? ValidirajSoftver(SoftverUpsertDto dto)
        {
            if (dto.IdRezultata <= 0)
            {
                return "ID rezultata mora biti veći od 0.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<SoftverDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var softveri = session.Query<Softver>()
                    .ToList()
                    .Select(s =>
                    {
                        var rezultat = session.Get<Rezultat>(s.IdRezultata);

                        return new SoftverDto
                        {
                            IdRezultata = s.IdRezultata,
                            NazivRezultata = rezultat?.Naziv,
                            Verzija = s.Verzija,
                            RepozitorijumUrl = s.RepozitorijumUrl,
                            Licenca = s.Licenca,
                            Tehnologija = s.Tehnologija
                        };
                    })
                    .ToList();

                return Ok(softveri);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idRezultata}")]
        public ActionResult<SoftverDto> GetById(int idRezultata)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var softver = session.Get<Softver>(idRezultata);

                if (softver == null)
                {
                    return NotFound($"Softver za rezultat sa ID {idRezultata} ne postoji.");
                }

                var rezultat = session.Get<Rezultat>(idRezultata);

                var dto = new SoftverDto
                {
                    IdRezultata = softver.IdRezultata,
                    NazivRezultata = rezultat?.Naziv,
                    Verzija = softver.Verzija,
                    RepozitorijumUrl = softver.RepozitorijumUrl,
                    Licenca = softver.Licenca,
                    Tehnologija = softver.Tehnologija
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] SoftverUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajSoftver(dto);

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

                if (rezultat.TipRezultata != "SOFTVER")
                {
                    return BadRequest("Rezultat mora imati tip SOFTVER da bi se dodali detalji softvera.");
                }

                var vecPostoji = session.Get<Softver>(dto.IdRezultata);

                if (vecPostoji != null)
                {
                    return BadRequest($"Softver za rezultat sa ID {dto.IdRezultata} već postoji.");
                }

                var softver = new Softver
                {
                    IdRezultata = dto.IdRezultata,
                    Verzija = dto.Verzija,
                    RepozitorijumUrl = dto.RepozitorijumUrl,
                    Licenca = dto.Licenca,
                    Tehnologija = dto.Tehnologija
                };

                session.Save(softver);
                transaction.Commit();

                return Ok("Softver je dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idRezultata}")]
        public ActionResult Update(int idRezultata, [FromBody] SoftverUpsertDto dto)
        {
            try
            {
                dto.IdRezultata = idRezultata;

                var greskaValidacije = ValidirajSoftver(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var softver = session.Get<Softver>(idRezultata);

                if (softver == null)
                {
                    return NotFound($"Softver za rezultat sa ID {idRezultata} ne postoji.");
                }

                softver.Verzija = dto.Verzija;
                softver.RepozitorijumUrl = dto.RepozitorijumUrl;
                softver.Licenca = dto.Licenca;
                softver.Tehnologija = dto.Tehnologija;

                session.Update(softver);
                transaction.Commit();

                return Ok("Softver je ažuriran.");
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

                var softver = session.Get<Softver>(idRezultata);

                if (softver == null)
                {
                    return NotFound($"Softver za rezultat sa ID {idRezultata} ne postoji.");
                }

                session.Delete(softver);
                transaction.Commit();

                return Ok("Softver je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}