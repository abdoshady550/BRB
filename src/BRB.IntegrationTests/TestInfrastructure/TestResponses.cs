namespace BRB.IntegrationTests.TestInfrastructure;

public record CreateBookingResponse(Guid BookingId);
public record CreateReviewResponse(Guid ReviewId);
public record CreateBarberProfileResponse(Guid BarberId);
public record RefreshTokenResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);
