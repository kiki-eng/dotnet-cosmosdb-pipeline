using System.Net.Http.Json;
using Microsoft.Azure.Cosmos;

string cosmosConnectionString =
Environment.GetEnvironmentVariable("COSMOS_CONNECTION");

CosmosClient client = new CosmosClient(cosmosConnectionString);

Database database =
    await client.CreateDatabaseIfNotExistsAsync("MyAppDb");

Container container =
    await database.CreateContainerIfNotExistsAsync(
        id: "Users",
        partitionKeyPath: "/userId"
    );

HttpClient httpClient = new HttpClient();

List<JsonPlaceholderUser>? users =
    await httpClient.GetFromJsonAsync<List<JsonPlaceholderUser>>(
        "https://jsonplaceholder.typicode.com/users"
    );

if (users == null)
{
    Console.WriteLine("No users found");
    return;
}

foreach (var user in users)
{
    var cosmosUser = new
    {
        id = user.Id.ToString(),
        userId = user.Id.ToString(),
        name = user.Name,
        username = user.Username,
        email = user.Email,
        phone = user.Phone,
        website = user.Website,
        address = user.Address,
        company = user.Company
    };

    await container.UpsertItemAsync(
        cosmosUser,
        new PartitionKey(cosmosUser.userId)
    );

    Console.WriteLine(user.Name);
}