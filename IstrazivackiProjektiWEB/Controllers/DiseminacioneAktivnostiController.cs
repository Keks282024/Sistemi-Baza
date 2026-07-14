using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiseminacioneAktivnostiController : ControllerBase
    {
        private static string? ValidirajDiseminacionuAktivnost(DiseminacionaAktivnostUpsertDto dto)
        {
            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.VrstaAktivnosti))
            {
                return "Vrsta aktivnosti je obavezna.";
            }

            if (dto.Datum == default)
            {
                return "Datum aktivnosti je obavezan.";
            }

            if (dto.BrojUcesnika.HasValue && dto.BrojUcesnika.Value < 0)
            {
                return "Broj učesnika ne može biti negativan.";
            }

            if (dto.BrojPregleda.HasValue && dto.BrojPregleda.Value < 0)
            {
                return "Broj pregleda ne može biti negativan.";
            }

            if (dto.BrojObjavaUMedijima.HasValue && dto.BrojObjavaUMedijima.Value < 0)
            {
                return "Broj objava u medijima ne može biti negativan.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<DiseminacionaAktivnostDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var aktivnosti = session.Query<DiseminacionaAktivnost>()
                    .ToList()
                    .Select(a => new DiseminacionaAktivnostDto
                    {
                        IdAktivnosti = a.IdAktivnosti,

                        IdProjekta = a.Projekat.IdProjekta,
                        NazivProjekta = a.Projekat.Akronim ?? a.Projekat.Naziv,

                        VrstaAktivnosti = a.VrstaAktivnosti,
                        CiljnaGrupa = a.CiljnaGrupa,
                        KanalKomunikacije = a.KanalKomunikacije,
                        Datum = a.Datum,

                        IdOdgovorneOsobe = a.OdgovornaOsoba?.IdOsobe,
                        ImePrezimeOdgovorneOsobe = a.OdgovornaOsoba != null
                            ? $"{a.OdgovornaOsoba.Ime} {a.OdgovornaOsoba.Prezime}"
                            : null,

                        BrojUcesnika = a.BrojUcesnika,
                        BrojPregleda = a.BrojPregleda,
                        BrojObjavaUMedijima = a.BrojObjavaUMedijima,
                        OpisPokazatelja = a.OpisPokazatelja
                    })
                    .ToList();

                return Ok(aktivnosti);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<DiseminacionaAktivnostDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var a = session.Get<DiseminacionaAktivnost>(id);

                if (a == null)
                {
                    return NotFound($"Diseminaciona aktivnost sa ID {id} ne postoji.");
                }

                var dto = new DiseminacionaAktivnostDto
                {
                    IdAktivnosti = a.IdAktivnosti,

                    IdProjekta = a.Projekat.IdProjekta,
                    NazivProjekta = a.Projekat.Akronim ?? a.Projekat.Naziv,

                    VrstaAktivnosti = a.VrstaAktivnosti,
                    CiljnaGrupa = a.CiljnaGrupa,
                    KanalKomunikacije = a.KanalKomunikacije,
                    Datum = a.Datum,

                    IdOdgovorneOsobe = a.OdgovornaOsoba?.IdOsobe,
                    ImePrezimeOdgovorneOsobe = a.OdgovornaOsoba != null
                        ? $"{a.OdgovornaOsoba.Ime} {a.OdgovornaOsoba.Prezime}"
                        : null,

                    BrojUcesnika = a.BrojUcesnika,
                    BrojPregleda = a.BrojPregleda,
                    BrojObjavaUMedijima = a.BrojObjavaUMedijima,
                    OpisPokazatelja = a.OpisPokazatelja
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] DiseminacionaAktivnostUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajDiseminacionuAktivnost(dto);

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

                Osoba? odgovornaOsoba = null;

                if (dto.IdOdgovorneOsobe.HasValue)
                {
                    odgovornaOsoba = session.Get<Osoba>(dto.IdOdgovorneOsobe.Value);

                    if (odgovornaOsoba == null)
                    {
                        return BadRequest($"Osoba sa ID {dto.IdOdgovorneOsobe.Value} ne postoji.");
                    }
                }

                int noviId = session.Query<DiseminacionaAktivnost>().Any()
                    ? session.Query<DiseminacionaAktivnost>().Max(a => a.IdAktivnosti) + 1
                    : 1;

                var aktivnost = new DiseminacionaAktivnost
                {
                    IdAktivnosti = noviId,
                    Projekat = projekat,
                    VrstaAktivnosti = dto.VrstaAktivnosti,
                    CiljnaGrupa = dto.CiljnaGrupa,
                    KanalKomunikacije = dto.KanalKomunikacije,
                    Datum = dto.Datum,
                    OdgovornaOsoba = odgovornaOsoba,
                    BrojUcesnika = dto.BrojUcesnika,
                    BrojPregleda = dto.BrojPregleda,
                    BrojObjavaUMedijima = dto.BrojObjavaUMedijima,
                    OpisPokazatelja = dto.OpisPokazatelja
                };

                session.Save(aktivnost);
                transaction.Commit();

                return Ok($"Diseminaciona aktivnost je dodata. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] DiseminacionaAktivnostUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajDiseminacionuAktivnost(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var aktivnost = session.Get<DiseminacionaAktivnost>(id);

                if (aktivnost == null)
                {
                    return NotFound($"Diseminaciona aktivnost sa ID {id} ne postoji.");
                }

                var projekat = session.Get<Projekat>(dto.IdProjekta);

                if (projekat == null)
                {
                    return BadRequest($"Projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                Osoba? odgovornaOsoba = null;

                if (dto.IdOdgovorneOsobe.HasValue)
                {
                    odgovornaOsoba = session.Get<Osoba>(dto.IdOdgovorneOsobe.Value);

                    if (odgovornaOsoba == null)
                    {
                        return BadRequest($"Osoba sa ID {dto.IdOdgovorneOsobe.Value} ne postoji.");
                    }
                }

                aktivnost.Projekat = projekat;
                aktivnost.VrstaAktivnosti = dto.VrstaAktivnosti;
                aktivnost.CiljnaGrupa = dto.CiljnaGrupa;
                aktivnost.KanalKomunikacije = dto.KanalKomunikacije;
                aktivnost.Datum = dto.Datum;
                aktivnost.OdgovornaOsoba = odgovornaOsoba;
                aktivnost.BrojUcesnika = dto.BrojUcesnika;
                aktivnost.BrojPregleda = dto.BrojPregleda;
                aktivnost.BrojObjavaUMedijima = dto.BrojObjavaUMedijima;
                aktivnost.OpisPokazatelja = dto.OpisPokazatelja;

                session.Update(aktivnost);
                transaction.Commit();

                return Ok("Diseminaciona aktivnost je ažurirana.");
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

                var aktivnost = session.Get<DiseminacionaAktivnost>(id);

                if (aktivnost == null)
                {
                    return NotFound($"Diseminaciona aktivnost sa ID {id} ne postoji.");
                }

                session.Delete(aktivnost);
                transaction.Commit();

                return Ok("Diseminaciona aktivnost je obrisana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}