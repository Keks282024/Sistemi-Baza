using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SastanciController : ControllerBase
    {
        private static string? ValidirajSastanak(SastanakUpsertDto dto)
        {
            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (dto.Datum == default)
            {
                return "Datum sastanka je obavezan.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<SastanakDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var sastanci = session.Query<Sastanak>()
                    .ToList()
                    .Select(s => new SastanakDto
                    {
                        IdSastanka = s.IdSastanka,

                        IdProjekta = s.Projekat.IdProjekta,
                        NazivProjekta = s.Projekat.Akronim ?? s.Projekat.Naziv,

                        Datum = s.Datum,
                        Lokacija = s.Lokacija,
                        Agenda = s.Agenda,
                        Zapisnik = s.Zapisnik,
                        Odluke = s.Odluke
                    })
                    .ToList();

                return Ok(sastanci);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<SastanakDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var s = session.Get<Sastanak>(id);

                if (s == null)
                {
                    return NotFound($"Sastanak sa ID {id} ne postoji.");
                }

                var dto = new SastanakDto
                {
                    IdSastanka = s.IdSastanka,

                    IdProjekta = s.Projekat.IdProjekta,
                    NazivProjekta = s.Projekat.Akronim ?? s.Projekat.Naziv,

                    Datum = s.Datum,
                    Lokacija = s.Lokacija,
                    Agenda = s.Agenda,
                    Zapisnik = s.Zapisnik,
                    Odluke = s.Odluke
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] SastanakUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajSastanak(dto);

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

                int noviId = session.Query<Sastanak>().Any()
                    ? session.Query<Sastanak>().Max(s => s.IdSastanka) + 1
                    : 1;

                var sastanak = new Sastanak
                {
                    IdSastanka = noviId,
                    Projekat = projekat,
                    Datum = dto.Datum,
                    Lokacija = dto.Lokacija,
                    Agenda = dto.Agenda,
                    Zapisnik = dto.Zapisnik,
                    Odluke = dto.Odluke
                };

                session.Save(sastanak);
                transaction.Commit();

                return Ok($"Sastanak je dodat. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] SastanakUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajSastanak(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var sastanak = session.Get<Sastanak>(id);

                if (sastanak == null)
                {
                    return NotFound($"Sastanak sa ID {id} ne postoji.");
                }

                var projekat = session.Get<Projekat>(dto.IdProjekta);

                if (projekat == null)
                {
                    return BadRequest($"Projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                sastanak.Projekat = projekat;
                sastanak.Datum = dto.Datum;
                sastanak.Lokacija = dto.Lokacija;
                sastanak.Agenda = dto.Agenda;
                sastanak.Zapisnik = dto.Zapisnik;
                sastanak.Odluke = dto.Odluke;

                session.Update(sastanak);
                transaction.Commit();

                return Ok("Sastanak je ažuriran.");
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

                var sastanak = session.Get<Sastanak>(id);

                if (sastanak == null)
                {
                    return NotFound($"Sastanak sa ID {id} ne postoji.");
                }

                session.Delete(sastanak);
                transaction.Commit();

                return Ok("Sastanak je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}