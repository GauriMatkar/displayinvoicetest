using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace BuggyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IConfiguration _config;

        public InvoiceController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet]
        public IActionResult GetInvoice()
        {
            var items = new List<Item>();
            var connectionString = _config.GetConnectionString("DefaultConnection");

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Name, Price FROM InvoiceItems";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Item
                        {
                            name = reader.GetString(0),
                            price = reader.GetDouble(1)
                        });
                    }
                }
            }

            return Ok(new { items });
        }

        public class Item
        {
            public string name { get; set; }
            public double price { get; set; }
        }
    }
}