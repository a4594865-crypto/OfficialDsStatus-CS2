using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;

namespace OfficialDSStatus;

public class OfficialDSStatus : BasePlugin
{
    public override string ModuleName => "OfficialDSStatus";
    public override string ModuleAuthor => "E!N (Fixed by Optimized)";
    public override string ModuleVersion => "v1.3_Fix";

    private CCSGameRulesProxy? _gameRulesProxy;

    public override void Load(bool hotReload)
    {
        RegisterListener<Listeners.OnMapStart>(OnMapStart);

        if (hotReload)
        {
            Server.NextFrame(EnsureValveDS);
        }
    }

    private void OnMapStart(string mapName)
    {
        _gameRulesProxy = null;
        Server.NextFrame(EnsureValveDS);
    }

    [GameEventHandler]
    public HookResult OnRoundStart(EventRoundStart @event, GameEventInfo info)
    {
        EnsureValveDS();
        return HookResult.Continue;
    }

    private void EnsureValveDS()
    {
        if (_gameRulesProxy == null || !_gameRulesProxy.IsValid)
        {
            _gameRulesProxy = null;
            foreach (var entity in Utilities.FindAllEntitiesByDesignerName<CCSGameRulesProxy>("cs_gamerules"))
            {
                if (entity != null && entity.IsValid)
                {
                    _gameRulesProxy = entity;
                    break;
                }
            }
        }

        var rules = _gameRulesProxy?.GameRules;
        if (rules == null || rules.IsValveDS)
            return;

        rules.IsValveDS = true;
        Utilities.SetStateChanged(_gameRulesProxy!, "CCSGameRulesProxy", "m_pGameRules");
    }
}
