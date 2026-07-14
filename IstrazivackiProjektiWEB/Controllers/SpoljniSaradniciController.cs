using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpoljniSaradniciController : ControllerBase
    {
        private static string? ValidirajSpoljnogSaradnika(SpoljniSaradnikUpsertDto dto)
        {
            if (dto.IdOsobe <= 0)
            {
                return "ID osobe mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.TipSaradnje))
            {
                return "Tip saradnje je obavezan.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<SpoljniSaradnikDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var saradnici = session.Query<SpoljniSaradnik>()
                    .ToList()
                    .Select(s =>
                    {
                        var osoba = session.Get<Osoba>(s.IdOsobe);

                        return new SpoljniSaradnikDto
                        {
                            IdOsobe = s.IdOsobe,

                            ImePrezime = osoba != null
                                ? $"{osoba.Ime} {osoba.Prezime}"
                                : null,

                            TipSaradnje = s.TipSaradnje
                        };
                    })
                    .ToList();

                return Ok(saradnici);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idOsobe}")]
        public ActionResult<SpoljniSaradnikDto> GetById(int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var saradnik = session.Get<SpoljniSaradnik>(idOsobe);

                if (saradnik == null)
                {
                    return NotFound($"Spoljni saradnik sa ID osobe {idOsobe} ne postoji.");
                }

                var osoba = session.Get<Osoba>(idOsobe);

                var dto = new SpoljniSaradnikDto
                {
                    IdOsobe = saradnik.IdOsobe,

                    ImePrezime = osoba != null
                        ? $"{osoba.Ime} {osoba.Prezime}"
                        : null,

                    TipSaradnje = saradnik.TipSaradnje
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] SpoljniSaradnikUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajSpoljnogSaradnika(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var osoba = session.Get<Osoba>(dto.IdOsobe);

                if (osoba == null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} ne postoji.");
                }

                var vecPostoji = session.Get<SpoljniSaradnik>(dto.IdOsobe);

                if (vecPostoji != null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} već postoji kao spoljni saradnik.");
                }

                var saradnik = new SpoljniSaradnik
                {
                    IdOsobe = dto.IdOsobe,
                    TipSaradnje = dto.TipSaradnje
                };

                session.Save(saradnik);
                transaction.Commit();

                return Ok("Spoljni saradnik je dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idOsobe}")]
        public ActionResult Update(int idOsobe, [FromBody] SpoljniSaradnikUpsertDto dto)
        {
            try
            {
                dto.IdOsobe = idOsobe;

                var greskaValidacije = ValidirajSpoljnogSaradnika(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var saradnik = session.Get<SpoljniSaradnik>(idOsobe);

                if (saradnik == null)
                {
                    return NotFound($"Spoljni saradnik sa ID osobe {idOsobe} ne postoji.");
                }

                saradnik.TipSaradnje = dto.TipSaradnje;

                session.Update(saradnik);
                transaction.Commit();

                return Ok("Spoljni saradnik je ažuriran.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idOsobe}")]
        public ActionResult Delete(int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var saradnik = session.Get<SpoljniSaradnik>(idOsobe);

                if (saradnik == null)
                {
                    return NotFound($"Spoljni saradnik sa ID osobe {idOsobe} ne postoji.");
                }

                session.Delete(saradnik);
                transaction.Commit();

                return Ok("Spoljni saradnik je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}