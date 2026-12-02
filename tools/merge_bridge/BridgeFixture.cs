// Synthetic bindings only. No game/Steam assemblies or processes are accessed.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using BongoCatChat.MergeBridge;

namespace UnityEngine.Events { public delegate void UnityAction(); }
namespace UnityEngine {
    public class Application { }
    class BeforeRenderHelper {
        internal struct OrderBlock { internal int order; internal Events.UnityAction callback; }
        static System.Collections.IList s_OrderBlocks = new List<OrderBlock>();
        internal static int Count { get { return s_OrderBlocks.Count; } }
        internal static void Render() { foreach (var block in s_OrderBlocks.Cast<OrderBlock>().ToArray()) block.callback(); }
        internal static void RejectRegistration(bool reject) { s_OrderBlocks = reject ? (System.Collections.IList)new RejectedList() : new List<OrderBlock>(); }
        sealed class RejectedList : System.Collections.ArrayList {
            public override int Add(object value) { throw new InvalidOperationException("synthetic_registration_failure"); }
        }
    }
    class UnitySynchronizationContext : System.Threading.SynchronizationContext {
        readonly Queue<Action> queue = new Queue<Action>();
        public override void Post(System.Threading.SendOrPostCallback callback, object state) {
            lock (queue) queue.Enqueue(delegate { callback(state); });
        }
        internal int Pending { get { lock (queue) return queue.Count; } }
        internal void Drain() {
            Action action;
            lock (queue) { if (queue.Count == 0) return; action = queue.Dequeue(); }
            action();
        }
    }
}
namespace Steamworks {
    public struct SteamInventoryResult_t { public int value; }
    public enum EResult { k_EResultOK = 1, Failed = 2 }
    public struct CSteamID { public ulong m_SteamID; }
    public static class SteamUser { public static CSteamID GetSteamID() { return new CSteamID { m_SteamID = 1 }; } }
}
namespace Heathen.SteamworksIntegration {
    public struct InventoryResult { public Steamworks.EResult result; }
    public class ItemData { public long quantity; public long GetTotalQuantity() { return quantity; } }
}
namespace Heathen.SteamworksIntegration.API {
    public class Inventory { public static class Client {
        static Dictionary<Steamworks.SteamInventoryResult_t, Action<Heathen.SteamworksIntegration.InventoryResult>> _mResultHandles = new Dictionary<Steamworks.SteamInventoryResult_t, Action<Heathen.SteamworksIntegration.InventoryResult>>();
        public static int Requests;
        public static void Add(Action<Heathen.SteamworksIntegration.InventoryResult> callback, int key=42) { Requests++; _mResultHandles.Add(new Steamworks.SteamInventoryResult_t { value = key }, callback); }
        public static bool HasOriginalCallback(int key, Action<Heathen.SteamworksIntegration.InventoryResult> callback) {
            return object.ReferenceEquals(_mResultHandles[new Steamworks.SteamInventoryResult_t { value=key }],callback);
        }
        public static void Complete(bool success=true, bool duplicate=false) {
#if NEW_GAME
            for (int n=0; n<10 && _mResultHandles.Count==0; n++) BongoCat.SyntheticCoroutines.Step();
#endif
            var handle=new Steamworks.SteamInventoryResult_t { value=42 };
            var cb = _mResultHandles[handle];
            var result = new Heathen.SteamworksIntegration.InventoryResult { result = success ? Steamworks.EResult.k_EResultOK : Steamworks.EResult.Failed };
            cb(result); if (duplicate) cb(result); _mResultHandles.Remove(handle);
#if NEW_GAME
            for (int n=0; n<10 && BongoCat.SyntheticCoroutines.Running; n++) BongoCat.SyntheticCoroutines.Step();
#endif
        }
    } }
}
namespace Steam.Exchanges {
    public class SteamTagExchange { public int InputAmount = 10; public string InputTagValue = "common"; }
    public class ExchangeSlot {
        public BongoCat.SteamItemRuntime ItemSlotted;
        public long SlottedAmount { get; private set; }
        public void SetItem(BongoCat.SteamItemRuntime item, long n) {
            if (ItemSlotted != null) ItemSlotted.CurrentlyInExchangeSlot -= SlottedAmount;
            ItemSlotted = item; SlottedAmount = n;
            if (item != null) item.CurrentlyInExchangeSlot += n;
        }
    }
}
namespace BongoCat {
    public class PlayerPrefsToggle { public bool Value; }
    public class ItemBasic { public bool HasTagWithValue(string value) { return value == "common"; } }
    public class SteamItemRuntime {
        public bool IsCosmetic, IsEmote, IsUiTheme, Favorite, Event;
        public int Id;
#if NEW_GAME
        public int QualityCategory;
        public BongoCat.Steam.Exchanges.ExchangeGroup ExchangeGroup;
#else
        public int QualityCategoryWithInfo;
#endif
        public long CurrentlyInExchangeSlot;
        public ItemBasic Data = new ItemBasic();
        public Heathen.SteamworksIntegration.ItemData RuntimeData = new Heathen.SteamworksIntegration.ItemData();
    }
    public class CatInventory {
        public static CatInventory Instance = new CatInventory();
        public bool IsInitialized = true, FetchingItems;
        public bool RefreshScheduled;
        public bool IsInvoking(string name) { return name == "Refresh" && RefreshScheduled; }
        public List<SteamItemRuntime> Items = new List<SteamItemRuntime>();
    }
    public class ItemExchange {
        public static ItemExchange Instance = new ItemExchange();
        List<global::Steam.Exchanges.ExchangeSlot> _exchangeSlots = Enumerable.Range(0,10).Select(i => new global::Steam.Exchanges.ExchangeSlot()).ToList();
        bool _isExchanging;
        int _possibleExchanges;
#if NEW_GAME
        BongoCat.Steam.Exchanges.ExchangeTransaction _transaction = new BongoCat.Steam.Exchanges.ExchangeTransaction();
        Tabs _categoryTabs = new Tabs();
        List<BongoCat.Steam.Exchanges.ExchangeGroup> _tabGroups = new List<BongoCat.Steam.Exchanges.ExchangeGroup> { BongoCat.Steam.Exchanges.ExchangeGroup.Emotes, BongoCat.Steam.Exchanges.ExchangeGroup.Cosmetics };
        PlayerPrefsToggle _allowAutoSlotFavorites = new PlayerPrefsToggle(), _excludeEventItems = new PlayerPrefsToggle();
        public bool FixtureFavorites { get { return _allowAutoSlotFavorites.Value; } set { _allowAutoSlotFavorites.Value=value; } }
        public bool FixtureEvents { get { return _excludeEventItems.Value; } set { _excludeEventItems.Value=value; } }
        public int FixtureCategory { get { return _categoryTabs.CurrentTab; } }
#else
        int _currentCategoryTabIndex = 1;
        List<global::Steam.Exchanges.SteamTagExchange> _exchanges = new List<global::Steam.Exchanges.SteamTagExchange> { new global::Steam.Exchanges.SteamTagExchange() };
        public bool AllowFavoriteItems { get; set; }
        public bool ExcludeEventItems { get; set; }
        public bool FixtureFavorites { get { return AllowFavoriteItems; } set { AllowFavoriteItems=value; } }
        public bool FixtureEvents { get { return ExcludeEventItems; } set { ExcludeEventItems=value; } }
        public int FixtureCategory { get { return _currentCategoryTabIndex; } }
#endif
        public bool IsVisible;
        public int Selections, Merges, DuplicateReads;
        List<SteamItemRuntime> GetDuplicateItems(bool ignoreTab) { DuplicateReads++; return CatInventory.Instance.Items.Where(i => i.RuntimeData.quantity > 1 && (!i.Favorite || FixtureFavorites) && (!i.Event || !FixtureEvents)).ToList(); }
#if NEW_GAME
        static bool IsItemExchangeable(SteamItemRuntime item) { return item.ExchangeGroup != BongoCat.Steam.Exchanges.ExchangeGroup.None && item.QualityCategory != 4 && item.QualityCategory != 6; }
#else
        public bool IsItemExchangeable(SteamItemRuntime item) { return true; }
#endif
        void UpdateInteractable() { _possibleExchanges = (int)(_exchangeSlots.Where(s => s.ItemSlotted != null).Sum(s => s.SlottedAmount)/10); }
        public void SlotDuplicates() {
            Selections++;
#if NEW_GAME
            var item = GetDuplicateItems(false).First(i => i.ExchangeGroup == _tabGroups[_categoryTabs.CurrentTab] && IsItemExchangeable(i));
#else
            var item = GetDuplicateItems(false).First(i => _currentCategoryTabIndex < 3 ? i.IsCosmetic : i.IsEmote);
#endif
            foreach(var slot in _exchangeSlots) slot.SetItem(item,1);
            UpdateInteractable();
        }
#if NEW_GAME
        public void StartCoroutine(IEnumerator routine) { SyntheticCoroutines.Start(routine); }
        IEnumerator ExchangeRoutine(List<SteamItemRuntime> items, int iterations) {
            Merges++; _isExchanging = true;
            yield return _transaction.Run(items,iterations);
            foreach (var slot in _exchangeSlots) slot.SetItem(null,1);
            UpdateInteractable(); _isExchanging = false;
        }
        public void TryExchange() { StartCoroutine(ExchangeRoutine(_exchangeSlots.Select(s=>s.ItemSlotted).ToList(),_possibleExchanges)); }
        internal void Consume() { foreach (var slot in _exchangeSlots) slot.ItemSlotted.RuntimeData.quantity--; }
#else
        public class Closure {
            public SteamItemRuntime[] items;
            public void Complete(Heathen.SteamworksIntegration.InventoryResult result) {
                foreach (var item in items) item.RuntimeData.quantity--;
                foreach (var slot in Instance._exchangeSlots) slot.SetItem(null,1);
                Instance.UpdateInteractable(); Instance._isExchanging = false;
            }
        }
        public void TryExchange() {
            Merges++; _isExchanging = true;
            var closure = new Closure { items = _exchangeSlots.Select(s=>s.ItemSlotted).ToArray() };
            Heathen.SteamworksIntegration.API.Inventory.Client.Add(closure.Complete);
        }
#endif
    }
#if NEW_GAME
    public class Tabs { int _currentTab = 1; public int CurrentTab { get { return _currentTab; } } }
    public static class SyntheticCoroutines {
        static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        public static bool Running { get { return stack.Count != 0; } }
        public static void Start(IEnumerator routine) { stack.Push(routine); Step(); }
        public static void Step() {
            if (!Running) return;
            var current = stack.Peek();
            if (!current.MoveNext()) { stack.Pop(); return; }
            var nested = current.Current as IEnumerator;
            if (nested != null) stack.Push(nested);
        }
    }
#endif
}
#if NEW_GAME
namespace BongoCat.Steam.Exchanges {
    public enum ExchangeGroup { None, Cosmetics, Emotes }
    public class ExchangeTransaction {
        public static string Fault;
        List<global::Steam.Exchanges.SteamTagExchange> _exchanges = new List<global::Steam.Exchanges.SteamTagExchange> { new global::Steam.Exchanges.SteamTagExchange() };
        public IEnumerator Run(List<BongoCat.SteamItemRuntime> items, int iterations) {
            return new RunRoutine { items=Fault=="items" ? items.ToList() : items, iterations=Fault=="iterations" ? 2 : iterations, Owner=Fault=="owner" ? new ExchangeTransaction() : this };
        }
        public static Action<Heathen.SteamworksIntegration.InventoryResult> AddForeignReceipt() {
            var callback=(Action<Heathen.SteamworksIntegration.InventoryResult>)new Receipt().Complete;
            Heathen.SteamworksIntegration.API.Inventory.Client.Add(callback,41); return callback;
        }
        static void WrongReceipt(Heathen.SteamworksIntegration.InventoryResult value) { }
        public class Receipt {
            public bool answered, succeeded;
            public float deadline;
            public void Complete(Heathen.SteamworksIntegration.InventoryResult value) {
                answered = true; succeeded = value.result == Steamworks.EResult.k_EResultOK;
                if (succeeded) BongoCat.ItemExchange.Instance.Consume();
            }
        }
        public class RunRoutine : IEnumerator {
            public List<BongoCat.SteamItemRuntime> items;
            public int iterations;
            public ExchangeTransaction Owner;
            Receipt receipt;
            public object Current { get { return null; } }
            public bool MoveNext() {
                if (receipt != null) return !receipt.answered;
                if (Fault=="no-handle") return false;
                receipt = new Receipt();
                Heathen.SteamworksIntegration.API.Inventory.Client.Add(Fault=="callback" ? (Action<Heathen.SteamworksIntegration.InventoryResult>)WrongReceipt : receipt.Complete);
                if (Fault=="extra-handle") Heathen.SteamworksIntegration.API.Inventory.Client.Add(WrongReceipt,43);
                return true;
            }
            public void Reset() { throw new NotSupportedException(); }
        }
    }
}
#endif
class Fixture {
    static string folder, epoch = new string('a',32), token = new string('b',64);
    static int checks;
    static long sequence;
    static bool interactive;
    static BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic;
    static object Call(string method, params object[] args) { return typeof(Bridge).GetMethod(method,flags).Invoke(null,args); }
    static JObject Json(string path) { using(var r = new JsonTextReader(new StringReader(File.ReadAllText(path)))) return JObject.Load(r,null); }
    static JObject Snap() { return (JObject)Call("Snapshot"); }
    static void Check(bool ok) { checks++; if (!ok) throw new Exception("check_"+checks); }
    internal static JObject Request(string op, string extra = "", string id = null, long age = 0, string expectedGroup = null, bool? expectedFavorites = null, bool refreshing = false, bool refreshScheduled = false) {
        id = id ?? Guid.NewGuid().ToString("N");
        var observed=Snap();
        if (interactive) extra += ",\"sequence\":"+(++sequence)+",\"run_attempt\":\""+(string)observed["run_attempt"]+"\"";
        extra += ",\"expected_group\":\""+(expectedGroup ?? (string)observed["group"])+"\",\"favorites_allowed\":"+((expectedFavorites ?? (bool)observed["favorites_allowed"])?"true":"false")+",\"events_excluded\":"+((bool)observed["events_excluded"]?"true":"false");
        File.WriteAllText(Path.Combine(folder,"request.json"), "{\"id\":\""+id+"\",\"epoch\":\""+epoch+"\",\"token\":\""+token+"\",\"op\":\""+op+"\",\"issued_utc_ms\":"+(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()-age)+extra+"}");
        BongoCat.CatInventory.Instance.FetchingItems = refreshing;
        BongoCat.CatInventory.Instance.RefreshScheduled = refreshScheduled;
        try { Call("Handle"); return Json(Path.Combine(folder,"response.json")); }
        finally {
            BongoCat.CatInventory.Instance.FetchingItems = false;
            BongoCat.CatInventory.Instance.RefreshScheduled = false;
        }
    }
    static string Material() { var s=Snap(); return ",\"count\":1,\"selection\":\""+(string)s["selection"]+"\",\"selection_attempt\":\""+(string)s["selection_attempt"]+"\""; }
    internal static void Pulse(string run, long sequence, long age = 0, bool refreshing = false) {
        var value = Bridge.Object("epoch",epoch,"token",token,"chest_run_attempt",run,
            "sequence",sequence,"issued_utc_ms",DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()-age);
        File.WriteAllText(Path.Combine(folder,"heartbeat.json"),value.ToString(Formatting.None));
        BongoCat.CatInventory.Instance.FetchingItems=refreshing;
        try { Call("ReadHeartbeat"); } finally { BongoCat.CatInventory.Instance.FetchingItems=false; }
    }
    public static void Main() {
        try { Run(); }
        catch (Exception e) {
            while(e != null) { Console.WriteLine(e.GetType().FullName); Console.WriteLine(e.Message); e=e.InnerException; }
            Environment.Exit(1);
        }
    }
    static void Run() {
        folder=Path.GetDirectoryName(typeof(Fixture).Assembly.Location);
        interactive=Environment.GetCommandLineArgs().Contains("--interactive");
        File.WriteAllText(Path.Combine(folder,"session.json"), "{\"protocol\":1,\"pid\":"+Process.GetCurrentProcess().Id+",\"process_start_ticks\":"+Process.GetCurrentProcess().StartTime.ToUniversalTime().Ticks+",\"epoch\":\""+epoch+"\",\"token\":\""+token+"\",\"test_budget\":2}");
        var identityConfig = JObject.Parse(File.ReadAllText(Path.Combine(folder,"session.json")));
        var identities = new JObject();
        foreach (var assembly in new[] { typeof(Bridge).Assembly, typeof(Enumerable).Assembly })
            identities[assembly.GetName().Name + ".dll"] = assembly.ManifestModule.ModuleVersionId.ToString("D");
        identityConfig["assembly_mvids"] = identities;
        Bridge.VerifyAssemblyIdentity(identityConfig);
        var changedIdentity = (JObject)identityConfig.DeepClone();
        changedIdentity["assembly_mvids"][typeof(Bridge).Assembly.GetName().Name + ".dll"] = Guid.NewGuid().ToString("D");
        bool identityRejected = false;
        try { Bridge.VerifyAssemblyIdentity(changedIdentity); } catch (InvalidOperationException) { identityRejected = true; }
        Check(identityRejected);
        File.WriteAllText(Path.Combine(folder,"session.json"), identityConfig.ToString(Newtonsoft.Json.Formatting.None));

        if (interactive) {
            string config=File.ReadAllText(Path.Combine(folder,"session.json"));
            File.WriteAllText(Path.Combine(folder,"session.json"),config.Replace("\"test_budget\":2","\"test_budget\":0,\"mode\":\"interactive\""));
        }
        var c=new BongoCat.SteamItemRuntime { Id=1,IsCosmetic=true };c.RuntimeData.quantity=41;
        var e=new BongoCat.SteamItemRuntime { Id=2,IsEmote=true };e.RuntimeData.quantity=21;
#if NEW_GAME
        c.ExchangeGroup=BongoCat.Steam.Exchanges.ExchangeGroup.Cosmetics;
        e.ExchangeGroup=BongoCat.Steam.Exchanges.ExchangeGroup.Emotes;
#endif
        BongoCat.CatInventory.Instance.Items.Add(c);BongoCat.CatInventory.Instance.Items.Add(e);
        UnityEngine.BeforeRenderHelper.RejectRegistration(true);
        bool initializationFailed = false;
        try { Bridge.Install(); }
        catch (InvalidOperationException failure) {
            initializationFailed = failure.Message == "bridge_init_7" && failure.InnerException != null;
        }
        Check(initializationFailed && !(bool)typeof(Bridge).GetField("installed", flags).GetValue(null));
        UnityEngine.BeforeRenderHelper.RejectRegistration(false);
        Bridge.Install(); Bridge.Install();
#if NEW_GAME
        var boundary=Environment.GetCommandLineArgs().FirstOrDefault(a=>a.StartsWith("--transaction-boundary="));
        if (boundary!=null) { RunTransactionBoundary(BongoCat.ItemExchange.Instance,boundary.Substring("--transaction-boundary=".Length)); return; }
#endif
        CheckSharedPublication();
        CheckMainLoopWithoutRendering();
        var x=BongoCat.ItemExchange.Instance;
        CheckTransientObservationRecovery(x);
        if (interactive) { RunInteractive(x); ChestFixture.Run(folder); return; }
        Check((long)Snap()["available_exchanges"]==4);
        Check(!(bool)Request("select",age:5000)["ok"] && x.Selections==0);
        Check(!(bool)Request("select",expectedGroup:"emotes")["ok"] && x.Selections==0);
        x.FixtureFavorites=true;Check(!(bool)Request("select",expectedFavorites:false)["ok"] && x.Selections==0);x.FixtureFavorites=false;
        x.IsVisible=true;Check(!(bool)Request("select")["ok"]);x.IsVisible=false;
        Check((bool)Request("select")["ok"]);
        Check((long)Snap()["selected_units"]==10 && (int)Snap()["exchanges"]==1);
        Check(x.FixtureCategory==1);
        Check(!(bool)Request("group",",\"group\":\"emotes\"")["ok"]);
        Check(!(bool)Request("merge",Material().Replace("\"count\":1","\"count\":2"))["ok"] && x.Merges==0);
        x.FixtureFavorites=true;Check(!(bool)Request("merge",Material())["ok"] && x.Merges==0);x.FixtureFavorites=false;
        Check((bool)Request("stop")["ok"] && (long)Snap()["selected_units"]==0);
        Check((bool)Request("group",",\"group\":\"emotes\"")["ok"] && (long)Snap()["available_exchanges"]==2);
        Check((bool)Request("select")["ok"]);
        string id=Guid.NewGuid().ToString("N"), material=Material();
        Check((bool)Request("merge",material,id)["ok"] && x.Merges==1);
        Check((bool)Request("merge",material,id)["ok"] && x.Merges==1);
        Check(!(bool)Request("select")["ok"] && x.Merges==1);
        Heathen.SteamworksIntegration.API.Inventory.Client.Complete();
        Check((int)((JObject)Snap()["receipt"])["completed"]==1 && e.RuntimeData.quantity==11 && c.RuntimeData.quantity==41);
        Check((bool)Request("group",",\"group\":\"cosmetics\"")["ok"]);
        Check((bool)Request("select")["ok"]);
        Check((bool)Request("merge",Material())["ok"] && x.Merges==2);
        Heathen.SteamworksIntegration.API.Inventory.Client.Complete();
        Check((int)Snap()["confirmed_completed"]==2 && c.RuntimeData.quantity==31);
        Check(!(bool)Request("select")["ok"] && x.Merges==2);
        Check((int)Json(Path.Combine(folder,"ledger.json"))["spent"]==2);
        Check((bool)Request("shutdown")["ok"]);
        Console.WriteLine("Bridge fixture: "+checks+" checks passed; synthetic exchanges="+x.Merges);
    }
#if NEW_GAME
    static void RunTransactionBoundary(BongoCat.ItemExchange x, string mode) {
        BongoCat.Steam.Exchanges.ExchangeTransaction.Fault=mode;
        if (mode=="event") x.FixtureEvents=true;
        Check((bool)Request("select")["ok"]);
        long before=BongoCat.CatInventory.Instance.Items[0].RuntimeData.quantity;
        var reply=Request("merge",Material());
        bool bindingFault=mode=="owner" || mode=="items" || mode=="iterations";
        Check((bool)reply["ok"]!=bindingFault);
        Check((int)Snap()["spent"]==1 && (string)Snap()["pending_attempt"]!="");
        Check(Heathen.SteamworksIntegration.API.Inventory.Client.Requests==0);
        if (mode=="failed-result" || mode=="duplicate-result" || mode=="post-attach-foreign") {
            Check(!(bool)Request("select")["ok"] && x.Merges==1);
            Action<Heathen.SteamworksIntegration.InventoryResult> foreign=null;
            if (mode=="post-attach-foreign") {
                BongoCat.SyntheticCoroutines.Step();
                foreign=BongoCat.Steam.Exchanges.ExchangeTransaction.AddForeignReceipt();
            }
            Heathen.SteamworksIntegration.API.Inventory.Client.Complete(mode!="failed-result",true);
            var receipt=Snap()["receipt"];
            Check((int)receipt["completed"]==(mode=="failed-result" ? 0 : 1));
            Check((bool)receipt["failed"]==(mode=="failed-result"));
            Check(BongoCat.CatInventory.Instance.Items[0].RuntimeData.quantity==before-(mode=="failed-result" ? 0 : 10));
            Check((string)Snap()["pending_attempt"]=="" && Heathen.SteamworksIntegration.API.Inventory.Client.Requests==(foreign==null ? 1 : 2));
            if (foreign!=null) Check(Heathen.SteamworksIntegration.API.Inventory.Client.HasOriginalCallback(41,foreign));
        } else {
            bool refused=bindingFault;
            Action<Heathen.SteamworksIntegration.InventoryResult> foreign=null;
            if (mode=="deferred-foreign") {
                foreign=BongoCat.Steam.Exchanges.ExchangeTransaction.AddForeignReceipt();
                BongoCat.Steam.Exchanges.ExchangeTransaction.Fault="no-handle";
            }
            if (mode=="selection") BongoCat.CatInventory.Instance.Items[0].RuntimeData.quantity--;
            if (mode=="settings") x.FixtureFavorites=true;
            if (mode=="favorite") BongoCat.CatInventory.Instance.Items[0].Favorite=true;
            if (mode=="event") BongoCat.CatInventory.Instance.Items[0].Event=true;
            try { if (!bindingFault) BongoCat.SyntheticCoroutines.Step(); }
            catch (InvalidOperationException) { refused=true; }
            Check(refused && (bool)typeof(Bridge).GetField("unknown",flags).GetValue(null));
            if (foreign!=null) Check(Heathen.SteamworksIntegration.API.Inventory.Client.HasOriginalCallback(41,foreign) &&
                !(bool)typeof(Bridge).GetField("callbackSeen",flags).GetValue(null));
            int requests=Heathen.SteamworksIntegration.API.Inventory.Client.Requests;
            Check(requests==(bindingFault || mode=="no-handle" || mode=="selection" || mode=="settings" || mode=="favorite" || mode=="event" ? 0 : mode=="extra-handle" ? 2 : 1));
            Check(!(bool)Request("merge",Material())["ok"] && Heathen.SteamworksIntegration.API.Inventory.Client.Requests==requests);
            Check(BongoCat.CatInventory.Instance.Items[0].RuntimeData.quantity==before-(mode=="selection" ? 1 : 0) && (int)Snap()["spent"]==1);
        }
        Console.WriteLine("Transaction boundary "+mode+": "+checks+" checks passed; synthetic only.");
    }
#endif
    static void CheckSharedPublication() {
        Call("Atomic","snapshot.json",Bridge.Object("generation",1));
        using (var held = new FileStream(Path.Combine(folder,"snapshot.json"),FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)) {
            for (int n=2;n<=101;n++) Call("Atomic","snapshot.json",Bridge.Object("generation",n));
            Check((int)Json(Path.Combine(folder,"snapshot.json"))["generation"]==101);
            using (var reader = new StreamReader(held)) Check(reader.ReadToEnd().Contains("\"generation\":1"));
        }
    }
    static void CheckMainLoopWithoutRendering() {
        var context = new UnityEngine.UnitySynchronizationContext();
        System.Threading.SynchronizationContext.SetSynchronizationContext(context);
        Check(UnityEngine.BeforeRenderHelper.Count==1);
        UnityEngine.BeforeRenderHelper.Render(); // Exactly one bootstrap render.
        Check(UnityEngine.BeforeRenderHelper.Count==0);
        var deadline=Stopwatch.StartNew();
        while (context.Pending==0 && deadline.ElapsedMilliseconds<2000) System.Threading.Thread.Sleep(10);
        Check(context.Pending==1);
        System.Threading.Thread.Sleep(200);
        Check(context.Pending==1); // Stalled main loop never accumulates callbacks.
        context.Drain();
        var first=Json(Path.Combine(folder,"snapshot.json"));
        System.Threading.Thread.Sleep(300);
        context.Drain(); // No render callback, but Unity's task queue still runs.
        var second=Json(Path.Combine(folder,"snapshot.json"));
        Check((int)second["generation"]>(int)first["generation"]);
        Check((int)second["main_thread"]==System.Threading.Thread.CurrentThread.ManagedThreadId);
    }
    static void CheckTransientObservationRecovery(BongoCat.ItemExchange x) {
        typeof(Bridge).GetField("mainThread",flags).SetValue(null,System.Threading.Thread.CurrentThread.ManagedThreadId);
        ChestRuntime.Snapshot();
        typeof(ChestRuntime).GetField("armed",flags).SetValue(null,true);
        typeof(ChestRuntime).GetField("lease",flags).SetValue(null,double.MaxValue);
        BongoCat.CatInventory.Instance.FetchingItems=true;
        typeof(Bridge).GetField("nextSnapshot",flags).SetValue(null,0L);
        typeof(Bridge).GetField("nextPoll",flags).SetValue(null,0L); Call("Tick");
        var refreshing = Json(Path.Combine(folder,"snapshot.json"));
        Check(!(bool)refreshing["ready"] && (string)refreshing["reason"]=="inventory_refreshing");
        Check((bool)refreshing["chest"]["armed"] && (string)refreshing["chest"]["reason"]=="inventory_refreshing");
        BongoCat.CatInventory.Instance.FetchingItems=false;
        // A nonempty expired result can clear FetchingItems before the game's scheduled retry.
        BongoCat.CatInventory.Instance.RefreshScheduled=true;
        typeof(Bridge).GetField("nextSnapshot",flags).SetValue(null,0L);
        typeof(Bridge).GetField("nextPoll",flags).SetValue(null,0L); Call("Tick");
        var scheduled = Json(Path.Combine(folder,"snapshot.json"));
        Check(!(bool)scheduled["ready"] && (string)scheduled["reason"]=="inventory_refreshing");
        Check((bool)scheduled["chest"]["armed"] && (string)scheduled["chest"]["reason"]=="inventory_refreshing");
        BongoCat.CatInventory.Instance.RefreshScheduled=false;
        Check((bool)Request("select",refreshScheduled:true)["deferred"] && x.Selections==0);
        int duplicateReads=x.DuplicateReads;
        Check(Snap()["available_exchanges"].Type==JTokenType.Null && x.DuplicateReads==duplicateReads);
        var deferred = Request("select", refreshing:true);
        Check(!(bool)deferred["ok"] && (bool)deferred["deferred"] && x.Selections==0);
        BongoCat.CatInventory.Instance.FetchingItems=false;
        ChestRuntime.Stop("user_stopped"); // Fixture has not bound the synthetic chest API yet.
        typeof(Bridge).GetField("nextPoll",flags).SetValue(null,0L); Call("Tick");
        Check((bool)Snap()["ready"] && (string)Snap()["reason"]=="ready");
        Check(!(bool)Snap()["chest"]["armed"] && !(bool)Snap()["chest"]["enabled"]);
        Check(x.Selections==0 && x.Merges==0 && (int)Snap()["spent"]==0);
        Check(!(bool)Request("select",expectedGroup:"emotes")["ok"]);
        typeof(Bridge).GetField("nextPoll",flags).SetValue(null,0L); Call("Tick");
        Check(!(bool)Snap()["ready"] && (string)Snap()["reason"]=="group_changed");
        Check((bool)Request("snapshot")["ok"]);
    }
    static void RunInteractive(BongoCat.ItemExchange x) {
        Check((int)Snap()["test_budget"]==0 && (string)Snap()["run_attempt"]=="");
        Check(!(bool)Request("select")["ok"] && x.Selections==0 && x.Merges==0);
        Check(!(bool)Request("begin",",\"limit\":0")["ok"]);
        Check((bool)Request("begin",",\"limit\":3")["ok"]);
        for (int i=0;i<3;i++) {
            string selection = Guid.NewGuid().ToString("N"), merge = Guid.NewGuid().ToString("N");
            if (i == 0) {
                var deferred = Request("select",",\"operation_id\":\""+selection+"\"",refreshing:true);
                Check((bool)deferred["deferred"] && x.Selections==0);
            }
            Check((bool)Request("select",",\"operation_id\":\""+selection+"\"")["ok"]);
            Check((string)Snap()["selection_attempt"]==selection);
            Check((bool)Request("merge",Material()+",\"operation_id\":\""+merge+"\"")["ok"] && x.Merges==i+1);
            Check(!(bool)Request("begin",",\"limit\":100")["ok"]);
            Heathen.SteamworksIntegration.API.Inventory.Client.Complete();
            Check((int)Snap()["spent"]==i+1 && (int)Snap()["confirmed_completed"]==i+1);
            Check((string)Snap()["receipt"]["attempt"]==merge);
        }
        Check(!(bool)Request("select")["ok"] && x.Merges==3);
        Check((bool)Request("stop")["ok"] && (string)Snap()["run_attempt"]=="");
        Check((bool)Request("begin",",\"limit\":1")["ok"]);
        Check((bool)Request("select")["ok"]);
        Check((bool)Request("stop")["ok"] && (long)Snap()["selected_units"]==0 && (int)Snap()["test_budget"]==3);
        Check(!(bool)Request("select")["ok"] && x.Merges==3);
        for (int i=0;i<600;i++) Check((bool)Request("snapshot")["ok"]);
        Check((int)Json(Path.Combine(folder,"ledger.json"))["spent"]==3 && x.Merges==3);
        string previous=File.ReadAllText(Path.Combine(folder,"request.json"));
        Check((bool)Request("snapshot")["ok"]);
        File.WriteAllText(Path.Combine(folder,"request.json"),previous);
        Call("Handle");Check(!(bool)Json(Path.Combine(folder,"response.json"))["ok"] && x.Merges==3);
        Check((bool)Request("shutdown")["ok"]);
        Console.WriteLine("Interactive bridge fixture: "+checks+" checks passed; synthetic exchanges="+x.Merges);
    }
}
