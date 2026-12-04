using Microsoft.Maui.Controls.Shapes;
using EasyBoot.Diagnostics;

namespace EasyBoot;

public class MainPage : ContentPage
{
    readonly Color navy = Color.FromArgb("#14263D");
    readonly Color blue = Color.FromArgb("#2674D9");
    readonly Color pale = Color.FromArgb("#EAF2FC");
    readonly Color ink = Color.FromArgb("#172B43");
    readonly Color muted = Color.FromArgb("#718096");
    readonly VerticalStackLayout body = new() { Spacing = 16, Padding = new Thickness(20, 18) };

    public MainPage()
    {
        Title = "이지부트";
        BackgroundColor = Color.FromArgb("#F4F7FB");

        var header = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 12 };
        var mark = new Border { WidthRequest = 52, HeightRequest = 52, BackgroundColor = Colors.White, Stroke = Color.FromArgb("#DCE6F2"), StrokeShape = new RoundRectangle { CornerRadius = 14 }, Content = new Label { Text = "EB", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = blue, HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center } };
        var heading = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
        heading.Add(new Label { Text = "이지부트", FontSize = 25, FontAttributes = FontAttributes.Bold, TextColor = navy });
        heading.Add(new Label { Text = "복잡한 설정 없이, 간편하게 네트워크 부팅", FontSize = 12, TextColor = muted });
        header.Add(mark); header.Add(heading, 1);

