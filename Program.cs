using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;
using System;
using static PlayerList;

namespace PlayerBadge_Labapi
{

    internal class PlayerBadge_Labapi : Plugin
    {
        public override string Name { get; } = "PlayerBadge_Labapi";

        public override string Description { get; } = "Grass的Labapi版本的自定义称号系统";

        public override string Author { get; } = "liu_bili_Grass";

        public override Version Version { get; } = new Version(1, 0, 0, 0);

        public override Version RequiredApiVersion { get; } = new Version(LabApiProperties.CompiledVersion);

        private bool _hasIncorrectSettings = false;
        public BadgeManager BadgeManager { get; private set; }

        public Config config;

        public static PlayerBadge_Labapi Instance { get; private set; }
        public override void Enable()
        {
            Instance = this;

            if (config == null)
            {
                Logger.Warn("Config 未加载，正在调用 LoadConfigs...");
                LoadConfigs();
            }

            if (BadgeManager == null)
                BadgeManager = new BadgeManager();

            Logger.Info("当前配置文件如下");
            Logger.Info("Debug:" + config.Debug);
            Logger.Info("路径:" + config.ConfigFilePath);

            PlayerEvents.Joined += OnJoined;
            PlayerEvents.Left += OnPlayerLeft;
            ServerEvents.WaitingForPlayers += OnWaitingForPlayers;
        }

        #region 三个事件
        private void OnWaitingForPlayers()
        {
            try
            {
                if (Instance.config.Debug)
                {
                    Logger.Debug("回合重启，正在重新加载称号配置...");
                }

                Instance.BadgeManager.LoadBadges();
            }
            catch (System.Exception ex)
            {
                Logger.Error($"处理回合重启事件时发生错误: {ex.Message}");
            }
        }

        private void OnPlayerLeft(PlayerLeftEventArgs ev)
        {
            try
            {
                if (ev.Player == null)
                    return;

                PlayerBadge_Labapi.Instance.BadgeManager?.RemoveRainbowPlayer(ev.Player);

                if (PlayerBadge_Labapi.Instance.config.Debug)
                {
                    Logger.Debug($"玩家 {ev.Player.Nickname} 已离开，已清理相关数据");
                }
            }
            catch (System.Exception ex)
            {
                Logger.Error($"处理玩家离开事件时发生错误: {ex.Message}");
            }
        }

        private static void OnJoined(PlayerJoinedEventArgs ev)
        {
            try
            {
                if (ev == null)
                    return;


                if (PlayerBadge_Labapi.Instance.config.Debug)
                {
                    Logger.Debug($"玩家 {ev.Player.Nickname} ({ev.Player.UserId}) 已验证，正在检查称号配置...");
                }

                PlayerBadge_Labapi.Instance.BadgeManager.ApplyBadgeToPlayer(ev.Player);
            }
            catch (System.Exception ex)
            {
                Logger.Error($"处理玩家验证事件时发生错误: {ex.Message}");
            }
        }

        public override void Disable()
        {
            PlayerEvents.Joined -= OnJoined;
            PlayerEvents.Left -= OnPlayerLeft;
            ServerEvents.WaitingForPlayers -= OnWaitingForPlayers;
        }
        #endregion

        public override void LoadConfigs()
        {
            base.LoadConfigs();
            // LevelingConfig is a serializable class.
            // This will read the LevelingConfig configuration from the lvls.yml file
            // In case the file doesn't exist, it will be created with its default values
            
                _hasIncorrectSettings = !this.TryLoadConfig("badge", out config);
            if (config.ConfigFilePath == null)
            {
                //BadgeManager.CreateExampleConfigFile("badgefile.txt");
                Logger.Info("请填写配置文件");
            }
                
            
            
        }
    }
}