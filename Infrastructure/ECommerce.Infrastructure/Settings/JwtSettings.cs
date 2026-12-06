using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Settings
{
    public class JwtSettings
    {
        public string SecretKey { get; set; }
        public string Issuer { get; set; }
        public string Audince { get; set; }
        public int ExpirationMinutes { get; set; }
    }
}
