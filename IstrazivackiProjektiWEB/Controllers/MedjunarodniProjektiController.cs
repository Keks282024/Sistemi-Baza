using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedjunarodniProjektiController : ControllerBase
    {
        private static string? ValidirajMedjunarodniProjekat(MedjunarodniProjekatUpsertDto dto)
        {
            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Poziv))
            {
                return "Poziv je obavezan.";
            }

            if (string.IsNullOrWhiteSpace(dto.GrantAgreementBroj))
            {
                return "Grant agreement broj je obavezan.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<MedjunarodniProjekatDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var projekti = session.Query<MedjunarodniProjekat>()
                    .ToList()
                    .Select(mp =>
                    {
                        var projekat = session.Get<Projekat>(mp.IdProjekta);

                        return new MedjunarodniProjekatDto
                        {
                            IdProjekta = mp.IdProjekta,
                            NazivProjekta = projekat != null ? projekat.Akronim ?? projekat.Naziv : null,
                            Poziv = mp.Poziv,
                            GrantAgreementBroj = mp.GrantAgreementBroj,
                            IdKoordinatorskeInstitucije = mp.KoordinatorskaInstitucija?.IdPartnera,
                            NazivKoordinatorskeInstitucije = mp.KoordinatorskaInstitucija?.Naziv
                        };
                    })
                    .ToList();

                return Ok(projekti);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idProjekta}")]
        public ActionResult<MedjunarodniProjekatDto> GetById(int idProjekta)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var mp = session.Get<MedjunarodniProjekat>(idProjekta);

                if (mp == null)
                {
                    return NotFound($"Međunarodni projekat sa ID {idProjekta} ne postoji.");
                }

                var projekat = session.Get<Projekat>(idProjekta);

                var dto = new MedjunarodniProjekatDto
                {
                    IdProjekta = mp.IdProjekta,
                    NazivProjekta = projekat != null ? projekat.Akronim ?? projekat.Naziv : null,
                    Poziv = mp.Poziv,
                    GrantAgreementBroj = mp.GrantAgreementBroj,
                    IdKoordinatorskeInstitucije = mp.KoordinatorskaInstitucija?.IdPartnera,
                    NazivKoordinatorskeInstitucije = mp.KoordinatorskaInstitucija?.Naziv
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] MedjunarodniProjekatUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajMedjunarodniProjekat(dto);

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

                if (projekat.TipProjekta != "MEDJUNARODNI")
                {
                    return BadRequest("Projekat mora imati tip MEDJUNARODNI da bi se dodali detalji međunarodnog projekta.");
                }

                var vecPostoji = session.Get<MedjunarodniProjekat>(dto.IdProjekta);

                if (vecPostoji != null)
                {
                    return BadRequest($"Međunarodni projekat sa ID {dto.IdProjekta} već postoji.");
                }

                Partner? koordinatorskaInstitucija = null;

                if (dto.IdKoordinatorskeInstitucije.HasValue)
                {
                    koordinatorskaInstitucija = session.Get<Partner>(dto.IdKoordinatorskeInstitucije.Value);

                    if (koordinatorskaInstitucija == null)
                    {
                        return BadRequest($"Koordinatorska institucija sa ID {dto.IdKoordinatorskeInstitucije.Value} ne postoji.");
                    }
                }

                var medjunarodniProjekat = new MedjunarodniProjekat
                {
                    IdProjekta = dto.IdProjekta,
                    Poziv = dto.Poziv,
                    GrantAgreementBroj = dto.GrantAgreementBroj,
                    KoordinatorskaInstitucija = koordinatorskaInstitucija
                };

                session.Save(medjunarodniProjekat);
                transaction.Commit();

                return Ok("Međunarodni projekat je dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idProjekta}")]
        public ActionResult Update(int idProjekta, [FromBody] MedjunarodniProjekatUpsertDto dto)
        {
            try
            {
                dto.IdProjekta = idProjekta;

                var greskaValidacije = ValidirajMedjunarodniProjekat(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var medjunarodniProjekat = session.Get<MedjunarodniProjekat>(idProjekta);

                if (medjunarodniProjekat == null)
                {
                    return NotFound($"Međunarodni projekat sa ID {idProjekta} ne postoji.");
                }

                Partner? koordinatorskaInstitucija = null;

                if (dto.IdKoordinatorskeInstitucije.HasValue)
                {
                    koordinatorskaInstitucija = session.Get<Partner>(dto.IdKoordinatorskeInstitucije.Value);

                    if (koordinatorskaInstitucija == null)
                    {
                        return BadRequest($"Koordinatorska institucija sa ID {dto.IdKoordinatorskeInstitucije.Value} ne postoji.");
                    }
                }

                medjunarodniProjekat.Poziv = dto.Poziv;
                medjunarodniProjekat.GrantAgreementBroj = dto.GrantAgreementBroj;
                medjunarodniProjekat.KoordinatorskaInstitucija = koordinatorskaInstitucija;

                session.Update(medjunarodniProjekat);
                transaction.Commit();

                return Ok("Međunarodni projekat je ažuriran.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idProjekta}")]
        public ActionResult Delete(int idProjekta)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var medjunarodniProjekat = session.Get<MedjunarodniProjekat>(idProjekta);

                if (medjunarodniProjekat == null)
                {
                    return NotFound($"Međunarodni projekat sa ID {idProjekta} ne postoji.");
                }

                session.Delete(medjunarodniProjekat);
                transaction.Commit();

                return Ok("Međunarodni projekat je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}