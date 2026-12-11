namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(ApplicationDbContext dbContext,
            IMatchRepository matchRepository,
            IPlayerRepository playerRepository,
            IPredictionRepository predictionRepository,
            IScoreboardRepository scoreboardRepository,
            ITeamRepository teamRepository,
            ITournamentRepository tournamentRepository,
            IUserRepository userRepository)
        {
            _dbContext = dbContext;
            MatchRepository = matchRepository;
            PlayerRepository = playerRepository;
            PredictionRepository = predictionRepository;
            ScoreboardRepository = scoreboardRepository;
            TeamRepository = teamRepository;
            TournamentRepository = tournamentRepository;
            UserRepository = userRepository;
        }

        public IMatchRepository MatchRepository { get; }
        public IPlayerRepository PlayerRepository { get; }
        public IPredictionRepository PredictionRepository { get; }
        public IScoreboardRepository ScoreboardRepository { get; }
        public ITeamRepository TeamRepository { get; }
        public ITournamentRepository TournamentRepository { get; }
        public IUserRepository UserRepository { get; }

        public void BeginTransaction()
        {
            _dbContext.Database.BeginTransaction();
        }

        public void Commit()
        {
            _dbContext.SaveChanges();
            _dbContext.Database.CommitTransaction();
        }

        public void Rollback()
        {
            if (_dbContext.Database.CurrentTransaction != null)
            {
                _dbContext.Database.RollbackTransaction();
            }
        }
    }
}
