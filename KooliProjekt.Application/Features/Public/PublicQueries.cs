using System.Linq;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Football_prediction_MartinM;

namespace KooliProjekt.Application.Features.Public
{
    // Ühised päringud, et mängude ja ennustuste kuvamine oleks igal pool ühesugune
    public static class PublicQueries
    {
        // Mängud tiimide nimede, turniiri nime ja SELLE kasutaja ennustusega
        public static IQueryable<PublicMatchDto> MatchesFor(ApplicationDbContext db, IQueryable<Match> matches, int userId)
        {
            return from m in matches
                   join t1 in db.Teams on m.Teamt1Id equals t1.Id
                   join t2 in db.Teams on m.Team2Id equals t2.Id
                   join tr in db.Tournaments on m.TournamentId equals tr.Id
                   select new PublicMatchDto
                   {
                       Id = m.Id,
                       Date = m.Date,
                       TournamentId = tr.Id,
                       TournamentName = tr.Name,
                       RoundId = m.RoundId,
                       Team1Name = t1.Name,
                       Team2Name = t2.Name,
                       Team1Score = m.Team1Score,
                       Team2Score = m.Team2Score,
                       MyPredictionId = db.Predictions
                           .Where(p => p.MatchId == m.Id && p.UserId == userId)
                           .Select(p => (int?)p.Id).FirstOrDefault(),
                       MyTeam1Score = db.Predictions
                           .Where(p => p.MatchId == m.Id && p.UserId == userId)
                           .Select(p => (int?)p.Team1Score).FirstOrDefault(),
                       MyTeam2Score = db.Predictions
                           .Where(p => p.MatchId == m.Id && p.UserId == userId)
                           .Select(p => (int?)p.Team2Score).FirstOrDefault()
                   };
        }

        // Ennustused mängu andmetega (kutsuja annab ette juba kasutajaga filtreeritud ennustused)
        public static IQueryable<PublicPredictionDto> PredictionsWithMatch(ApplicationDbContext db, IQueryable<Prediction> predictions)
        {
            return from p in predictions
                   join m in db.Matches on p.MatchId equals m.Id
                   join t1 in db.Teams on m.Teamt1Id equals t1.Id
                   join t2 in db.Teams on m.Team2Id equals t2.Id
                   join tr in db.Tournaments on m.TournamentId equals tr.Id
                   select new PublicPredictionDto
                   {
                       Id = p.Id,
                       MatchId = m.Id,
                       MatchDate = m.Date,
                       TournamentName = tr.Name,
                       RoundId = m.RoundId,
                       Team1Name = t1.Name,
                       Team2Name = t2.Name,
                       MyTeam1Score = p.Team1Score,
                       MyTeam2Score = p.Team2Score,
                       ActualTeam1Score = m.Team1Score,
                       ActualTeam2Score = m.Team2Score,
                       Points = p.Points
                   };
        }
    }
}
