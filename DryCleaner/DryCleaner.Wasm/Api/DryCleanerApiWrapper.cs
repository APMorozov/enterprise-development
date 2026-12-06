namespace DryCleaner.Wasm.Api;

public class DryCleanerApiWrapper(IConfiguration configuration, HttpClient httpClient)
{
    private readonly DryCleanerClient _client = new(httpClient)
    {
        ReadResponseAsString = true,
        BaseUrl = configuration["OpenApi:ServerUrl"]
            ?? throw new InvalidOperationException("Не задан адрес API в OpenApi:ServerUrl.")
    };

    public Task<LoginResponse> Login(LoginRequest request) => _client.ApiAuthLoginAsync(request);

    public async Task<IList<ClientDto>> GetAllClients() => [.. await _client.ApiClientGetAsync()];
    public Task<ClientDto> GetClient(int id) => _client.ApiClientGetAsync(id);
    public Task<ClientDto> CreateClient(ClientCreateUpdateDto client) => _client.ApiClientPostAsync(client);
    public Task<ClientDto> UpdateClient(int id, ClientCreateUpdateDto client) => _client.ApiClientPutAsync(id, client);
    public Task DeleteClient(int id) => _client.ApiClientDeleteAsync(id);

    public async Task<IList<ProductCategoryDto>> GetAllProductCategories() => [.. await _client.ApiProductCategoryGetAsync()];
    public Task<ProductCategoryDto> GetProductCategory(int id) => _client.ApiProductCategoryGetAsync(id);
    public Task<ProductCategoryDto> CreateProductCategory(ProductCategoryCreateUpdateDto category) => _client.ApiProductCategoryPostAsync(category);
    public Task<ProductCategoryDto> UpdateProductCategory(int id, ProductCategoryCreateUpdateDto category) => _client.ApiProductCategoryPutAsync(id, category);
    public Task DeleteProductCategory(int id) => _client.ApiProductCategoryDeleteAsync(id);

    public async Task<IList<ProductDto>> GetAllProducts() => [.. await _client.ApiProductGetAsync()];
    public Task<ProductDto> GetProduct(int id) => _client.ApiProductGetAsync(id);
    public Task<ProductDto> CreateProduct(ProductCreateUpdateDto product) => _client.ApiProductPostAsync(product);
    public Task<ProductDto> UpdateProduct(int id, ProductCreateUpdateDto product) => _client.ApiProductPutAsync(id, product);
    public Task DeleteProduct(int id) => _client.ApiProductDeleteAsync(id);

    public async Task<IList<OrderDto>> GetAllOrders() => [.. await _client.ApiOrderGetAsync()];
    public Task<OrderDto> GetOrder(int id) => _client.ApiOrderGetAsync(id);
    public Task<OrderDto> CreateOrder(OrderCreateUpdateDto order) => _client.ApiOrderPostAsync(order);
    public Task<OrderDto> UpdateOrder(int id, OrderCreateUpdateDto order) => _client.ApiOrderPutAsync(id, order);
    public Task DeleteOrder(int id) => _client.ApiOrderDeleteAsync(id);

    public async Task<IList<OrderDto>> GetInProgressOrders() => [.. await _client.ApiAnalyticInProgressOrdersAsync()];
    public async Task<IList<ClientOrdersCountDto>> GetTop5MostActiveClients(DateTime dateFrom, DateTime dateTo) =>
        [.. await _client.ApiAnalyticTopActiveClientsAsync(dateFrom, dateTo)];
    public async Task<IList<ClientAverageProcessingDaysDto>> GetClientsAverageProcessingDays() =>
        [.. await _client.ApiAnalyticClientsAverageProcessingDaysAsync()];
    public Task<CategoriesPopularityDto> GetTop5MostPopularCategories(DateTime dateFrom, DateTime dateTo) =>
        _client.ApiAnalyticCategoriesMostPopularityAsync(dateFrom, dateTo);
    public Task<CategoriesPopularityDto> GetTop5LeastPopularCategories(DateTime dateFrom, DateTime dateTo) =>
        _client.ApiAnalyticCategoriesLeastPopularityAsync(dateFrom, dateTo);
    public async Task<IList<ClientTotalSpentDto>> GetClientWhoSpentTheMostMoney() =>
        [.. await _client.ApiAnalyticTopSpendingClientAsync()];
}
