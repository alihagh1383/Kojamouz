namespace Micro.Auth.Test

open System
open System.Collections.Generic
open System.Linq
open System.Threading
open System.Threading.Tasks
open Microsoft.Extensions.Hosting
open Microsoft.Extensions.Logging
open System.Net.Http

type Worker(logger: ILogger<Worker>) =
    inherit BackgroundService()

    override _.ExecuteAsync(ct: CancellationToken) =
        task {
            let HC =new HttpClient();
            HC.BaseAddress <- new Uri(Environment.GetEnvironmentVariable("services__micro-auth__http__0"));
            while not ct.IsCancellationRequested do
                logger.LogInformation("Auth running: {Status}", HC.Send(new HttpRequestMessage(HttpMethod.Get, "/")).StatusCode);
                do! Task.Delay(60000)
        }
