using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Windows.ApplicationModel.Resources;
using Windows.Globalization;
using Windows.Storage;

namespace XTwitterDownload.Services
{
    public class LocalizationService : ILocalizationService, INotifyPropertyChanged
    {
        private static LocalizationService? _instance;
        public static LocalizationService Instance => _instance ??= new LocalizationService();

        private const string LanguageSettingKey = "AppLanguage";
        private string _currentLanguage = "zh-CN";
        public string CurrentLanguage
        {
            get => _currentLanguage;
            private set
            {
                if (_currentLanguage != value)
                {
                    _currentLanguage = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? LanguageChanged;

        private LocalizationService()
        {
            LoadSavedLanguage();
        }

        private readonly Dictionary<string, Dictionary<string, string>> _translations = new()
        {
            ["zh-CN"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "社交媒体视频下载",
                ["HomePage_URLLabel"] = "粘贴帖子链接",
                ["HomePage_ParseButton"] = "解析",
                ["HomePage_PostDetailLabel"] = "帖子详情",
                ["HomePage_DownloadButton"] = "下载",
                ["HomePage_LoginButton"] = "登录",
                ["HomePage_LoginButton_LoggedIn"] = "已登录",
                ["HomePage_LogoutButton"] = "退出登录",
                ["HomePage_Loading"] = "正在加载页面...",
                ["HomePage_Parsing"] = "解析中...",
                ["HomePage_Extracting"] = "正在提取内容...",
                ["HomePage_DiscoveredVideos"] = "发现 {0} 个视频",
                ["HomePage_DiscoveredImages"] = "发现 {0} 张图片",
                ["HomePage_DiscoveredBoth"] = "发现 {0} 个视频, {1} 张图片",
                ["HomePage_DownloadAdded"] = "下载任务已添加到列表",
                ["Status_Pending"] = "等待中",
                ["Status_Downloading"] = "下载中",
                ["Status_Completed"] = "已完成",
                ["Status_Failed"] = "失败",
                ["Status_Cancelled"] = "已取消",
                ["HistoryPage_Title"] = "下载历史",
                ["HistoryPage_EmptyText"] = "暂无下载记录",
                ["SettingsPage_Title"] = "设置",
                ["SettingsPage_LanguageLabel"] = "语言",
                ["SettingsPage_DownloadPathLabel"] = "下载路径",
                ["SettingsPage_BrowseButton"] = "浏览",
                ["SettingsPage_ThemeLabel"] = "主题",
                ["SettingsPage_ThemeAuto"] = "跟随系统",
                ["SettingsPage_ThemeLight"] = "浅色模式",
                ["SettingsPage_ThemeDark"] = "深色模式",
                ["SettingsPage_TipsLabel"] = "温馨提示",
                ["SettingsPage_Tip1"] = "• 视频下载需要登录账号，未登录用户仅能下载公开媒体",
                ["SettingsPage_Tip2"] = "• 支持下载社交媒体上的视频和图片内容",
                ["SettingsPage_Tip3"] = "• 下载路径可在下载时自定义选择",
                ["SettingsPage_Tip4"] = "• 如遇下载失败，可尝试重新登录账号",
                ["AboutPage_Title"] = "关于",
                ["AboutPage_Description"] = "安全、美观地下载社交媒体平台的视频与图片内容",
                ["AboutPage_Version"] = "版本",
                ["DownloadListPage_Title"] = "下载列表",
                ["DownloadListPage_EmptyText"] = "暂无下载任务",
                ["Nav_Home"] = "主页",
                ["Nav_DownloadList"] = "下载列表",
                ["Nav_History"] = "下载历史",
                ["Nav_Settings"] = "设置",
                ["Nav_About"] = "关于",
            },
            ["en-US"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "Social Media Video Download",
                ["HomePage_URLLabel"] = "Paste post link",
                ["HomePage_ParseButton"] = "Parse",
                ["HomePage_PostDetailLabel"] = "Post Details",
                ["HomePage_DownloadButton"] = "Download",
                ["HomePage_LoginButton"] = "Login",
                ["HomePage_LoginButton_LoggedIn"] = "Logged In",
                ["HomePage_LogoutButton"] = "Logout",
                ["HomePage_Loading"] = "Loading page...",
                ["HomePage_Parsing"] = "Parsing...",
                ["HomePage_Extracting"] = "Extracting content...",
                ["HomePage_DiscoveredVideos"] = "Found {0} video(s)",
                ["HomePage_DiscoveredImages"] = "Found {0} image(s)",
                ["HomePage_DiscoveredBoth"] = "Found {0} video(s), {1} image(s)",
                ["HomePage_DownloadAdded"] = "Download task added to list",
                ["Status_Pending"] = "Pending",
                ["Status_Downloading"] = "Downloading",
                ["Status_Completed"] = "Completed",
                ["Status_Failed"] = "Failed",
                ["Status_Cancelled"] = "Cancelled",
                ["HistoryPage_Title"] = "Download History",
                ["HistoryPage_EmptyText"] = "No download records",
                ["SettingsPage_Title"] = "Settings",
                ["SettingsPage_LanguageLabel"] = "Language",
                ["SettingsPage_DownloadPathLabel"] = "Download Path",
                ["SettingsPage_BrowseButton"] = "Browse",
                ["SettingsPage_ThemeLabel"] = "Theme",
                ["SettingsPage_ThemeAuto"] = "Follow System",
                ["SettingsPage_ThemeLight"] = "Light Mode",
                ["SettingsPage_ThemeDark"] = "Dark Mode",
                ["SettingsPage_TipsLabel"] = "Tips",
                ["SettingsPage_Tip1"] = "• Video download requires login, unregistered users can only download public media",
                ["SettingsPage_Tip2"] = "• Support downloading videos and images from social media platforms",
                ["SettingsPage_Tip3"] = "• Download path can be customized during download",
                ["SettingsPage_Tip4"] = "• If download fails, try logging in again",
                ["AboutPage_Title"] = "About",
                ["AboutPage_Description"] = "Safely and beautifully download videos and images from social media platforms",
                ["AboutPage_Version"] = "Version",
                ["DownloadListPage_Title"] = "Download List",
                ["DownloadListPage_EmptyText"] = "No download tasks",
                ["Nav_Home"] = "Home",
                ["Nav_DownloadList"] = "Download List",
                ["Nav_History"] = "History",
                ["Nav_Settings"] = "Settings",
                ["Nav_About"] = "About",
            },
            ["zh-TW"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "社交媒體影片下載",
                ["HomePage_URLLabel"] = "貼上貼文連結",
                ["HomePage_ParseButton"] = "解析",
                ["HomePage_PostDetailLabel"] = "貼文詳情",
                ["HomePage_DownloadButton"] = "下載",
                ["HomePage_LoginButton"] = "登入",
                ["HomePage_LoginButton_LoggedIn"] = "已登入",
                ["HomePage_LogoutButton"] = "登出",
                ["HomePage_Loading"] = "正在載入頁面...",
                ["HomePage_Parsing"] = "解析中...",
                ["HomePage_Extracting"] = "正在提取內容...",
                ["HomePage_DiscoveredVideos"] = "發現 {0} 個影片",
                ["HomePage_DiscoveredImages"] = "發現 {0} 張圖片",
                ["HomePage_DiscoveredBoth"] = "發現 {0} 個影片, {1} 張圖片",
                ["HomePage_DownloadAdded"] = "下載任務已添加到列表",
                ["Status_Pending"] = "等待中",
                ["Status_Downloading"] = "下載中",
                ["Status_Completed"] = "已完成",
                ["Status_Failed"] = "失敗",
                ["Status_Cancelled"] = "已取消",
                ["HistoryPage_Title"] = "下載歷史",
                ["HistoryPage_EmptyText"] = "暫看下載記錄",
                ["SettingsPage_Title"] = "設置",
                ["SettingsPage_LanguageLabel"] = "語言",
                ["SettingsPage_DownloadPathLabel"] = "下載路徑",
                ["SettingsPage_BrowseButton"] = "瀏覽",
                ["SettingsPage_ThemeLabel"] = "主題",
                ["SettingsPage_ThemeAuto"] = "跟隨系統",
                ["SettingsPage_ThemeLight"] = "淺色模式",
                ["SettingsPage_ThemeDark"] = "深色模式",
                ["AboutPage_Title"] = "關於",
                ["AboutPage_Description"] = "安全、美觀地下載社交媒體平台的影片與圖片內容",
                ["AboutPage_Version"] = "版本",
                ["DownloadListPage_Title"] = "下載列表",
                ["DownloadListPage_EmptyText"] = "暫看下載任務",
                ["Nav_Home"] = "主頁",
                ["Nav_DownloadList"] = "下載列表",
                ["Nav_History"] = "下載歷史",
                ["Nav_Settings"] = "設置",
                ["Nav_About"] = "關於",
            },
            ["en-GB"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "Social Media Video Download",
                ["HomePage_URLLabel"] = "Paste post link",
                ["HomePage_ParseButton"] = "Parse",
                ["HomePage_PostDetailLabel"] = "Post Details",
                ["HomePage_DownloadButton"] = "Download",
                ["HomePage_LoginButton"] = "Login",
                ["HomePage_LoginButton_LoggedIn"] = "Logged In",
                ["HomePage_Loading"] = "Loading page...",
                ["HomePage_Parsing"] = "Parsing...",
                ["HomePage_Extracting"] = "Extracting content...",
                ["HomePage_DiscoveredVideos"] = "Found {0} video(s)",
                ["HomePage_DiscoveredImages"] = "Found {0} image(s)",
                ["HomePage_DiscoveredBoth"] = "Found {0} video(s), {1} image(s)",
                ["HomePage_DownloadAdded"] = "Download task added to list",
                ["HistoryPage_Title"] = "Download History",
                ["HistoryPage_EmptyText"] = "No download records",
                ["SettingsPage_Title"] = "Settings",
                ["SettingsPage_LanguageLabel"] = "Language",
                ["SettingsPage_DownloadPathLabel"] = "Download Path",
                ["SettingsPage_BrowseButton"] = "Browse",
                ["SettingsPage_ThemeLabel"] = "Theme",
                ["SettingsPage_ThemeAuto"] = "Follow System",
                ["SettingsPage_ThemeLight"] = "Light Mode",
                ["SettingsPage_ThemeDark"] = "Dark Mode",
                ["AboutPage_Title"] = "About",
                ["AboutPage_Description"] = "Safely and beautifully download videos and images from social media platforms",
                ["AboutPage_Version"] = "Version",
                ["DownloadListPage_Title"] = "Download List",
                ["DownloadListPage_EmptyText"] = "No download tasks",
                ["Nav_Home"] = "Home",
                ["Nav_DownloadList"] = "Download List",
                ["Nav_History"] = "History",
                ["Nav_Settings"] = "Settings",
                ["Nav_About"] = "About",
            },
            ["ko-KR"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "소셜 미디어 영상 다운로드",
                ["HomePage_URLLabel"] = "게시물 링크 붙여넣기",
                ["HomePage_ParseButton"] = "분석",
                ["HomePage_PostDetailLabel"] = "게시물 상세",
                ["HomePage_DownloadButton"] = "다운로드",
                ["HomePage_LoginButton"] = "로그인",
                ["HomePage_LoginButton_LoggedIn"] = "로그인됨",
                ["HomePage_Loading"] = "페이지 로딩 중...",
                ["HomePage_Parsing"] = "분석 중...",
                ["HomePage_Extracting"] = "콘텐츠 추출 중...",
                ["HomePage_DiscoveredVideos"] = "{0}개 동영상 발견",
                ["HomePage_DiscoveredImages"] = "{0}개 이미지 발견",
                ["HomePage_DiscoveredBoth"] = "{0}개 동영상, {1}개 이미지 발견",
                ["HomePage_DownloadAdded"] = "다운로드 작업이 목록에 추가됨",
                ["Status_Pending"] = "대기 중",
                ["Status_Downloading"] = "다운로드 중",
                ["Status_Completed"] = "완료됨",
                ["Status_Failed"] = "실패",
                ["Status_Cancelled"] = "취소됨",
                ["HistoryPage_Title"] = "다운로드 기록",
                ["HistoryPage_EmptyText"] = "다운로드 기록 없음",
                ["SettingsPage_Title"] = "설정",
                ["SettingsPage_LanguageLabel"] = "언어",
                ["SettingsPage_DownloadPathLabel"] = "다운로드 경로",
                ["SettingsPage_BrowseButton"] = "찾아보기",
                ["AboutPage_Title"] = "정보",
                ["AboutPage_Description"] = "소셜 미디어 플랫폼에서 안전하고 아름답게 비디오와 이미지를 다운로드",
                ["AboutPage_Version"] = "버전",
                ["DownloadListPage_Title"] = "다운로드 목록",
                ["DownloadListPage_EmptyText"] = "다운로드 작업 없음",
                ["Nav_Home"] = "홈",
                ["Nav_DownloadList"] = "다운로드 목록",
                ["Nav_History"] = "기록",
                ["Nav_Settings"] = "설정",
                ["Nav_About"] = "정보",
            },
            ["fr-FR"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "Téléchargement vidéo réseaux sociaux",
                ["HomePage_URLLabel"] = "Coller le lien du post",
                ["HomePage_ParseButton"] = "Analyser",
                ["HomePage_PostDetailLabel"] = "Détails du post",
                ["HomePage_DownloadButton"] = "Télécharger",
                ["HomePage_LoginButton"] = "Connexion",
                ["HomePage_LoginButton_LoggedIn"] = "Connecté",
                ["HomePage_Loading"] = "Chargement...",
                ["HomePage_Parsing"] = "Analyse...",
                ["HomePage_Extracting"] = "Extraction du contenu...",
                ["HomePage_DiscoveredVideos"] = "{0} vidéo(s) trouvée(s)",
                ["HomePage_DiscoveredImages"] = "{0} image(s) trouvée(s)",
                ["HomePage_DiscoveredBoth"] = "{0} vidéo(s), {1} image(s)",
                ["HomePage_DownloadAdded"] = "Téléchargement ajouté à la liste",
                ["Status_Pending"] = "En attente",
                ["Status_Downloading"] = "Téléchargement",
                ["Status_Completed"] = "Terminé",
                ["Status_Failed"] = "Échoué",
                ["Status_Cancelled"] = "Annulé",
                ["HistoryPage_Title"] = "Historique des téléchargements",
                ["HistoryPage_EmptyText"] = "Aucun enregistrement",
                ["SettingsPage_Title"] = "Paramètres",
                ["SettingsPage_LanguageLabel"] = "Langue",
                ["SettingsPage_DownloadPathLabel"] = "Chemin de téléchargement",
                ["SettingsPage_BrowseButton"] = "Parcourir",
                ["SettingsPage_ThemeLabel"] = "Thème",
                ["SettingsPage_ThemeAuto"] = "Suivre le système",
                ["SettingsPage_ThemeLight"] = "Mode clair",
                ["SettingsPage_ThemeDark"] = "Mode sombre",
                ["AboutPage_Title"] = "À propos",
                ["AboutPage_Version"] = "Version",
                ["DownloadListPage_Title"] = "Liste de téléchargements",
                ["DownloadListPage_EmptyText"] = "Aucune tâche",
                ["Nav_Home"] = "Accueil",
                ["Nav_DownloadList"] = "Liste",
                ["Nav_History"] = "Historique",
                ["Nav_Settings"] = "Paramètres",
                ["Nav_About"] = "À propos",
            },
            ["de-DE"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "Social-Media-Video-Download",
                ["HomePage_URLLabel"] = "Post-Link einfügen",
                ["HomePage_ParseButton"] = "Analysieren",
                ["HomePage_PostDetailLabel"] = "Post-Details",
                ["HomePage_DownloadButton"] = "Herunterladen",
                ["HomePage_LoginButton"] = "Anmelden",
                ["HomePage_LoginButton_LoggedIn"] = "Angemeldet",
                ["HomePage_Loading"] = "Seite wird geladen...",
                ["HomePage_Parsing"] = "Wird analysiert...",
                ["HomePage_Extracting"] = "Inhalt wird extrahiert...",
                ["HomePage_DiscoveredVideos"] = "{0} Video(s) gefunden",
                ["HomePage_DiscoveredImages"] = "{0} Bild(er) gefunden",
                ["HomePage_DiscoveredBoth"] = "{0} Video(s), {1} Bild(er)",
                ["HomePage_DownloadAdded"] = "Download zur Liste hinzugefügt",
                ["Status_Pending"] = "Ausstehend",
                ["Status_Downloading"] = "Wird heruntergeladen",
                ["Status_Completed"] = "Abgeschlossen",
                ["Status_Failed"] = "Fehlgeschlagen",
                ["Status_Cancelled"] = "Abgebrochen",
                ["HistoryPage_Title"] = "Download-Verlauf",
                ["HistoryPage_EmptyText"] = "Keine Aufzeichnungen",
                ["SettingsPage_Title"] = "Einstellungen",
                ["SettingsPage_LanguageLabel"] = "Sprache",
                ["SettingsPage_DownloadPathLabel"] = "Download-Pfad",
                ["SettingsPage_BrowseButton"] = "Durchsuchen",
                ["AboutPage_Title"] = "Über",
                ["AboutPage_Version"] = "Version",
                ["DownloadListPage_Title"] = "Download-Liste",
                ["DownloadListPage_EmptyText"] = "Keine Aufgaben",
                ["Nav_Home"] = "Startseite",
                ["Nav_DownloadList"] = "Liste",
                ["Nav_History"] = "Verlauf",
                ["Nav_Settings"] = "Einstellungen",
                ["Nav_About"] = "Über",
            },
            ["es-ES"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "Descarga de video redes sociales",
                ["HomePage_URLLabel"] = "Pegar enlace de publicación",
                ["HomePage_ParseButton"] = "Analizar",
                ["HomePage_PostDetailLabel"] = "Detalles de publicación",
                ["HomePage_DownloadButton"] = "Descargar",
                ["HomePage_LoginButton"] = "Iniciar sesión",
                ["HomePage_LoginButton_LoggedIn"] = "Sesión iniciada",
                ["HomePage_Loading"] = "Cargando página...",
                ["HomePage_Parsing"] = "Analizando...",
                ["HomePage_Extracting"] = "Extrayendo contenido...",
                ["HomePage_DiscoveredVideos"] = "{0} video(s) encontrado(s)",
                ["HomePage_DiscoveredImages"] = "{0} imagen(es) encontrada(s)",
                ["HomePage_DiscoveredBoth"] = "{0} video(s), {1} imagen(es)",
                ["HomePage_DownloadAdded"] = "Descarga añadida a la lista",
                ["Status_Pending"] = "Pendiente",
                ["Status_Downloading"] = "Descargando",
                ["Status_Completed"] = "Completado",
                ["Status_Failed"] = "Fallido",
                ["Status_Cancelled"] = "Cancelado",
                ["HistoryPage_Title"] = "Historial de descargas",
                ["HistoryPage_EmptyText"] = "Sin registros",
                ["SettingsPage_Title"] = "Configuración",
                ["SettingsPage_LanguageLabel"] = "Idioma",
                ["SettingsPage_DownloadPathLabel"] = "Ruta de descarga",
                ["SettingsPage_BrowseButton"] = "Examinar",
                ["SettingsPage_ThemeLabel"] = "Tema",
                ["SettingsPage_ThemeAuto"] = "Seguir sistema",
                ["SettingsPage_ThemeLight"] = "Modo claro",
                ["SettingsPage_ThemeDark"] = "Modo oscuro",
                ["AboutPage_Title"] = "Acerca de",
                ["AboutPage_Description"] = "Descarga videos e imágenes de redes sociales de forma segura y bonita",
                ["AboutPage_Version"] = "Versión",
                ["DownloadListPage_Title"] = "Lista de descargas",
                ["DownloadListPage_EmptyText"] = "Sin tareas",
                ["Nav_Home"] = "Inicio",
                ["Nav_DownloadList"] = "Lista",
                ["Nav_History"] = "Historial",
                ["Nav_Settings"] = "Configuración",
                ["Nav_About"] = "Acerca de",
            },
            ["it-IT"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "Download video social media",
                ["HomePage_URLLabel"] = "Incolla link post",
                ["HomePage_ParseButton"] = "Analizza",
                ["HomePage_PostDetailLabel"] = "Dettagli post",
                ["HomePage_DownloadButton"] = "Scarica",
                ["HomePage_LoginButton"] = "Accedi",
                ["HomePage_LoginButton_LoggedIn"] = "Connesso",
                ["HomePage_Loading"] = "Caricamento pagina...",
                ["HomePage_Parsing"] = "Analisi...",
                ["HomePage_Extracting"] = "Estrazione contenuto...",
                ["HomePage_DiscoveredVideos"] = "{0} video(s) trovato(i)",
                ["HomePage_DiscoveredImages"] = "{0} immagine(i) trovata(e)",
                ["HomePage_DiscoveredBoth"] = "{0} video(s), {1} immagine(i)",
                ["HomePage_DownloadAdded"] = "Download aggiunto all'elenco",
                ["Status_Pending"] = "In attesa",
                ["Status_Downloading"] = "Download in corso",
                ["Status_Completed"] = "Completato",
                ["Status_Failed"] = "Fallito",
                ["Status_Cancelled"] = "Annullato",
                ["HistoryPage_Title"] = "Cronologia download",
                ["HistoryPage_EmptyText"] = "Nessuna registrazione",
                ["SettingsPage_Title"] = "Impostazioni",
                ["SettingsPage_LanguageLabel"] = "Lingua",
                ["SettingsPage_DownloadPathLabel"] = "Percorso download",
                ["SettingsPage_BrowseButton"] = "Sfoglia",
                ["AboutPage_Title"] = "Info",
                ["AboutPage_Version"] = "Versione",
                ["DownloadListPage_Title"] = "Elenco download",
                ["DownloadListPage_EmptyText"] = "Nessuna attività",
                ["Nav_Home"] = "Home",
                ["Nav_DownloadList"] = "Elenco",
                ["Nav_History"] = "Cronologia",
                ["Nav_Settings"] = "Impostazioni",
                ["Nav_About"] = "Info",
            },
            ["pt-BR"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "Download de vídeo redes sociais",
                ["HomePage_URLLabel"] = "Colar link da postagem",
                ["HomePage_ParseButton"] = "Analisar",
                ["HomePage_PostDetailLabel"] = "Detalhes da postagem",
                ["HomePage_DownloadButton"] = "Baixar",
                ["HomePage_LoginButton"] = "Entrar",
                ["HomePage_LoginButton_LoggedIn"] = "Conectado",
                ["HomePage_Loading"] = "Carregando página...",
                ["HomePage_Parsing"] = "Analisando...",
                ["HomePage_Extracting"] = "Extraindo conteúdo...",
                ["HomePage_DiscoveredVideos"] = "{0} vídeo(s) encontrado(s)",
                ["HomePage_DiscoveredImages"] = "{0} imagem(s) encontrada(s)",
                ["HomePage_DiscoveredBoth"] = "{0} vídeo(s), {1} imagem(s)",
                ["HomePage_DownloadAdded"] = "Download adicionado à lista",
                ["Status_Pending"] = "Pendente",
                ["Status_Downloading"] = "Baixando",
                ["Status_Completed"] = "Concluído",
                ["Status_Failed"] = "Falhou",
                ["Status_Cancelled"] = "Cancelado",
                ["HistoryPage_Title"] = "Histórico de downloads",
                ["HistoryPage_EmptyText"] = "Sem registros",
                ["SettingsPage_Title"] = "Configurações",
                ["SettingsPage_LanguageLabel"] = "Idioma",
                ["SettingsPage_DownloadPathLabel"] = "Caminho de download",
                ["SettingsPage_BrowseButton"] = "Procurar",
                ["SettingsPage_ThemeLabel"] = "Tema",
                ["SettingsPage_ThemeAuto"] = "Seguir sistema",
                ["SettingsPage_ThemeLight"] = "Modo claro",
                ["SettingsPage_ThemeDark"] = "Modo escuro",
                ["AboutPage_Title"] = "Sobre",
                ["AboutPage_Description"] = "Baixe vídeos e imagens de redes sociais com segurança e beleza",
                ["AboutPage_Version"] = "Versão",
                ["DownloadListPage_Title"] = "Lista de downloads",
                ["DownloadListPage_EmptyText"] = "Sem tarefas",
                ["Nav_Home"] = "Início",
                ["Nav_DownloadList"] = "Lista",
                ["Nav_History"] = "Histórico",
                ["Nav_Settings"] = "Configurações",
                ["Nav_About"] = "Sobre",
            },
            ["ru-RU"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "Загрузка видео соцсетей",
                ["HomePage_URLLabel"] = "Вставьте ссылку на пост",
                ["HomePage_ParseButton"] = "Анализ",
                ["HomePage_PostDetailLabel"] = "Детали поста",
                ["HomePage_DownloadButton"] = "Скачать",
                ["HomePage_LoginButton"] = "Войти",
                ["HomePage_LoginButton_LoggedIn"] = "Вход выполнен",
                ["HomePage_Loading"] = "Загрузка страницы...",
                ["HomePage_Parsing"] = "Анализ...",
                ["HomePage_Extracting"] = "Извлечение содержимого...",
                ["HomePage_DiscoveredVideos"] = "Найдено {0} видео",
                ["HomePage_DiscoveredImages"] = "Найдено {0} изображений",
                ["HomePage_DiscoveredBoth"] = "Найдено {0} видео, {1} изображений",
                ["HomePage_DownloadAdded"] = "Загрузка добавлена в список",
                ["Status_Pending"] = "В ожидании",
                ["Status_Downloading"] = "Загрузка",
                ["Status_Completed"] = "Завершено",
                ["Status_Failed"] = "Ошибка",
                ["Status_Cancelled"] = "Отменено",
                ["HistoryPage_Title"] = "История загрузок",
                ["HistoryPage_EmptyText"] = "Нет записей",
                ["SettingsPage_Title"] = "Настройки",
                ["SettingsPage_LanguageLabel"] = "Язык",
                ["SettingsPage_DownloadPathLabel"] = "Путь загрузки",
                ["SettingsPage_BrowseButton"] = "Обзор",
                ["AboutPage_Title"] = "О приложении",
                ["AboutPage_Version"] = "Версия",
                ["DownloadListPage_Title"] = "Список загрузок",
                ["DownloadListPage_EmptyText"] = "Нет задач",
                ["Nav_Home"] = "Главная",
                ["Nav_DownloadList"] = "Список",
                ["Nav_History"] = "История",
                ["Nav_Settings"] = "Настройки",
                ["Nav_About"] = "О приложении",
            },
            ["ar-SA"] = new Dictionary<string, string>
            {
                ["AppName"] = "ContentSaver",
                ["HomePage_Title"] = "تحميل فيديو وسائل التواصل",
                ["HomePage_URLLabel"] = "الصق رابط المنشور",
                ["HomePage_ParseButton"] = "تحليل",
                ["HomePage_PostDetailLabel"] = "تفاصيل المنشور",
                ["HomePage_DownloadButton"] = "تحميل",
                ["HomePage_LoginButton"] = "تسجيل الدخول",
                ["HomePage_LoginButton_LoggedIn"] = "تم تسجيل الدخول",
                ["HomePage_Loading"] = "جاري تحميل الصفحة...",
                ["HomePage_Parsing"] = "جاري التحليل...",
                ["HomePage_Extracting"] = "جاري استخراج المحتوى...",
                ["HomePage_DiscoveredVideos"] = "تم العثور على {0} فيديو",
                ["HomePage_DiscoveredImages"] = "تم العثور على {0} صورة",
                ["HomePage_DiscoveredBoth"] = "تم العثور على {0} فيديو، {1} صورة",
                ["HomePage_DownloadAdded"] = "تمت إضافة التحميل إلى القائمة",
                ["Status_Pending"] = "قيد الانتظار",
                ["Status_Downloading"] = "جاري التحميل",
                ["Status_Completed"] = "مكتمل",
                ["Status_Failed"] = "فشل",
                ["Status_Cancelled"] = "ملغى",
                ["HistoryPage_Title"] = "سجل التحميلات",
                ["HistoryPage_EmptyText"] = "لا توجد سجلات",
                ["SettingsPage_Title"] = "الإعدادات",
                ["SettingsPage_LanguageLabel"] = "اللغة",
                ["SettingsPage_DownloadPathLabel"] = "مسار التحميل",
                ["SettingsPage_BrowseButton"] = "تصفح",
                ["SettingsPage_ThemeLabel"] = "السمة",
                ["SettingsPage_ThemeAuto"] = "اتبع النظام",
                ["SettingsPage_ThemeLight"] = "الوضع الفاتح",
                ["SettingsPage_ThemeDark"] = "الوضع الداكن",
                ["AboutPage_Title"] = "حول",
                ["AboutPage_Description"] = "قم بتنزيل مقاطع الفيديو والصور من X/Twitter بشكل آمن وجميل",
                ["AboutPage_Version"] = "الإصدار",
                ["DownloadListPage_Title"] = "قائمة التحميلات",
                ["DownloadListPage_EmptyText"] = "لا توجد مهام",
                ["Nav_Home"] = "الرئيسية",
                ["Nav_DownloadList"] = "القائمة",
                ["Nav_History"] = "السجل",
                ["Nav_Settings"] = "الإعدادات",
                ["Nav_About"] = "حول",
            },
        };

        public void SetLanguage(string langCode)
        {
            if (!IsValidLanguage(langCode))
            {
                langCode = "en-US";
            }

            if (CurrentLanguage == langCode)
                return;

            CurrentLanguage = langCode;
            ApplicationLanguages.PrimaryLanguageOverride = langCode;

            var culture = new CultureInfo(langCode);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            SaveLanguage(langCode);

            OnPropertyChanged(string.Empty);
            LanguageChanged?.Invoke(this, EventArgs.Empty);
        }

        private void LoadSavedLanguage()
        {
            try
            {
                var settings = ApplicationData.Current.LocalSettings;
                if (settings.Values.TryGetValue(LanguageSettingKey, out var savedLang))
                {
                    var langCode = savedLang?.ToString();
                    if (!string.IsNullOrEmpty(langCode) && IsValidLanguage(langCode))
                    {
                        _currentLanguage = langCode;
                        ApplicationLanguages.PrimaryLanguageOverride = langCode;
                        var culture = new CultureInfo(langCode);
                        CultureInfo.CurrentCulture = culture;
                        CultureInfo.CurrentUICulture = culture;
                    }
                }
            }
            catch
            {
            }
        }

        private void SaveLanguage(string langCode)
        {
            try
            {
                var settings = ApplicationData.Current.LocalSettings;
                settings.Values[LanguageSettingKey] = langCode;
            }
            catch
            {
            }
        }

        private bool IsValidLanguage(string langCode)
        {
            return _translations.ContainsKey(langCode);
        }

        public string GetString(string key)
        {
            if (_translations.TryGetValue(CurrentLanguage, out var dict) && dict.TryGetValue(key, out var value))
                return value;

            if (_translations.TryGetValue("en-US", out var fallback) && fallback.TryGetValue(key, out var fallbackValue))
                return fallbackValue;

            return key;
        }

        public string[] GetAvailableLanguages() => new[] { "zh-CN", "zh-TW", "en-US", "en-GB", "ko-KR", "fr-FR", "de-DE", "es-ES", "it-IT", "pt-BR", "ru-RU", "ar-SA" };

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}