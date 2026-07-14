using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RadniPaketiController : ControllerBase
    {
        private static readonly string[] DozvoljeniStatusi =
        {
            "PLANIRAN",
            "U_TOKU",
            "ZAVRSEN",
            "KASNI",
            "OBUSTAVLJEN"
        };

        private static void NormalizujRadniPaket(RadniPaketUpsertDto dto)
        {
            dto.StatusRealizacije = (dto.StatusRealizacije ?? string.Empty).Trim().ToUpper();
        }

        private static string? ValidirajRadniPaket(RadniPaketUpsertDto dto)
        {
            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (dto.RedniBroj <= 0)
            {
                return "Redni broj radnog paketa mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Naziv))
            {
                return "Naziv radnog paketa je obavezan.";
            }

            if (string.IsNullOrWhiteSpace(dto.StatusRealizacije))
            {
                return "Status realizacije je obavezan.";
            }

            if (!DozvoljeniStatusi.Contains(dto.StatusRealizacije))
            {
                return $"Neispravan status realizacije. Dozvoljeno: {string.Join(", ", DozvoljeniStatusi)}";
            }

            if (dto.DatumPocetka.HasValue && dto.DatumZavrsetka.HasValue &&
                dto.DatumZavrsetka.Value < dto.DatumPocetka.Value)
            {
                return "Datum završetka ne može biti pre datuma početka.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<RadniPaketDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var paketi = session.Query<RadniPaket>()
                    .ToList()
                    .Select(rp => new RadniPaketDto
                    {
                        IdRadnogPaketa = rp.IdRadnogPaketa,

                        IdProjekta = rp.Projekat.IdProjekta,
                        NazivProjekta = rp.Projekat.Akronim ?? rp.Projekat.Naziv,

                        RedniBroj = rp.RedniBroj,
                        Naziv = rp.Naziv,
                        Opis = rp.Opis,

                        DatumPocetka = rp.DatumPocetka,
                        DatumZavrsetka = rp.DatumZavrsetka,

                        IdOdgovorneInstitucije = rp.OdgovornaInstitucija?.IdPartnera,
                        NazivOdgovorneInstitucije = rp.OdgovornaInstitucija?.Naziv,

                        IdOdgovornogLica = rp.OdgovornoLice?.IdOsobe,
                        ImePrezimeOdgovornogLica = rp.OdgovornoLice != null
                            ? $"{rp.OdgovornoLice.Ime} {rp.OdgovornoLice.Prezime}"
                            : null,

                        Budzet = rp.Budzet,
                        StatusRealizacije = rp.StatusRealizacije
                    })
                    .ToList();

                return Ok(paketi);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<RadniPaketDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var rp = session.Get<RadniPaket>(id);

                if (rp == null)
                {
                    return NotFound($"Radni paket sa ID {id} ne postoji.");
                }

                var dto = new RadniPaketDto
                {
                    IdRadnogPaketa = rp.IdRadnogPaketa,

                    IdProjekta = rp.Projekat.IdProjekta,
                    NazivProjekta = rp.Projekat.Akronim ?? rp.Projekat.Naziv,

                    RedniBroj = rp.RedniBroj,
                    Naziv = rp.Naziv,
                    Opis = rp.Opis,

                    DatumPocetka = rp.DatumPocetka,
                    DatumZavrsetka = rp.DatumZavrsetka,

                    IdOdgovorneInstitucije = rp.OdgovornaInstitucija?.IdPartnera,
                    NazivOdgovorneInstitucije = rp.OdgovornaInstitucija?.Naziv,

                    IdOdgovornogLica = rp.OdgovornoLice?.IdOsobe,
                    ImePrezimeOdgovornogLica = rp.OdgovornoLice != null
                        ? $"{rp.OdgovornoLice.Ime} {rp.OdgovornoLice.Prezime}"
                        : null,

                    Budzet = rp.Budzet,
                    StatusRealizacije = rp.StatusRealizacije
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] RadniPaketUpsertDto dto)
        {
            try
            {
                NormalizujRadniPaket(dto);

                var greskaValidacije = ValidirajRadniPaket(dto);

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

                bool redniBrojPostoji = session.Query<RadniPaket>()
                    .Any(rp => rp.Projekat.IdProjekta == dto.IdProjekta &&
                               rp.RedniBroj == dto.RedniBroj);

                if (redniBrojPostoji)
                {
                    return BadRequest($"Radni paket sa rednim brojem {dto.RedniBroj} već postoji za dati projekat.");
                }

                Partner? odgovornaInstitucija = null;

                if (dto.IdOdgovorneInstitucije.HasValue)
                {
                    odgovornaInstitucija = session.Get<Partner>(dto.IdOdgovorneInstitucije.Value);

                    if (odgovornaInstitucija == null)
                    {
                        return BadRequest($"Partner sa ID {dto.IdOdgovorneInstitucije.Value} ne postoji.");
                    }
                }

                Osoba? odgovornoLice = null;

                if (dto.IdOdgovornogLica.HasValue)
                {
                    odgovornoLice = session.Get<Osoba>(dto.IdOdgovornogLica.Value);

                    if (odgovornoLice == null)
                    {
                        return BadRequest($"Osoba sa ID {dto.IdOdgovornogLica.Value} ne postoji.");
                    }
                }

                int noviId = session.Query<RadniPaket>().Any()
                    ? session.Query<RadniPaket>().Max(rp => rp.IdRadnogPaketa) + 1
                    : 1;

                var radniPaket = new RadniPaket
                {
                    IdRadnogPaketa = noviId,
                    Projekat = projekat,
                    RedniBroj = dto.RedniBroj,
                    Naziv = dto.Naziv,
                    Opis = dto.Opis,
                    DatumPocetka = dto.DatumPocetka,
                    DatumZavrsetka = dto.DatumZavrsetka,
                    OdgovornaInstitucija = odgovornaInstitucija,
                    OdgovornoLice = odgovornoLice,
                    Budzet = dto.Budzet,
                    StatusRealizacije = dto.StatusRealizacije
                };

                session.Save(radniPaket);
                transaction.Commit();

                return Ok($"Radni paket je dodat. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] RadniPaketUpsertDto dto)
        {
            try
            {
                NormalizujRadniPaket(dto);

                var greskaValidacije = ValidirajRadniPaket(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var radniPaket = session.Get<RadniPaket>(id);

                if (radniPaket == null)
                {
                    return NotFound($"Radni paket sa ID {id} ne postoji.");
                }

                var projekat = session.Get<Projekat>(dto.IdProjekta);

                if (projekat == null)
                {
                    return BadRequest($"Projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                bool redniBrojPostoji = session.Query<RadniPaket>()
                    .Any(rp => rp.Projekat.IdProjekta == dto.IdProjekta &&
                               rp.RedniBroj == dto.RedniBroj &&
                               rp.IdRadnogPaketa != id);

                if (redniBrojPostoji)
                {
                    return BadRequest($"Drugi radni paket sa rednim brojem {dto.RedniBroj} već postoji za dati projekat.");
                }

                Partner? odgovornaInstitucija = null;

                if (dto.IdOdgovorneInstitucije.HasValue)
                {
                    odgovornaInstitucija = session.Get<Partner>(dto.IdOdgovorneInstitucije.Value);

                    if (odgovornaInstitucija == null)
                    {
                        return BadRequest($"Partner sa ID {dto.IdOdgovorneInstitucije.Value} ne postoji.");
                    }
                }

                Osoba? odgovornoLice = null;

                if (dto.IdOdgovornogLica.HasValue)
                {
                    odgovornoLice = session.Get<Osoba>(dto.IdOdgovornogLica.Value);

                    if (odgovornoLice == null)
                    {
                        return BadRequest($"Osoba sa ID {dto.IdOdgovornogLica.Value} ne postoji.");
                    }
                }

                radniPaket.Projekat = projekat;
                radniPaket.RedniBroj = dto.RedniBroj;
                radniPaket.Naziv = dto.Naziv;
                radniPaket.Opis = dto.Opis;
                radniPaket.DatumPocetka = dto.DatumPocetka;
                radniPaket.DatumZavrsetka = dto.DatumZavrsetka;
                radniPaket.OdgovornaInstitucija = odgovornaInstitucija;
                radniPaket.OdgovornoLice = odgovornoLice;
                radniPaket.Budzet = dto.Budzet;
                radniPaket.StatusRealizacije = dto.StatusRealizacije;

                session.Update(radniPaket);
                transaction.Commit();

                return Ok("Radni paket je ažuriran.");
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

                var radniPaket = session.Get<RadniPaket>(id);

                if (radniPaket == null)
                {
                    return NotFound($"Radni paket sa ID {id} ne postoji.");
                }

                session.Delete(radniPaket);
                transaction.Commit();

                return Ok("Radni paket je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}