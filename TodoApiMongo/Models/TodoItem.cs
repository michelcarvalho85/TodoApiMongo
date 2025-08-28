using MongoDB.Bson;
using MongoDB.Bson.Serialization.attributes;

namespace TodoApiMongo.Models;

public class TodoItem
{
    [BsonId] //Marca esta propriedade como chave primaria do documento.
    [BsonRepresentation(BsoinType.ObjectID)] //Converte o tipo para ObjectID do Mongo.
    public string Id { get; set; }

    [BsonElement("Title")] //o nome do campo no documento MongoDB.
    public string Title { get; set; } = null!;
    
    public bool IsComplete { get; set; }

}