using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web_Api_Versioning.Models.DTO;

namespace Web_Api_Versioning.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class CountriesController : ControllerBase
    {
        [MapToApiVersion("1.0")]
        [HttpGet]
        public IActionResult GetAllCountriesV1()
        {
            var CountriesDomain = CountriesData.Get();
            var response = new List<CountryDtoV1>();
            foreach(var country in CountriesDomain)
            {
                response.Add(new CountryDtoV1()
                {
                    Id = country.Id,
                    Name = country.Name
                });
            }
            return Ok(response);
        }

        [MapToApiVersion("2.0")]
        [HttpGet]
        public IActionResult GetAllCountriesV2()
        {
            var CountriesDomain = CountriesData.Get();
            var response = new List<CountryDtoV2>();
            foreach (var country in CountriesDomain)
            {
                response.Add(new CountryDtoV2()
                {
                    Id = country.Id,
                    CountryName = country.Name
                });
            }
            return Ok(response);
        }
    }
}
