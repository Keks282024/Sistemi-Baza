using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjektiController : ControllerBase
    {
        private static readonly string[] DozvoljeniStatusi =
        {
            "PLANIRAN", "AKTIVAN", "ZAVRSEN", "OBUSTAVLJEN"
        };

        private static readonly string[] DozvoljeniTipovi =
        {
            "NACIONALNI",
            "MEDJUNARODNI",
            "BILATERALNI",
            "INDUSTRIJSKI",
            "INFRASTRUKTURNI",
            "OBRAZOVNI",
            "INTERNI_RAZVOJNI"
        };

        private static void NormalizujProjekat(ProjekatUpsertDto dto)
        {
            dto.Status = (dto.Status ?? string.Empty).Trim().ToUpper();
            dto.TipProjekta = (dto.TipProjekta ?? string.Empty).Trim().ToUpper();
        }

        private static string? ValidirajProjekat(ProjekatUpsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Naziv))
            {
                return "Naziv projekta je obavezan.";
            }

            if (string.IsNullOrWhiteSpace(dto.Status))
            {
                return "Status projekta je obavezan.";
            }

            if (string.IsNullOrWhiteSpace(dto.TipProjekta))
            {
                return "Tip projekta je obavezan.";
            }

            if (!DozvoljeniStatusi.Contains(dto.Status))
            {
                return $"Neispravan status projekta. Dozvoljeno: {string.Join(", ", DozvoljeniStatusi)}";
            }

            if (!DozvoljeniTipovi.Contains(dto.TipProjekta))
            {
                return $"Neispravan tip projekta. Dozvoljeno: {string.Join(", ", DozvoljeniTipovi)}";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<ProjekatDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var projekti = session.Query<Projekat>()
                    .Select(p => new ProjekatDto
                    {
                        IdProjekta = p.IdProjekta,
                        Naziv = p.Naziv,
                        Akronim = p.Akronim,
                        Opis = p.Opis,
                        OblastIstrazivanja = p.OblastIstrazivanja,
                        ProgramFinansiranja = p.ProgramFinansiranja,
                        DatumPocetka = p.DatumPocetka,
                        DatumZavrsetka = p.DatumZavrsetka,
                        UkupanBudzet = p.UkupanBudzet,
                        Status = p.Status,
                        TipProjekta = p.TipProjekta
                    })
                    .ToList();

                return Ok(projekti);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<ProjekatDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var p = session.Get<Projekat>(id);

                if (p == null)
                {
                    return NotFound($"Projekat sa ID {id} ne postoji.");
                }

                var dto = new ProjekatDto
                {
                    IdProjekta = p.IdProjekta,
                    Naziv = p.Naziv,
                    Akronim = p.Akronim,
                    Opis = p.Opis,
                    OblastIstrazivanja = p.OblastIstrazivanja,
                    ProgramFinansiranja = p.ProgramFinansiranja,
                    DatumPocetka = p.DatumPocetka,
                    DatumZavrsetka = p.DatumZavrsetka,
                    UkupanBudzet = p.UkupanBudzet,
                    Status = p.Status,
                    TipProjekta = p.TipProjekta
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] ProjekatUpsertDto dto)
        {
            try
            {
                NormalizujProjekat(dto);

                var greskaValidacije = ValidirajProjekat(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                int noviId = session.Query<Projekat>().Any()
                    ? session.Query<Projekat>().Max(p => p.IdProjekta) + 1
                    : 1;

                var projekat = new Projekat
                {
                    IdProjekta = noviId,
                    Naziv = dto.Naziv,
                    Akronim = dto.Akronim,
                    Opis = dto.Opis,
                    OblastIstrazivanja = dto.OblastIstrazivanja,
                    ProgramFinansiranja = dto.ProgramFinansiranja,
                    DatumPocetka = dto.DatumPocetka,
                    DatumZavrsetka = dto.DatumZavrsetka,
                    UkupanBudzet = dto.UkupanBudzet,
                    Status = dto.Status,
                    TipProjekta = dto.TipProjekta
                };

                session.Save(projekat);
                transaction.Commit();

                return Ok($"Projekat je dodat. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] ProjekatUpsertDto dto)
        {
            try
            {
                NormalizujProjekat(dto);

                var greskaValidacije = ValidirajProjekat(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var projekat = session.Get<Projekat>(id);

                if (projekat == null)
                {
                    return NotFound($"Projekat sa ID {id} ne postoji.");
                }

                projekat.Naziv = dto.Naziv;
                projekat.Akronim = dto.Akronim;
                projekat.Opis = dto.Opis;
                projekat.OblastIstrazivanja = dto.OblastIstrazivanja;
                projekat.ProgramFinansiranja = dto.ProgramFinansiranja;
                projekat.DatumPocetka = dto.DatumPocetka;
                projekat.DatumZavrsetka = dto.DatumZavrsetka;
                projekat.UkupanBudzet = dto.UkupanBudzet;
                projekat.Status = dto.Status;
                projekat.TipProjekta = dto.TipProjekta;

                session.Update(projekat);
                transaction.Commit();

                return Ok("Projekat je ažuriran.");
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

                var projekat = session.Get<Projekat>(id);

                if (projekat == null)
                {
                    return NotFound($"Projekat sa ID {id} ne postoji.");
                }

                session.Delete(projekat);
                transaction.Commit();

                return Ok("Projekat je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}