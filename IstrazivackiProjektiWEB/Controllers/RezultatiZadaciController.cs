using IstrazivackiProjekti.Database;
using IstrazivackiProjekti.Entiteti;
using IstrazivackiProjekti.WebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IstrazivackiProjekti.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RezultatiZadaciController : ControllerBase
    {
        private static string? ValidirajRezultatZadatak(RezultatZadatakUpsertDto dto)
        {
            if (dto.IdRezultata <= 0)
            {
                return "ID rezultata mora biti veći od 0.";
            }

            if (dto.IdZadatka <= 0)
            {
                return "ID zadatka mora biti veći od 0.";
            }

            return null;
        }

        [HttpGet]
        public ActionResult<List<RezultatZadatakDto>> GetAll()
        {
            try
            {
                using var session = DataLayer.GetSession();

                var rezultati = session.Query<Rezultat>().ToList();

                var veze = new List<RezultatZadatakDto>();

                foreach (var rezultat in rezultati)
                {
                    foreach (var zadatak in rezultat.Zadaci)
                    {
                        veze.Add(new RezultatZadatakDto
                        {
                            IdRezultata = rezultat.IdRezultata,
                            NazivRezultata = rezultat.Naziv,

                            IdZadatka = zadatak.IdZadatka,
                            NazivZadatka = zadatak.Naziv,

                            IdRadnogPaketa = zadatak.RadniPaket?.IdRadnogPaketa,
                            NazivRadnogPaketa = zadatak.RadniPaket?.Naziv
                        });
                    }
                }

                return Ok(veze);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet("{idRezultata}/{idZadatka}")]
        public ActionResult<RezultatZadatakDto> GetById(int idRezultata, int idZadatka)
        {
            try
            {
                using var session = DataLayer.GetSession();

                var rezultat = session.Get<Rezultat>(idRezultata);

                if (rezultat == null)
                {
                    return NotFound($"Rezultat sa ID {idRezultata} ne postoji.");
                }

                var zadatak = rezultat.Zadaci.FirstOrDefault(z => z.IdZadatka == idZadatka);

                if (zadatak == null)
                {
                    return NotFound("Veza rezultata i zadatka ne postoji.");
                }

                var dto = new RezultatZadatakDto
                {
                    IdRezultata = rezultat.IdRezultata,
                    NazivRezultata = rezultat.Naziv,

                    IdZadatka = zadatak.IdZadatka,
                    NazivZadatka = zadatak.Naziv,

                    IdRadnogPaketa = zadatak.RadniPaket?.IdRadnogPaketa,
                    NazivRadnogPaketa = zadatak.RadniPaket?.Naziv
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPost]
        public ActionResult Create([FromBody] RezultatZadatakUpsertDto dto)
        {
            try
            {
                var greskaValidacije = ValidirajRezultatZadatak(dto);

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

                var zadatak = session.Get<Zadatak>(dto.IdZadatka);

                if (zadatak == null)
                {
                    return BadRequest($"Zadatak sa ID {dto.IdZadatka} ne postoji.");
                }

                bool vecPostoji = rezultat.Zadaci.Any(z => z.IdZadatka == dto.IdZadatka);

                if (vecPostoji)
                {
                    return BadRequest("Ovaj zadatak je već povezan sa datim rezultatom.");
                }

                rezultat.Zadaci.Add(zadatak);

                session.Update(rezultat);
                transaction.Commit();

                return Ok("Zadatak je dodat na rezultat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpPut("{idRezultata}/{idZadatka}")]
        public ActionResult Update(int idRezultata, int idZadatka, [FromBody] RezultatZadatakUpsertDto dto)
        {
            try
            {
                dto.IdRezultata = dto.IdRezultata <= 0 ? idRezultata : dto.IdRezultata;
                dto.IdZadatka = dto.IdZadatka <= 0 ? idZadatka : dto.IdZadatka;

                var greskaValidacije = ValidirajRezultatZadatak(dto);

                if (greskaValidacije != null)
                {
                    return BadRequest(greskaValidacije);
                }

                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var stariRezultat = session.Get<Rezultat>(idRezultata);

                if (stariRezultat == null)
                {
                    return NotFound($"Rezultat sa ID {idRezultata} ne postoji.");
                }

                var stariZadatak = stariRezultat.Zadaci.FirstOrDefault(z => z.IdZadatka == idZadatka);

                if (stariZadatak == null)
                {
                    return NotFound("Stara veza rezultata i zadatka ne postoji.");
                }

                var noviRezultat = session.Get<Rezultat>(dto.IdRezultata);

                if (noviRezultat == null)
                {
                    return BadRequest($"Novi rezultat sa ID {dto.IdRezultata} ne postoji.");
                }

                var noviZadatak = session.Get<Zadatak>(dto.IdZadatka);

                if (noviZadatak == null)
                {
                    return BadRequest($"Novi zadatak sa ID {dto.IdZadatka} ne postoji.");
                }

                bool novaVezaVecPostoji = noviRezultat.Zadaci
                    .Any(z => z.IdZadatka == dto.IdZadatka);

                if (novaVezaVecPostoji &&
                    !(idRezultata == dto.IdRezultata && idZadatka == dto.IdZadatka))
                {
                    return BadRequest("Nova veza rezultata i zadatka već postoji.");
                }

                stariRezultat.Zadaci.Remove(stariZadatak);

                if (!(idRezultata == dto.IdRezultata && idZadatka == dto.IdZadatka))
                {
                    noviRezultat.Zadaci.Add(noviZadatak);
                }

                session.Update(stariRezultat);
                session.Update(noviRezultat);

                transaction.Commit();

                return Ok("Veza rezultata i zadatka je ažurirana.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpDelete("{idRezultata}/{idZadatka}")]
        public ActionResult Delete(int idRezultata, int idZadatka)
        {
            try
            {
                using var session = DataLayer.GetSession();
                using var transaction = session.BeginTransaction();

                var rezultat = session.Get<Rezultat>(idRezultata);

                if (rezultat == null)
                {
                    return NotFound($"Rezultat sa ID {idRezultata} ne postoji.");
                }

                var zadatak = rezultat.Zadaci.FirstOrDefault(z => z.IdZadatka == idZadatka);

                if (zadatak == null)
                {
                    return NotFound("Veza rezultata i zadatka ne postoji.");
                }

                rezultat.Zadaci.Remove(zadatak);

                session.Update(rezultat);
                transaction.Commit();

                return Ok("Zadatak je uklonjen sa rezultata.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}