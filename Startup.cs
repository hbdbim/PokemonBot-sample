using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PokemonBot_sample.Handlers;
using PokemonBot_sample.Services;

namespace PokemonBot_sample
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            // Register services
            services.AddSingleton<WppConnectService>();
            services.AddSingleton<PokemonService>();
            services.AddSingleton<PlayerService>();
            services.AddSingleton<CooldownService>();
            services.AddSingleton<BattleService>();
            services.AddSingleton<TypeChartService>();
            services.AddSingleton<ImageService>();
            services.AddSingleton<GroupSettingsService>();
            services.AddSingleton<RankService>();
            services.AddSingleton<ItemService>();
            services.AddSingleton<CardService>();
            services.AddSingleton<CommandService>();

            // Register background services
            services.AddHostedService<BackgroundSpawnService>();

            // Register command handlers
            services.AddTransient<PokedexHandler>();
            services.AddTransient<StartJourneyHandler>();
            services.AddTransient<ProfileHandler>();
            services.AddTransient<WalletHandler>();
            services.AddTransient<PcHandler>();
            services.AddTransient<SwapHandler>();
            services.AddTransient<TpcHandler>();
            services.AddTransient<TprHandler>();
            services.AddTransient<SpawnPokemonHandler>();
            services.AddTransient<BattleCommandHandler>();
            services.AddTransient<ChallengeHandler>();
            services.AddTransient<LearnHandler>();
            services.AddTransient<AutoSpawnHandler>();
            services.AddTransient<MartHandler>();
            services.AddTransient<BagHandler>();
            services.AddTransient<SlotHandler>();
            services.AddTransient<HelpHandler>();
            services.AddTransient<AdminHandler>();
            services.AddTransient<SpawnCardHandler>();
            services.AddTransient<CollectionHandler>();
            services.AddTransient<DeckHandler>();
            services.AddTransient<SpawnPackHandler>();
            services.AddTransient<SwapCardHandler>();
            services.AddTransient<GroupManagementHandler>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            // Start WppConnect session and register commands
            var serviceProvider = app.ApplicationServices;
            var wppConnectService = serviceProvider.GetService<WppConnectService>();
            wppConnectService.StartSession().Wait();

            var commandService = serviceProvider.GetService<CommandService>();
            commandService.RegisterCommandHandler<PokedexHandler>("pokedex");
            commandService.RegisterCommandHandler<PokedexHandler>("pd");
            commandService.RegisterCommandHandler<StartJourneyHandler>("start-journey");
            commandService.RegisterCommandHandler<ProfileHandler>("p");
            commandService.RegisterCommandHandler<ProfileHandler>("profile");
            commandService.RegisterCommandHandler<WalletHandler>("wallet");
            commandService.RegisterCommandHandler<WalletHandler>("bal");
            commandService.RegisterCommandHandler<PcHandler>("pc");
            commandService.RegisterCommandHandler<SwapHandler>("swap");
            commandService.RegisterCommandHandler<TpcHandler>("tpc");
            commandService.RegisterCommandHandler<TprHandler>("tpr");
            commandService.RegisterCommandHandler<SpawnPokemonHandler>("spawnpokemon");
            commandService.RegisterCommandHandler<BattleCommandHandler>("b");
            commandService.RegisterCommandHandler<BattleCommandHandler>("battle");
            commandService.RegisterCommandHandler<ChallengeHandler>("challenge");
            commandService.RegisterCommandHandler<ChallengeHandler>("ch");
            commandService.RegisterCommandHandler<LearnHandler>("learn");
            commandService.RegisterCommandHandler<AutoSpawnHandler>("autospawn");
            commandService.RegisterCommandHandler<MartHandler>("mart");
            commandService.RegisterCommandHandler<BagHandler>("bag");
            commandService.RegisterCommandHandler<SlotHandler>("slot");
            commandService.RegisterCommandHandler<HelpHandler>("help");
            commandService.RegisterCommandHandler<HelpHandler>("menu");
            commandService.RegisterCommandHandler<AdminHandler>("admin");
            commandService.RegisterCommandHandler<SpawnCardHandler>("spawncard");
            commandService.RegisterCommandHandler<CollectionHandler>("coll");
            commandService.RegisterCommandHandler<DeckHandler>("deck");
            commandService.RegisterCommandHandler<SpawnPackHandler>("spawnpack");
            commandService.RegisterCommandHandler<SwapCardHandler>("swapcard");
            commandService.RegisterCommandHandler<GroupManagementHandler>("group");
        }
    }
}
