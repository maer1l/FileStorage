using StackExchange.Redis;
using System.Security.Claims;

namespace FileStorage.Services
{
    internal sealed class TokenService : IToken
    {
        private readonly IDatabase _database;

        public TokenService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        public async Task<bool> Exists(IEnumerable<Claim> claims)
        {
            return await _database.KeyExistsAsync(claims.First(c => c.Type == "jti").Value);
        }

        public async Task<bool> Exists(string guid)
        {
            return await _database.KeyExistsAsync(guid);
        }

        //public async Task<string> generateJTI()
        //{
        //    string guid = Guid.NewGuid().ToString();
        //    if(await _database.KeyExistsAsync(guid))
        //    {
        //        guid = await generateJTI();
        //    }

        //    return guid;
        //}

        public async Task<string> generateJTI()
        {
            string guid = Guid.NewGuid().ToString();
            while (await _database.KeyExistsAsync(guid))
            {
                guid = Guid.NewGuid().ToString();
            }

            return guid;
        }

        public async Task AddToBlackList(IEnumerable<Claim> claims)
        {
            if (!claims.Any(c => c.Type == "exp") || !claims.Any(c => c.Type == "jti"))
                return;

            if(long.TryParse(claims.First(c => c.Type == "exp").Value, out long time)){
                TimeSpan lifetime = DateTimeOffset.FromUnixTimeSeconds(time) - DateTimeOffset.UtcNow;
                if (lifetime > TimeSpan.Zero)
                    await _database.StringSetAsync(claims.First(c => c.Type == "jti").Value, "", lifetime);
            }
        }
    }
}
