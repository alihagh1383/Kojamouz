using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.Data.Bill.Db;
using Mono.Events.ShoppingCard;
using Mono.Share.Kafka;
using MrX.Web.Extension;
using Newtonsoft.Json;
using System.Threading.Tasks;
using static MongoDB.Driver.WriteConcern;

namespace Mono.Controllers.Bill.V1
{
    [Route("api/Bill/v1/[controller]")]
    [ApiController]
    public class Zarinpal(BillDbContext billDbContext, IConfiguration configuration, EventBus bus, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK, Description = "Ok ( PayUrl )")]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable, Description = "Zarinpal Error")]
        [EndpointSummary(nameof(AddAmount))]
        public async Task<IActionResult> AddAmount(ulong amount)
        {
            var userid = Guid.Parse(User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)!.Value);
            var wallet = billDbContext.Bill_Wallets.First(p => p.UserId == userid);
            var zarinurl = configuration["ZarinpalUrl"];
            var ru = zarinurl + "pg/v4/payment/request.json";
            HttpClient client = new HttpClient();
            var req = new HttpRequestMessage(HttpMethod.Post, ru);
            var reqc = new
            {
                merchant_id = configuration["ZarinpalId"],
                amount = amount,
                description = wallet.Id.ToString(),
                callback_url = Request.Scheme + "://" + Request.Host + "/api/Bill/v1/" + nameof(Zarinpal) + "/Verify",
            }.ToJson();
            req.Content = new StringContent(reqc, mediaType: new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"));
            var r = client.Send(req);
            var con = await r.Content.ReadAsStringAsync();
            var call = JsonConvert.DeserializeAnonymousType(con, new { data = new { code = 0, authority = "", fee = 0 } });
            if (call is not { data.code: 100 }) return Problem("From Zarinpal", statusCode: StatusCodes.Status503ServiceUnavailable);
            var bill = billDbContext.Bill_ExternalPayments.Add(new Data.Bill.ExternalPaymentModel
            {
                WalletId = wallet.Id,
                IsPayed = false,
                Amount = amount,
                Fee = call.data.fee,
                Authority = call.data.authority,
                Description = wallet.Id.ToString(),
                Id = Guid.CreateVersion7(),
                PayUrl = zarinurl + "pg/StartPay/" + call.data.authority,
                IsPaying = true,
            }).Entity;
            billDbContext.SaveChanges();
            return Ok(bill.PayUrl);
        }
        [HttpGet("Verify")]
        [Scalar.AspNetCore.ExcludeFromApiReference]
        public async Task<IActionResult> Verify(string Authority, string Status)
        {
            var bill = billDbContext.Bill_ExternalPayments.First(p => p.Authority == Authority);
            if (Status != "OK")
            {
                bill.IsPayed = false;
                bill.IsPaying = false;
                billDbContext.Bill_ExternalPayments.Update(bill);
                billDbContext.SaveChanges();
                return Ok("خطا");
            }
            var zarinurl = configuration["ZarinpalUrl"];
            var ru = zarinurl + "pg/v4/payment/verify.json";
            HttpClient client = new HttpClient();
            var req = new HttpRequestMessage(HttpMethod.Post, ru);
            var reqc = new
            {
                merchant_id = configuration["ZarinpalId"],
                amount = bill.Amount,
                authority = Authority,
            }.ToJson();
            req.Content = new StringContent(reqc, mediaType: new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"));
            var r = client.Send(req);
            var con = await r.Content.ReadAsStringAsync();
            var call = JsonConvert.DeserializeAnonymousType(con, new { data = new { code = 0, card_hash = "", card_pan = "", ref_id = (long)0 } });
            if (call is not { data.code: 100  }) return Ok("تراکنش قبلا تایید شده یا خطایی رخ دادخ است درصورت افزوده نشدن موجودی تا دقایقی دیگر با پشتیبانی تماس بگیرید");
            bill.CardPan = call.data.card_pan;
            bill.CardHash = call.data.card_hash;
            bill.RefId = call.data.ref_id;
            bill.IsPayed = true;
            bill.IsPaying = false;
            billDbContext.Bill_ExternalPayments.Update(bill);
            billDbContext.SaveChanges();
            bus.AddEvent(mapper.Map<Events.Wallet.SubmitExternalPayment>(bill));
            return Ok(bill);
        }

    }
}
