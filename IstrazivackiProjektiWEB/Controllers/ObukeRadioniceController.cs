using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ObukeRadioniceController : ControllerBase
    {
        private static string? ValidirajObuku(ObukaRadionicaUpsertDto dto)
        {
            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Tema))
            {
                return "Tema obuke/radionice je obavezna.";
            }

            if (dto.DatumOd == default)
            {
                return "Datum početka je obavezan.";
            }

            if (dto.DatumDo == default)
            {
                return "Datum završetka je obavezan.";
            }

            if (dto.DatumDo < dto.DatumOd)
            {
                return "Datum završetka ne može biti pre datuma početka.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<ObukaRadionicaDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var obuke = session.Query<ObukaRadionica>()
                    .ToList()
                    .Select(o => new ObukaRadionicaDto
                    {
                        IdObuke = o.IdObuke,

                        IdProjekta = o.Projekat.IdProjekta,
                        NazivProjekta = o.Projekat.Akronim ?? o.Projekat.Naziv,

                        Tema = o.Tema,
                        DatumOd = o.DatumOd,
                        DatumDo = o.DatumDo,
                        Materijali = o.Materijali,
                        Evaluacija = o.Evaluacija
                    })
                    .ToList();

                return Ok(obuke);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<ObukaRadionicaDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var o = session.Get<ObukaRadionica>(id);

                if (o == null)
                {
                    return NotFound($"Obuka/radionica sa ID {id} ne postoji.");
                }

                var dto = new ObukaRadionicaDto
                {
                    IdObuke = o.IdObuke,

                    IdProjekta = o.Projekat.IdProjekta,
                    NazivProjekta = o.Projekat.Akronim ?? o.Projekat.Naziv,

                    Tema = o.Tema,
                    DatumOd = o.DatumOd,
                    DatumDo = o.DatumDo,
                    Materijali = o.Materijali,
                    Evaluacija = o.Evaluacija
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] ObukaRadionicaUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajObuku(dto);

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

                int noviId = session.Query<ObukaRadionica>().Any()
                    ? session.Query<ObukaRadionica>().Max(o => o.IdObuke) + 1
                    : 1;

                var obuka = new ObukaRadionica
                {
                    IdObuke = noviId,
                    Projekat = projekat,
                    Tema = dto.Tema,
                    DatumOd = dto.DatumOd,
                    DatumDo = dto.DatumDo,
                    Materijali = dto.Materijali,
                    Evaluacija = dto.Evaluacija
                };

                session.Save(obuka);
                transaction.Commit();

                return Ok($"Obuka/radionica je dodata. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] ObukaRadionicaUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajObuku(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var obuka = session.Get<ObukaRadionica>(id);

                if (obuka == null)
                {
                    return NotFound($"Obuka/radionica sa ID {id} ne postoji.");
                }

                var projekat = session.Get<Projekat>(dto.IdProjekta);

                if (projekat == null)
                {
                    return BadRequest($"Projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                obuka.Projekat = projekat;
                obuka.Tema = dto.Tema;
                obuka.DatumOd = dto.DatumOd;
                obuka.DatumDo = dto.DatumDo;
                obuka.Materijali = dto.Materijali;
                obuka.Evaluacija = dto.Evaluacija;

                session.Update(obuka);
                transaction.Commit();

                return Ok("Obuka/radionica je ažurirana.");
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

                var obuka = session.Get<ObukaRadionica>(id);

                if (obuka == null)
                {
                    return NotFound($"Obuka/radionica sa ID {id} ne postoji.");
                }

                session.Delete(obuka);
                transaction.Commit();

                return Ok("Obuka/radionica je obrisana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}