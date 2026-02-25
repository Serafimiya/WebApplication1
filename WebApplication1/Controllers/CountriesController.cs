using CountriesMobileApp.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.ModelsDB;
using WebApplication1.ModelsDTO;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly CountriesOfNationalityContext _context;

        public CountriesController(CountriesOfNationalityContext context)
        {
            _context = context;
        }

        // GET: api/Countries
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryDTO>>> GetCountries()
        {
            var countries = await _context.Countries
                .Select(c => new CountryDTO
                {
                    Idcountries = c.Idcountries,
                    Name = c.Name,
                    Capital = c.Capital,
                    Population = c.Population,
                    Continent = c.Continent
                })
                .ToListAsync();

            return Ok(countries);
        }

        // GET: api/Countries/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CountryDTO>> GetCountry(int id)
        {
            var country = await _context.Countries.FindAsync(id);

            if (country == null)
                return NotFound();

            var countryDTO = new CountryDTO
            {
                Idcountries = country.Idcountries,
                Name = country.Name,
                Capital = country.Capital,
                Population = country.Population,
                Continent = country.Continent
            };

            return Ok(countryDTO);
        }

        // POST: api/Countries
        [HttpPost]
        public async Task<ActionResult<CountryDTO>> PostCountry(CountryCreateDTO dto)
        {
            var country = new Countries
            {
                Name = dto.Name,
                Capital = dto.Capital,
                Population = dto.Population,
                Continent = dto.Continent
            };

            _context.Countries.Add(country);
            await _context.SaveChangesAsync();

            var countryDTO = new CountryDTO
            {
                Idcountries = country.Idcountries,
                Name = country.Name,
                Capital = country.Capital,
                Population = country.Population,
                Continent = country.Continent
            };

            return CreatedAtAction(nameof(GetCountry), new { id = country.Idcountries }, countryDTO);
        }

        // PUT: api/Countries/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCountry(int id, CountryCreateDTO dto)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null)
                return NotFound();

            country.Name = dto.Name;
            country.Capital = dto.Capital;
            country.Population = dto.Population;
            country.Continent = dto.Continent;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Countries.Any(e => e.Idcountries == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/Countries/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null)
                return NotFound();

            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
