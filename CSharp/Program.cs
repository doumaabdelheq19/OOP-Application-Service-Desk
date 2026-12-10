record Customer(string Id, string Name);
record SupportAgent(string Id, string Name);
abstract class Ticket
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; }
    public Customer Customer { get; }
    public string Status { get; private set; } = "Open";
    public SupportAgent? Agent { get; private set; }
    protected Ticket(string title, Customer customer)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required");
        Title = title; Customer = customer;
    }
    public void Assign(SupportAgent agent)
    {
        if (Status == "Resolved") throw new InvalidOperationException("Resolved ticket cannot be assigned");
        Agent = agent; Status = "Assigned";
    }
    public void Resolve()
    {
        if (Status != "Assigned") throw new InvalidOperationException("Ticket must be assigned first");
        Status = "Resolved";
    }
    public abstract int ResolutionHours();
    public string Summary() => $"{Id} | {Title} | {Customer.Name} | {Status} | SLA: {ResolutionHours()}h | Agent: {Agent?.Name ?? "Unassigned"}";
}
class IncidentTicket : Ticket
{
    public string Priority { get; }
    public IncidentTicket(string title, Customer customer, string priority) : base(title, customer)
    {
        if (priority != "High" && priority != "Medium" && priority != "Low") throw new ArgumentException("Invalid priority");
        Priority = priority;
    }
    public override int ResolutionHours() => Priority switch { "High" => 4, "Medium" => 8, _ => 24 };
}
class ServiceRequest : Ticket
{
    public ServiceRequest(string title, Customer customer) : base(title, customer) { }
    public override int ResolutionHours() => 48;
}
class ServiceDesk
{
    private readonly Dictionary<Guid, Ticket> tickets = new();
    public void Register(Ticket ticket) => tickets.Add(ticket.Id, ticket);
    public void Assign(Guid id, SupportAgent agent) => tickets[id].Assign(agent);
    public void Resolve(Guid id) => tickets[id].Resolve();
    public void Show() { foreach (Ticket ticket in tickets.Values) Console.WriteLine(ticket.Summary()); }
}
class Program
{
    static void Main()
    {
        var customer = new Customer("C001", "Alex");
        var agent = new SupportAgent("A001", "Sam");
        var desk = new ServiceDesk();
        var incident = new IncidentTicket("CRM unavailable", customer, "High");
        var request = new ServiceRequest("Request software access", customer);
        desk.Register(incident); desk.Register(request);
        Console.WriteLine("Initial tickets:"); desk.Show();
        desk.Assign(incident.Id, agent); desk.Resolve(incident.Id); desk.Assign(request.Id, agent);
        Console.WriteLine("\nUpdated tickets:"); desk.Show();
        try { desk.Resolve(incident.Id); } catch (InvalidOperationException error) { Console.WriteLine("Validation: " + error.Message); }
    }
}
