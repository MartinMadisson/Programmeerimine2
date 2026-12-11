namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        IMatchRepository MatchRepository { get; }
        IPlayerRepository PlayerRepository { get; }
        IPredictionRepository PredictionRepository { get; }
        IScoreboardRepository ScoreboardRepository { get; }
        ITeamRepository TeamRepository { get; }
        ITournamentRepository TournamentRepository { get; }
        IUserRepository UserRepository { get; }

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}
