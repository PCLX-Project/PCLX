Imports System.Security.Cryptography

''' <summary>
''' PCLX 二次开发专用模块。
''' 所有新增功能集中在本文件，尽量减少对上游原文件的修改，方便后续合并官方新版本。
''' </summary>
Public Module ModPclx

#Region "常量与版本标识"

    ''' <summary>
    ''' PCLX 自身发行版本号（含后缀），由 GitHub Actions 发布流水线自动写入。
    ''' 不使用上游 VersionCode 做更新比较，以免与官方版本号冲突。
    ''' </summary>
    Public Const PclxVersionTag As String = "2.100.0.0-pclx.1"

    ''' <summary>
    ''' 启动器标题与展示名称。
    ''' </summary>
    Public Const PclxBrandName As String = "PCLX"

    ''' <summary>
    ''' 生成左上角标题栏文字：主页面为「PCLX 主版本号」，子页面为「PCLX - 子页面名」。
    ''' </summary>
    Public Function PclxTitleText(Optional SubPageName As String = "") As String
        Dim ShortVer = PclxVersionTag.Split("-"c)(0)
        If String.IsNullOrEmpty(SubPageName) Then Return PclxBrandName & " " & ShortVer
        Return PclxBrandName & " - " & SubPageName
    End Function

    ''' <summary>
    ''' 公开源码仓库地址。
    ''' </summary>
    Public Const PclxRepoUrl As String = "https://github.com/PCLX-Project/PCLX"

    ''' <summary>
    ''' 默认的更新信息查询接口（返回 web 端 releases API 格式 JSON）。
    ''' </summary>
    Public Const PclxDefaultUpdateApi As String = "https://pclx.onnx.click/api/releases"

    Private ReadOnly Property PclxUpdateApi As String
        Get
            Dim EnvUrl = Environment.GetEnvironmentVariable("PCLX_UPDATE_API")
            If Not String.IsNullOrWhiteSpace(EnvUrl) Then Return EnvUrl.Trim
            Try
                Dim Saved = Settings.Get(Of String)("PclxUpdateApiUrl")
                If Not String.IsNullOrWhiteSpace(Saved) Then Return Saved.Trim
            Catch
            End Try
            Return PclxDefaultUpdateApi
        End Get
    End Property

#End Region

