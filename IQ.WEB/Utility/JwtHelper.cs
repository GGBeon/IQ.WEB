using IQ.WEB.Entity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IQ.WEB.Utility
    {
        public class JwtHelper
        {
            private readonly IConfiguration _config;

            public JwtHelper(IConfiguration config)
            {
                _config = config;
            }

            /// <summary>
            /// 根据用户信息生成 Token
            /// </summary>
            public string CreateToken(User user)
            {
                // 1. 定义 Claims (载荷)
                var claims = new[]
                {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim("OpenId", user.OpenId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) 
            };

                // 2. 读取配置并生成 Key
                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:SecretKey"]!));

                // 3. 定义签名证书 (使用 HMAC SHA256 算法)
                var creds = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

                // 4. 构建 Token 描述对象
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["JwtSettings:ExpireMinutes"])),
                    Issuer = _config["JwtSettings:Issuer"],
                    Audience = _config["JwtSettings:Audience"],
                    SigningCredentials = creds
                };

                // 5. 序列化并生成字符串 Token
                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);

                return tokenHandler.WriteToken(token);
            }


        }
    }

