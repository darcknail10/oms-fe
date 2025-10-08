using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using OMS_WASM;
using Microsoft.Extensions.DependencyInjection;
using OMS_WASM.Services.APIService;
using OMS_WASM.Services.Login;
using OMS_WASM.Services.Token;
using OMS_WASM.Services.RequestHeader;
using OMS_WASM.Services.Assignment;
using OMS_WASM.Services.CHHFloor;
using OMS_WASM.Services.LocationType;
using OMS_WASM.Services.Notification;
using OMS_WASM.Services.RequestType;
using OMS_WASM.Services.Room;
using OMS_WASM.Services.TransportMode;
using OMS_WASM.Services.OrderlyStaff;
using OMS_WASM.Services;
using OMS_WASM.Services.ProfilePic;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var env = builder.Configuration.GetValue<string>("OMS_BASEAPI");
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(env) });
builder.Services.AddScoped(sp => new SignalRHttpClient { BaseAddress = new Uri(env + "BroadcastHub") });

builder.Services.AddMudServices();
builder.Services.AddScoped<IAPIService, APIService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IRequestHeaderService, RequestHeaderService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<ICHHFloorService, CHHFloorService>();
builder.Services.AddScoped<ILocationTypeService, LocationTypeService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IRequestTypeService, RequestTypeService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ITransportModeService, TransportModeService>();
builder.Services.AddScoped<IOrderlyStaffService, OrderlyStaffService>();
builder.Services.AddScoped<IOfflineCounter, OfflineCounter>();
builder.Services.AddScoped<IProfilePicService, ProfilePicService>();

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<LocalAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<LocalAuthenticationStateProvider>());
builder.Services.AddBlazoredLocalStorage();


await builder.Build().RunAsync();
