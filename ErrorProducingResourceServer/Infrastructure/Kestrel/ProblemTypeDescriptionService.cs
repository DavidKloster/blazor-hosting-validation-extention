namespace ErrorProducingResourceServer.Infrastructure.Kestrel;

public sealed class ProblemTypeDescriptionService
{
    private readonly ProblemTypeRegistry _registry;

    public ProblemTypeDescriptionService(ProblemTypeRegistry registry)
    {
        _registry = registry;
    }

    public ProblemTypeDescriptor? GetByStatusCode(string code)
    {
        return _registry.Get(code);
    }

    public IEnumerable<ProblemTypeDescriptor> GetAll()
    {
        return _registry.GetAll();
    }
}
