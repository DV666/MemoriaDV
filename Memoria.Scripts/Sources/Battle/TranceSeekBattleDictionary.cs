using Memoria.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static BTL_DATA;

namespace Memoria.Scripts.TranceSeek
{
    public static class TranceSeekBattleDictionary
    {
        public static Boolean IsHardcore => FF9StateSystem.EventState.gEventGlobal[1407] > 0;

        public static Boolean Init = false;

        public static Dictionary<BTL_DATA, TranceSeekFighterState> States = new Dictionary<BTL_DATA, TranceSeekFighterState>();

        public static Dictionary<CharacterId, TranceSeekCharacterState> CharacterStates = new Dictionary<CharacterId, TranceSeekCharacterState>();

        public static TranceSeekFighterState GetState(BTL_DATA btl)
        {
            if (!States.TryGetValue(btl, out var state))
            {
                state = new TranceSeekFighterState();
                States[btl] = state;
            }

            if (btl.bi.player != 0)
                state.PlayerIndex = (CharacterId)btl.bi.slot_no;

            return state;
        }

        public static TranceSeekCharacterState GetCharacterState(CharacterId charId)
        {
            if (!CharacterStates.TryGetValue(charId, out var state))
            {
                state = new TranceSeekCharacterState(charId);
                CharacterStates[charId] = state;
            }

            return state;
        }

        public static Dictionary<Int32, Int32> GetOrCreateScriptDict(int dictId)
        {
            if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(dictId, out Dictionary<Int32, Int32> dict))
            {
                dict = new Dictionary<Int32, Int32>();
                FF9StateSystem.EventState.gScriptDictionary.Add(dictId, dict);
            }
            return dict;
        }

        public static int GetScriptDictValue(int dictId, int key, int defaultValue = 0)
        {
            if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(dictId, out Dictionary<Int32, Int32> dict))
                if (dict.TryGetValue(key, out int val))
                    return val;

