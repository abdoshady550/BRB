using BRB.Domain.Common.Enums;
using BRB.Domain.Common.ValueObjects;
using BRB.Domain.Events;
using BRB.SharedKernel;

namespace BRB.Domain.Aggregates.Barber;

public sealed class BarberProfile : AggregateRoot
{
    public Guid UserId { get; private set; }
    public string ShopName { get; private set; }
    public string? Bio { get; private set; }
    public Location? Location { get; private set; }
    public double? ServiceAreaKm { get; private set; }
    public VerificationStatus VerificationStatus { get; private set; }
    public double RatingAverage { get; private set; }
    public int RatingCount { get; private set; }
    public bool IsVisible => VerificationStatus == VerificationStatus.Approved;

    private readonly List<BarberVerification> _verificationDocuments = [];
    public IReadOnlyCollection<BarberVerification> VerificationDocuments => _verificationDocuments.AsReadOnly();

    private readonly List<Service> _services = [];
    public IReadOnlyCollection<Service> Services => _services.AsReadOnly();

    private readonly List<AvailabilitySlot> _availabilitySlots = [];
    public IReadOnlyCollection<AvailabilitySlot> AvailabilitySlots => _availabilitySlots.AsReadOnly();

    private BarberProfile() { }

    public BarberProfile(Guid userId, string shopName)
    {
        Guard.AgainstEmptyString(shopName, nameof(shopName));
        UserId = userId;
        ShopName = shopName;
        VerificationStatus = VerificationStatus.Pending;
        RatingAverage = 0;
        RatingCount = 0;
    }

    public void UpdateDetails(string shopName, string? bio, Location? location, double? serviceAreaKm)
    {
        Guard.AgainstEmptyString(shopName, nameof(shopName));
        ShopName = shopName;
        Bio = bio;
        Location = location;
        ServiceAreaKm = serviceAreaKm;
        MarkUpdated();
    }

    public void AddVerificationDocument(string documentType, string documentUrl)
    {
        var doc = new BarberVerification(Id, documentType, documentUrl);
        _verificationDocuments.Add(doc);
        MarkUpdated();
    }

    public void Approve(Guid adminId)
    {
        VerificationStatus = VerificationStatus.Approved;
        foreach (var doc in _verificationDocuments)
            doc.Approve(adminId);
        RaiseDomainEvent(new BarberVerifiedDomainEvent(Id, UserId));
        MarkUpdated();
    }

    public void Reject(Guid adminId, string? notes = null)
    {
        VerificationStatus = VerificationStatus.Rejected;
        foreach (var doc in _verificationDocuments)
            doc.Reject(adminId, notes);
        MarkUpdated();
    }

    public void UpdateRating(double newAverage, int newCount)
    {
        RatingAverage = newAverage;
        RatingCount = newCount;
        MarkUpdated();
    }

    public Service AddService(string name, ServiceType type, decimal price, int durationMinutes)
    {
        var service = new Service(Id, name, type, price, durationMinutes);
        _services.Add(service);
        MarkUpdated();
        return service;
    }

    public void RemoveService(Guid serviceId)
    {
        var service = _services.FirstOrDefault(s => s.Id == serviceId);
        if (service is not null)
        {
            service.Deactivate();
            MarkUpdated();
        }
    }

    public void SetAvailability(DayOfWeek day, TimeSpan startTime, TimeSpan endTime)
    {
        var existing = _availabilitySlots.FirstOrDefault(a => a.DayOfWeek == day);
        if (existing is not null)
            _availabilitySlots.Remove(existing);

        _availabilitySlots.Add(new AvailabilitySlot(Id, day, startTime, endTime));
        MarkUpdated();
    }
}

public sealed class BarberVerification : BaseEntity
{
    public Guid BarberProfileId { get; private set; }
    public string DocumentType { get; private set; }
    public string DocumentUrl { get; private set; }
    public VerificationStatus Status { get; private set; }
    public Guid? ReviewedBy { get; private set; }
    public string? ReviewNotes { get; private set; }

    private BarberVerification() { }

    public BarberVerification(Guid barberProfileId, string documentType, string documentUrl)
    {
        BarberProfileId = barberProfileId;
        DocumentType = documentType;
        DocumentUrl = documentUrl;
        Status = VerificationStatus.Pending;
    }

    public void Approve(Guid adminId)
    {
        Status = VerificationStatus.Approved;
        ReviewedBy = adminId;
        MarkUpdated();
    }

    public void Reject(Guid adminId, string? notes = null)
    {
        Status = VerificationStatus.Rejected;
        ReviewedBy = adminId;
        ReviewNotes = notes;
        MarkUpdated();
    }
}

public sealed class Service : BaseEntity
{
    public Guid BarberProfileId { get; private set; }
    public string Name { get; private set; }
    public ServiceType Type { get; private set; }
    public decimal Price { get; private set; }
    public int DurationMinutes { get; private set; }
    public bool IsActive { get; private set; }

    private Service() { }

    public Service(Guid barberProfileId, string name, ServiceType type, decimal price, int durationMinutes)
    {
        Guard.AgainstEmptyString(name, nameof(name));
        Guard.AgainstNegativeOrZero(price, nameof(price));
        Guard.AgainstNegativeOrZero(durationMinutes, nameof(durationMinutes));

        BarberProfileId = barberProfileId;
        Name = name;
        Type = type;
        Price = price;
        DurationMinutes = durationMinutes;
        IsActive = true;
    }

    public void Update(string name, decimal price, int durationMinutes)
    {
        Guard.AgainstEmptyString(name, nameof(name));
        Guard.AgainstNegativeOrZero(price, nameof(price));
        Guard.AgainstNegativeOrZero(durationMinutes, nameof(durationMinutes));
        Name = name;
        Price = price;
        DurationMinutes = durationMinutes;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }
}

public sealed class AvailabilitySlot : BaseEntity
{
    public Guid BarberProfileId { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }

    private AvailabilitySlot() { }

    public AvailabilitySlot(Guid barberProfileId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime)
    {
        if (startTime >= endTime)
            throw new ArgumentException("Start time must be before end time.");

        BarberProfileId = barberProfileId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
    }
}
