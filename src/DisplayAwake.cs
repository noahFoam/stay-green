// DisplayAwake — keep-awake / keep-online tray utility (repo: stay-green)
// Build: csc.exe /codepage:65001 /target:winexe (see build.bat; .NET Framework 4.x, no other runtime)
// Closing the process (menu Exit or taskkill) restores normal sleep behaviour; no system settings are changed.
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("DisplayAwake")]
[assembly: System.Reflection.AssemblyProduct("DisplayAwake")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

namespace DisplayAwake
{
    enum Str
    {
        StatusRunning,
        StatusPaused,
        StatToday,
        Pause,
        Resume,
        BossKey,
        BossKeyFailed,
        FakeUpdateItem,
        AutoStart,
        Settings,
        Exit,
        Language,
        AutoSystem,
        TrayRunning,
        TrayPaused,
        AlreadyRunning,
        FakeTitle,
        FakeWorking,
        FakeDontTurnOff,
        SettingsTitle,
        JiggleInterval,
        IdleThreshold,
        TipInterval,
        TipThreshold,
        BossKeyDialog,
        FakeUpdateDialog,
        StatsDialog,
        ResetDefaults,
        Save,
        Cancel
    }

    static class Loc
    {
        public static readonly string[] Codes = new string[]
        {
            "en", "zh", "zh-TW", "ja", "ko", "es", "fr", "de", "pt", "ru", "it", "nl", "pl", "tr"
        };

        public static readonly string[] NativeNames = new string[]
        {
            "English", "简体中文", "繁體中文", "日本語", "한국어", "Español", "Français", "Deutsch",
            "Português", "Русский", "Italiano", "Nederlands", "Polski", "Türkçe"
        };

        static readonly string[][] Packs = new string[][]
        {
            // 0 en
            new string[]
            {
                "● Running — keeping awake & online",
                "■ Paused — keep-awake off",
                "Slacking today ",
                "Pause",
                "Resume",
                "Show desktop & hide (boss key Ctrl+Alt+B)",
                "Boss key Ctrl+Alt+B failed (already in use?)",
                "Fake Windows Update fullscreen (Esc to exit)",
                "Start with Windows",
                "Settings…",
                "Exit",
                "Language",
                "Auto (system)",
                "DisplayAwake — running",
                "DisplayAwake — paused",
                "DisplayAwake is already running (check the tray icon).",
                "Windows Update",
                "Working on updates",
                "Don't turn off your computer",
                "DisplayAwake Settings",
                "Jiggle interval (sec)",
                "Idle threshold (sec)",
                "Minimum seconds between mouse jiggles while idle",
                "Only jiggle after the system is idle this many seconds; real input suppresses it",
                "Boss key Ctrl+Alt+B (show desktop & hide)",
                "Fake Windows Update fullscreen",
                "Slacking time stats",
                "Reset defaults",
                "Save",
                "Cancel"
            },
            // 1 zh
            new string[]
            {
                "● 运行中 — 防休眠 / 保持在线",
                "■ 已暂停 — 防休眠已关闭",
                "今日摸鱼 ",
                "暂停",
                "恢复",
                "切回桌面并隐藏（老板键 Ctrl+Alt+B）",
                "老板键 Ctrl+Alt+B 注册失败（可能被占用）",
                "假装 Windows 更新全屏（Esc 退出）",
                "开机自启",
                "设置…",
                "退出",
                "语言",
                "自动（跟随系统）",
                "DisplayAwake — 运行中",
                "DisplayAwake — 已暂停",
                "DisplayAwake 已在运行（请查看托盘图标）。",
                "Windows 更新",
                "正在处理更新",
                "请勿关闭计算机",
                "DisplayAwake 设置",
                "抖动间隔（秒）",
                "空闲阈值（秒）",
                "空闲时两次鼠标抖动的最小间隔（秒）",
                "系统空闲超过该秒数后才开始抖动；期间有真实操作则完全不打扰",
                "老板键 Ctrl+Alt+B（切回桌面并隐藏）",
                "假装 Windows 更新全屏",
                "今日摸鱼时长统计",
                "恢复默认",
                "保存",
                "取消"
            },
            // 2 zh-TW
            new string[]
            {
                "● 執行中 — 防休眠 / 保持在線",
                "■ 已暫停 — 防休眠已關閉",
                "今日摸魚 ",
                "暫停",
                "恢復",
                "切回桌面並隱藏（老闆鍵 Ctrl+Alt+B）",
                "老闆鍵 Ctrl+Alt+B 註冊失敗（可能被佔用）",
                "假裝 Windows 更新全螢幕（Esc 退出）",
                "開機自啟",
                "設定…",
                "結束",
                "語言",
                "自動（跟隨系統）",
                "DisplayAwake — 執行中",
                "DisplayAwake — 已暫停",
                "DisplayAwake 已在執行（請查看工作列圖示）。",
                "Windows 更新",
                "正在處理更新",
                "請勿關閉電腦",
                "DisplayAwake 設定",
                "抖動間隔（秒）",
                "閒置閾值（秒）",
                "閒置時兩次滑鼠抖動的最小間隔（秒）",
                "系統閒置超過該秒數後才開始抖動；期間有真實操作則完全不打擾",
                "老闆鍵 Ctrl+Alt+B（切回桌面並隱藏）",
                "假裝 Windows 更新全螢幕",
                "今日摸魚時長統計",
                "恢復預設",
                "儲存",
                "取消"
            },
            // 3 ja
            new string[]
            {
                "● 実行中 — スリープ防止 / オンライン維持",
                "■ 一時停止 — スリープ防止オフ",
                "今日のサボり ",
                "一時停止",
                "再開",
                "デスクトップに戻して隠す（ボスキー Ctrl+Alt+B）",
                "ボスキー Ctrl+Alt+B の登録に失敗しました（使用中の可能性）",
                "Windows Update の偽画面を全画面表示（Esc で終了）",
                "Windows スタートアップに登録",
                "設定…",
                "終了",
                "言語",
                "自動（システムに従う）",
                "DisplayAwake — 実行中",
                "DisplayAwake — 一時停止中",
                "DisplayAwake は既に実行中です（タスクトレイのアイコンを確認してください）。",
                "Windows Update",
                "更新を処理しています",
                "コンピューターの電源を切らないでください",
                "DisplayAwake の設定",
                "マウス振動の間隔（秒）",
                "アイドルしきい値（秒）",
                "アイドル時にマウスを動かす最小間隔（秒）",
                "システムがこの秒数以上アイドル状態になったら動かします（実際の操作がある間は何もしません）",
                "ボスキー Ctrl+Alt+B（デスクトップに戻して隠す）",
                "Windows Update の偽画面を全画面表示",
                "今日のサボり時間統計",
                "デフォルトに戻す",
                "保存",
                "キャンセル"
            },
            // 4 ko
            new string[]
            {
                "● 실행 중 — 절전 방지 / 온라인 유지",
                "■ 일시 중지 — 절전 방지 꺼짐",
                "오늘 딴짓 ",
                "일시 중지",
                "재개",
                "바탕 화면으로 전환 후 숨기기 (보스 키 Ctrl+Alt+B)",
                "보스 키 Ctrl+Alt+B 등록 실패 (이미 사용 중일 수 있음)",
                "Windows 업데이트 가짜 화면 전체 화면 (Esc로 종료)",
                "Windows 시작 시 실행",
                "설정…",
                "종료",
                "언어",
                "자동 (시스템 설정 따르기)",
                "DisplayAwake — 실행 중",
                "DisplayAwake — 일시 중지됨",
                "DisplayAwake가 이미 실행 중입니다 (트레이 아이콘을 확인하세요).",
                "Windows 업데이트",
                "업데이트 처리 중",
                "컴퓨터를 끄지 마세요",
                "DisplayAwake 설정",
                "마우스 흔들기 간격(초)",
                "유휴 임계값(초)",
                "유휴 시 마우스를 흔드는 최소 간격(초)",
                "시스템이 이 시간(초) 이상 유휴 상태일 때만 흔들며, 실제 입력 중에는 동작하지 않습니다",
                "보스 키 Ctrl+Alt+B (바탕 화면으로 전환 후 숨기기)",
                "Windows 업데이트 가짜 화면 전체 화면",
                "오늘 딴짓 시간 통계",
                "기본값으로 복원",
                "저장",
                "취소"
            },
            // 5 es
            new string[]
            {
                "● En ejecución — mantiene el equipo activo y en línea",
                "■ En pausa — protección de actividad desactivada",
                "Holgazaneando hoy ",
                "Pausar",
                "Reanudar",
                "Mostrar escritorio y ocultar (tecla jefe Ctrl+Alt+B)",
                "No se pudo registrar la tecla jefe Ctrl+Alt+B (¿ya está en uso?)",
                "Pantalla completa falsa de Windows Update (Esc para salir)",
                "Iniciar con Windows",
                "Configuración…",
                "Salir",
                "Idioma",
                "Automático (sistema)",
                "DisplayAwake — en ejecución",
                "DisplayAwake — en pausa",
                "DisplayAwake ya está en ejecución (consulta el icono de la bandeja).",
                "Windows Update",
                "Instalando actualizaciones",
                "No apagues el equipo",
                "Configuración de DisplayAwake",
                "Intervalo de movimiento (s)",
                "Umbral de inactividad (s)",
                "Segundos mínimos entre movimientos del ratón estando inactivo",
                "Solo mueve el ratón tras este número de segundos de inactividad; la actividad real lo cancela",
                "Tecla jefe Ctrl+Alt+B (mostrar escritorio y ocultar)",
                "Pantalla completa falsa de Windows Update",
                "Estadísticas de tiempo de holgazanería",
                "Restablecer valores",
                "Guardar",
                "Cancelar"
            },
            // 6 fr
            new string[]
            {
                "● En cours — garde le PC éveillé et en ligne",
                "■ En pause — maintien d'activité désactivé",
                "Farniente aujourd'hui ",
                "Pause",
                "Reprendre",
                "Afficher le bureau et masquer (touche patron Ctrl+Alt+B)",
                "Échec de l'enregistrement de la touche patron Ctrl+Alt+B (déjà utilisée ?)",
                "Faux écran Windows Update en plein écran (Échap pour quitter)",
                "Lancer avec Windows",
                "Paramètres…",
                "Quitter",
                "Langue",
                "Automatique (système)",
                "DisplayAwake — en cours",
                "DisplayAwake — en pause",
                "DisplayAwake est déjà en cours d'exécution (voir l'icône dans la zone de notification).",
                "Windows Update",
                "Mise à jour en cours",
                "Ne pas éteindre l'ordinateur",
                "Paramètres de DisplayAwake",
                "Intervalle de secousse (s)",
                "Seuil d'inactivité (s)",
                "Intervalle minimal entre les mouvements de souris en cas d'inactivité (s)",
                "Ne bouge la souris qu'après ce nombre de secondes d'inactivité ; une activité réelle l'annule",
                "Touche patron Ctrl+Alt+B (afficher le bureau et masquer)",
                "Faux écran Windows Update en plein écran",
                "Statistiques de farniente",
                "Rétablir les valeurs par défaut",
                "Enregistrer",
                "Annuler"
            },
            // 7 de
            new string[]
            {
                "● Läuft — hält wach und online",
                "■ Pausiert — Wachhalten aus",
                "Heute gefaulenzt ",
                "Pause",
                "Fortsetzen",
                "Desktop zeigen und ausblenden (Chef-Taste Ctrl+Alt+B)",
                "Chef-Taste Ctrl+Alt+B konnte nicht registriert werden (bereits belegt?)",
                "Fake-Windows-Update im Vollbild (Esc beendet)",
                "Mit Windows starten",
                "Einstellungen…",
                "Beenden",
                "Sprache",
                "Automatisch (System)",
                "DisplayAwake — läuft",
                "DisplayAwake — pausiert",
                "DisplayAwake läuft bereits (Symbol im Infobereich prüfen).",
                "Windows Update",
                "Updates werden verarbeitet",
                "Computer nicht ausschalten",
                "DisplayAwake-Einstellungen",
                "Bewegungsintervall (s)",
                "Leerlaufschwelle (s)",
                "Mindestabstand zwischen Mausbewegungen im Leerlauf (s)",
                "Bewegt die Maus erst nach dieser Leerlaufzeit; echte Eingaben unterdrücken das",
                "Chef-Taste Ctrl+Alt+B (Desktop zeigen und ausblenden)",
                "Fake-Windows-Update im Vollbild",
                "Faulenz-Statistik",
                "Standardwerte wiederherstellen",
                "Speichern",
                "Abbrechen"
            },
            // 8 pt
            new string[]
            {
                "● Em execução — mantém o PC ativo e online",
                "■ Pausado — proteção de atividade desativada",
                "Vadiagem hoje ",
                "Pausar",
                "Retomar",
                "Mostrar área de trabalho e ocultar (tecla do chefe Ctrl+Alt+B)",
                "Falha ao registrar a tecla do chefe Ctrl+Alt+B (já está em uso?)",
                "Tela falsa do Windows Update em tela cheia (Esc para sair)",
                "Iniciar com o Windows",
                "Configurações…",
                "Sair",
                "Idioma",
                "Automático (sistema)",
                "DisplayAwake — em execução",
                "DisplayAwake — pausado",
                "O DisplayAwake já está em execução (confira o ícone na bandeja).",
                "Windows Update",
                "Processando atualizações",
                "Não desligue o computador",
                "Configurações do DisplayAwake",
                "Intervalo do tremor (s)",
                "Limite de inatividade (s)",
                "Intervalo mínimo entre os movimentos do mouse enquanto ocioso (s)",
                "Só mexe o mouse após esse tempo de inatividade; entrada real cancela",
                "Tecla do chefe Ctrl+Alt+B (mostrar área de trabalho e ocultar)",
                "Tela falsa do Windows Update em tela cheia",
                "Estatísticas de vadiagem",
                "Restaurar padrões",
                "Salvar",
                "Cancelar"
            },
            // 9 ru
            new string[]
            {
                "● Работает — не даёт уснуть и быть «в отъезде»",
                "■ Пауза — защита от сна выключена",
                "Безделье сегодня ",
                "Пауза",
                "Продолжить",
                "Показать рабочий стол и скрыть (клавиша босса Ctrl+Alt+B)",
                "Не удалось зарегистрировать клавишу босса Ctrl+Alt+B (уже занята?)",
                "Фейковый экран обновления Windows на весь экран (Esc — выход)",
                "Запускать с Windows",
                "Настройки…",
                "Выход",
                "Язык",
                "Авто (по системе)",
                "DisplayAwake — работает",
                "DisplayAwake — пауза",
                "DisplayAwake уже запущен (проверьте значок в трее).",
                "Обновление Windows",
                "Обработка обновлений",
                "Не выключайте компьютер",
                "Настройки DisplayAwake",
                "Интервал движения (с)",
                "Порог простоя (с)",
                "Минимальный интервал между движениями мыши при простое (с)",
                "Двигает мышь только после стольких секунд простоя; реальный ввод это отменяет",
                "Клавиша босса Ctrl+Alt+B (показать рабочий стол и скрыть)",
                "Фейковый экран обновления Windows на весь экран",
                "Статистика безделья",
                "Сбросить настройки",
                "Сохранить",
                "Отмена"
            },
            // 10 it
            new string[]
            {
                "● In esecuzione — mantiene il PC attivo e online",
                "■ In pausa — blocco sospensione disattivato",
                "Ozio di oggi ",
                "Pausa",
                "Riprendi",
                "Mostra desktop e nascondi (tasto capo Ctrl+Alt+B)",
                "Impossibile registrare il tasto capo Ctrl+Alt+B (già in uso?)",
                "Finta schermata Windows Update a schermo intero (Esc per uscire)",
                "Avvia con Windows",
                "Impostazioni…",
                "Esci",
                "Lingua",
                "Automatico (sistema)",
                "DisplayAwake — in esecuzione",
                "DisplayAwake — in pausa",
                "DisplayAwake è già in esecuzione (controlla l'icona nella barra di sistema).",
                "Windows Update",
                "Elaborazione aggiornamenti",
                "Non spegnere il computer",
                "Impostazioni di DisplayAwake",
                "Intervallo del movimento (s)",
                "Soglia di inattività (s)",
                "Secondi minimi tra i movimenti del mouse quando inattivo",
                "Muove il mouse solo dopo questo tempo di inattività; l'input reale lo annulla",
                "Tasto capo Ctrl+Alt+B (mostra desktop e nascondi)",
                "Finta schermata Windows Update a schermo intero",
                "Statistiche di ozio",
                "Ripristina predefiniti",
                "Salva",
                "Annulla"
            },
            // 11 nl
            new string[]
            {
                "● Actief — houdt pc wakker en online",
                "■ Gepauzeerd — wakker houden uit",
                "Vandaag geluierd ",
                "Pauzeren",
                "Hervatten",
                "Bureaublad tonen en verbergen (baasknop Ctrl+Alt+B)",
                "Baasknop Ctrl+Alt+B kon niet worden geregistreerd (al in gebruik?)",
                "Nep-Windows Update op volledig scherm (Esc om te sluiten)",
                "Starten met Windows",
                "Instellingen…",
                "Afsluiten",
                "Taal",
                "Automatisch (systeem)",
                "DisplayAwake — actief",
                "DisplayAwake — gepauzeerd",
                "DisplayAwake is al actief (bekijk het pictogram in de systeemlade).",
                "Windows Update",
                "Updates verwerken",
                "Zet de computer niet uit",
                "DisplayAwake-instellingen",
                "Trilinterval (s)",
                "Inactiviteitsdrempel (s)",
                "Minimaal aantal seconden tussen muisbewegingen bij inactiviteit",
                "Beweegt de muis pas na zoveel seconden inactiviteit; echte invoer schort dit op",
                "Baasknop Ctrl+Alt+B (bureaublad tonen en verbergen)",
                "Nep-Windows Update op volledig scherm",
                "Luierstatistieken",
                "Standaardwaarden herstellen",
                "Opslaan",
                "Annuleren"
            },
            // 12 pl
            new string[]
            {
                "● Działa — utrzymuje komputer aktywny i online",
                "■ Wstrzymano — blokada uśpienia wyłączona",
                "Dzisiejsze obijanie się ",
                "Wstrzymaj",
                "Wznów",
                "Pokaż pulpit i ukryj (klawisz szefa Ctrl+Alt+B)",
                "Nie udało się zarejestrować klawisza szefa Ctrl+Alt+B (już w użyciu?)",
                "Fałszywy ekran Windows Update na pełnym ekranie (Esc — wyjście)",
                "Uruchamiaj z Windows",
                "Ustawienia…",
                "Zakończ",
                "Język",
                "Automatycznie (system)",
                "DisplayAwake — działa",
                "DisplayAwake — wstrzymane",
                "DisplayAwake już działa (sprawdź ikonę w zasobniku).",
                "Windows Update",
                "Przetwarzanie aktualizacji",
                "Nie wyłączaj komputera",
                "Ustawienia DisplayAwake",
                "Interwał ruchu (s)",
                "Próg bezczynności (s)",
                "Minimalny odstęp między ruchami myszy podczas bezczynności (s)",
                "Porusza myszą dopiero po tylu sekundach bezczynności; prawdziwe wejście to wstrzymuje",
                "Klawisz szefa Ctrl+Alt+B (pokaż pulpit i ukryj)",
                "Fałszywy ekran Windows Update na pełnym ekranie",
                "Statystyka obijania się",
                "Przywróć domyślne",
                "Zapisz",
                "Anuluj"
            },
            // 13 tr
            new string[]
            {
                "● Çalışıyor — uykuyu engeller, çevrimiçi tutar",
                "■ Duraklatıldı — uyanık tutma kapalı",
                "Bugün kaytarılan süre ",
                "Duraklat",
                "Devam et",
                "Masaüstünü göster ve gizle (patron tuşu Ctrl+Alt+B)",
                "Patron tuşu Ctrl+Alt+B kaydedilemedi (kullanımda olabilir?)",
                "Sahte Windows Update tam ekran (çıkmak için Esc)",
                "Windows ile başlat",
                "Ayarlar…",
                "Çıkış",
                "Dil",
                "Otomatik (sistem)",
                "DisplayAwake — çalışıyor",
                "DisplayAwake — duraklatıldı",
                "DisplayAwake zaten çalışıyor (sistem tepsisi simgesine bakın).",
                "Windows Update",
                "Güncellemeler işleniyor",
                "Bilgisayarı kapatmayın",
                "DisplayAwake Ayarları",
                "Sallama aralığı (sn)",
                "Boşta kalma eşiği (sn)",
                "Boştayken fare hareketleri arasındaki en kısa süre (sn)",
                "Yalnızca bu kadar saniye boşta kaldıktan sonra fareyi oynatır; gerçek giriş bunu iptal eder",
                "Patron tuşu Ctrl+Alt+B (masaüstünü göster ve gizle)",
                "Sahte Windows Update tam ekran",
                "Kaytarma süresi istatistiği",
                "Varsayılanlara dön",
                "Kaydet",
                "İptal"
            }
        };

        public static int Count { get { return Codes.Length; } }
        public static string Setting = "auto";
        public static int Current = 0;

        public static void Apply(string setting)
        {
            string s = (setting == null) ? "auto" : setting.Trim();
            if (s.Length == 0 || s.Equals("auto", StringComparison.OrdinalIgnoreCase))
            {
                Setting = "auto";
                Current = Detect(CultureInfo.CurrentUICulture);
                return;
            }
            int idx = FindIndex(s);
            if (idx < 0)
            {
                Setting = "auto";
                Current = Detect(CultureInfo.CurrentUICulture);
                return;
            }
            Setting = Codes[idx];
            Current = idx;
        }

        public static string NormalizeSetting(string raw)
        {
            string s = (raw == null) ? "auto" : raw.Trim();
            if (s.Length == 0 || s.Equals("auto", StringComparison.OrdinalIgnoreCase)) return "auto";
            int idx = FindIndex(s);
            return idx >= 0 ? Codes[idx] : "auto";
        }

        static int FindIndex(string name)
        {
            string l = name.Trim().ToLowerInvariant();
            if (l.Length == 0) return -1;
            if (l.StartsWith("zh"))
            {
                if (l.Contains("tw") || l.Contains("hk") || l.Contains("mo") || l.Contains("hant")) return 2;
                return 1;
            }
            for (int i = 0; i < Codes.Length; i++)
            {
                if (Codes[i].ToLowerInvariant() == l) return i;
            }
            string prefix = l.Split('-')[0];
            for (int i = 0; i < Codes.Length; i++)
            {
                if (Codes[i].IndexOf('-') < 0 && Codes[i].ToLowerInvariant() == prefix) return i;
            }
            return -1;
        }

        static int Detect(CultureInfo ci)
        {
            string n = ci.Name.ToLowerInvariant();
            if (n.StartsWith("zh"))
            {
                if (n.Contains("tw") || n.Contains("hk") || n.Contains("mo") || n.Contains("hant")) return 2;
                return 1;
            }
            if (n.StartsWith("ja")) return 3;
            if (n.StartsWith("ko")) return 4;
            if (n.StartsWith("es")) return 5;
            if (n.StartsWith("fr")) return 6;
            if (n.StartsWith("de")) return 7;
            if (n.StartsWith("pt")) return 8;
            if (n.StartsWith("ru")) return 9;
            if (n.StartsWith("it")) return 10;
            if (n.StartsWith("nl")) return 11;
            if (n.StartsWith("pl")) return 12;
            if (n.StartsWith("tr")) return 13;
            return 0;
        }

        public static string T(Str key)
        {
            string[] pack = Packs[Current];
            string v = pack[(int)key];
            if (v == null || v.Length == 0) v = Packs[0][(int)key];
            return v;
        }

        public static bool Validate(out string error)
        {
            error = "";
            int n = Enum.GetValues(typeof(Str)).Length;
            if (Packs.Length != Codes.Length || NativeNames.Length != Codes.Length)
            {
                error = "language meta arrays length mismatch";
                return false;
            }
            for (int p = 0; p < Packs.Length; p++)
            {
                if (Packs[p].Length != n)
                {
                    error = Codes[p] + ": " + Packs[p].Length + " strings (expected " + n + ")";
                    return false;
                }
                for (int i = 0; i < n; i++)
                {
                    if (string.IsNullOrEmpty(Packs[p][i]))
                    {
                        error = Codes[p] + ": empty " + ((Str)i).ToString();
                        return false;
                    }
                }
            }
            return true;
        }
    }

    static class Native
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT { public int dx; public int dy; public uint mouseData; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT { public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
        [StructLayout(LayoutKind.Sequential)]
        public struct HARDWAREINPUT { public uint uMsg; public ushort wParamL; public ushort wParamH; }
        [StructLayout(LayoutKind.Explicit)]
        public struct INPUTUNION
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT { public uint type; public INPUTUNION U; }

        [DllImport("user32.dll")]
        public static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
        [DllImport("user32.dll")]
        public static extern bool DestroyIcon(IntPtr hIcon);
        [DllImport("kernel32.dll")]
        public static extern uint SetThreadExecutionState(uint esFlags);

        public const uint ES_CONTINUOUS = 0x80000000;
        public const uint ES_SYSTEM_REQUIRED = 0x00000001;
        public const uint ES_DISPLAY_REQUIRED = 0x00000002;
        public const uint MOUSEEVENTF_MOVE = 0x0001;
        public const byte VK_LWIN = 0x5B;
        public const byte VK_D = 0x44;
        public const uint KEYEVENTF_KEYUP = 0x0002;

        public static uint GetIdleMilliseconds()
        {
            LASTINPUTINFO lii = new LASTINPUTINFO();
            lii.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            if (!GetLastInputInfo(ref lii)) return 0;
            return unchecked((uint)Environment.TickCount - lii.dwTime);
        }

        public static void JiggleMouse()
        {
            INPUT[] a = new INPUT[1];
            a[0].type = 0;
            a[0].U.mi.dx = 1;
            a[0].U.mi.dy = 0;
            a[0].U.mi.dwFlags = MOUSEEVENTF_MOVE;
            SendInput(1, a, Marshal.SizeOf(typeof(INPUT)));
            INPUT[] b = new INPUT[1];
            b[0].type = 0;
            b[0].U.mi.dx = -1;
            b[0].U.mi.dy = 0;
            b[0].U.mi.dwFlags = MOUSEEVENTF_MOVE;
            SendInput(1, b, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void ShowDesktop()
        {
            keybd_event(VK_LWIN, 0, 0, UIntPtr.Zero);
            keybd_event(VK_D, 0, 0, UIntPtr.Zero);
            keybd_event(VK_D, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_LWIN, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }
    }

    class Config
    {
        public int JiggleIntervalSec = 45;
        public int IdleThresholdSec = 25;
        public bool EnableBossKey = true;
        public bool EnableFakeUpdate = true;
        public bool EnableStats = true;
        public string Language = "auto";

        public static string DataDir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DisplayAwake"); }
        }
        public static string IniPath { get { return Path.Combine(DataDir, "config.ini"); } }

        public static string Render(Config c)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("# DisplayAwake 配置 config（用托盘「设置」窗口修改，保存即时生效 / edit via tray Settings; applies instantly）\r\n");
            sb.Append("# 空闲时多久抖一次鼠标（秒） / jiggle interval when idle (sec)\r\n");
            sb.Append("jiggle_interval_sec=").Append(c.JiggleIntervalSec).Append("\r\n");
            sb.Append("# 空闲超过多少秒才触发（期间有真实操作则不打扰） / idle threshold before jiggling (sec)\r\n");
            sb.Append("idle_threshold_sec=").Append(c.IdleThresholdSec).Append("\r\n");
            sb.Append("# 模块开关 module switches: 1=on 0=off\r\n");
            sb.Append("enable_boss_key=").Append(c.EnableBossKey ? 1 : 0).Append("\r\n");
            sb.Append("enable_fake_update=").Append(c.EnableFakeUpdate ? 1 : 0).Append("\r\n");
            sb.Append("enable_stats=").Append(c.EnableStats ? 1 : 0).Append("\r\n");
            sb.Append("# 界面语言 UI language: auto / en / zh / zh-TW / ja / ko / es / fr / de / pt / ru / it / nl / pl / tr\r\n");
            sb.Append("language=").Append(c.Language).Append("\r\n");
            return sb.ToString();
        }

        public static void Save(Config c)
        {
            try
            {
                if (!Directory.Exists(DataDir)) Directory.CreateDirectory(DataDir);
                File.WriteAllText(IniPath, Render(c), Encoding.UTF8);
            }
            catch { }
        }

        public static Config Load()
        {
            Config c = new Config();
            try
            {
                if (!Directory.Exists(DataDir)) Directory.CreateDirectory(DataDir);
                if (!File.Exists(IniPath))
                {
                    File.WriteAllText(IniPath, Render(c), Encoding.UTF8);
                }
                if (File.Exists(IniPath))
                {
                    string[] lines = File.ReadAllLines(IniPath);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i].Trim();
                        if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;
                        string k = line.Substring(0, eq).Trim().ToLowerInvariant();
                        string v = line.Substring(eq + 1).Trim();
                        if (k == "jiggle_interval_sec")
                        {
                            int n;
                            if (int.TryParse(v, out n)) c.JiggleIntervalSec = Math.Max(5, Math.Min(3600, n));
                        }
                        else if (k == "idle_threshold_sec")
                        {
                            int n;
                            if (int.TryParse(v, out n)) c.IdleThresholdSec = Math.Max(2, Math.Min(1800, n));
                        }
                        else if (k == "enable_boss_key") c.EnableBossKey = ParseBool(v);
                        else if (k == "enable_fake_update") c.EnableFakeUpdate = ParseBool(v);
                        else if (k == "enable_stats") c.EnableStats = ParseBool(v);
                        else if (k == "language") c.Language = Loc.NormalizeSetting(v);
                    }
                }
            }
            catch { }
            return c;
        }

        public static void SaveLanguage(string value)
        {
            try
            {
                string[] lines = File.Exists(IniPath) ? File.ReadAllLines(IniPath) : new string[0];
                bool found = false;
                for (int i = 0; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    int eq = t.IndexOf('=');
                    if (eq > 0 && t.Substring(0, eq).Trim().ToLowerInvariant() == "language")
                    {
                        lines[i] = "language=" + value;
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    string[] more = new string[lines.Length + 1];
                    Array.Copy(lines, more, lines.Length);
                    more[lines.Length] = "language=" + value;
                    lines = more;
                }
                File.WriteAllLines(IniPath, lines, Encoding.UTF8);
            }
            catch { }
        }

        static bool ParseBool(string v)
        {
            v = v.ToLowerInvariant();
            return v == "1" || v == "true" || v == "yes" || v == "on";
        }
    }

    class HotkeyWindow : Form
    {
        public const int HOTKEY_ID = 0x4D41;
        public event EventHandler HotkeyPressed;
        public bool Registered;

        public HotkeyWindow()
        {
            ShowInTaskbar = false;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(-10000, -10000);
            Size = new Size(1, 1);
        }

        public bool TryRegister(uint mods, uint vk)
        {
            Registered = Native.RegisterHotKey(this.Handle, HOTKEY_ID, mods, vk);
            return Registered;
        }

        public void Unregister()
        {
            if (Registered)
            {
                Native.UnregisterHotKey(this.Handle, HOTKEY_ID);
                Registered = false;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312 && m.WParam.ToInt32() == HOTKEY_ID)
            {
                EventHandler h = HotkeyPressed;
                if (h != null) h(this, EventArgs.Empty);
                return;
            }
            base.WndProc(ref m);
        }
    }

    class FakeUpdateForm : Form
    {
        Timer animTimer;
        Random rnd = new Random();
        int percent;
        int dots;
        int tickCount;

        public FakeUpdateForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = Screen.PrimaryScreen.Bounds;
            BackColor = Color.Black;
            TopMost = true;
            ShowInTaskbar = false;
            KeyPreview = true;
            DoubleBuffered = true;
            percent = rnd.Next(28, 71);
            animTimer = new Timer();
            animTimer.Interval = 1000;
            animTimer.Tick += delegate
            {
                tickCount++;
                dots = (dots + 1) % 4;
                if (tickCount % 16 == 0 && percent < 99) percent++;
                Invalidate();
            };
        }

        public void ShowFake()
        {
            Bounds = Screen.PrimaryScreen.Bounds;
            Show();
            Activate();
            BringToFront();
            animTimer.Start();
            Invalidate();
        }

        public void HideFake()
        {
            animTimer.Stop();
            if (Visible) Hide();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                HideFake();
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            int w = ClientSize.Width, h = ClientSize.Height;

            using (Font fTitle = new Font("Segoe UI", (float)(h * 0.026), FontStyle.Regular, GraphicsUnit.Pixel))
            using (Font fBig = new Font("Segoe UI Light", (float)(h * 0.21), FontStyle.Regular, GraphicsUnit.Pixel))
            using (Font fSub = new Font("Segoe UI", (float)(h * 0.029), FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush white = new SolidBrush(Color.White))
            using (SolidBrush dim = new SolidBrush(Color.FromArgb(212, 212, 212)))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                string title = Loc.T(Str.FakeTitle);
                string big = percent.ToString() + "%";
                string dotStr = new string('.', dots);
                string sub = Loc.T(Str.FakeWorking) + dotStr + "  " + Loc.T(Str.FakeDontTurnOff);

                g.DrawString(title, fTitle, dim, new RectangleF(0, h * 0.055f, w, h * 0.06f), sf);
                g.DrawString(big, fBig, white, new RectangleF(0, h * 0.28f, w, h * 0.36f), sf);
                g.DrawString(sub, fSub, dim, new RectangleF(0, h * 0.70f, w, h * 0.06f), sf);
            }
        }
    }

    class SettingsForm : Form
    {
        NumericUpDown numInterval, numThreshold;
        CheckBox chkBoss, chkFake, chkStats;
        ComboBox cmbLang;
        Button btnSave, btnCancel, btnReset;
        ToolTip tip;
        public Config Result;

        public SettingsForm(Config cur)
        {
            Text = Loc.T(Str.SettingsTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = true;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(460, 292);
            Font = new Font("Segoe UI", 9F);
            AutoScaleMode = AutoScaleMode.Font;

            int lx = 18, cx = 220;

            Label l1 = new Label();
            l1.Text = Loc.T(Str.JiggleInterval);
            l1.AutoSize = true;
            l1.Location = new Point(lx, 24);
            Controls.Add(l1);

            numInterval = new NumericUpDown();
            numInterval.Minimum = 5;
            numInterval.Maximum = 3600;
            numInterval.Value = Math.Max(5, Math.Min(3600, cur.JiggleIntervalSec));
            numInterval.Location = new Point(cx, 20);
            numInterval.Size = new Size(90, 24);
            Controls.Add(numInterval);

            Label l2 = new Label();
            l2.Text = Loc.T(Str.IdleThreshold);
            l2.AutoSize = true;
            l2.Location = new Point(lx, 62);
            Controls.Add(l2);

            numThreshold = new NumericUpDown();
            numThreshold.Minimum = 2;
            numThreshold.Maximum = 1800;
            numThreshold.Value = Math.Max(2, Math.Min(1800, cur.IdleThresholdSec));
            numThreshold.Location = new Point(cx, 58);
            numThreshold.Size = new Size(90, 24);
            Controls.Add(numThreshold);

            tip = new ToolTip();
            tip.SetToolTip(numInterval, Loc.T(Str.TipInterval));
            tip.SetToolTip(numThreshold, Loc.T(Str.TipThreshold));

            chkBoss = new CheckBox();
            chkBoss.Text = Loc.T(Str.BossKeyDialog);
            chkBoss.AutoSize = true;
            chkBoss.Checked = cur.EnableBossKey;
            chkBoss.Location = new Point(lx, 100);
            Controls.Add(chkBoss);

            chkFake = new CheckBox();
            chkFake.Text = Loc.T(Str.FakeUpdateDialog);
            chkFake.AutoSize = true;
            chkFake.Checked = cur.EnableFakeUpdate;
            chkFake.Location = new Point(lx, 130);
            Controls.Add(chkFake);

            chkStats = new CheckBox();
            chkStats.Text = Loc.T(Str.StatsDialog);
            chkStats.AutoSize = true;
            chkStats.Checked = cur.EnableStats;
            chkStats.Location = new Point(lx, 160);
            Controls.Add(chkStats);

            Label l3 = new Label();
            l3.Text = Loc.T(Str.Language);
            l3.AutoSize = true;
            l3.Location = new Point(lx, 200);
            Controls.Add(l3);

            cmbLang = new ComboBox();
            cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLang.Items.Add(Loc.T(Str.AutoSystem));
            for (int i = 0; i < Loc.Count; i++) cmbLang.Items.Add(Loc.NativeNames[i]);
            cmbLang.Location = new Point(cx, 196);
            cmbLang.Size = new Size(155, 24);
            int li = 0;
            for (int i = 0; i < Loc.Count; i++)
            {
                if (Loc.Codes[i] == cur.Language) { li = i + 1; break; }
            }
            cmbLang.SelectedIndex = li;
            Controls.Add(cmbLang);

            btnReset = new Button();
            btnReset.Text = Loc.T(Str.ResetDefaults);
            btnReset.Location = new Point(lx, 242);
            btnReset.Size = new Size(130, 30);
            btnReset.Click += delegate { ApplyDefaults(); };
            Controls.Add(btnReset);

            btnSave = new Button();
            btnSave.Text = Loc.T(Str.Save);
            btnSave.Location = new Point(262, 242);
            btnSave.Size = new Size(84, 30);
            btnSave.Click += delegate { SaveAndClose(); };
            Controls.Add(btnSave);

            btnCancel = new Button();
            btnCancel.Text = Loc.T(Str.Cancel);
            btnCancel.Location = new Point(356, 242);
            btnCancel.Size = new Size(84, 30);
            btnCancel.DialogResult = DialogResult.Cancel;
            Controls.Add(btnCancel);

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        void ApplyDefaults()
        {
            Config d = new Config();
            numInterval.Value = d.JiggleIntervalSec;
            numThreshold.Value = d.IdleThresholdSec;
            chkBoss.Checked = d.EnableBossKey;
            chkFake.Checked = d.EnableFakeUpdate;
            chkStats.Checked = d.EnableStats;
            cmbLang.SelectedIndex = 0;
        }

        void SaveAndClose()
        {
            Config r = new Config();
            r.JiggleIntervalSec = (int)numInterval.Value;
            r.IdleThresholdSec = (int)numThreshold.Value;
            r.EnableBossKey = chkBoss.Checked;
            r.EnableFakeUpdate = chkFake.Checked;
            r.EnableStats = chkStats.Checked;
            r.Language = cmbLang.SelectedIndex <= 0 ? "auto" : Loc.Codes[cmbLang.SelectedIndex - 1];
            Result = r;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    class TrayApp : ApplicationContext
    {
        const string RUN_KEY = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string RUN_NAME = "DisplayAwake";

        Config cfg;
        NotifyIcon tray;
        ContextMenuStrip menu;
        ToolStripMenuItem statusItem, statItem, toggleItem, bossItem, fakeItem, autoItem, configItem, exitItem;
        ToolStripMenuItem langItem, langAuto;
        ToolStripMenuItem[] langItems;
        HotkeyWindow hotwin;
        FakeUpdateForm fake;
        Timer timer;
        Icon iconActive, iconPaused;

        bool active = true;
        bool bossed = false;
        bool hotkeyOk = false;
        uint hotkeyMods = 2u | 1u; // MOD_CONTROL | MOD_ALT
        uint hotkeyVk = 0x42;      // B

        DateTime lastJiggle;
        bool away = false;
        int statsSeconds = 0;
        string statsDate = "";
        int saveCounter = 0;
        string lastStatusText = "";
        string lastStatText = "";

        public TrayApp()
        {
            cfg = Config.Load();
            Loc.Apply(cfg.Language);
            iconActive = MakeIcon(Color.FromArgb(46, 160, 67));
            iconPaused = MakeIcon(Color.FromArgb(140, 146, 156));

            menu = new ContextMenuStrip();
            statusItem = new ToolStripMenuItem(Loc.T(Str.StatusRunning));
            statusItem.Enabled = false;
            statItem = new ToolStripMenuItem(Loc.T(Str.StatToday) + "00:00:00");
            statItem.Enabled = false;
            toggleItem = new ToolStripMenuItem(Loc.T(Str.Pause));
            toggleItem.Click += delegate { ToggleActive(); };
            bossItem = new ToolStripMenuItem(Loc.T(Str.BossKey));
            bossItem.Click += delegate { BossToggle(); };
            fakeItem = new ToolStripMenuItem(Loc.T(Str.FakeUpdateItem));
            fakeItem.Click += delegate { ShowFake(); };
            autoItem = new ToolStripMenuItem(Loc.T(Str.AutoStart));
            autoItem.Click += delegate { ToggleAutostart(); };
            configItem = new ToolStripMenuItem(Loc.T(Str.Settings));
            configItem.Click += delegate { OpenSettings(); };

            langItem = new ToolStripMenuItem();
            langAuto = new ToolStripMenuItem();
            langAuto.Click += delegate { SetLanguage("auto"); };
            langItem.DropDownItems.Add(langAuto);
            langItem.DropDownItems.Add(new ToolStripSeparator());
            langItems = new ToolStripMenuItem[Loc.Count];
            for (int i = 0; i < Loc.Count; i++)
            {
                int idx = i;
                ToolStripMenuItem mi = new ToolStripMenuItem(Loc.NativeNames[i]);
                mi.Click += delegate { SetLanguage(Loc.Codes[idx]); };
                langItems[i] = mi;
                langItem.DropDownItems.Add(mi);
            }

            exitItem = new ToolStripMenuItem(Loc.T(Str.Exit));
            exitItem.Click += delegate { ExitApp(); };

            menu.Items.Add(statusItem);
            menu.Items.Add(statItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(toggleItem);
            menu.Items.Add(bossItem);
            menu.Items.Add(fakeItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(autoItem);
            menu.Items.Add(langItem);
            menu.Items.Add(configItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(exitItem);

            tray = new NotifyIcon();
            tray.ContextMenuStrip = menu;
            tray.Icon = iconActive;
            tray.Text = "DisplayAwake";
            tray.Visible = true;
            tray.DoubleClick += delegate { ToggleActive(); };

            statItem.Visible = cfg.EnableStats;
            bossItem.Visible = cfg.EnableBossKey;
            fakeItem.Visible = cfg.EnableFakeUpdate;
            SetupHotkey();

            if (cfg.EnableStats) LoadStats();

            lastJiggle = DateTime.Now;
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += delegate { OnTick(); };
            timer.Start();

            autoItem.Checked = IsAutoStart();
            ApplyLanguage();
            ApplyExecution(true);
        }

        static Icon MakeIcon(Color color)
        {
            Bitmap bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (SolidBrush br = new SolidBrush(color)) g.FillEllipse(br, 4, 4, 24, 24);
                using (SolidBrush br2 = new SolidBrush(Color.White)) g.FillEllipse(br2, 13, 13, 6, 6);
            }
            IntPtr h = bmp.GetHicon();
            Icon result = (Icon)Icon.FromHandle(h).Clone();
            Native.DestroyIcon(h);
            bmp.Dispose();
            return result;
        }

        bool IsSuspended() { return (!active) || bossed; }

        void ApplyExecution(bool enable)
        {
            if (enable)
                Native.SetThreadExecutionState(Native.ES_CONTINUOUS | Native.ES_SYSTEM_REQUIRED | Native.ES_DISPLAY_REQUIRED);
            else
                Native.SetThreadExecutionState(Native.ES_CONTINUOUS);
        }

        void OnTick()
        {
            uint idleMs = Native.GetIdleMilliseconds();
            double thresholdMs = cfg.IdleThresholdSec * 1000.0;
            DateTime now = DateTime.Now;

            if (!IsSuspended())
            {
                double sinceJiggleMs = (now - lastJiggle).TotalMilliseconds;
                if (idleMs < thresholdMs && idleMs < sinceJiggleMs - 1500.0)
                {
                    // Idle time shorter than time since last jiggle => real keyboard/mouse input happened
                    away = false;
                }
                else if (idleMs >= thresholdMs)
                {
                    away = true;
                    if (sinceJiggleMs >= cfg.JiggleIntervalSec * 1000.0)
                    {
                        Native.JiggleMouse();
                        lastJiggle = DateTime.Now;
                    }
                }

                if (cfg.EnableStats && away) TickStats(now);
            }

            UpdateUi(false);
        }

        void ToggleActive()
        {
            active = !active;
            away = false;
            ApplyExecution(!IsSuspended());
            UpdateUi(true);
        }

        void BossToggle()
        {
            if (!bossed)
            {
                if (fake != null && fake.Visible) fake.HideFake();
                bossed = true;
                away = false;
                Native.ShowDesktop();
                tray.Visible = false;
                ApplyExecution(false);
            }
            else
            {
                bossed = false;
                tray.Visible = true;
                ApplyExecution(!IsSuspended());
            }
            UpdateUi(true);
        }

        void ShowFake()
        {
            if (fake == null) fake = new FakeUpdateForm();
            fake.ShowFake();
        }

        void LoadStats()
        {
            try
            {
                statsDate = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                string p = Path.Combine(Config.DataDir, "stats.txt");
                if (File.Exists(p))
                {
                    string[] parts = File.ReadAllText(p).Trim().Split('|');
                    if (parts.Length == 2 && parts[0] == statsDate)
                    {
                        int n;
                        if (int.TryParse(parts[1], out n) && n >= 0) statsSeconds = n;
                    }
                }
            }
            catch { }
        }

        void TickStats(DateTime now)
        {
            string today = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (today != statsDate)
            {
                statsDate = today;
                statsSeconds = 0;
            }
            statsSeconds++;
            saveCounter++;
            if (saveCounter >= 60)
            {
                saveCounter = 0;
                SaveStats();
            }
        }

        void SaveStats()
        {
            try
            {
                if (!Directory.Exists(Config.DataDir)) Directory.CreateDirectory(Config.DataDir);
                string p = Path.Combine(Config.DataDir, "stats.txt");
                string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                int val = (today == statsDate) ? statsSeconds : 0;
                File.WriteAllText(p, today + "|" + val);
            }
            catch { }
        }

        static string FormatHM(int totalSec)
        {
            int hh = totalSec / 3600;
            int mm = (totalSec % 3600) / 60;
            int ss = totalSec % 60;
            return string.Format("{0:00}:{1:00}:{2:00}", hh, mm, ss);
        }

        void UpdateUi(bool force)
        {
            string st = IsSuspended() ? Loc.T(Str.StatusPaused) : Loc.T(Str.StatusRunning);
            if (force || st != lastStatusText)
            {
                statusItem.Text = st;
                toggleItem.Text = active ? Loc.T(Str.Pause) : Loc.T(Str.Resume);
                lastStatusText = st;
            }
            if (cfg.EnableStats)
            {
                string tt = Loc.T(Str.StatToday) + FormatHM(statsSeconds);
                if (force || tt != lastStatText)
                {
                    statItem.Text = tt;
                    lastStatText = tt;
                }
            }
            string tip = active ? Loc.T(Str.TrayRunning) : Loc.T(Str.TrayPaused);
            if (tray.Text != tip) tray.Text = tip;
            Icon want = active ? iconActive : iconPaused;
            if (!Object.ReferenceEquals(tray.Icon, want)) tray.Icon = want;
        }

        void ApplyLanguage()
        {
            bossItem.Text = hotkeyOk ? Loc.T(Str.BossKey) : Loc.T(Str.BossKeyFailed);
            fakeItem.Text = Loc.T(Str.FakeUpdateItem);
            autoItem.Text = Loc.T(Str.AutoStart);
            configItem.Text = Loc.T(Str.Settings);
            exitItem.Text = Loc.T(Str.Exit);
            langItem.Text = Loc.T(Str.Language);
            langAuto.Text = Loc.T(Str.AutoSystem);
            langAuto.Checked = Loc.Setting == "auto";
            for (int i = 0; i < Loc.Count; i++) langItems[i].Checked = (Loc.Setting == Loc.Codes[i]);
            lastStatusText = "";
            lastStatText = "";
            UpdateUi(true);
            if (fake != null && fake.Visible) fake.Invalidate();
        }

        void SetLanguage(string setting)
        {
            Loc.Apply(setting);
            cfg.Language = Loc.Setting;
            Config.SaveLanguage(Loc.Setting);
            ApplyLanguage();
        }

        void SetupHotkey()
        {
            if (hotwin != null) hotwin.Unregister();
            hotkeyOk = false;
            if (cfg.EnableBossKey)
            {
                if (hotwin == null)
                {
                    hotwin = new HotkeyWindow();
                    hotwin.HotkeyPressed += delegate { BossToggle(); };
                }
                hotkeyOk = hotwin.TryRegister(hotkeyMods, hotkeyVk);
                bossItem.Enabled = hotkeyOk;
            }
            else
            {
                bossItem.Enabled = true;
            }
        }

        void OpenSettings()
        {
            using (SettingsForm f = new SettingsForm(cfg))
            {
                if (f.ShowDialog() == DialogResult.OK && f.Result != null)
                {
                    Config.Save(f.Result);
                    ApplyNewConfig(f.Result);
                }
            }
        }

        void ApplyNewConfig(Config nc)
        {
            bool oldStats = cfg.EnableStats;
            cfg = nc;
            Loc.Apply(cfg.Language);
            statItem.Visible = cfg.EnableStats;
            bossItem.Visible = cfg.EnableBossKey;
            fakeItem.Visible = cfg.EnableFakeUpdate;
            if (!cfg.EnableFakeUpdate && fake != null && fake.Visible) fake.HideFake();
            SetupHotkey();
            if (cfg.EnableStats && !oldStats) LoadStats();
            if (!cfg.EnableStats && oldStats) SaveStats();
            ApplyLanguage();
        }

        bool IsAutoStart()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RUN_KEY, false))
                {
                    if (k == null) return false;
                    return k.GetValue(RUN_NAME) != null;
                }
            }
            catch { return false; }
        }

        void ToggleAutostart()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RUN_KEY, true))
                {
                    if (k != null)
                    {
                        if (IsAutoStart()) k.DeleteValue(RUN_NAME, false);
                        else k.SetValue(RUN_NAME, "\"" + Application.ExecutablePath + "\"");
                    }
                }
            }
            catch { }
            autoItem.Checked = IsAutoStart();
        }

        void ExitApp()
        {
            timer.Stop();
            if (cfg.EnableStats) SaveStats();
            if (hotwin != null)
            {
                hotwin.Unregister();
                hotwin.Dispose();
            }
            if (fake != null)
            {
                fake.HideFake();
                fake.Dispose();
            }
            ApplyExecution(false);
            tray.Visible = false;
            tray.Dispose();
            ExitThread();
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            bool created;
            using (System.Threading.Mutex mutex = new System.Threading.Mutex(true, "Local\\DisplayAwake_9F3C", out created))
            {
                if (!created)
                {
                    Config pre = Config.Load();
                    Loc.Apply(pre.Language);
                    MessageBox.Show(
                        Loc.T(Str.AlreadyRunning),
                        "DisplayAwake", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayApp());
            }
        }
    }
}
