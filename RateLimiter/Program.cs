using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// rate limit 
builder.Services.AddRateLimiter(options =>
{
    //// ১. নাম দেওয়া পলিসি (এটি আপনার এরর ফিক্স করবে)
    //options.AddFixedWindowLimiter(policyName: "fixed", opt =>
    //{
    //    opt.PermitLimit = 3;
    //    opt.Window = TimeSpan.FromMinutes(1);
    //    opt.QueueLimit = 0;
    //});

    //// ২. গ্লোবাল লিমিটার (যদি আপনি পুরো অ্যাপে আইপি ভিত্তিক লিমিট চান)
    //options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    //{
    //    var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    //    return RateLimitPartition.GetFixedWindowLimiter(
    //        partitionKey: remoteIp,
    //        factory: partition => new FixedWindowRateLimiterOptions
    //        {
    //            AutoReplenishment = true,
    //            PermitLimit = 10, // গ্লোবাল লিমিট একটু বেশি রাখতে পারেন
    //            Window = TimeSpan.FromMinutes(1)
    //        });
    //});

    options.AddPolicy("fixed", httpContext =>
        //RateLimitPartition.GetFixedWindowLimiter(
        //    // এখানে partitionKey হিসেবে ইউজারের IP অ্যাড্রেস ব্যবহার করা হয়েছে
        //    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        //    factory: partition => new FixedWindowRateLimiterOptions
        //    {
        //        AutoReplenishment = true,
        //        PermitLimit = 3,           // প্রতি আইপি ৩টি রিকোয়েস্ট
        //        Window = TimeSpan.FromMinutes(1),
        //        QueueLimit = 0
        //    }));

        RateLimitPartition.GetSlidingWindowLimiter(
            // IP address ভিত্তিক partition key
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: partition => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 3,                 // শেষ ১ মিনিটে সর্বোচ্চ ৩টি request
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 6,           // ১ মিনিটকে ৬ ভাগে ভাগ করা
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsync("Too many requests.", cancellationToken: token);
    };
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable the rate limiter middleware
app.UseRateLimiter();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
