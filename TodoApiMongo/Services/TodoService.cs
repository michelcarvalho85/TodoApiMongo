using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TodoApiMongo.Models;

namespace TodoApiMongo.Services;

public class TodoService
{
   private readonly IMongoCollection<TodoItem> _todoCollection;
   
   public TodoService(IOptions<DatabaseSettings>)
}