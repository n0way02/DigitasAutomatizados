using System;
using System.Diagnostics;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using KeyboundTyper.Services;

namespace KeyboundTyper.Windows;

public sealed class MainWindow : Window, IDisposable
{
    private readonly AutoTyperService autoTyper;
    private readonly AutoQueueService autoQueue;
    private readonly Configuration config;

    public MainWindow(AutoTyperService autoTyper, AutoQueueService autoQueue, Configuration config)
        : base("Digitas Automatizados###DigitasAutomatizadosMain", ImGuiWindowFlags.None)
    {
        this.autoTyper = autoTyper;
        this.autoQueue = autoQueue;
        this.config = config;

        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(340, 140),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };
        Size = new Vector2(460, 560);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    private string T(string pt, string en) => config.Language == "en" ? en : pt;

    public override void Draw()
    {
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(14, 12));
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(8, 8));
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, 6f);
        ImGui.PushStyleVar(ImGuiStyleVar.ChildRounding, 8f);

        try
        {
            DrawHeader();

            if (config.CompactMode)
            {
                DrawCompactView();
            }
            else
            {
                DrawFullView();
            }
        }
        finally
        {
            ImGui.PopStyleVar(4);
        }
    }

    private void DrawHeader()
    {
        // Top action bar
        ImGui.BeginGroup();
        ImGui.TextColored(new Vector4(0.35f, 0.85f, 1.0f, 1.0f), "⌨ Digitas Automatizados");
        ImGui.SameLine();
        ImGui.TextDisabled("v1.6.5");
        ImGui.EndGroup();

        ImGui.SameLine();
        var availWidth = ImGui.GetContentRegionAvail().X;
        var donateBtnWidth = 115f;
        var langBtnWidth = 55f;
        var minBtnWidth = 72f;
        var spacing = 6f;
        var bugBtnWidth = 66f;
        var offset = availWidth - (donateBtnWidth + langBtnWidth + bugBtnWidth + minBtnWidth + spacing * 3);
        if (offset > 0)
        {
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + offset);
        }

        // Minimize / Compact Mode Toggle Button
        var isCompact = config.CompactMode;
        ImGui.PushStyleColor(ImGuiCol.Button, isCompact ? new Vector4(0.2f, 0.55f, 0.85f, 0.9f) : new Vector4(0.25f, 0.28f, 0.35f, 0.8f));
        if (ImGui.Button(isCompact ? T("🗖 Expandir", "🗖 Expand") : T("🗕 Mini HUD", "🗕 Mini HUD"), new Vector2(minBtnWidth, 24)))
        {
            config.CompactMode = !config.CompactMode;
            config.Save();
        }
        ImGui.PopStyleColor();
        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip(T("Alternar entre janela completa e Mini HUD compacto flutuante.", "Toggle between full window and floating compact Mini HUD."));
        }

        ImGui.SameLine();

        // Report Bug Button
        ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.25f, 0.28f, 0.35f, 0.8f));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.72f, 0.22f, 0.22f, 1.0f));
        if (ImGui.Button(T("Bug", "Bug"), new Vector2(bugBtnWidth, 24)))
        {
            try { Process.Start(new ProcessStartInfo("https://github.com/n0way02/DigitasAutomatizados/issues/new") { UseShellExecute = true }); } catch { }
        }
        ImGui.PopStyleColor(2);
        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip(T("Abrir GitHub Issues para reportar um bug ou sugerir melhoria", "Open GitHub Issues to report a bug or suggest a feature"));
        }

        ImGui.SameLine();

        // Language Switch Button
        var isEn = config.Language == "en";
        if (ImGui.Button(isEn ? "🇧🇷 PT" : "🇺🇸 EN", new Vector2(langBtnWidth, 24)))
        {
            config.Language = isEn ? "pt" : "en";
            config.Save();
        }
        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip(T("Trocar idioma", "Switch language"));
        }

        ImGui.SameLine();

        // Split Patreon / Ko-Fi Support Pill
        DrawSupportSplitPill(
            "KbSupport",
            new Vector2(MathF.Max(78f, donateBtnWidth), 28f),
            T(
                "O Digitas Automatizados é 100% grátis e te ajuda a detonar no Keybound Brawler do Gold Saucer. Considere apoiar!",
                "Digitas Automatizados is 100% free, helping you crush Keybound Brawler in the Gold Saucer. Please consider supporting!"),
            () => { try { Process.Start(new ProcessStartInfo("https://www.patreon.com/cw/n0way02") { UseShellExecute = true }); } catch { } },
            () => { try { Process.Start(new ProcessStartInfo("https://ko-fi.com/n0way02") { UseShellExecute = true }); } catch { } });

        ImGui.Spacing();
    }

    private void DrawCompactView()
    {
        // Minimalist Mini HUD widget
        ImGui.BeginChild("###CompactCard", new Vector2(-1, -1), true);

        // Status text
        if (config.Enabled)
        {
            if (autoTyper.IsCurrentlyForbiddenCast)
            {
                ImGui.TextColored(new Vector4(1.0f, 0.45f, 0.1f, 1.0f), $"● [PAUSADO] CAST PROIBIDO ({autoTyper.ActiveForbiddenCastName ?? "Gaze"})");
            }
            else if (autoTyper.IsCurrentlyLetterlocked)
            {
                ImGui.TextColored(new Vector4(1.0f, 0.35f, 0.35f, 1.0f), "● [PAUSADO] LETTERLOCK");
            }
            else
            {
                ImGui.TextColored(new Vector4(0.2f, 1.0f, 0.45f, 1.0f), "● [ATIVO - SAUCY]");
            }
        }
        else
        {
            ImGui.TextColored(new Vector4(0.65f, 0.65f, 0.65f, 1.0f), "○ [DESATIVADO]");
        }

        ImGui.SameLine();
        ImGui.TextDisabled($"| {autoTyper.CurrentStatus}");

        ImGui.Spacing();
        if (!string.IsNullOrWhiteSpace(autoTyper.LastDetectedWord))
        {
            ImGui.TextColored(new Vector4(1.0f, 0.9f, 0.3f, 1.0f), $"{T("Alvo", "Target")}: {autoTyper.LastDetectedWord}");
            ImGui.SameLine();
        }
        ImGui.TextDisabled($"{T("Digitadas", "Typed")}: {autoTyper.TotalWordsTyped} | {T("Partidas", "Runs")}: {config.CompletedLoops}");

        ImGui.Spacing();
        var btnWidth = (ImGui.GetContentRegionAvail().X - 6f) / 2f;

        // Toggle Typer Button
        if (config.Enabled)
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.85f, 0.22f, 0.22f, 0.9f));
            if (ImGui.Button(T("⏹ Desligar", "⏹ Stop"), new Vector2(btnWidth, 28)))
            {
                config.Enabled = false;
                config.Save();
            }
            ImGui.PopStyleColor();
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.15f, 0.65f, 0.35f, 0.9f));
            if (ImGui.Button(T("▶ Ligar", "▶ Start"), new Vector2(btnWidth, 28)))
            {
                config.Enabled = true;
                config.Save();
            }
            ImGui.PopStyleColor();
        }

        ImGui.SameLine();

        // Toggle Auto-Loop Button
        if (config.AutoLoopEnabled)
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.85f, 0.22f, 0.22f, 0.9f));
            if (ImGui.Button(T("⏹ Parar Farm", "⏹ Stop Farm"), new Vector2(btnWidth, 28)))
            {
                autoQueue.StopLoop();
            }
            ImGui.PopStyleColor();
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.15f, 0.55f, 0.85f, 0.9f));
            if (ImGui.Button(T("🔄 Auto-Loop", "🔄 Auto-Loop"), new Vector2(btnWidth, 28)))
            {
                autoQueue.StartLoop();
            }
            ImGui.PopStyleColor();
        }

        ImGui.EndChild();
    }

    private void DrawFullView()
    {
        // 1. Status Banner Card
        DrawStatusBanner();

        ImGui.Spacing();

        // 2. Main Control Buttons (Power & Auto-Loop Farm)
        DrawMainActionButtons();

        ImGui.Spacing();

        // 3. Target Word Display Card
        DrawTargetWordCard();

        ImGui.Spacing();

        // 4. Speed Sliders & Presets
        DrawSpeedSection();

        ImGui.Spacing();

        // 5. Essential Options
        DrawOptionsSection();

        ImGui.Spacing();

        // 6. History
        if (ImGui.CollapsingHeader(T("📜 Últimas Palavras Digitadas", "📜 Typed Words History")))
        {
            ImGui.BeginChild("###HistoryBox", new Vector2(-1, 95), true);
            if (autoTyper.History.Count == 0)
            {
                ImGui.TextDisabled(T("Nenhuma palavra digitada ainda nesta sessão...", "No words typed yet this session..."));
            }
            else
            {
                foreach (var item in autoTyper.History)
                {
                    ImGui.BulletText(item);
                }
            }
            ImGui.EndChild();
        }
    }

    private void DrawStatusBanner()
    {
        var height = config.AutoLoopEnabled ? 56f : 44f;
        ImGui.PushStyleColor(ImGuiCol.ChildBg, new Vector4(0.1f, 0.12f, 0.16f, 0.9f));
        ImGui.BeginChild("###StatusBanner", new Vector2(-1, height), true);

        if (config.Enabled)
        {
            if (autoTyper.IsCurrentlyForbiddenCast)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(1.0f, 0.45f, 0.1f, 1.0f));
                ImGui.TextUnformatted(T($"● [PAUSADO] CAST PROIBIDO ({autoTyper.ActiveForbiddenCastName ?? "Gaze"}) [{autoTyper.ForbiddenCastRemainingMs}ms]",
                                       $"● [PAUSED] FORBIDDEN CAST ({autoTyper.ActiveForbiddenCastName ?? "Gaze"}) [{autoTyper.ForbiddenCastRemainingMs}ms]"));
            }
            else if (autoTyper.IsCurrentlyLetterlocked)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(1.0f, 0.35f, 0.35f, 1.0f));
                ImGui.TextUnformatted(T("● [PAUSADO] LETTERLOCK ATIVO", "● [PAUSED] LETTERLOCK ACTIVE"));
            }
            else if (autoTyper.IsCurrentlyGazeHolding)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(1.0f, 0.75f, 0.2f, 1.0f));
                ImGui.TextUnformatted(T($"● [PAUSADO] GAZE ATIVO ({autoTyper.CurrentGazeSpell ?? "Cursed Gaze"})", $"● [PAUSED] GAZE ACTIVE ({autoTyper.CurrentGazeSpell ?? "Cursed Gaze"})"));
            }
            else
            {
                ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(0.2f, 1.0f, 0.45f, 1.0f));
                ImGui.TextUnformatted(T("● [ATIVO - MOTOR SAUCY]", "● [ACTIVE - SAUCY ENGINE]"));
            }
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(0.65f, 0.65f, 0.65f, 1.0f));
            ImGui.TextUnformatted(T("○ [DESATIVADO]", "○ [DISABLED]"));
        }
        ImGui.PopStyleColor();

        ImGui.SameLine();
        ImGui.TextDisabled($"|  {autoTyper.CurrentStatus}");

        if (config.AutoLoopEnabled)
        {
            var remainingStr = config.InfiniteLoops ? T("Infinito", "Infinite") : $"{config.RemainingLoops} {T("restantes", "remaining")}";
            ImGui.TextColored(new Vector4(0.2f, 0.85f, 1.0f, 1.0f), $"🔄 {T("FARM", "FARM")}: {autoQueue.StatusText}  |  {T("Partidas", "Runs")}: {config.CompletedLoops} ({remainingStr})");
        }

        ImGui.EndChild();
        ImGui.PopStyleColor();
    }

    private void DrawMainActionButtons()
    {
        var btnWidth = (ImGui.GetContentRegionAvail().X - 8f) / 2f;

        // Big Main Toggle Button
        if (config.Enabled)
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.85f, 0.22f, 0.22f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.95f, 0.32f, 0.32f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.7f, 0.15f, 0.15f, 1.0f));
            if (ImGui.Button(T("⏹ DESLIGAR", "⏹ STOP TYPER"), new Vector2(btnWidth, 44)))
            {
                config.Enabled = false;
                config.Save();
            }
            ImGui.PopStyleColor(3);
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.12f, 0.68f, 0.32f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.18f, 0.78f, 0.40f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.08f, 0.55f, 0.25f, 1.0f));
            if (ImGui.Button(T("▶ LIGAR DIGITAÇÃO", "▶ START TYPER"), new Vector2(btnWidth, 44)))
            {
                config.Enabled = true;
                config.Save();
            }
            ImGui.PopStyleColor(3);
        }

        ImGui.SameLine();

        // Auto-Loop Quick Toggle Button
        if (config.AutoLoopEnabled)
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.85f, 0.22f, 0.22f, 0.85f));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.95f, 0.32f, 0.32f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.7f, 0.15f, 0.15f, 1.0f));
            if (ImGui.Button(T("⏹ PARAR FARM", "⏹ STOP FARM"), new Vector2(btnWidth, 44)))
            {
                autoQueue.StopLoop();
            }
            ImGui.PopStyleColor(3);
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.15f, 0.52f, 0.82f, 0.9f));
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.22f, 0.62f, 0.92f, 1.0f));
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.1f, 0.42f, 0.72f, 1.0f));
            if (ImGui.Button(T("🔄 AUTO-LOOP FARM", "🔄 AUTO-LOOP FARM"), new Vector2(btnWidth, 44)))
            {
                autoQueue.StartLoop();
            }
            ImGui.PopStyleColor(3);
        }

        // Loop Mode Selector: Solo / Party Leader vs Group / No Party Leader
        var isSoloOrLeader = config.IsPartyLeaderOrSolo;

        ImGui.PushStyleColor(ImGuiCol.Button, isSoloOrLeader ? new Vector4(0.18f, 0.55f, 0.85f, 0.95f) : new Vector4(0.20f, 0.22f, 0.28f, 0.75f));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, isSoloOrLeader ? new Vector4(0.24f, 0.62f, 0.92f, 1.0f) : new Vector4(0.28f, 0.31f, 0.38f, 0.9f));
        if (ImGui.Button(isSoloOrLeader ? "✓ Solo / Party Leader" : "Solo / Party Leader", new Vector2(btnWidth, 28)))
        {
            config.IsPartyLeaderOrSolo = true;
            config.Save();
        }
        ImGui.PopStyleColor(2);
        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip(T("Modo Solo ou Líder do Grupo:\nClica no NPC Keybound Registrar, puxa a fila, aceita o Commence, joga e sai.",
                               "Solo or Party Leader mode:\nInteracts with the Keybound Registrar NPC, queues up, accepts Commence, plays, and exits."));
        }

        ImGui.SameLine();

        ImGui.PushStyleColor(ImGuiCol.Button, !isSoloOrLeader ? new Vector4(0.18f, 0.55f, 0.85f, 0.95f) : new Vector4(0.20f, 0.22f, 0.28f, 0.75f));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, !isSoloOrLeader ? new Vector4(0.24f, 0.62f, 0.92f, 1.0f) : new Vector4(0.28f, 0.31f, 0.38f, 0.9f));
        if (ImGui.Button(!isSoloOrLeader ? "✓ Group / No Party Leader" : "Group / No Party Leader", new Vector2(btnWidth, 28)))
        {
            config.IsPartyLeaderOrSolo = false;
            config.Save();
        }
        ImGui.PopStyleColor(2);
        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip(T("Modo Grupo (Sem Líder):\nNÃO fala com o NPC! Apenas aguarda o líder puxar a fila, clica em Commence, joga e clica em Exit.",
                               "Group (Not Party Leader) mode:\nDoes NOT interact with the NPC! Waits for party leader to queue, clicks Commence, plays, and clicks Exit."));
        }
    }

    private void DrawTargetWordCard()
    {
        ImGui.PushStyleColor(ImGuiCol.ChildBg, new Vector4(0.12f, 0.14f, 0.18f, 0.75f));
        ImGui.BeginChild("###DetectedWordCard", new Vector2(-1, 56), true);

        if (!string.IsNullOrWhiteSpace(autoTyper.LastDetectedWord))
        {
            ImGui.TextColored(new Vector4(1.0f, 0.92f, 0.35f, 1.0f), $"{T("ALVO ATUAL", "TARGET")}: {autoTyper.LastDetectedWord}");
            ImGui.TextDisabled($"{T("Tamanho", "Length")}: {autoTyper.LastDetectedWord.Length} {T("letras", "chars")}  |  {T("Palavras digitadas", "Words typed")}: {autoTyper.TotalWordsTyped}");
        }
        else
        {
            ImGui.TextDisabled(T("Aguardando próximo monstro ou wave...", "Waiting for next monster or wave..."));
            ImGui.TextDisabled($"{T("Palavras digitadas na sessão", "Words typed in session")}: {autoTyper.TotalWordsTyped}");
        }

        ImGui.EndChild();
        ImGui.PopStyleColor();
    }

    private void DrawSpeedSection()
    {
        ImGui.TextColored(new Vector4(0.35f, 0.85f, 1.0f, 1.0f), T("⚡ Velocidade de Digitação (Sliders)", "⚡ Typing Speed (Sliders)"));
        ImGui.Separator();

        ImGui.TextDisabled(T("Mova o slider para diminuir ou aumentar a velocidade (ms por letra):",
                             "Move slider to decrease or increase typing speed (ms per character):"));

        var minCharDelay = config.MinCharDelayMs;
        if (ImGui.SliderInt(T("Velocidade Mínima (ms)###MinDelay", "Min Delay (ms)###MinDelay"), ref minCharDelay, 5, 400))
        {
            config.MinCharDelayMs = minCharDelay;
            if (config.MaxCharDelayMs < minCharDelay) config.MaxCharDelayMs = minCharDelay;
            config.Save();
        }

        var maxCharDelay = config.MaxCharDelayMs;
        if (ImGui.SliderInt(T("Velocidade Máxima (ms)###MaxDelay", "Max Delay (ms)###MaxDelay"), ref maxCharDelay, 5, 400))
        {
            config.MaxCharDelayMs = Math.Max(config.MinCharDelayMs, maxCharDelay);
            config.Save();
        }

        var currentAvg = (config.MinCharDelayMs + config.MaxCharDelayMs) / 2;
        var estWpm = currentAvg > 0 ? (12000 / currentAvg) : 999;
        ImGui.TextColored(new Vector4(0.35f, 0.85f, 1.0f, 1.0f), $"{T("Ritmo Estimado", "Estimated Speed")}: ~{estWpm} WPM ({config.MinCharDelayMs} - {config.MaxCharDelayMs} ms/letra)");

        ImGui.Spacing();
        var btnWidth = (ImGui.GetContentRegionAvail().X - 18f) / 4f;

        if (ImGui.Button($"{T("Humano", "Human")}\n(80 WPM)", new Vector2(btnWidth, 38)))
        {
            config.MinCharDelayMs = 80;
            config.MaxCharDelayMs = 130;
            config.Save();
        }
        ImGui.SameLine();
        if (ImGui.Button($"{T("Rápido", "Fast")}\n(140 WPM)", new Vector2(btnWidth, 38)))
        {
            config.MinCharDelayMs = 40;
            config.MaxCharDelayMs = 70;
            config.Save();
        }
        ImGui.SameLine();
        if (ImGui.Button($"{T("Pro", "Pro")}\n(200 WPM)", new Vector2(btnWidth, 38)))
        {
            config.MinCharDelayMs = 18;
            config.MaxCharDelayMs = 30;
            config.Save();
        }
        ImGui.SameLine();
        if (ImGui.Button($"{T("Turbo", "Turbo")}\n(Inst.)", new Vector2(btnWidth, 38)))
        {
            config.MinCharDelayMs = 5;
            config.MaxCharDelayMs = 12;
            config.Save();
        }
    }

    private void DrawOptionsSection()
    {
        ImGui.TextColored(new Vector4(0.35f, 0.85f, 1.0f, 1.0f), T("🛡️ Opções Essenciais", "🛡️ Essential Options"));
        ImGui.Separator();

        var respectForbidden = config.RespectForbiddenCasts;
        if (ImGui.Checkbox(T("Pausar em Casts Proibidos (Cursed Gaze & Sensory Jammer)", "Pause on Forbidden Casts (Cursed Gaze & Sensory Jammer)"), ref respectForbidden))
        {
            config.RespectForbiddenCasts = respectForbidden;
            config.Save();
        }

        var prioritizeBarrier = config.PrioritizeBarrier;
        if (ImGui.Checkbox(T("Priorizar Barreira de Proteção (Escudo da equipe)", "Prioritize Shield Barrier (Party shield first)"), ref prioritizeBarrier))
        {
            config.PrioritizeBarrier = prioritizeBarrier;
            config.Save();
        }

        var infinite = config.InfiniteLoops;
        if (ImGui.Checkbox(T("Auto-Loop Infinito (Farma continuamente sem parar)", "Infinite Auto-Loop (Farm non-stop)"), ref infinite))
        {
            config.InfiniteLoops = infinite;
            config.Save();
        }

        if (!config.InfiniteLoops)
        {
            ImGui.SameLine();
            var loops = config.RemainingLoops;
            ImGui.SetNextItemWidth(120);
            if (ImGui.InputInt(T("Partidas restantes", "Remaining runs"), ref loops))
            {
                config.RemainingLoops = Math.Max(1, loops);
                config.LoopCount = config.RemainingLoops;
                config.Save();
            }
        }
    }

    private static void DrawSupportSplitPill(string id, Vector2 size, string tooltipText, Action onPatreon, Action onKofi)
    {
        var pos = ImGui.GetCursorScreenPos();
        var halfH = MathF.Floor(size.Y * 0.5f);
        var botH = size.Y - halfH;
        var dl = ImGui.GetWindowDrawList();
        var rounding = MathF.Min(7f, halfH * 0.55f);

        ImGui.BeginGroup();
        var patreonClicked = ImGui.InvisibleButton($"##{id}_patreon", new Vector2(size.X, halfH));
        var patreonHovered = ImGui.IsItemHovered();
        var patreonActive = ImGui.IsItemActive();

        ImGui.SetCursorScreenPos(new Vector2(pos.X, pos.Y + halfH));
        var kofiClicked = ImGui.InvisibleButton($"##{id}_kofi", new Vector2(size.X, botH));
        var kofiHovered = ImGui.IsItemHovered();
        var kofiActive = ImGui.IsItemActive();
        ImGui.EndGroup();

        var patreonCol = patreonActive
            ? ImGui.GetColorU32(new Vector4(0.38f, 0.16f, 0.78f, 1f))
            : patreonHovered
                ? ImGui.GetColorU32(new Vector4(0.58f, 0.33f, 1.00f, 1f))
                : ImGui.GetColorU32(new Vector4(0.49f, 0.23f, 0.93f, 1f));

        var kofiCol = kofiActive
            ? ImGui.GetColorU32(new Vector4(0.84f, 0.70f, 0.04f, 1f))
            : kofiHovered
                ? ImGui.GetColorU32(new Vector4(1.00f, 0.90f, 0.30f, 1f))
                : ImGui.GetColorU32(new Vector4(0.96f, 0.82f, 0.09f, 1f));

        dl.AddRectFilled(pos, new Vector2(pos.X + size.X, pos.Y + halfH), patreonCol, rounding, ImDrawFlags.RoundCornersTop);
        dl.AddRectFilled(new Vector2(pos.X, pos.Y + halfH), new Vector2(pos.X + size.X, pos.Y + size.Y), kofiCol, rounding, ImDrawFlags.RoundCornersBottom);
        dl.AddLine(new Vector2(pos.X, pos.Y + halfH), new Vector2(pos.X + size.X, pos.Y + halfH), ImGui.GetColorU32(new Vector4(0f, 0f, 0f, 0.22f)), 1f);

        var font = ImGui.GetFont();
        var fontSize = ImGui.GetFontSize() * 0.82f;
        var white = ImGui.GetColorU32(new Vector4(1f, 1f, 1f, 1f));
        var scaleRatio = fontSize / ImGui.GetFontSize();

        var pSize = ImGui.CalcTextSize("Patreon") * scaleRatio;
        dl.AddText(font, fontSize, new Vector2(pos.X + (size.X - pSize.X) * 0.5f, pos.Y + (halfH - pSize.Y) * 0.5f), white, "Patreon");

        var kSize = ImGui.CalcTextSize("Ko-Fi") * scaleRatio;
        var darkText = ImGui.GetColorU32(new Vector4(0.09f, 0.04f, 0.15f, 1f));
        dl.AddText(font, fontSize, new Vector2(pos.X + (size.X - kSize.X) * 0.5f, pos.Y + halfH + (botH - kSize.Y) * 0.5f), darkText, "Ko-Fi");

        if (patreonHovered || kofiHovered)
        {
            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(12f, 8f));
            ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 6f);
            ImGui.PushStyleColor(ImGuiCol.PopupBg, new Vector4(0.08f, 0.08f, 0.11f, 0.96f));
            ImGui.PushStyleColor(ImGuiCol.Border, new Vector4(1f, 1f, 1f, 0.16f));
            ImGui.BeginTooltip();
            ImGui.TextUnformatted(tooltipText);
            ImGui.EndTooltip();
            ImGui.PopStyleColor(2);
            ImGui.PopStyleVar(2);
        }

        if (patreonClicked) onPatreon();
        if (kofiClicked) onKofi();
    }

    public void Dispose()
    {
    }
}
