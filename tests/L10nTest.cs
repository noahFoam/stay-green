using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace DisplayAwake
{
    // Console self-test: compile together with src/DisplayAwake.cs using
    // /main:DisplayAwake.L10nTest /target:exe (see build.bat test)
    static class L10nTest
    {
        static int fails = 0;

        static void Check(string name, bool ok)
        {
            Console.WriteLine((ok ? "PASS " : "FAIL ") + name);
            if (!ok) fails++;
        }

        [STAThread]
        static void Main()
        {
            // --- language pack integrity ---
            string err;
            bool ok = Loc.Validate(out err);
            Check("packs_valid" + (ok ? "" : " (" + err + ")"), ok);
            Check("lang_count_14", Loc.Count == 14);

            // --- language resolution ---
            Loc.Apply("zh");
            Check("zh_setting", Loc.Setting == "zh");
            Check("zh_text", Loc.T(Str.Pause) == "暂停");

            Loc.Apply("en");
            Check("en_setting", Loc.Setting == "en");
            Check("en_text", Loc.T(Str.Pause) == "Pause");

            Loc.Apply("zh-TW");
            Check("zh_tw", Loc.Setting == "zh-TW" && Loc.T(Str.Pause) == "暫停");

            Loc.Apply("zh-CN");
            Check("zh_cn_alias", Loc.Setting == "zh");

            Loc.Apply("zh-Hant");
            Check("zh_hant_alias", Loc.Setting == "zh-TW");

            Loc.Apply("ja");
            Check("ja_text", Loc.Setting == "ja" && Loc.T(Str.Save) == "保存");

            Loc.Apply("de");
            Check("de_text", Loc.T(Str.Cancel) == "Abbrechen");

            Loc.Apply("pt-BR");
            Check("pt_br_alias", Loc.Setting == "pt");

            Loc.Apply("tr");
            Check("tr_text", Loc.T(Str.Save) == "Kaydet");

            Loc.Apply("bogus");
            Check("bogus_fallback_auto", Loc.Setting == "auto");

            Loc.Apply("auto");
            Console.WriteLine("culture=" + CultureInfo.CurrentUICulture.Name + " current=" + Loc.Current);
            Check("auto_setting", Loc.Setting == "auto");

            // --- normalization ---
            Check("norm_auto", Loc.NormalizeSetting("auto") == "auto");
            Check("norm_null", Loc.NormalizeSetting(null) == "auto");
            Check("norm_zh_hant", Loc.NormalizeSetting("zh-Hant") == "zh-TW");
            Check("norm_es_mx", Loc.NormalizeSetting("es-MX") == "es");
            Check("norm_known", Loc.NormalizeSetting("FR") == "fr");
            Check("norm_unknown", Loc.NormalizeSetting("klingon") == "auto");

            // --- Config language persistence ---
            string ini = Config.IniPath;
            string statsPath = Path.Combine(Config.DataDir, "stats.txt");
            string bakIni = File.Exists(ini) ? File.ReadAllText(ini) : null;
            string bakStats = File.Exists(statsPath) ? File.ReadAllText(statsPath) : null;
            Directory.CreateDirectory(Config.DataDir);

            File.WriteAllText(ini, "jiggle_interval_sec=45\r\nlanguage=auto\r\nenable_stats=1\r\n");
            Config.SaveLanguage("en");
            Config c1 = Config.Load();
            string txt1 = File.ReadAllText(ini);
            Check("replace_load_en", c1.Language == "en");
            Check("replace_keeps_other_keys", txt1.Contains("jiggle_interval_sec=45") && txt1.Contains("enable_stats=1"));
            Check("replace_single_line", CountLangLines(txt1) == 1 && txt1.Contains("language=en"));

            File.WriteAllText(ini, "jiggle_interval_sec=45\r\nenable_stats=1\r\n");
            Config.SaveLanguage("zh");
            Config c2 = Config.Load();
            string txt2 = File.ReadAllText(ini);
            Check("append_load_zh", c2.Language == "zh");
            Check("append_added_line", txt2.Contains("language=zh") && CountLangLines(txt2) == 1);

            File.WriteAllText(ini, "language=zh-Hant\r\n");
            Check("config_zh_hant_parsed", Config.Load().Language == "zh-TW");

            File.WriteAllText(ini, "language=JA\r\n");
            Check("config_upper_case_parsed", Config.Load().Language == "ja");

            // --- Config.Save roundtrip ---
            Config src = new Config();
            src.JiggleIntervalSec = 7;
            src.IdleThresholdSec = 5;
            src.EnableBossKey = false;
            src.EnableFakeUpdate = true;
            src.EnableStats = false;
            src.Language = "pl";
            Config.Save(src);
            Config back = Config.Load();
            Check("save_roundtrip", back.JiggleIntervalSec == 7 && back.IdleThresholdSec == 5
                && !back.EnableBossKey && back.EnableFakeUpdate && !back.EnableStats && back.Language == "pl");

            // --- SettingsForm: controls -> Result (via reflection) ---
            Loc.Apply("zh");
            SettingsForm sf = new SettingsForm(new Config());
            FieldInfo cf = sf.GetType().GetField("cmbLang", BindingFlags.Instance | BindingFlags.NonPublic);
            ComboBox cb = (ComboBox)cf.GetValue(sf);
            Check("settings_combo_count", cb.Items.Count == 1 + Loc.Count);
            SetNum(sf, "numInterval", 12);
            SetNum(sf, "numThreshold", 8);
            SetCheck(sf, "chkBoss", false);
            SetCheck(sf, "chkFake", false);
            SetCheck(sf, "chkStats", true);
            SetCombo(sf, "cmbLang", 1 + Array.IndexOf(Loc.Codes, "fr"));
            Invoke(sf, "SaveAndClose");
            Config sr = sf.Result;
            Check("settings_form_result", sr != null && sr.JiggleIntervalSec == 12 && sr.IdleThresholdSec == 8
                && !sr.EnableBossKey && !sr.EnableFakeUpdate && sr.EnableStats && sr.Language == "fr"
                && sf.DialogResult == DialogResult.OK);
            sf.Dispose();

            RestoreFile(ini, bakIni);
            RestoreFile(statsPath, bakStats);

            Console.WriteLine(fails == 0 ? "ALL_PASS" : ("FAILS=" + fails));
        }

        static void RestoreFile(string path, string content)
        {
            try
            {
                if (content == null)
                {
                    if (File.Exists(path)) File.Delete(path);
                }
                else
                {
                    File.WriteAllText(path, content);
                }
            }
            catch { }
        }

        static void SetNum(object obj, string name, decimal value)
        {
            FieldInfo fi = obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            ((NumericUpDown)fi.GetValue(obj)).Value = value;
        }

        static void SetCheck(object obj, string name, bool value)
        {
            FieldInfo fi = obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            ((CheckBox)fi.GetValue(obj)).Checked = value;
        }

        static void SetCombo(object obj, string name, int index)
        {
            FieldInfo fi = obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            ((ComboBox)fi.GetValue(obj)).SelectedIndex = index;
        }

        static void Invoke(object obj, string name)
        {
            MethodInfo mi = obj.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
            mi.Invoke(obj, null);
        }

        static int CountLangLines(string text)
        {
            int n = 0;
            foreach (string raw in text.Split('\n'))
            {
                string t = raw.Trim();
                int eq = t.IndexOf('=');
                if (eq > 0 && t.Substring(0, eq).Trim().ToLowerInvariant() == "language") n++;
            }
            return n;
        }
    }
}
