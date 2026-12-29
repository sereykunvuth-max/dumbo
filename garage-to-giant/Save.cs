// Saving and loading. State.cs says what is saved, Keeper writes and reads it as lines of "name=value", and OldSaves.cs reads the formats from before.
// Things in lists are saved by their id, never by their number, so a new shop item or person never breaks a save.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace GarageToGiant
{
    // The same Keep function writes and reads, so the two can't disagree.
    public class Keeper
    {
        public readonly bool Reading; public string Part = "";
        readonly Dictionary<string, string> lines; readonly List<string> order = new List<string>(); readonly HashSet<string> known = new HashSet<string>();
        public Keeper() { lines = new Dictionary<string, string>(); }
        public Keeper(Dictionary<string, string> from) { lines = from; Reading = true; }

        // The value to use: the saved one if there is one
        string Trade(string key, string value) { key = Part + key; known.Add(key); string got; if (Reading) return lines.TryGetValue(key, out got) ? got : null; lines[key] = value; order.Add(key); return null; }
        public void Int(string key, ref int v, int min = int.MinValue, int max = int.MaxValue) { string s = Trade(key, v.ToString(CultureInfo.InvariantCulture)); if (s != null) v = Math.Max(min, Math.Min(max, ToInt(s))); }
        public void Float(string key, ref float v, float min = float.MinValue, float max = float.MaxValue) { string s = Trade(key, F(v)); if (s != null) v = Math.Max(min, Math.Min(max, ToFloat(s))); }
        public void Bool(string key, ref bool v) { string s = Trade(key, v ? "1" : "0"); if (s != null) v = s == "1"; }
        public void Text(string key, ref string v) { string s = Trade(key, (v ?? "").Replace('\r', ' ').Replace('\n', ' ')); if (s != null) v = s; }
        public void Date(string key, ref DateTime v) { string s = Trade(key, v.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)); if (s != null) v = DateTime.ParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        public void Id(string key, ref int v, string[] ids) { string s = Trade(key, ids[v]); if (s != null) { int i = Array.IndexOf(ids, s); if (i < 0) throw new FormatException(); v = i; } }
        public void Ints(string key, ref int[] v, int count, int min, int max) { string s = Trade(key, string.Join(" ", v.Select(n => n.ToString(CultureInfo.InvariantCulture)).ToArray())); if (s == null) return; var a = s.Split(' '); for (int i = 0; i < Math.Min(count, a.Length); i++) v[i] = Math.Max(min, Math.Min(max, ToInt(a[i]))); }

        // One number for each id. Only the ones that differ from the usual are written; ids that no longer exist are skipped.
        public void Named(string key, int[] v, string[] ids, int usual)
        {
            string s = Trade(key, string.Join(",", Enumerable.Range(0, v.Length).Where(i => v[i] != usual).Select(i => ids[i] + ":" + v[i].ToString(CultureInfo.InvariantCulture)).ToArray())); if (s == null) return;
            foreach (var one in s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) { int at = one.LastIndexOf(':'), i = Array.IndexOf(ids, one.Substring(0, at)); if (i >= 0) v[i] = ToInt(one.Substring(at + 1)); }
        }
        // A list of anything. Whatever comes back as null is left out.
        public void Many<T>(string key, List<T> v, Func<T, string> write, Func<string, T> read, string between = ",")
        {
            string s = Trade(key, string.Join(between, v.Select(write).ToArray())); if (s == null) return;
            v.Clear(); foreach (var one in s.Split(new[] { between }, StringSplitOptions.RemoveEmptyEntries)) { var x = read(one); if (x != null) v.Add(x); }
        }

        public static string F(float v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }
        public static float ToFloat(string s) { float v = float.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture); if (float.IsNaN(v) || float.IsInfinity(v)) throw new FormatException(); return v; }
        public static int ToInt(string s) { return int.Parse(s, CultureInfo.InvariantCulture); }
        public static string Pack(App a) { return a == null ? "" : a.Name.Replace('|', '/').Replace('\t', ' ') + "|" + string.Join("|", new[] { a.Kind, a.Size, a.Age }.Select(n => n.ToString()).ToArray()) + "|" + string.Join("|", new[] { a.Work, a.Design, a.Users, a.Stars, a.Best, a.Features, a.Model, a.Color, a.Icon }.Select(F).ToArray()); }
        public static App Unpack(string s)
        {
            if (string.IsNullOrEmpty(s)) return null; var v = s.Split('|'); var a = new App { Name = v[0], Kind = ToInt(v[1]), Size = ToInt(v[2]), Age = ToInt(v[3]), Work = ToFloat(v[4]), Design = ToFloat(v[5]), Users = ToFloat(v[6]), Stars = ToFloat(v[7]), Best = ToFloat(v[8]) };
            if (v.Length > 9) { a.Features = ToInt(v[9]); a.Model = ToInt(v[10]); a.Color = ToInt(v[11]); a.Icon = ToInt(v[12]); }
            if (a.Kind < 0 || a.Kind >= Data.Kinds.Length || a.Size < 0 || a.Size > 2 || a.Model < 0 || a.Model > 2 || a.Color < 0 || a.Color > 7 || a.Icon < 0 || a.Icon > 7 || a.Features < 0 || a.Features > 31) throw new FormatException();
            return a;
        }

        // Lines this version doesn't know, perhaps from a newer one. They are kept and written back.
        public Dictionary<string, string> Strange() { return lines.Where(l => !known.Contains(l.Key)).ToDictionary(l => l.Key, l => l.Value); }
        public string Written() { var sb = new StringBuilder(); foreach (var key in order) sb.AppendLine(key + "=" + lines[key]); return sb.ToString(); }
    }

    public partial class Game
    {
        public const int SaveVersion = 3; Dictionary<string, string> strange = new Dictionary<string, string>();
        public bool HasSave() { return SavePath != null && File.Exists(SavePath); }

        void KeepAll(Keeper k)
        {
            Me.Keep(k); Firm.Keep(k); World.Keep(k);
            k.Part = "settings."; k.Int("pace", ref Pace, 0, Growth.HourLength.Length - 1); k.Bool("hudfull", ref HudFull);
        }

        public string SaveText()
        {
            var k = new Keeper(); KeepAll(k); var sb = new StringBuilder("version=" + SaveVersion + "\r\nsound=" + (Muted ? "1" : "0") + " " + (MusicOff ? "1" : "0") + "\r\n" + k.Written());
            foreach (var s in strange) sb.AppendLine(s.Key + "=" + s.Value); return sb.AppendLine("end=1").ToString(); // without its last line a save is damaged
        }

        public void Save()
        {
            SaveTimer = 0;
            if (SavePath == null || Screen == Screen.Title || (Screen == Screen.Naming && !namingApp) ) return;
            if (Screen == Screen.Bills || Screen == Screen.Night) { NextDay(); return; } // the day is over, so start the next one before saving
            try
            {
                // Write to a second file first, so a crash can't leave half a save behind.
                Directory.CreateDirectory(Path.GetDirectoryName(SavePath)); string temp = SavePath + ".new"; File.WriteAllText(temp, SaveText());
                if (File.Exists(SavePath)) File.Replace(temp, SavePath, SavePath + ".old"); else File.Move(temp, SavePath);
            }
            catch (IOException) { SayMe("Couldn't save the game"); }
            catch (UnauthorizedAccessException) { SayMe("Couldn't save the game"); }
        }

        public bool Load() { return TryLoad(SavePath) || TryLoad(SavePath + ".old"); }

        // Read as soon as the game starts, so the title screen is quiet too.
        void LoadSound()
        {
            if (SavePath == null) return;
            foreach (string path in new[] { SavePath, SavePath + ".old" })
                try
                {
                    if (!File.Exists(path)) continue;
                    foreach (string l in File.ReadAllLines(path)) if (l.StartsWith("sound=")) { Muted = l.StartsWith("sound=1"); MusicOff = l.EndsWith(" 1"); return; }
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
        }

        bool TryLoad(string path)
        {
            var me = Me; var firm = Firm; var world = World;
            try
            {
                var d = new Dictionary<string, string>(); foreach (var l in File.ReadAllLines(path)) { int i = l.IndexOf('='); if (i > 0) d[l.Substring(0, i)] = l.Substring(i + 1); }
                int version = Keeper.ToInt(d["version"]);
                if (version < 3) { if (!LoadOld(d, version)) return false; File.Copy(path, SavePath + ".version" + version, true); }
                else
                {
                    if (!d.ContainsKey("end")) return false; foreach (var key in new[] { "version", "sound", "end" }) d.Remove(key);
                    var test = new Keeper(d); new PlayerState().Keep(test); new CompanyState().Keep(test); new WorldState().Keep(test); // stops here if something is damaged
                    Reset(); var k = new Keeper(d); KeepAll(k); strange = k.Strange();
                }
                Loaded(); return true;
            }
            catch (Exception e)
            {
                if (!(e is IOException || e is FormatException || e is OverflowException || e is KeyNotFoundException || e is IndexOutOfRangeException || e is ArgumentException || e is UnauthorizedAccessException)) throw;
                Me = me; Firm = firm; World = world; return false;
            }
        }

        // Fills in what isn't saved, after any kind of load
        void Loaded()
        {
            int bugs = Firm.SavedBugs, changes = Firm.SavedChanges; SetPlace(Place); CheckRoom(); Burnt = Focus < 1; lastCard = CardTier; askPick = Picks > 0; foreach (var a in Live) Made |= 1 << a.Kind;
            if (askRival) { if (Home.Rival && Live.Count > 0) PickRival(); else askRival = false; }
            Changes.Clear(); if (Project != null && Agents.Count > 0) for (int i = 0; i < Math.Min(changes, 9); i++) Changes.Add(NewChange(Agents[i % Agents.Count].Tier));
            for (int i = 0; i < Math.Min(bugs, Data.MaxBugs); i++) AddBug(0, 0);
        }
    }
}
