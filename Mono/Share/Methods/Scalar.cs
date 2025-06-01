using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Scalar.AspNetCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Share.Methods
{
    public static class Scalar
    {

        public static void MapScaler(this WebApplication app)
        {
            app.MapScalarApiReference(p =>
            {
                p.DefaultHttpClient = new(ScalarTarget.Node, ScalarClient.Fetch);
                p.DarkMode = true;
                p.Theme = ScalarTheme.BluePlanet;
            });
        }
    }
}