        body.Add(header);
        body.Add(SectionTitle("어떤 환경에서 시작할까요?"));
        // 연결 환경은 한 번에 하나만 보이도록 탭으로 전환합니다.
        var modeTabs = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 8
        };
        var directTab = new Button
        {
            Text = "⚡  다이렉트 연결",
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 10,
            HeightRequest = 48
        };
        var routerTab = new Button
        {
            Text = "⌂  공유기 연결",
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 10,
            HeightRequest = 48
        };
        var modePanel = new VerticalStackLayout { Spacing = 0 };

        void SelectMode(bool direct)
        {
            directTab.BackgroundColor = direct ? blue : Colors.White;
            directTab.TextColor = direct ? Colors.White : navy;
            directTab.BorderColor = Color.FromArgb("#DCE6F2");
            directTab.BorderWidth = direct ? 0 : 1;
            routerTab.BackgroundColor = direct ? Colors.White : blue;
            routerTab.TextColor = direct ? navy : Colors.White;
            routerTab.BorderColor = Color.FromArgb("#DCE6F2");
            routerTab.BorderWidth = direct ? 1 : 0;

            modePanel.Children.Clear();
            modePanel.Children.Add(direct
                ? ModeCard("⚡", "다이렉트 연결", "공유기 없이 서버와 클라이언트를 직접 연결합니다.", "직접 연결 시작", () => SetStatus("다이렉트 연결 환경을 선택했습니다."))
                : ModeCard("⌂", "공유기 연결", "같은 공유기에 연결된 서버와 여러 클라이언트를 관리합니다.", "공유기 환경 시작", () => SetStatus("공유기 연결 환경을 선택했습니다.")));
        }

        directTab.Clicked += (_, _) => SelectMode(true);
        routerTab.Clicked += (_, _) => SelectMode(false);
        modeTabs.Add(directTab);
        modeTabs.Add(routerTab, 1);
        body.Add(modeTabs);
        body.Add(modePanel);
        SelectMode(true);

        body.Add(SectionTitle("부팅 구성"));
        var roles = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 12 };
        roles.Add(SmallCard("서버", "S1 · S2 · …", "부팅 서비스를 제공"));
        roles.Add(SmallCard("클라이언트", "C1 · C2 · …", "부팅할 장비를 선택"), 1);
        body.Add(roles);

        var status = new Border { BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E0E8F1"), StrokeShape = new RoundRectangle { CornerRadius = 14 }, Padding = 14 };
        var statusStack = new VerticalStackLayout { Spacing = 5 };
        statusStack.Add(new Label { Text = "간편 설정 원칙", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = ink });
        statusStack.Add(new Label { Text = "기본값으로 먼저 시작하고, 필요한 항목만 단계별로 설정합니다. 현재 화면은 인터페이스 시안이며 실제 네트워크 검색·부팅 기능은 아직 연결되지 않았습니다.", FontSize = 12, TextColor = muted, LineBreakMode = LineBreakMode.WordWrap });
        status.Content = statusStack;
        body.Add(status);

        var logButton = new Button
        {
            Text = "오류 로그 GitHub 전송",
            BackgroundColor = navy,
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 10,
            HeightRequest = 46,
            FontSize = 14
        };
        logButton.Clicked += async (_, _) => await SendLogsAsync(logButton);
        body.Add(logButton);

        var footer = new Label { Text = "Ryoo Jaesang & 최피디   ·   v0.01", FontSize = 11, TextColor = muted, HorizontalTextAlignment = TextAlignment.Center, Margin = new Thickness(0, 8, 0, 4) };
        body.Add(footer);

        Content = new ScrollView { Content = body };
    }

    View SectionTitle(string text) => new Label { Text = text, FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = ink, Margin = new Thickness(2, 4, 0, 0) };

    View ModeCard(string symbol, string title, string description, string buttonText, Action action)
    {
        var stack = new VerticalStackLayout { Spacing = 9 };
        var top = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 10 };
        top.Add(new Border { WidthRequest = 42, HeightRequest = 42, BackgroundColor = pale, StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 12 }, Content = new Label { Text = symbol, FontSize = 23, TextColor = blue, HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center } });
        var texts = new VerticalStackLayout { Spacing = 3, VerticalOptions = LayoutOptions.Center };
        texts.Add(new Label { Text = title, FontSize = 17, FontAttributes = FontAttributes.Bold, TextColor = navy });
        texts.Add(new Label { Text = description, FontSize = 12, TextColor = muted, LineBreakMode = LineBreakMode.WordWrap });
        top.Add(texts, 1); stack.Add(top);
        var button = new Button { Text = buttonText, BackgroundColor = blue, TextColor = Colors.White, FontAttributes = FontAttributes.Bold, CornerRadius = 10, HeightRequest = 44, FontSize = 14 };
        button.Clicked += (_, _) => action();
        stack.Add(button);
        return new Border { BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E0E8F1"), StrokeShape = new RoundRectangle { CornerRadius = 16 }, Padding = 15, Content = stack };
    }

    View SmallCard(string title, string count, string desc)
    {
        var stack = new VerticalStackLayout { Spacing = 5 };
        stack.Add(new Label { Text = title, FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = navy });
        stack.Add(new Label { Text = count, FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = blue });
        stack.Add(new Label { Text = desc, FontSize = 11, TextColor = muted });
        return new Border { BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E0E8F1"), StrokeShape = new RoundRectangle { CornerRadius = 14 }, Padding = 14, Content = stack };
    }

    async Task<string?> PromptForGitHubTokenAsync()
    {
        var completion = new TaskCompletionSource<string?>();
        var tokenEntry = new Entry
        {
            Placeholder = "GitHub Fine-grained 토큰",
            IsPassword = true,
            ClearButtonVisibility = ClearButtonVisibility.WhileEditing
        };
        var saveButton = new Button { Text = "저장", BackgroundColor = blue, TextColor = Colors.White };
        var cancelButton = new Button { Text = "취소" };
        var prompt = new ContentPage
        {
            Title = "GitHub 로그 전송 설정",
            BackgroundColor = Color.FromArgb("#F4F7FB"),
            Content = new VerticalStackLayout
            {
                Padding = 24,
                Spacing = 16,
                Children =
                {
                    new Label
                    {
                        Text = "최초 1회 GitHub Fine-grained 토큰을 입력해 주세요. 저장소 ryoobach/PXE_BOOT_Manager의 Contents 권한을 Read and write로 설정해야 합니다. 토큰은 화면에 가려져 입력되며 기기의 보안 저장소에 보관됩니다.",
                        TextColor = ink,
                        LineBreakMode = LineBreakMode.WordWrap
                    },
                    tokenEntry,
                    new HorizontalStackLayout
                    {
                        Spacing = 12,
                        Children = { saveButton, cancelButton }
                    }
                }
            }
        };
        saveButton.Clicked += async (_, _) =>
        {
            var value = tokenEntry.Text?.Trim();
            if (string.IsNullOrWhiteSpace(value))
            {
                await prompt.DisplayAlert("입력 필요", "GitHub 토큰을 입력해 주세요.", "확인");
                return;
            }
            await Navigation.PopModalAsync();
            completion.TrySetResult(value);
        };
        cancelButton.Clicked += async (_, _) =>
        {
            await Navigation.PopModalAsync();
            completion.TrySetResult(null);
        };
        await Navigation.PushModalAsync(new NavigationPage(prompt));
        return await completion.Task;
    }

    async Task SendLogsAsync(Button button)
    {
        try
        {
            AppLogger.Info("User requested diagnostic log upload.");
            var token = await GitHubLogUploader.GetSavedTokenAsync();
            if (string.IsNullOrWhiteSpace(token))
            {
                var consent = await DisplayAlert(
                    "공개 저장소 전송 안내",
                    "현재 PXE_BOOT_Manager 저장소는 공개 저장소입니다. 전송된 로그 파일은 인터넷 사용자에게 공개될 수 있습니다. 로그에서는 IP·MAC·이메일·인증정보를 가리지만, 민감한 정보가 포함되지 않도록 확인해 주세요.",
                    "계속",
                    "취소");
                if (!consent)
                    return;

                var entered = await PromptForGitHubTokenAsync();
                if (string.IsNullOrWhiteSpace(entered))
                    return;
                await GitHubLogUploader.SaveTokenAsync(entered);
            }

            button.IsEnabled = false;
            button.Text = "로그 전송 중...";
            var path = await GitHubLogUploader.UploadCurrentLogAsync();
            await DisplayAlert("전송 완료", $"로그가 GitHub에 저장되었습니다.\n{path}", "확인");
        }
        catch (Exception ex)
        {
            AppLogger.Error("Diagnostic log upload failed.", ex);
            await DisplayAlert("전송 실패", ex.Message, "확인");
        }
        finally
        {
            button.IsEnabled = true;
            button.Text = "오류 로그 GitHub 전송";
        }
    }

    async Task SetStatus(string message)
    {
        AppLogger.Info(message);
        await DisplayAlert("이지부트", message + "\n현재는 화면 동작 확인용이며 네트워크 기능은 다음 단계에서 구현합니다.", "확인");
    }
}