#Region "深色主题与蓝色配色"

    ''' <summary>
    ''' 是否开启深色模式（蓝色系深色，不使用非蓝主色相，遵守上游许可）。
    ''' </summary>
    Public ReadOnly Property PclxIsDarkMode As Boolean
        Get
            Try
                Return Settings.Get(Of Boolean)("UiDarkMode")
            Catch
                Return False
            End Try
        End Get
    End Property

    ''' <summary>
    ''' 是否开启蓝色色调微调。
    ''' </summary>
    Public ReadOnly Property PclxIsBlueCustom As Boolean
        Get
            Try
                Return Settings.Get(Of Boolean)("UiBlueCustom")
            Catch
                Return False
            End Try
        End Get
    End Property

    ''' <summary>
    ''' 在 ThemeRefresh 计算 HSL 前设置色相参数（浅蓝微调仅限蓝色色相区间）。
    ''' </summary>
    Public Sub PclxApplyBlueHueParameters()
        ColorHue = 210
        ColorSat = 85
        ColorLightAdjust = 0
        ColorHueTopbarDelta = 0
        If PclxIsBlueCustom AndAlso Not PclxIsDarkMode Then
            ColorHue = 195 + Math.Max(0, Math.Min(40, Settings.Get(Of Integer)("UiBlueHueOffset")))
            ColorSat = Math.Max(50, Math.Min(100, Settings.Get(Of Integer)("UiLauncherSat")))
            ColorLightAdjust = Math.Max(-12, Math.Min(12, Settings.Get(Of Integer)("UiBlueLight") - 12))
            ColorHueTopbarDelta = 5
        End If
    End Sub

    ''' <summary>
    ''' 根据当前 PCLX 设置刷新全局色板与应用资源画刷（深色覆盖）。
    ''' 在 ThemeRefresh 完成后调用（钩子）。
    ''' </summary>
    Public Sub PclxApplyThemeColors()
        Try
            If Not PclxIsDarkMode Then
                '切回浅色模式时还原默认灰阶画刷（原版 ThemeRefresh 不会重置 Gray 画刷）
                Dim DefaultGrays As MyColor() = {New MyColor(64, 64, 64), New MyColor(115, 115, 115), New MyColor(140, 140, 140), New MyColor(166, 166, 166), New MyColor(204, 204, 204), New MyColor(235, 235, 235), New MyColor(240, 240, 240), New MyColor(245, 245, 245)}
                For i As Integer = 0 To 7
                    Select Case i
                        Case 0 : ColorGray1 = DefaultGrays(i)
                        Case 1 : ColorGray2 = DefaultGrays(i)
                        Case 2 : ColorGray3 = DefaultGrays(i)
                        Case 3 : ColorGray4 = DefaultGrays(i)
                        Case 4 : ColorGray5 = DefaultGrays(i)
                        Case 5 : ColorGray6 = DefaultGrays(i)
                        Case 6 : ColorGray7 = DefaultGrays(i)
                        Case 7 : ColorGray8 = DefaultGrays(i)
                    End Select
                Next
                Dim R = Application.Current.Resources
                SetGrayPair(R, "ColorGray1", ColorGray1)
                SetGrayPair(R, "ColorGray2", ColorGray2)
                SetGrayPair(R, "ColorGray3", ColorGray3)
                SetGrayPair(R, "ColorGray4", ColorGray4)
                SetGrayPair(R, "ColorGray5", ColorGray5)
                SetGrayPair(R, "ColorGray6", ColorGray6)
                SetGrayPair(R, "ColorGray7", ColorGray7)
                SetGrayPair(R, "ColorGray8", ColorGray8)
                R("ColorBrushSemiTransparent") = New SolidColorBrush(New MyColor(1D, CType(Color8, Color)))
                R("ColorBrushHalfWhite") = New SolidColorBrush(New MyColor(85, 255, 255, 255))
                R("ColorBrushSemiWhite") = New SolidColorBrush(New MyColor(187, 255, 255, 255))
                R("ColorBrushWhite") = New SolidColorBrush(New MyColor(255, 255, 255, 255))
                R("ColorBrushCard") = New SolidColorBrush(New MyColor(255, 255, 255, 255))
                R("ColorBrushHoverBg") = New SolidColorBrush(CType(Color8, Color))
                R("ColorBrushBackgroundTransparentSidebar") = New SolidColorBrush(New MyColor(245, 254, 254, 254))
                Return
            End If
            Dim IsDark = True
            If IsDark Then
                '深色蓝色主题：主色为蓝，背景与面板为深蓝灰
                Color1 = New MyColor().FromHSL2(215, 35, 88)
                Color2 = New MyColor().FromHSL2(210, 88, 60)
                Color3 = New MyColor().FromHSL2(210, 92, 56)
                Color4 = New MyColor().FromHSL2(210, 90, 64)
                Color5 = New MyColor().FromHSL2(213, 45, 36)
                Color6 = New MyColor().FromHSL2(215, 38, 25)
                Color7 = New MyColor().FromHSL2(218, 32, 20)
                Color8 = New MyColor().FromHSL2(213, 80, 93)
                ColorBg0 = New MyColor().FromHSL2(215, 30, 32)
                ColorBg1 = New MyColor(200D, Color7)
                ColorGray1 = New MyColor(232, 234, 238)
                ColorGray2 = New MyColor(185, 189, 196)
                ColorGray3 = New MyColor(148, 153, 161)
                ColorGray4 = New MyColor(105, 110, 119)
                ColorGray5 = New MyColor(68, 73, 82)
                ColorGray6 = New MyColor(52, 66, 84)
                ColorGray7 = New MyColor(34, 39, 46)
                ColorGray8 = New MyColor(24, 28, 34)
                ColorSemiTransparent = New MyColor(1D, Color7)
            End If

            Dim Res = Application.Current.Resources
            SetBrushPair(Res, "ColorBrush1", Color1)
            SetBrushPair(Res, "ColorBrush2", Color2)
            SetBrushPair(Res, "ColorBrush3", Color3)
            SetBrushPair(Res, "ColorBrush4", Color4)
            SetBrushPair(Res, "ColorBrush5", Color5)
            SetBrushPair(Res, "ColorBrush6", Color6)
            SetBrushPair(Res, "ColorBrush7", Color7)
            SetBrushPair(Res, "ColorBrush8", Color8)
            SetBrushPair(Res, "ColorBrushBg0", ColorBg0)
            SetBrushPair(Res, "ColorBrushBg1", ColorBg1)
            SetGrayPair(Res, "ColorGray1", ColorGray1)
            SetGrayPair(Res, "ColorGray2", ColorGray2)
            SetGrayPair(Res, "ColorGray3", ColorGray3)
            SetGrayPair(Res, "ColorGray4", ColorGray4)
            SetGrayPair(Res, "ColorGray5", ColorGray5)
            SetGrayPair(Res, "ColorGray6", ColorGray6)
            SetGrayPair(Res, "ColorGray7", ColorGray7)
            SetGrayPair(Res, "ColorGray8", ColorGray8)
            Res("ColorBrushSemiTransparent") = New SolidColorBrush(ColorSemiTransparent)
            '按钮、输入框、下拉框底色画刷
            If IsDark Then
                Res("ColorBrushHalfWhite") = New SolidColorBrush(New MyColor(200, 32, 37, 44))
                Res("ColorBrushSemiWhite") = New SolidColorBrush(New MyColor(235, 40, 46, 54))
                Res("ColorBrushWhite") = New SolidColorBrush(New MyColor(36, 41, 48))
                Res("ColorBrushCard") = New SolidColorBrush(New MyColor(41, 47, 56))
                Res("ColorBrushHoverBg") = New SolidColorBrush(New MyColor(48, 60, 80))
                Res("ColorBrushBackgroundTransparentSidebar") = New SolidColorBrush(New MyColor(245, 32, 37, 45))
            Else
                Res("ColorBrushHalfWhite") = New SolidColorBrush(New MyColor(85, 255, 255, 255))
                Res("ColorBrushSemiWhite") = New SolidColorBrush(New MyColor(187, 255, 255, 255))
                Res("ColorBrushWhite") = New SolidColorBrush(New MyColor(255, 255, 255, 255))
                Res("ColorBrushCard") = New SolidColorBrush(New MyColor(255, 255, 255, 255))
                Res("ColorBrushHoverBg") = New SolidColorBrush(CType(Color8, Color))
            End If
        Catch ex As Exception
            Logger.Error(ex, "PCLX 应用主题配色失败")
        End Try
    End Sub

    Private Sub SetBrushPair(Res As ResourceDictionary, Name As String, Col As MyColor)
        Res(Name) = New SolidColorBrush(CType(Col, Color))
        Res(Name.Replace("Brush", "Object")) = CType(Col, Color)
    End Sub
    Private Sub SetGrayPair(Res As ResourceDictionary, Name As String, Col As MyColor)
        Res("ColorBrush" & Name) = New SolidColorBrush(CType(Col, Color))
        Res("ColorObject" & Name) = CType(Col, Color)
    End Sub

#End Region

#Region "CurseForge API Key 多来源读取"

    Private CurseForgeKeyCache As String = Nothing
    Private CurseForgeKeyCacheTick As Long = 0

    ''' <summary>
    ''' 读取 CurseForge API Key，优先级：
    ''' 1. 设置页输入框（ToolCurseForgeKey，本地加密存储）
    ''' 2. exe 同级 PCL\curseforge.key 文件（纯文本一行 Key）
    ''' 3. 环境变量 PCL_CURSEFORGE_API_KEY
    ''' </summary>
    Public Function PclxGetCurseForgeKey() As String
        '3 秒内缓存，避免每次网络请求都读磁盘
        Dim NowMs = GetTimeMs()
        If CurseForgeKeyCache IsNot Nothing AndAlso NowMs - CurseForgeKeyCacheTick < 3000 Then Return CurseForgeKeyCache
        Dim Key As String = ""
        Try
            Key = Settings.Get(Of String)("ToolCurseForgeKey")
            If Not String.IsNullOrWhiteSpace(Key) Then
                Key = Key.Trim()
            Else
                Dim KeyFile = Paths.Base & "PCL\curseforge.key"
                If FileUtils.Exists(KeyFile) Then
                    Key = FileUtils.ReadAsString(KeyFile).Trim()
                    '允许 key=value 或纯 Key 格式
                    If Key.Contains("="c) AndAlso Key.StartsWithF("CURSEFORGE", True) Then Key = Key.AfterFirst("=").Trim()
                    If Key.StartsWithF("$") Then Key = "" ''忽略注释或占位符
                End If
                If String.IsNullOrWhiteSpace(Key) Then
                    Key = Environment.GetEnvironmentVariable("PCL_CURSEFORGE_API_KEY")
                    If Key IsNot Nothing Then Key = Key.Trim() Else Key = ""
                End If
            End If
        Catch ex As Exception
            Logger.Warn(ex, "读取 CurseForge API Key 失败")
            Key = ""
        End Try
        CurseForgeKeyCache = Key
        CurseForgeKeyCacheTick = NowMs
        Return Key
    End Function

    Public Sub PclxClearCurseForgeKeyCache()
        CurseForgeKeyCache = Nothing
    End Sub

#End Region

#Region "软件内自动更新（直链 + SHA-256 校验 + 自替换重启）"

    Private IsPclxUpdateChecking As Boolean = False

    Private Function GetSha256OfFile(Path As String) As String
        Using Sha As SHA256 = SHA256.Create()
            Using Stream As FileStream = File.OpenRead(Path)
                Return BitConverter.ToString(Sha.ComputeHash(Stream)).Replace("-", "").ToUpperInvariant()
            End Using
        End Using
    End Function

    ''' <summary>
    ''' 查询更新。手动点击时强制弹窗反馈；后台静默检查时仅在有新版时提示。
    ''' </summary>
    Public Sub PclxUpdateCheck(Optional IsManual As Boolean = True)
        If IsPclxUpdateChecking Then
            If IsManual Then RunInUi(Sub() Hint("正在检查 PCLX 更新，请稍候……", HintType.Blue, False))
            Return
        End If
        IsPclxUpdateChecking = True
        RunInNewThread(
        Sub()
            Try
                Logger.Info($"开始检查 PCLX 更新（当前 {PclxVersionTag}），接口：{PclxUpdateApi}")
                If IsManual Then RunInUi(Sub() Hint("正在检查 PCLX 更新……", HintType.Blue, False))
                Dim Json As JObject = NetRequestByClientRetry(PclxUpdateApi, RequireJson:=True).DeserializeJson()
                Dim LatestTag = Json?("latest")?.ToString()
                If String.IsNullOrWhiteSpace(LatestTag) Then Throw New Exception("接口返回中缺少 latest 版本号字段")
                Dim Items = CType(Json?("releases"), JArray)
                Dim Target As JObject = Nothing
                If Items IsNot Nothing Then
                    Target = Items.Cast(Of JObject)().FirstOrDefault(Function(o) o("tag")?.ToString() = LatestTag)
                End If
                If Target Is Nothing Then Throw New Exception($"未在版本列表中找到最新版本 {LatestTag}")

                Dim TargetTagText As String = Target("tag").ToString()
                If TargetTagText = PclxVersionTag Then
                    Logger.Info("PCLX 当前已是最新版本")
                    If IsManual Then RunInUi(Sub() MyMsgBox($"当前已是最新版本：{PclxVersionTag}", "PCLX 更新检查", "确定"))
                    Return
                End If

                '查找可下载资源
                Dim Assets = CType(Target("assets"), JArray)
                If Assets Is Nothing OrElse Assets.Count = 0 Then Throw New Exception("最新版本暂未提供可下载的安装包")
                Dim Asset = CType(Assets(0), JObject)
                Dim DownloadUrls As New List(Of String)
                Dim Mirrors = CType(Asset("mirrors"), JArray)
                If Mirrors IsNot Nothing Then
                    For Each M In Mirrors
                        Dim Mu = M?("url")?.ToString()
                        If Not String.IsNullOrWhiteSpace(Mu) AndAlso Mu.EndsWith(".exe", True) Then DownloadUrls.Add(Mu)
                    Next
                End If
                If Asset("url") IsNot Nothing Then DownloadUrls.Insert(0, Asset("url").ToString)
                If DownloadUrls.Count = 0 Then Throw New Exception("未找到可用的 exe 直链下载地址")

                Dim ExpectedSha = If(Asset("sha256") IsNot Nothing, Asset("sha256").ToString().Trim(), "").ToUpperInvariant()
                Dim Notes As New List(Of String)
                If CType(Target("notes"), JArray) IsNot Nothing Then
                    For Each N In CType(Target("notes"), JArray)
                        Notes.Add(N.ToString())
                    Next
                End If
                Dim UpdateNoteText = String.Join(vbCrLf, Notes.Take(8).Select(Function(s) "· " & s))

                Dim Choice = RunInUiAndGet(Of Integer)(
                    Function()
                        Return MyMsgBox($"发现 PCLX 新版本：{TargetTagText}" & vbCrLf &
                                        $"当前版本：{PclxVersionTag}" & vbCrLf & vbCrLf &
                                        If(UpdateNoteText = "", "（暂无更新说明）", UpdateNoteText) & vbCrLf & vbCrLf &
                                        "是否立即下载并自动更新？更新完成后会自动重启启动器，游戏存档与配置不会受影响。",
                                        "发现新版本", "立即更新", "稍后再说", "打开发布页")
                    End Function)
                If Choice = 3 Then
                    OpenWebsite(If(String.IsNullOrWhiteSpace(Target("releaseUrl")?.ToString()), PclxRepoUrl & "/releases", Target("releaseUrl").ToString))
                    Return
                End If
                If Choice <> 1 Then Return

                RunInUi(Sub() Hint("正在后台下载 PCLX 更新包……", HintType.Blue, False))
                Dim UpdateDir = PathTemp & "PCLX-Update\"
                DirectoryUtils.Create(UpdateDir)
                Dim TargetExe = UpdateDir & "PCLX-New.exe"
                FileUtils.Delete(TargetExe)
                NetDownloadByLoader(DownloadUrls.Distinct(), TargetExe, SimulateBrowserHeaders:=True)

                'SHA-256 校验
                If ExpectedSha.Length = 64 Then
                    Dim ActualSha = GetSha256OfFile(TargetExe)
                    Logger.Info($"更新包 SHA-256：{ActualSha}（期望 {ExpectedSha}）")
                    If ActualSha <> ExpectedSha Then
                        FileUtils.Delete(TargetExe)
                        Throw New Exception("更新包 SHA-256 校验不一致，已自动删除，请重试或前往官网下载！")
                    End If
                Else
                    Logger.Warn("接口未提供 SHA-256，跳过哈希校验")
                End If

                '确认重启替换
                Dim DoRestart = RunInUiAndGet(Of Integer)(
                    Function()
                        Return MyMsgBox("PCLX 更新包已下载完成" & If(ExpectedSha.Length = 64, "并通过 SHA-256 校验", "") & "！" & vbCrLf &
                                        "点击「现在重启」后启动器将自动关闭、替换旧版本并重新启动。",
                                        "准备就绪", "现在重启更新", "稍后手动重启")
                    End Function)
                If DoRestart = 1 Then
                    PclxStartUpdateHelper(TargetExe)
                    Thread.Sleep(300)
                    RunInUi(Sub() FrmMain.EndProgram(False))
                End If
            Catch ex As Exception When Not ex.IsCanceled
                Logger.Error(ex, "PCLX 检查或下载更新失败")
                RunInUi(Sub()
                            If MyMsgBox("检查或下载更新失败：" & ex.Message & vbCrLf & vbCrLf &
                                        "你也可以前往官网或 GitHub Releases 手动下载最新版。",
                                        "PCLX 更新失败", "前往官网下载", "关闭") = 1 Then
                                OpenWebsite("https://pclx.onnx.click")
                            End If
                        End Sub)
            Finally
                IsPclxUpdateChecking = False
            End Try
        End Sub, "PCLX Update Check")
    End Sub

    ''' <summary>
    ''' 在 UI 线程执行函数并同步返回结果（若已在 UI 线程则直接执行）。
    ''' </summary>
    Private Function RunInUiAndGet(Of T)(Factory As Func(Of T)) As T
        If RunInUi() Then Return Factory()
        Dim Result As T = Nothing
        Dim DoneEvent As New ManualResetEventSlim(False)
        RunInUi(Sub()
                    Try
                        Result = Factory()
                    Finally
                        DoneEvent.Set()
                    End Try
                End Sub)
        DoneEvent.Wait()
        Return Result
    End Function

    ''' <summary>
    ''' 启动自身副本作为更新替换助手。
    ''' </summary>
    Private Sub PclxStartUpdateHelper(NewExePath As String)
        Try
            Dim Psi As New ProcessStartInfo(PathExe,
                $"--pclx-update {Process.GetCurrentProcess().Id} ""{PathExe}"" ""{NewExePath}""") With {
                .UseShellExecute = False,
                .WorkingDirectory = Paths.Base
            }
            Process.Start(Psi)
        Catch ex As Exception
            Logger.Error(ex, "启动 PCLX 更新助手失败")
        End Try
    End Sub

    ''' <summary>
    ''' 处理 --pclx-update 命令行参数：等待原进程退出，覆盖 exe 后重新启动。
    ''' 在 Application_Startup 最早期调用；返回 True 表示当前进程是更新助手，调用方应立即 Exit。
    ''' </summary>
    Public Function PclxHandleUpdateHelperArgs(Args As IList(Of String)) As Boolean
        If Args Is Nothing OrElse Args.Count < 4 OrElse Args(0) <> "--pclx-update" Then Return False
        Try
            Dim OldPid As Integer = Integer.Parse(Args(1))
            Dim OldExe = Args(2)
            Dim NewExe = Args(3)
            Try
                Dim OldProc = Process.GetProcessById(OldPid)
                OldProc.WaitForExit(30000)
            Catch
                '进程已经退出
            End Try
            '给 Windows 一点释放句柄的时间，并做最多 20 次复制重试
            For i As Integer = 1 To 20
                Try
                    Thread.Sleep(500)
                    FileUtils.Copy(NewExe, OldExe)
                    FileUtils.Delete(NewExe)
                    Process.Start(OldExe)
                    Return True
                Catch ex As Exception
                    Logger.Warn(ex, $"覆盖旧程序失败，正在重试（{i}/20）")
                End Try
            Next
            MsgBox("自动替换启动器文件失败，可能是权限不足或文件被其他程序占用。" & vbCrLf &
                   "更新包保留在：" & NewExe & vbCrLf & "你可以手动复制覆盖原文件。", MsgBoxStyle.Critical, "PCLX 更新")
        Catch ex As Exception
            Logger.Error(ex, "PCLX 更新替换助手异常")
        End Try
        Return True
    End Function

