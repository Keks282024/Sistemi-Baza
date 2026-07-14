using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RezultatiController : ControllerBase
    {
        private static readonly string[] DozvoljeniStatusi =
        {
            "PLANIRAN",
            "U_TOKU",
            "REALIZOVAN",
            "ODLOZEN",
            "OTKAZAN"
        };

        private static readonly string[] DozvoljeniTipovi =
        {
            "PUBLIKACIJA",
            "PROTOTIP",
            "SOFTVER",
            "DATASET",
            "PATENT",
            "STUDIJA",
            "IZVESTAJ",
            "RADIONICA",
            "KURS",
            "STANDARD",
            "DEMONSTRATOR",
            "JAVNI_DOGADJAJ"
        };

        private static readonly string[] DozvoljeniNivoiVidljivosti =
        {
            "JAVNO",
            "INTERNO",
            "OGRANICENO",
            "POVERLJIVO"
        };

        private static void NormalizujRezultat(RezultatUpsertDto dto)
        {
            dto.Status = (dto.Status ?? string.Empty).Trim().ToUpper();
            dto.TipRezultata = (dto.TipRezultata ?? string.Empty).Trim().ToUpper();
            dto.NivoVidljivosti = (dto.NivoVidljivosti ?? string.Empty).Trim().ToUpper();
        }

        private static string? ValidirajRezultat(RezultatUpsertDto dto)
        {
            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Naziv))
            {
                return "Naziv rezultata je obavezan.";
            }

            if (string.IsNullOrWhiteSpace(dto.TipRezultata))
            {
                return "Tip rezultata je obavezan.";
            }

            if (!DozvoljeniTipovi.Contains(dto.TipRezultata))
            {
                return $"Neispravan tip rezultata. Dozvoljeno: {string.Join(", ", DozvoljeniTipovi)}";
            }

            if (string.IsNullOrWhiteSpace(dto.Status))
            {
                return "Status rezultata je obavezan.";
            }

            if (!DozvoljeniStatusi.Contains(dto.Status))
            {
                return $"Neispravan status rezultata. Dozvoljeno: {string.Join(", ", DozvoljeniStatusi)}";
            }

            if (string.IsNullOrWhiteSpace(dto.NivoVidljivosti))
            {
                return "Nivo vidljivosti je obavezan.";
            }

            if (!DozvoljeniNivoiVidljivosti.Contains(dto.NivoVidljivosti))
            {
                return $"Neispravan nivo vidljivosti. Dozvoljeno: {string.Join(", ", DozvoljeniNivoiVidljivosti)}";
            }

            if (dto.PlaniraniDatumRealizacije.HasValue &&
                dto.StvarniDatumRealizacije.HasValue &&
                dto.StvarniDatumRealizacije.Value < dto.PlaniraniDatumRealizacije.Value)
            {
                return "Stvarni datum realizacije ne može biti pre planiranog datuma realizacije.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<RezultatDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var rezultati = session.Query<Rezultat>()
                    .ToList()
                    .Select(r => new RezultatDto
                    {
                        IdRezultata = r.IdRezultata,

                        IdProjekta = r.Projekat.IdProjekta,
                        NazivProjekta = r.Projekat.Akronim ?? r.Projekat.Naziv,

                        Naziv = r.Naziv,
                        TipRezultata = r.TipRezultata,
                        Opis = r.Opis,
                        Status = r.Status,

                        PlaniraniDatumRealizacije = r.PlaniraniDatumRealizacije,
                        StvarniDatumRealizacije = r.StvarniDatumRealizacije,

                        IdOdgovorneOsobe = r.OdgovornaOsoba?.IdOsobe,
                        ImePrezimeOdgovorneOsobe = r.OdgovornaOsoba != null
                            ? $"{r.OdgovornaOsoba.Ime} {r.OdgovornaOsoba.Prezime}"
                            : null,

                        IdOdgovornogPartnera = r.OdgovorniPartner?.IdPartnera,
                        NazivOdgovornogPartnera = r.OdgovorniPartner?.Naziv,

                        NivoVidljivosti = r.NivoVidljivosti,
                        NacinDiseminacije = r.NacinDiseminacije,
                        OgranicenjaPristupa = r.OgranicenjaPristupa
                    })
                    .ToList();

                return Ok(rezultati);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<RezultatDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var r = session.Get<Rezultat>(id);

                if (r == null)
                {
                    return NotFound($"Rezultat sa ID {id} ne postoji.");
                }

                var dto = new RezultatDto
                {
                    IdRezultata = r.IdRezultata,

                    IdProjekta = r.Projekat.IdProjekta,
                    NazivProjekta = r.Projekat.Akronim ?? r.Projekat.Naziv,

                    Naziv = r.Naziv,
                    TipRezultata = r.TipRezultata,
                    Opis = r.Opis,
                    Status = r.Status,

                    PlaniraniDatumRealizacije = r.PlaniraniDatumRealizacije,
                    StvarniDatumRealizacije = r.StvarniDatumRealizacije,

                    IdOdgovorneOsobe = r.OdgovornaOsoba?.IdOsobe,
                    ImePrezimeOdgovorneOsobe = r.OdgovornaOsoba != null
                        ? $"{r.OdgovornaOsoba.Ime} {r.OdgovornaOsoba.Prezime}"
                        : null,

                    IdOdgovornogPartnera = r.OdgovorniPartner?.IdPartnera,
                    NazivOdgovornogPartnera = r.OdgovorniPartner?.Naziv,

                    NivoVidljivosti = r.NivoVidljivosti,
                    NacinDiseminacije = r.NacinDiseminacije,
                    OgranicenjaPristupa = r.OgranicenjaPristupa
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] RezultatUpsertDto dto)
        {
            try
            {
                NormalizujRezultat(dto);

                var greskaValidacije = ValidirajRezultat(dto);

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

                Partner? odgovorniPartner = null;

                if (dto.IdOdgovornogPartnera.HasValue)
                {
                    odgovorniPartner = session.Get<Partner>(dto.IdOdgovornogPartnera.Value);

                    if (odgovorniPartner == null)
                    {
                        return BadRequest($"Partner sa ID {dto.IdOdgovornogPartnera.Value} ne postoji.");
                    }
                }

                int noviId = session.Query<Rezultat>().Any()
                    ? session.Query<Rezultat>().Max(r => r.IdRezultata) + 1
                    : 1;

                var rezultat = new Rezultat
                {
                    IdRezultata = noviId,
                    Projekat = projekat,
                    Naziv = dto.Naziv,
                    TipRezultata = dto.TipRezultata,
                    Opis = dto.Opis,
                    Status = dto.Status,
                    PlaniraniDatumRealizacije = dto.PlaniraniDatumRealizacije,
                    StvarniDatumRealizacije = dto.StvarniDatumRealizacije,
                    OdgovornaOsoba = odgovornaOsoba,
                    OdgovorniPartner = odgovorniPartner,
                    NivoVidljivosti = dto.NivoVidljivosti,
                    NacinDiseminacije = dto.NacinDiseminacije,
                    OgranicenjaPristupa = dto.OgranicenjaPristupa
                };

                session.Save(rezultat);
                transaction.Commit();

                return Ok($"Rezultat je dodat. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] RezultatUpsertDto dto)
        {
            try
            {
                NormalizujRezultat(dto);

                var greskaValidacije = ValidirajRezultat(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var rezultat = session.Get<Rezultat>(id);

                if (rezultat == null)
                {
                    return NotFound($"Rezultat sa ID {id} ne postoji.");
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

                Partner? odgovorniPartner = null;

                if (dto.IdOdgovornogPartnera.HasValue)
                {
                    odgovorniPartner = session.Get<Partner>(dto.IdOdgovornogPartnera.Value);

                    if (odgovorniPartner == null)
                    {
                        return BadRequest($"Partner sa ID {dto.IdOdgovornogPartnera.Value} ne postoji.");
                    }
                }

                rezultat.Projekat = projekat;
                rezultat.Naziv = dto.Naziv;
                rezultat.TipRezultata = dto.TipRezultata;
                rezultat.Opis = dto.Opis;
                rezultat.Status = dto.Status;
                rezultat.PlaniraniDatumRealizacije = dto.PlaniraniDatumRealizacije;
                rezultat.StvarniDatumRealizacije = dto.StvarniDatumRealizacije;
                rezultat.OdgovornaOsoba = odgovornaOsoba;
                rezultat.OdgovorniPartner = odgovorniPartner;
                rezultat.NivoVidljivosti = dto.NivoVidljivosti;
                rezultat.NacinDiseminacije = dto.NacinDiseminacije;
                rezultat.OgranicenjaPristupa = dto.OgranicenjaPristupa;

                session.Update(rezultat);
                transaction.Commit();

                return Ok("Rezultat je ažuriran.");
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

                var rezultat = session.Get<Rezultat>(id);

                if (rezultat == null)
                {
                    return NotFound($"Rezultat sa ID {id} ne postoji.");
                }

                session.Delete(rezultat);
                transaction.Commit();

                return Ok("Rezultat je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}