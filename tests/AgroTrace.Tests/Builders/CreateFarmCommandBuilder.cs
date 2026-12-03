using AgroTrace.Application.Features.Farms.CreateFarm;

namespace AgroTrace.Tests.Builders;

public sealed class CreateFarmCommandBuilder
{
    private string _name = "Granja El Roble";
    private string _code = "GR-001";
    private FarmLocationDto _location = new(4.6, -74.1, 2600, "Vereda Chapinero");

    public CreateFarmCommandBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public CreateFarmCommandBuilder WithCode(string code)
    {
        _code = code;
        return this;
    }

    public CreateFarmCommandBuilder WithLocation(FarmLocationDto location)
    {
        _location = location;
        return this;
    }

    public CreateFarmCommand Build() => new() { Name = _name, Code = _code, Location = _location };
}
