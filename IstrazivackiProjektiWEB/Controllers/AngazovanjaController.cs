using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AngazovanjaController : ControllerBase
    {
        private static string? ValidirajAngazovanje(AngazovanjeUpsertDto dto)
        {
            if (dto.IdOsobe <= 0)
            {
                return "ID osobe mora biti veći od 0.";
            }

            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.UlogaNaProjektu))
            {
                return "Uloga na projektu je obavezna.";
            }

            if (dto.ProcenatAngazovanja < 0 || dto.ProcenatAngazovanja > 100)
            {
                return "Procenat angažovanja mora biti između 0 i 100.";
            }

            if (dto.DatumDo.HasValue && dto.DatumDo.Value < dto.DatumOd)
            {
                return "Datum završetka angažovanja ne može biti pre datuma početka.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<AngazovanjeDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var angazovanja = session.Query<Angazovanje>()
                    .ToList()
                    .Select(a => new AngazovanjeDto
                    {
                        IdAngazovanja = a.IdAngazovanja,

                        IdOsobe = a.Osoba.IdOsobe,
                        ImePrezimeOsobe = $"{a.Osoba.Ime} {a.Osoba.Prezime}",

                        IdProjekta = a.Projekat.IdProjekta,
                        NazivProjekta = a.Projekat.Akronim ?? a.Projekat.Naziv,

                        DatumOd = a.DatumOd,
                        DatumDo = a.DatumDo,

                        UlogaNaProjektu = a.UlogaNaProjektu,
                        ProcenatAngazovanja = a.ProcenatAngazovanja,

                        IdFinansijskogIzvora = a.FinansijskiIzvor?.IdFinansijskogIzvora,
                        NazivFinansijskogIzvora = a.FinansijskiIzvor?.Naziv
                    })
                    .ToList();

                return Ok(angazovanja);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<AngazovanjeDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var a = session.Get<Angazovanje>(id);

                if (a == null)
                {
                    return NotFound($"Angažovanje sa ID {id} ne postoji.");
                }

                var dto = new AngazovanjeDto
                {
                    IdAngazovanja = a.IdAngazovanja,

                    IdOsobe = a.Osoba.IdOsobe,
                    ImePrezimeOsobe = $"{a.Osoba.Ime} {a.Osoba.Prezime}",

                    IdProjekta = a.Projekat.IdProjekta,
                    NazivProjekta = a.Projekat.Akronim ?? a.Projekat.Naziv,

                    DatumOd = a.DatumOd,
                    DatumDo = a.DatumDo,

                    UlogaNaProjektu = a.UlogaNaProjektu,
                    ProcenatAngazovanja = a.ProcenatAngazovanja,

                    IdFinansijskogIzvora = a.FinansijskiIzvor?.IdFinansijskogIzvora,
                    NazivFinansijskogIzvora = a.FinansijskiIzvor?.Naziv
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] AngazovanjeUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajAngazovanje(dto);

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

                var projekat = session.Get<Projekat>(dto.IdProjekta);

                if (projekat == null)
                {
                    return BadRequest($"Projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                FinansijskiIzvor? finansijskiIzvor = null;

                if (dto.IdFinansijskogIzvora.HasValue)
                {
                    finansijskiIzvor = session.Get<FinansijskiIzvor>(dto.IdFinansijskogIzvora.Value);

                    if (finansijskiIzvor == null)
                    {
                        return BadRequest($"Finansijski izvor sa ID {dto.IdFinansijskogIzvora.Value} ne postoji.");
                    }
                }

                int noviId = session.Query<Angazovanje>().Any()
                    ? session.Query<Angazovanje>().Max(a => a.IdAngazovanja) + 1
                    : 1;

                var angazovanje = new Angazovanje
                {
                    IdAngazovanja = noviId,
                    Osoba = osoba,
                    Projekat = projekat,
                    DatumOd = dto.DatumOd,
                    DatumDo = dto.DatumDo,
                    UlogaNaProjektu = dto.UlogaNaProjektu,
                    ProcenatAngazovanja = dto.ProcenatAngazovanja,
                    FinansijskiIzvor = finansijskiIzvor
                };

                session.Save(angazovanje);
                transaction.Commit();

                return Ok($"Angažovanje je dodato. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] AngazovanjeUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajAngazovanje(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var angazovanje = session.Get<Angazovanje>(id);

                if (angazovanje == null)
                {
                    return NotFound($"Angažovanje sa ID {id} ne postoji.");
                }

                var osoba = session.Get<Osoba>(dto.IdOsobe);

                if (osoba == null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} ne postoji.");
                }

                var projekat = session.Get<Projekat>(dto.IdProjekta);

                if (projekat == null)
                {
                    return BadRequest($"Projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                FinansijskiIzvor? finansijskiIzvor = null;

                if (dto.IdFinansijskogIzvora.HasValue)
                {
                    finansijskiIzvor = session.Get<FinansijskiIzvor>(dto.IdFinansijskogIzvora.Value);

                    if (finansijskiIzvor == null)
                    {
                        return BadRequest($"Finansijski izvor sa ID {dto.IdFinansijskogIzvora.Value} ne postoji.");
                    }
                }

                angazovanje.Osoba = osoba;
                angazovanje.Projekat = projekat;
                angazovanje.DatumOd = dto.DatumOd;
                angazovanje.DatumDo = dto.DatumDo;
                angazovanje.UlogaNaProjektu = dto.UlogaNaProjektu;
                angazovanje.ProcenatAngazovanja = dto.ProcenatAngazovanja;
                angazovanje.FinansijskiIzvor = finansijskiIzvor;

                session.Update(angazovanje);
                transaction.Commit();

                return Ok("Angažovanje je ažurirano.");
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

                var angazovanje = session.Get<Angazovanje>(id);

                if (angazovanje == null)
                {
                    return NotFound($"Angažovanje sa ID {id} ne postoji.");
                }

                session.Delete(angazovanje);
                transaction.Commit();

                return Ok("Angažovanje je obrisano.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}