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
        body.Add(ModeCard("⚡", "다이렉트 연결", "공유기 없이 서버와 클라이언트를 직접 연결합니다.", "직접 연결 시작", () => SetStatus("다이렉트 연결 환경을 선택했습니다.")));
        body.Add(ModeCard("⌂", "공유기 연결", "같은 공유기에 연결된 서버와 여러 클라이언트를 관리합니다.", "공유기 환경 시작", () => SetStatus("공유기 연결 환경을 선택했습니다.")));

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

    void SetStatus(string message) => DisplayAlert("이지부트", message + "\n현재는 화면 동작 확인용이며 네트워크 기능은 다음 단계에서 구현합니다.", "확인");
}