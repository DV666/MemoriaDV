using Memoria.Data;
using System.Collections.Generic;
using System;

namespace Memoria.Scripts.TranceSeek
{
    public static class TranceSeekBattleCommand
    {
        public const BattleCommandId Manawell = (BattleCommandId)1000;
        public const BattleCommandId Bandit = (BattleCommandId)1001;
        public const BattleCommandId Larron = (BattleCommandId)1002;
        public const BattleCommandId Oni = (BattleCommandId)1003;
        public const BattleCommandId Sentinel = (BattleCommandId)1015;
        public const BattleCommandId Duel = (BattleCommandId)1016;
        public const BattleCommandId SpellBlade = (BattleCommandId)1017;
        public const BattleCommandId Berserker = (BattleCommandId)1018;
        public const BattleCommandId Alchemy = (BattleCommandId)1019;
        public const BattleCommandId Alchemy2 = (BattleCommandId)1020;
        public const BattleCommandId Engineer = (BattleCommandId)1021;
        public const BattleCommandId DEBUG = (BattleCommandId)1022;
        public const BattleCommandId Again = (BattleCommandId)1023;
        public const BattleCommandId Gyahahah = (BattleCommandId)1024;
        public const BattleCommandId Royalty = (BattleCommandId)1025;
        public const BattleCommandId Attack = (BattleCommandId)1026;
        public const BattleCommandId RoyalGuard = (BattleCommandId)1027;
        public const BattleCommandId Claws = (BattleCommandId)1028;
        public const BattleCommandId Kutrol = (BattleCommandId)1029;
        public const BattleCommandId Komrade = (BattleCommandId)1030;
        public const BattleCommandId Komrade2 = (BattleCommandId)1031;
        public const BattleCommandId Witchcraft = (BattleCommandId)1032;
        public const BattleCommandId Absorb = (BattleCommandId)1033;
        public const BattleCommandId Absorb2 = (BattleCommandId)1034;
        public const BattleCommandId Digest = (BattleCommandId)1035;
        public const BattleCommandId Idea = (BattleCommandId)1036;
        public const BattleCommandId Eureka = (BattleCommandId)1037;
        public const BattleCommandId AttackBaku2 = (BattleCommandId)1038;
        public const BattleCommandId AttackBaku3 = (BattleCommandId)1039;
        public const BattleCommandId AttackBaku4 = (BattleCommandId)1040;
        public const BattleCommandId AttackBaku5 = (BattleCommandId)1041;
        public const BattleCommandId AttackBaku6 = (BattleCommandId)1042;
        public const BattleCommandId AttackBaku7 = (BattleCommandId)1043;
        public const BattleCommandId AttackBaku8 = (BattleCommandId)1044;
        public const BattleCommandId AttackBaku9 = (BattleCommandId)1045;
        public const BattleCommandId Hehehehe = (BattleCommandId)1046;
        public const BattleCommandId HEHEHEHE = (BattleCommandId)1047;
        public const BattleCommandId Praise = (BattleCommandId)1048;
        public const BattleCommandId Kupo = (BattleCommandId)1049;
        public const BattleCommandId MagicWeapon_Weak = (BattleCommandId)1050;
        public const BattleCommandId MagicWeapon_Normal = (BattleCommandId)1051;
        public const BattleCommandId MagicWeapon_Strong = (BattleCommandId)1052;
        public const BattleCommandId Metronome = (BattleCommandId)1053;
        public const BattleCommandId Metronome2 = (BattleCommandId)1054;
        public const BattleCommandId Throw = (BattleCommandId)1055;
        public const BattleCommandId Transcendent = (BattleCommandId)1056;
        public const BattleCommandId Monster = (BattleCommandId)1111;
        public const BattleCommandId AttackInfused0 = (BattleCommandId)2000;
        public const BattleCommandId AttackInfused1 = (BattleCommandId)2001;
        public const BattleCommandId AttackInfused2 = (BattleCommandId)2002;
        public const BattleCommandId AttackInfused3 = (BattleCommandId)2003;
        public const BattleCommandId AttackInfused4 = (BattleCommandId)2004;
        public const BattleCommandId AttackInfused5 = (BattleCommandId)2005;
        public const BattleCommandId AttackInfused6 = (BattleCommandId)2006;
        public const BattleCommandId AttackInfused7 = (BattleCommandId)2007;
        public const BattleCommandId AttackInfused8 = (BattleCommandId)2008;
        public const BattleCommandId AttackInfused9 = (BattleCommandId)2009;
        public const BattleCommandId AttackInfused10 = (BattleCommandId)2010;
        public const BattleCommandId AttackInfused11 = (BattleCommandId)2011;
        public const BattleCommandId AttackInfused12 = (BattleCommandId)2012;
        public const BattleCommandId AttackInfused13 = (BattleCommandId)2013;
        public const BattleCommandId AttackInfused14 = (BattleCommandId)2014;
        public const BattleCommandId AttackInfused15 = (BattleCommandId)2015;

        public static Dictionary<String, String> SwdArtCMDNameVanilla = new Dictionary<String, String>
        {
            { "US", "Swd Art" },
            { "UK", "Swd Art" },
            { "JP", "剣技" },
            { "ES", "Esgrima" },
            { "FR", "Escrime" },
            { "GR", "Schwert" },
            { "IT", "Gladius" }
        };

        public static Dictionary<String, String> SeikenCMDNameVanilla = new Dictionary<String, String>
        {
            { "US", "Seiken" },
            { "UK", "Seiken" },
            { "JP", "聖剣技" },
            { "ES", "Ira santa" },
            { "FR", "Lame Sainte" },
            { "GR", "Hl.-Schwt." },
            { "IT", "Sanctum" }
        };

        public static Dictionary<String, String> SeikenPlusCMDNameVanilla = new Dictionary<String, String>
        {
            { "US", "Seiken+" },
            { "UK", "Seiken+" },
            { "JP", "聖剣技+" },
            { "ES", "Ira santa+" },
            { "FR", "Lame Bénie" },
            { "GR", "Hl.-Schwt.+" },
            { "IT", "Sanctum+" }
        };
    }
}
