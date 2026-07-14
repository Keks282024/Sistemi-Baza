using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IndikatoriProjektaController : ControllerBase
    {
        private static string? ValidirajIndikator(IndikatorProjektaUpsertDto dto)
        {
            if (dto.IdProjekta <= 0)
            {
                return "ID projekta mora biti veći od 0.";
            }

            if (string.IsNullOrWhiteSpace(dto.Naziv))
            {
                return "Naziv indikatora je obavezan.";
            }

            if (dto.CiljnaVrednost.HasValue && dto.CiljnaVrednost.Value < 0)
            {
                return "Ciljna vrednost ne može biti negativna.";
            }

            if (dto.OstvarenaVrednost.HasValue && dto.OstvarenaVrednost.Value < 0)
            {
                return "Ostvarena vrednost ne može biti negativna.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<IndikatorProjektaDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var indikatori = session.Query<IndikatorProjekta>()
                    .ToList()
                    .Select(indikator =>
                    {
                        var idProjekta = indikator.MedjunarodniProjekat.IdProjekta;
                        var projekat = session.Get<Projekat>(idProjekta);

                        return new IndikatorProjektaDto
                        {
                            IdIndikatora = indikator.IdIndikatora,

                            IdProjekta = idProjekta,
                            NazivProjekta = projekat != null
                                ? projekat.Akronim ?? projekat.Naziv
                                : null,

                            Naziv = indikator.Naziv,
                            Opis = indikator.Opis,
                            CiljnaVrednost = indikator.CiljnaVrednost,
                            OstvarenaVrednost = indikator.OstvarenaVrednost,
                            JedinicaMere = indikator.JedinicaMere
                        };
                    })
                    .ToList();

                return Ok(indikatori);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{id}")]
        public ActionResult<IndikatorProjektaDto> GetById(int id)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var indikator = session.Get<IndikatorProjekta>(id);

                if (indikator == null)
                {
                    return NotFound($"Indikator sa ID {id} ne postoji.");
                }

                var idProjekta = indikator.MedjunarodniProjekat.IdProjekta;
                var projekat = session.Get<Projekat>(idProjekta);

                var dto = new IndikatorProjektaDto
                {
                    IdIndikatora = indikator.IdIndikatora,

                    IdProjekta = idProjekta,
                    NazivProjekta = projekat != null
                        ? projekat.Akronim ?? projekat.Naziv
                        : null,

                    Naziv = indikator.Naziv,
                    Opis = indikator.Opis,
                    CiljnaVrednost = indikator.CiljnaVrednost,
                    OstvarenaVrednost = indikator.OstvarenaVrednost,
                    JedinicaMere = indikator.JedinicaMere
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] IndikatorProjektaUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajIndikator(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var medjunarodniProjekat = session.Get<MedjunarodniProjekat>(dto.IdProjekta);

                if (medjunarodniProjekat == null)
                {
                    return BadRequest($"Međunarodni projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                bool nazivPostoji = session.Query<IndikatorProjekta>()
                    .Any(indikator =>
                        indikator.MedjunarodniProjekat.IdProjekta == dto.IdProjekta &&
                        indikator.Naziv == dto.Naziv);

                if (nazivPostoji)
                {
                    return BadRequest($"Indikator sa nazivom '{dto.Naziv}' već postoji za dati projekat.");
                }

                int noviId = session.Query<IndikatorProjekta>().Any()
                    ? session.Query<IndikatorProjekta>().Max(indikator => indikator.IdIndikatora) + 1
                    : 1;

                var noviIndikator = new IndikatorProjekta
                {
                    IdIndikatora = noviId,
                    MedjunarodniProjekat = medjunarodniProjekat,
                    Naziv = dto.Naziv,
                    Opis = dto.Opis,
                    CiljnaVrednost = dto.CiljnaVrednost,
                    OstvarenaVrednost = dto.OstvarenaVrednost,
                    JedinicaMere = dto.JedinicaMere
                };

                session.Save(noviIndikator);
                transaction.Commit();

                return Ok($"Indikator projekta je dodat. ID = {noviId}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] IndikatorProjektaUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajIndikator(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var indikator = session.Get<IndikatorProjekta>(id);

                if (indikator == null)
                {
                    return NotFound($"Indikator sa ID {id} ne postoji.");
                }

                var medjunarodniProjekat = session.Get<MedjunarodniProjekat>(dto.IdProjekta);

                if (medjunarodniProjekat == null)
                {
                    return BadRequest($"Međunarodni projekat sa ID {dto.IdProjekta} ne postoji.");
                }

                bool nazivPostoji = session.Query<IndikatorProjekta>()
                    .Any(drugiIndikator =>
                        drugiIndikator.MedjunarodniProjekat.IdProjekta == dto.IdProjekta &&
                        drugiIndikator.Naziv == dto.Naziv &&
                        drugiIndikator.IdIndikatora != id);

                if (nazivPostoji)
                {
                    return BadRequest($"Drugi indikator sa nazivom '{dto.Naziv}' već postoji za dati projekat.");
                }

                indikator.MedjunarodniProjekat = medjunarodniProjekat;
                indikator.Naziv = dto.Naziv;
                indikator.Opis = dto.Opis;
                indikator.CiljnaVrednost = dto.CiljnaVrednost;
                indikator.OstvarenaVrednost = dto.OstvarenaVrednost;
                indikator.JedinicaMere = dto.JedinicaMere;

                session.Update(indikator);
                transaction.Commit();

                return Ok("Indikator projekta je ažuriran.");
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

                var indikator = session.Get<IndikatorProjekta>(id);

                if (indikator == null)
                {
                    return NotFound($"Indikator sa ID {id} ne postoji.");
                }

                session.Delete(indikator);
                transaction.Commit();

                return Ok("Indikator projekta je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}