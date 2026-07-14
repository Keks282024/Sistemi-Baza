using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZadaciController : ControllerBase
    {
        private static readonly string[] DozvoljeniStatusi =
        {
            "PLANIRAN",
            "U_TOKU",
            "ZAVRSEN",
            "KASNI",
            "OBUSTAVLJEN"
        };

        private static void NormalizujZadatak(ZadatakUpsertDto dto)
        {
            dto.Status = (dto.Status ?? string.Empty).Trim().ToUpper();
        }

        private static string? ValidirajZadatak(ZadatakUpsertDto dto)
        {
            if (dto.IdRadnogPaketa <= 0)
            {
                return "ID radnog paketa mora biti veći od 0.";
            }

            if (dto.RedniBroj <= 0)
            {
                return "Redni broj zadatka mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Naziv))
            {
                return "Naziv zadatka je obavezan.";
            }

            if (string.IsNullOrWhiteSpace(dto.Status))
            {
                return "Status zadatka je obavezan.";
            }

            if (!DozvoljeniStatusi.Contains(dto.Status))
            {
                return $"Neispravan status zadatka. Dozvoljeno: {string.Join(", ", DozvoljeniStatusi)}";
            }

            if (dto.DatumPocetka.HasValue && dto.DatumZavrsetka.HasValue &&
                dto.DatumZavrsetka.Value < dto.DatumPocetka.Value)
            {
                return "Datum završetka ne može biti pre datuma početka.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<ZadatakDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var zadaci = session.Query<Zadatak>()
                    .ToList()
                    .Select(z => new ZadatakDto
                    {
                        IdZadatka = z.IdZadatka,

                        IdRadnogPaketa = z.RadniPaket.IdRadnogPaketa,
                        NazivRadnogPaketa = z.RadniPaket.Naziv,

                        IdProjekta = z.RadniPaket.Projekat.IdProjekta,
                        NazivProjekta = z.RadniPaket.Projekat.Akronim ?? z.RadniPaket.Projekat.Naziv,

                        RedniBroj = z.RedniBroj,
                        Naziv = z.Naziv,
                        Opis = z.Opis,
                        DatumPocetka = z.DatumPocetka,
                        DatumZavrsetka = z.DatumZavrsetka,
                        Status = z.Status
                    })
                    .ToList();

                return Ok(zadaci);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<ZadatakDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var z = session.Get<Zadatak>(id);

                if (z == null)
                {
                    return NotFound($"Zadatak sa ID {id} ne postoji.");
                }

                var dto = new ZadatakDto
                {
                    IdZadatka = z.IdZadatka,

                    IdRadnogPaketa = z.RadniPaket.IdRadnogPaketa,
                    NazivRadnogPaketa = z.RadniPaket.Naziv,

                    IdProjekta = z.RadniPaket.Projekat.IdProjekta,
                    NazivProjekta = z.RadniPaket.Projekat.Akronim ?? z.RadniPaket.Projekat.Naziv,

                    RedniBroj = z.RedniBroj,
                    Naziv = z.Naziv,
                    Opis = z.Opis,
                    DatumPocetka = z.DatumPocetka,
                    DatumZavrsetka = z.DatumZavrsetka,
                    Status = z.Status
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] ZadatakUpsertDto dto)
        {
            try
            {
                NormalizujZadatak(dto);

                var greskaValidacije = ValidirajZadatak(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var radniPaket = session.Get<RadniPaket>(dto.IdRadnogPaketa);

                if (radniPaket == null)
                {
                    return BadRequest($"Radni paket sa ID {dto.IdRadnogPaketa} ne postoji.");
                }

                bool redniBrojPostoji = session.Query<Zadatak>()
                    .Any(z => z.RadniPaket.IdRadnogPaketa == dto.IdRadnogPaketa &&
                              z.RedniBroj == dto.RedniBroj);

                if (redniBrojPostoji)
                {
                    return BadRequest($"Zadatak sa rednim brojem {dto.RedniBroj} već postoji za dati radni paket.");
                }

                int noviId = session.Query<Zadatak>().Any()
                    ? session.Query<Zadatak>().Max(z => z.IdZadatka) + 1
                    : 1;

                var zadatak = new Zadatak
                {
                    IdZadatka = noviId,
                    RadniPaket = radniPaket,
                    RedniBroj = dto.RedniBroj,
                    Naziv = dto.Naziv,
                    Opis = dto.Opis,
                    DatumPocetka = dto.DatumPocetka,
                    DatumZavrsetka = dto.DatumZavrsetka,
                    Status = dto.Status
                };

                session.Save(zadatak);
                transaction.Commit();

                return Ok($"Zadatak je dodat. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] ZadatakUpsertDto dto)
        {
            try
            {
                NormalizujZadatak(dto);

                var greskaValidacije = ValidirajZadatak(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var zadatak = session.Get<Zadatak>(id);

                if (zadatak == null)
                {
                    return NotFound($"Zadatak sa ID {id} ne postoji.");
                }

                var radniPaket = session.Get<RadniPaket>(dto.IdRadnogPaketa);

                if (radniPaket == null)
                {
                    return BadRequest($"Radni paket sa ID {dto.IdRadnogPaketa} ne postoji.");
                }

                bool redniBrojPostoji = session.Query<Zadatak>()
                    .Any(z => z.RadniPaket.IdRadnogPaketa == dto.IdRadnogPaketa &&
                              z.RedniBroj == dto.RedniBroj &&
                              z.IdZadatka != id);

                if (redniBrojPostoji)
                {
                    return BadRequest($"Drugi zadatak sa rednim brojem {dto.RedniBroj} već postoji za dati radni paket.");
                }

                zadatak.RadniPaket = radniPaket;
                zadatak.RedniBroj = dto.RedniBroj;
                zadatak.Naziv = dto.Naziv;
                zadatak.Opis = dto.Opis;
                zadatak.DatumPocetka = dto.DatumPocetka;
                zadatak.DatumZavrsetka = dto.DatumZavrsetka;
                zadatak.Status = dto.Status;

                session.Update(zadatak);
                transaction.Commit();

                return Ok("Zadatak je ažuriran.");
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

                var zadatak = session.Get<Zadatak>(id);

                if (zadatak == null)
                {
                    return NotFound($"Zadatak sa ID {id} ne postoji.");
                }

                session.Delete(zadatak);
                transaction.Commit();

                return Ok("Zadatak je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}