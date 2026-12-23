using System;
using System.Collections.Generic;

namespace ShowTimes
{
    public sealed class CinemaConfig
    {
        public string Label { get; set; }
        public string Name { get; set; }
        public string Query { get; set; }
        public string Location { get; set; }
        public string Gl { get; set; }
        public string Hl { get; set; }
        public string Provider { get; set; }

        public CinemaConfig()
        {
            Label = string.Empty;
            Name = string.Empty;
            Query = string.Empty;
            Location = string.Empty;
            Gl = "us";
            Hl = "en";
            Provider = "serpapi";
        }

        public CinemaConfig Clone()
        {
            return new CinemaConfig
            {
                Label = Label,
                Name = Name,
                Query = Query,
                Location = Location,
                Gl = Gl,
                Hl = Hl,
                Provider = Provider
            };
        }

        public string EffectiveQuery
        {
            get
            {
                if (!string.IsNullOrEmpty(Query))
                {
                    return Query;
                }
                return (Name ?? string.Empty) + " showtimes";
            }
        }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrEmpty(Label))
                {
                    return Label + " - " + Name;
                }
                return Name;
            }
        }
    }

    public sealed class ShowtimeShowing
    {
        public string Type { get; set; }
        public List<string> Times { get; set; }

        public ShowtimeShowing()
        {
            Type = string.Empty;
            Times = new List<string>();
        }
    }

    public sealed class ShowtimeMovie
    {
        public string Name { get; set; }
        public string Link { get; set; }
        public List<ShowtimeShowing> Showings { get; set; }

        public ShowtimeMovie()
        {
            Name = string.Empty;
            Link = string.Empty;
            Showings = new List<ShowtimeShowing>();
        }

        public string TimesText
        {
            get
            {
                List<string> parts = new List<string>();
                foreach (ShowtimeShowing showing in Showings)
                {
                    if (showing.Times.Count == 0)
                    {
                        continue;
                    }
                    string prefix = string.IsNullOrEmpty(showing.Type) ? string.Empty : showing.Type + ": ";
                    parts.Add(prefix + string.Join(", ", showing.Times.ToArray()));
                }
                return string.Join(" | ", parts.ToArray());
            }
        }
    }

    public sealed class ShowtimeDay
    {
        public string Day { get; set; }
        public DateTime Date { get; set; }
        public List<ShowtimeMovie> Movies { get; set; }

        public ShowtimeDay()
        {
            Day = string.Empty;
            Date = DateTime.MinValue;
            Movies = new List<ShowtimeMovie>();
        }
    }

    public sealed class TmdbMovieInfo
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string OriginalTitle { get; set; }
        public string ImdbId { get; set; }
        public string Overview { get; set; }
        public string ReleaseDate { get; set; }
        public string PosterPath { get; set; }
        public string BackdropPath { get; set; }
        public string PosterDirectUrl { get; set; }
        public string BackdropDirectUrl { get; set; }
        public string TrailerKey { get; set; }
        public double VoteAverage { get; set; }
        public int Runtime { get; set; }
        public string Genres { get; set; }
        public string Director { get; set; }
        public string Writer { get; set; }
        public string Cast { get; set; }
        public string Streaming { get; set; }
        public string Certification { get; set; }
        public string Studio { get; set; }
        public string Country { get; set; }
        public string Language { get; set; }
        public string PosterFile { get; set; }
        public string BackdropFile { get; set; }

        public TmdbMovieInfo()
        {
            Title = string.Empty;
            OriginalTitle = string.Empty;
            ImdbId = string.Empty;
            PosterDirectUrl = string.Empty;
            BackdropDirectUrl = string.Empty;
            Overview = string.Empty;
            ReleaseDate = string.Empty;
            PosterPath = string.Empty;
            BackdropPath = string.Empty;
            TrailerKey = string.Empty;
            Genres = string.Empty;
            Director = string.Empty;
            Writer = string.Empty;
            Cast = string.Empty;
            Streaming = string.Empty;
            Certification = string.Empty;
            Studio = string.Empty;
            Country = string.Empty;
            Language = string.Empty;
            PosterFile = string.Empty;
            BackdropFile = string.Empty;
        }

        public string Year
        {
            get
            {
                if (ReleaseDate != null && ReleaseDate.Length >= 4)
                {
                    return ReleaseDate.Substring(0, 4);
                }
                return string.Empty;
            }
        }

        public string TrailerUrl
        {
            get
            {
                if (string.IsNullOrEmpty(TrailerKey))
                {
                    return string.Empty;
                }
                return "https://www.youtube.com/watch?v=" + TrailerKey;
            }
        }
    }

    public sealed class CinemaSchedule
    {
        public CinemaConfig Cinema { get; set; }
        public List<ShowtimeDay> Days { get; set; }
        public DateTime FetchedAt { get; set; }
        public string Error { get; set; }

        public CinemaSchedule()
        {
            Days = new List<ShowtimeDay>();
            FetchedAt = DateTime.MinValue;
            Error = string.Empty;
        }

        public int MovieCount
        {
            get
            {
                int count = 0;
                foreach (ShowtimeDay day in Days)
                {
                    count += day.Movies.Count;
                }
                return count;
            }
        }
    }
}
