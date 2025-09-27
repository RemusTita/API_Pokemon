using FrontEnd.DataAccess;
using FrontEnd.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BackEnd.Controllers;
[Route("api/[controller]")]
[ApiController]
public class PokemonController : ControllerBase
{
    private const string tableName = "Pokemons";
    private static IMongoDbDataAccess<PokemonModel> _db;
    private static IConfiguration? _config;

    public PokemonController(IConfiguration config)
    {
        _config = config;
        _db = new MongoDbDataAccess<PokemonModel>("MongoContactsDB", _config.GetConnectionString("Default"), tableName);
    }

    // GET: api/<PokemonController>
    [HttpGet]
    public async Task<List<PokemonModel>> Get()
    {
        return await _db.LoadAsync();
    }

    // GET api/<PokemonController>/5
    [HttpGet("{id}")]
    public async Task<PokemonModel> Get(int id)
    {
        return await _db.LoadByIdAsync(id);
    }
}
