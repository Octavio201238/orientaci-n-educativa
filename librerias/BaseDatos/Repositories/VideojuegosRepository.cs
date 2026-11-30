using Basedatos;
using BaseDatos.Documents;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BaseDatos.Repositories;

public class VideojuegosRepository : Repository
{
    private readonly IMongoCollection<Videojuego> videojuegos;

    public VideojuegosRepository(IMongoClient client, IOptions<MongoDbSettings> options) : base(client, options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        this.videojuegos = db.GetCollection<Videojuego>("videojuegos");
    }

    public async Task Insertar(Videojuego item)
    {
        await this.videojuegos.InsertOneAsync(item);
    }

    public async Task<List<Videojuego>> Listar()
    {
        var respuesta = await this.videojuegos.FindAsync(_ => true);
        return await respuesta.ToListAsync();
    }

    // Busca dentro del texto, porque un juego puede tener varias plataformas
    public async Task<List<Videojuego>> ListarPorPlataforma(string plataforma)
    {
        var filtro = Builders<Videojuego>.Filter.Regex(
            x => x.Plataforma,
            new BsonRegularExpression(System.Text.RegularExpressions.Regex.Escape(plataforma), "i"));

        var respuesta = await this.videojuegos.FindAsync(filtro);
        return await respuesta.ToListAsync();
    }
}