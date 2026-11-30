using Memoria.Data;
using Memoria.Prime;
using System;
using System.Collections.Generic;

namespace Memoria.Scripts.TranceSeek
{
    /// <summary>
    /// Death
    /// </summary>
    [BattleScript(Id)]
    public sealed class DeathScript : IBattleScript
    {
        public const Int32 Id = 0014;

        private readonly BattleCalculator _v;

        public DeathScript(BattleCalculator v)
        {
            _v = v;
        }

        public void Perform()
        {
            if (_v.Caster.Data.dms_geo_id == 401 && _v.Command.HitRate == 1) // Friendly Feather Circle - Mega Death
            {
                if (FF9StateSystem.EventState.gEventGlobal[1307] == 0) // SetVariable: Variable=gEventGlobal ; Index=1307 ; Value=0
                {
                    _v.Target.RemoveStatus(BattleStatus.AutoLife);
                    if (!TranceSeekAPI.CheckDeathOnZombie(_v))
                        TranceSeekAPI.TryAlterCommandStatuses(_v);
                }
                else
                {
                    Dictionary<String, String> localizedMessage = new Dictionary<String, String>
                    {
                        { "US", "B-Virus!" },
                        { "UK", "B-Virus!" },
                        { "JP", "B-Virus!" },
                        { "ES", "¡B-Virus!" },
                        { "FR", "Virus B !" },
                        { "GR", "B-Virus!" },
                        { "IT", "B-Virus!" },
                    };
                    _v.Target.ResistStatus &= ~BattleStatus.Zombie;
                    btl2d.Btl2dReqSymbolMessage(_v.Target.Data, "[00FF00]", localizedMessage, HUDMessage.MessageStyle.DAMAGE, 5);
                    btl_stat.MakeStatusesPermanent(_v.Target, BattleStatus.Zombie, true);
                }
            }
            else if (!TranceSeekAPI.CheckDeathOnZombie(_v))
            {
                if (!TranceSeekAPI.CheckDeathImmunity(_v))
                {
                    TranceSeekAPI.MagicAccuracy(_v);
                    _v.Target.PenaltyShellHitRate();
                    _v.PenaltyCommandDividedHitRate();
                    if (TranceSeekAPI.TryMagicHit(_v) || _v.Command.HitRate == 255)
                    {
                        TranceSeekAPI.TryAlterCommandStatuses(_v);
                    }
                }
            }
        }
    }
}
