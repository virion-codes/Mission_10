namespace WebApplication2.Models;

public record BowlerDto(
    string BowlerName,
    string TeamName,
    string Address,
    string City,
    string State,
    string Zip,
    string PhoneNumber
);
