
using AutoMapper;
using IQ.WEB.Entity;
using IQ.WEB.Utility;
using Microsoft.Extensions.Caching.Distributed;
using SqlSugar;
using System.Net.Http;
using System.Text.Json;

namespace IQ.WEB.Servies
{
    public class UserService : IUserService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JwtHelper _jwtHelper;
        private readonly IDistributedCache _distributedCache;
        private readonly IMapper _mapper;
        private readonly ISqlSugarClient _db;

        public UserService(ISqlSugarClient db, 
            IHttpClientFactory httpClientFactory, 
            JwtHelper jwtHelper,
            IDistributedCache distributedCache,
            IMapper mapper)
        {
            _db = db;
            _httpClientFactory = httpClientFactory;
            _jwtHelper = jwtHelper;
            _distributedCache = distributedCache;
            _mapper = mapper;
        }

        private const string APPID = "暂无测试号";
        private const string APPSecret = "暂无测试号";

        private const string AUTH_URL = "https://api.weixin.qq.com/sns/oauth2/access_token";
        private const string USER_INFO_URL = "https://api.weixin.qq.com/sns/userinfo";


        /// <summary>
        /// 获取用户（OpenId和AccessToken）
        /// </summary>
        /// <param name="code"> 微信登录返回的 code </param>
        /// <returns> 用户OpenId和AccessToken </returns>
        /// <exception cref="Exception"></exception>
        public async Task<(string, string)> GetUserAuthorization(string code)
        {

            //通过 code 换取网页授权 access_token 和 openid
            var client = _httpClientFactory.CreateClient();
            var tokenResponse = await client.GetAsync($"{AUTH_URL}?appid={APPID}&secret={APPSecret}&code={code}&grant_type=authorization_code");
            var tokenContent = await tokenResponse.Content.ReadAsStringAsync();

            using var tokenDoc = JsonDocument.Parse(tokenContent);

            if (!tokenDoc.RootElement.TryGetProperty("openid", out var openIdElement))
            {
                throw new Exception("微信授权失败：" + tokenContent);
            }

            string openId = openIdElement.GetString()!;
            string accessToken = tokenDoc.RootElement.GetProperty("access_token").GetString()!;

            return  (openId, accessToken);
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="openId"> 用户唯一标识 </param>
        /// <param name="accessToken"> 用户 access_token </param>
        /// <returns> 用户信息 </returns>
        public async Task<User> GetUserInfo(string openId, string accessToken)
        {
            var client = _httpClientFactory.CreateClient();
            var userResponse = await client.GetAsync($"{USER_INFO_URL}?access_token={accessToken}&openid={openId}&lang=zh_CN");
            var userContent = await userResponse.Content.ReadAsStringAsync();
            using var userDoc = JsonDocument.Parse(userContent);
          

            var wxUser = new User
            {
                OpenId = openId,
                Nickname = userDoc.RootElement.GetProperty("nickname").GetString() ?? "微信用户",
            };

            return wxUser;
        }

        /// <summary>
        /// 微信登录
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<UserDto> ProcessWeChatLogin(string code)
        {
            //1. 获取OpenId和AccessToken
            var (openId, accessToken) = await GetUserAuthorization(code);

            //2.查询数据库用户
            var dbUser = await _db.Queryable<User>().Where(it => it.OpenId == openId).FirstAsync();

            if (dbUser == null)
            {
                //  获取用户信息执行注册、登录逻辑
                var wxUser = await GetUserInfo(openId, accessToken);
                var newUser = await WeChatRegister(wxUser);
                return await WeChatLogin(newUser);
            }
            else
            {
                //执行登录逻辑
                return await WeChatLogin(dbUser);
            }
        }

        public async Task<UserDto> WeChatLogin(User user)
        {
            var userDto = _mapper.Map<UserDto>(user);
            string token = _jwtHelper.CreateToken(user);
            userDto.AccessToken = token;

            string cacheKey = $"UserLogin:{user.Id}";
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(7)
            };

            await _distributedCache.SetStringAsync(cacheKey, JsonSerializer.Serialize(userDto), cacheOptions);

            return userDto;
        }

        public async Task<User> WeChatRegister(User user)
        {
            user.Id = await _db.Insertable(user).ExecuteReturnIdentityAsync();
            return user;
        }


    }
}
