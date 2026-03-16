using AutoMapper;
using IQ.WEB.Entity;

namespace IQ.WEB.Profiles
{
    public class UserProfile: Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>()
             .ForMember(dest => dest.AccessToken, opt => opt.Ignore());
        }
    }
}
