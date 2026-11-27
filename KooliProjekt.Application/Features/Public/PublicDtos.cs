using System;

namespace KooliProjekt.Application.Features.Public
{
    // Etappide nimed (README: Round of 16 -> Quarter-final -> Semi-final -> Final)
    public static class PublicRounds
    {
        public static string Name(int roundId)
        {
            switch (roundId)
            {
                case 1: return "Round of 16";
                case 2: return "Quarter-final";
                case 3: return "Semi-final";
                case 4: return "Final";
                default: return "Round " + roundId;
            }
        }
    }

    // Minu profiil
    public class PublicProfileDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public bool IsAdmin { get; set; }
        public int PredictionsCount { get; set; }
        public int TotalPoints { get; set; }
    }

    public class PublicTournamentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    // Mäng koos minu enda ennustusega (kui see on tehtud)
    public class PublicMatchDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int TournamentId { get; set; }
        public string TournamentName { get; set; }
        public int RoundId { get; set; }
        public string Team1Name { get; set; }
        public string Team2Name { get; set; }
        public int Team1Score { get; set; }
        public int Team2Score { get; set; }

        // Minu ennustus sellele mängule (null, kui ma pole ennustanud)
        public int? MyPredictionId { get; set; }
        public int? MyTeam1Score { get; set; }
        public int? MyTeam2Score { get; set; }

        public string RoundName => PublicRounds.Name(RoundId);
        public bool HasStarted => Date <= DateTime.Now;
    }

    // Minu ennustus koos mängu andmetega
    public class PublicPredictionDto
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public DateTime MatchDate { get; set; }
        public string TournamentName { get; set; }
        public int RoundId { get; set; }
        public string Team1Name { get; set; }
        public string Team2Name { get; set; }
        public int MyTeam1Score { get; set; }
        public int MyTeam2Score { get; set; }
        public int ActualTeam1Score { get; set; }
        public int ActualTeam2Score { get; set; }
        public int Points { get; set; }

        public string RoundName => PublicRounds.Name(RoundId);
        // Ennustust saab muuta/tühistada ainult enne mängu algust
        public bool CanChange => MatchDate > DateTime.Now;
    }

    public class PublicLeaderboardItemDto
    {
        public int Rank { get; set; }
        public string Username { get; set; }
        public int Score { get; set; }
        public bool IsMe { get; set; }
    }
}
