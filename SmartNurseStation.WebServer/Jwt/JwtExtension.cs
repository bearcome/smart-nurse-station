using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SmartNurseStation.Constant;

namespace SmartNurseStation.WebServer.Jwt;

public static class JwtExtension
{

    public static IServiceCollection AddJWTService(this IServiceCollection services, IConfiguration configuration)
    {
        //注册服务
        var jwtTokenValidator = new JwtTokenValidator();
        services.AddSingleton(jwtTokenValidator);
        var jwtSetting = new JwtSetting();
        configuration.Bind(Constants.JWTConfigKey, jwtSetting);


        //services.AddSingleton(jwtTokenValidator);
        services.AddSingleton(jwtSetting);


        var tokenValidationParameters = new TokenValidationParameters
        {
            //Token颁发机构
            ValidIssuer = jwtSetting.JwtIssuer,
            //颁发给谁
            ValidAudience = jwtSetting.JwtAudience,
            //这里的key要进行加密，需要引用Microsoft.IdentityModel.Tokens
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting.JwtSecretKey)),
            ValidateIssuerSigningKey = true,//是否验证SecurityKey
                                            //是否验证Token有效期，使用当前时间与Token的Claims中的NotBefore和Expires对比
#warning 不验证过期？  自动续期？
            ValidateLifetime = true,
            ////允许的服务器时间偏移量  default 300s
            //ClockSkew = TimeSpan.FromMinutes()
        };

        services.AddAuthentication(opt =>
        {
            opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(builder =>
        {
            //主要是jwt  token参数设置
            builder.TokenValidationParameters = tokenValidationParameters;
            builder.SecurityTokenValidators.Clear();
            builder.SecurityTokenValidators.Add(jwtTokenValidator);
            builder.Events = new JwtBearerEvent();
            builder.IncludeErrorDetails = true;
        });
        return services;
    }
}