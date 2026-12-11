using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    // Ühised päringud, et mängude ja ennustuste kuvamine oleks igal pool ühesugune.
    // Seotud andmed (tiimid, turniirid, ennustused) loetakse repositorydest ja pannakse DTO-ks kokku.
    public static class PublicQueries
    {
        // Mängud tiimide nimede, turniiri nime ja SELLE kasutaja ennustusega
        public static async Task<IList<PublicMatchDto>> MatchesFor(IUnitOfWork unitOfWork, IList<Match> matches, int userId)
        {
            var teamIds = matches.SelectMany(m => new[] { m.Teamt1Id, m.Team2Id }).Distinct().ToList();
            var tournamentIds = matches.Select(m => m.TournamentId).Distinct().ToList();
            var matchIds = matches.Select(m => m.Id).ToList();

            var teams = (await unitOfWork.TeamRepository.GetByIdsAsync(teamIds))
                .ToDictionary(t => t.Id);
            var tournaments = (await unitOfWork.TournamentRepository.GetByIdsAsync(tournamentIds))
                .ToDictionary(t => t.Id);
            var myPredictions = (await unitOfWork.PredictionRepository.ListByUserAndMatchesAsync(userId, matchIds))
                .GroupBy(p => p.MatchId)
                .ToDictionary(g => g.Key, g => g.First());

            var result = new List<PublicMatchDto>();
            foreach (var m in matches)
            {
                // Kui tiimi või turniiri pole olemas, siis mängu ei näidata
                if (!teams.TryGetValue(m.Teamt1Id, out var t1) ||
                    !teams.TryGetValue(m.Team2Id, out var t2) ||
                    !tournaments.TryGetValue(m.TournamentId, out var tr))
                {
                    continue;
                }

                myPredictions.TryGetValue(m.Id, out var myPrediction);

                result.Add(new PublicMatchDto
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
                    MyPredictionId = myPrediction?.Id,
                    MyTeam1Score = myPrediction?.Team1Score,
                    MyTeam2Score = myPrediction?.Team2Score
                });
            }

            return result;
        }

        // Ennustused mängu andmetega (kutsuja annab ette juba kasutajaga filtreeritud ennustused)
        public static async Task<IList<PublicPredictionDto>> PredictionsWithMatch(IUnitOfWork unitOfWork, IList<Prediction> predictions)
        {
            var matchIds = predictions.Select(p => p.MatchId).Distinct().ToList();
            var matches = (await unitOfWork.MatchRepository.GetByIdsAsync(matchIds))
                .ToDictionary(m => m.Id);

            var teamIds = matches.Values.SelectMany(m => new[] { m.Teamt1Id, m.Team2Id }).Distinct().ToList();
            var tournamentIds = matches.Values.Select(m => m.TournamentId).Distinct().ToList();

            var teams = (await unitOfWork.TeamRepository.GetByIdsAsync(teamIds))
                .ToDictionary(t => t.Id);
            var tournaments = (await unitOfWork.TournamentRepository.GetByIdsAsync(tournamentIds))
                .ToDictionary(t => t.Id);

            var result = new List<PublicPredictionDto>();
            foreach (var p in predictions)
            {
                if (!matches.TryGetValue(p.MatchId, out var m) ||
                    !teams.TryGetValue(m.Teamt1Id, out var t1) ||
                    !teams.TryGetValue(m.Team2Id, out var t2) ||
                    !tournaments.TryGetValue(m.TournamentId, out var tr))
                {
                    continue;
                }

                result.Add(new PublicPredictionDto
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
                });
            }

            return result;
        }
    }
}
