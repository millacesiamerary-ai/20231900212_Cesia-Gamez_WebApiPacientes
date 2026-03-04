public class PacienteAppService
{
    private readonly List<Paciente> _pacientes;
    private readonly PacienteDomainService _domainService;

    public PacienteAppService(PacienteDomainService domainService)
    {
        _domainService = domainService;
        _pacientes = new List<Paciente>
        {
            new Paciente { Id = 1, NombreCompleto = "Juan Pérez", NumeroIdentidad = "0801199012345", FechaNacimiento = new DateTime(1990, 5, 10), Telefono = "98765432", Activo = true },
            new Paciente { Id = 2, NombreCompleto = "María López", NumeroIdentidad = "0501198567890", FechaNacimiento = new DateTime(1985, 3, 22), Telefono = "87654321", Activo = true },
            new Paciente { Id = 3, NombreCompleto = "Carlos Mejía", NumeroIdentidad = "0101200078901", FechaNacimiento = new DateTime(2000, 8, 15), Telefono = "96543210", Activo = true }
        };
    }

    public List<Paciente> ObtenerTodos() => _pacientes;

    public Paciente ObtenerPorId(int id) =>
        _pacientes.FirstOrDefault(p => p.Id == id);

    public Paciente Agregar(Paciente paciente)
    {
        _domainService.Validar(paciente);
        paciente.Id = _pacientes.Count > 0 ? _pacientes.Max(p => p.Id) + 1 : 1;
        _pacientes.Add(paciente);
        return paciente;
    }

    public Paciente Modificar(int id, Paciente pacienteActualizado)
    {
        var paciente = ObtenerPorId(id);
        if (paciente == null) throw new Exception("Paciente no encontrado.");

        _domainService.Validar(pacienteActualizado);

        paciente.NombreCompleto = pacienteActualizado.NombreCompleto;
        paciente.NumeroIdentidad = pacienteActualizado.NumeroIdentidad;
        paciente.FechaNacimiento = pacienteActualizado.FechaNacimiento;
        paciente.Telefono = pacienteActualizado.Telefono;
        paciente.Activo = pacienteActualizado.Activo;

        return paciente;
    }

    public bool Eliminar(int id)
    {
        var paciente = ObtenerPorId(id);
        if (paciente == null) return false;
        _pacientes.Remove(paciente);
        return true;
    }
}