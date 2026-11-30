using Assets.Scripts.Common;
using Assets.Sources.Scripts.UI.Common;
using FF9;
using Memoria.Assets;
using Memoria.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Memoria.Scripts.TranceSeek
{
    public static class TranceSeekDebug
    {
#if DEV_TS
        public class TranceSeekDebugMenu : MonoBehaviour
        {
            private bool _showMenu = false;
            private Rect _windowRect = new Rect(50, 50, 250, 550);
            public static bool _isDebugMenuCalled = false;
            public static int MegaCheat = 0;

            private bool _showDifficultyMenu = false;
            private Rect _difficultyWindowRect = new Rect(310, 50, 350, 450);

            private bool _showBattleMenu = false;
            private Rect _battleWindowRect = new Rect(310, 50, 520, 680);
            private int _unitSubTab = 0;
            private Vector2 _unitMainScrollPos = Vector2.zero;
            private int _heroPassiveTab = 0;
            private readonly string[] _heroPassiveNames = { "Zidane", "Vivi", "Steiner", "Eiko", "Beatrix", "Amarant", "Cinna", "Blank", "Marcus", "Baku" };

            private bool _showEventMenu = false;
            private Rect _eventWindowRect = new Rect(310, 50, 600, 500);
            private int _eventMenuTab = 0;
            private int _selectedGlobalKey = 0;
            private Vector2 _eventScrollPos = Vector2.zero;
            private int _selectedOuterKey = -1;

            private int _selectedGlobalVarType = 0;
            private readonly string[] _globalVarTypes = { "Bit (Boolean)", "UInt8 (Byte)", "Int8 (SByte)", "UInt16", "Int16", "UInt24", "Int24" };
            private string _newOuterKeyStr = "";
            private string _newInnerKeyStr = "";
            private string _newInnerValStr = "0";

            private bool _showAbilitiesMenu = false;
            private Rect _abilitiesWindowRect = new Rect(310, 50, 480, 390);

            private bool _showItemsMenu = false;
            private Rect _itemsWindowRect = new Rect(310, 50, 480, 250);

            private int _itemsMenuTab = 0;
            private int _currentImportantItemIndex = 0;
            private string _searchImportantItemIdStr = "";

            private bool _showLearningMenu = false;
            private Rect _learningWindowRect = new Rect(310, 50, 520, 800);
            private int _learningMenuTab = 0;
            private int _currentLearningCharIndex = 0;
            private Vector2 _learningScrollPos = Vector2.zero;

            private int _battleMenuTab = 0;
            private int _currentUnitIndex = 0;
            private int _currentAttackIndex = 0;
            private string _searchAttackIdStr = "";
            private int _selectedMonsterTypeIndex = -1;

            private int _forceTargetId = 15;
            private bool _showForceTargetDropdown = false;
            private Vector2 _forceTargetScrollPos = Vector2.zero;

            private int _forceCasterId = -1;
            private bool _showForceCasterDropdown = false;
            private Vector2 _forceCasterScrollPos = Vector2.zero;
            private bool _useCounterScript = false;

            private BattleUnit _lastEncounterFirstUnit = null;
            private readonly string[] _slotTooltips = {
                "Venom, Poison, Sleep, Haste, Slow", // Slot 0
                "Heat, Freeze, Reflect",             // Slot 1
                "Silence",                           // Slot 2
                "Blind",                             // Slot 3
                "Trouble, Berserk",                  // Slot 4
                "Doom, Gradual Petrify"              // Slot 5
            };

            private btlseq.btlseqinstance _cachedSeqReader;
            private BTL_SCENE _cachedScene;
            private string _cachedBtlName;

            private int _currentAbilityIndex = 0;
            private string _searchAbilityIdStr = "";

            private int _currentItemIndex = 0;
            private int _itemQuantityToAdd = 1;
            private string _searchItemIdStr = "";

            private bool _showFieldMenu = false;
            private Rect _fieldWindowRect = new Rect(310, 50, 500, 750);
            private Vector2 _fieldScrollPos = Vector2.zero;
            private int _currentActorIndex = 0;
            private FieldMapActor[] _cachedActors = null;
            private Dictionary<Actor, ushort> _originalIdles = new Dictionary<Actor, ushort>();
            private FieldMapActor _lastTintedFma = null;
            private bool _enableTint = true;
            private Dictionary<Renderer, Color> _originalColors = new Dictionary<Renderer, Color>();
            private string _posX = "0", _posY = "0", _posZ = "0";
            private string _rotY = "0";
            private string _customAnimIdInput = "0";
            private string _lastPlayedAnimInfo = "Aucune";
            private string _actorShaderInput = "PSX/FieldMapActor";
            private string _lastReadShader = "Inconnu";

            private int _fieldMenuTab = 0;
            private bool _isCameraDragMode = false;
            private float _targetCamX = 0f;
            private float _targetCamY = 0f;

            private string _camInputX = "0";
            private string _camInputY = "0";
            private string _camInputDuration = "30";
            private string _camInputType = "8";

            private bool _showLangMenu = false;
            private Rect _langWindowRect = new Rect(310, 50, 300, 200);
            private bool _showLangDropdown = false;
            private Vector2 _langScrollPos = Vector2.zero;

            private bool _showTriggerBattleMenu = false;
            private Rect _triggerBattleWindowRect = new Rect(310, 50, 300, 200);
            private string _battleIdStr = "0";
            private string _battleGroupStr = "0";

            private bool _showTeleportFieldMenu = false;
            private Rect _teleportFieldWindowRect = new Rect(310, 50, 320, 240);
            private string _teleportFieldIdStr = "100";
            private string _teleportScenarioCounterStr = "0";

            private int _selectedMapVarKey = 0;
            private int _selectedLocalVarKey = 0;
            private int _currentObjIndex = 0;

            private Dictionary<string, string> _statTextCache = new Dictionary<string, string>();

            private int _statusMode = 0;
            private readonly string[] _statusModeNames = { "<color=#55FF55>Current Status</color>", "<color=#FFFF55>Permanent Status</color>", "<color=#FF5555>Resist Status</color>" };
            private Vector2 _statusScrollPos = Vector2.zero;
            private bool _enableTransformEdit = false;

            private Dictionary<int, List<Transform>> _unitBonesVisuals = new Dictionary<int, List<Transform>>();
            private int _boneColorIndex = 0;
            private readonly Color[] _boneColors = { Color.yellow, Color.white, Color.red, Color.cyan };
            private readonly string[] _boneColorNames = { "<color=yellow>Jaune</color>", "<color=white>Blanc</color>", "<color=red>Rouge</color>", "<color=#00FFFF>Bleu</color>" };
            private float _boneTextSize = 24f;

            private static readonly KeyValuePair<string, BattleStatus>[] _statusList = new KeyValuePair<string, BattleStatus>[]
            {
                new KeyValuePair<string, BattleStatus>("ArmorBreak", BattleStatus.CustomStatus3),
                new KeyValuePair<string, BattleStatus>("ArmorUp", BattleStatus.CustomStatus7),
                new KeyValuePair<string, BattleStatus>("AutoLife", BattleStatus.AutoLife),
                new KeyValuePair<string, BattleStatus>("Berserk", BattleStatus.Berserk),
                new KeyValuePair<string, BattleStatus>("Blind", BattleStatus.Blind),
                new KeyValuePair<string, BattleStatus>("Bulwark", BattleStatus.CustomStatus13),
                new KeyValuePair<string, BattleStatus>("Charm", BattleStatus.CustomStatus23),
                new KeyValuePair<string, BattleStatus>("Confuse", BattleStatus.Confuse),
                new KeyValuePair<string, BattleStatus>("Death", BattleStatus.Death),
                new KeyValuePair<string, BattleStatus>("Defend", BattleStatus.Defend),
                new KeyValuePair<string, BattleStatus>("Doom", BattleStatus.Doom),
                new KeyValuePair<string, BattleStatus>("Dragon", BattleStatus.CustomStatus9),
                new KeyValuePair<string, BattleStatus>("EasyKill", BattleStatus.EasyKill),
                new KeyValuePair<string, BattleStatus>("Float", BattleStatus.Float),
                new KeyValuePair<string, BattleStatus>("Freeze", BattleStatus.Freeze),
                new KeyValuePair<string, BattleStatus>("GradualPetrify", BattleStatus.GradualPetrify),
                new KeyValuePair<string, BattleStatus>("Haste", BattleStatus.Haste),
                new KeyValuePair<string, BattleStatus>("Heat", BattleStatus.Heat),
                new KeyValuePair<string, BattleStatus>("Jump", BattleStatus.Jump),
                new KeyValuePair<string, BattleStatus>("MagicBreak", BattleStatus.CustomStatus2),
                new KeyValuePair<string, BattleStatus>("MagicUp", BattleStatus.CustomStatus6),
                new KeyValuePair<string, BattleStatus>("MechanicalArmor", BattleStatus.CustomStatus11),
                new KeyValuePair<string, BattleStatus>("MentalBreak", BattleStatus.CustomStatus4),
                new KeyValuePair<string, BattleStatus>("MentalUp", BattleStatus.CustomStatus8),
                new KeyValuePair<string, BattleStatus>("Mini", BattleStatus.Mini),
                new KeyValuePair<string, BattleStatus>("PerfectCrit", BattleStatus.CustomStatus15),
                new KeyValuePair<string, BattleStatus>("PerfectDodge", BattleStatus.CustomStatus14),
                new KeyValuePair<string, BattleStatus>("Petrify", BattleStatus.Petrify),
                new KeyValuePair<string, BattleStatus>("Poison", BattleStatus.Poison),
                new KeyValuePair<string, BattleStatus>("PowerBreak", BattleStatus.CustomStatus1),
                new KeyValuePair<string, BattleStatus>("PowerUp", BattleStatus.CustomStatus5),
                new KeyValuePair<string, BattleStatus>("Protect", BattleStatus.Protect),
                new KeyValuePair<string, BattleStatus>("Provok", BattleStatus.CustomStatus22),
                new KeyValuePair<string, BattleStatus>("Rage", BattleStatus.CustomStatus19),
                new KeyValuePair<string, BattleStatus>("Redemption", BattleStatus.CustomStatus12),
                new KeyValuePair<string, BattleStatus>("Reflect", BattleStatus.Reflect),
                new KeyValuePair<string, BattleStatus>("Regen", BattleStatus.Regen),
                new KeyValuePair<string, BattleStatus>("Runic", BattleStatus.CustomStatus20),
                new KeyValuePair<string, BattleStatus>("Shell", BattleStatus.Shell),
                new KeyValuePair<string, BattleStatus>("Silence", BattleStatus.Silence),
                new KeyValuePair<string, BattleStatus>("SilenceEasyKill", BattleStatus.CustomStatus18),
                new KeyValuePair<string, BattleStatus>("Sleep", BattleStatus.Sleep),
                new KeyValuePair<string, BattleStatus>("SleepEasyKill", BattleStatus.CustomStatus17),
                new KeyValuePair<string, BattleStatus>("Slow", BattleStatus.Slow),
                new KeyValuePair<string, BattleStatus>("Special", BattleStatus.CustomStatus21),
                new KeyValuePair<string, BattleStatus>("Stop", BattleStatus.Stop),
                new KeyValuePair<string, BattleStatus>("Trance", BattleStatus.Trance),
                new KeyValuePair<string, BattleStatus>("Trouble", BattleStatus.Trouble),
                new KeyValuePair<string, BattleStatus>("Vanish", BattleStatus.Vanish),
                new KeyValuePair<string, BattleStatus>("Venom", BattleStatus.Venom),
                new KeyValuePair<string, BattleStatus>("Vieillissement", BattleStatus.CustomStatus16),
                new KeyValuePair<string, BattleStatus>("Virus", BattleStatus.Virus),
                new KeyValuePair<string, BattleStatus>("Zombie", BattleStatus.Zombie),
                new KeyValuePair<string, BattleStatus>("ZombieArmor", BattleStatus.CustomStatus10)
            };

            private int _elementMode = 0;
            private readonly string[] _elementModeNames = { "<color=#FF5555>Weak Element</color>", "<color=#55FF55>Half Element</color>", "<color=#5555FF>Guard Element</color>", "<color=#55FFFF>Absorb Element</color>", "<color=#FF55FF>Bonus Element</color>" };
            private Vector2 _elementScrollPos = Vector2.zero;

            private static readonly KeyValuePair<string, ElementToken>[] _elementList = new KeyValuePair<string, ElementToken>[]
                        {
                new KeyValuePair<string, ElementToken>("Fire", ElementToken.Fire),
                new KeyValuePair<string, ElementToken>("Cold", ElementToken.Cold),
                new KeyValuePair<string, ElementToken>("Thunder", ElementToken.Thunder),
                new KeyValuePair<string, ElementToken>("Earth", ElementToken.Earth),
                new KeyValuePair<string, ElementToken>("Aqua", ElementToken.Aqua),
                new KeyValuePair<string, ElementToken>("Wind", ElementToken.Wind),
                new KeyValuePair<string, ElementToken>("Holy", ElementToken.Holy),
                new KeyValuePair<string, ElementToken>("Darkness", ElementToken.Darkness),
                new KeyValuePair<string, ElementToken>("<color=#B266FF>Poison</color>", TranceSeekElement.Poison),
                new KeyValuePair<string, ElementToken>("<color=#FF66B2>Gravity</color>", TranceSeekElement.Gravity)
                        };

            private static readonly KeyValuePair<string, EnemyCategoryToken>[] _enemyCategoryList = new KeyValuePair<string, EnemyCategoryToken>[]
            {
                new KeyValuePair<string, EnemyCategoryToken>("Humanoid", EnemyCategoryToken.Humanoid),
                new KeyValuePair<string, EnemyCategoryToken>("Beast", EnemyCategoryToken.Beast),
                new KeyValuePair<string, EnemyCategoryToken>("Devil", EnemyCategoryToken.Devil),
                new KeyValuePair<string, EnemyCategoryToken>("Dragon", EnemyCategoryToken.Dragon),
                new KeyValuePair<string, EnemyCategoryToken>("Undead", EnemyCategoryToken.Undead),
                new KeyValuePair<string, EnemyCategoryToken>("Stone", EnemyCategoryToken.Stone),
                new KeyValuePair<string, EnemyCategoryToken>("Soul", EnemyCategoryToken.Soul),
                new KeyValuePair<string, EnemyCategoryToken>("Flight", EnemyCategoryToken.Flight),
                new KeyValuePair<string, EnemyCategoryToken>("<color=#FFAA00>Giant</color>", TranceSeekEnemyCategory.Giant),
                new KeyValuePair<string, EnemyCategoryToken>("<color=#FF5555>Elite</color>", TranceSeekEnemyCategory.Elite)
            };

            // Battle Analyze
            private class IndexedMonster
            {
                public int BattleId;
                public int MonsterIndex;
                public string Name;
                public uint MaxHP;
                public EnemyCategorySet Categories;
                public ElementSet Weak;
                public ElementSet Half;
                public ElementSet Guard;
                public ElementSet Absorb;
                public BattleStatus ResistStatus;
                public BattleStatus InitialStatus;
                public bool IsBoss;
                public bool IsElite;
            }

            private class IndexedEnemyAttack
            {
                public int BattleId;
                public int AttackIndex;
                public string Name;
                public int ScriptId;
                public int Power;
                public int MpCost;
                public StatusSetId StatusSet;
                public ElementSet Elements;
            }

            private bool _showSearchMenu = false;
            private Rect _searchWindowRect = new Rect(310, 50, 620, 660);
            private int _searchTab = 0; // 0 = Monsters, 1 = Enemy Attacks

            private bool _isIndexingSearch = false;
            private int _indexProgress = 0;
            private int _indexTotal = 0;
            private readonly List<IndexedMonster> _monsterIndex = new List<IndexedMonster>();
            private readonly List<IndexedEnemyAttack> _attackIndex = new List<IndexedEnemyAttack>();

            private string _filterNameStr = "";
            private int _filterCategoryIdx = -1; // -1 = Tous
            private int _filterElemAffinityMode = 0; // 0 = Weak, 1 = Half, 2 = Guard, 3 = Absorb
            private int _filterElemIdx = -1; // -1 = Tous
            private int _filterStatusMode = 0; // 0 = Resist, 1 = Initial
            private int _filterStatusIdx = -1; // -1 = Tous
            private int _filterBossMode = 0; // 0 = Tous, 1 = Boss (EasyKill), 2 = Elite

            private string _filterAtkScriptIdStr = "";
            private string _filterAtkStatusSetStr = "";
            private int _filterAtkElemIdx = -1;

            private readonly List<IndexedMonster> _filteredMonsters = new List<IndexedMonster>();
            private readonly List<IndexedEnemyAttack> _filteredAttacks = new List<IndexedEnemyAttack>();
            private bool _searchResultsDirty = true;
            private int _searchPage = 0;
            private const int SearchItemsPerPage = 25;
            private Vector2 _searchScrollPos = Vector2.zero;

            // Inverted (NOT) filter flags
            private bool _filterNameNot = false;
            private bool _filterCategoryNot = false;
            private bool _filterBossNot = false;
            private bool _filterElemNot = false;
            private bool _filterStatusNot = false;
            private bool _filterAtkElemNot = false;
            private bool _filterAtkScriptIdNot = false;
            private bool _filterAtkStatusSetNot = false;

            // Sorting & CSV export state
            private bool _searchSortByName = false;
            private bool _searchSortDescending = false;
            private string _lastExportStatus = "";

            void Update()
            {
                bool plusPressed = UnityEngine.Input.GetKey(KeyCode.KeypadPlus) || UnityEngine.Input.GetKey(KeyCode.Plus);
                bool minusPressed = UnityEngine.Input.GetKey(KeyCode.KeypadMinus) || UnityEngine.Input.GetKey(KeyCode.Minus);

                if (plusPressed && minusPressed && UnityEngine.Input.GetKeyDown(KeyCode.F11))
                {
                    _showMenu = true;
                    _isDebugMenuCalled = true;
                }

                bool plusDown = UnityEngine.Input.GetKeyDown(KeyCode.KeypadPlus) || UnityEngine.Input.GetKeyDown(KeyCode.Plus);

                if (plusDown && _isDebugMenuCalled)
                {
                    if (!minusPressed)
                    {
                        _showMenu = !_showMenu;
                        SoundLib.PlaySoundEffect(1362);
                    }
                    if (!_showMenu)
                        CloseAllSubMenus();
                }

                if (_isCameraDragMode)
                {
                    var fieldmap = PersistenSingleton<EventEngine>.Instance?.fieldmap;
                    if (fieldmap != null)
                    {
                        float speed = 5.0f;
                        if (UnityEngine.Input.GetKey(KeyCode.LeftShift) || UnityEngine.Input.GetKey(KeyCode.RightShift))
                            speed = 15.0f;

                        if (UnityEngine.Input.GetKey(KeyCode.LeftArrow) || UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.Q))
                            _targetCamX -= speed;

                        if (UnityEngine.Input.GetKey(KeyCode.RightArrow) || UnityEngine.Input.GetKey(KeyCode.D))
                            _targetCamX += speed;

                        if (UnityEngine.Input.GetKey(KeyCode.UpArrow) || UnityEngine.Input.GetKey(KeyCode.W) || UnityEngine.Input.GetKey(KeyCode.Z))
                            _targetCamY -= speed;

                        if (UnityEngine.Input.GetKey(KeyCode.DownArrow) || UnityEngine.Input.GetKey(KeyCode.S))
                            _targetCamY += speed;

                        fieldmap.EBG_scene2DScroll((short)_targetCamX, (short)_targetCamY, 1, 0);
                        fieldmap.curVRP.x = _targetCamX;
                        fieldmap.curVRP.y = _targetCamY;
                    }
                }
            }

            private void CloseAllSubMenus()
            {
                _showDifficultyMenu = false;
                _showBattleMenu = false;
                _showEventMenu = false;
                _showAbilitiesMenu = false;
                _showItemsMenu = false;
                _showLearningMenu = false;
                _showLangMenu = false;
                _showTriggerBattleMenu = false;
                _showTeleportFieldMenu = false;
                _showSearchMenu = false;

                _unitBonesVisuals.Clear();

                if (_showFieldMenu)
                {
                    RestoreAllFieldAnimations();
                    RestoreTint();
                    if (_isCameraDragMode)
                    {
                        _isCameraDragMode = false;
                        PersistenSingleton<EventEngine>.Instance?.fieldmap?.EBG_scene2DScrollRelease(30, 0);
                    }
                }
                _showFieldMenu = false;
            }

            void OnGUI()
            {
                if (_showMenu)
                {
                    GUI.backgroundColor = Color.black;
                    _windowRect = GUI.Window(1403, _windowRect, DrawMenu, "DEBUG MENU TRANCE SEEK");
                }

                if (_showMenu && _showDifficultyMenu)
                {
                    GUI.backgroundColor = Color.black;
                    _difficultyWindowRect = GUI.Window(1412, _difficultyWindowRect, DrawDifficultyMenu, "Mod : Difficultés Trance Seek");
                }

                if (_showMenu && _showBattleMenu && SceneDirector.IsBattleScene())
                {
                    GUI.backgroundColor = Color.black;
                    _battleWindowRect = GUI.Window(1404, _battleWindowRect, DrawBattleMenu, "Mod : Debug Battle Stats");
                }

                if (_showMenu && _showEventMenu)
                {
                    GUI.backgroundColor = Color.black;
                    _eventWindowRect = GUI.Window(1405, _eventWindowRect, DrawEventMenu, "Mod : Event Variables");
                }

                if (_showMenu && _showAbilitiesMenu)
                {
                    GUI.backgroundColor = Color.black;
                    _abilitiesWindowRect = GUI.Window(1406, _abilitiesWindowRect, DrawAbilitiesMenu, "Mod : AA_Data Debug");
                }

                if (_showMenu && _showItemsMenu)
                {
                    GUI.backgroundColor = Color.black;
                    _itemsWindowRect = GUI.Window(1407, _itemsWindowRect, DrawItemsMenu, "Mod : Items Debug");
                }

                if (_showMenu && _showLearningMenu)
                {
                    GUI.backgroundColor = Color.black;
                    _learningWindowRect = GUI.Window(1408, _learningWindowRect, DrawLearningMenu, "Mod : Player Debug");
                }

                if (_showMenu && _showLangMenu)
                {
                    GUI.backgroundColor = Color.black;
                    _langWindowRect = GUI.Window(1409, _langWindowRect, DrawLangMenu, "Mod : Language Debug");
                }

                if (_showMenu && _showTriggerBattleMenu && SceneDirector.IsFieldScene())
                {
                    GUI.backgroundColor = Color.black;
                    _triggerBattleWindowRect = GUI.Window(1415, _triggerBattleWindowRect, DrawTriggerBattleMenu, "Mod : Trigger Battle");
                }

                if (_showMenu && _showTeleportFieldMenu && SceneDirector.IsFieldScene())
                {
                    GUI.backgroundColor = Color.black;
                    _teleportFieldWindowRect = GUI.Window(1416, _teleportFieldWindowRect, DrawTeleportFieldMenu, "Mod : Teleport Field");
                }

                if (_showMenu && _showFieldMenu && SceneDirector.IsFieldScene())
                {
                    GUI.backgroundColor = Color.black;
                    _fieldWindowRect = GUI.Window(1410, _fieldWindowRect, DrawFieldMenu, "Mod : Debug Field Animations");
                    if (_cachedActors != null && _cachedActors.Length > 0)
                    {
                        if (_currentActorIndex < _cachedActors.Length)
                        {
                            FieldMapActor selectedFma = _cachedActors[_currentActorIndex];
                            if (selectedFma != null && selectedFma.actor != null && selectedFma.actor.go != null)
                            {
                                Camera cam = Camera.main;
                                if (cam != null)
                                {
                                    Vector3 pos3D = selectedFma.actor.go.transform.position;
                                    Vector3 screenPos = cam.WorldToScreenPoint(pos3D);

                                    if (screenPos.z > 0)
                                    {
                                        Rect pointerRect = new Rect(screenPos.x - 20, Screen.height - screenPos.y - 150, 40, 40);
                                        GUI.Label(pointerRect, "<color=red><b>▼</b></color>", new GUIStyle(GUI.skin.label) { fontSize = 36, alignment = TextAnchor.MiddleCenter, richText = true });
                                    }
                                }
                            }
                        }
                    }
                }

                if (_showBattleMenu && SceneDirector.IsBattleScene() && _unitBonesVisuals.Count > 0)
                {
                    DrawBoneLabels();
                }

                if (_showMenu && _showSearchMenu)
                {
                    GUI.backgroundColor = Color.black;
                    _searchWindowRect = GUI.Window(1417, _searchWindowRect, DrawSearchMenu, "Mod : Search DB (Monstres & Attaques)");
                }
            }

            void DrawMenu(int windowID)
            {
                GUILayout.Space(10);
                GUI.skin.button.richText = true;

                if (GUILayout.Button(_showDifficultyMenu ? "<color=orange><b>Fermer Difficultés Trance Seek</b></color>" : "<b>Ouvrir Difficultés Trance Seek</b>"))
                {
                    bool t = !_showDifficultyMenu;
                    _showDifficultyMenu = t;
                    SoundLib.PlaySoundEffect(1362);
                }

                GUILayout.Space(10);

                if (GUILayout.Button(FormatCheatText("Disable MegaCheat", 0))) { MegaCheat = 0; SoundLib.PlaySoundEffect(4505); }
                if (GUILayout.Button(FormatCheatText("Activate MegaCheat", 1))) { MegaCheat = 1; SoundLib.PlaySoundEffect(4504); }
                if (GUILayout.Button(FormatCheatText("Activate MegaCheatFULL", 2))) { MegaCheat = 2; SoundLib.PlaySoundEffect(4502); }

                GUILayout.Space(10);
                if (GUILayout.Button("<b>Reload AbilityFeatures</b>")) { ReloadAbilityFeatures(); GUI.FocusControl(null); }
                if (GUILayout.Button("<b>Reload BattlePatch</b>")) { ReloadBattlePatch(); GUI.FocusControl(null); }
                if (GUILayout.Button("<b>Reload All Texts</b>")) { ReloadAllTexts(); GUI.FocusControl(null); }
                GUILayout.Space(15);

                if (SceneDirector.IsBattleScene()) { if (GUILayout.Button(_showBattleMenu ? "<color=orange><b>Fermer Debug Battle</b></color>" : "<b>Ouvrir Debug Battle</b>")) { bool t = !_showBattleMenu; CloseAllSubMenus(); _showBattleMenu = t; SoundLib.PlaySoundEffect(1362); } }
                else _showBattleMenu = false;

                if (GUILayout.Button(_showEventMenu ? "<color=orange><b>Fermer Event Debug</b></color>" : "<b>Ouvrir Event Debug</b>")) { bool t = !_showEventMenu; CloseAllSubMenus(); _showEventMenu = t; SoundLib.PlaySoundEffect(1362); }
                if (GUILayout.Button(_showAbilitiesMenu ? "<color=orange><b>Fermer AA_Data Debug</b></color>" : "<b>Ouvrir AA_Data Debug</b>")) { bool t = !_showAbilitiesMenu; CloseAllSubMenus(); _showAbilitiesMenu = t; SoundLib.PlaySoundEffect(1362); }
                if (GUILayout.Button(_showLearningMenu ? "<color=orange><b>Fermer Player Debug</b></color>" : "<b>Ouvrir Player Debug</b>")) { bool t = !_showLearningMenu; CloseAllSubMenus(); _showLearningMenu = t; SoundLib.PlaySoundEffect(1362); }
                if (GUILayout.Button(_showItemsMenu ? "<color=orange><b>Fermer Items Debug</b></color>" : "<b>Ouvrir Items Debug</b>")) { bool t = !_showItemsMenu; CloseAllSubMenus(); _showItemsMenu = t; SoundLib.PlaySoundEffect(1362); }
                if (GUILayout.Button(_showLangMenu ? "<color=orange><b>Fermer Language Debug</b></color>" : "<b>Ouvrir Language Debug</b>")) { bool t = !_showLangMenu; CloseAllSubMenus(); _showLangMenu = t; SoundLib.PlaySoundEffect(1362); }
                if (GUILayout.Button(_showSearchMenu ? "<color=orange><b>Fermer Search DB</b></color>" : "<b>Ouvrir Search DB</b>"))
                {
                    bool t = !_showSearchMenu;
                    CloseAllSubMenus();
                    _showSearchMenu = t;
                    SoundLib.PlaySoundEffect(1362);
                }
                if (SceneDirector.IsFieldScene())
                {
                    if (GUILayout.Button(_showFieldMenu ? "<color=orange><b>Fermer Debug Field</b></color>" : "<b>Ouvrir Debug Field</b>"))
                    {
                        bool t = !_showFieldMenu;
                        CloseAllSubMenus();
                        _showFieldMenu = t;
                        SoundLib.PlaySoundEffect(1362);
                    }

                    if (GUILayout.Button(_showTriggerBattleMenu ? "<color=orange><b>Fermer Trigger Battle</b></color>" : "<b>Ouvrir Trigger Battle</b>"))
                    {
                        bool t = !_showTriggerBattleMenu;
                        CloseAllSubMenus();
                        _showTriggerBattleMenu = t;
                        SoundLib.PlaySoundEffect(1362);
                    }

                    if (GUILayout.Button(_showTeleportFieldMenu ? "<color=orange><b>Fermer Teleport Field</b></color>" : "<b>Ouvrir Teleport Field</b>"))
                    {
                        bool t = !_showTeleportFieldMenu;
                        CloseAllSubMenus();
                        _showTeleportFieldMenu = t;
                        if (_showTeleportFieldMenu && FF9StateSystem.Common?.FF9 != null && FF9StateSystem.EventState != null)
                        {
                            _teleportFieldIdStr = FF9StateSystem.Common.FF9.fldMapNo.ToString();
                            _teleportScenarioCounterStr = FF9StateSystem.EventState.ScenarioCounter.ToString();
                        }
                        SoundLib.PlaySoundEffect(1362);
                    }
                }
                else
                {
                    _showFieldMenu = false;
                    _showTriggerBattleMenu = false;
                    _showTeleportFieldMenu = false;
                }

                GUILayout.Space(15);
                if (GUILayout.Button("Fermer le menu")) { _showMenu = false; SoundLib.PlaySoundEffect(1363); }
                GUI.DragWindow();
            }

            void DrawDifficultyMenu(int windowID)
            {
                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>Système de Difficulté</b>", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                GUILayout.Space(10);

                if (GUILayout.Button(FormatDifficultyText("Zidane", 0))) SetDifficulty(0, 84);
                if (GUILayout.Button(FormatDifficultyText("Vivi", 1))) SetDifficulty(1, 82);
                if (GUILayout.Button(FormatDifficultyText("Eiko", 2))) SetDifficulty(2, 83);
                if (GUILayout.Button(FormatDifficultyText("Kuja", 3))) SetDifficulty(3, 85);
                if (GUILayout.Button(FormatDifficultyText("Necron", 4))) SetDifficulty(4, 86);
                if (GUILayout.Button(FormatDifficultyText("Beatrix", 5))) SetDifficulty(5, 87);
                if (GUILayout.Button(FormatDifficultyText("Ozma", 6))) SetDifficulty(6, 88);
                if (GUILayout.Button(FormatDifficultyText("Garland", 7))) SetDifficulty(7, 89);

                GUILayout.EndVertical();
                GUI.DragWindow();
            }

            void DrawLearningMenu(int windowID)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(_learningMenuTab == 0 ? "<color=orange><b>AA Learning</b></color>" : "AA Learning")) { _learningMenuTab = 0; _statTextCache.Clear(); GUI.FocusControl(null); }
                if (GUILayout.Button(_learningMenuTab == 1 ? "<color=orange><b>SA Learning</b></color>" : "SA Learning")) { _learningMenuTab = 1; _statTextCache.Clear(); GUI.FocusControl(null); }
                GUILayout.EndHorizontal();

                GUILayout.Space(10);
                var playersDict = FF9StateSystem.Common.FF9.player;
                if (playersDict == null) { GUILayout.Label("Aucun personnage."); GUI.DragWindow(); return; }
                var charList = playersDict.Keys.ToList();
                if (_currentLearningCharIndex >= charList.Count) _currentLearningCharIndex = 0;

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("<", GUILayout.Width(40), GUILayout.Height(30))) { _currentLearningCharIndex--; if (_currentLearningCharIndex < 0) _currentLearningCharIndex = charList.Count - 1; _statTextCache.Clear(); GUI.FocusControl(null); }
                CharacterId charId = charList[_currentLearningCharIndex];
                GUILayout.Label($"<b>👤 <color=#00FFFF>{charId}</color> 👤</b>\n{_currentLearningCharIndex + 1}/{charList.Count}", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                if (GUILayout.Button(">", GUILayout.Width(40), GUILayout.Height(30))) { _currentLearningCharIndex++; if (_currentLearningCharIndex >= charList.Count) _currentLearningCharIndex = 0; _statTextCache.Clear(); GUI.FocusControl(null); }
                GUILayout.EndHorizontal();

                GUILayout.Space(10);
                PLAYER p = playersDict[charId];
                if (!ff9abil._FF9Abil_PaData.ContainsKey(p.PresetId)) { GUILayout.Label("Données introuvables."); GUI.DragWindow(); return; }
                CharacterAbility[] charAbil = ff9abil._FF9Abil_PaData[p.PresetId];

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("<b>Tout Apprendre</b>\n<size=10>(AA & SA)</size>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Height(35)))
                {
                    for (int i = 0; i < charAbil.Length; i++)
                    {
                        if (charAbil[i].Id != 0 && i < p.pa.Length)
                            p.pa[i] = (byte)charAbil[i].Ap;
                    }
                    _statTextCache.Clear(); GUI.FocusControl(null); SoundLib.PlaySoundEffect(108);
                }
                if (GUILayout.Button("<b>Tout Oublier</b>\n<size=10>(AA & SA)</size>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Height(35)))
                {
                    for (int i = 0; i < charAbil.Length; i++)
                    {
                        if (charAbil[i].Id != 0 && i < p.pa.Length)
                            p.pa[i] = 0;
                    }
                    _statTextCache.Clear(); GUI.FocusControl(null); SoundLib.PlaySoundEffect(108);
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(5);

                _learningScrollPos = GUILayout.BeginScrollView(_learningScrollPos, GUILayout.Height(600));
                for (int i = 0; i < charAbil.Length; i++)
                {
                    if (charAbil[i].Id != 0 && i < p.pa.Length)
                    {
                        bool isPassive = charAbil[i].IsPassive;
                        if ((_learningMenuTab == 0 && !isPassive) || (_learningMenuTab == 1 && isPassive))
                        {
                            string abilName = ""; string icon = isPassive ? "🛡️" : "🔮"; int displayId = 0; string colorHex = "FFFFFF";
                            if (isPassive)
                            {
                                SupportAbility saId = charAbil[i].PassiveId; displayId = (int)saId;
                                abilName = SpecialFilesTranceSeek.RemoveTags(FF9TextTool.SupportAbilityName(saId));
                                if (displayId >= 1000 && displayId <= 1999) colorHex = "FF00FF"; else if (displayId >= 2000) colorHex = "FDFE0F";
                            }
                            else
                            {
                                BattleAbilityId aaId = charAbil[i].ActiveId; displayId = (int)aaId;
                                abilName = GetAbilityName(displayId);
                                if (abilName == "Unknown") abilName = SpecialFilesTranceSeek.RemoveTags(FF9TextTool.ActionAbilityName(aaId));
                            }

                            int maxAp = charAbil[i].Ap; int currentAp = p.pa[i];
                            GUILayout.BeginHorizontal("box");
                            GUILayout.Label($"<b>{icon} <color=#{colorHex}>{abilName}</color></b>\nID: {displayId}", new GUIStyle(GUI.skin.label) { richText = true }, GUILayout.Width(170));
                            int newAp = Mathf.Clamp(DrawStatUI($"Learn_{charId}_{i}_AP", $"AP (/{maxAp})", currentAp, 90), 0, maxAp);
                            if (newAp != currentAp) p.pa[i] = (byte)newAp;
                            if (GUILayout.Button("0 AP")) { p.pa[i] = 0; _statTextCache.Clear(); GUI.FocusControl(null); SoundLib.PlaySoundEffect(108); }
                            if (GUILayout.Button("Master")) { p.pa[i] = (byte)maxAp; _statTextCache.Clear(); GUI.FocusControl(null); SoundLib.PlaySoundEffect(108); }
                            GUILayout.EndHorizontal();
                        }
                    }
                }
                GUILayout.EndScrollView();
                GUI.DragWindow();
            }

            void DrawBattleMenu(int windowID)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(_battleMenuTab == 0 ? "<color=orange><b>Units</b></color>" : "Units")) { _battleMenuTab = 0; _statTextCache.Clear(); GUI.FocusControl(null); }
                if (GUILayout.Button(_battleMenuTab == 1 ? "<color=orange><b>Enemy Attacks</b></color>" : "Enemy Attacks")) { _battleMenuTab = 1; _statTextCache.Clear(); GUI.FocusControl(null); }
                GUILayout.EndHorizontal();
                GUILayout.Space(10);
                if (_battleMenuTab == 0) DrawUnitsTab();
                else if (_battleMenuTab == 1) DrawEnemyAttacksTab();

                if (Event.current.type == EventType.Repaint && !string.IsNullOrEmpty(GUI.tooltip))
                {
                    Vector2 mousePos = Event.current.mousePosition;
                    GUIStyle tooltipStyle = new GUIStyle(GUI.skin.box)
                    {
                        richText = true,
                        alignment = TextAnchor.MiddleCenter
                    };
                    tooltipStyle.normal.textColor = Color.yellow;

                    GUIContent tooltipContent = new GUIContent(GUI.tooltip);
                    Vector2 size = tooltipStyle.CalcSize(tooltipContent);

                    float tipX = mousePos.x + 15;
                    float tipY = mousePos.y + 15;
                    if (tipX + size.x + 10 > _battleWindowRect.width) tipX = mousePos.x - size.x - 20;
                    if (tipY + size.y + 10 > _battleWindowRect.height) tipY = mousePos.y - size.y - 20;

                    GUI.Box(new Rect(tipX, tipY, size.x + 10, size.y + 10), tooltipContent, tooltipStyle);
                }

                GUI.DragWindow();
            }

            private void DrawEnemyAttacksTab()
            {
                var battle = FF9StateSystem.Battle.FF9Battle;
                if (battle == null) return;

                string btlName = battle.btl_scene.nameIdentifier.Replace("BSC_", "");
                if (_cachedSeqReader == null || _cachedBtlName != btlName)
                {
                    _cachedBtlName = btlName;
                    _cachedScene = new BTL_SCENE();
                    _cachedScene.ReadBattleScene(btlName);
                    _cachedSeqReader = new btlseq.btlseqinstance();
                    btlseq.ReadBattleSequence(btlName, ref _cachedSeqReader);
                    _cachedSeqReader.FixBuggedAnimations(_cachedScene);
                }

                var activeUnits = BattleState.EnumerateUnits().Where(u => !u.IsPlayer).ToList();
                if (activeUnits.Count == 0) { GUILayout.Label("Aucun monstre actif."); return; }

                List<int> monsterAttacks = new List<int>();
                for (int i = 0; i < _cachedScene.header.AtkCount; i++)
                {
                    monsterAttacks.Add(i);
                }

                if (monsterAttacks.Count == 0) { GUILayout.Label($"Aucune attaque trouvée."); return; }

                GUILayout.BeginHorizontal();
                GUILayout.Label("Aller à l'ID :", GUILayout.Width(75));
                _searchAttackIdStr = GUILayout.TextField(_searchAttackIdStr, GUILayout.Width(50));

                if (GUILayout.Button("Go", GUILayout.Width(40)))
                {
                    if (int.TryParse(_searchAttackIdStr, out int parsedId))
                    {
                        int index = monsterAttacks.IndexOf(parsedId);
                        if (index != -1)
                        {
                            _currentAttackIndex = index;
                            _statTextCache.Clear();
                            GUI.FocusControl(null);
                            SoundLib.PlaySoundEffect(103);
                        }
                        else { SoundLib.PlaySoundEffect(102); }
                    }
                    else { SoundLib.PlaySoundEffect(102); }
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
                GUILayout.Space(5);

                if (_currentAttackIndex >= monsterAttacks.Count) _currentAttackIndex = 0;

                int curSeqId = monsterAttacks[_currentAttackIndex];
                AA_DATA atk = (battle.enemy_attack != null && curSeqId < battle.enemy_attack.Count) ? battle.enemy_attack[curSeqId] : null;
                if (atk == null) return;

                int curSeqEnemyType = _cachedSeqReader.GetEnemyIndexOfSequence(curSeqId);
                string atkOwnerName = $"Type {curSeqEnemyType}";
                var sampleUnit = activeUnits.FirstOrDefault(u => battle.btl_scene.PatAddr[battle.btl_scene.PatNum].Monster[u.Data.bi.slot_no].TypeNo == curSeqEnemyType);

                if (sampleUnit != null && battle.enemy[sampleUnit.Data.bi.slot_no] != null)
                {
                    atkOwnerName = SpecialFilesTranceSeek.RemoveTags(battle.enemy[sampleUnit.Data.bi.slot_no].et.name);
                }

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("<", GUILayout.Width(40), GUILayout.Height(30))) { _currentAttackIndex--; if (_currentAttackIndex < 0) _currentAttackIndex = monsterAttacks.Count - 1; _statTextCache.Clear(); GUI.FocusControl(null); }

                GUILayout.Label($"<b>⚔️ <color=#FFAA00>{SpecialFilesTranceSeek.RemoveTags(atk.Name)}</color> ⚔️</b>\n<color=#AADDFF>{atkOwnerName}</color> - Seq ID: {curSeqId} ({_currentAttackIndex + 1}/{monsterAttacks.Count})", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });

                if (GUILayout.Button(">", GUILayout.Width(40), GUILayout.Height(30))) { _currentAttackIndex++; if (_currentAttackIndex >= monsterAttacks.Count) _currentAttackIndex = 0; _statTextCache.Clear(); GUI.FocusControl(null); }
                GUILayout.EndHorizontal();

                GUILayout.BeginVertical("box"); GUILayout.BeginHorizontal();
                GUILayout.BeginVertical(GUILayout.Width(220));
                atk.Ref.Power = Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_Power", "Power", atk.Ref.Power), 0, 9999);
                atk.Ref.Rate = Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_Rate", "Hit Rate", atk.Ref.Rate), 0, 9999);
                atk.MP = Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_MP", "MP Cost", atk.MP), 0, 9999);
                atk.Ref.Elements.SetFromUInt32((uint)Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_Elem", "Elements", (int)atk.Ref.Elements.ToUInt32()), 0, 1023));
                atk.AddStatusNo = (StatusSetId)Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_Status", "Status Set", (int)atk.AddStatusNo), 0, 255);
                atk.Category = (byte)Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_Cat", "Category", atk.Category), 0, 255);
                atk.Ref.ScriptId = Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_Script", "Script ID", atk.Ref.ScriptId), 0, 9999);
                GUILayout.EndVertical();
                GUILayout.BeginVertical(GUILayout.Width(220));
                if (atk.Info != null)
                {
                    atk.Info.VfxIndex = (short)Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_Vfx", "Vfx Index", atk.Info.VfxIndex), -1, 9999);
                    atk.Info.Target = (TargetType)Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_Target", "Target", (int)atk.Info.Target), 0, 255);
                    atk.Info.DisplayStats = (TargetDisplay)Mathf.Clamp(DrawStatUI($"Atk_{curSeqId}_Disp", "Display", (int)atk.Info.DisplayStats), 0, 255);
                    GUILayout.Space(5); atk.Info.DefaultAlly = GUILayout.Toggle(atk.Info.DefaultAlly, "Default Ally"); atk.Info.ForDead = GUILayout.Toggle(atk.Info.ForDead, "For Dead"); atk.Info.DefaultCamera = GUILayout.Toggle(atk.Info.DefaultCamera, "Default Camera"); atk.Info.DefaultOnDead = GUILayout.Toggle(atk.Info.DefaultOnDead, "Default On Dead");
                }
                GUILayout.EndVertical(); GUILayout.EndHorizontal();
                if (atk.Info != null)
                {
                    GUILayout.BeginHorizontal(); GUILayout.Label("SEQ File:", GUILayout.Width(75)); string ck = $"Atk_{curSeqId}_Seq";
                    if (!_statTextCache.ContainsKey(ck)) _statTextCache[ck] = atk.Info.SequenceFile ?? "";
                    _statTextCache[ck] = GUILayout.TextField(_statTextCache[ck], GUILayout.Width(250)); atk.Info.SequenceFile = _statTextCache[ck];
                    if (GUILayout.Button("Reload")) { GUI.FocusControl(null); if (!string.IsNullOrEmpty(atk.Info.SequenceFile)) { string s = AssetManager.LoadString(atk.Info.SequenceFile); if (s != null) { atk.Info.VfxAction = new UnifiedBattleSequencer.BattleAction(s); SoundLib.PlaySoundEffect(108); } } }
                    GUILayout.EndHorizontal();
                }

                GUILayout.Space(10);
                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>Force Trigger</b>", new GUIStyle(GUI.skin.label) { richText = true });

                var selectedCaster = activeUnits.FirstOrDefault(u => u.Id == _forceCasterId);
                if (selectedCaster == null)
                {
                    selectedCaster = activeUnits.FirstOrDefault(u => battle.btl_scene.PatAddr[battle.btl_scene.PatNum].Monster[u.Data.bi.slot_no].TypeNo == curSeqEnemyType) ?? activeUnits.FirstOrDefault();
                    if (selectedCaster != null) _forceCasterId = selectedCaster.Id;
                }

                string currentCasterName = selectedCaster != null ? SpecialFilesTranceSeek.RemoveTags(selectedCaster.Name) : "Aucun";

                GUILayout.BeginHorizontal();
                if (GUILayout.Button($"Caster: <b>{currentCasterName}</b>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Width(180)))
                {
                    _showForceCasterDropdown = !_showForceCasterDropdown;
                    _showForceTargetDropdown = false;
                    SoundLib.PlaySoundEffect(103);
                }

                List<KeyValuePair<string, int>> targetOptions = new List<KeyValuePair<string, int>>
                {
                    new KeyValuePair<string, int>("All Players", 15),
                    new KeyValuePair<string, int>("All Enemies", 240),
                    new KeyValuePair<string, int>("Everyone", 255)
                };

                var allUnits = BattleState.EnumerateUnits().ToList();
                foreach (var unit in allUnits)
                {
                    string uName = unit.IsPlayer ? FF9TextTool.CharacterDefaultName(unit.PlayerIndex) : SpecialFilesTranceSeek.RemoveTags(unit.Name);
                    targetOptions.Add(new KeyValuePair<string, int>($"{uName}", unit.Id));
                }

                string currentTargetName = "Select Target";
                var currentSelection = targetOptions.FirstOrDefault(t => t.Value == _forceTargetId);
                if (currentSelection.Key != null) currentTargetName = currentSelection.Key;
                else _forceTargetId = 15;

                if (GUILayout.Button($"Target: <b>{currentTargetName}</b>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Width(180)))
                {
                    _showForceTargetDropdown = !_showForceTargetDropdown;
                    _showForceCasterDropdown = false;
                    SoundLib.PlaySoundEffect(103);
                }

                GUILayout.EndHorizontal();

                if (_showForceCasterDropdown)
                {
                    GUILayout.BeginVertical("box");
                    _forceCasterScrollPos = GUILayout.BeginScrollView(_forceCasterScrollPos, GUILayout.Height(100));

                    foreach (var mUnit in activeUnits)
                    {
                        bool isSelected = (_forceCasterId == mUnit.Id);
                        string mName = SpecialFilesTranceSeek.RemoveTags(mUnit.Name);
                        string optionText = isSelected ? $"<color=orange>{mName} (ID:{mUnit.Id})</color>" : $"{mName} (ID:{mUnit.Id})";

                        if (GUILayout.Button(optionText, new GUIStyle(GUI.skin.button) { richText = true, alignment = TextAnchor.MiddleLeft }))
                        {
                            _forceCasterId = mUnit.Id;
                            _showForceCasterDropdown = false;
                            SoundLib.PlaySoundEffect(103);
                        }
                    }
                    GUILayout.EndScrollView();
                    GUILayout.EndVertical();
                }

                if (_showForceTargetDropdown)
                {
                    GUILayout.BeginVertical("box");
                    _forceTargetScrollPos = GUILayout.BeginScrollView(_forceTargetScrollPos, GUILayout.Height(120));

                    foreach (var option in targetOptions)
                    {
                        bool isSelected = (_forceTargetId == option.Value);
                        string optionText = isSelected ? $"<color=orange>{option.Key}</color>" : option.Key;

                        if (GUILayout.Button(optionText, new GUIStyle(GUI.skin.button) { richText = true, alignment = TextAnchor.MiddleLeft }))
                        {
                            _forceTargetId = option.Value;
                            _showForceTargetDropdown = false;
                            SoundLib.PlaySoundEffect(103);
                        }
                    }
                    GUILayout.EndScrollView();
                    GUILayout.EndVertical();
                }

                GUILayout.BeginHorizontal();
                _useCounterScript = GUILayout.Toggle(_useCounterScript, " <b>Forcer (CounterScript)</b>", new GUIStyle(GUI.skin.toggle) { richText = true }, GUILayout.Width(180));

                if (GUILayout.Button("<b>Lancer Séquence</b>", GUILayout.Width(140)))
                {
                    var launcher = activeUnits.FirstOrDefault(u => u.Id == _forceCasterId) ?? activeUnits.FirstOrDefault();

                    if (launcher != null)
                    {
                        ushort tar_id = (ushort)_forceTargetId;
                        int val = curSeqId;

                        if (_useCounterScript)
                            btl_cmd.SetEnemyCommand(launcher, BattleCommandId.ScriptCounter1, val, tar_id);
                        else
                            btl_cmd.SetEnemyCommand(launcher, BattleCommandId.EnemyAtk, val, tar_id);

                        int sfxToPlay = 103;
                        if (curSeqEnemyType >= 0 && curSeqEnemyType < battle.btl_scene.MonAddr.Length)
                            sfxToPlay = battle.btl_scene.MonAddr[curSeqEnemyType].StartSfx;

                        if (sfxToPlay != ushort.MaxValue)
                            SoundLib.PlaySoundEffect(sfxToPlay);
                    }
                }
                GUILayout.EndHorizontal();

                GUILayout.EndVertical();
                GUILayout.EndVertical();
            }

            private void DrawUnitsTab()
            {
                List<BattleUnit> units = BattleState.EnumerateUnits().ToList();
                if (units.Count == 0) return;
                if (_currentUnitIndex >= units.Count) _currentUnitIndex = 0;

                GUILayout.BeginHorizontal();

                if (GUILayout.Button("<", GUILayout.Width(40), GUILayout.Height(30))) { _currentUnitIndex--; if (_currentUnitIndex < 0) _currentUnitIndex = units.Count - 1; _statTextCache.Clear(); GUI.FocusControl(null); }
                BattleUnit u = units[_currentUnitIndex];
                string n = u.IsPlayer ? $"<color=#00FFFF>{FF9TextTool.CharacterDefaultName(u.PlayerIndex)}</color> ⭐" : $"<color=#FF5555>{SpecialFilesTranceSeek.RemoveTags(u.Name)}</color>";
                GUILayout.Label($"<b>{n}</b>\nID: {u.Id}", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                if (GUILayout.Button(">", GUILayout.Width(40), GUILayout.Height(30))) { _currentUnitIndex++; if (_currentUnitIndex >= units.Count) _currentUnitIndex = 0; _statTextCache.Clear(); GUI.FocusControl(null); }

                GUILayout.Space(10);

                if (GUILayout.Button("Refresh", GUILayout.Width(80), GUILayout.Height(30)))
                {
                    _statTextCache.Clear();
                    GUI.FocusControl(null);
                    SoundLib.PlaySoundEffect(103);
                }

                if (GUILayout.Button("Apply", GUILayout.Width(90), GUILayout.Height(30)))
                {
                    ApplyUnitStats(u);
                    _statTextCache.Clear();
                    GUI.FocusControl(null);
                    SoundLib.PlaySoundEffect(104);
                }

                if (u.IsPlayer && GUILayout.Button("Ref. Arme", GUILayout.Width(90), GUILayout.Height(30)))
                {
                    btl_eqp.InitWeapon(u.Player, u.Data);
                    GUI.FocusControl(null);
                    SoundLib.PlaySoundEffect(103);
                }

                GUILayout.EndHorizontal();
                GUILayout.Space(5);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(_unitSubTab == 0 ? "<color=orange><b>Stats & Status Base</b></color>" : "Stats & Status Base", GUILayout.Height(25)))
                {
                    _unitSubTab = 0;
                    GUI.FocusControl(null);
                }
                if (GUILayout.Button(_unitSubTab == 1 ? "<color=orange><b>Trance Seek State</b></color>" : "Trance Seek State", GUILayout.Height(25)))
                { 
                    _unitSubTab = 1;
                    GUI.FocusControl(null);
                }
                GUILayout.EndHorizontal();

                GUILayout.Space(5);

                _unitMainScrollPos = GUILayout.BeginScrollView(_unitMainScrollPos, GUILayout.Height(480));

                if (_unitSubTab == 0)
                {
                    GUILayout.BeginVertical("box");
                    GUILayout.BeginHorizontal();

                    GUILayout.BeginVertical(GUILayout.Width(220));
                    DrawUnitStatUI($"{u.Id}_HP", "HP", (int)u.CurrentHp, 0, 99999);
                    DrawUnitStatUI($"{u.Id}_MaxHP", "Max HP", (int)u.MaximumHp, 1, 99999);
                    DrawUnitStatUI($"{u.Id}_MP", "MP", (int)u.CurrentMp, 0, 9999);
                    DrawUnitStatUI($"{u.Id}_MaxMP", "Max MP", (int)u.MaximumMp, 1, 9999);
                    DrawUnitStatUI($"{u.Id}_Lvl", "Level", u.Level, 1, 99);
                    DrawUnitStatUI($"{u.Id}_Trance", "Trance", u.Trance, 0, 255);
                    GUILayout.EndVertical();

                    GUILayout.BeginVertical(GUILayout.Width(220));
                    DrawUnitStatUI($"{u.Id}_Str", "Strength", u.Strength, 0, 255);
                    DrawUnitStatUI($"{u.Id}_Mag", "Magic", u.Magic, 0, 255);
                    DrawUnitStatUI($"{u.Id}_Dex", "Dexterity", u.Dexterity, 0, 255);
                    DrawUnitStatUI($"{u.Id}_Will", "Will", u.Will, 0, 255);
                    DrawUnitStatUI($"{u.Id}_PDef", "Phys Def", u.PhysicalDefence, 0, 9999);
                    DrawUnitStatUI($"{u.Id}_PEvd", "Phys Evd", u.PhysicalEvade, 0, 9999);
                    DrawUnitStatUI($"{u.Id}_MDef", "Mag Def", u.MagicDefence, 0, 9999);
                    DrawUnitStatUI($"{u.Id}_MEvd", "Mag Evd", u.MagicEvade, 0, 9999);
                    GUILayout.EndVertical();

                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();

                    GUILayout.Space(5);
                    GUILayout.BeginVertical("box");
                    if (u.IsPlayer)
                    {
                        GUILayout.Label("<b>Character Category</b>", new GUIStyle(GUI.skin.label) { richText = true });
                        CharacterCategory currentCat = u.PlayerCategory;
                        GUILayout.BeginHorizontal();
                        int catCount = 0;
                        foreach (CharacterCategory cat in Enum.GetValues(typeof(CharacterCategory)))
                        {
                            bool hasFlag = (currentCat & cat) != 0;
                            bool newHasFlag = GUILayout.Toggle(hasFlag, cat.ToString(), GUILayout.Width(115));
                            if (newHasFlag != hasFlag)
                            {
                                if (newHasFlag) currentCat |= cat;
                                else currentCat &= ~cat;
                                u.Player.Category = currentCat;
                            }
                            catCount++;
                            if (catCount % 4 == 0) { GUILayout.EndHorizontal(); GUILayout.BeginHorizontal(); }
                        }
                        GUILayout.EndHorizontal();
                    }
                    else
                    {
                        GUILayout.Label("<b>Enemy Category</b>", new GUIStyle(GUI.skin.label) { richText = true });
                        GUIStyle catToggleStyle = new GUIStyle(GUI.skin.toggle) { richText = true };
                        EnemyCategorySet currentCatSet = u.EnemyType.category;
                        GUILayout.BeginHorizontal();
                        int catCount = 0;
                        foreach (var kv in _enemyCategoryList)
                        {
                            bool hasFlag = currentCatSet.Contains(kv.Value);
                            bool newHasFlag = GUILayout.Toggle(hasFlag, kv.Key, catToggleStyle, GUILayout.Width(115));
                            if (newHasFlag != hasFlag)
                            {
                                if (newHasFlag) currentCatSet.Add(kv.Value);
                                else currentCatSet.Remove(kv.Value);
                            }
                            catCount++;
                            if (catCount % 4 == 0) { GUILayout.EndHorizontal(); GUILayout.BeginHorizontal(); }
                        }
                        GUILayout.EndHorizontal();
                    }
                    GUILayout.EndVertical();

                    GUILayout.Space(5);
                    GUILayout.BeginVertical("box");
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("<", GUILayout.Width(30))) { _statusMode--; if (_statusMode < 0) _statusMode = 2; }
                    GUILayout.Label(_statusModeNames[_statusMode], new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                    if (GUILayout.Button(">", GUILayout.Width(30))) { _statusMode++; if (_statusMode > 2) _statusMode = 0; }
                    GUILayout.EndHorizontal();

                    GUIStyle statusToggleStyle = new GUIStyle(GUI.skin.toggle) { richText = true };
                    _statusScrollPos = GUILayout.BeginScrollView(_statusScrollPos, GUILayout.Height(150));
                    int col = 3, c = 0;
                    GUILayout.BeginHorizontal();
                    foreach (var kv in _statusList)
                    {
                        bool h = false;
                        if (_statusMode == 0) h = (u.CurrentStatus & kv.Value) != 0;
                        else if (_statusMode == 1) h = (u.PermanentStatus & kv.Value) != 0;
                        else h = (u.ResistStatus & kv.Value) != 0;

                        string colorHex = "FFFFFF";
                        if ((kv.Value & BattleStatusConst.AnyPositive) != 0) colorHex = "55FF55";
                        else if ((kv.Value & BattleStatusConst.AnyNegative) != 0) colorHex = "FF6666";

                        bool t = GUILayout.Toggle(h, $"<color=#{colorHex}>{kv.Key}</color>", statusToggleStyle, GUILayout.Width(150));
                        if (t != h)
                        {
                            if (_statusMode == 0) { if (t) u.AlterStatus(kv.Value, u); else u.RemoveStatus(kv.Value); }
                            else if (_statusMode == 1) btl_stat.MakeStatusesPermanent(u, kv.Value, t);
                            else { if (t) u.ResistStatus |= kv.Value; else u.ResistStatus &= ~kv.Value; }
                        }
                        c++;
                        if (c % col == 0) { GUILayout.EndHorizontal(); GUILayout.BeginHorizontal(); }
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.EndScrollView();
                    GUILayout.EndVertical();

                    GUILayout.Space(5);
                    GUILayout.BeginVertical("box");
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("<", GUILayout.Width(30))) { _elementMode--; if (_elementMode < 0) _elementMode = _elementModeNames.Length - 1; }
                    GUILayout.Label(_elementModeNames[_elementMode], new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                    if (GUILayout.Button(">", GUILayout.Width(30))) { _elementMode++; if (_elementMode >= _elementModeNames.Length) _elementMode = 0; }
                    GUILayout.EndHorizontal();

                    GUIStyle elemToggleStyle = new GUIStyle(GUI.skin.toggle) { richText = true };
                    _elementScrollPos = GUILayout.BeginScrollView(_elementScrollPos, GUILayout.Height(80));
                    int colElem = 4, cElem = 0;
                    ElementSet activeElemSet = _elementMode == 0 ? u.WeakElementEx :
                                               _elementMode == 1 ? u.HalfElementEx :
                                               _elementMode == 2 ? u.GuardElementEx :
                                               _elementMode == 3 ? u.AbsorbElementEx : u.BonusElementEx;

                    GUILayout.BeginHorizontal();
                    foreach (var kv in _elementList)
                    {
                        bool hElem = activeElemSet.Contains(kv.Value);
                        bool tElem = GUILayout.Toggle(hElem, kv.Key, elemToggleStyle, GUILayout.Width(100));
                        if (tElem != hElem)
                        {
                            if (tElem) activeElemSet.Add(kv.Value);
                            else activeElemSet.Remove(kv.Value);
                        }
                        cElem++;
                        if (cElem % colElem == 0) { GUILayout.EndHorizontal(); GUILayout.BeginHorizontal(); }
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.EndScrollView();
                    GUILayout.EndVertical();

                    if (!u.IsPlayer && u.EnemyType != null)
                    {
                        ENEMY_TYPE et = u.EnemyType;
                        GUILayout.Space(5);
                        GUILayout.BeginVertical("box");
                        GUILayout.Label("<b>Enemy Icon Offsets & Bones (ENEMY_TYPE)</b>", new GUIStyle(GUI.skin.label) { richText = true });

                        for (int i = 0; i < 6; i++)
                        {
                            GUILayout.BeginHorizontal();

                            GUILayout.Label(new GUIContent($"<b>Slot {i}:</b>", _slotTooltips[i]), new GUIStyle(GUI.skin.label) { richText = true }, GUILayout.Width(50));

                            et.icon_bone[i] = (byte)Mathf.Clamp(DrawStatUI($"{u.Id}_ET_Bone_{i}", "Bone", et.icon_bone[i], 40), 0, 255);
                            et.icon_y[i] = (sbyte)Mathf.Clamp(DrawStatUI($"{u.Id}_ET_Y_{i}", "Y", et.icon_y[i], 20), -128, 127);
                            et.icon_z[i] = (sbyte)Mathf.Clamp(DrawStatUI($"{u.Id}_ET_Z_{i}", "Z", et.icon_z[i], 20), -128, 127);

                            GUILayout.EndHorizontal();
                        }
                        GUILayout.EndVertical();
                    }

                    GUILayout.Space(5);
                    GUILayout.BeginVertical("box");
                    GUILayout.BeginHorizontal();
                    GUILayout.Label("<b>BTL_DATA Offsets & Target</b>", new GUIStyle(GUI.skin.label) { richText = true });

                    bool bonesVisible = _unitBonesVisuals.ContainsKey(u.Id);
                    if (GUILayout.Button(bonesVisible ? "<color=orange>🦴 Cacher Bones</color>" : "Afficher Bones", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Width(130)))
                    {
                        ToggleBones(u);
                        SoundLib.PlaySoundEffect(103);
                    }

                    if (GUILayout.Button($"C: {_boneColorNames[_boneColorIndex]}", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Width(80)))
                    {
                        _boneColorIndex++;
                        if (_boneColorIndex >= _boneColors.Length) _boneColorIndex = 0;
                        SoundLib.PlaySoundEffect(103);
                    }

                    GUILayout.Label(" Txt:", GUILayout.Width(35));
                    _boneTextSize = GUILayout.HorizontalSlider(_boneTextSize, 10f, 80f, GUILayout.Width(70));
                    GUILayout.Label($"{(int)_boneTextSize}", GUILayout.Width(25));

                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    u.Data.tar_bone = (byte)Mathf.Clamp(DrawStatUI($"{u.Id}_tar_bone", "Tar Bone", u.Data.tar_bone, 60), 0, 255);
                    u.Data.shadow_x = (byte)Mathf.Clamp(DrawStatUI($"{u.Id}_shd_x", "Shadow X", u.Data.shadow_x, 60), 0, 255);
                    u.Data.shadow_z = (byte)Mathf.Clamp(DrawStatUI($"{u.Id}_shd_z", "Shadow Z", u.Data.shadow_z, 60), 0, 255);
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    u.Data.shadow_bone[0] = (byte)Mathf.Clamp(DrawStatUI($"{u.Id}_shd_bone0", "Shd Bone 0", u.Data.shadow_bone[0], 70), 0, 255);
                    u.Data.shadow_bone[1] = (byte)Mathf.Clamp(DrawStatUI($"{u.Id}_shd_bone1", "Shd Bone 1", u.Data.shadow_bone[1], 70), 0, 255);
                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();
                }
                else
                {
                    var state = u.State();

                    GUILayout.BeginVertical("box");
                    GUILayout.Label("<b>🛡️ Global State & Flags</b>", new GUIStyle(GUI.skin.label) { richText = true });

                    GUILayout.BeginHorizontal();
                    state.Invincible = GUILayout.Toggle(state.Invincible, " Invincible", GUILayout.Width(145));
                    state.DodgeALL = GUILayout.Toggle(state.DodgeALL, " Dodge All", GUILayout.Width(145));
                    state.ImmuneSteal = GUILayout.Toggle(state.ImmuneSteal, " Immune Steal", GUILayout.Width(145));
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    state.IsBackAttack = GUILayout.Toggle(state.IsBackAttack, " Back Attack", GUILayout.Width(145));
                    state.PreventTranceSFX = GUILayout.Toggle(state.PreventTranceSFX, " No Trance SFX", GUILayout.Width(145));
                    state.TriggerSPSResistStatus = GUILayout.Toggle(state.TriggerSPSResistStatus, " SPS Resist Stat", GUILayout.Width(145));
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    state.FreezeAltEffect = GUILayout.Toggle(state.FreezeAltEffect, " Freeze Alt Effect", GUILayout.Width(145));
                    GUILayout.EndHorizontal();

                    GUILayout.Space(5);
                    GUILayout.BeginHorizontal();
                    GUILayout.BeginVertical(GUILayout.Width(220));
                    state.SuperCheat = DrawStatUI($"TS_{u.Id}_SupCht", "Super Cheat", state.SuperCheat, 110);
                    state.CantKill = DrawStatUI($"TS_{u.Id}_CantK", "Cant Kill (HW)", state.CantKill, 110);
                    TranceSeekBattleDictionary.CanCover = DrawStatUI($"TS_{u.Id}_CanCov", "Can Cover (HW)", TranceSeekBattleDictionary.CanCover, 110);

                    TranceSeekBattleDictionary.TypeAttack = DrawStatUI($"TS_{u.Id}_TypAtk", "Type Attack", TranceSeekBattleDictionary.TypeAttack, 110);
                    TranceSeekBattleDictionary.RefreshCacheStat = DrawStatUI($"TS_{u.Id}_RefCach", "Refresh Cache", TranceSeekBattleDictionary.RefreshCacheStat, 110);
                    state.AbsorbElement = DrawStatUI($"TS_{u.Id}_AbsElm", "Absorb Element", state.AbsorbElement, 110);
                    GUILayout.EndVertical();

                    GUILayout.BeginVertical(GUILayout.Width(220));
                    state.MascotCooldown = DrawStatUI($"TS_{u.Id}_MascCD", "Mascot CD", state.MascotCooldown, 110);
                    state.DragonChanceProc = DrawStatUI($"TS_{u.Id}_DragPr", "Dragon Chance", state.DragonChanceProc, 110);

                    state.SoulChance = DrawStatUI($"TS_{u.Id}_SoulCh", "Soul Chance", state.SoulChance, 110);
                    state.PreviousMPCostFactor = DrawStatUI($"TS_{u.Id}_PrMPCo", "Prev MP Factor", state.PreviousMPCostFactor, 110);
                    state.GeirskögulDragon = DrawStatUI($"TS_{u.Id}_GeirDr", "Geirskögul", state.GeirskögulDragon, 110);
                    GUILayout.EndVertical();
                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();
                    GUILayout.Space(5);

                    GUILayout.BeginVertical("box");
                    GUILayout.Label("<b>📈 Stacks, Gen. Passives & Weapon Infusion</b>", new GUIStyle(GUI.skin.label) { richText = true });
                    GUILayout.BeginHorizontal();
                    GUILayout.BeginVertical(GUILayout.Width(220));
                    state.General.Critical = DrawStatUI($"TS_{u.Id}_GenCrit", "General Crit", state.General.Critical, 110);
                    state.StackStatus.Strength = DrawStatUI($"TS_{u.Id}_StkStr", "Strength Stacks", state.StackStatus.Strength, 110);
                    state.StackStatus.Magic = DrawStatUI($"TS_{u.Id}_StkMag", "Magic Stacks", state.StackStatus.Magic, 110);
                    int infusedMask = (int)state.EffectElement.WeaponNewElement.ToUInt32();
                    int newInfusedMask = DrawStatUI($"TS_{u.Id}_WeaElm", "Infused Elem", infusedMask, 110);
                    if (newInfusedMask != infusedMask)
                        state.EffectElement.WeaponNewElement.SetFromUInt32((uint)Mathf.Clamp(newInfusedMask, 0, 1023));
                    GUILayout.EndVertical();
                    GUILayout.BeginVertical(GUILayout.Width(220));
                    state.General.TargetCount = DrawStatUI($"TS_{u.Id}_GenTrg", "Gen Target Cnt", state.General.TargetCount, 110);
                    state.StackStatus.PDefence = DrawStatUI($"TS_{u.Id}_StkPDef", "P.Def Stacks", state.StackStatus.PDefence, 110);
                    state.StackStatus.MDefence = DrawStatUI($"TS_{u.Id}_StkMDef", "M.Def Stacks", state.StackStatus.MDefence, 110);
                    state.EffectElement.WeaponInfusedCooldown = DrawStatUI($"TS_{u.Id}_WeaCD", "Infused CD", state.EffectElement.WeaponInfusedCooldown, 110);
                    GUILayout.EndVertical();
                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();

                    GUILayout.BeginVertical("box");
                    GUILayout.Label("<b>✨ Special SA & Items Effects</b>", new GUIStyle(GUI.skin.label) { richText = true });
                    GUILayout.BeginHorizontal();
                    GUILayout.BeginVertical(GUILayout.Width(220));
                    state.SpecialSA.SentinelDuel = DrawStatUI($"TS_{u.Id}_SSASent", "Sentinel Duel", state.SpecialSA.SentinelDuel, 110);
                    state.SpecialSA.LastStand = DrawStatUI($"TS_{u.Id}_SSALast", "Last Stand", state.SpecialSA.LastStand, 110);
                    state.SpecialSA.Instinct = DrawStatUI($"TS_{u.Id}_SSAInst", "Instinct", state.SpecialSA.Instinct, 110);
                    state.SpecialSA.HealHP = DrawStatUI($"TS_{u.Id}_SSAHealH", "Heal HP", state.SpecialSA.HealHP, 110);
                    state.SpecialSA.HealMP = DrawStatUI($"TS_{u.Id}_SSAHealM", "Heal MP", state.SpecialSA.HealMP, 110);
                    state.SpecialSA.CriticalHit100 = DrawStatUI($"TS_{u.Id}_SSACrit", "Crit Hit 100", state.SpecialSA.CriticalHit100, 110);
                    GUILayout.EndVertical();
                    GUILayout.BeginVertical(GUILayout.Width(220));
                    state.SpecialSA.OneTriggerSOS = DrawStatUI($"TS_{u.Id}_SSASOS", "OneTriggerSOS", state.SpecialSA.OneTriggerSOS, 110);
                    state.SpecialSA.NewMaximumHP = DrawStatUI($"TS_{u.Id}_SSAMaxH", "New Max HP", state.SpecialSA.NewMaximumHP, 110);
                    state.SpecialSA.NewMaximumMP = DrawStatUI($"TS_{u.Id}_SSAMaxM", "New Max MP", state.SpecialSA.NewMaximumMP, 110);
                    state.SpecialSA.Propagation = DrawStatUI($"TS_{u.Id}_SSAProp", "Propagation", state.SpecialSA.Propagation, 110);
                    GUILayout.Space(5);
                    state.SpecialItem.EmergencySatchel = DrawStatUI($"TS_{u.Id}_SIEmerg", "Emerg. Satchel", state.SpecialItem.EmergencySatchel, 110);
                    state.SpecialItem.MagicalSatchel = DrawStatUI($"TS_{u.Id}_SIMagic", "Magical Satchel", state.SpecialItem.MagicalSatchel, 110);
                    state.SpecialItem.MechanicalArmor = DrawStatUI($"TS_{u.Id}_SIMecha", "Mecha Armor", state.SpecialItem.MechanicalArmor, 110);
                    state.SpecialItem.JabberworkCrestCooldown = (uint)DrawStatUI($"TS_{u.Id}_SIJabb", "Jabberwock CD", (int)state.SpecialItem.JabberworkCrestCooldown, 110);
                    GUILayout.EndVertical();
                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();
                    GUILayout.Space(5);

                    GUILayout.BeginVertical("box");
                    GUILayout.Label("<b>👹 Monster Mechanics</b>", new GUIStyle(GUI.skin.label) { richText = true });

                    GUILayout.BeginHorizontal();
                    state.Monster.HPBoss10000 = GUILayout.Toggle(state.Monster.HPBoss10000, " HP Boss 10k", GUILayout.Width(145));
                    state.Monster.HPBoss10000_UpdateBestiary = GUILayout.Toggle(state.Monster.HPBoss10000_UpdateBestiary, " Upd Bestiary", GUILayout.Width(145));
                    state.Monster.NoDodge = GUILayout.Toggle(state.Monster.NoDodge, " No Dodge Forced", GUILayout.Width(145));
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    state.Monster.OverTrance = GUILayout.Toggle(state.Monster.OverTrance, " Over Trance", GUILayout.Width(145));
                    state.Monster.HPBarHidden = GUILayout.Toggle(state.Monster.HPBarHidden, " HP Bar Hidden", GUILayout.Width(145));
                    state.Monster.TriggerHPHUDOneTime = GUILayout.Toggle(state.Monster.TriggerHPHUDOneTime, " 1Time HP HUD", GUILayout.Width(145));
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    state.Monster.MarkOfDeath = GUILayout.Toggle(state.Monster.MarkOfDeath, " Mark Of Death", GUILayout.Width(145));
                    GUILayout.EndHorizontal();
                    GUILayout.Space(2);

                    GUILayout.BeginHorizontal();
                    GUILayout.BeginVertical(GUILayout.Width(220));
                    state.Monster.CellularReaction = DrawStatUI($"TS_{u.Id}_CelReact", "CellularReaction", state.Monster.CellularReaction, 110);
                    state.Monster.DurationDeadlyStatus = (uint)DrawStatUI($"TS_{u.Id}_MstDead", "Deadly Stat Dur.", (int)state.Monster.DurationDeadlyStatus, 110);
                    GUILayout.EndVertical();
                    GUILayout.BeginVertical(GUILayout.Width(220));
                    state.Monster.Special2 = DrawStatUI($"TS_{u.Id}_MstSpc2", "Special Value 2", state.Monster.Special2, 110);
                    state.Monster.NerfGravity = DrawStatUI($"TS_{u.Id}_MstGrav", "Nerf Gravity", state.Monster.NerfGravity, 110);
                    state.Monster.HPBarValue = (uint)DrawStatUI($"TS_{u.Id}_MstHPB", "HP Bar Value", (int)state.Monster.HPBarValue, 110);
                    GUILayout.EndVertical();
                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();
                    GUILayout.Space(5);

                    GUILayout.BeginVertical("box");
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("<", GUILayout.Width(30))) { _heroPassiveTab--; if (_heroPassiveTab < 0) _heroPassiveTab = _heroPassiveNames.Length - 1; }
                    GUILayout.Label($"<b>🎭 Passifs Spécifiques : <color=orange>{_heroPassiveNames[_heroPassiveTab]}</color></b>", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                    if (GUILayout.Button(">", GUILayout.Width(30))) { _heroPassiveTab++; if (_heroPassiveTab >= _heroPassiveNames.Length) _heroPassiveTab = 0; }
                    GUILayout.EndHorizontal();
                    GUILayout.Space(5);

                    GUILayout.BeginHorizontal();
                    GUILayout.BeginVertical(GUILayout.Width(220));

                    switch (_heroPassiveTab)
                    {
                        case 0: // Zidane
                            state.Zidane.EyeOfTheThief = GUILayout.Toggle(state.Zidane.EyeOfTheThief, " Eye Of The Thief");
                            state.Zidane.Dodge = DrawStatUI($"TS_{u.Id}_ZiDdg", "Dodge Rating", state.Zidane.Dodge, 120);
                            state.Zidane.Critical = DrawStatUI($"TS_{u.Id}_ZiCrit", "Critical Rating", state.Zidane.Critical, 120);
                            state.Zidane.MasterThief = DrawStatUI($"TS_{u.Id}_ZiMst", "Master Thief", state.Zidane.MasterThief, 120);
                            state.Zidane.DaggerAttack = DrawStatUI($"TS_{u.Id}_ZiDag", "Dagger Attack", state.Zidane.DaggerAttack, 120);
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            state.Zidane.ItemMugMasterThief = DrawStatUI($"TS_{u.Id}_ZiIMugM", "Item Mug M.Thief", state.Zidane.ItemMugMasterThief, 120);
                            state.Zidane.MugPlus = DrawStatUI($"TS_{u.Id}_ZiMugP", "Mug Plus", state.Zidane.MugPlus, 120);
                            state.Zidane.StealGil = DrawStatUI($"TS_{u.Id}_ZiStGil", "Steal Gil", state.Zidane.StealGil, 120);
                            state.Zidane.Flexible = DrawStatUI($"TS_{u.Id}_ZiFlex", "Flexible", state.Zidane.Flexible, 120);
                            state.Zidane.FlexibleLvl = DrawStatUI($"TS_{u.Id}_ZiFLvl", "Flexible Level", state.Zidane.FlexibleLvl, 120);
                            break;

                        case 1: // Vivi
                            state.Vivi.TriggerOneTime = GUILayout.Toggle(state.Vivi.TriggerOneTime, " Trigger One Time Burst");
                            state.Vivi.Focus = DrawStatUI($"TS_{u.Id}_ViFoc", "Focus Counter", state.Vivi.Focus, 120);
                            state.Vivi.NumberTargets = DrawStatUI($"TS_{u.Id}_ViTrg", "Target Count Bonus", state.Vivi.NumberTargets, 120);
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            GUILayout.Label($"Prev. Spell: <color=yellow>{state.Vivi.PreviousSpell}</color>", new GUIStyle(GUI.skin.label) { richText = true });
                            break;

                        case 2: // Steiner
                            state.Steiner.Sentinel = GUILayout.Toggle(state.Steiner.Sentinel, " Sentinel Stance");
                            state.Steiner.TriggerOneTime = GUILayout.Toggle(state.Steiner.TriggerOneTime, " Trigger One Time");
                            state.Steiner.PlutoStackUsed = DrawStatUI($"TS_{u.Id}_StPluU", "Pluto Stacks Used", state.Steiner.PlutoStackUsed, 120);
                            state.Steiner.Authority = DrawStatUI($"TS_{u.Id}_StAuth", "Authority", state.Steiner.Authority, 120);
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            state.Steiner.PlutoStackRemain = DrawStatUI($"TS_{u.Id}_StPluR", "Pluto Stacks Left", state.Steiner.PlutoStackRemain, 120);
                            state.Steiner.SteinerEnchantedBlade = DrawStatUI($"TS_{u.Id}_StEnch", "Enchanted Blade", state.Steiner.SteinerEnchantedBlade, 120);
                            state.Steiner.Duelist = DrawStatUI($"TS_{u.Id}_StDuel", "Duelist Stack", state.Steiner.Duelist, 120);
                            break;

                        case 3: // Eiko
                            state.Eiko.StateMoug = DrawStatUI($"TS_{u.Id}_EkMoug", "Moug State Index", state.Eiko.StateMoug, 120);
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            state.Eiko.NumberTargets = DrawStatUI($"TS_{u.Id}_EkTrg", "Targets Count", state.Eiko.NumberTargets, 120);
                            break;

                        case 4: // Beatrix
                            state.Beatrix.RedemptionTrigger = GUILayout.Toggle(state.Beatrix.RedemptionTrigger, " Redemption Triggered");
                            state.Beatrix.StackCMD = DrawStatUI($"TS_{u.Id}_BtStk", "CMD Stacks", state.Beatrix.StackCMD, 120);
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            state.Beatrix.Braver = DrawStatUI($"TS_{u.Id}_BtBrav", "Braver Counter", state.Beatrix.Braver, 120);
                            break;

                        case 5: // Amarant
                            state.Amarant.Duel = GUILayout.Toggle(state.Amarant.Duel, " Duel Active");
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            break;

                        case 6: // Cinna
                            state.Cinna.InventionCoolDown = DrawStatUI($"TS_{u.Id}_CnInv", "Invention CD", state.Cinna.InventionCoolDown, 120);
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            state.Cinna.SpringBoots = DrawStatUI($"TS_{u.Id}_CnBoot", "Spring Boots", state.Cinna.SpringBoots, 120);
                            break;

                        case 7: // Blank
                            state.Blank.SecretIngredient = DrawStatUI($"TS_{u.Id}_BlSec", "Secret Ingredient", state.Blank.SecretIngredient, 120);
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            state.Blank.MasterOfAlchemy = DrawStatUI($"TS_{u.Id}_BlAlch", "Master Alchemy", state.Blank.MasterOfAlchemy, 120);
                            break;

                        case 8: // Marcus
                            state.Marcus.LifeOrDeath = GUILayout.Toggle(state.Marcus.LifeOrDeath, " Life Or Death");
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            state.Marcus.CursedBlood = DrawStatUI($"TS_{u.Id}_McCurs", "Cursed Blood", state.Marcus.CursedBlood, 120);
                            break;

                        case 9: // Baku
                            state.Baku.Peuh = GUILayout.Toggle(state.Baku.Peuh, " Peuh!");
                            state.Baku.ThatsAll = GUILayout.Toggle(state.Baku.ThatsAll, " That's All");
                            GUILayout.EndVertical(); GUILayout.BeginVertical(GUILayout.Width(220));
                            state.Baku.InTopForm = DrawStatUI($"TS_{u.Id}_BkForm", "In Top Form", state.Baku.InTopForm, 120);
                            break;
                    }

                    GUILayout.EndVertical();
                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();
                }

                GUILayout.Space(5);
                GUILayout.BeginVertical("box");

                GUILayout.BeginHorizontal();
                GUILayout.Label("<b>Transform (Position, Rotation & Scale)</b>", new GUIStyle(GUI.skin.label) { richText = true });
                _enableTransformEdit = GUILayout.Toggle(_enableTransformEdit, " <b>Éditer</b>", new GUIStyle(GUI.skin.toggle) { richText = true });
                GUILayout.EndHorizontal();

                // On force la mise à jour du cache si l'édition est désactivée.
                // Cela permet aux champs de texte de suivre les mouvements réels de l'unité (animations, attaques...)
                if (!_enableTransformEdit)
                {
                    _statTextCache[$"{u.Id}_PosX"] = u.Data.pos.x.ToString("F0");
                    _statTextCache[$"{u.Id}_PosY"] = u.Data.pos.y.ToString("F0");
                    _statTextCache[$"{u.Id}_PosZ"] = u.Data.pos.z.ToString("F0");

                    Vector3 euler = u.Data.rot.eulerAngles;
                    _statTextCache[$"{u.Id}_RotX"] = euler.x.ToString("F0");
                    _statTextCache[$"{u.Id}_RotY"] = euler.y.ToString("F0");
                    _statTextCache[$"{u.Id}_RotZ"] = euler.z.ToString("F0");

                    _statTextCache[$"{u.Id}_ScaleX"] = u.Data.geo_scale_x.ToString();
                    _statTextCache[$"{u.Id}_ScaleY"] = u.Data.geo_scale_y.ToString();
                    _statTextCache[$"{u.Id}_ScaleZ"] = u.Data.geo_scale_z.ToString();
                }

                GUILayout.Label("<b>Position (X, Y, Z) :</b>", new GUIStyle(GUI.skin.label) { richText = true });
                GUILayout.BeginHorizontal();
                float newPx = DrawFloatStatUI($"{u.Id}_PosX", "X", u.Data.pos.x, 20, 50);
                float newPy = DrawFloatStatUI($"{u.Id}_PosY", "Y", u.Data.pos.y, 20, 50);
                float newPz = DrawFloatStatUI($"{u.Id}_PosZ", "Z", u.Data.pos.z, 20, 50);
                GUILayout.EndHorizontal();

                // L'assignation est bloquée par le Toggle
                if (_enableTransformEdit && (newPx != u.Data.pos.x || newPy != u.Data.pos.y || newPz != u.Data.pos.z))
                {
                    Vector3 newPos = new Vector3(newPx, newPy, newPz);

                    u.Data.pos = newPos;
                    u.Data.base_pos = newPos;
                    u.Data.evt.posBattle = newPos;
                    u.Data.evt.pos[0] = newPx;
                    u.Data.evt.pos[1] = newPy;
                    u.Data.evt.pos[2] = newPz;

                    if (u.Data.gameObject != null)
                        u.Data.gameObject.transform.localPosition = newPos;
                }

                Vector3 currentEuler = u.Data.rot.eulerAngles;
                GUILayout.Label("<b>Rotation Euler (X, Y, Z) :</b>", new GUIStyle(GUI.skin.label) { richText = true });
                GUILayout.BeginHorizontal();
                float newRx = DrawFloatStatUI($"{u.Id}_RotX", "X", currentEuler.x, 20, 50);
                float newRy = DrawFloatStatUI($"{u.Id}_RotY", "Y", currentEuler.y, 20, 50);
                float newRz = DrawFloatStatUI($"{u.Id}_RotZ", "Z", currentEuler.z, 20, 50);
                GUILayout.EndHorizontal();

                if (_enableTransformEdit && (Mathf.Abs(newRx - currentEuler.x) > 0.01f || Mathf.Abs(newRy - currentEuler.y) > 0.01f || Mathf.Abs(newRz - currentEuler.z) > 0.01f))
                {
                    Quaternion newRot = Quaternion.Euler(newRx, newRy, newRz);
                    u.Data.rot = newRot;
                    u.Data.evt.rotBattle = newRot;

                    if (u.Data.gameObject != null)
                        u.Data.gameObject.transform.localRotation = newRot;
                }

                GUILayout.Label("<b>Scale (GeoScale - Def: 4096) :</b>", new GUIStyle(GUI.skin.label) { richText = true });
                GUILayout.BeginHorizontal();
                int newSx = DrawStatUI($"{u.Id}_ScaleX", "X", u.Data.geo_scale_x, 20);
                int newSy = DrawStatUI($"{u.Id}_ScaleY", "Y", u.Data.geo_scale_y, 20);
                int newSz = DrawStatUI($"{u.Id}_ScaleZ", "Z", u.Data.geo_scale_z, 20);
                GUILayout.EndHorizontal();

                if (_enableTransformEdit && (newSx != u.Data.geo_scale_x || newSy != u.Data.geo_scale_y || newSz != u.Data.geo_scale_z))
                {
                    geo.geoScaleSetXYZ(u.Data, newSx, newSy, newSz, false);
                }

                if (GUILayout.Button("Reset Origine", GUILayout.Height(25)))
                {
                    Vector3 orig = u.Data.original_pos;
                    u.Data.pos = orig;
                    u.Data.base_pos = orig;
                    u.Data.evt.posBattle = orig;
                    u.Data.evt.pos[0] = orig.x;
                    u.Data.evt.pos[1] = orig.y;
                    u.Data.evt.pos[2] = orig.z;

                    if (u.Data.gameObject != null)
                    {
                        u.Data.gameObject.transform.localPosition = orig;
                        u.Data.gameObject.transform.localRotation = Quaternion.identity;
                    }

                    u.Data.rot.eulerAngles = new Vector3(0f, 0f, 180f);
                    u.Data.evt.rotBattle.eulerAngles = new Vector3(0f, 0f, 180f);

                    u.ScaleModel(u.Data.geo_scale_default > 0 ? u.Data.geo_scale_default : 4096);
                    _statTextCache.Clear();
                    GUI.FocusControl(null);
                    SoundLib.PlaySoundEffect(103);
                }

                GUILayout.EndVertical();
                GUILayout.EndScrollView();
            }

            private void DrawUnitStatUI(string k, string l, int liveValue, int min, int max, int w = 75)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(l, GUILayout.Width(w));

                if (!_statTextCache.ContainsKey(k))
                    _statTextCache[k] = liveValue.ToString();

                bool isModified = false;
                if (int.TryParse(_statTextCache[k], out int parsed) && parsed != liveValue)
                    isModified = true;

                if (GUILayout.Button("-", GUILayout.Width(20)))
                {
                    if (int.TryParse(_statTextCache[k], out int v)) _statTextCache[k] = Mathf.Clamp(v - 1, min, max).ToString();
                    GUI.FocusControl(null);
                }

                GUI.SetNextControlName(k);

                Color defaultColor = GUI.contentColor;
                if (isModified) GUI.contentColor = Color.yellow;

                _statTextCache[k] = GUILayout.TextField(_statTextCache[k], GUILayout.Width(45));

                GUI.contentColor = defaultColor;

                if (GUILayout.Button("+", GUILayout.Width(20)))
                {
                    if (int.TryParse(_statTextCache[k], out int v)) _statTextCache[k] = Mathf.Clamp(v + 1, min, max).ToString();
                    GUI.FocusControl(null);
                }
                GUILayout.EndHorizontal();
            }

            private void ApplyUnitStats(BattleUnit u)
            {
                u.CurrentHp = (uint)GetCachedStat($"{u.Id}_HP", (int)u.CurrentHp, 0, 99999);
                u.MaximumHp = (uint)GetCachedStat($"{u.Id}_MaxHP", (int)u.MaximumHp, 1, 99999);
                u.CurrentMp = (uint)GetCachedStat($"{u.Id}_MP", (int)u.CurrentMp, 0, 9999);
                u.MaximumMp = (uint)GetCachedStat($"{u.Id}_MaxMP", (int)u.MaximumMp, 1, 9999);
                u.Level = (byte)GetCachedStat($"{u.Id}_Lvl", u.Level, 1, 99);
                u.Trance = (byte)GetCachedStat($"{u.Id}_Trance", u.Trance, 0, 255);
                u.Strength = (byte)GetCachedStat($"{u.Id}_Str", u.Strength, 0, 255);
                u.Magic = (byte)GetCachedStat($"{u.Id}_Mag", u.Magic, 0, 255);
                u.Dexterity = (byte)GetCachedStat($"{u.Id}_Dex", u.Dexterity, 0, 255);
                u.Will = (byte)GetCachedStat($"{u.Id}_Will", u.Will, 0, 255);
                u.PhysicalDefence = GetCachedStat($"{u.Id}_PDef", u.PhysicalDefence, 0, 9999);
                u.PhysicalEvade = GetCachedStat($"{u.Id}_PEvd", u.PhysicalEvade, 0, 9999);
                u.MagicDefence = GetCachedStat($"{u.Id}_MDef", u.MagicDefence, 0, 9999);
                u.MagicEvade = GetCachedStat($"{u.Id}_MEvd", u.MagicEvade, 0, 9999);
            }

            private int GetCachedStat(string key, int fallback, int min, int max)
            {
                if (_statTextCache.TryGetValue(key, out string valStr) && int.TryParse(valStr, out int val))
                    return Mathf.Clamp(val, min, max);
                return fallback;
            }

            void DrawAbilitiesMenu(int windowID)
            {
                var aa = FF9StateSystem.Battle.FF9Battle?.aa_data; if (aa == null) return;
                var list = aa.ToList(); GUILayout.BeginHorizontal(); GUILayout.Label("Search ID:", GUILayout.Width(75)); _searchAbilityIdStr = GUILayout.TextField(_searchAbilityIdStr, GUILayout.Width(50));
                if (GUILayout.Button("Go")) { if (int.TryParse(_searchAbilityIdStr, out int id)) { int f = list.FindIndex(k => (int)k.Key == id); if (f != -1) { _currentAbilityIndex = f; _statTextCache.Clear(); GUI.FocusControl(null); } } }
                GUILayout.FlexibleSpace(); if (GUILayout.Button("Reload DB")) { try { Type t = typeof(FF9BattleDB); MethodInfo m = t.GetMethod("LoadActions", BindingFlags.NonPublic | BindingFlags.Static); if (m != null) { var na = m.Invoke(null, null) as Dictionary<BattleAbilityId, AA_DATA>; if (na != null) { FF9StateSystem.Battle.FF9Battle.aa_data = na; list = FF9StateSystem.Battle.FF9Battle.aa_data.ToList(); _statTextCache.Clear(); SoundLib.PlaySoundEffect(108); } } } catch { } }
                GUILayout.EndHorizontal(); if (_currentAbilityIndex >= list.Count) _currentAbilityIndex = 0;
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("<", GUILayout.Width(40), GUILayout.Height(30))) { _currentAbilityIndex--; if (_currentAbilityIndex < 0) _currentAbilityIndex = list.Count - 1; _statTextCache.Clear(); GUI.FocusControl(null); }
                var kv = list[_currentAbilityIndex]; int aid = (int)kv.Key; AA_DATA a = kv.Value; string an = GetAbilityName(aid); if (an == "Unknown" && !string.IsNullOrEmpty(a.Name)) an = SpecialFilesTranceSeek.RemoveTags(a.Name);
                GUILayout.Label($"<b>🔮 <color=#FFFFFF>{an}</color> 🔮</b>\nID: {aid}", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                if (GUILayout.Button(">", GUILayout.Width(40), GUILayout.Height(30))) { _currentAbilityIndex++; if (_currentAbilityIndex >= list.Count) _currentAbilityIndex = 0; _statTextCache.Clear(); GUI.FocusControl(null); }
                GUILayout.EndHorizontal();
                GUILayout.BeginVertical("box"); GUILayout.BeginHorizontal();
                GUILayout.BeginVertical(GUILayout.Width(220));
                a.Ref.Power = Mathf.Clamp(DrawStatUI($"PAb_{aid}_Power", "Power", a.Ref.Power), 0, 9999);
                a.Ref.Rate = Mathf.Clamp(DrawStatUI($"PAb_{aid}_Rate", "Hit Rate", a.Ref.Rate), 0, 9999);
                a.MP = Mathf.Clamp(DrawStatUI($"PAb_{aid}_MP", "MP Cost", a.MP), 0, 9999);
                a.Ref.Elements.SetFromUInt32((uint)Mathf.Clamp(DrawStatUI($"PAb_{aid}_Elem", "Elements", (int)a.Ref.Elements.ToUInt32()), 0, 1023));
                a.AddStatusNo = (StatusSetId)Mathf.Clamp(DrawStatUI($"PAb_{aid}_Status", "Status Set", (int)a.AddStatusNo), 0, 255);
                a.Category = (byte)Mathf.Clamp(DrawStatUI($"PAb_{aid}_Cat", "Category", a.Category), 0, 255);
                a.Ref.ScriptId = Mathf.Clamp(DrawStatUI($"PAb_{aid}_Script", "Script ID", a.Ref.ScriptId), 0, 9999);
                GUILayout.EndVertical();
                GUILayout.BeginVertical(GUILayout.Width(220));
                if (a.Info != null) { 
                    a.Info.VfxIndex = (short)Mathf.Clamp(DrawStatUI($"PAb_{aid}_Vfx", "Vfx Index", a.Info.VfxIndex), -1, 9999);
                    a.Info.Target = (TargetType)Mathf.Clamp(DrawStatUI($"PAb_{aid}_Target", "Target", (int)a.Info.Target), 0, 255);
                    a.Info.DisplayStats = (TargetDisplay)Mathf.Clamp(DrawStatUI($"PAb_{aid}_Disp", "Display", (int)a.Info.DisplayStats), 0, 255);
                    GUILayout.Space(5); a.Info.DefaultAlly = GUILayout.Toggle(a.Info.DefaultAlly, "Default Ally");
                    a.Info.ForDead = GUILayout.Toggle(a.Info.ForDead, "For Dead");
                    a.Info.DefaultCamera = GUILayout.Toggle(a.Info.DefaultCamera, "Default Camera");
                    a.Info.DefaultOnDead = GUILayout.Toggle(a.Info.DefaultOnDead, "Default On Dead");
                }
                GUILayout.EndVertical(); GUILayout.EndHorizontal();
                if (a.Info != null) { GUILayout.BeginHorizontal(); GUILayout.Label("SEQ File:", GUILayout.Width(75)); string ck = $"PAb_{aid}_Seq"; if (!_statTextCache.ContainsKey(ck)) _statTextCache[ck] = a.Info.SequenceFile ?? ""; _statTextCache[ck] = GUILayout.TextField(_statTextCache[ck], GUILayout.Width(250)); a.Info.SequenceFile = _statTextCache[ck]; if (GUILayout.Button("Reload")) { GUI.FocusControl(null); if (!string.IsNullOrEmpty(a.Info.SequenceFile)) { string s = AssetManager.LoadString(a.Info.SequenceFile); if (s != null) { a.Info.VfxAction = new UnifiedBattleSequencer.BattleAction(s); SoundLib.PlaySoundEffect(108); } } } GUILayout.EndHorizontal(); }
                GUILayout.EndVertical(); GUI.DragWindow();
            }

            void DrawItemsMenu(int windowID)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(_itemsMenuTab == 0 ? "<color=orange><b>Regular Items</b></color>" : "Regular Items")) { _itemsMenuTab = 0; _statTextCache.Clear(); GUI.FocusControl(null); }
                if (GUILayout.Button(_itemsMenuTab == 1 ? "<color=orange><b>Key Items</b></color>" : "Key Items")) { _itemsMenuTab = 1; _statTextCache.Clear(); GUI.FocusControl(null); }
                GUILayout.EndHorizontal();

                GUILayout.Space(10);

                if (_itemsMenuTab == 0)
                    DrawRegularItemsTab();
                else
                    DrawImportantItemsTab();

                GUI.DragWindow();
            }

            private void DrawRegularItemsTab()
            {
                var itemDatabase = ff9item._FF9Item_Data;
                if (itemDatabase == null) return;
                var itemList = itemDatabase.Keys.ToList();

                GUILayout.BeginHorizontal();
                GUILayout.Label("ID:", GUILayout.Width(30));
                _searchItemIdStr = GUILayout.TextField(_searchItemIdStr, GUILayout.Width(45));

                if (GUILayout.Button("Go", GUILayout.Width(40)))
                {
                    if (int.TryParse(_searchItemIdStr, out int parsedId))
                    {
                        int index = itemList.FindIndex(k => (int)k == parsedId);
                        if (index != -1)
                        {
                            _currentItemIndex = index;
                            _statTextCache.Clear();
                            GUI.FocusControl(null);
                            SoundLib.PlaySoundEffect(103);
                        }
                        else
                        {
                            SoundLib.PlaySoundEffect(102);
                        }
                    }
                    else
                    {
                        SoundLib.PlaySoundEffect(102);
                    }
                }

                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Reload DB"))
                {
                    try
                    {
                        Type type = typeof(ff9item);
                        System.Reflection.MethodInfo method = type.GetMethod("LoadItems", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                        if (method != null)
                        {
                            var reloadedData = method.Invoke(null, null) as Dictionary<RegularItem, FF9ITEM_DATA>;
                            if (reloadedData != null)
                            {
                                ff9item._FF9Item_Data = reloadedData;
                                _statTextCache.Clear();
                                SoundLib.PlaySoundEffect(108);
                                Memoria.Prime.Log.Message("[DebugMenu] Items DB reloaded successfully.");
                            }
                            else
                            {
                                SoundLib.PlaySoundEffect(102);
                            }
                        }
                        else
                        {
                            SoundLib.PlaySoundEffect(102);
                        }
                    }
                    catch
                    {
                        SoundLib.PlaySoundEffect(102);
                    }
                    GUI.FocusControl(null);
                }

                if (GUILayout.Button("All x99"))
                {
                    foreach (RegularItem itemKey in itemDatabase.Keys)
                    {
                        ff9item.FF9Item_Add(itemKey, 99);
                    }
                    SoundLib.PlaySoundEffect(108);
                    GUI.FocusControl(null);
                }
                GUILayout.EndHorizontal();

                if (_currentItemIndex >= itemList.Count) _currentItemIndex = 0;

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("<", GUILayout.Width(40), GUILayout.Height(30)))
                {
                    _currentItemIndex--;
                    if (_currentItemIndex < 0) _currentItemIndex = itemList.Count - 1;
                    _statTextCache.Clear();
                    GUI.FocusControl(null);
                }

                RegularItem currentItem = itemList[_currentItemIndex];
                int itemId = (int)currentItem;
                string itemName = "Unknown";

                try
                {
                    string rawName = FF9TextTool.ItemName(currentItem);
                    if (!string.IsNullOrEmpty(rawName))
                    {
                        itemName = SpecialFilesTranceSeek.RemoveTags(rawName);
                    }
                }
                catch { }

                GUILayout.Label($"<b>🧪 <color=#00FF00>{itemName}</color> 🧪</b>\nID: {itemId}", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });

                if (GUILayout.Button(">", GUILayout.Width(40), GUILayout.Height(30)))
                {
                    _currentItemIndex++;
                    if (_currentItemIndex >= itemList.Count) _currentItemIndex = 0;
                    _statTextCache.Clear();
                    GUI.FocusControl(null);
                }
                GUILayout.EndHorizontal();

                GUILayout.BeginVertical("box");
                GUILayout.BeginHorizontal();
                _itemQuantityToAdd = Mathf.Clamp(DrawStatUI("Item_Qty", "Qté", _itemQuantityToAdd, 100), 1, 99);

                if (GUILayout.Button("Donner"))
                {
                    if (itemDatabase.ContainsKey(currentItem))
                    {
                        ff9item.FF9Item_Add(currentItem, _itemQuantityToAdd);
                        SoundLib.PlaySoundEffect(108);
                    }
                    else
                    {
                        SoundLib.PlaySoundEffect(102);
                    }
                }

                if (GUILayout.Button("Retirer"))
                {
                    if (itemDatabase.ContainsKey(currentItem))
                    {
                        ff9item.FF9Item_Remove(currentItem, _itemQuantityToAdd);
                        SoundLib.PlaySoundEffect(108);
                    }
                    else
                    {
                        SoundLib.PlaySoundEffect(102);
                    }
                }

                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }

            private void DrawImportantItemsTab()
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label("ID:", GUILayout.Width(50));
                _searchImportantItemIdStr = GUILayout.TextField(_searchImportantItemIdStr, GUILayout.Width(50));

                if (GUILayout.Button("Go"))
                {
                    if (int.TryParse(_searchImportantItemIdStr, out int id) && id >= 0 && id <= 255)
                    {
                        _currentImportantItemIndex = id; _statTextCache.Clear(); GUI.FocusControl(null);
                    }
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                if (_currentImportantItemIndex < 0) _currentImportantItemIndex = 255;
                if (_currentImportantItemIndex > 255) _currentImportantItemIndex = 0;

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("<", GUILayout.Width(40), GUILayout.Height(30))) { _currentImportantItemIndex--; if (_currentImportantItemIndex < 0) _currentImportantItemIndex = 255; _statTextCache.Clear(); GUI.FocusControl(null); }

                int iid = _currentImportantItemIndex;
                string itemName = "Unknown";
                try
                {
                    string rawName = FF9TextTool.ImportantItemName(iid);
                    if (!string.IsNullOrEmpty(rawName)) itemName = SpecialFilesTranceSeek.RemoveTags(rawName);
                }
                catch { }

                bool playerHasItem = ff9item.FF9Item_IsExistImportant(iid);
                string colorHex = playerHasItem ? "FFFF00" : "888888";

                GUILayout.Label($"<b>🔑 <color=#{colorHex}>{itemName}</color> 🔑</b>\nID: {iid}", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });

                if (GUILayout.Button(">", GUILayout.Width(40), GUILayout.Height(30))) { _currentImportantItemIndex++; if (_currentImportantItemIndex > 255) _currentImportantItemIndex = 0; _statTextCache.Clear(); GUI.FocusControl(null); }
                GUILayout.EndHorizontal();

                GUILayout.BeginVertical("box");
                GUILayout.BeginHorizontal();

                if (playerHasItem)
                {
                    if (GUILayout.Button("Retirer")) { ff9item.FF9Item_RemoveImportant(iid); SoundLib.PlaySoundEffect(108); }
                }
                else
                {
                    if (GUILayout.Button("Donner")) { ff9item.FF9Item_AddImportant(iid); SoundLib.PlaySoundEffect(108); }
                }

                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }

            void DrawEventMenu(int windowID)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(_eventMenuTab == 0 ? "<color=orange><b>gEventGlobal</b></color>" : "gEventGlobal")) { _eventMenuTab = 0; _statTextCache.Clear(); GUI.FocusControl(null); }
                if (GUILayout.Button(_eventMenuTab == 1 ? "<color=orange><b>gScriptDictionary</b></color>" : "gScriptDictionary")) { _eventMenuTab = 1; _statTextCache.Clear(); GUI.FocusControl(null); }
                if (GUILayout.Button(_eventMenuTab == 2 ? "<color=orange><b>Map Vars (Global)</b></color>" : "Map Vars (Global)")) { _eventMenuTab = 2; _statTextCache.Clear(); GUI.FocusControl(null); }
                if (GUILayout.Button(_eventMenuTab == 3 ? "<color=orange><b>Local Vars (Obj)</b></color>" : "Local Vars (Obj)")) { _eventMenuTab = 3; _statTextCache.Clear(); GUI.FocusControl(null); }
                GUILayout.EndHorizontal();

                if (_eventMenuTab == 0)
                {
                    if (FF9StateSystem.EventState?.gEventGlobal == null) return;
                    byte[] g = FF9StateSystem.EventState.gEventGlobal;

                    GUILayout.BeginVertical("box");

                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("<", GUILayout.Width(30))) { _selectedGlobalVarType--; if (_selectedGlobalVarType < 0) _selectedGlobalVarType = _globalVarTypes.Length - 1; _statTextCache.Clear(); GUI.FocusControl(null); }
                    GUILayout.Label($"<b>Type : <color=cyan>{_globalVarTypes[_selectedGlobalVarType]}</color></b>", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                    if (GUILayout.Button(">", GUILayout.Width(30))) { _selectedGlobalVarType++; if (_selectedGlobalVarType >= _globalVarTypes.Length) _selectedGlobalVarType = 0; _statTextCache.Clear(); GUI.FocusControl(null); }
                    GUILayout.EndHorizontal();
                    GUILayout.Space(5);

                    bool isBit = _selectedGlobalVarType == 0;
                    int maxKey = isBit ? (g.Length * 8) - 1 : g.Length - 1;

                    GUILayout.BeginHorizontal();
                    _selectedGlobalKey = Mathf.Clamp(DrawStatUI("GlobalKey", isBit ? "Index Bit" : "Offset Byte", _selectedGlobalKey, 100), 0, maxKey);
                    if (GUILayout.Button("Refresh", GUILayout.Width(80))) { _statTextCache.Clear(); GUI.FocusControl(null); SoundLib.PlaySoundEffect(103); }
                    GUILayout.EndHorizontal();

                    GUILayout.Space(10);

                    int currentValue = 0;
                    bool canRead = true;

                    try
                    {
                        if (isBit)
                        {
                            currentValue = (g[_selectedGlobalKey >> 3] & (1 << (_selectedGlobalKey & 7))) != 0 ? 1 : 0;
                        }
                        else
                        {
                            int ofs = _selectedGlobalKey;
                            switch (_selectedGlobalVarType)
                            {
                                case 1: currentValue = g[ofs]; break; // UInt8
                                case 2: currentValue = (sbyte)g[ofs]; break; // Int8
                                case 3: currentValue = g[ofs] | (g[ofs + 1] << 8); break; // UInt16
                                case 4: currentValue = (short)(g[ofs] | (g[ofs + 1] << 8)); break; // Int16
                                case 5: currentValue = g[ofs] | (g[ofs + 1] << 8) | (g[ofs + 2] << 16); break; // UInt24
                                case 6: currentValue = g[ofs] | (g[ofs + 1] << 8) | ((sbyte)g[ofs + 2] << 16); break; // Int24
                            }
                        }
                    }
                    catch
                    {
                        canRead = false;
                        GUILayout.Label("<color=red>Erreur : Index hors limites pour ce type de données.</color>", new GUIStyle(GUI.skin.label) { richText = true });
                    }

                    if (canRead)
                    {
                        if (isBit)
                        {
                            bool bVal = currentValue == 1;
                            GUILayout.BeginHorizontal();
                            GUILayout.Label($"VARL_GenBool_{_selectedGlobalKey} :", GUILayout.Width(150));
                            bool newVal = GUILayout.Toggle(bVal, bVal ? " <color=green><b>TRUE (1)</b></color>" : " <color=red><b>FALSE (0)</b></color>", new GUIStyle(GUI.skin.toggle) { richText = true });
                            GUILayout.EndHorizontal();

                            if (newVal != bVal)
                            {
                                if (newVal) g[_selectedGlobalKey >> 3] |= (byte)(1 << (_selectedGlobalKey & 7));
                                else g[_selectedGlobalKey >> 3] &= (byte)~(1 << (_selectedGlobalKey & 7));
                                SoundLib.PlaySoundEffect(104);
                            }
                        }
                        else
                        {
                            DrawStatUI($"EvGlobVal_{_selectedGlobalKey}_{_selectedGlobalVarType}", "Valeur", currentValue, 100);

                            GUILayout.Space(10);
                            if (GUILayout.Button("<color=yellow><b>Appliquer la valeur</b></color>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Height(30)))
                            {
                                if (_statTextCache.TryGetValue($"EvGlobVal_{_selectedGlobalKey}_{_selectedGlobalVarType}", out string valStr) && int.TryParse(valStr, out int writeVal))
                                {
                                    int ofs = _selectedGlobalKey;
                                    try
                                    {
                                        switch (_selectedGlobalVarType)
                                        {
                                            case 1: // UInt8
                                            case 2: // Int8
                                                g[ofs] = (byte)(writeVal & 0xFF);
                                                break;
                                            case 3: // UInt16
                                            case 4: // Int16
                                                g[ofs] = (byte)(writeVal & 0xFF);
                                                g[ofs + 1] = (byte)((writeVal >> 8) & 0xFF);
                                                break;
                                            case 5: // UInt24
                                            case 6: // Int24
                                                g[ofs] = (byte)(writeVal & 0xFF);
                                                g[ofs + 1] = (byte)((writeVal >> 8) & 0xFF);
                                                g[ofs + 2] = (byte)((writeVal >> 16) & 0xFF);
                                                break;
                                        }
                                        SoundLib.PlaySoundEffect(104);
                                    }
                                    catch
                                    {
                                        SoundLib.PlaySoundEffect(102);
                                    }
                                }
                            }
                        }
                    }

                    GUILayout.EndVertical();
                }
                else if (_eventMenuTab == 1) DrawScriptDictionaryTab();
                else if (_eventMenuTab == 2) DrawMapVarsTab();
                else if (_eventMenuTab == 3) DrawLocalVarsTab();

                GUI.DragWindow();
            }

            private void DrawScriptDictionaryTab()
            {
                var d = FF9StateSystem.EventState?.gScriptDictionary;
                if (d == null) return;

                GUILayout.BeginHorizontal("box");
                GUILayout.Label("Créer Dict ID:", GUILayout.Width(100));
                _newOuterKeyStr = GUILayout.TextField(_newOuterKeyStr, GUILayout.Width(50));
                if (GUILayout.Button("Ajouter", GUILayout.Width(70)))
                {
                    if (int.TryParse(_newOuterKeyStr, out int newDictId) && !d.ContainsKey(newDictId))
                    {
                        d.Add(newDictId, new Dictionary<int, int>());
                        _selectedOuterKey = newDictId;
                        SoundLib.PlaySoundEffect(104);
                    }
                    else
                    {
                        SoundLib.PlaySoundEffect(102);
                    }
                    GUI.FocusControl(null);
                }
                GUILayout.EndHorizontal();

                if (d.Count == 0)
                {
                    GUILayout.Label("Aucun dictionnaire actif.");
                    return;
                }

                GUILayout.BeginHorizontal();
                foreach (int k in d.Keys.ToList())
                {
                    if (GUILayout.Button(k.ToString(), GUILayout.Width(50)))
                    {
                        _selectedOuterKey = k;
                        _statTextCache.Clear();
                        GUI.FocusControl(null);
                    }
                }
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Refresh", GUILayout.Width(80))) { _statTextCache.Clear(); GUI.FocusControl(null); SoundLib.PlaySoundEffect(103); }
                GUILayout.EndHorizontal();

                if (_selectedOuterKey != -1 && d.ContainsKey(_selectedOuterKey))
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label($"<b>Edition du Dict: <color=cyan>{_selectedOuterKey}</color></b>", new GUIStyle(GUI.skin.label) { richText = true });
                    if (GUILayout.Button("<color=red><b>Supprimer ce Dict</b></color>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Width(150)))
                    {
                        d.Remove(_selectedOuterKey);
                        _selectedOuterKey = -1;
                        SoundLib.PlaySoundEffect(104);
                        return;
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.Space(5);

                    _eventScrollPos = GUILayout.BeginScrollView(_eventScrollPos, GUILayout.Height(200));
                    var inner = d[_selectedOuterKey];
                    int col = 2;
                    int c = 0;

                    GUILayout.BeginHorizontal();
                    foreach (int ik in inner.Keys.ToList())
                    {
                        GUILayout.BeginVertical("box", GUILayout.Width(260));
                        GUILayout.BeginHorizontal();
                        DrawStatUI($"Dict_{_selectedOuterKey}_{ik}", $"Key {ik}", inner[ik], 90);

                        if (GUILayout.Button("X", GUILayout.Width(25)))
                        {
                            inner.Remove(ik);
                            _statTextCache.Remove($"Dict_{_selectedOuterKey}_{ik}");
                            SoundLib.PlaySoundEffect(104);
                        }
                        GUILayout.EndHorizontal();
                        GUILayout.EndVertical();

                        c++;
                        if (c % col == 0)
                        {
                            GUILayout.EndHorizontal();
                            GUILayout.BeginHorizontal();
                        }
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.EndScrollView();

                    GUILayout.Space(5);

                    GUILayout.BeginHorizontal("box");
                    GUILayout.Label("Nouvelle Clé:", GUILayout.Width(90));
                    _newInnerKeyStr = GUILayout.TextField(_newInnerKeyStr, GUILayout.Width(50));
                    GUILayout.Label("Val:", GUILayout.Width(30));
                    _newInnerValStr = GUILayout.TextField(_newInnerValStr, GUILayout.Width(50));
                    if (GUILayout.Button("Ajouter", GUILayout.Width(70)))
                    {
                        if (int.TryParse(_newInnerKeyStr, out int nKey) && int.TryParse(_newInnerValStr, out int nVal))
                        {
                            inner[nKey] = nVal;
                            _statTextCache[$"Dict_{_selectedOuterKey}_{nKey}"] = nVal.ToString();
                            SoundLib.PlaySoundEffect(104);
                        }
                        GUI.FocusControl(null);
                    }
                    GUILayout.EndHorizontal();

                    GUILayout.Space(5);

                    if (GUILayout.Button("<color=yellow><b>Appliquer (Modifications des Valeurs)</b></color>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Height(30)))
                    {
                        foreach (var kvp in _statTextCache.ToList())
                        {
                            if (kvp.Key.StartsWith("Dict_") && int.TryParse(kvp.Value, out int val))
                            {
                                string[] parts = kvp.Key.Split('_');
                                if (parts.Length == 3 && int.TryParse(parts[1], out int outer) && int.TryParse(parts[2], out int innerK))
                                {
                                    if (d.ContainsKey(outer) && d[outer].ContainsKey(innerK))
                                    {
                                        d[outer][innerK] = val;
                                    }
                                }
                            }
                        }
                        SoundLib.PlaySoundEffect(104);
                    }
                }
            }

            private void DrawMapVarsTab()
            {
                var ee = PersistenSingleton<EventEngine>.Instance;
                if (ee == null) return;

                byte[] mapVars = ee.GetMapVar();
                if (mapVars == null || mapVars.Length == 0)
                {
                    GUILayout.Label("Aucune Map Variable (Combat Global) active.");
                    return;
                }

                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>Variables Globales du Combat (Hades Workshop 'global')</b>", new GUIStyle(GUI.skin.label) { richText = true });

                GUILayout.BeginHorizontal();
                _selectedMapVarKey = Mathf.Clamp(DrawStatUI("MapVarKey", "Index (Offset)", _selectedMapVarKey, 110), 0, mapVars.Length - 1);

                if (GUILayout.Button("Refresh", GUILayout.Width(80)))
                {
                    _statTextCache.Clear();
                    GUI.FocusControl(null);
                    SoundLib.PlaySoundEffect(103);
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(10);

                int currentValue = mapVars[_selectedMapVarKey];
                DrawStatUI($"MapVarMod_{_selectedMapVarKey}", "Modifier UInt8", currentValue, 110);

                byte b1 = (byte)GetCachedStat($"MapVarMod_{_selectedMapVarKey}", mapVars[_selectedMapVarKey], 0, 255);

                if (_selectedMapVarKey + 1 < mapVars.Length)
                {
                    byte b2 = (byte)GetCachedStat($"MapVarMod_{_selectedMapVarKey + 1}", mapVars[_selectedMapVarKey + 1], 0, 255);
                    ushort u16 = (ushort)(b1 | (b2 << 8));
                    GUILayout.Label($"<b>Valeur UInt16 (Lecture) :</b> <color=cyan>{u16}</color>", new GUIStyle(GUI.skin.label) { richText = true });

                    if (_selectedMapVarKey + 2 < mapVars.Length)
                    {
                        byte b3 = (byte)GetCachedStat($"MapVarMod_{_selectedMapVarKey + 2}", mapVars[_selectedMapVarKey + 2], 0, 255);
                        uint u24 = (uint)(b1 | (b2 << 8) | (b3 << 16));
                        GUILayout.Label($"<b>Valeur UInt24 (Lecture) :</b> <color=cyan>{u24}</color>", new GUIStyle(GUI.skin.label) { richText = true });

                        if (_selectedMapVarKey + 3 < mapVars.Length)
                        {
                            byte b4 = (byte)GetCachedStat($"MapVarMod_{_selectedMapVarKey + 3}", mapVars[_selectedMapVarKey + 3], 0, 255);
                            uint u32 = (uint)(b1 | (b2 << 8) | (b3 << 16) | (b4 << 24));
                            int i32 = (int)u32;
                            GUILayout.Label($"<b>Valeur 32 bits (Lecture) :</b> <color=cyan>{u32}</color> (Signé : {i32})", new GUIStyle(GUI.skin.label) { richText = true });
                        }
                    }
                }

                GUILayout.Space(10);

                if (GUILayout.Button("<color=yellow><b>Appliquer</b></color>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Height(30)))
                {
                    foreach (var kvp in _statTextCache)
                    {
                        if (kvp.Key.StartsWith("MapVarMod_") && byte.TryParse(kvp.Value, out byte val))
                        {
                            if (int.TryParse(kvp.Key.Substring(10), out int idx) && idx >= 0 && idx < mapVars.Length)
                            {
                                mapVars[idx] = val;
                            }
                        }
                    }
                    SoundLib.PlaySoundEffect(104);
                }

                GUILayout.EndVertical();
            }

            private void DrawLocalVarsTab()
            {
                var ee = PersistenSingleton<EventEngine>.Instance;
                if (ee == null) return;

                List<Obj> activeObjects = new List<Obj>();
                for (ObjList objList = ee.GetActiveObjList().next; objList != null; objList = objList.next)
                {
                    if (objList.obj != null)
                        activeObjects.Add(objList.obj);
                }

                if (activeObjects.Count == 0)
                {
                    GUILayout.Label("Aucun Objet actif.");
                    return;
                }

                if (_currentObjIndex >= activeObjects.Count) _currentObjIndex = 0;

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("<", GUILayout.Width(40), GUILayout.Height(30)))
                {
                    _currentObjIndex--;
                    if (_currentObjIndex < 0) _currentObjIndex = activeObjects.Count - 1;
                    _statTextCache.Clear();
                    GUI.FocusControl(null);
                }

                Obj currObj = activeObjects[_currentObjIndex];

                string objName = (currObj.go != null && !string.IsNullOrEmpty(currObj.go.name))
                                 ? currObj.go.name
                                 : $"Sans Nom (UID: {currObj.uid})";

                GUILayout.Label($"<b>Obj: <color=#FF5555>{objName}</color></b>\nUID: {currObj.uid} ({_currentObjIndex + 1}/{activeObjects.Count})", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });

                if (GUILayout.Button(">", GUILayout.Width(40), GUILayout.Height(30)))
                {
                    _currentObjIndex++;
                    if (_currentObjIndex >= activeObjects.Count) _currentObjIndex = 0;
                    _statTextCache.Clear();
                    GUI.FocusControl(null);
                }
                GUILayout.EndHorizontal();

                if (currObj.buffer == null || currObj.buffer.Length == 0)
                {
                    GUILayout.Label("Ce monstre/objet n'a aucune variable locale (buffer vide).");
                    return;
                }

                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>Variables Locales du Monstre/Objet</b>", new GUIStyle(GUI.skin.label) { richText = true });

                int bufferOffset = currObj.vofs * 4;
                int maxHwOffset = currObj.buffer.Length - bufferOffset - 1;

                GUILayout.BeginHorizontal();
                _selectedLocalVarKey = Mathf.Clamp(DrawStatUI("LocalVarKey", "Index HW", _selectedLocalVarKey, 110), 0, maxHwOffset);

                if (GUILayout.Button("Refresh", GUILayout.Width(80)))
                {
                    _statTextCache.Clear();
                    GUI.FocusControl(null);
                    SoundLib.PlaySoundEffect(103);
                }
                GUILayout.EndHorizontal();

                GUILayout.Space(10);

                int actualIndex = _selectedLocalVarKey + bufferOffset;
                int currentLocalValue = currObj.buffer[actualIndex];

                DrawStatUI($"LocVarMod_{currObj.uid}_{_selectedLocalVarKey}", "Modifier UInt8", currentLocalValue, 110);

                byte b1 = (byte)GetCachedStat($"LocVarMod_{currObj.uid}_{_selectedLocalVarKey}", currObj.buffer[actualIndex], 0, 255);

                if (actualIndex + 1 < currObj.buffer.Length)
                {
                    byte b2 = (byte)GetCachedStat($"LocVarMod_{currObj.uid}_{_selectedLocalVarKey + 1}", currObj.buffer[actualIndex + 1], 0, 255);
                    ushort u16 = (ushort)(b1 | (b2 << 8));
                    GUILayout.Label($"<b>Valeur UInt16 (Lecture) :</b> <color=cyan>{u16}</color>", new GUIStyle(GUI.skin.label) { richText = true });

                    if (actualIndex + 2 < currObj.buffer.Length)
                    {
                        byte b3 = (byte)GetCachedStat($"LocVarMod_{currObj.uid}_{_selectedLocalVarKey + 2}", currObj.buffer[actualIndex + 2], 0, 255);
                        uint u24 = (uint)(b1 | (b2 << 8) | (b3 << 16));
                        GUILayout.Label($"<b>Valeur UInt24 (Lecture) :</b> <color=cyan>{u24}</color>", new GUIStyle(GUI.skin.label) { richText = true });

                        if (actualIndex + 3 < currObj.buffer.Length)
                        {
                            byte b4 = (byte)GetCachedStat($"LocVarMod_{currObj.uid}_{_selectedLocalVarKey + 3}", currObj.buffer[actualIndex + 3], 0, 255);
                            uint u32 = (uint)(b1 | (b2 << 8) | (b3 << 16) | (b4 << 24));
                            int i32 = (int)u32;
                            GUILayout.Label($"<b>Valeur 32 bits (Lecture) :</b> <color=cyan>{u32}</color> (Signé : {i32})", new GUIStyle(GUI.skin.label) { richText = true });
                        }
                    }
                }

                GUILayout.Space(10);
                if (GUILayout.Button("<color=yellow><b>Appliquer</b></color>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Height(30)))
                {
                    foreach (var kvp in _statTextCache)
                    {
                        if (kvp.Key.StartsWith($"LocVarMod_{currObj.uid}_") && byte.TryParse(kvp.Value, out byte val))
                        {
                            if (int.TryParse(kvp.Key.Substring($"LocVarMod_{currObj.uid}_".Length), out int offset))
                            {
                                int targetIndex = offset + bufferOffset;
                                if (targetIndex >= 0 && targetIndex < currObj.buffer.Length)
                                {
                                    currObj.buffer[targetIndex] = val;
                                }
                            }
                        }
                    }
                    SoundLib.PlaySoundEffect(104);
                }

                GUILayout.EndVertical();
            }

            private void ReloadAbilityFeatures()
            {
                try
                {
                    //ff9abil._FeatureStats.Clear();
                    string inputPath = Memoria.Assets.DataResources.Characters.Abilities.PureDirectory + Memoria.Assets.DataResources.Characters.Abilities.SAFeaturesFile;
                    Dictionary<Memoria.Data.SupportAbility, Memoria.Data.SupportingAbilityFeature> result = new Dictionary<Memoria.Data.SupportAbility, Memoria.Data.SupportingAbilityFeature>();

                    foreach (AssetManager.AssetFolder folder in AssetManager.FolderLowToHigh)
                        if (folder.TryFindAssetInModOnDisc(inputPath, out String fullPath, AssetManagerUtil.GetStreamingAssetsPath() + "/"))
                            ff9abil.LoadAbilityFeatureFile(ref result, System.IO.File.ReadAllText(fullPath), fullPath);

                    if (result.Count > 0)
                    {
                        ff9abil._FF9Abil_SaFeature = result;
                        Memoria.Prime.Log.Message("[Trance Seek Debug] AbilityFeatures rechargé avec succès !");
                        SoundLib.PlaySoundEffect(108);
                    }
                }
                catch (Exception ex)
                {
                    Memoria.Prime.Log.Error(ex, "[Trance Seek Debug] Erreur lors du rechargement de AbilityFeatures.");
                }
            }

            private void ReloadBattlePatch()
            {
                try
                {
                    Type dataPatchersType = typeof(BTL_SCENE).Assembly.GetType("Memoria.DataPatchers");
                    if (dataPatchersType == null)
                    {
                        Memoria.Prime.Log.Warning("[Trance Seek Debug] Impossible de trouver le type Memoria.DataPatchers.");
                        SoundLib.PlaySoundEffect(102);
                        return;
                    }

                    FieldInfo battlePatchField = dataPatchersType.GetField("_battlePatch", BindingFlags.NonPublic | BindingFlags.Static);
                    FieldInfo currentModField = dataPatchersType.GetField("CurrentModReading", BindingFlags.Public | BindingFlags.Static);
                    MethodInfo patchBattlesMethod = dataPatchersType.GetMethod("PatchBattles", BindingFlags.NonPublic | BindingFlags.Static);
                    MethodInfo applyBattlePatchMethod = dataPatchersType.GetMethod("ApplyBattlePatch", BindingFlags.Public | BindingFlags.Static);

                    if (battlePatchField == null || patchBattlesMethod == null)
                    {
                        SoundLib.PlaySoundEffect(102);
                        return;
                    }

                    System.Collections.IList patchList = battlePatchField.GetValue(null) as System.Collections.IList;
                    if (patchList != null)
                        patchList.Clear();

                    int loadedFilesCount = 0;
                    foreach (AssetManager.AssetFolder folder in AssetManager.FolderLowToHigh)
                    {
                        if (String.IsNullOrEmpty(folder.FolderPath))
                            continue;

                        if (currentModField != null)
                            currentModField.SetValue(null, folder.FolderPath);

                        if (folder.TryFindAssetInModOnDisc("BattlePatch.txt", out String battlePath, AssetManagerUtil.GetStreamingAssetsPath() + "/"))
                        {
                            String[] lines = System.IO.File.ReadAllLines(battlePath);
                            patchBattlesMethod.Invoke(null, new object[] { lines });
                            loadedFilesCount++;
                        }
                    }

                    if (SceneDirector.IsBattleScene() && FF9StateSystem.Battle?.FF9Battle?.btl_scene != null && applyBattlePatchMethod != null)
                    {
                        BTL_SCENE currentScene = FF9StateSystem.Battle.FF9Battle.btl_scene;
                        applyBattlePatchMethod.Invoke(null, new object[] { currentScene });

                        if (Memoria.Configuration.Battle.SFXRework && currentScene.atk != null)
                        {
                            foreach (AA_DATA aa in currentScene.atk)
                            {
                                if (aa?.Info != null && !String.IsNullOrEmpty(aa.Info.SequenceFile))
                                {
                                    String sequenceText = AssetManager.LoadString(aa.Info.SequenceFile);
                                    if (sequenceText != null)
                                        aa.Info.VfxAction = new UnifiedBattleSequencer.BattleAction(sequenceText);
                                }
                            }
                        }

                        _cachedBtlName = null;
                        _statTextCache.Clear();
                    }

                    Memoria.Prime.Log.Message($"[Trance Seek Debug] BattlePatch.txt rechargé avec succès ({loadedFilesCount} fichier(s)) !");
                    SoundLib.PlaySoundEffect(108);
                }
                catch (Exception ex)
                {
                    Memoria.Prime.Log.Error(ex, "[Trance Seek Debug] Erreur lors du rechargement de BattlePatch.txt.");
                    SoundLib.PlaySoundEffect(102);
                }
            }

            private void ReloadAllTexts()
            {
                try
                {
                    FF9TextTool.UpdateTextLocalizationNow();

                    if (FF9TextTool.BattleZoneId != -1)
                        FF9TextTool.UpdateBattleTextNow(FF9TextTool.BattleZoneId);

                    if (FF9TextTool.FieldZoneId != -1)
                        FF9TextTool.UpdateFieldTextNow(FF9TextTool.FieldZoneId);

                    Memoria.Prime.Log.Message("[Trance Seek Debug] Textes rechargés avec succès !");
                    SoundLib.PlaySoundEffect(108);
                }
                catch (Exception ex)
                {
                    Memoria.Prime.Log.Error(ex, "[Trance Seek Debug] Erreur lors du rechargement des textes.");
                }
            }

            void DrawLangMenu(int windowID)
            {
                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>Changer la langue du jeu</b>", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                GUILayout.Space(10);

                string currentLang = Memoria.Assets.Localization.CurrentLanguage;

                GUILayout.BeginHorizontal();
                if (GUILayout.Button($"Langue Actuelle : <b>{currentLang}</b>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Height(35)))
                {
                    _showLangDropdown = !_showLangDropdown;
                    SoundLib.PlaySoundEffect(103);
                }
                GUILayout.EndHorizontal();

                if (_showLangDropdown)
                {
                    GUILayout.BeginVertical("box");
                    _langScrollPos = GUILayout.BeginScrollView(_langScrollPos, GUILayout.Height(120));

                    foreach (string lang in Memoria.Assets.Localization.KnownLanguages)
                    {
                        bool isSelected = (currentLang == lang);
                        string optionText = isSelected ? $"<color=orange>{lang}</color>" : lang;

                        if (GUILayout.Button(optionText, new GUIStyle(GUI.skin.button) { richText = true, alignment = TextAnchor.MiddleLeft }))
                        {
                            _showLangDropdown = false;
                            SoundLib.PlaySoundEffect(103);

                            Memoria.Assets.Localization.SetCurrentLanguage(lang, null, null, false);
                            ReloadAllTexts();
                        }
                    }
                    GUILayout.EndScrollView();
                    GUILayout.EndVertical();
                }

                GUILayout.EndVertical();
                GUI.DragWindow();
            }

            void DrawFieldMenu(int windowID)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(_fieldMenuTab == 0 ? "<color=orange><b>Acteurs & Anim</b></color>" : "Acteurs & Anim")) { _fieldMenuTab = 0; GUI.FocusControl(null); }
                if (GUILayout.Button(_fieldMenuTab == 1 ? "<color=orange><b>Camera Field</b></color>" : "Camera Field")) { _fieldMenuTab = 1; GUI.FocusControl(null); }
                GUILayout.EndHorizontal();
                GUILayout.Space(10);

                if (_fieldMenuTab == 0) DrawFieldActorsTab();
                else if (_fieldMenuTab == 1) DrawCameraFieldTab();

                GUI.DragWindow();
            }

            private void DrawCameraFieldTab()
            {
                var fieldmap = PersistenSingleton<EventEngine>.Instance?.fieldmap;
                if (fieldmap == null)
                {
                    GUILayout.Label("Aucune carte active.");
                    return;
                }

                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>Coordonnees Camera (VRP) Actuelles</b>", new GUIStyle(GUI.skin.label) { richText = true });
                GUILayout.Space(5);
                GUILayout.Label($"X : {fieldmap.curVRP.x:F2}");
                GUILayout.Label($"Y : {fieldmap.curVRP.y:F2}");
                GUILayout.EndVertical();

                GUILayout.Space(10);

                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>Fonction : MoveCamera (EBG_scene2DScroll)</b>", new GUIStyle(GUI.skin.label) { richText = true });
                GUILayout.Space(5);

                GUILayout.BeginHorizontal();
                GUILayout.Label("X:", GUILayout.Width(20));
                _camInputX = GUILayout.TextField(_camInputX, GUILayout.Width(50));
                GUILayout.Label("Y:", GUILayout.Width(20));
                _camInputY = GUILayout.TextField(_camInputY, GUILayout.Width(50));
                GUILayout.EndHorizontal();

                GUILayout.BeginHorizontal();
                GUILayout.Label("Durée:", GUILayout.Width(45));
                _camInputDuration = GUILayout.TextField(_camInputDuration, GUILayout.Width(40));
                GUILayout.Label("Type:", GUILayout.Width(40));
                _camInputType = GUILayout.TextField(_camInputType, GUILayout.Width(40));
                GUILayout.EndHorizontal();

                GUILayout.Space(5);
                if (GUILayout.Button("<color=yellow><b>Executer MoveCamera</b></color>", new GUIStyle(GUI.skin.button) { richText = true }))
                {
                    if (short.TryParse(_camInputX, out short x) &&
                        short.TryParse(_camInputY, out short y) &&
                        ushort.TryParse(_camInputDuration, out ushort duration) &&
                        byte.TryParse(_camInputType, out byte type))
                    {
                        _isCameraDragMode = false;
                        fieldmap.EBG_scene2DScroll(x, y, duration, type);
                        SoundLib.PlaySoundEffect(104);
                    }
                    GUI.FocusControl(null);
                }
                GUILayout.EndVertical();

                GUILayout.Space(15);

                string btnText = _isCameraDragMode ? "<color=red><b>Desactiver Mode Libre Camera</b></color>" : "<color=green><b>Activer Mode Libre Camera</b></color>";
                if (GUILayout.Button(btnText, new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Height(40)))
                {
                    _isCameraDragMode = !_isCameraDragMode;

                    if (_isCameraDragMode)
                    {
                        _targetCamX = fieldmap.curVRP.x;
                        _targetCamY = fieldmap.curVRP.y;
                    }
                    else
                    {
                        fieldmap.EBG_scene2DScrollRelease(30, 0);
                    }

                    SoundLib.PlaySoundEffect(103);
                    GUI.FocusControl(null);
                }

                if (_isCameraDragMode)
                {
                    GUILayout.Space(10);
                    GUILayout.Label("<i>Utilisez les <b>fleches du clavier</b> pour deplacer la camera.\nMaintenez <b>SHIFT</b> pour aller plus vite.</i>", new GUIStyle(GUI.skin.label) { richText = true });
                }
            }

            private void DrawFieldActorsTab()
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Rafraichir les Acteurs", GUILayout.Width(160), GUILayout.Height(30)))
                {
                    _cachedActors = UnityEngine.Object.FindObjectsOfType<FieldMapActor>();
                    _currentActorIndex = 0;
                    SoundLib.PlaySoundEffect(103);
                }
                if (GUILayout.Button("Restaurer Animations", GUILayout.Width(160), GUILayout.Height(30)))
                {
                    RestoreAllFieldAnimations();
                    SoundLib.PlaySoundEffect(103);
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(5);

                if (_cachedActors == null)
                    _cachedActors = UnityEngine.Object.FindObjectsOfType<FieldMapActor>();

                if (_cachedActors == null || _cachedActors.Length == 0)
                {
                    GUILayout.Label("Aucun acteur trouve sur cette carte.");
                    return;
                }

                if (_currentActorIndex >= _cachedActors.Length) _currentActorIndex = 0;

                FieldMapActor currentFma = _cachedActors[_currentActorIndex];
                Actor actor = currentFma?.actor;

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("<", GUILayout.Width(40), GUILayout.Height(30))) { _currentActorIndex--; if (_currentActorIndex < 0) _currentActorIndex = _cachedActors.Length - 1; GUI.FocusControl(null); }

                string actorName = actor != null && actor.go != null ? actor.go.name : "Acteur Inconnu";
                int modelId = actor != null ? actor.model : -1;

                GUILayout.Label($"<b><color=#00FFFF>{actorName}</color></b>\nModel ID: {modelId} ({_currentActorIndex + 1}/{_cachedActors.Length})", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });

                if (GUILayout.Button(">", GUILayout.Width(40), GUILayout.Height(30))) { _currentActorIndex++; if (_currentActorIndex >= _cachedActors.Length) _currentActorIndex = 0; GUI.FocusControl(null); }
                GUILayout.EndHorizontal();
                GUILayout.Space(5);

                GUILayout.BeginVertical("box");
                bool prevTint = _enableTint;
                _enableTint = GUILayout.Toggle(_enableTint, " <b>Activer le ciblage visuel (Magenta)</b>", new GUIStyle(GUI.skin.toggle) { richText = true });

                if (prevTint != _enableTint && _lastTintedFma != null)
                {
                    foreach (var kvp in _originalColors)
                    {
                        if (kvp.Key != null) kvp.Key.material.color = _enableTint ? Color.magenta : kvp.Value;
                    }
                }
                GUILayout.EndVertical();
                GUILayout.Space(5);

                if (actor != null && actor.go != null)
                {
                    if (_lastTintedFma != currentFma)
                    {
                        RestoreTint();
                        if (currentFma != null && currentFma.actor != null && currentFma.actor.go != null)
                        {
                            _lastTintedFma = currentFma;
                            foreach (Renderer r in currentFma.actor.go.GetComponentsInChildren<Renderer>())
                            {
                                _originalColors[r] = r.material.color;
                                if (_enableTint) r.material.color = Color.magenta;
                            }
                        }
                    }

                    GUILayout.BeginVertical("box");
                    GUILayout.Label("<b>Position & Rotation de l'Acteur</b>", new GUIStyle(GUI.skin.label) { richText = true });

                    GUILayout.BeginHorizontal();
                    GUILayout.Label("X:", GUILayout.Width(20));
                    _posX = GUILayout.TextField(_posX, GUILayout.Width(60));
                    GUILayout.Label("Y:", GUILayout.Width(20));
                    _posY = GUILayout.TextField(_posY, GUILayout.Width(60));
                    GUILayout.Label("Z:", GUILayout.Width(20));
                    _posZ = GUILayout.TextField(_posZ, GUILayout.Width(60));
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    GUILayout.Label("Rot Y (0-255):", GUILayout.Width(85));
                    _rotY = GUILayout.TextField(_rotY, GUILayout.Width(60));
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("Lire Pos/Rot", GUILayout.Width(100)))
                    {
                        _posX = actor.go.transform.position.x.ToString("F0");
                        _posY = actor.go.transform.position.y.ToString("F0");
                        _posZ = actor.go.transform.position.z.ToString("F0");

                        _rotY = (Mathf.RoundToInt(actor.rotAngle[1] / 360f * 256f) % 256).ToString();

                        SoundLib.PlaySoundEffect(103);
                        GUI.FocusControl(null);
                    }

                    if (GUILayout.Button("<color=yellow><b>Appliquer</b></color>", new GUIStyle(GUI.skin.button) { richText = true }))
                    {
                        float posx = 0f, posy = 0f, posz = 0f, nRotY = 0f;

                        bool posParsed = float.TryParse(_posX.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out posx) &&
                                         float.TryParse(_posY.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out posy) &&
                                         float.TryParse(_posZ.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out posz);

                        bool rotParsed = float.TryParse(_rotY.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out nRotY);

                        if (posParsed)
                        {
                            actor.pos[0] = actor.lastx = posx;
                            actor.pos[1] = actor.lasty = posy;
                            actor.pos[2] = actor.lastz = posz;

                            actor.fieldMapActorController?.SetPosition(new Vector3(posx, posy, posz), true, true);
                        }

                        if (rotParsed)
                        {
                            Int32 angle = (Int32)nRotY;
                            Vector3 eulerAngles2 = actor.go.transform.localRotation.eulerAngles;
                            eulerAngles2.y = (float)(angle / 256.0 * 360.0);
                            actor.rotAngle[1] = eulerAngles2.y;
                        }

                        if (posParsed || rotParsed)
                            SoundLib.PlaySoundEffect(104);

                        GUI.FocusControl(null);
                    }

                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();
                    GUILayout.Space(5);
                    GUILayout.BeginVertical("box");
                    GUILayout.Label("<b>Shader de l'Acteur</b>", new GUIStyle(GUI.skin.label) { richText = true });

                    GUILayout.BeginHorizontal();
                    GUILayout.Label($"Actuel : <color=cyan>{_lastReadShader}</color>", new GUIStyle(GUI.skin.label) { richText = true });
                    GUILayout.EndHorizontal();

                    GUILayout.BeginHorizontal();
                    GUILayout.Label("Nom:", GUILayout.Width(40));
                    _actorShaderInput = GUILayout.TextField(_actorShaderInput, GUILayout.Width(150));

                    if (GUILayout.Button("Lire", GUILayout.Width(50)))
                    {
                        Renderer firstRenderer = actor.go.GetComponentInChildren<Renderer>();
                        if (firstRenderer != null && firstRenderer.sharedMaterial != null && firstRenderer.sharedMaterial.shader != null)
                        {
                            _lastReadShader = firstRenderer.sharedMaterial.shader.name;
                            _actorShaderInput = _lastReadShader;
                            SoundLib.PlaySoundEffect(103);
                        }
                        else
                        {
                            _lastReadShader = "Aucun Renderer trouvé";
                            SoundLib.PlaySoundEffect(102);
                        }
                        GUI.FocusControl(null);
                    }

                    if (GUILayout.Button("<color=yellow><b>Appliquer</b></color>", new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Width(80)))
                    {
                        Shader newShader = ShadersLoader.Find(_actorShaderInput);
                        if (newShader != null)
                        {
                            foreach (Renderer r in actor.go.GetComponentsInChildren<Renderer>())
                            {
                                foreach (Material m in r.materials)
                                {
                                    m.shader = newShader;
                                }
                            }
                            _lastReadShader = newShader.name;
                            SoundLib.PlaySoundEffect(104);
                        }
                        else
                        {
                            Memoria.Prime.Log.Warning($"[DebugMenu] Impossible de trouver le shader : {_actorShaderInput}");
                            SoundLib.PlaySoundEffect(102);
                        }
                        GUI.FocusControl(null);
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();
                    GUILayout.Space(5);

                    Animation animComp = actor.go.GetComponentInChildren<Animation>();
                    if (animComp != null)
                    {
                        string identifier = "";
                        foreach (AnimationState state in animComp)
                        {
                            string[] parts = state.name.Split('_');
                            if (parts.Length >= 4)
                            {
                                identifier = $"{parts[1]}_{parts[2]}_{parts[3]}";
                                break;
                            }
                        }

                        List<KeyValuePair<Int32, String>> anims = new List<KeyValuePair<Int32, String>>();

                        if (!string.IsNullOrEmpty(identifier))
                        {
                            foreach (KeyValuePair<Int32, String> anim in FF9DBAll.AnimationDB)
                            {
                                if (anim.Value.Length > 4 && anim.Value.Substring(4).StartsWith(identifier))
                                {
                                    anims.Add(anim);
                                }
                            }
                        }
                        else
                        {
                            foreach (AnimationState state in animComp)
                            {
                                foreach (var dbAnim in FF9DBAll.AnimationDB)
                                {
                                    if (dbAnim.Value == state.name)
                                    {
                                        anims.Add(dbAnim);
                                        break;
                                    }
                                }
                            }
                        }

                        GUILayout.BeginHorizontal("box");
                        GUILayout.Label("<b>Forcer Anim ID :</b>", new GUIStyle(GUI.skin.label) { richText = true }, GUILayout.Width(110));
                        _customAnimIdInput = GUILayout.TextField(_customAnimIdInput, GUILayout.Width(60));

                        GUILayout.Label($"  <i>(Anim. lue : <color=yellow>{_lastPlayedAnimInfo}</color>)</i>", new GUIStyle(GUI.skin.label) { richText = true });

                        if (GUILayout.Button("Jouer", GUILayout.Width(80)))
                        {
                            if (int.TryParse(_customAnimIdInput, out int customId))
                            {
                                if (FF9DBAll.AnimationDB.TryGetValue(customId, out string customAnimName))
                                {
                                    try
                                    {
                                        _lastPlayedAnimInfo = customId.ToString();

                                        if (!_originalIdles.ContainsKey(actor)) _originalIdles[actor] = actor.idle;

                                        bool isLoaded = animComp[customAnimName] != null;
                                        if (!isLoaded) AnimationFactory.AddAnimWithAnimatioName(actor.go, customAnimName);

                                        actor.idle = (ushort)customId;
                                        actor.anim = (ushort)customId;

                                        animComp.Play(customAnimName);
                                        SoundLib.PlaySoundEffect(103);
                                    }
                                    catch (Exception ex)
                                    {
                                        Memoria.Prime.Log.Message($"[DebugMenu] Erreur lecture anim custom {customId} : {ex.Message}");
                                    }
                                }
                                else
                                {
                                    Memoria.Prime.Log.Message($"[DebugMenu] L'Anim ID {customId} n'existe pas dans le dictionnaire.");
                                }
                            }
                            GUI.FocusControl(null);
                        }
                        GUILayout.EndHorizontal();
                        GUILayout.Space(5);

                        if (anims.Count > 0)
                        {
                            GUILayout.Label($"<b>Base de donnees : {anims.Count} animations trouvees</b>", new GUIStyle(GUI.skin.label) { richText = true });
                            _fieldScrollPos = GUILayout.BeginScrollView(_fieldScrollPos, GUILayout.Height(460));

                            int col = 2;
                            int c = 0;
                            GUILayout.BeginHorizontal();
                            foreach (KeyValuePair<Int32, String> animKvp in anims)
                            {
                                int animId = animKvp.Key;
                                string animName = animKvp.Value;

                                bool isLoaded = animComp[animName] != null;
                                string btnText = isLoaded ? $"<color=#AADDFF>{animName}</color>" : animName;

                                if (GUILayout.Button(btnText, new GUIStyle(GUI.skin.button) { richText = true }, GUILayout.Width(225)))
                                {
                                    try
                                    {
                                        _lastPlayedAnimInfo = animId.ToString();

                                        if (!_originalIdles.ContainsKey(actor))
                                        {
                                            _originalIdles[actor] = actor.idle;
                                        }

                                        if (!isLoaded) AnimationFactory.AddAnimWithAnimatioName(actor.go, animName);

                                        actor.idle = (ushort)animId;
                                        actor.anim = (ushort)animId;

                                        animComp.Play(animName);
                                        SoundLib.PlaySoundEffect(103);
                                    }
                                    catch (Exception ex)
                                    {
                                        Memoria.Prime.Log.Message($"[DebugMenu] Error reading anim {animName} : {ex.Message}");
                                    }
                                }

                                c++;
                                if (c % col == 0)
                                {
                                    GUILayout.EndHorizontal();
                                    GUILayout.BeginHorizontal();
                                }
                            }
                            GUILayout.EndHorizontal();
                            GUILayout.EndScrollView();
                        }
                        else
                        {
                            GUILayout.Label("Aucune animation trouvee.");
                        }
                    }
                }
                else
                {
                    GUILayout.Label("L'acteur est invalide ou a ete detruit.");
                }
            }

            void DrawTriggerBattleMenu(int windowID)
            {
                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>Lancer un combat</b>", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                GUILayout.Space(10);

                GUILayout.BeginHorizontal();
                GUILayout.Label("Battle ID:", GUILayout.Width(100));
                _battleIdStr = GUILayout.TextField(_battleIdStr, GUILayout.Width(100));
                GUILayout.EndHorizontal();

                GUILayout.BeginHorizontal();
                GUILayout.Label("Group ID:", GUILayout.Width(100));
                _battleGroupStr = GUILayout.TextField(_battleGroupStr, GUILayout.Width(100));
                GUILayout.EndHorizontal();

                GUILayout.Space(15);

                if (GUILayout.Button("Lancer le combat", GUILayout.Height(40)))
                {
                    if (int.TryParse(_battleIdStr, out int battleId) && battleId >= 0 &&
                        sbyte.TryParse(_battleGroupStr, out sbyte groupId) && groupId >= -1)
                    {
                        if (!FF9BattleDB.SceneData.Any(kvp => kvp.Value == battleId))
                        {
                            Memoria.Prime.Log.Warning($"[DebugMenu] Impossible de lancer le combat : l'ID {battleId} n'existe pas dans SceneData !");
                            SoundLib.PlaySoundEffect(102);
                            return;
                        }

                        _showMenu = false;
                        SoundLib.PlaySoundEffect(103);
                        //PersistenSingleton<EventEngine>.Instance.TriggerDebugBattle(battleId, groupId);
                    }
                    else
                    {
                        SoundLib.PlaySoundEffect(102);
                    }
                }

                GUILayout.EndVertical();
                GUI.DragWindow();
            }

            void DrawTeleportFieldMenu(int windowID)
            {
                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>Téléportation Field</b>", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                GUILayout.Space(5);

                int currentMapNo = FF9StateSystem.Common?.FF9 != null ? FF9StateSystem.Common.FF9.fldMapNo : -1;
                int currentSc = FF9StateSystem.EventState != null ? FF9StateSystem.EventState.ScenarioCounter : -1;
                GUILayout.Label($"<i>Actuel — Field: <color=cyan>{currentMapNo}</color> | Scenario: <color=yellow>{currentSc}</color></i>", new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });

                GUILayout.Space(10);

                GUILayout.BeginHorizontal();
                GUILayout.Label("Field ID:", GUILayout.Width(120));
                _teleportFieldIdStr = GUILayout.TextField(_teleportFieldIdStr, GUILayout.Width(100));
                GUILayout.EndHorizontal();

                GUILayout.BeginHorizontal();
                GUILayout.Label("ScenarioCounter:", GUILayout.Width(120));
                _teleportScenarioCounterStr = GUILayout.TextField(_teleportScenarioCounterStr, GUILayout.Width(100));
                GUILayout.EndHorizontal();

                GUILayout.Space(15);

                if (GUILayout.Button("Se téléporter", GUILayout.Height(40)))
                {
                    if (short.TryParse(_teleportFieldIdStr, out short fieldId) && fieldId > 0 &&
                        int.TryParse(_teleportScenarioCounterStr, out int scenarioCounter) && scenarioCounter >= 0)
                    {
                        TeleportToField(fieldId, scenarioCounter);
                    }
                    else
                    {
                        SoundLib.PlaySoundEffect(102);
                    }
                }

                GUILayout.EndVertical();
                GUI.DragWindow();
            }

            private void TeleportToField(short fieldId, int scenarioCounter)
            {
                EventEngine ee = PersistenSingleton<EventEngine>.Instance;
                if (ee == null || FF9StateSystem.EventState == null || FF9StateSystem.Field?.FF9Field == null)
                {
                    SoundLib.PlaySoundEffect(102);
                    return;
                }

                CloseAllSubMenus();
                _showMenu = false;
                SoundLib.PlaySoundEffect(103);

                FF9StateSystem.EventState.ScenarioCounter = scenarioCounter;

                MethodInfo setNextMapMethod = typeof(EventEngine).GetMethod("SetNextMap", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (setNextMapMethod != null)
                {
                    setNextMapMethod.Invoke(ee, new object[] { (int)fieldId });
                }
                else
                {
                    ETb.YWindow_CloseAll(true);
                    FF9StateSystem.Field.FF9Field.loc.map.nextMapNo = fieldId;
                }

                FF9StateSystem.Common.FF9.btl_rain = 0;
                FF9StateSystem.Field.FF9Field.loc.map.nextMode = 1;
                FF9StateSystem.Field.FF9Field.attr |= 1U;
                PersistenSingleton<FF9StateSystem>.Instance.attr |= 2U;

                Memoria.Prime.Log.Message($"[DebugMenu] Téléportation vers Field {fieldId} avec ScenarioCounter = {scenarioCounter}.");
            }

            private void StartSearchIndexBuild()
            {
                if (_isIndexingSearch)
                    return;

                StartCoroutine(BuildSearchIndexCoroutine());
            }

            private System.Collections.IEnumerator BuildSearchIndexCoroutine()
            {
                _isIndexingSearch = true;
                _monsterIndex.Clear();
                _attackIndex.Clear();
                _filteredMonsters.Clear();
                _filteredAttacks.Clear();
                _indexProgress = 0;

                // Collect and sort all battle scenes by BattleId
                List<KeyValuePair<string, int>> scenesToRead = new List<KeyValuePair<string, int>>(FF9BattleDB.SceneData);
                scenesToRead.Sort((a, b) => a.Value.CompareTo(b.Value));

                _indexTotal = scenesToRead.Count;
                const int scenesPerFrame = 15;

                // Reused across iterations to minimize GC allocations
                Dictionary<int, string> battleTexts = new Dictionary<int, string>();

                for (int i = 0; i < scenesToRead.Count; i++)
                {
                    KeyValuePair<string, int> kvp = scenesToRead[i];
                    _indexProgress = i + 1;

                    try
                    {
                        string sceneName = kvp.Key.StartsWith("BSC_") ? kvp.Key.Substring(4) : kvp.Key;
                        int battleId = kvp.Value;

                        BTL_SCENE scene = new BTL_SCENE();
                        scene.ReadBattleScene(sceneName);

                        // Load cumulative vanilla + mod battle texts and resolve [TXID=...] tags
                        battleTexts.Clear();
                        try
                        {
                            string mesPath = Memoria.Assets.EmbadedTextResources.GetCurrentPath("/Battle/" + battleId + ".mes");
                            FF9TextTool.ImportWithCumulativeModFiles<Int32>(mesPath, (id, str) => battleTexts[id] = str);
                        }
                        catch { }

                        int typCount = scene.MonAddr != null ? Math.Min(scene.header.TypCount, scene.MonAddr.Length) : 0;
                        for (int m = 0; m < typCount; m++)
                        {
                            SB2_MON_PARM mon = scene.MonAddr[m];
                            if (mon == null) continue;

                            string rawMobName = battleTexts.TryGetValue(m, out string foundMobName) ? foundMobName : null;
                            string mobName = CleanAndResolveBattleText(rawMobName, $"Monster_{battleId}_{m}");

                            _monsterIndex.Add(new IndexedMonster
                            {
                                BattleId = battleId,
                                MonsterIndex = m,
                                Name = mobName,
                                MaxHP = mon.MaxHP,
                                Categories = mon.Category ?? new EnemyCategorySet(),
                                Weak = mon.WeakElement ?? new ElementSet(),
                                Half = mon.HalfElement ?? new ElementSet(),
                                Guard = mon.GuardElement ?? new ElementSet(),
                                Absorb = mon.AbsorbElement ?? new ElementSet(),
                                ResistStatus = mon.ResistStatus,
                                InitialStatus = mon.InitialStatus,
                                IsBoss = (mon.InitialStatus & BattleStatus.EasyKill) != 0,
                                IsElite = (mon.Category != null && mon.Category.Contains(TranceSeekEnemyCategory.Elite)) || (mon.Flags & 128) != 0
                            });
                        }

                        int atkCount = scene.atk != null ? Math.Min(scene.header.AtkCount, scene.atk.Length) : 0;
                        for (int a = 0; a < atkCount; a++)
                        {
                            AA_DATA atk = scene.atk[a];
                            if (atk == null || atk.Ref == null) continue;

                            int textIdx = scene.header.TypCount + a;
                            string rawAtkName = (battleTexts.TryGetValue(textIdx, out string foundAtkName) && !string.IsNullOrEmpty(foundAtkName))
                                ? foundAtkName
                                : atk.Name;
                            string atkName = CleanAndResolveBattleText(rawAtkName, $"Atk_{a}");

                            _attackIndex.Add(new IndexedEnemyAttack
                            {
                                BattleId = battleId,
                                AttackIndex = a,
                                Name = atkName,
                                ScriptId = atk.Ref.ScriptId,
                                Power = atk.Ref.Power,
                                MpCost = atk.MP,
                                StatusSet = atk.AddStatusNo,
                                Elements = atk.Ref.Elements ?? new ElementSet()
                            });
                        }
                    }
                    catch { }

                    // Yield every batch of scenes to prevent freezing Unity
                    if ((i + 1) % scenesPerFrame == 0)
                        yield return null;
                }

                _isIndexingSearch = false;
                _searchResultsDirty = true;
                SoundLib.PlaySoundEffect(108);
            }

            private System.Collections.IEnumerator BuildSearchIndexCoroutine(int scope)
            {
                _isIndexingSearch = true;
                _monsterIndex.Clear();
                _attackIndex.Clear();
                _filteredMonsters.Clear();
                _filteredAttacks.Clear();
                _indexProgress = 0;

                // Prépare la liste des BattleId à scanner (sans doublon de scène)
                Dictionary<int, List<int>> battleToMonsterFilter = new Dictionary<int, List<int>>();
                List<KeyValuePair<string, int>> scenesToRead = new List<KeyValuePair<string, int>>();

                if (scope == 0) // Périmètre Bestiaire
                {
                    foreach (BestiaryDisplayEntry entry in TranceSeekBestiaryDB.DisplayDatabase.Values)
                    {
                        if (!battleToMonsterFilter.TryGetValue(entry.BattleId, out List<int> list))
                        {
                            list = new List<int>();
                            battleToMonsterFilter[entry.BattleId] = list;
                            if (FF9BattleDB.SceneData.TryGetKey(entry.BattleId, out string sceneKey) && !string.IsNullOrEmpty(sceneKey))
                                scenesToRead.Add(new KeyValuePair<string, int>(sceneKey, entry.BattleId));
                        }
                        if (!list.Contains(entry.MonsterIndex))
                            list.Add(entry.MonsterIndex);
                    }
                }
                else // Périmètre complet (FF9BattleDB.SceneData)
                {
                    foreach (KeyValuePair<string, int> kvp in FF9BattleDB.SceneData)
                        scenesToRead.Add(kvp);
                }

                _indexTotal = scenesToRead.Count;
                const int scenesPerFrame = 15;

                for (int i = 0; i < scenesToRead.Count; i++)
                {
                    KeyValuePair<string, int> kvp = scenesToRead[i];
                    _indexProgress = i + 1;

                    try
                    {
                        string sceneName = kvp.Key.StartsWith("BSC_") ? kvp.Key.Substring(4) : kvp.Key;
                        int battleId = kvp.Value;

                        BTL_SCENE scene = new BTL_SCENE();
                        scene.ReadBattleScene(sceneName);

                        string[] texts = null;
                        try { texts = FF9TextTool.GetBattleText(battleId); } catch { }

                        int typCount = scene.MonAddr != null ? Math.Min(scene.header.TypCount, scene.MonAddr.Length) : 0;
                        List<int> allowedIndices = null;
                        if (scope == 0)
                            battleToMonsterFilter.TryGetValue(battleId, out allowedIndices);

                        for (int m = 0; m < typCount; m++)
                        {
                            if (allowedIndices != null && !allowedIndices.Contains(m))
                                continue;

                            SB2_MON_PARM mon = scene.MonAddr[m];
                            if (mon == null) continue;

                            string mobName = (texts != null && m < texts.Length && !string.IsNullOrEmpty(texts[m]))
                                ? SpecialFilesTranceSeek.RemoveTags(texts[m])
                                : $"Monster_{battleId}_{m}";

                            _monsterIndex.Add(new IndexedMonster
                            {
                                BattleId = battleId,
                                MonsterIndex = m,
                                Name = mobName,
                                MaxHP = mon.MaxHP,
                                Categories = mon.Category ?? new EnemyCategorySet(),
                                Weak = mon.WeakElement ?? new ElementSet(),
                                Half = mon.HalfElement ?? new ElementSet(),
                                Guard = mon.GuardElement ?? new ElementSet(),
                                Absorb = mon.AbsorbElement ?? new ElementSet(),
                                ResistStatus = mon.ResistStatus,
                                InitialStatus = mon.InitialStatus,
                                IsBoss = (mon.InitialStatus & BattleStatus.EasyKill) != 0,
                                IsElite = (mon.Category != null && mon.Category.Contains(TranceSeekEnemyCategory.Elite)) || (mon.Flags & 128) != 0
                            });
                        }

                        int atkCount = scene.atk != null ? Math.Min(scene.header.AtkCount, scene.atk.Length) : 0;
                        for (int a = 0; a < atkCount; a++)
                        {
                            AA_DATA atk = scene.atk[a];
                            if (atk == null || atk.Ref == null) continue;

                            int textIdx = scene.header.TypCount + a;
                            string atkName = (texts != null && textIdx < texts.Length && !string.IsNullOrEmpty(texts[textIdx]))
                                ? SpecialFilesTranceSeek.RemoveTags(texts[textIdx])
                                : (!string.IsNullOrEmpty(atk.Name) ? SpecialFilesTranceSeek.RemoveTags(atk.Name) : $"Atk_{a}");

                            _attackIndex.Add(new IndexedEnemyAttack
                            {
                                BattleId = battleId,
                                AttackIndex = a,
                                Name = atkName,
                                ScriptId = atk.Ref.ScriptId,
                                Power = atk.Ref.Power,
                                MpCost = atk.MP,
                                StatusSet = atk.AddStatusNo,
                                Elements = atk.Ref.Elements ?? new ElementSet()
                            });
                        }
                    }
                    catch { }

                    // Rend la main à Unity toutes les 15 scènes pour éviter tout freeze
                    if ((i + 1) % scenesPerFrame == 0)
                        yield return null;
                }

                _isIndexingSearch = false;
                _searchResultsDirty = true;
                SoundLib.PlaySoundEffect(108);
            }

            private void ApplySearchFilters()
            {
                _searchResultsDirty = false;
                _searchPage = 0;
                _searchScrollPos = Vector2.zero;

                string nameQuery = string.IsNullOrEmpty(_filterNameStr) ? null : _filterNameStr.Trim();

                if (_searchTab == 0)
                {
                    _filteredMonsters.Clear();

                    EnemyCategoryToken? targetCat = _filterCategoryIdx >= 0 ? (EnemyCategoryToken?)_enemyCategoryList[_filterCategoryIdx].Value : null;
                    ElementToken? targetElem = _filterElemIdx >= 0 ? (ElementToken?)_elementList[_filterElemIdx].Value : null;
                    BattleStatus targetStatus = _filterStatusIdx >= 0 ? _statusList[_filterStatusIdx].Value : 0;

                    for (int i = 0; i < _monsterIndex.Count; i++)
                    {
                        IndexedMonster m = _monsterIndex[i];

                        if (nameQuery != null)
                        {
                            bool matchName = m.Name.IndexOf(nameQuery, StringComparison.OrdinalIgnoreCase) >= 0;
                            if (matchName == _filterNameNot) continue;
                        }

                        if (targetCat.HasValue)
                        {
                            bool matchCat = m.Categories.Contains(targetCat.Value);
                            if (matchCat == _filterCategoryNot) continue;
                        }

                        if (targetElem.HasValue)
                        {
                            ElementSet set = _filterElemAffinityMode == 0 ? m.Weak :
                                             _filterElemAffinityMode == 1 ? m.Half :
                                             _filterElemAffinityMode == 2 ? m.Guard : m.Absorb;
                            bool matchElem = set.Contains(targetElem.Value);
                            if (matchElem == _filterElemNot) continue;
                        }

                        if (targetStatus != 0)
                        {
                            BattleStatus st = _filterStatusMode == 0 ? m.ResistStatus : m.InitialStatus;
                            bool matchStatus = (st & targetStatus) != 0;
                            if (matchStatus == _filterStatusNot) continue;
                        }

                        if (_filterBossMode == 1 && m.IsBoss == _filterBossNot) continue;
                        if (_filterBossMode == 2 && m.IsElite == _filterBossNot) continue;

                        _filteredMonsters.Add(m);
                    }

                    // Sort filtered monsters
                    _filteredMonsters.Sort((a, b) =>
                    {
                        int cmp = _searchSortByName
                            ? String.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase)
                            : a.BattleId.CompareTo(b.BattleId);

                        if (cmp == 0) cmp = a.BattleId.CompareTo(b.BattleId);
                        if (cmp == 0) cmp = a.MonsterIndex.CompareTo(b.MonsterIndex);
                        return _searchSortDescending ? -cmp : cmp;
                    });
                }
                else
                {
                    _filteredAttacks.Clear();

                    bool filterScript = int.TryParse(_filterAtkScriptIdStr, out int reqScriptId);
                    bool filterStatusSet = int.TryParse(_filterAtkStatusSetStr, out int reqStatusSet);
                    ElementToken? targetElem = _filterAtkElemIdx >= 0 ? (ElementToken?)_elementList[_filterAtkElemIdx].Value : null;

                    for (int i = 0; i < _attackIndex.Count; i++)
                    {
                        IndexedEnemyAttack a = _attackIndex[i];

                        if (nameQuery != null)
                        {
                            bool matchName = a.Name.IndexOf(nameQuery, StringComparison.OrdinalIgnoreCase) >= 0;
                            if (matchName == _filterNameNot) continue;
                        }

                        if (filterScript)
                        {
                            bool matchScript = a.ScriptId == reqScriptId;
                            if (matchScript == _filterAtkScriptIdNot) continue;
                        }

                        if (filterStatusSet)
                        {
                            bool matchStatusSet = (int)a.StatusSet == reqStatusSet;
                            if (matchStatusSet == _filterAtkStatusSetNot) continue;
                        }

                        if (targetElem.HasValue)
                        {
                            bool matchElem = a.Elements.Contains(targetElem.Value);
                            if (matchElem == _filterAtkElemNot) continue;
                        }

                        _filteredAttacks.Add(a);
                    }

                    // Sort filtered enemy attacks
                    _filteredAttacks.Sort((a, b) =>
                    {
                        int cmp = _searchSortByName
                            ? String.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase)
                            : a.BattleId.CompareTo(b.BattleId);

                        if (cmp == 0) cmp = a.BattleId.CompareTo(b.BattleId);
                        if (cmp == 0) cmp = a.AttackIndex.CompareTo(b.AttackIndex);
                        return _searchSortDescending ? -cmp : cmp;
                    });
                }
            }

            private bool DrawNotToggle(bool current, GUIStyle toggleStyle)
            {
                string label = current ? "<color=#FF5555><b>NOT</b></color>" : "<color=#888888>NOT</color>";
                bool next = GUILayout.Toggle(current, label, toggleStyle, GUILayout.Width(50));
                if (next != current)
                    _searchResultsDirty = true;
                return next;
            }

            void DrawSearchMenu(int windowID)
            {
                GUIStyle richLabel = new GUIStyle(GUI.skin.label) { richText = true };
                GUIStyle richCenter = new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter };
                GUIStyle richToggle = new GUIStyle(GUI.skin.toggle) { richText = true };

                // Barre d'indexation & Périmètre
                GUILayout.BeginHorizontal("box");
                if (_isIndexingSearch)
                {
                    GUILayout.Label($"<color=yellow>Scan en cours... {_indexProgress} / {_indexTotal}</color>", richCenter);
                }
                else
                {
                    string btnScan = _monsterIndex.Count == 0
                        ? "<color=#55FF55><b>Scanner l'index</b></color>"
                        : "<b>Re-scanner</b>";
                    if (GUILayout.Button(btnScan, GUILayout.Width(160)))
                    {
                        StartSearchIndexBuild();
                        GUI.FocusControl(null);
                    }
                    GUILayout.Label($"Index: {_monsterIndex.Count} mobs | {_attackIndex.Count} atks", richLabel);
                }
                GUILayout.EndHorizontal();

                if (_isIndexingSearch || _monsterIndex.Count == 0)
                {
                    GUILayout.Space(15);
                    GUILayout.Label(_isIndexingSearch
                        ? "Chargement des scènes en arrière-plan..."
                        : "Clique sur <b>Scanner l'index</b> pour charger la base en mémoire.", richCenter);
                    GUI.DragWindow();
                    return;
                }

                // Onglets Monstres / Attaques
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(_searchTab == 0 ? "<color=orange><b>Monstres</b></color>" : "Monstres"))
                {
                    if (_searchTab != 0) { _searchTab = 0; _searchResultsDirty = true; }
                }
                if (GUILayout.Button(_searchTab == 1 ? "<color=orange><b>Attaques Ennemies</b></color>" : "Attaques Ennemies"))
                {
                    if (_searchTab != 1) { _searchTab = 1; _searchResultsDirty = true; }
                }
                GUILayout.EndHorizontal();

                // Filter controls
                GUILayout.BeginVertical("box");

                GUILayout.BeginHorizontal();
                GUILayout.Label("Nom :", GUILayout.Width(55));
                string newName = GUILayout.TextField(_filterNameStr, GUILayout.Width(200));
                if (newName != _filterNameStr) { _filterNameStr = newName; _searchResultsDirty = true; }
                _filterNameNot = DrawNotToggle(_filterNameNot, richToggle);

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Reset Filtres", GUILayout.Width(100)))
                {
                    _filterNameStr = "";
                    _filterCategoryIdx = -1;
                    _filterElemIdx = -1;
                    _filterStatusIdx = -1;
                    _filterBossMode = 0;
                    _filterAtkScriptIdStr = "";
                    _filterAtkStatusSetStr = "";
                    _filterAtkElemIdx = -1;

                    _filterNameNot = false;
                    _filterCategoryNot = false;
                    _filterBossNot = false;
                    _filterElemNot = false;
                    _filterStatusNot = false;
                    _filterAtkElemNot = false;
                    _filterAtkScriptIdNot = false;
                    _filterAtkStatusSetNot = false;

                    _searchResultsDirty = true;
                    GUI.FocusControl(null);
                }
                GUILayout.EndHorizontal();

                if (_searchTab == 0)
                {
                    // Category & Boss/Elite filters
                    GUILayout.BeginHorizontal();
                    GUILayout.Label("Catégorie :", GUILayout.Width(85));
                    if (GUILayout.Button("<", GUILayout.Width(25))) { _filterCategoryIdx--; if (_filterCategoryIdx < -1) _filterCategoryIdx = _enemyCategoryList.Length - 1; _searchResultsDirty = true; }
                    string catName = _filterCategoryIdx < 0 ? "<i>Toutes</i>" : _enemyCategoryList[_filterCategoryIdx].Key;
                    GUILayout.Label(catName, richCenter, GUILayout.Width(120));
                    if (GUILayout.Button(">", GUILayout.Width(25))) { _filterCategoryIdx++; if (_filterCategoryIdx >= _enemyCategoryList.Length) _filterCategoryIdx = -1; _searchResultsDirty = true; }
                    _filterCategoryNot = DrawNotToggle(_filterCategoryNot, richToggle);

                    GUILayout.Space(10);
                    string[] bossModes = { "Type: Tous", "Type: <color=red>Boss</color>", "Type: <color=orange>Elite</color>" };
                    if (GUILayout.Button(bossModes[_filterBossMode], GUILayout.Width(120)))
                    {
                        _filterBossMode = (_filterBossMode + 1) % 3;
                        _searchResultsDirty = true;
                    }
                    _filterBossNot = DrawNotToggle(_filterBossNot, richToggle);
                    GUILayout.EndHorizontal();

                    // Element affinity filter
                    GUILayout.BeginHorizontal();
                    string[] affNames = { "Weak", "Half", "Guard", "Absorb" };
                    if (GUILayout.Button(affNames[_filterElemAffinityMode], GUILayout.Width(85)))
                    {
                        _filterElemAffinityMode = (_filterElemAffinityMode + 1) % 4;
                        _searchResultsDirty = true;
                    }
                    if (GUILayout.Button("<", GUILayout.Width(25))) { _filterElemIdx--; if (_filterElemIdx < -1) _filterElemIdx = _elementList.Length - 1; _searchResultsDirty = true; }
                    string elemName = _filterElemIdx < 0 ? "<i>Tous</i>" : _elementList[_filterElemIdx].Key;
                    GUILayout.Label(elemName, richCenter, GUILayout.Width(120));
                    if (GUILayout.Button(">", GUILayout.Width(25))) { _filterElemIdx++; if (_filterElemIdx >= _elementList.Length) _filterElemIdx = -1; _searchResultsDirty = true; }
                    _filterElemNot = DrawNotToggle(_filterElemNot, richToggle);
                    GUILayout.EndHorizontal();

                    // Status filter
                    GUILayout.BeginHorizontal();
                    string[] stModes = { "Resist St.", "Init St." };
                    if (GUILayout.Button(stModes[_filterStatusMode], GUILayout.Width(85)))
                    {
                        _filterStatusMode = (_filterStatusMode + 1) % 2;
                        _searchResultsDirty = true;
                    }
                    if (GUILayout.Button("<", GUILayout.Width(25))) { _filterStatusIdx--; if (_filterStatusIdx < -1) _filterStatusIdx = _statusList.Length - 1; _searchResultsDirty = true; }
                    string stName = _filterStatusIdx < 0 ? "<i>Tous</i>" : _statusList[_filterStatusIdx].Key;
                    GUILayout.Label(stName, richCenter, GUILayout.Width(120));
                    if (GUILayout.Button(">", GUILayout.Width(25))) { _filterStatusIdx++; if (_filterStatusIdx >= _statusList.Length) _filterStatusIdx = -1; _searchResultsDirty = true; }
                    _filterStatusNot = DrawNotToggle(_filterStatusNot, richToggle);
                    GUILayout.EndHorizontal();
                }
                else
                {
                    // Attack element filter
                    GUILayout.BeginHorizontal();
                    GUILayout.Label("Élément :", GUILayout.Width(75));
                    if (GUILayout.Button("<", GUILayout.Width(25))) { _filterAtkElemIdx--; if (_filterAtkElemIdx < -1) _filterAtkElemIdx = _elementList.Length - 1; _searchResultsDirty = true; }
                    string atkElem = _filterAtkElemIdx < 0 ? "<i>Tous</i>" : _elementList[_filterAtkElemIdx].Key;
                    GUILayout.Label(atkElem, richCenter, GUILayout.Width(110));
                    if (GUILayout.Button(">", GUILayout.Width(25))) { _filterAtkElemIdx++; if (_filterAtkElemIdx >= _elementList.Length) _filterAtkElemIdx = -1; _searchResultsDirty = true; }
                    _filterAtkElemNot = DrawNotToggle(_filterAtkElemNot, richToggle);
                    GUILayout.EndHorizontal();

                    // Attack ScriptID & StatusSet filters
                    GUILayout.BeginHorizontal();
                    GUILayout.Label("ScriptID:", GUILayout.Width(60));
                    string newScript = GUILayout.TextField(_filterAtkScriptIdStr, GUILayout.Width(50));
                    if (newScript != _filterAtkScriptIdStr) { _filterAtkScriptIdStr = newScript; _searchResultsDirty = true; }
                    _filterAtkScriptIdNot = DrawNotToggle(_filterAtkScriptIdNot, richToggle);

                    GUILayout.Space(15);
                    GUILayout.Label("StatSet:", GUILayout.Width(55));
                    string newStatSet = GUILayout.TextField(_filterAtkStatusSetStr, GUILayout.Width(45));
                    if (newStatSet != _filterAtkStatusSetStr) { _filterAtkStatusSetStr = newStatSet; _searchResultsDirty = true; }
                    _filterAtkStatusSetNot = DrawNotToggle(_filterAtkStatusSetNot, richToggle);
                    GUILayout.EndHorizontal();
                }

                GUILayout.EndVertical();

                if (_searchResultsDirty)
                    ApplySearchFilters();

                // Pagination & Résultats
                // Results count, sorting, CSV export, and pagination
                int totalResults = _searchTab == 0 ? _filteredMonsters.Count : _filteredAttacks.Count;
                int totalPages = Math.Max(1, (totalResults + SearchItemsPerPage - 1) / SearchItemsPerPage);
                if (_searchPage >= totalPages) _searchPage = totalPages - 1;

                GUILayout.BeginHorizontal();
                GUILayout.Label($"<b>Résultats : <color=#55FF55>{totalResults}</color></b>", richLabel, GUILayout.Width(115));

                string sortModeLabel = _searchSortByName ? "Tri: <color=cyan>Nom</color>" : "Tri: <color=cyan>BattleID</color>";
                if (GUILayout.Button(sortModeLabel, GUILayout.Width(105)))
                {
                    _searchSortByName = !_searchSortByName;
                    _searchResultsDirty = true;
                    SoundLib.PlaySoundEffect(103);
                }

                if (GUILayout.Button(_searchSortDescending ? "↓ Desc" : "↑ Asc", GUILayout.Width(60)))
                {
                    _searchSortDescending = !_searchSortDescending;
                    _searchResultsDirty = true;
                    SoundLib.PlaySoundEffect(103);
                }

                if (GUILayout.Button("<color=yellow><b>Export CSV</b></color>", GUILayout.Width(95)))
                {
                    ExportSearchResultsToCsv();
                    GUI.FocusControl(null);
                }

                GUILayout.FlexibleSpace();
                if (GUILayout.Button("<", GUILayout.Width(28)) && _searchPage > 0) _searchPage--;
                GUILayout.Label($"{_searchPage + 1}/{totalPages}", richCenter, GUILayout.Width(55));
                if (GUILayout.Button(">", GUILayout.Width(28)) && _searchPage < totalPages - 1) _searchPage++;
                GUILayout.EndHorizontal();

                if (!string.IsNullOrEmpty(_lastExportStatus))
                    GUILayout.Label(_lastExportStatus, richLabel);

                int startIdx = _searchPage * SearchItemsPerPage;
                int endIdx = Math.Min(startIdx + SearchItemsPerPage, totalResults);

                _searchScrollPos = GUILayout.BeginScrollView(_searchScrollPos, GUILayout.Height(390));
                if (_searchTab == 0)
                {
                    for (int i = startIdx; i < endIdx; i++)
                    {
                        IndexedMonster m = _filteredMonsters[i];
                        GUILayout.BeginHorizontal("box");
                        string tag = m.IsBoss ? "<color=red>[B]</color> " : (m.IsElite ? "<color=orange>[E]</color> " : "");
                        GUILayout.Label($"{tag}<b>{m.Name}</b>", richLabel, GUILayout.Width(220));
                        GUILayout.Label($"Btl: <color=cyan>{m.BattleId}</color> (Idx {m.MonsterIndex})", richLabel, GUILayout.Width(145));
                        GUILayout.Label($"HP: {m.MaxHP}", richLabel, GUILayout.Width(100));

                        if (GUILayout.Button("Copier ID", GUILayout.Width(75)))
                        {
                            _battleIdStr = m.BattleId.ToString();
                            GUIUtility.systemCopyBuffer = m.BattleId.ToString();
                            SoundLib.PlaySoundEffect(103);
                        }
                        GUILayout.EndHorizontal();
                    }
                }
                else
                {
                    for (int i = startIdx; i < endIdx; i++)
                    {
                        IndexedEnemyAttack a = _filteredAttacks[i];
                        GUILayout.BeginHorizontal("box");
                        GUILayout.Label($"<b><color=#FFAA00>{a.Name}</color></b>", richLabel, GUILayout.Width(190));
                        GUILayout.Label($"Btl: <color=cyan>{a.BattleId}</color> (#{a.AttackIndex})", richLabel, GUILayout.Width(130));
                        GUILayout.Label($"Scr:{a.ScriptId} Pwr:{a.Power} St:{(int)a.StatusSet}", richLabel, GUILayout.Width(155));

                        if (GUILayout.Button("Copier ID", GUILayout.Width(75)))
                        {
                            _battleIdStr = a.BattleId.ToString();
                            GUIUtility.systemCopyBuffer = a.BattleId.ToString();
                            SoundLib.PlaySoundEffect(103);
                        }
                        GUILayout.EndHorizontal();
                    }
                }
                GUILayout.EndScrollView();

                GUI.DragWindow();
            }

            private void ExportSearchResultsToCsv()
            {
                int count = _searchTab == 0 ? _filteredMonsters.Count : _filteredAttacks.Count;
                if (count == 0)
                {
                    _lastExportStatus = "<color=red>Aucun résultat à exporter.</color>";
                    SoundLib.PlaySoundEffect(102);
                    return;
                }

                try
                {
                    string exportDir = GetTranceSeekExportDirectory();
                    System.IO.Directory.CreateDirectory(exportDir);

                    string prefix = _searchTab == 0 ? "Monsters" : "EnemyAttacks";
                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string filePath = System.IO.Path.Combine(exportDir, $"SearchExport_{prefix}_{timestamp}.csv");

                    // Change to ',' if you prefer standard comma-separated CSV instead of French Excel ';'
                    const char sep = ';';
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();

                    if (_searchTab == 0)
                    {
                        sb.AppendLine($"BattleId{sep}MonsterIndex{sep}Name{sep}MaxHP{sep}IsBoss{sep}IsElite{sep}Categories{sep}Weak{sep}Half{sep}Guard{sep}Absorb{sep}ResistStatus{sep}InitialStatus");
                        for (int i = 0; i < _filteredMonsters.Count; i++)
                        {
                            IndexedMonster m = _filteredMonsters[i];
                            sb.Append(m.BattleId).Append(sep)
                              .Append(m.MonsterIndex).Append(sep)
                              .Append(EscapeCsv(m.Name, sep)).Append(sep)
                              .Append(m.MaxHP).Append(sep)
                              .Append(m.IsBoss ? "1" : "0").Append(sep)
                              .Append(m.IsElite ? "1" : "0").Append(sep)
                              .Append(EscapeCsv(FormatCategoriesForCsv(m.Categories), sep)).Append(sep)
                              .Append(EscapeCsv(FormatElementsForCsv(m.Weak), sep)).Append(sep)
                              .Append(EscapeCsv(FormatElementsForCsv(m.Half), sep)).Append(sep)
                              .Append(EscapeCsv(FormatElementsForCsv(m.Guard), sep)).Append(sep)
                              .Append(EscapeCsv(FormatElementsForCsv(m.Absorb), sep)).Append(sep)
                              .Append(EscapeCsv(m.ResistStatus.ToString(), sep)).Append(sep)
                              .AppendLine(EscapeCsv(m.InitialStatus.ToString(), sep));
                        }
                    }
                    else
                    {
                        sb.AppendLine($"BattleId{sep}AttackIndex{sep}Name{sep}ScriptId{sep}Power{sep}MpCost{sep}StatusSet{sep}Elements");
                        for (int i = 0; i < _filteredAttacks.Count; i++)
                        {
                            IndexedEnemyAttack a = _filteredAttacks[i];
                            sb.Append(a.BattleId).Append(sep)
                              .Append(a.AttackIndex).Append(sep)
                              .Append(EscapeCsv(a.Name, sep)).Append(sep)
                              .Append(a.ScriptId).Append(sep)
                              .Append(a.Power).Append(sep)
                              .Append(a.MpCost).Append(sep)
                              .Append((int)a.StatusSet).Append(sep)
                              .AppendLine(EscapeCsv(FormatElementsForCsv(a.Elements), sep));
                        }
                    }

                    // UTF-8 with BOM so Excel preserves French accents properly
                    System.IO.File.WriteAllText(filePath, sb.ToString(), new System.Text.UTF8Encoding(true));

                    string fullPath = System.IO.Path.GetFullPath(filePath);
                    _lastExportStatus = $"<color=#55FF55>Export OK ({count}) : {filePath}</color>";
                    Memoria.Prime.Log.Message($"[Trance Seek Debug] CSV exported ({count} entries): {fullPath}");
                    SoundLib.PlaySoundEffect(108);
                }
                catch (Exception ex)
                {
                    _lastExportStatus = "<color=red>Erreur export CSV (voir Memoria.log).</color>";
                    Memoria.Prime.Log.Error(ex, "[Trance Seek Debug] Failed to export search results to CSV.");
                    SoundLib.PlaySoundEffect(102);
                }
            }

            private string GetTranceSeekExportDirectory()
            {
                string bestModPath = null;

                // Locate the main TranceSeek mod folder (excluding sub-options folders)
                foreach (AssetManager.AssetFolder folder in AssetManager.FolderLowToHigh)
                {
                    if (String.IsNullOrEmpty(folder.FolderPath))
                        continue;

                    if (folder.FolderPath.IndexOf("TranceSeek", StringComparison.OrdinalIgnoreCase) >= 0 &&
                        folder.FolderPath.IndexOf("Options", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        if (bestModPath == null || folder.FolderPath.Length < bestModPath.Length)
                            bestModPath = folder.FolderPath;
                    }
                }

                string baseDir = !String.IsNullOrEmpty(bestModPath)
                    ? bestModPath
                    : System.IO.Directory.GetCurrentDirectory();

                return System.IO.Path.Combine(baseDir, "DebugExports");
            }

            private static string EscapeCsv(string value, char sep)
            {
                if (String.IsNullOrEmpty(value))
                    return "";

                if (value.IndexOf(sep) >= 0 || value.IndexOf('"') >= 0 || value.IndexOf('\n') >= 0 || value.IndexOf('\r') >= 0)
                    return "\"" + value.Replace("\"", "\"\"") + "\"";

                return value;
            }

            private static string FormatElementsForCsv(ElementSet elements)
            {
                if (elements == null || elements.Count == 0)
                    return "";

                List<string> names = new List<string>();
                for (int i = 0; i < _elementList.Length; i++)
                {
                    if (elements.Contains(_elementList[i].Value))
                        names.Add(System.Text.RegularExpressions.Regex.Replace(_elementList[i].Key, "<.*?>", String.Empty));
                }
                return String.Join(" | ", names.ToArray());
            }

            private static string FormatCategoriesForCsv(EnemyCategorySet categories)
            {
                if (categories == null || categories.Count == 0)
                    return "";

                List<string> names = new List<string>();
                for (int i = 0; i < _enemyCategoryList.Length; i++)
                {
                    if (categories.Contains(_enemyCategoryList[i].Value))
                        names.Add(System.Text.RegularExpressions.Regex.Replace(_enemyCategoryList[i].Key, "<.*?>", String.Empty));
                }
                return String.Join(" | ", names.ToArray());
            }

            private static string CleanAndResolveBattleText(string rawText, string fallback)
            {
                if (String.IsNullOrEmpty(rawText))
                    return fallback;

                System.Text.StringBuilder sb = new System.Text.StringBuilder(rawText.Length);
                int pos = 0;

                while (pos < rawText.Length)
                {
                    int tagEndPos = pos;
                    FFIXTextTag tag = FFIXTextTag.TryRead(rawText, ref tagEndPos);
                    if (tag != null)
                    {
                        if (tag.Code == FFIXTextTagCode.End)
                            break;

                        // Resolve native character name tags ([ZDNE], [STNR], [CHAR=...], etc.)
                        if (FFIXTextTag.ConstantTextReplaceTags.Contains(tag.Code) &&
                            tag.Code != FFIXTextTagCode.Icon &&
                            tag.Code != FFIXTextTagCode.Text)
                        {
                            try
                            {
                                string replaced = DialogBoxSymbols.ParseSingleConstantTextReplaceTag(tag);
                                if (!String.IsNullOrEmpty(replaced))
                                    sb.Append(replaced);
                            }
                            catch { }
                        }

                        pos = tagEndPos;
                    }
                    else
                    {
                        sb.Append(rawText[pos++]);
                    }
                }

                string cleaned = SpecialFilesTranceSeek.RemoveTags(sb.ToString())
                    .Replace("\r", String.Empty)
                    .Replace("\n", " ")
                    .Trim();

                return String.IsNullOrEmpty(cleaned) ? fallback : cleaned;
            }

            private float DrawFloatStatUI(string k, string l, float v, int labelWidth = 20, int fieldWidth = 50)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(l, GUILayout.Width(labelWidth));

                if (GUILayout.Button("-", GUILayout.Width(20)))
                {
                    v -= 10f;
                    _statTextCache[k] = v.ToString("F0");
                    GUI.FocusControl(null);
                }

                if (!_statTextCache.ContainsKey(k))
                    _statTextCache[k] = v.ToString("F0");

                GUI.SetNextControlName(k);
                _statTextCache[k] = GUILayout.TextField(_statTextCache[k], GUILayout.Width(fieldWidth));

                if (GUILayout.Button("+", GUILayout.Width(20)))
                {
                    v += 10f;
                    _statTextCache[k] = v.ToString("F0");
                    GUI.FocusControl(null);
                }
                GUILayout.EndHorizontal();

                if (float.TryParse(_statTextCache[k].Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float parsed))
                    return parsed;

                return v;
            }

            private void RestoreAllFieldAnimations()
            {
                foreach (var kvp in _originalIdles)
                {
                    Actor actor = kvp.Key;
                    if (actor != null && actor.go != null)
                    {
                        actor.idle = kvp.Value;
                        actor.anim = kvp.Value;

                        if (FF9DBAll.AnimationDB.TryGetValue(kvp.Value, out string origAnimName))
                        {
                            Animation animComp = actor.go.GetComponentInChildren<Animation>();
                            if (animComp != null && animComp[origAnimName] != null)
                            {
                                animComp.Play(origAnimName);
                            }
                        }
                    }
                }
                _originalIdles.Clear();
            }

            private void RestoreTint()
            {
                if (_lastTintedFma != null && _lastTintedFma.actor != null && _lastTintedFma.actor.go != null)
                {
                    foreach (var kvp in _originalColors)
                    {
                        if (kvp.Key != null) kvp.Key.material.color = kvp.Value;
                    }
                }
                _originalColors.Clear();
                _lastTintedFma = null;
            }

            private void ToggleBones(BattleUnit u)
            {
                if (_unitBonesVisuals.ContainsKey(u.Id))
                {
                    // Plus besoin de Destroy(), on retire juste de la liste
                    _unitBonesVisuals.Remove(u.Id);
                }
                else
                {
                    List<Transform> boneTransforms = new List<Transform>();
                    if (u.Data != null && u.Data.gameObject != null)
                    {
                        Transform[] allTransforms = u.Data.gameObject.GetComponentsInChildren<Transform>(true);

                        foreach (Transform t in allTransforms)
                        {
                            // On stocke directement la référence au bone du modèle original
                            if (t.name.StartsWith("bone"))
                            {
                                boneTransforms.Add(t);
                            }
                        }
                    }
                    _unitBonesVisuals[u.Id] = boneTransforms;
                }
            }

            private void DrawBoneLabels()
            {
                Camera cam = Camera.main;
                if (cam == null)
                {
                    GameObject camObj = GameObject.Find("Battle Camera");
                    if (camObj != null) cam = camObj.GetComponent<Camera>();
                }
                if (cam == null) return;

                int oldDepth = GUI.depth;
                GUI.depth = -100; // Force l'affichage par-dessus tout

                GUIStyle style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = (int)_boneTextSize,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };

                Color currentColor = _boneColors[_boneColorIndex];

                foreach (var kvp in _unitBonesVisuals)
                {
                    // On itère maintenant sur les Transform originaux
                    foreach (Transform t in kvp.Value)
                    {
                        if (t == null) continue;

                        Vector3 screenPos = cam.WorldToScreenPoint(t.position);
                        if (screenPos.z > 0)
                        {
                            // Extrait le numéro (ex: "bone015" devient "15")
                            string boneExtracted = t.name.Replace("bone", "");
                            if (int.TryParse(boneExtracted, out int boneNum))
                                boneExtracted = boneNum.ToString();

                            float width = _boneTextSize * 3f;
                            float height = _boneTextSize * 1.5f;
                            Rect rect = new Rect(screenPos.x - width / 2f, Screen.height - screenPos.y - height / 2f, width, height);

                            style.normal.textColor = Color.black;
                            GUI.Label(new Rect(rect.x + 2, rect.y + 2, rect.width, rect.height), boneExtracted, style);
                            GUI.Label(new Rect(rect.x - 2, rect.y - 2, rect.width, rect.height), boneExtracted, style);
                            GUI.Label(new Rect(rect.x + 2, rect.y - 2, rect.width, rect.height), boneExtracted, style);
                            GUI.Label(new Rect(rect.x - 2, rect.y + 2, rect.width, rect.height), boneExtracted, style);

                            style.normal.textColor = currentColor;
                            GUI.Label(rect, boneExtracted, style);
                        }
                    }
                }

                GUI.depth = oldDepth;
            }

            private int DrawStatUI(string k, string l, int v, int w = 75)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(l, GUILayout.Width(w));

                if (GUILayout.Button("-", GUILayout.Width(20)))
                {
                    v--;
                    _statTextCache[k] = v.ToString();
                    GUI.FocusControl(null);
                }

                bool isFocused = GUI.GetNameOfFocusedControl() == k;
                if (!isFocused || !_statTextCache.ContainsKey(k))
                {
                    _statTextCache[k] = v.ToString();
                }

                GUI.SetNextControlName(k);
                string newText = GUILayout.TextField(_statTextCache[k], GUILayout.Width(45));

                if (isFocused && newText != _statTextCache[k])
                {
                    _statTextCache[k] = newText;
                    if (int.TryParse(newText, out int parsed))
                        v = parsed;
                }

                if (GUILayout.Button("+", GUILayout.Width(20)))
                {
                    v++;
                    _statTextCache[k] = v.ToString();
                    GUI.FocusControl(null);
                }

                GUILayout.EndHorizontal();
                return v;
            }

            private string GetAbilityName(int id) { var f = typeof(TranceSeekBattleAbility).GetFields(BindingFlags.Public | BindingFlags.Static); foreach (var fi in f) if ((int)(BattleAbilityId)fi.GetValue(null) == id) return fi.Name; if (Enum.IsDefined(typeof(BattleAbilityId), id)) return Enum.GetName(typeof(BattleAbilityId), id); return "Unknown"; }
            private string GetItemName(int id)
            {
                try
                {
                    var fields = typeof(TranceSeekRegularItem).GetFields(BindingFlags.Public | BindingFlags.Static);
                    foreach (var fi in fields)
                    {
                        if (fi.FieldType == typeof(RegularItem))
                        {
                            if ((int)(RegularItem)fi.GetValue(null) == id)
                                return fi.Name;
                        }
                    }

                    if (Enum.IsDefined(typeof(RegularItem), id))
                        return Enum.GetName(typeof(RegularItem), id);
                }
                catch (Exception)
                {
                }

                return "Unknown";
            }
            private string FormatDifficultyText(string n, int d) { if (FF9StateSystem.EventState?.gEventGlobal?[1403] == d) return $"<color=yellow><b>{n}</b></color>"; return n; }
            private string FormatCheatText(string n, int c) { if (MegaCheat == c) return $"<color=green><b>{n}</b></color>"; return n; }
            private void SetDifficulty(int g, int i) { try { for (int x = 82; x <= 89; x++) ff9item.FF9Item_RemoveImportant(x); ff9item.FF9Item_AddImportant(i); FF9StateSystem.EventState.gEventGlobal[1403] = (byte)g; FF9StateSystem.EventState.gEventGlobal[1407] = (byte)(g >= 4 && g <= 6 ? 1 : 0); SoundLib.PlaySoundEffect(108); } catch { } }
        }
#endif
    }
}