            return defaultValue;
        }

        public static void SetScriptDictValue(int dictId, int key, int value)
        {
            GetOrCreateScriptDict(dictId)[key] = value;
        }

        public static int GetCharacterDictValue(CharacterId charId, int key, int defaultValue = 0)
        {
            return GetScriptDictValue(2000 + (int)charId, key, defaultValue);
        }

        public static void SetCharacterDictValue(CharacterId charId, int key, int value)
        {
            SetScriptDictValue(2000 + (int)charId, key, value);
        }

        public static bool ImmuneStatusPlayer = Configuration.Mod.FolderNames.Contains("TranceSeek/Options/ImmuneStatusPlayer");

        public static int TypeAttack // 1 = Physical ; 2 = Magic
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1002, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(5, out int typeattackvalue))
                        return typeattackvalue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1002, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1002, dictbattle);
                }

                dictbattle[5] = value;
            }
        }

        public static int CanCover
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(6, out int canCoverValue))
                        return canCoverValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1000, dictbattle);
                }

                dictbattle[6] = value;
            }
        }

        public static int RefreshCacheStat
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(11, out int refreshcachevalue))
                        return refreshcachevalue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1000, dictbattle);
                }

                dictbattle[11] = value;
            }
        }

        public static int MagicWeapon
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1050, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(0, out int MagicWeaponValue))
                        return MagicWeaponValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1050, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1050, dictbattle);
                }

                dictbattle[0] = value;
            }
        }

        public static int CommandPower
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1002, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(10, out int CommandPowerValue))
                        return CommandPowerValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1002, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1002, dictbattle);
                }

                dictbattle[10] = value;
            }
        }

        public static int CommandMPCost
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1002, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(11, out int CommandMPCostValue))
                        return CommandMPCostValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1002, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1002, dictbattle);
                }

                dictbattle[11] = value;
            }
        }
    }

    public static class TranceSeekExtensions
    {
        public static TranceSeekFighterState State(this BattleUnit unit)
        {
            return TranceSeekBattleDictionary.GetState(unit.Data);
        }

        public static TranceSeekFighterState State(this BTL_DATA btl)
        {
            return TranceSeekBattleDictionary.GetState(btl);
        }

        public static TranceSeekCharacterState State(this PLAYER player)
        {
            return TranceSeekBattleDictionary.GetCharacterState(player.Index);
        }

        public static TranceSeekCharacterState State(this CharacterId charId)
        {
            return TranceSeekBattleDictionary.GetCharacterState(charId);
        }

        public static TranceSeekFighterState CasterState(this BattleCalculator calc)
        {
            return TranceSeekBattleDictionary.GetState(calc.Caster.Data);
        }

        public static TranceSeekFighterState TargetState(this BattleCalculator calc)
        {
            return TranceSeekBattleDictionary.GetState(calc.Target.Data);
        }

    }

    public class ZidanePassives
    {
        public int Dodge { get; set; }
        public int Critical { get; set; }

        public Boolean EyeOfTheThief { get; set; }
        public int MasterThief { get; set; }
        public int DaggerAttack { get; set; }
        public RegularItem FirstItemMug { get; set; }
        public RegularItem SecondItemMug { get; set; }
        public int ItemMugMasterThief { get; set; }
        public int MugPlus { get; set; }
        public int StealGil { get; set; }
        public int Flexible { get; set; }
        public int FlexibleLvl
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(5, out int flexibleValue))
                        return flexibleValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1000, dictbattle);
                }

                dictbattle[5] = value;
            }
        }

        // For switching model in battle (Thief! and Bandit! mechanic)
        public GameObject OriginalModel { get; set; }
        public GameObject AltModel { get; set; }
        public GameObject OriginalTranceModel { get; set; }
        public GameObject AltTranceModel { get; set; }
    }

    public class ViviPassives
    {
        public int Focus { get; set; }
        public int NumberTargets { get; set; }
        public Boolean TriggerOneTime { get; set; }
        public BattleAbilityId PreviousSpell { get; set; }
    }

    public class SteinerPassives
    {
        public int PlutoStackUsed { get; set; }
        public int PlutoStackRemain { get; set; }
        public Boolean TriggerOneTime { get; set; }
        public int SteinerEnchantedBlade { get; set; } // Need to be replace with infused weapon ?
        public Boolean Sentinel { get; set; }

        public int Duelist
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(4, out int duelistValue))
                        return duelistValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1000, dictbattle);
                }

                dictbattle[4] = value;
            }
        }

        public int Authority
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(1, out int duelistValue))
                        return duelistValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1000, dictbattle);
                }

                dictbattle[1] = value;
            }
        }
    }

    public class EikoPassives
    {
        public int NumberTargets { get; set; }
        public GameObject ModelMoug { get; set; }
        public Animation AnimationMoug { get; set; }

        public int StateMoug { get; set; }
    }

    public class BeatrixPassives
    {
        public int StackCMD { get; set; }
        //public int MagicDummied { get; set; }
        public int Braver
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(2, out int braverValue))
                        return braverValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1000, dictbattle);
                }

                dictbattle[2] = value;
            }
        }
        public Boolean RedemptionTrigger { get; set; }
    }

    public class AmarantPassives
    {
        public Boolean Duel { get; set; }
    }

    public class CinnaPassives
    {
        public int InventionCoolDown { get; set; }
        public int SpringBoots { get; set; }
    }

    public class BlankPassives
    {
        public RegularItem SoakedBlade { get; set; }
        public int SecretIngredient { get; set; }

        public int MasterOfAlchemy
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(3, out int alchemyValue))
                        return alchemyValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1000, dictbattle);
                }

                dictbattle[3] = value;
            }
        }

    }
    public class MarcusPassives
    {
        public int OniProgress // TODO !
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(14, out int alchemyValue))
                        return alchemyValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1000, dictbattle);
                }

                dictbattle[14] = value;
            }
        }

        public int CursedBlood { get; set; }
        public Boolean LifeOrDeath { get; set; }
    }

    public class BakuPassives
    {
        public Boolean Peuh { get; set; }
        public Boolean ThatsAll { get; set; }
        public int InTopForm { get; set; }
    }


    public class GeneralPassives
    {
        public int Critical { get; set; }
        public int TargetCount { get; set; }
    }

    public class MonsterMechanics
    {
        public int CellularReaction { get; set; } // Meltigemini Mechanic
        public int Special2 { get; set; }
        public Boolean HPBoss10000 { get; set; }
        public Boolean HPBoss10000_UpdateBestiary { get; set; }

        public uint DurationDeadlyStatus { get; set; }
        public int NerfGravity { get; set; }
        public Boolean NoDodge { get; set; }
        public Boolean OverTrance { get; set; }

        // Scan, ATB and HPBar mechanic

        public HUDMessageChild HPGreenBarHUD { get; set; }
        public HUDMessageChild HPRedBarHUD { get; set; }
        public HUDMessageChild ATBGreenBarHUD { get; set; }
        public HUDMessageChild ATBFrameHUD { get; set; }
        public UInt32 HPBarValue { get; set; }
        public Boolean HPBarHidden { get; set; }
        public Boolean TriggerHPHUDOneTime { get; set; }
        public Boolean MarkOfDeath { get; set; }
        public SHPEffect MarkOfDeath_SHP { get; set; }
        public Boolean Statufication { get; set; }
        public Boolean TroubleOnBoss { get; set; }
    }

    public class StackBreakOrUpStatuses
    {
        public int Strength { get; set; }
        public int Magic { get; set; }
        public int PDefence { get; set; }
        public int MDefence { get; set; }
    }

    public class SpecialSAEffects
    {
        public int SentinelDuel { get; set; }
        public int LastStand { get; set; }
        public int Instinct { get; set; }
        public int HealHP { get; set; }
        public int HealMP { get; set; }
        public int CriticalHit100 { get; set; }
        public int OneTriggerSOS { get; set; }
        public int NewMaximumHP { get; set; }
        public int NewMaximumMP { get; set; }
        public Boolean Invigorating { get; set; }
        public int Propagation { get; set; }
        public SPSEffect VeilMystic { get; set; }
    }

    public class SpecialItemEffects
    {
        public int EmergencySatchel { get; set; }
        public int MagicalSatchel { get; set; }
        public int MechanicalArmor { get; set; }
        public uint JabberworkCrestCooldown { get; set; }
    }

    public class NewEffectElements
    {
        public ElementSet WeaponNewElement { get; set; } = new ElementSet();
        public BattleStatus WeaponNewStatus { get; set; } = 0;
        public string[] CMDVanillaName { get; set; }
        public int WeaponInfusedCooldown { get; set; }

        public void ClearWeaponInfusion()
        {
            WeaponNewElement.Clear();
            WeaponNewStatus = 0;
            WeaponInfusedCooldown = 0;
        }
    }

    public class RollbackData
    {
        public Boolean IsSaved { get; set; }
        public uint CurrentHp { get; set; }
        public uint CurrentMp { get; set; }
        public byte Strength { get; set; }
        public byte Magic { get; set; }
        public byte Will { get; set; }
        public int PhysicalDefence { get; set; }
        public int PhysicalEvade { get; set; }
        public int MagicDefence { get; set; }
        public int MagicEvade { get; set; }
        public byte Trance { get; set; }

        public BattleStatus SavedStatus { get; set; }
    }

    public class TranceSeekCharacterState
    {
        // Dict depending on the formula 2000 + CharId

        public CharacterId PlayerIndex { get; set; } = CharacterId.NONE;

        public TranceSeekCharacterState(CharacterId charId = CharacterId.NONE)
        {
            PlayerIndex = charId;
        }

        public int GetCharDict(int key, int defaultValue = 0)
        {
            return TranceSeekBattleDictionary.GetCharacterDictValue(PlayerIndex, key, defaultValue);
        }

        public void SetCharDict(int key, int value)
        {
            TranceSeekBattleDictionary.SetCharacterDictValue(PlayerIndex, key, value);
        }
        public int InfusedWeapon
        {
            get => GetCharDict(0);
            set => SetCharDict(0, value);
        }
        public int Anastrophe_NewHPValue
        {
            get => GetCharDict(1);
            set => SetCharDict(1, value);
        }
        public int Anastrophe_NewMPValue
        {
            get => GetCharDict(2);
            set => SetCharDict(2, value);
        }
        public int Anastrophe_LevelValue
        {
            get => GetCharDict(3);
            set => SetCharDict(3, value);
        }
        public int ExpMargin
        {
            get => GetCharDict(4);
            set => SetCharDict(4, value);
        }

        public int SoulCurrentMonster
        {
            get => GetCharDict(5);
            set => SetCharDict(5, value);
        }

        public int SoulChance
        {
            get => GetCharDict(6);
            set => SetCharDict(6, value);
        }
    }

    public class TranceSeekFighterState : TranceSeekCharacterState
    {
        // General Dict

        public ZidanePassives Zidane { get; set; } = new ZidanePassives();
        public ViviPassives Vivi { get; set; } = new ViviPassives();
        public SteinerPassives Steiner { get; set; } = new SteinerPassives();
        public AmarantPassives Amarant { get; set; } = new AmarantPassives();
        public EikoPassives Eiko { get; set; } = new EikoPassives();
        public BeatrixPassives Beatrix { get; set; } = new BeatrixPassives();
        public BlankPassives Blank { get; set; } = new BlankPassives();
        public CinnaPassives Cinna { get; set; } = new CinnaPassives();
        public MarcusPassives Marcus { get; set; } = new MarcusPassives();
        public BakuPassives Baku { get; set; } = new BakuPassives();

        public GeneralPassives General { get; set; } = new GeneralPassives();

        public MonsterMechanics Monster { get; set; } = new MonsterMechanics();
        public StackBreakOrUpStatuses StackStatus { get; set; } = new StackBreakOrUpStatuses();
        public SpecialSAEffects SpecialSA { get; set; } = new SpecialSAEffects();
        public SpecialItemEffects SpecialItem { get; set; } = new SpecialItemEffects();
        public NewEffectElements EffectElement { get; set; } = new NewEffectElements();

        public Dictionary<BattleStatus, int> ProtectStatus { get; set; } = new Dictionary<BattleStatus, int>();
        public int AbsorbElement { get; set; }
        public List<WEAPON_MODEL> AdditionalModel { get; set; } = new List<WEAPON_MODEL>();

        public RollbackData Rollback { get; set; } = new RollbackData();

        public Boolean TriggerSPSResistStatus { get; set; }
        public Boolean IsBackAttack { get; set; }
        public Boolean PreventTranceSFX { get; set; }
        public int DragonChanceProc { get; set; }
        public WEAPON_MODEL Mascot { get; set; }
        public Boolean Invincible { get; set; }
        public Boolean ImmuneSteal { get; set; }
        public Boolean DodgeALL { get; set; }
        public Boolean FreezeAltEffect { get; set; } // For ice monsters or LunarCrown
        public int MascotCooldown { get; set; }
        public uint CasterHP_WhiteWind { get; set; }
        public Boolean OverloadEndCalled { get; set; }
        public Boolean DragonAlreadyConsumed { get; set; }
        public Boolean ImmuneDeath { get; set; }
        public Boolean ImmuneDirectHP { get; set; }

        public SPSEffect PolaritySPS { get; set; }

        public BTL_DATA CasterScanga { get; set; }

        public int PreviousMPCostFactor { get; set; }
        public int MagicLampCooldown { get; set; }


        public int CantKill
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1002, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(1, out int cantKillValue))
                        return cantKillValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1002, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1002, dictbattle);
                }

                dictbattle[1] = value;
            }
        }

        public int GeirskögulDragon
        {
            get
            {
                if (FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                    if (dictbattle.TryGetValue(13, out int cantKillValue))
                        return cantKillValue;

                return 0;
            }
            set
            {
                if (!FF9StateSystem.EventState.gScriptDictionary.TryGetValue(1000, out Dictionary<Int32, Int32> dictbattle))
                {
                    dictbattle = new Dictionary<Int32, Int32>();
                    FF9StateSystem.EventState.gScriptDictionary.Add(1000, dictbattle);
                }

                dictbattle[13] = value;
            }
        }

        public int SuperCheat { get; set; }
    }
    /*
    public static Dictionary<BTL_DATA, Int32[]> ZidanePassive = new Dictionary<BTL_DATA, Int32[]>();
    // [0] => Dodge ; [1] => Critical ; [2] => Eye of the thief ; [3] => Master Thief ; [4] => Dagger Attack ; [5] => FirstItemMug ; [6] => SecondItemMug ; [7] => Mug+ ; [8] => Steal Gil ; [9] => Flexible
    // [10] => FirstItemMugMT ; [11] => SecondItemMugMT

    public static Dictionary<BTL_DATA, Int32[]> ViviPassive = new Dictionary<BTL_DATA, Int32[]>(); // [0] => Focus ; [1] => NumberTargets ; [2] => TriggerOneTime
    public static Dictionary<BTL_DATA, BattleAbilityId> ViviPreviousSpell = new Dictionary<BTL_DATA, BattleAbilityId>();

    public static Dictionary<BTL_DATA, Int32[]> FreyaPassive = new Dictionary<BTL_DATA, Int32[]>(); // [0] => DragonChanceStack
    public static Dictionary<BTL_DATA, Int32[]> SteinerPassive = new Dictionary<BTL_DATA, Int32[]>(); // [0] => StackCMD ; [1] => StackCMD ; [2] => TriggerOneTime
    public static Dictionary<BTL_DATA, Int32[]> BeatrixPassive = new Dictionary<BTL_DATA, Int32[]>(); // [0] => StackCMD ; [1] => Magic (Dummied) ; [2] => Bravoure ; [3] => TargetCount

    public static Dictionary<BTL_DATA, Dictionary<BattleStatus, Int32>> ProtectStatus = new Dictionary<BTL_DATA, Dictionary<BattleStatus, Int32>>();
    public static Dictionary<BTL_DATA, Int32> AbsorbElement = new Dictionary<BTL_DATA, Int32>();
    public static Dictionary<BTL_DATA, GameObject> AdditionalModel = new Dictionary<BTL_DATA, GameObject>();
    public static Dictionary<BTL_DATA, Int32[]> StackBreakOrUpStatus = new Dictionary<BTL_DATA, Int32[]>();
    // [0] => StackStrength ; [1] => StackMagic ; [2] => StackArmor ; [3] => StackMental

    public static Dictionary<BTL_DATA, Int32[]> MonsterMechanic = new Dictionary<BTL_DATA, Int32[]>();
    // [0] => Trance Activated ; [1] => Special1 ; [2] => Special2 ; [3] => HPBoss10000? ; [4] => ResistStatusEasyKill ; [5] => NerfGravity ; [6] => NoDodge

    public static Dictionary<BTL_DATA, Int32[]> SpecialSAEffect = new Dictionary<BTL_DATA, Int32[]>();
    // [0] => Sentinel/Duel ; [1] => LastStand ; [2] => Instinct ; [3] => PreventTranceSFX ; [4] => Mode EX ; [5] => HealHP ; [6] => HealMP ; [7] => TargetCount ; [8] => SpringBoots ; [9] => CriticalHit100 ;
    // [10] => SteinerEnchantedBlade ; [11] => Peuh! ; [12] => That's all ; [13] => In top form! ; [14] => OneTriggerSOS ; [15] => NewMaximumHP ; [16] => NewMaximumMP

    public static Dictionary<BTL_DATA, Int32[]> SpecialItemEffect = new Dictionary<BTL_DATA, Int32[]>();
    // [0] => Emergency Satchel ; [1] => Magical Satchel

    public static Dictionary<BTL_DATA, Int32[]> NewEffectElement = new Dictionary<BTL_DATA, Int32[]>(); // 0 = None, 1 = Weak, 2 = Half, 4 = Immune, 8 = Absorb
    // [0] => Poison ; [1] => Gravity

    public static Dictionary<BTL_DATA, Int32[]> RollBackStats = new Dictionary<BTL_DATA, Int32[]>();
    public static Dictionary<BTL_DATA, Boolean> TriggerSPSResistStatus = new Dictionary<BTL_DATA, Boolean>();
    public static Dictionary<BTL_DATA, BattleStatus> RollBackBattleStatus = new Dictionary<BTL_DATA, BattleStatus>();

    public static Dictionary<BTL_DATA, Boolean> IsBackAttack = new Dictionary<BTL_DATA, Boolean>(); // [TODO] To delete when get fixed on Memoria.
    */
}
