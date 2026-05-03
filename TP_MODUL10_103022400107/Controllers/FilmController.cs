using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TP_MODUL10_103022400107;
using static System.Net.WebRequestMethods;

namespace TP_MODUL10_103022400107.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private static List<film> film = new List<film>
        {
            new film("Inception", "Christopher Nolan", "2010", "Sci-Fi", "9.0"),
            new film("Interstellar", "Christopher Nolan", "2014", "Sci-Fi", "8.7"),
            new film("Parasite", "Bong Joon-ho", "2019", "Thriller", "8.6")
        };

        [HttpGet]
        public IEnumerable<film> Get()
        {
            return film;
        }

        [HttpGet("{id}")]
        public film Get(int id)
        {
            return film[id];
        }

        [HttpPost]
        public void Post([FromBody] film newFilm)
        {
            film.Add(newFilm);
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            film.RemoveAt(id);
        }
    }
}