#End Region

#Region "设置导出 / 导入（仅非敏感全局设置）"

    ''' <summary>
    ''' 判断设置项是否允许导出（排除版本实例设置与加密隐私项，以及身份/缓存类项）。
    ''' </summary>
    Private Function CanExportSetting(Key As String, Entry As Settings.Setting) As Boolean
        If Entry.Source = Settings.Sources.Instance Then Return False
        If Entry.Encrypted Then Return False
        If Settings.UnsafeSettings.Contains(Key) Then Return False
        If Key.StartsWithF("Cache") OrElse Key.StartsWithF("PclxUpdate") Then Return False
        Return True
    End Function

    Public Sub PclxExportSettings()
        RunInNewThread(
        Sub()
            Try
                Dim FilePath = Dialogs.SaveFile("导出 PCLX 设置", $"PCLX-Settings-{Date.Now:yyyyMMdd}.json", Nothing,
                                               {("json", "PCLX 设置备份文件")})
                If String.IsNullOrEmpty(FilePath) Then Return
                Dim Root As New JObject()
                Root("brand") = PclxBrandName
                Root("exportedAt") = DateTime.Now.ToString("o")
                Root("version") = PclxVersionTag
                Dim Data As New JObject()
                Dim Count As Integer = 0
                For Each Pair In Settings.Entries
                    If Not CanExportSetting(Pair.Key, Pair.Value) Then Continue For
                    Try
                        Dim Val = Settings.Get(Pair.Key)
                        If Val Is Nothing Then Continue For
                        Data(Pair.Key) = JToken.FromObject(Val)
                        Count += 1
                    Catch
                    End Try
                Next
                Root("settings") = Data
                FileUtils.Write(FilePath, Root.ToString(Newtonsoft.Json.Formatting.Indented), Encoding.UTF8)
                Logger.Info($"已导出 {Count} 项设置到 {FilePath}")
                RunInUi(Sub() MyMsgBox($"已成功导出 {Count} 项全局设置到：{vbCrLf}{FilePath}{vbCrLf}{vbCrLf}（账号密码、Token、外部路径等隐私或高风险项不会被导出）", "导出成功", "确定"))
            Catch ex As Exception
                Logger.Error(ex, "导出 PCLX 设置失败")
                RunInUi(Sub() MyMsgBox("导出设置失败：" & ex.Message, "导出失败", "确定", IsWarn:=True))
            End Try
        End Sub, "PCLX Export Settings")
    End Sub

    Public Sub PclxImportSettings()
        RunInNewThread(
        Sub()
            Try
                Dim Files = Dialogs.SelectFile("选择 PCLX 设置备份文件", False, Nothing,
                                              {({"json"}, "PCLX 设置备份文件")})
                If Files Is Nothing OrElse Files.Count = 0 OrElse String.IsNullOrEmpty(Files(0)) Then Return
                Dim Root As JObject = JObject.Parse(FileUtils.ReadAsString(Files(0)))
                Dim Data = TryCast(Root("settings"), JObject)
                If Data Is Nothing Then Throw New Exception("该文件不是有效的 PCLX 设置备份（缺少 settings 字段）")

                Dim Confirm = RunInUiAndGet(Of Integer)(
                    Function()
                        Return MyMsgBox($"即将从备份文件导入 {Data.Count} 项设置，会覆盖当前对应的全局设置（账号与登录状态不受影响）。{vbCrLf}是否继续？",
                                        "确认导入设置", "继续导入", "取消")
                    End Function)
                If Confirm <> 1 Then Return

                Dim Applied As Integer = 0, Skipped As Integer = 0
                For Each Prop In Data.Properties()
                    Dim Key = Prop.Name
                    Dim Entry As Settings.Setting = Nothing
                    If Not Settings.Entries.TryGetValue(Key, Entry) OrElse Not CanExportSetting(Key, Entry) Then
                        Skipped += 1
                        Continue For
                    End If
                    Try
                        Dim TargetType = Entry.Type
                        Dim ValueObj As Object
                        If TargetType Is GetType(Boolean) Then
                            ValueObj = Prop.Value.ToObject(Of Boolean)()
                        ElseIf TargetType Is GetType(Integer) Then
                            ValueObj = Prop.Value.ToObject(Of Integer)()
                        ElseIf TargetType Is GetType(Long) Then
                            ValueObj = Prop.Value.ToObject(Of Long)()
                        Else
                            ValueObj = Prop.Value.ToObject(Of String)()
                        End If
                        Settings.Set(Key, ValueObj)
                        Applied += 1
                    Catch ex As Exception
                        Logger.Warn(ex, $"导入设置项 {Key} 失败，已跳过")
                        Skipped += 1
                    End Try
                Next
                RunInUi(
                Sub()
                    ThemeRefresh(Settings.Get(Of Integer)("UiLauncherTheme"))
                    MyMsgBox($"设置导入完成：成功导入 {Applied} 项" & If(Skipped > 0, $"，跳过 {Skipped} 项（不兼容或不安全设置）", "") & "。" & vbCrLf & vbCrLf &
                             "部分设置（如下载线程、背景图、字体等）需要重启启动器后才会完全生效。",
                             "导入完成", "确定")
                End Sub)
            Catch ex As Exception
                Logger.Error(ex, "导入 PCLX 设置失败")
                RunInUi(Sub() MyMsgBox("导入设置失败：" & ex.Message, "导入失败", "确定", IsWarn:=True))
            End Try
        End Sub, "PCLX Import Settings")
    End Sub

#End Region

End Module
