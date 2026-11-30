using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BaseDatos.Documents;

[BsonIgnoreExtraElements]
public class Videojuego
{
    public ObjectId Id { get; set; }

    [BsonElement("Nombre")]
    public string Nombre { get; set; } = null!;

    [BsonElement("plataforma")]
    public string Plataforma { get; set; } = null!;

    [BsonElement("desarrolladora")]
    public string Desarrolladora { get; set; } = null!;

    [BsonElement("añodelanzamiento")]
    public string AnioLanzamiento { get; set; } = null!;

    [BsonElement("género")]
    public string Genero { get; set; } = null!;

    [BsonElement("clasificaciónporedad")]
    public string ClasificacionEdad { get; set; } = null!;
}