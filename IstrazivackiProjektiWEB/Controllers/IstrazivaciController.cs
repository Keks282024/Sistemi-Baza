using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IstrazivaciController : ControllerBase
    {
        private static string? ValidirajIstrazivaca(IstrazivacUpsertDto dto)
        {
            if (dto.IdOsobe <= 0)
            {
                return "ID osobe mora biti veći od 0.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<IstrazivacDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var istrazivaci = session.Query<Istrazivac>()
                    .ToList()
                    .Select(i =>
                    {
                        var osoba = session.Get<Osoba>(i.IdOsobe);

                        return new IstrazivacDto
                        {
                            IdOsobe = i.IdOsobe,
                            ImePrezime = osoba != null
                                ? $"{osoba.Ime} {osoba.Prezime}"
                                : null,
                            Orcid = i.Orcid,
                            NaucneOblasti = i.NaucneOblasti,
                            IskustvoPrethodniProjekti = i.IskustvoPrethodniProjekti
                        };
                    })
                    .ToList();

                return Ok(istrazivaci);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idOsobe}")]
        public ActionResult<IstrazivacDto> GetById(int idOsobe)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var istrazivac = session.Get<Istrazivac>(idOsobe);

                if (istrazivac == null)
                {
                    return NotFound($"Istraživač sa ID osobe {idOsobe} ne postoji.");
                }

                var osoba = session.Get<Osoba>(idOsobe);

                var dto = new IstrazivacDto
                {
                    IdOsobe = istrazivac.IdOsobe,
                    ImePrezime = osoba != null
                        ? $"{osoba.Ime} {osoba.Prezime}"
                        : null,
                    Orcid = istrazivac.Orcid,
                    NaucneOblasti = istrazivac.NaucneOblasti,
                    IskustvoPrethodniProjekti = istrazivac.IskustvoPrethodniProjekti
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] IstrazivacUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajIstrazivaca(dto);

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

                var vecPostoji = session.Get<Istrazivac>(dto.IdOsobe);

                if (vecPostoji != null)
                {
                    return BadRequest($"Osoba sa ID {dto.IdOsobe} već postoji kao istraživač.");
                }

                if (!string.IsNullOrWhiteSpace(dto.Orcid))
                {
                    bool orcidPostoji = session.Query<Istrazivac>()
                        .Any(i => i.Orcid == dto.Orcid);

                    if (orcidPostoji)
                    {
                        return BadRequest($"Istraživač sa ORCID '{dto.Orcid}' već postoji.");
                    }
                }

                var istrazivac = new Istrazivac
                {
                    IdOsobe = dto.IdOsobe,
                    Orcid = dto.Orcid,
                    NaucneOblasti = dto.NaucneOblasti,
                    IskustvoPrethodniProjekti = dto.IskustvoPrethodniProjekti
                };

                session.Save(istrazivac);
                transaction.Commit();

                return Ok("Istraživač je dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idOsobe}")]
        public ActionResult Update(int idOsobe, [FromBody] IstrazivacUpsertDto dto)
        {
            try
            {
                dto.IdOsobe = idOsobe;

                var greskaValidacije = ValidirajIstrazivaca(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var istrazivac = session.Get<Istrazivac>(idOsobe);

                if (istrazivac == null)
                {
                    return NotFound($"Istraživač sa ID osobe {idOsobe} ne postoji.");
                }

                if (!string.IsNullOrWhiteSpace(dto.Orcid))
                {
                    bool orcidPostoji = session.Query<Istrazivac>()
                        .Any(i => i.Orcid == dto.Orcid && i.IdOsobe != idOsobe);

                    if (orcidPostoji)
                    {
                        return BadRequest($"Drugi istraživač sa ORCID '{dto.Orcid}' već postoji.");
                    }
                }

                istrazivac.Orcid = dto.Orcid;
                istrazivac.NaucneOblasti = dto.NaucneOblasti;
                istrazivac.IskustvoPrethodniProjekti = dto.IskustvoPrethodniProjekti;

                session.Update(istrazivac);
                transaction.Commit();

                return Ok("Istraživač je ažuriran.");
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

                var istrazivac = session.Get<Istrazivac>(idOsobe);

                if (istrazivac == null)
                {
                    return NotFound($"Istraživač sa ID osobe {idOsobe} ne postoji.");
                }

                session.Delete(istrazivac);
                transaction.Commit();

                return Ok("Istraživač je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}