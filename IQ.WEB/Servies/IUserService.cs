using IQ.WEB.Entity;

namespace IQ.WEB.Servies
{
    public interface IUserService
    {
        Task<(string , string )> GetUserAuthorization(string code);

        Task<User> GetUserInfo(string accessToken, string openId);

        Task<UserDto> ProcessWeChatLogin(string code);

        Task<UserDto> WeChatLogin(User user);

        Task<User> WeChatRegister(User user);



    }
}
