using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublikacijeController : ControllerBase
    {
        private static string? ValidirajPublikaciju(PublikacijaUpsertDto dto)
        {
            if (dto.IdRezultata <= 0)
            {
                return "ID rezultata mora biti veći od 0.";
            }

            if (dto.GodinaObjave.HasValue && dto.GodinaObjave.Value < 1900)
            {
                return "Godina objave nije ispravna.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<PublikacijaDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var publikacije = session.Query<Publikacija>()
                    .ToList()
                    .Select(p =>
                    {
                        var rezultat = session.Get<Rezultat>(p.IdRezultata);

                        return new PublikacijaDto
                        {
                            IdRezultata = p.IdRezultata,
                            NazivRezultata = rezultat?.Naziv,
                            Doi = p.Doi,
                            NazivIzvora = p.NazivIzvora,
                            GodinaObjave = p.GodinaObjave,
                            IsbnIssn = p.IsbnIssn
                        };
                    })
                    .ToList();

                return Ok(publikacije);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idRezultata}")]
        public ActionResult<PublikacijaDto> GetById(int idRezultata)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var publikacija = session.Get<Publikacija>(idRezultata);

                if (publikacija == null)
                {
                    return NotFound($"Publikacija za rezultat sa ID {idRezultata} ne postoji.");
                }

                var rezultat = session.Get<Rezultat>(idRezultata);

                var dto = new PublikacijaDto
                {
                    IdRezultata = publikacija.IdRezultata,
                    NazivRezultata = rezultat?.Naziv,
                    Doi = publikacija.Doi,
                    NazivIzvora = publikacija.NazivIzvora,
                    GodinaObjave = publikacija.GodinaObjave,
                    IsbnIssn = publikacija.IsbnIssn
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] PublikacijaUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajPublikaciju(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var rezultat = session.Get<Rezultat>(dto.IdRezultata);

                if (rezultat == null)
                {
                    return BadRequest($"Rezultat sa ID {dto.IdRezultata} ne postoji.");
                }

                if (rezultat.TipRezultata != "PUBLIKACIJA")
                {
                    return BadRequest("Rezultat mora imati tip PUBLIKACIJA da bi se dodali detalji publikacije.");
                }

                var vecPostoji = session.Get<Publikacija>(dto.IdRezultata);

                if (vecPostoji != null)
                {
                    return BadRequest($"Publikacija za rezultat sa ID {dto.IdRezultata} već postoji.");
                }

                if (!string.IsNullOrWhiteSpace(dto.Doi))
                {
                    bool doiPostoji = session.Query<Publikacija>()
                        .Any(p => p.Doi == dto.Doi);

                    if (doiPostoji)
                    {
                        return BadRequest($"Publikacija sa DOI '{dto.Doi}' već postoji.");
                    }
                }

                var publikacija = new Publikacija
                {
                    IdRezultata = dto.IdRezultata,
                    Doi = dto.Doi,
                    NazivIzvora = dto.NazivIzvora,
                    GodinaObjave = dto.GodinaObjave,
                    IsbnIssn = dto.IsbnIssn
                };

                session.Save(publikacija);
                transaction.Commit();

                return Ok("Publikacija je dodata.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idRezultata}")]
        public ActionResult Update(int idRezultata, [FromBody] PublikacijaUpsertDto dto)
        {
            try
            {
                dto.IdRezultata = idRezultata;

                var greskaValidacije = ValidirajPublikaciju(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var publikacija = session.Get<Publikacija>(idRezultata);

                if (publikacija == null)
                {
                    return NotFound($"Publikacija za rezultat sa ID {idRezultata} ne postoji.");
                }

                if (!string.IsNullOrWhiteSpace(dto.Doi))
                {
                    bool doiPostoji = session.Query<Publikacija>()
                        .Any(p => p.Doi == dto.Doi && p.IdRezultata != idRezultata);

                    if (doiPostoji)
                    {
                        return BadRequest($"Druga publikacija sa DOI '{dto.Doi}' već postoji.");
                    }
                }

                publikacija.Doi = dto.Doi;
                publikacija.NazivIzvora = dto.NazivIzvora;
                publikacija.GodinaObjave = dto.GodinaObjave;
                publikacija.IsbnIssn = dto.IsbnIssn;

                session.Update(publikacija);
                transaction.Commit();

                return Ok("Publikacija je ažurirana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idRezultata}")]
        public ActionResult Delete(int idRezultata)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var publikacija = session.Get<Publikacija>(idRezultata);

                if (publikacija == null)
                {
                    return NotFound($"Publikacija za rezultat sa ID {idRezultata} ne postoji.");
                }

                session.Delete(publikacija);
                transaction.Commit();

                return Ok("Publikacija je obrisana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}