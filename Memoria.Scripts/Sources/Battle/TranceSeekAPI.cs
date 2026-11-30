using FF9;
using Memoria.Assets;
using Memoria.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using static Memoria.Scripts.TranceSeek.TranceSeekBattleDictionary;
using static Memoria.Scripts.TranceSeek.TranceSeekCharacterMechanic;

namespace Memoria.Scripts.TranceSeek
{
    public static class TranceSeekAPI
    {
        public static Boolean EEM_Enabled = Configuration.Mod.FolderNames.Contains("ExtraEquipmentMenu");
        public static Boolean OneTriggerHitRateBonus = false;

        public static Boolean EliteMonster(BTL_DATA Monster)
        {
            return btl_util.CheckEnemyCategory(Monster, TranceSeekEnemyCategory.Elite);
        }

        public static Boolean CanOverloadTrance(BTL_DATA Monster)
        {
            if (Monster.bi.player != 0)
                return false;

            return (btl_util.getEnemyPtr(Monster).info.flags & 16) == 0; // Unused (5)
        }

        public static void WeaponPhysicalParams(CalcAttackBonus bonus, BattleCalculator v)
        {
            Int32 baseDamage = Comn.random16() % (1 + (v.Caster.Level + v.Caster.Strength >> 3));
            v.Context.AttackPower = v.Caster.GetWeaponPower(v.Command);
            v.Target.SetPhysicalDefense();
            CheckHealerSA(v);

            switch (bonus)
            {
                case CalcAttackBonus.Simple:
                    v.Context.Attack = v.Caster.Strength + baseDamage;
                    break;
                case CalcAttackBonus.WillPower:
                    v.Context.Attack = (v.Caster.Strength + v.Caster.Will >> 1) + baseDamage;
                    break;
                case CalcAttackBonus.Dexterity:
                    v.Context.Attack = (v.Caster.Strength + v.Caster.Dexterity >> 1) + baseDamage;
                    break;
                case CalcAttackBonus.Magic:
                    v.Context.Attack = (v.Caster.Strength + v.Caster.Magic) + baseDamage;
                    break;
                case CalcAttackBonus.Random:
                {
                    if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Sharpening)) // SA Sharpening
                    {
                        if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Sharpening_Boosted)) // SA Sharpening +
                            v.Context.Attack = v.Caster.Strength + baseDamage;
                        else
                            v.Context.Attack = UnityEngine.Random.Range(v.Caster.Strength / 2, v.Caster.Strength) + baseDamage;
                    }
                    else
                    {
                        v.Context.Attack = Comn.random16() % v.Caster.Strength + baseDamage;
                    }
                    break;
                }
                case CalcAttackBonus.Level:
                    v.Context.AttackPower += v.Caster.Data.level;
                    v.Context.Attack = v.Caster.Strength + baseDamage;
                    break;
            }
        }

        public static void TryCriticalHit(this BattleCalculator v, int BonusCrit = 0)
        {
            var Caster_TSVar = v.CasterState();

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Archmage_Boosted)) // Archimage+ (10% crit en bonus)
                BonusCrit += 10;

            BonusCrit += Caster_TSVar.Zidane.Critical + TranceSeekRegularItem.BonusCriticalFromWeapon(v.Caster.Weapon);
            Int32 quarterWill = Math.Max(1 , (v.Caster.Data.elem.wpr) >> 2);
            if ((((Comn.random16() % quarterWill) + v.Caster.Data.critical_rate_deal_bonus + v.Target.Data.critical_rate_receive_resistance + BonusCrit) > Comn.random16() % 100) || v.Caster.IsUnderAnyStatus(TranceSeekStatus.PerfectCrit) || v.Caster.IsUnderAnyStatus(TranceSeekStatus.PerfectCrit))
            {
                if (v.Caster.IsUnderAnyStatus(TranceSeekStatus.PerfectCrit)) // Perfect Crit
                    btl_stat.AlterStatus(v.Caster, TranceSeekStatusId.PerfectCrit, parameters: "-1");
                else
                    Caster_TSVar.Zidane.Critical = 0;
                v.Context.Attack *= 2;
                v.Target.HpDamage *= 2;
                v.Target.MpDamage *= 2;
                v.Target.Flags |= CalcFlag.Critical;
            }
            else if (v.Caster.PlayerIndex == CharacterId.Zidane && !TranceSeekRegularItem.DaggerWeapon(v.Caster) && v.Command.AbilityId == BattleAbilityId.Attack)
            {
                Caster_TSVar.Zidane.Critical += 2;
                btl2d.Btl2dReqSymbolMessage(v.Caster.Data, "[FFFF00]", TranceSeekMessages.MessageZidaneCritical, HUDMessage.MessageStyle.DAMAGE, 15);
            }
        }
        public static void IpsenCastleMalus(this BattleCalculator v)
        {
            if (!FF9StateSystem.Battle.FF9Battle.btl_scene.Info.ReverseAttack || !v.Caster.IsPlayer)
                return;

            v.Context.AttackPower = 60 - v.Context.AttackPower;
            if (v.Context.AttackPower < 1)
                v.Context.AttackPower = 1;
        }

        public static Boolean TryKillFrozen(this BattleCalculator v)
        {
            if (!v.Target.IsUnderAnyStatus(BattleStatus.Freeze) || v.Target.IsUnderAnyStatus(BattleStatus.Petrify))
                return false;
            if (v.Target.IsUnderAnyStatus(BattleStatus.EasyKill) && !EliteMonster(v.Target.Data))
                return false;
            if (!v.Target.IsPlayer && v.Target.AbsorbElementEx.Contains(ElementToken.Cold) || v.Target.Accessory == TranceSeekRegularItem.LunarCrown)
            {
                v.TargetState().FreezeAltEffect = true;
                return false;
            }

            BattleVoice.TriggerOnStatusChange(v.Target.Data, BattleVoice.BattleMoment.Used, BattleStatusId.Freeze);
            btl_cmd.KillSpecificCommand(v.Target.Data, BattleCommandId.SysStone);
            v.Target.Kill();
            UIManager.Battle.SetBattleFollowMessage(BattleMesages.ImpactCrushes);
            return true;
        }

        public static Boolean TryPhysicalHit(this BattleCalculator v)
        {
            var Caster_TSVar = v.CasterState();
            var Target_TSVar = v.TargetState();

            if (Caster_TSVar.Monster.NoDodge)
            {
                Caster_TSVar.Monster.NoDodge = false;
                return true;
            }
            if (v.Target.Data != v.Caster.Data) {
                foreach (BattleUnit unit in FF9StateSystem.Battle.FF9Battle.EnumerateBattleUnits())
                {
                    if (v.Target.Row != unit.Row && unit.IsUnderAnyStatus(BattleStatus.Death) && (unit.Position == v.Target.Position + 1 || unit.Position == v.Target.Position - 1) && v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Instinct) && Target_TSVar.SpecialSA.Instinct > 0) // Instinct
                    {
                        if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Instinct_Boosted)) // Instinct+
                            Target_TSVar.SpecialSA.Instinct--;
                        else
                            Target_TSVar.SpecialSA.Instinct = 0;

                        v.Context.HitRate = 0;
                        btl2d.Btl2dReqSymbolMessage(v.Target.Data, "[FDEE00]", TranceSeekMessages.MessageInstinct, HUDMessage.MessageStyle.DAMAGE, 10);
                    }
                }
            }

            if (Caster_TSVar.Beatrix.Braver == 2) // Héroïsme de Beatrix => [TODO] Change to Context.Evade ?
                v.Context.HitRate += 25;

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Fencing) && v.Command.Id == BattleCommandId.Attack) // SA Fencing
                v.Context.Evade = Math.Min(0, v.Context.Evade - (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Fencing_Boosted) ? v.Context.Evade / 4 : v.Context.Evade / 8));

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Gorilla) && v.Caster.PlayerIndex == CharacterId.Zidane) // SA Gorilla
                v.Context.HitRate += Caster_TSVar.Zidane.Critical;

            if (v.Target.PlayerIndex == CharacterId.Zidane)
                v.Context.Evade += Caster_TSVar.Zidane.Dodge;

            if (v.Caster.IsUnderAnyStatus(BattleStatus.Blind))
                v.Context.HitRate /= v.Caster.IsUnderAnyStatus(BattleStatus.EasyKill) ? (4 / 3) : 2;

            if (v.Caster.IsUnderAnyStatus(BattleStatus.Trance | BattleStatus.Vanish) || v.Target.IsUnderAnyStatus(BattleStatusConst.PenaltyEvade))
                v.Context.Evade = 0;

            if (v.Target.HasSupportAbilityByIndex(SupportAbility.AutoFloat) && v.Target.IsUnderAnyStatus(BattleStatus.Float)) // Light Step
                v.Context.Evade += v.Context.Evade / (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.LightStep_Boosted) ? 2 : 4);

            if (v.Target.IsUnderAnyStatus(BattleStatus.Defend))
            {
                if (v.Target.HasSupportAbilityByIndex(SupportAbility.AutoFloat)) // Light Step
                    v.Context.Evade /= v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.LightStep_Boosted) ? 1 : 2;
                else
                    v.Context.Evade = 0;
            }

            v.Target.PenaltyBanishHitRate();

            if (v.Target.IsUnderAnyStatus(TranceSeekStatus.PerfectDodge) && !v.Caster.HasSupportAbility(SupportAbility1.Healer)) // Perfect Dodge
            {
                v.Context.Flags |= BattleCalcFlags.Miss | BattleCalcFlags.Dodge;
                btl_stat.AlterStatus(v.Target, TranceSeekStatusId.PerfectDodge, parameters: "Remove");
                //if (v.Target.IsUnderAnyStatus(TranceSeekCustomStatus.PerfectDodge)) // Didn't work when Stack > 1.... ?
                //    btl2d.Btl2dReqSymbolMessage(v.Target.Data, "[FFFFFF]", Localization.Get("Miss"), HUDMessage.MessageStyle.DAMAGE, 0);

                return false;
            }

            foreach (SupportingAbilityFeature saFeature in ff9abil.GetEnabledSA(v.Caster.Data.saExtended))
                saFeature.TriggerOnAbility(v, "HitRateSetup", false);
            foreach (SupportingAbilityFeature saFeature in ff9abil.GetEnabledSA(v.Target.Data.saExtended))
                saFeature.TriggerOnAbility(v, "HitRateSetup", true);

            TranceSeekCharacterMechanic.GarnetGemMechanic(v, GarnetGemMechanic_Type.BoostPhysicalEvade);
            int CasterWeaponShape = ff9item._FF9Item_Data[v.Caster.Weapon].shape;

            if (CasterWeaponShape == 42) // Heavy Spear
                v.Context.HitRate /= 2;
            else if (CasterWeaponShape == 63 || CasterWeaponShape == 118) // Boomerang weapons
            {
                v.Context.HitRate += (v.Context.HitRate) / 2;
                v.Context.Evade /= 4;
                v.Command.IsShortRange = false;
                if (v.Target.IsLevitate)
                    v.Context.DamageModifierCount++;
            }

            if ((v.Caster.HasSupportAbility(SupportAbility1.Healer) || v.Caster.IsHealingRod) && v.Target.IsPlayer) // SA Healer never miss on Player.
                v.Context.Evade = 0;

            if ((v.Context.HitRate <= Comn.random16() % 100) || v.Target.IsUnderAnyStatus(BattleStatus.Vanish))
            {
                v.Context.Flags |= BattleCalcFlags.Miss;
                return false;
            }

            if ((v.Target.IsUnderAnyStatus(TranceSeekStatus.Bulwark) && !v.Caster.HasSupportAbility(SupportAbility1.Healer))) // Bulwark
            {
                v.Target.RemoveStatus(TranceSeekStatus.Bulwark);
                v.Context.Flags |= BattleCalcFlags.Guard;
                return false;
            }
            if ((v.Target.Data == v.Caster.Data || (v.Context.Evade + (v.Target.PlayerIndex == CharacterId.Zidane ? Target_TSVar.Zidane.Dodge : 0)) <= Comn.random16() % 100 || v.Context.Evade == 0))
            {
                if (v.Target.PlayerIndex == CharacterId.Zidane && v.Target.Data != v.Caster.Data && TranceSeekRegularItem.DaggerWeapon(v.Target) && !v.Target.IsUnderAnyStatus(BattleStatusConst.BattleEndFull) && !v.Caster.HasSupportAbility(SupportAbility1.Healer))
                {
                    Target_TSVar.Zidane.Dodge += 5;
                    btl2d.Btl2dReqSymbolMessage(v.Target.Data, "[FFFF00]", TranceSeekMessages.MessageZidaneDodge, HUDMessage.MessageStyle.DAMAGE, 20);
                }
                return true;
            }
            if (v.Target.PlayerIndex == CharacterId.Zidane)
                Target_TSVar.Zidane.Dodge = 0;

            v.Context.Flags |= BattleCalcFlags.Miss;

            if (!v.Target.IsCovering)
                v.Context.Flags |= BattleCalcFlags.Dodge;

            return false;
        }

        public static Boolean TryMagicHit(this BattleCalculator v)
        {
            ViviFocus(v);

            foreach (SupportingAbilityFeature saFeature in ff9abil.GetEnabledSA(v.Caster))
                saFeature.TriggerOnAbility(v, "HitRateSetup", false);
            foreach (SupportingAbilityFeature saFeature in ff9abil.GetEnabledSA(v.Target))
                saFeature.TriggerOnAbility(v, "HitRateSetup", true);

            AlterHitRateForStatus(v, out Boolean DeathMark);

            if (DeathMark)
                return true;

            if (CheckInvincible(v) || v.Context.HitRate <= Comn.random16() % 100)
            {
                v.Context.Flags |= BattleCalcFlags.Miss;
                SPS_GuardStatus(v);
                return false;
            }

            if (v.Context.Evade > Comn.random16() % 100)
            {
                v.Context.Flags |= BattleCalcFlags.Miss;
                SPS_GuardStatus(v);
                return false;
            }

            return true;
        }

        public static Boolean TryMagicHitWithoutBattleCalcFlag(this BattleCalculator v)
        {
            ViviFocus(v);

            foreach (SupportingAbilityFeature saFeature in ff9abil.GetEnabledSA(v.Caster))
                saFeature.TriggerOnAbility(v, "HitRateSetup", false);
            foreach (SupportingAbilityFeature saFeature in ff9abil.GetEnabledSA(v.Target))
                saFeature.TriggerOnAbility(v, "HitRateSetup", true);

            AlterHitRateForStatus(v, out Boolean DeathMark);

            if (DeathMark)
                return true;

            if (CheckInvincible(v) || v.Context.HitRate <= Comn.random16() % 100)
            {
                SPS_GuardStatus(v);
                return false;
            }

            if (v.Context.Evade > Comn.random16() % 100)
            {
                SPS_GuardStatus(v);
                return false;
            }

            return true;
        }

        public static void TryAlterMagicStatuses(this BattleCalculator v)
        {
            if (v.Command.AbilityStatus == 0)
                return;

            ViviFocus(v);

            foreach (SupportingAbilityFeature saFeature in ff9abil.GetEnabledSA(v.Caster))
                saFeature.TriggerOnAbility(v, "HitRateSetup", false);
            foreach (SupportingAbilityFeature saFeature in ff9abil.GetEnabledSA(v.Target))
                saFeature.TriggerOnAbility(v, "HitRateSetup", true);

            AlterHitRateForStatus(v, out Boolean DeathMark);

            if (!CheckInvincible(v) && (DeathMark || v.Context.HitRate > Comn.random16() % 100))
            {
                v.Target.TryAlterStatuses(v.Command.AbilityStatus, false, v.Caster);
                AlterStatusDurationFromSA(v, v.Command.AbilityStatus);
            }

            SPS_GuardStatus(v);
        }

        public static void AlterHitRateForStatus(this BattleCalculator v, out Boolean DeathMark)
        {
            DeathMark = false;
            if (OneTriggerHitRateBonus)
                return;

            var Target_TSVar = v.TargetState();

            if (Target_TSVar.Monster.MarkOfDeath && Target_TSVar.Monster.MarkOfDeath_SHP != null && v.Caster.Data != v.Target.Data)
            {
                v.Context.Evade = 0;
                v.Context.HitRate = 255;
                DeathMark = true;
            }
            else
            {
                if (Target_TSVar.Monster.TroubleOnBoss)
                    v.Context.HitRate += 10;

                TranceSeekCharacterMechanic.GarnetGemMechanic(v, GarnetGemMechanic_Type.BoostMagicalEvade);
                ReduceAccuracyEliteMonsters(v);
            }

            OneTriggerHitRateBonus = true;
        }

        public static void TargetPhysicalPenaltyAndBonusAttack(this BattleCalculator v)
        {
            if (CheckInvincible(v)) return;

            var Caster_TSVar = v.CasterState();
            var Target_TSVar = v.TargetState();
            TranceSeekBattleDictionary.TypeAttack |= 1;

            if (v.Target.IsUnderAnyStatus(BattleStatus.Defend))
            {
                TranceSeekCharacterMechanic.TriggerSteinerPassive(v);
                v.Context.Attack /= 2;
                SoundLib.PlaySoundEffect(356); //se050010
            }

            if (v.Target.PlayerIndex == CharacterId.Steiner && v.Target.IsUnderAnyStatus(BattleStatus.Trance)) // Steiner Trance => 25% reduce physical damage
                --v.Context.DamageModifierCount;
            if (v.Target.IsUnderAnyStatus(BattleStatus.Protect) && v.Command.ScriptId != 113) // Shock ignore Protect
                v.Context.Attack /= 2;
            if (v.Target.IsUnderAnyStatus(BattleStatus.Mini) || v.Target.IsUnderAnyStatus(BattleStatus.Sleep) && !v.Target.IsUnderAnyStatus(BattleStatus.EasyKill) || v.Target.IsUnderAnyStatus(BattleStatus.Freeze))
                ++v.Context.DamageModifierCount;

            if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.StoneSkin))
                v.Context.Attack -= (v.Context.Attack * (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.StoneSkin_Boosted) ? 15 : 10)) / 100;

            TranceSeekCharacterMechanic.GarnetGemMechanic(v, GarnetGemMechanic_Type.BoostPhysicalDefence);

            if (Caster_TSVar.StackStatus.Strength != 0)
                v.Context.Attack += ((Caster_TSVar.StackStatus.Strength * v.Context.Attack) / 100);
            if (Target_TSVar.StackStatus.PDefence != 0)
                v.Context.Attack -= ((Target_TSVar.StackStatus.PDefence * v.Context.Attack) / 100);

            if (v.Target.Weapon == TranceSeekRegularItem.SeaSpear && v.Target.IsUnderAnyStatus(BattleStatus.Defend)) // Sea Spear
                v.Context.Attack = 1;

            if (Target_TSVar.FreezeAltEffect)
            {
                v.Context.DecreaseAttackDrastically();
                Target_TSVar.FreezeAltEffect = false; // Reset
            }

            if (v.Context.Attack < 1)
                v.Context.Attack = 1;
        }

        public static void CasterPhysicalPenaltyAndBonusAttack(BattleCalculator v)
        {
            if (v.Caster.IsUnderAnyStatus(BattleStatus.Mini))
                v.Context.DecreaseAttackDrastically();
            if (v.Caster.IsUnderAnyStatus(BattleStatus.Berserk) || v.Caster.IsPlayer && v.Caster.IsUnderAnyStatus(BattleStatus.Trance))
                ++v.Context.DamageModifierCount;
        }

        public static void EnemyTranceBonusAttack(BattleCalculator v)
        {
            if (!v.Caster.IsPlayer && v.Caster.IsUnderAnyStatus(BattleStatus.Trance))
                ++v.Context.DamageModifierCount;
        }

        public static void BonusBackstabAndPenaltyLongDistance(this BattleCalculator v)
        {
            var Target_TSVar = v.TargetState();

            if (Target_TSVar.IsBackAttack || v.Target.IsRunningAway())
            {
                Target_TSVar.IsBackAttack = false;
                v.Context.DamageModifierCount += 2;
            }

            if (Mathf.Abs(v.Caster.Row - v.Target.Row) > 1 && !v.Caster.HasLongRangeWeapon && v.Command.IsShortRange && v.Caster.IsPlayer)
            {
                v.Context.Attack /= 2;
            }
            else if (!v.Caster.IsPlayer)
            {
                Boolean longDistance = false;
                if (v.Target.IsPlayer && Mathf.Abs(v.Caster.Row - v.Target.Row) > 1)
                {
                    foreach (BattleUnit unit in FF9StateSystem.Battle.FF9Battle.EnumerateBattleUnits())
                    {
                        if (!unit.IsPlayer || unit.Position == v.Target.Position)
                            continue;

                        if (v.Target.Row != unit.Row && !unit.IsUnderAnyStatus(BattleStatusConst.Immobilized | BattleStatus.Sleep) && (unit.Position == v.Target.Position + 1 || unit.Position == v.Target.Position - 1))
                            longDistance = true;
                    }
                }
                if (longDistance)
                    v.Context.Attack /= 2;
            }
        }

        public static void MagicAccuracy(this BattleCalculator v)
        {
            v.Context.HitRate = (Int16)(v.Command.HitRate + (v.Caster.Magic >> 2) + v.Caster.Level - v.Target.Level);

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Venefic))
                TranceSeekCharacterMechanic.AmarantPassive(v);

            AlterHitRateForStatus(v, out Boolean DeathMark);

            if (v.Context.HitRate < 1)
                v.Context.HitRate = 1;

            if (!DeathMark)
            {
                v.Context.Evade = v.Target.MagicEvade;

                if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Knavery_Boosted) && v.Caster.PlayerIndex == CharacterId.Zidane) // SA Knavery+
                    v.Context.Evade += v.CasterState().Zidane.Dodge;
            }
        }

        public static void ReduceAccuracyEliteMonsters(this BattleCalculator v, Boolean MalusForced = false)
        {
            BattleStatus LethalStatus = BattleStatus.Death | BattleStatus.Petrify | BattleStatus.Mini | BattleStatus.Heat |
                                        BattleStatus.Freeze | BattleStatus.Zombie | BattleStatus.Stop | TranceSeekStatus.Old;
            if (EliteMonster(v.Target.Data))
            {            
                if ((v.Command.AbilityStatus & LethalStatus) != 0 || MalusForced)
                {
                    v.Context.HitRate /= 2;
                    v.Command.HitRate /= 2;
                }
            }
        }

        public static void PenaltyShellAttack(this BattleCalculator v)
        {
            if (CheckInvincible(v)) return;

            var Caster_TSVar = v.CasterState();
            var Target_TSVar = v.TargetState();
            TranceSeekBattleDictionary.TypeAttack |= 2;

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Mania_Boosted)) // SA Mania+ [TODO] Need a new function for that ? Like HitRateBonus()
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1030, out Dictionary<Int32, Int32> dict))
                {
                    int MpCost = FF9StateSystem.Battle.FF9Battle.aa_data[v.Command.AbilityId].MP;
                    int IdAA = (int)v.Command.AbilityId;
                    if (IdAA % 2 == 0)
                        MpCost *= Math.Max(1, (dict[IdAA] + dict[IdAA + 1] - 2));
                    else
                        MpCost *= Math.Max(1, (dict[IdAA] + dict[IdAA - 1] - 2));

                    v.Context.HitRate += (v.Context.HitRate * MpCost) / 100;
                }
            }

            if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.EtherealSteps))
            {
                int DodgeChance = (v.Target.MagicEvade / (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.EtherealSteps_Boosted) ? 2 : 4));
                if (Comn.random16() % 100 <= DodgeChance)
                {
                    v.Context.Flags |= BattleCalcFlags.Dodge;
                    return;
                }
            }

            if (v.Target.IsUnderAnyStatus(BattleStatus.Shell) && v.Command.ScriptId != 125)
                v.Context.Attack /= 2;

            TranceSeekCharacterMechanic.GarnetGemMechanic(v, GarnetGemMechanic_Type.BoostMagicalDefence);

            if (v.Target.IsUnderAnyStatus(BattleStatus.Defend) && v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.SuperGuard))
            {
                TranceSeekCharacterMechanic.TriggerSteinerPassive(v);
                v.Context.Attack /= v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.SuperGuard_Boosted) ? 2 : (3 / 2);
                SoundLib.PlaySoundEffect(356); //se050010
            }

            if (v.Caster.IsUnderAnyStatus(BattleStatus.CustomStatus18)) // Silence Easy Kill - 25% magic attack malus for bosses with Silence.
                v.Context.DamageModifierCount--;

            Int32 ReduceWeaponDamage = 0;
            switch (v.Target.Weapon)
            {
                case RegularItem.IronSword:
                    ReduceWeaponDamage += 10;
                    break;
                case RegularItem.MythrilSword:
                    ReduceWeaponDamage += 15;
                    break;
                case RegularItem.IceBrand:
                    ReduceWeaponDamage += 20;
                    break;
                case RegularItem.CoralSword:
                    ReduceWeaponDamage += 20;
                    break;
                case RegularItem.DiamondSword:
                    ReduceWeaponDamage += 25;
                    break;
                case RegularItem.FlameSaber:
                    ReduceWeaponDamage += 25;
                    break;
                case RegularItem.RuneBlade:
                    ReduceWeaponDamage += 30;
                    break;
                case RegularItem.Defender:
                    ReduceWeaponDamage += 30;
                    break;
            }
            if (ReduceWeaponDamage > 0 && v.Target.IsUnderAnyStatus(BattleStatus.Defend))
                v.Context.Attack -= (ReduceWeaponDamage * v.Context.Attack) / 100;          

            if (Caster_TSVar.StackStatus.Magic != 0)
                v.Context.Attack += ((Caster_TSVar.StackStatus.Magic * v.Context.Attack) / 100);
            if (Target_TSVar.StackStatus.MDefence != 0)
                v.Context.Attack -= ((Target_TSVar.StackStatus.MDefence * v.Context.Attack) / 100);

            if (v.Context.Attack < 1)
                v.Context.Attack = 1;
        }

        public static void PenaltyCommandDividedAttack(this BattleCalculator v)
        {
            if (v.Command.IsDevided)
                v.Context.Attack /= 2;
        }

        public static void CasterPenaltyMini(this BattleCalculator v)
        {
            if (v.Caster.IsUnderAnyStatus(BattleStatus.Mini))
                v.Context.DamageModifierCount -= 2;
        }

        public static void PrepareHpDraining(this BattleCalculator v)
        {
            v.Target.Flags |= CalcFlag.HpAlteration;
            v.Caster.Flags |= CalcFlag.HpAlteration;

            if (v.Target.IsZombie || v.Context.IsAbsorb || v.TargetState().Marcus.CursedBlood > 0)
                v.Target.Flags |= CalcFlag.HpRecovery;
            else
                v.Caster.Flags |= CalcFlag.HpRecovery;

            v.Context.IsDrain = true;
        }

        public static void BonusWeaponElement(this BattleCalculator v)
        {
            var Caster_TSVar = v.CasterState();
            if (ElementSet.CountCommon(v.Caster.WeaponElementEx, v.Caster.BonusElementEx) > 0)
                v.Context.DamageModifierCount++;
            else if (ElementSet.CountCommon(Caster_TSVar.EffectElement.WeaponNewElement, v.Caster.BonusElementEx) > 0)
                v.Context.DamageModifierCount++;
        }

        public static void BonusElement(this BattleCalculator v)
        {
            if (ElementSet.CountCommon(v.Command.ElementForBonusEx, v.Caster.BonusElementEx) > 0)
                v.Context.DamageModifierCount++;
        }

        public static void ReviveHeal(this BattleCalculator v, int reviveheal)
        {
            v.Target.Flags |= CalcFlag.HpDamageOrHeal;
            if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.AutoLife_Boosted)) // Invincible+
            {
                v.Target.Flags |= CalcFlag.MpDamageOrHeal;
                v.Target.HpDamage = (int)v.Target.MaximumHp;
                v.Target.MpDamage = (int)v.Target.MaximumMp;
            }
            else if (v.Caster.Accessory == TranceSeekRegularItem.HaloGhost)
                v.Target.HpDamage = (int)(reviveheal + v.Target.MaximumHp / 4);
            else
                v.Target.HpDamage = reviveheal;
        }

        public static Boolean IsAttackElement(this BattleCalculator v, ElementSet element)
        {
            var Caster_TSVar = v.CasterState();
            ElementSet commandElement = new ElementSet(v.Command.ElementEx);
            if (v.Command.AbilityId == BattleAbilityId.Attack)
                commandElement.AddMultiple(v.Caster.WeaponElementEx);

            ElementSet infusedElement = Caster_TSVar.EffectElement.WeaponNewElement;

            if (element == null || element.Count == 0)
                return commandElement.Count == 0 && infusedElement.Count == 0;
            else
                return ElementSet.CountCommon(commandElement, element) > 0 || ElementSet.CountCommon(infusedElement, element) > 0;
        }

        public static Boolean IsAttackElement(this BattleCalculator v, EffectElement element)
        {
            return v.IsAttackElement(new ElementSet(element));
        }

        public static Boolean CanAttackWeaponElementalCommand(this BattleCalculator v)
        {
            var Caster_TSVar = v.CasterState();
            ElementSet weaponElement = new ElementSet(v.Caster.WeaponElementEx);
            ElementSet infusedElement = Caster_TSVar.EffectElement.WeaponNewElement;

            if (infusedElement.Count > 0)
                weaponElement.AddMultiple(infusedElement);

            if (!CanAttackElement(v, weaponElement))
                return false;

            if (infusedElement.Count > 0)
            {
                if (v.Caster.PlayerIndex == (CharacterId)12 && v.Target.IsWeakElement(weaponElement)) // SA Maximum infusion
                {
                    BattleAbilityId InfusedAA = Caster_TSVar.Vivi.PreviousSpell;
                    if (InfusedAA == TranceSeekBattleAbility.SFira || InfusedAA == TranceSeekBattleAbility.SBlizzara || InfusedAA == TranceSeekBattleAbility.SThundara || InfusedAA == TranceSeekBattleAbility.SWatera)
                    {
                        v.Context.DamageModifierCount++;
                    }
                    if (InfusedAA == TranceSeekBattleAbility.SFiraga || InfusedAA == TranceSeekBattleAbility.SBlizzaga || InfusedAA == TranceSeekBattleAbility.SThundaga || InfusedAA == TranceSeekBattleAbility.SWaterga)
                    {
                        v.Context.DamageModifierCount += 2;
                    }
                }
            }

            if (infusedElement.Contains(TranceSeekElement.Poison) && v.Target.HasCategory(EnemyCategoryToken.Humanoid)) // Poison
                v.Context.DamageModifierCount++;

            if (infusedElement.Contains(TranceSeekElement.Gravity) && v.Target.HasCategory(TranceSeekEnemyCategory.Giant)) // Gravity
                v.Context.DamageModifierCount++;

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.EnchantedBlade) && Caster_TSVar.Steiner.SteinerEnchantedBlade > 0) // SA Enchanted blade
            {
                Caster_TSVar.Steiner.SteinerEnchantedBlade--;
                if (Caster_TSVar.Steiner.SteinerEnchantedBlade <= 0)
                    InfusedWeaponScript.ClearInfuseWeapon(v.Caster.Data);
            }

            return true;
        }

        public static Boolean CanAttackMagic(this BattleCalculator v, Boolean RateTargetPreview = false)
        {
            if (!RateTargetPreview)
                ViviFocus(v);

            if ((v.Context.Flags & TranceSeekBattleCalcFlags.PropagationFail) != 0)
            {
                v.Context.Flags |= BattleCalcFlags.Miss;
                return false;
            }
            if (v.Target.IsUnderAnyStatus(TranceSeekStatus.Runic))
            {
                v.CalcHpDamage();
                v.Target.Flags |= (CalcFlag.HpAlteration | CalcFlag.HpRecovery | CalcFlag.MpAlteration | CalcFlag.MpRecovery);
                v.Target.MpDamage = Math.Max(1, v.Target.HpDamage / 100);
                v.Target.HpDamage = Math.Max(1, v.Target.HpDamage / 2);
                v.Command.AbilityStatus = 0;

                if (v.Target.IsPlayer)
                    v.Target.AlterStatus(TranceSeekStatus.Rage, v.Caster);
                return false;
            }

            return CanAttackElement(v);
        }

        public static Boolean CanAttackElement(this BattleCalculator v, ElementSet element = null)
        {
            if (element == null || element.Count == 0)
                element = v.Command.ElementEx;
            else
                v.Command.ElementEx.AddMultiple(element);

            if (!v.CanUseCommandForFlight())
                return false;

            var Target_TSVar = v.TargetState();

            if (CanAbsorbElement(v, element))
            {
                if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.DarkSide) && element.Contains(ElementToken.Darkness)) // SA Dark side
                {
                    v.Context.DefensePower = 0;
                    if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.DarkSide_Boosted))
                        IncreaseTrance(v.Caster.Data, Comn.random16() % (v.Target.Will / 2));
                }
            }

            int elementProtect = Target_TSVar.AbsorbElement;
            ElementSet tempAbsorbSet = new ElementSet();
            if (elementProtect > 0)
                tempAbsorbSet.SetFromUInt32((UInt32)elementProtect);

            Boolean ElementTempAbsorption = (elementProtect > 0 && ElementSet.CountCommon(element, tempAbsorbSet) > 0);
            Boolean NeutralTempAbsorption = (element.Count == 0 && (elementProtect & 8192) != 0);

            if (ElementTempAbsorption || NeutralTempAbsorption)
                v.Context.Flags |= BattleCalcFlags.Absorb;

            // Application façon ApplyElementFullStack (gère Guard, Absorb, et le cumul de tous les éléments communs)
            if (!v.ApplyElementFullStack(element, v.Command.ElementForBonusEx))
                return false;

            if ((v.Context.Flags & BattleCalcFlags.Absorb) != 0)
                v.Context.DefensePower = 0;

            v.Target.AlterStatuses(element);
            return true;
        }

        public static Boolean CanAttackElement(this BattleCalculator v, EffectElement element)
        {
            return v.CanAttackElement(new ElementSet(element));
        }

        public static Boolean CanAbsorbElement(this BattleCalculator v, ElementSet element)
        {
            if (TranceSeekCharacterMechanic.GarnetGemMechanic(v, GarnetGemMechanic_Type.ElementalAndHeal, element.ToEffectElement()) || IsAbsorbElement(v, element))
            {
                v.Context.Flags |= BattleCalcFlags.Absorb;
                return true;
            }
            return false;
        }

        public static Boolean CanAbsorbElement(this BattleCalculator v, EffectElement element)
        {
            return v.CanAbsorbElement(new ElementSet(element));
        }

        public static Boolean IsAbsorbElement(this BattleCalculator v, ElementSet element)
        {
            return v.Target.IsAbsorbElement(element);
        }

        public static Boolean IsAbsorbElement(this BattleCalculator v, EffectElement element)
        {
            return v.Target.IsAbsorbElement(new ElementSet(element));
        }

        public static void InfusedWeaponStatus(this BattleCalculator v)
        {
            BattleStatus infusedStatus = v.CasterState().EffectElement.WeaponNewStatus;
            if (infusedStatus != 0 && infusedStatus != BattleStatus.Protect && infusedStatus != BattleStatus.Shell)
            {
                if (v.Caster.IsPlayer)
                {
                    if (v.Caster.WeaponRate > Comn.random16() % 100)
                        v.Command.AbilityStatus |= infusedStatus;
                }
                else
                    v.Command.AbilityStatus |= infusedStatus;

                if ((v.Target.ResistStatus & infusedStatus) != 0 && !v.Target.IsPlayer)
                    v.TargetState().TriggerSPSResistStatus = true;
            }
        }

        public static void TryAlterCommandStatuses(this BattleCalculator v, Boolean ChangeContext = true)
        {
            if (v.Command.AbilityStatus != 0 && (v.Context.Flags & TranceSeekBattleCalcFlags.PropagationFail) == 0 && !CheckInvincible(v))
            {
                v.Target.TryAlterStatuses(v.Command.AbilityStatus, ChangeContext, v.Caster);
                AlterStatusDurationFromSA(v, v.Command.AbilityStatus);
            }

            SPS_GuardStatus(v);
        }

        public static void TryRemoveAbilityStatuses(this BattleCalculator v)
        {
            if ((v.Context.Flags & TranceSeekBattleCalcFlags.PropagationFail) != 0)
            {
                v.Context.Flags |= BattleCalcFlags.Miss;
                return;
            }

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Benevolent) && v.Command.AbilityStatus > 0) // SA Assistance
            {
                foreach (BattleStatusId status in v.Command.AbilityStatus.ToStatusList())
                {
                    if (status == BattleStatusId.Death && !v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Benevolent_Boosted))
                        continue;

                    if (v.Target.IsUnderAnyStatus(status))
                        v.Caster.Trance = (byte)Math.Min(v.Caster.Trance + (Comn.random16() % v.Caster.Will), Byte.MaxValue);
                }
            }

            if (!v.Target.TryRemoveStatuses(v.Command.AbilityStatus))
                v.Context.Flags |= BattleCalcFlags.Miss;
        }

        public static void TryRemoveItemStatuses(this BattleCalculator v)
        {
            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Benevolent) && v.Command.Item.Status > 0) // SA Assistance
            {
                foreach (BattleStatusId status in v.Command.Item.Status.ToStatusList())
                {
                    if (status == BattleStatusId.Death && !v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Benevolent_Boosted))
                        continue;

                    if (v.Target.IsUnderAnyStatus(status))
                        v.Caster.Trance = (byte)Math.Min(v.Caster.Trance + (Comn.random16() % v.Caster.Will), Byte.MaxValue);
                }
            }

            if (!v.Target.TryRemoveStatuses(v.Command.ItemStatus))
                v.Context.Flags |= BattleCalcFlags.Miss;
        }

        public static Boolean CheckUnsafetyOrGuard(this BattleCalculator v)
        {
            var Target_TSVar = v.TargetState();

            if (!v.Target.IsUnderAnyStatus(BattleStatus.EasyKill) || !Target_TSVar.ImmuneDirectHP)
                return true;

            v.Context.Flags |= BattleCalcFlags.Guard;
            Target_TSVar.TriggerSPSResistStatus = true;
            SPS_GuardStatus(v);
            return false;
        }

        public static void RaiseTrouble(this BattleCalculator v)
        {
            if (!v.Command.IsManyTarget)
                v.RaiseTrouble();
        }

        public static Boolean CheckDeathOnZombie(this BattleCalculator v)
        {
            if (v.Target.IsZombie)
            {
                if (v.Target.CanBeAttacked())
                {
                    v.Target.HpDamage = 0;
                    v.Target.Flags = 0;
                    v.Target.CurrentHp = v.Target.MaximumHp;
                    btl2d.Btl2dReqSymbolMessage(v.Target.Data, "[00FF00]", TranceSeekMessages.DeathHealZombie, HUDMessage.MessageStyle.DEATH, 5);
                    SPSEffect sps = HonoluluBattleMain.battleSPS.AddSequenceSPS(20, -1, 1);
                    if (sps == null)
                        return true;

                    btl2d.GetIconPosition(v.Target, btl2d.ICON_POS_ROOT, out Transform attachTransf, out Vector3 iconOff);
                    sps.charTran = v.Target.Data.gameObject.transform;
                    sps.boneTran = attachTransf;
                    //sps.scale *= 1;
                    SoundLib.PlaySoundEffect(5013);
                    return true;
                }
            }
            return false;
        }

        public static void TryDirectHPDamage(this BattleCalculator v)
        {
            var Target_TSVar = v.TargetState();

            if (v.Command.Power == 0)
            {
                if (CheckDeathOnZombie(v))
                    return;

                if (v.Target.IsUnderAnyStatus(BattleStatus.EasyKill) || Target_TSVar.ImmuneDeath || Target_TSVar.ImmuneDirectHP)
                    v.Context.Flags |= BattleCalcFlags.Guard;
                else
                    v.Target.Kill(v.Caster.Data);

                return;
            }

            if (v.Target.IsUnderStatus(BattleStatus.Death))
            {
                v.Context.Flags |= BattleCalcFlags.Miss;
                return;
            }

            v.Context.Flags |= BattleCalcFlags.DirectHP;
            v.Target.CurrentHp = (UInt32)v.Command.Power;
            v.Target.FaceTheEnemy();
        }

        public static void ChangeRow(BattleUnit unit)
        {
            btl_para.SwitchPlayerRow(unit.Data);
            if (unit.Row == 1)
                CanCover |= unit.Id;
            else
                CanCover &= unit.Id;
        }

        public static void SA_StatusApply(BattleUnit inflicter, Boolean StatusIsPositive)
        {
            if (inflicter != null)
            {
                if (inflicter.HasSupportAbilityByIndex(TranceSeekSupportAbility.Strategist) && inflicter.CurrentMp < inflicter.MaximumMp) // SA Strategist
                {
                    int factor = inflicter.HasSupportAbilityByIndex(TranceSeekSupportAbility.Strategist_Boosted) ? 2 : 1;
                    inflicter.CurrentMp = (uint)Math.Min(inflicter.CurrentMp + factor * (inflicter.MaximumMp / 100), inflicter.MaximumMp);
                }
                if (inflicter.HasSupportAbilityByIndex(TranceSeekSupportAbility.Altruistic) && !inflicter.InTrance && inflicter.Trance < byte.MaxValue && StatusIsPositive) // SA Altruistic
                    IncreaseTrance(inflicter.Data, inflicter.Will / 10);

                if (inflicter.HasSupportAbilityByIndex(TranceSeekSupportAbility.Reward_Boosted) && inflicter.CurrentMp < inflicter.MaximumMp) // SA Reward+
                    inflicter.CurrentMp = Math.Min(inflicter.CurrentMp + (inflicter.MaximumMp / 25), inflicter.MaximumMp);
            }
        }

        public static Boolean CheckDeathImmunity(this BattleCalculator v)
        {
            var Target_TSVar = v.TargetState();

            if (Target_TSVar.ImmuneDeath)
            {
                Target_TSVar.TriggerSPSResistStatus = true;
                SPS_GuardStatus(v);
                return true;
            }

            return false;
        }

        public static void SPS_GuardStatus(this BattleCalculator v)
        {
            //if (v.Command.Id == BattleCommandId.Attack && v.Caster.PlayerIndex == CharacterId.Zidane && (v.Context.Flags & BattleCalcFlags.Miss) != 0) // Don't trigger on miss and second hit dagger from Zidane
            //return;

            Boolean TriggerSPS = v.TargetState().TriggerSPSResistStatus;
            Boolean CommandAttack = v.Command.Id == BattleCommandId.Attack || (v.Command.Id == TranceSeekBattleCommand.MagicWeapon_Weak || v.Command.Id == TranceSeekBattleCommand.MagicWeapon_Normal || v.Command.Id == TranceSeekBattleCommand.MagicWeapon_Strong) && v.Command.Data.info.effect_counter == 1;
            if ((((v.Target.ResistStatus & v.Command.AbilityStatus) != 0 || ((v.Target.ResistStatus & v.Caster.WeaponStatus) != 0 && v.Caster.HasSupportAbility(SupportAbility1.AddStatus) && CommandAttack)) && (!v.Target.IsPlayer || ImmuneStatusPlayer)) || TriggerSPS) // SPS immune status.
            {
                SPSEffect sps = HonoluluBattleMain.battleSPS.AddSequenceSPS(13, -1, 1);
                v.TargetState().TriggerSPSResistStatus = false;
                if (sps == null)
                    return;
                btl2d.GetIconPosition(v.Target, btl2d.ICON_POS_TARGET, out Transform attachTransf, out Vector3 iconOff);
                sps.charTran = v.Target.Data.gameObject.transform;
                sps.boneTran = attachTransf;
                sps.posOffset = Vector3.zero;
                //sps.scale *= 1;
                SoundLib.PlaySoundEffect(1314); // se000046, se060146, se070003
                if ((v.Target.HpDamage == 0 && v.Target.MpDamage == 0 && (v.Command.AbilityStatus - (v.Target.ResistStatus & v.Command.AbilityStatus)) == 0) || TriggerSPS)
                {
                    v.Context.Flags = 0;
                    btl2d.Btl2dReqSymbolMessage(v.Target.Data, "[FF00FF]", TranceSeekMessages.MessageImmune, HUDMessage.MessageStyle.DAMAGE, 10);
                }
            }
        }

        public static void PhantomHandSA(this BattleCalculator v)
        {
            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.PhantomHand)) // SA Phantom hand
            {
                v.Caster.Flags |= CalcFlag.MpDamageOrHeal;
                v.Caster.MpDamage = (int)(v.Caster.MaximumMp / UnityEngine.Random.Range(5, 20));
                if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Phantom_Hand_Boosted) && !v.Caster.InTrance)
                    IncreaseTrance(v.Caster.Data, Comn.random16() % v.Caster.Will);
            }
        }

        public static void IncreaseTrance(BTL_DATA btl, int trance_added, int MaxValueTrance = Byte.MaxValue)
        {
            BattleUnit unit = new BattleUnit(btl);
            btl.trance = (byte)Math.Min(btl.trance + trance_added, MaxValueTrance);
            if (btl.trance >= Byte.MaxValue)
                btl_stat.AlterStatus(unit, BattleStatusId.Trance);
        }

        public static void AlterStatusDuration(this BattleCalculator v, BattleStatus targetstatus, int NewFormula = 0, Boolean Add = true)
        {
            int Formula = 400 + v.Caster.Will * 2 - v.Target.Will;
            if (NewFormula != 0)
                Formula = NewFormula;

            foreach (BattleStatusId statusId in targetstatus.ToStatusList())
            {
                BattleStatusDataEntry statusData = FF9StateSystem.Battle.FF9Battle.status_data[statusId];
                if (Add)
                    v.Target.Data.stat.conti[statusId] += (Int16)((statusData.ContiCnt * Formula) * v.Target.Data.stat.duration_factor[statusId]);
                else
                    v.Target.Data.stat.conti[statusId] -= (Int16)((statusData.ContiCnt * Formula) * v.Target.Data.stat.duration_factor[statusId]);
            }
        }

        public static void AlterStatusDurationFromSA(this BattleCalculator v, BattleStatus cmd_status)
        {
            foreach (BattleStatusId statusId in (BattleStatusConst.ContiCount & cmd_status).ToStatusList())
            {
                BattleStatus status = statusId.ToBattleStatus();
                BattleStatusDataEntry statusData = FF9StateSystem.Battle.FF9Battle.status_data[statusId];

                Boolean PositiveStatus = (BattleStatusConst.AnyPositive & status) != 0;
                Boolean NegativeStatus = (BattleStatusConst.AnyNegative & status) != 0;

                int durationfactor = NegativeStatus ? (400 + v.Caster.Will * 2 - v.Target.Will) : (PositiveStatus ? (400 + v.Caster.Will * 3) : 200);

                if (PositiveStatus)
                {
                    if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Blessing_Boosted))
                        durationfactor *= 2;
                    else if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Blessing))
                        durationfactor = (3 * durationfactor) / 2;

                    if (v.Caster.PlayerIndex == CharacterId.Garnet && (v.Caster.Accessory == RegularItem.Ruby || v.Caster.InTrance))
                        durationfactor = durationfactor * (1 + ((ff9item.FF9Item_GetCount(RegularItem.Ruby) + 1) / 200));
                }
                if (NegativeStatus)
                {
                    if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Persistence_Boosted))
                        durationfactor = (3 * durationfactor) / 2;
                    else if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Persistence))
                        durationfactor = (5 * durationfactor) / 4;
                }

                if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Propagation) && !v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Propagation_Boosted)
                    && v.Command.IsManyTarget && TranceSeekBattleAbility.SpellUsingPropagation(v.Command.AbilityId))
                    durationfactor /= 2;

                v.Target.Data.stat.conti[statusId] = (Int32)((statusData.ContiCnt * durationfactor) * v.Target.Data.stat.duration_factor[statusId]);
            }
        }

        public static void OverTranceTrigger(BattleUnit mob)
        {
            Boolean AlreadyOvertrance = false;
            List<BattleUnit> candidates = new List<BattleUnit>();
            foreach (BattleUnit monster in BattleState.EnumerateUnits())
            {
                if (!monster.IsPlayer && monster.Data.dms_geo_id == mob.Data.dms_geo_id && !monster.IsZombie)
                {
                    if ((monster.PermanentStatus & BattleStatus.Trance) != 0 || monster.State().Monster.OverTrance)
                    {
                        AlreadyOvertrance = true;
                        break;
                    }
                    else if (!monster.IsUnderAnyStatus(BattleStatus.EasyKill) && !monster.InTrance && monster.CurrentHp > 0)
                    {
                        candidates.Add(monster);
                    }
                }
            }

            if (candidates.Count > 0 && !AlreadyOvertrance)
            {
                BattleUnit MobToTrance = candidates[UnityEngine.Random.Range(0, candidates.Count)];
                MobToTrance.State().Monster.OverTrance = true;

                MobToTrance.AddDelayedModifier(
                    mobtotrance => FF9StateSystem.Battle.FF9Battle.btl_phase < FF9StateBattleSystem.PHASE_MENU_ON
                                   || mobtotrance.IsDisappear
                                   || !isMeshVisible(mobtotrance.Data),
                    mobtotrance =>
                    {
                        if (mobtotrance.CurrentHp == 0)
                            return;

                        BattleEnemy battleEnemy = BattleEnemy.Find(mobtotrance);
                        mobtotrance.ResistStatus &= ~BattleStatus.Trance;
                        btl_stat.MakeStatusesPermanent(mobtotrance, BattleStatus.Trance);
                        battleEnemy.Data.bonus_exp *= 2;
                        battleEnemy.Data.bonus_gil += (battleEnemy.Data.bonus_gil / 2);
                        battle.btl_bonus.ap *= 2;
                    }
                );
            }
        }

        public static Boolean isMeshVisible(BTL_DATA btl)
        {
            if (btl.gameObject == null || !btl.gameObject.activeInHierarchy)
                return false;

            if (btl.meshIsRendering != null)
            {
                for (int i = 0; i < btl.meshIsRendering.Length; i++)
                {
                    if (btl.meshIsRendering[i] && (btl.mesh_current & (1 << i)) == 0)
                        return true;
                }
            }
            return false;
        }

        public static Boolean IsCommandCounter(BattleCalculator v)
        {
            return v.Command.Id == BattleCommandId.EnemyCounter || v.Command.Id == BattleCommandId.Counter || v.Command.Id == BattleCommandId.MagicCounter || v.Command.Id == BattleCommandId.AutoPotion;
        }

        //private static readonly HashSet<Int32> ScriptIdIgnoreInvincible = new HashSet<Int32>(new[] { 10, 13, 37, 69, 72, 143 });

        public static Boolean CheckInvincible(this BattleCalculator v)
        {
            //if (ScriptIdIgnoreInvincible.Contains(v.Command.ScriptId)) return false;

            var Target_TSVar = v.TargetState();

            if (Target_TSVar.Invincible)
            {
                v.Context.Attack = 0;
                v.Context.Flags |= BattleCalcFlags.Guard;
                return true;
            }
            if (Target_TSVar.DodgeALL)
            {
                v.Context.Flags |= BattleCalcFlags.Miss;
                return true;
            }
            return false;
        }

        public static void CheckHealerSA(this BattleCalculator v)
        {
            Boolean HasHealer = v.Caster.HasSupportAbility(SupportAbility1.Healer) || v.Caster.IsHealingRod;

            if (HasHealer)
            {
                if (!v.Target.IsZombie)
                    v.Target.Flags |= CalcFlag.HpRecovery;

                if (v.Target.IsPlayer)
                    v.Context.DefensePower = 0;
            }
        }

        public static void SpecialEffect(this BattleCalculator v)
        {
            var Caster_TSVar = v.CasterState();
            var Target_TSVar = v.TargetState();

            if (v.Target.IsUnderAnyStatus(TranceSeekStatus.MechanicalArmor) && Target_TSVar.SpecialItem.MechanicalArmor > 0) // Armor Mechanical
            {
                if ((v.Target.HpDamage > 0 && (v.Target.Flags & CalcFlag.HpRecovery) == 0)|| (v.Target.MpDamage > 0) && (v.Target.Flags & CalcFlag.MpRecovery) == 0)
                {
                    Int32 DamageReduction = Target_TSVar.SpecialItem.MechanicalArmor * 10;
                    if (DamageReduction < 100)
                    {
                        v.Target.HpDamage = ((100 - DamageReduction) * v.Target.HpDamage) / 100;
                        v.Target.MpDamage = ((100 - DamageReduction) * v.Target.MpDamage) / 100;
                    }
                    else
                    {
                        v.Target.Flags = 0;
                        v.Context.Flags |= BattleCalcFlags.Guard;
                    }
                    Target_TSVar.SpecialItem.MechanicalArmor--;
                    if (Target_TSVar.SpecialItem.MechanicalArmor < 4 && Target_TSVar.Monster.Special2 == 0 && v.Target.Data.dms_geo_id == 446) // Refresh Garland stand animation
                        v.Target.Data.mot[2] = "ANH_MON_B3_185_003";

                    if (Target_TSVar.SpecialItem.MechanicalArmor < 0)
                    {
                        Target_TSVar.SpecialItem.MechanicalArmor = 0;
                        v.Target.RemoveStatus(TranceSeekStatusId.MechanicalArmor);
                    }
                    else
                        v.Target.TryAlterSingleStatus(TranceSeekStatusId.MechanicalArmor, true, v.Caster, Target_TSVar.SpecialItem.MechanicalArmor);
                }
            }
            if (v.Context.IsAbsorb)
                v.Target.Flags |= CalcFlag.HpDamageOrHeal;

            if (v.Target.HasSupportAbilityByIndex(SupportAbility.Counter) && v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Dominance) &&
                (int)v.Target.GetPropertyByName("StatusProperty CustomStatus12 Stack") >= 2 && v.Target.Will < Comn.random16() % 100 && !v.Caster.IsPlayer) // SA Dominance
            {
                List<BattleAbilityId> Counter_AA = new List<BattleAbilityId>{ BattleAbilityId.ThunderSlash, BattleAbilityId.StockBreak, BattleAbilityId.Climhazzard, BattleAbilityId.Shock,
                BattleAbilityId.Protect, BattleAbilityId.Shell, BattleAbilityId.Cura, BattleAbilityId.Berserk, BattleAbilityId.Reflect, BattleAbilityId.Regen};

                int RedemptionStack = (int)v.Target.GetPropertyByName("StatusProperty CustomStatus12 Stack");

                for (int i = Counter_AA.Count - 1; i >= 0; i--)
                {
                    if (!ff9abil.FF9Abil_IsMaster(v.Target.Player, (int)Counter_AA[i]))
                    {
                        int MPCost = FF9StateSystem.Battle.FF9Battle.aa_data[Counter_AA[i]].MP;
                        if (Counter_AA[i] == BattleAbilityId.ThunderSlash || Counter_AA[i] == BattleAbilityId.StockBreak || Counter_AA[i] == BattleAbilityId.Climhazzard || Counter_AA[i] == BattleAbilityId.Shock)
                            MPCost = ((4 - RedemptionStack) * (FF9StateSystem.Battle.FF9Battle.aa_data[Counter_AA[i]].MP)) / 4;

                        if (MPCost > v.Target.CurrentMp)
                        {
                            Counter_AA.RemoveAt(i);
                            continue;
                        }

                        if (v.Target.IsUnderAnyStatus(BattleStatus.Reflect) &&
                           (Counter_AA[i] == BattleAbilityId.Protect || Counter_AA[i] == BattleAbilityId.Shell ||
                            Counter_AA[i] == BattleAbilityId.Cura || Counter_AA[i] == BattleAbilityId.Reflect ||
                            Counter_AA[i] == BattleAbilityId.Regen))
                        {
                            Counter_AA.RemoveAt(i);
                            continue;
                        }
                    }
                }

                if (Counter_AA.Count > 0)
                {
                    BattleAbilityId Counter_AA_Selected = Counter_AA[GameRandom.Next16() % Counter_AA.Count];
                    if (Counter_AA_Selected == BattleAbilityId.Protect || Counter_AA_Selected == BattleAbilityId.Shell || Counter_AA_Selected == BattleAbilityId.Reflect || Counter_AA_Selected == BattleAbilityId.Cura || Counter_AA_Selected == BattleAbilityId.Regen)
                    {
                        btl_cmd.SetCounter(v.Target, BattleCommandId.Counter, (Int32)Counter_AA_Selected, v.Target.Id);
                    }
                    else
                    {
                        if (Counter_AA_Selected == BattleAbilityId.StockBreak || Counter_AA_Selected == BattleAbilityId.Climhazzard)
                            btl_cmd.SetCounter(v.Target, BattleCommandId.Counter, (Int32)Counter_AA_Selected, 240);
                        else
                            btl_cmd.SetCounter(v.Target, BattleCommandId.Counter, (Int32)Counter_AA_Selected, v.Caster.Id);
                    }
                }
                else
                {
                    btl_cmd.SetCounter(v.Target, BattleCommandId.Counter, (int)BattleAbilityId.Attack, v.Caster.Id);
                }

            }
            if (v.Target.HpDamage > 0 && v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Proliferation) && !v.Command.IsManyTarget && v.Command.Id != BattleCommandId.Attack && 
                (v.Command.ScriptId == 9 || v.Command.ScriptId == 10 || v.Command.ScriptId == 16 || v.Command.ScriptId == 17 || v.Command.ScriptId == 18 || v.Command.ScriptId == 116 
                || v.Command.ScriptId == 118 || v.Command.AbilityId == BattleAbilityId.PumpkinHead || v.Command.AbilityId == BattleAbilityId.ThousandNeedles
                || v.Command.AbilityId == BattleAbilityId.GoblinPunch || v.Command.AbilityId == BattleAbilityId.AutoLife)) // Prolifération
            {
                int basedamage = v.Target.HpDamage;
                BTL_DATA targetdefault = v.Target.Data;
                Boolean Healing = (v.Target.Flags & CalcFlag.HpRecovery) != 0;
                foreach (BattleUnit unit in BattleState.EnumerateUnits())
                {
                    if ((unit.IsPlayer && !v.Target.IsPlayer || !unit.IsPlayer && v.Target.IsPlayer) || unit.State().Invincible || unit.Data == targetdefault)
                        continue;

                    if (unit.Data != targetdefault) 
                    {
                        if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Proliferation_Boosted))
                            basedamage = v.Target.HpDamage / 2;
                        else
                            basedamage = v.Target.HpDamage / 4;

                        btl2d.Btl2dStatReq(unit, Healing ? -basedamage : basedamage, 0);

                        if (Healing)
                            unit.CurrentHp = (uint)Math.Min(unit.CurrentHp + basedamage, unit.MaximumHp);
                        else
                        {
                            if (unit.CurrentHp > basedamage)
                                unit.CurrentHp -= (uint)basedamage;
                            else
                                unit.Kill(v.Caster);
                        }
                    }                   
                }
            }

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Chemist_Boosted) && v.Target.Id != FF9StateSystem.EventState.gEventGlobal[1326] && (v.Command.ScriptId == 69 || v.Command.ScriptId == 70))
            {
                v.Target.HpDamage /= 2;
                v.Target.MpDamage /= 2;
            }

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Doctor) && (v.Target.Flags & CalcFlag.HpRecovery) != 0 && v.Target.MpDamage == 0) // Medecin
                v.Target.HpDamage += v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Doctor_Boosted) ? (v.Target.HpDamage / 2) : (v.Target.HpDamage / 4);

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Agreement) && v.Command.Id == BattleCommandId.MagicSword) // Entente
            {
                Boolean AgreementTrigger = false;
                foreach (BattleUnit unit in FF9StateSystem.Battle.FF9Battle.EnumerateBattleUnits())
                {
                    if (unit.PlayerIndex == CharacterId.Vivi && (unit.CurrentMp >= v.Command.Data.aa.MP / (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Agreement_Boosted) ? 2 : 4)))
                    {
                        if (unit.CurrentMp > v.Command.Data.aa.MP)
                        {
                            AgreementTrigger = true;
                            unit.CurrentMp = (uint)(unit.CurrentMp - (v.Command.Data.aa.MP / (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Agreement_Boosted) ? 2 : 4)));
                        }
                        else
                            unit.CurrentMp = 0;
                    }
                }
                if (AgreementTrigger)
                    v.Caster.CurrentMp = (uint)(v.Caster.CurrentMp + (v.Command.Data.aa.MP / (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Agreement_Boosted) ? 2 : 4)));
            }

            if (v.Caster.HasSupportAbility(SupportAbility1.ReflectNull) && v.Target.IsUnderAnyStatus(BattleStatus.Reflect) && !v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.ReflectNull_Boosted))
                v.Target.HpDamage >>= 1;

            if (v.Command.Id == TranceSeekBattleCommand.Witchcraft) // SA Witchcraft
            {
                v.Target.HpDamage /= 2;
                v.Target.MpDamage /= 2;
            }

            int HealHP = Caster_TSVar.SpecialSA.HealHP;
            int HealMP = Caster_TSVar.SpecialSA.HealMP;
            if (Caster_TSVar.General.TargetCount == 0)
                Caster_TSVar.General.TargetCount = v.Command.TargetCount;
            Caster_TSVar.General.TargetCount--;

            if (v.Command.AbilityId == BattleAbilityId.DemiShock2) // Tobigeri+
            {
                HealHP = v.Target.HpDamage / 2;
            }
            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Mug_Boosted) && (v.Command.Id == BattleCommandId.Attack || v.Command.Id == BattleCommandId.Counter) && v.Target.Data != v.Caster.Data) // Mug+
            {
                HealHP += v.Target.HpDamage / 4;
            }
            if (v.Caster.Accessory == TranceSeekRegularItem.SupportMateria && (v.Target.Flags & CalcFlag.HpRecovery) == 0 && v.Target.Data != v.Caster.Data) // Materia Support
            {
                HealHP += v.Target.HpDamage / 10;
            }
            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.SoulDrain) && ElementSet.CountCommon(v.Target.WeakElementEx, v.Command.ElementEx) > 0) // Soul Drain
            {
                HealHP += v.Target.HpDamage / (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.SoulDrain_Boosted) ? 2 : 4);
            }
            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Reward) && ElementSet.CountCommon(v.Target.WeakElementEx, v.Command.ElementEx) > 0) // Reward
            {
                HealMP += (int)(v.Caster.MaximumMp / 25);
            }
            if (Caster_TSVar.EffectElement.WeaponNewStatus == BattleStatus.Protect && (v.Command.Id == BattleCommandId.Attack || v.Command.Id == BattleCommandId.Counter)) // Drain MagiLame
            {
                HealHP += v.Target.HpDamage / 4;
            }
            if (Caster_TSVar.EffectElement.WeaponNewStatus == BattleStatus.Shell && (v.Command.Id == BattleCommandId.Attack || v.Command.Id == BattleCommandId.Counter)) // Osmose MagiLame
            {
                HealMP += v.Target.MpDamage / 80;
            }
            if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Flawless) && v.Target.IsCovering) // Flawless
            {
                int TargetHealMP = (int)(v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Flawless_Boosted) ? (v.Target.MaximumMp / 25) : (v.Target.MaximumMp / 50));
                if (TargetHealMP > 0)
                {
                    v.Target.CurrentMp = Math.Min(v.Target.CurrentMp + (uint)TargetHealMP, v.Target.MaximumMp);
                }
                btl2d.Btl2dStatReq(v.Target, 0, -TargetHealMP);
            }

            if ((HealHP > 0 || HealMP > 0) && !v.Caster.IsUnderAnyStatus(BattleStatus.Death) && Caster_TSVar.General.TargetCount == 0)
            {
                if (HealHP > 0)
                    v.Caster.CurrentHp = Math.Min(v.Caster.CurrentHp + (uint)HealHP, v.Caster.MaximumHp);
                if (HealMP > 0)
                    v.Caster.CurrentMp = Math.Min(v.Caster.CurrentMp + (uint)HealMP, v.Caster.MaximumMp);

                btl2d.Btl2dStatReq(v.Caster, -HealHP, -HealMP);
                Caster_TSVar.SpecialSA.HealHP = 0;
                Caster_TSVar.SpecialSA.HealMP = 0;
            }
            else
            {
                Caster_TSVar.SpecialSA.HealHP += HealHP;
                Caster_TSVar.SpecialSA.HealMP += HealMP;
            }

            if (v.Command.ScriptId != 88 && v.Command.Power != 99 & v.Command.HitRate != 99) // Prevent to trigger Last Stand on Game Over type attack.
            {
                if (v.Target.HasSupportAbilityByIndex((SupportAbility)52) && Target_TSVar.SpecialSA.LastStand > 0 && v.Target.HpDamage > v.Target.CurrentHp && v.Target.CurrentMp > 0 && (v.Target.Flags & CalcFlag.HpRecovery) == 0) // Last Stand
                {
                    Target_TSVar.SpecialSA.LastStand--;
                    v.Target.HpDamage = (int)v.Target.CurrentHp - 1;
                    v.Target.CurrentMp = v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.LastStand_Boosted) ? (v.Target.CurrentMp / 2) : 0;
                    btl2d.Btl2dReqSymbolMessage(v.Target.Data, "[FDEE00]", TranceSeekMessages.MessageLastStand, HUDMessage.MessageStyle.DAMAGE, 10);
                }
            }

            if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Assistance) && (v.Command.AbilityCategory & 8) != 0 && v.Command.TargetCount == 1) // Assistance
            {
                int HPAssistanceDamage = 0;
                int MPAssistanceDamage = 0;

                if ((v.Target.Flags & CalcFlag.HpAlteration) != 0)
                {
                    HPAssistanceDamage = Math.Max((v.Target.HpDamage * (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Assistance_Boosted) ? 30 : 15)) / 100, 1);
                    v.Target.HpDamage = Math.Max((v.Target.HpDamage * (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Assistance_Boosted) ? 70 : 85)) / 100, 1);
                    
                }
                if ((v.Target.Flags & CalcFlag.MpAlteration) != 0)
                {
                    MPAssistanceDamage = Math.Max((v.Target.MpDamage * (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Assistance_Boosted) ? 30 : 15)) / 100, 1);
                    v.Target.MpDamage = Math.Max((v.Target.MpDamage * (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Assistance_Boosted) ? 70 : 85)) / 100, 1);
                }

                foreach (BattleUnit unit in BattleState.EnumerateUnits())
                {
                    if (!unit.IsPlayer || !unit.IsTargetable || unit.Data == v.Target.Data || unit.IsUnderAnyStatus(BattleStatus.Death | BattleStatus.Petrify))
                        continue;

                    if (HPAssistanceDamage > 0)
                    {
                        if (unit.CurrentHp - HPAssistanceDamage > 0)
                            unit.CurrentHp = Math.Max(unit.CurrentHp - (uint)HPAssistanceDamage, 0);
                        else
                            unit.CurrentHp = 0;
                    }
                    if (MPAssistanceDamage > 0)
                    {
                        if (unit.CurrentMp - HPAssistanceDamage > 0)
                            unit.CurrentMp = Math.Max(unit.CurrentMp - (uint)HPAssistanceDamage, 0);
                        else
                            unit.CurrentMp = 0;
                    }
                    btl2d.Btl2dStatReq(unit.Data, HPAssistanceDamage, MPAssistanceDamage);
                }
            }

            if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.MysticVeil) && (v.Target.Flags & CalcFlag.HpRecovery) == 0 && v.Target.HpDamage > 0 && (TypeAttack & 2) != 0)
            {
                uint TargetMP = v.Target.CurrentMp;
                Boolean MysticVeilBoosted = v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.MysticVeil_Boosted);
                uint CostMP = (uint)(TargetMP * (MysticVeilBoosted ? 4 : 2)) / 100;
                if (TargetMP > CostMP)
                {
                    v.Target.HpDamage = v.Target.HpDamage - (v.Target.HpDamage * (MysticVeilBoosted ? 20 : 10)) / 100;
                    v.Target.CurrentMp -= CostMP;

                    SPSEffect sps = HonoluluBattleMain.battleSPS.AddSequenceSPS(17, -1, 1);
                    if (sps == null)
                        return;
                    btl2d.GetIconPosition(v.Target, btl2d.ICON_POS_TARGET, out Transform attachTransf, out Vector3 iconOff);
                    sps.charTran = v.Target.Data.gameObject.transform;
                    sps.boneTran = attachTransf;
                    sps.posOffset = Vector3.zero;
                    //sps.scale *= 1;
                    //SoundLib.PlaySoundEffect(1314); // se000046, se060146, se070003
                }
            }

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Altruistic_Boosted) && !v.Caster.InTrance && v.Target.CurrentHp < v.Target.MaximumHp && (v.Target.Flags & CalcFlag.HpRecovery) != 0) // SA Altruistic+
                IncreaseTrance(v.Caster.Data, v.Caster.Will / 10);

            if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Gorilla_Boosted) && (v.Command.AbilityCategory & 8) != 0 && Target_TSVar.Zidane.Critical > Comn.random16() % 100) // SA Gorilla+
                BattleState.EnqueueCounter(v.Target, BattleCommandId.Counter, BattleAbilityId.Attack, v.Caster.Id);

            if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.AutoGem) && (v.Target.Flags & CalcFlag.HpRecovery) == 0 && !v.Target.IsUnderAnyStatus(BattleStatus.Heat) && v.Target.CurrentHp < (v.Target.MaximumHp / (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.AutoGem_Boosted) ? 2 : 4)) && !v.Caster.IsPlayer) // SA Auto Gem
            {
                List <RegularItem> GemList = new List<RegularItem>{ RegularItem.Garnet, RegularItem.Amethyst, RegularItem.Aquamarine, RegularItem.Diamond, RegularItem.Emerald, RegularItem.Moonstone,
                    RegularItem.Ruby, RegularItem.Peridot, RegularItem.Sapphire, RegularItem.Opal, RegularItem.Topaz, RegularItem.LapisLazuli, RegularItem.Ore};

                RegularItem GemSelected = GemList[GameRandom.Next16() % GemList.Count];
                UIManager.Battle.ItemRequest(GemSelected);
                btl_cmd.SetCounter(v.Target, BattleCommandId.AutoPotion, (Int32)GemSelected, v.Target.Id);
            }

            if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Bodyguard) && (v.Target.Flags & CalcFlag.HpRecovery) == 0 && v.Target.HpDamage > 0 && Comn.random16() % 100 < 10) // SA Bodyguard (10%)
            {
                if (v.Target.HasSupportAbilityByIndex(TranceSeekSupportAbility.Bodyguard_Boosted))
                    v.Target.HpDamage = 0;
                else
                    v.Target.HpDamage /= 2;

                btl2d.Btl2dReqSymbolMessage(v.Target.Data, "[FF00EA]", TranceSeekMessages.MessageBodyguard, HUDMessage.MessageStyle.DAMAGE, 8);
            }

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.CrisisLevel_Boosted) && (v.Target.Flags & CalcFlag.HpRecovery) == 0 && v.Target.HpDamage > 0) // SA Crisis level+
            {
                float RatioCrisisLevel = (v.Caster.CurrentHp * 100) / v.Caster.MaximumHp;
                v.Target.HpDamage += (short)((v.Target.HpDamage * (100 - RatioCrisisLevel)) / 200);
            }

            if (v.Target.IsUnderAnyStatus(BattleStatus.AutoLife) && (v.Target.Flags & CalcFlag.HpRecovery) == 0 && !v.Target.IsPlayer && v.Target.HpDamage >= v.Target.CurrentHp)
            {
                v.Target.HpDamage = (int)(v.Target.CurrentHp - 1);
                btl2d.Btl2dReqSymbolMessage(v.Target.Data, "[FF99FD]", TranceSeekMessages.MessageAutoLife, HUDMessage.MessageStyle.DAMAGE, 20);
                v.Target.RemoveStatus(BattleStatus.AutoLife);
            }

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Fencing) && v.Command.Id == BattleCommandId.Attack && v.Caster.IsUnderAnyStatus(TranceSeekStatus.Redemption)) // SA Fencing
                v.Target.HpDamage += v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Fencing_Boosted) ? v.Target.HpDamage / 4 : v.Target.HpDamage / 8;

            if ((v.Target.Flags & CalcFlag.HpRecovery) != 0 && v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Invigorating) && v.Target.HpDamage > (v.Target.MaximumHp - v.Target.CurrentHp) && v.Target.IsPlayer) // SA Invigorating
            {
                if (v.Target.MaximumHp == Target_TSVar.SpecialSA.NewMaximumHP)
                {
                    uint OldMaximumHP = v.Target.MaximumHp;
                    uint factor = (uint)(v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Invigorating_Boosted) ? 20 : 10);
                    uint LimitMaxHP = v.Target.MaximumHp + ((v.Target.MaximumHp * factor) / 100);

                    v.Target.MaximumHp = (uint)Math.Min(v.Target.CurrentHp + v.Target.HpDamage, LimitMaxHP);
                    v.Target.CurrentHp = v.Target.MaximumHp;
                    Target_TSVar.SpecialSA.Invigorating = true;

                    v.Target.AddDelayedModifier(
                        target =>
                        {
                            if (target == null || target.CurrentHp <= OldMaximumHP)
                                return false;

                            if (target.MaximumHp > target.CurrentHp)
                                target.MaximumHp = Math.Max(target.CurrentHp, OldMaximumHP);

                            return true;
                        },
                        target =>
                        {
                            if (target != null)
                            {
                                target.MaximumHp = OldMaximumHP;
                                Target_TSVar.SpecialSA.Invigorating = false;
                            }
                        }
                    );
                }
            }

            if (v.Command.ScriptId == 79)
            {
                if (v.Command.AbilityId == BattleAbilityId.WhiteDraw || (!v.Caster.IsPlayer && v.Command.Data.aa.Vfx2 == (ushort)v.Command.AbilityId))
                {
                    if (v.Target.IsUnderAnyStatus(TranceSeekStatus.Dragon) || v.Caster.IsUnderStatus(BattleStatus.Trance))
                    {
                        int HealAmount = v.Target.HpDamage / 2;
                        foreach (BattleUnit battleUnit in BattleState.EnumerateUnits())
                            if (battleUnit.IsPlayer && battleUnit.IsTargetable && !battleUnit.IsUnderAnyStatus(BattleStatus.Death | BattleStatus.Petrify))
                            {
                                battleUnit.CurrentHp = Math.Max(battleUnit.CurrentHp + (uint)HealAmount, 0);
                                btl2d.Btl2dStatReq(battleUnit.Data, -HealAmount, 0);
                            }
                    }
                }
            }
            else if (v.Command.ScriptId == 130)
            {
                if (v.Command.AbilityId == BattleAbilityId.StellarCircle5 && ((v.Caster.CurrentMp + FF9StateSystem.Battle.FF9Battle.aa_data[v.Command.AbilityId].MP) % 10) == 5)
                {
                    v.Target.HpDamage /= 5;
                    HealHP = (int)(v.Target.HpDamage / 4);
                    v.Caster.CurrentHp = Math.Min(v.Caster.CurrentHp + (uint)HealHP, v.Caster.MaximumHp);
                    btl2d.Btl2dStatReq(v.Caster.Data, -HealHP, 0);
                }
            }

            if (v.Caster.HasSupportAbilityByIndex(TranceSeekSupportAbility.Mania)) // SA Mania
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1030, out Dictionary<Int32, Int32> dict))
                {
                    int MpCost = FF9StateSystem.Battle.FF9Battle.aa_data[v.Command.AbilityId].MP;
                    int IdAA = (int)v.Command.AbilityId;
                    if (IdAA % 2 == 0)
                        MpCost *= Math.Max(1, (dict[IdAA] + dict[IdAA + 1] - 2));
                    else
                        MpCost *= Math.Max(1, (dict[IdAA] + dict[IdAA - 1] - 2));

                    v.Target.HpDamage += (v.Target.HpDamage * MpCost) / 100;
                }
            }

            if (v.Target.IsCovering && v.Target.Data.bi.cover_unit.dms_geo_id == 220)
            {
                BattleUnit Mog = new BattleUnit(v.Target.Data.bi.cover_unit);
                if (Mog.HasSupportAbilityByIndex(TranceSeekSupportAbility.MogKiss)) // SA Mog Kiss
                    v.Target.AlterStatus(BattleStatus.Regen);
                if (Mog.HasSupportAbilityByIndex(TranceSeekSupportAbility.MogKiss_Boosted))
                    v.Target.RemoveStatus(BattleStatusConst.AnyNegative &~BattleStatus.Death);
            }
        }

        public static BTL2D_ENT Btl2dReqHeadSymbolMessage(BTL_DATA pBtl, String messageColor, Dictionary<String, String> multiLangMessage, HUDMessage.MessageStyle style, Byte pDelay, SByte customYofs = -16)
        {
            if (!multiLangMessage.TryGetValue(Localization.CurrentDisplaySymbol, out String msg))
                multiLangMessage.TryGetValue(Localization.GetFallbackSymbol(), out msg);
            return Btl2dReqHeadSymbolMessage(pBtl, messageColor, msg, style, pDelay, customYofs);
        }

        public static BTL2D_ENT Btl2dReqHeadSymbolMessage(BTL_DATA pBtl, String messageColor, String message, HUDMessage.MessageStyle style, Byte pDelay, SByte customYofs = -16)
        {
            BTL2D_ENT freeEntry = btl2d.GetFreeEntry(pBtl);

            freeEntry.Type = 3;
            freeEntry.Delay = pDelay;
            freeEntry.CustomColor = messageColor;
            freeEntry.CustomMessage = message;
            freeEntry.CustomStyle = style;

            btl2d.GetIconPosition(pBtl, btl2d.ICON_POS_DEFAULT, out Transform headTransform, out Vector3 _);
            if (headTransform != null)
                freeEntry.trans = headTransform;

            freeEntry.Yofs = customYofs;
            return freeEntry;
        }
    }
}




