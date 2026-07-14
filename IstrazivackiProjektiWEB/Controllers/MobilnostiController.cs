using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MobilnostiController : ControllerBase
    {
        private static string? ValidirajMobilnost(MobilnostUpsertDto dto)
        {
            if (dto.IdOsobe <= 0)
            {
                return "ID osobe mora biti veći od 0.";
            }

            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.CiljMobilnosti))
            {
                return "Cilj mobilnosti je obavezan.";
            }

            if (dto.DatumDo < dto.DatumOd)
            {
                return "Datum završetka mobilnosti ne može biti pre datuma početka.";
            }

            if (dto.Troskovi.HasValue && dto.Troskovi.Value < 0)
            {
                return "Troškovi ne mogu biti negativni.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<MobilnostDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var mobilnosti = session.Query<Mobilnost>()
                    .ToList()
                    .Select(m => new MobilnostDto
                    {
                        IdMobilnosti = m.IdMobilnosti,

                        IdOsobe = m.Osoba.IdOsobe,
                        ImePrezimeOsobe = $"{m.Osoba.Ime} {m.Osoba.Prezime}",

                        IdProjekta = m.Projekat.IdProjekta,
                        NazivProjekta = m.Projekat.Akronim ?? m.Projekat.Naziv,

                        IdPolazneInstitucije = m.PolaznaInstitucija?.IdPartnera,
                        NazivPolazneInstitucije = m.PolaznaInstitucija?.Naziv,

                        IdOdredisneInstitucije = m.OdredisnaInstitucija?.IdPartnera,
                        NazivOdredisneInstitucije = m.OdredisnaInstitucija?.Naziv,

                        CiljMobilnosti = m.CiljMobilnosti,
                        DatumOd = m.DatumOd,
                        DatumDo = m.DatumDo,
                        Troskovi = m.Troskovi
                    })
                    .ToList();

                return Ok(mobilnosti);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<MobilnostDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var m = session.Get<Mobilnost>(id);

                if (m == null)
                {
                    return NotFound($"Mobilnost sa ID {id} ne postoji.");
                }

                var dto = new MobilnostDto
                {
                    IdMobilnosti = m.IdMobilnosti,

                    IdOsobe = m.Osoba.IdOsobe,
                    ImePrezimeOsobe = $"{m.Osoba.Ime} {m.Osoba.Prezime}",

                    IdProjekta = m.Projekat.IdProjekta,
                    NazivProjekta = m.Projekat.Akronim ?? m.Projekat.Naziv,

                    IdPolazneInstitucije = m.PolaznaInstitucija?.IdPartnera,
                    NazivPolazneInstitucije = m.PolaznaInstitucija?.Naziv,

                    IdOdredisneInstitucije = m.OdredisnaInstitucija?.IdPartnera,
                    NazivOdredisneInstitucije = m.OdredisnaInstitucija?.Naziv,

                    CiljMobilnosti = m.CiljMobilnosti,
                    DatumOd = m.DatumOd,
                    DatumDo = m.DatumDo,
                    Troskovi = m.Troskovi
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] MobilnostUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajMobilnost(dto);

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

                Partner? polaznaInstitucija = null;

                if (dto.IdPolazneInstitucije.HasValue)
                {
                    polaznaInstitucija = session.Get<Partner>(dto.IdPolazneInstitucije.Value);

                    if (polaznaInstitucija == null)
                    {
                        return BadRequest($"Polazna institucija sa ID {dto.IdPolazneInstitucije.Value} ne postoji.");
                    }
                }

                Partner? odredisnaInstitucija = null;

                if (dto.IdOdredisneInstitucije.HasValue)
                {
                    odredisnaInstitucija = session.Get<Partner>(dto.IdOdredisneInstitucije.Value);

                    if (odredisnaInstitucija == null)
                    {
                        return BadRequest($"Odredišna institucija sa ID {dto.IdOdredisneInstitucije.Value} ne postoji.");
                    }
                }

                int noviId = session.Query<Mobilnost>().Any()
                    ? session.Query<Mobilnost>().Max(m => m.IdMobilnosti) + 1
                    : 1;

                var mobilnost = new Mobilnost
                {
                    IdMobilnosti = noviId,
                    Osoba = osoba,
                    Projekat = projekat,
                    PolaznaInstitucija = polaznaInstitucija,
                    OdredisnaInstitucija = odredisnaInstitucija,
                    CiljMobilnosti = dto.CiljMobilnosti,
                    DatumOd = dto.DatumOd,
                    DatumDo = dto.DatumDo,
                    Troskovi = dto.Troskovi
                };

                session.Save(mobilnost);
                transaction.Commit();

                return Ok($"Mobilnost je dodata. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] MobilnostUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajMobilnost(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var mobilnost = session.Get<Mobilnost>(id);

                if (mobilnost == null)
                {
                    return NotFound($"Mobilnost sa ID {id} ne postoji.");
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

                Partner? polaznaInstitucija = null;

                if (dto.IdPolazneInstitucije.HasValue)
                {
                    polaznaInstitucija = session.Get<Partner>(dto.IdPolazneInstitucije.Value);

                    if (polaznaInstitucija == null)
                    {
                        return BadRequest($"Polazna institucija sa ID {dto.IdPolazneInstitucije.Value} ne postoji.");
                    }
                }

                Partner? odredisnaInstitucija = null;

                if (dto.IdOdredisneInstitucije.HasValue)
                {
                    odredisnaInstitucija = session.Get<Partner>(dto.IdOdredisneInstitucije.Value);

                    if (odredisnaInstitucija == null)
                    {
                        return BadRequest($"Odredišna institucija sa ID {dto.IdOdredisneInstitucije.Value} ne postoji.");
                    }
                }

                mobilnost.Osoba = osoba;
                mobilnost.Projekat = projekat;
                mobilnost.PolaznaInstitucija = polaznaInstitucija;
                mobilnost.OdredisnaInstitucija = odredisnaInstitucija;
                mobilnost.CiljMobilnosti = dto.CiljMobilnosti;
                mobilnost.DatumOd = dto.DatumOd;
                mobilnost.DatumDo = dto.DatumDo;
                mobilnost.Troskovi = dto.Troskovi;

                session.Update(mobilnost);
                transaction.Commit();

                return Ok("Mobilnost je ažurirana.");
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

                var mobilnost = session.Get<Mobilnost>(id);

                if (mobilnost == null)
                {
                    return NotFound($"Mobilnost sa ID {id} ne postoji.");
                }

                session.Delete(mobilnost);
                transaction.Commit();

                return Ok("Mobilnost je obrisana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}