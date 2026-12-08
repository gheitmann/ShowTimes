namespace ShowTimes
{
    public interface IShowtimeProvider
    {
        string Id { get; }
        string DisplayName { get; }
        CinemaSchedule Fetch(CinemaConfig cinema, string apiKey);
    }
}
