using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatasetiController : ControllerBase
    {
        private static string? ValidirajDataset(DatasetUpsertDto dto)
        {
            if (dto.IdRezultata <= 0)
            {
                return "ID rezultata mora biti veći od 0.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<DatasetDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var dataseti = session.Query<Dataset>()
                    .ToList()
                    .Select(d =>
                    {
                        var rezultat = session.Get<Rezultat>(d.IdRezultata);

                        return new DatasetDto
                        {
                            IdRezultata = d.IdRezultata,
                            NazivRezultata = rezultat?.Naziv,
                            Doi = d.Doi,
                            FormatPodataka = d.FormatPodataka,
                            LokacijaPodataka = d.LokacijaPodataka,
                            Velicina = d.Velicina,
                            Licenca = d.Licenca
                        };
                    })
                    .ToList();

                return Ok(dataseti);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idRezultata}")]
        public ActionResult<DatasetDto> GetById(int idRezultata)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var dataset = session.Get<Dataset>(idRezultata);

                if (dataset == null)
                {
                    return NotFound($"Dataset za rezultat sa ID {idRezultata} ne postoji.");
                }

                var rezultat = session.Get<Rezultat>(idRezultata);

                var dto = new DatasetDto
                {
                    IdRezultata = dataset.IdRezultata,
                    NazivRezultata = rezultat?.Naziv,
                    Doi = dataset.Doi,
                    FormatPodataka = dataset.FormatPodataka,
                    LokacijaPodataka = dataset.LokacijaPodataka,
                    Velicina = dataset.Velicina,
                    Licenca = dataset.Licenca
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] DatasetUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajDataset(dto);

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

                if (rezultat.TipRezultata != "DATASET")
                {
                    return BadRequest("Rezultat mora imati tip DATASET da bi se dodali detalji dataset-a.");
                }

                var vecPostoji = session.Get<Dataset>(dto.IdRezultata);

                if (vecPostoji != null)
                {
                    return BadRequest($"Dataset za rezultat sa ID {dto.IdRezultata} već postoji.");
                }

                if (!string.IsNullOrWhiteSpace(dto.Doi))
                {
                    bool doiPostoji = session.Query<Dataset>()
                        .Any(d => d.Doi == dto.Doi);

                    if (doiPostoji)
                    {
                        return BadRequest($"Dataset sa DOI '{dto.Doi}' već postoji.");
                    }
                }

                var dataset = new Dataset
                {
                    IdRezultata = dto.IdRezultata,
                    Doi = dto.Doi,
                    FormatPodataka = dto.FormatPodataka,
                    LokacijaPodataka = dto.LokacijaPodataka,
                    Velicina = dto.Velicina,
                    Licenca = dto.Licenca
                };

                session.Save(dataset);
                transaction.Commit();

                return Ok("Dataset je dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idRezultata}")]
        public ActionResult Update(int idRezultata, [FromBody] DatasetUpsertDto dto)
        {
            try
            {
                dto.IdRezultata = idRezultata;

                var greskaValidacije = ValidirajDataset(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var dataset = session.Get<Dataset>(idRezultata);

                if (dataset == null)
                {
                    return NotFound($"Dataset za rezultat sa ID {idRezultata} ne postoji.");
                }

                if (!string.IsNullOrWhiteSpace(dto.Doi))
                {
                    bool doiPostoji = session.Query<Dataset>()
                        .Any(d => d.Doi == dto.Doi && d.IdRezultata != idRezultata);

                    if (doiPostoji)
                    {
                        return BadRequest($"Drugi dataset sa DOI '{dto.Doi}' već postoji.");
                    }
                }

                dataset.Doi = dto.Doi;
                dataset.FormatPodataka = dto.FormatPodataka;
                dataset.LokacijaPodataka = dto.LokacijaPodataka;
                dataset.Velicina = dto.Velicina;
                dataset.Licenca = dto.Licenca;

                session.Update(dataset);
                transaction.Commit();

                return Ok("Dataset je ažuriran.");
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

                var dataset = session.Get<Dataset>(idRezultata);

                if (dataset == null)
                {
                    return NotFound($"Dataset za rezultat sa ID {idRezultata} ne postoji.");
                }

                session.Delete(dataset);
                transaction.Commit();

                return Ok("Dataset je obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}