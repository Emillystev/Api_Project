using Web_Api_Versioning.Models.Domain;

namespace Web_Api_Versioning
{
    public static class CountriesData
    {
        public static List<Country> Get()
        {
            var countries = new[]
            {
                new Country(){Id = 1, Name = "name1"},
                new Country(){Id = 2, Name = "name2"},
                new Country(){Id = 3, Name = "name3"},
                new Country(){Id = 4, Name = "name4"},
                new Country(){Id = 5, Name = "name5"},
                new Country(){Id = 6, Name = "name6"},
                new Country(){Id = 7, Name = "name7"},
                new Country(){Id = 8, Name = "name8"},
                new Country(){Id = 9, Name = "name9"},
                new Country(){Id = 10, Name = "name10"}
            };

            return countries.Select(c => new Country() { Id = c.Id, Name = c.Name }).ToList();
        }
    }
}
