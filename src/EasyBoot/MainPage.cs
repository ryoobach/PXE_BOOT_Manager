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
    readonly VerticalStackLayout body = new() { Spacing = 16, Padding = new Thickness(22, 20) };
    bool directMode = true;
    Button? connectButton;
    Label? selectedBootImageLabel;
    Label? directHelp;
    Border? directHelpCard;

    public MainPage()
    {
        Title = string.Empty;
        NavigationPage.SetHasNavigationBar(this, false);
        BackgroundColor = Color.FromArgb("#F4F7FB");

        var header = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
            ColumnSpacing = 12
        };
        header.Add(new Border
        {
            WidthRequest = 50, HeightRequest = 50, BackgroundColor = Colors.White,
            Stroke = Color.FromArgb("#DCE6F2"), StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Padding = 4, Content = new Image { Source = "app_icon_image.png", Aspect = Aspect.AspectFit }
        });
        header.Add(new Label
        {
            Text = "Easy PXE Boot", FontSize = 23, FontAttributes = FontAttributes.Bold,
            TextColor = navy, VerticalOptions = LayoutOptions.Center
        }, 1);
        var aboutButton = new Button
        {
            Text = "?", FontSize = 22, FontAttributes = FontAttributes.Bold,
            WidthRequest = 42, HeightRequest = 42, Padding = 0, CornerRadius = 21,
            BackgroundColor = Colors.White, TextColor = navy,
            BorderColor = Color.FromArgb("#DCE6F2"), BorderWidth = 1
        };
        aboutButton.Clicked += async (_, _) => await ShowAboutAsync();
        header.Add(aboutButton, 2);
        body.Add(header);

        var tabs = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 10
        };
        var directTab = CreateModeTab("direct_connect.png", "다이렉트 연결");
        var routerTab = CreateModeTab("router_ports.png", "공유기 연결");
        tabs.Add(directTab);
        tabs.Add(routerTab, 1);
        body.Add(tabs);

        var directPanel = new VerticalStackLayout { Spacing = 10, IsVisible = true };
        var routerPanel = new VerticalStackLayout { Spacing = 10, IsVisible = false };

        Border CreateClientRow(string clientName, string serverName, bool direct, IReadOnlyList<string> images)
        {
            var name = new Label
            {
                Text = clientName, FontSize = 13, FontAttributes = FontAttributes.Bold,
                TextColor = navy, VerticalOptions = LayoutOptions.Center,
                HorizontalTextAlignment = TextAlignment.Center
            };
            View imageControl;
            if (direct)
            {
                var imageName = new Label
                {
                    Text = "부팅 이미지 선택", FontSize = 11, TextColor = muted,
                    LineBreakMode = LineBreakMode.MiddleTruncation, VerticalOptions = LayoutOptions.Center
                };
                var browse = new Button
                {
                    Text = "찾기", FontSize = 11, HeightRequest = 31, WidthRequest = 52,
                    Padding = 2, CornerRadius = 7, BackgroundColor = pale, TextColor = navy
                };
                browse.Clicked += async (_, _) =>
                {
                    try
                    {
                        var file = await FilePicker.Default.PickAsync(new PickOptions
                        {
                            PickerTitle = "부팅 이미지 선택 (ISO / WIM)",
                            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                            {
                                [DevicePlatform.WinUI] = new[] { ".iso", ".wim" }
                            })
                        });
                        if (file == null) return;
                        imageName.Text = file.FileName;
                        imageName.TextColor = ink;
                        AppLogger.Info($"Direct boot image selected for {clientName}: {file.FileName}");
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"Boot image selection failed for {clientName}.", ex);
                        await DisplayAlert("파일 선택 실패", ex.Message, "확인");
                    }
                };
                var pickerRow = new Grid
                {
                    ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
                    ColumnSpacing = 4
                };
                pickerRow.Add(imageName);
                pickerRow.Add(browse, 1);
                imageControl = pickerRow;
            }
            else
            {
                var picker = new Picker
                {
                    Title = "부팅 이미지 선택", ItemsSource = images.ToList(),
                    FontSize = 11, VerticalOptions = LayoutOptions.Center
                };
                if (images.Count > 0) picker.SelectedIndex = 0;
                imageControl = picker;
            }

            var connect = CreateRowActionButton("연결", blue);
            var disconnect = CreateRowActionButton("연결 해제", navy);
            connect.Clicked += async (_, _) =>
            {
                AppLogger.Info($"Client connection requested: server={serverName}, client={clientName}");
                await DisplayAlert("연결 요청", $"{serverName}의 {clientName} 연결 요청입니다.\n실제 PXE 네트워크 연결 기능은 아직 구현되지 않았습니다.", "확인");
            };
            disconnect.Clicked += async (_, _) =>
            {
                AppLogger.Info($"Client disconnect requested: server={serverName}, client={clientName}");
                await DisplayAlert("연결 해제 요청", $"{clientName}의 연결 해제 요청입니다.\n실제 PXE 네트워크 연결 기능은 아직 구현되지 않았습니다.", "확인");
            };

            var row = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(new GridLength(0.55, GridUnitType.Star)),
                    new ColumnDefinition(new GridLength(1.55, GridUnitType.Star)),
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Auto)
                },
                ColumnSpacing = 5
            };
            row.Add(name);
            row.Add(imageControl, 1);
            row.Add(connect, 2);
            row.Add(disconnect, 3);
            return new Border
            {
                BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E0E8F1"),
                StrokeShape = new RoundRectangle { CornerRadius = 9 },
                Padding = new Thickness(7, 4), Content = row
            };
        }

        Border CreateServerGroup(string serverName, IReadOnlyList<(string Client, IReadOnlyList<string> Images)> clients, bool direct)
        {
            var grid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(new GridLength(0.65, GridUnitType.Star)),
                    new ColumnDefinition(new GridLength(3.35, GridUnitType.Star))
                },
                ColumnSpacing = 8, RowSpacing = 7
            };
            for (var i = 0; i < clients.Count; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                if (i == 0)
                {
                    grid.Add(new Border
                    {
                        BackgroundColor = pale, Stroke = Color.FromArgb("#D8E5F4"),
                        StrokeShape = new RoundRectangle { CornerRadius = 9 },
                        Padding = new Thickness(5, 8),
                        Content = new Label
                        {
                            Text = serverName, FontSize = 14, FontAttributes = FontAttributes.Bold,
                            TextColor = navy, HorizontalTextAlignment = TextAlignment.Center,
                            VerticalTextAlignment = TextAlignment.Center
                        }
                    }, 0, i);
                }
                grid.Add(CreateClientRow(clients[i].Client, serverName, direct, clients[i].Images), 1, i);
            }
            return new Border
            {
                BackgroundColor = Color.FromArgb("#F8FAFD"), Stroke = Color.FromArgb("#E0E8F1"),
                StrokeShape = new RoundRectangle { CornerRadius = 11 },
                Padding = 8, Content = grid
            };
        }

        View HelpCard(string title, string content) => new Border
        {
            BackgroundColor = Color.FromArgb("#EEF4FB"), Stroke = Color.FromArgb("#D8E5F4"),
            StrokeShape = new RoundRectangle { CornerRadius = 11 }, Padding = new Thickness(14, 11),
            Content = new VerticalStackLayout
            {
                Spacing = 5,
                Children =
                {
                    new Label { Text = title, FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = navy },
                    new Label { Text = content, FontSize = 11, TextColor = muted, LineBreakMode = LineBreakMode.WordWrap }
                }
            }
        };

        directPanel.Add(CreateServerGroup("S1",
            new List<(string Client, IReadOnlyList<string> Images)> { ("C1", Array.Empty<string>()) }, true));
        directPanel.Add(HelpCard("다이렉트 연결 도움말",
            "① 서버와 클라이언트를 랜 케이블로 직접 연결합니다.\n② C1 행의 '찾기'에서 ISO/WIM 부팅 이미지를 선택합니다.\n③ C1 행 끝의 '연결'을 누릅니다. 연결 해제도 같은 행에서 실행합니다."));

        // 같은 서버의 이름은 첫 행에만 표시한다. 클라이언트는 한 행에서 이미지와 연결 동작을 관리한다.
        routerPanel.Add(CreateServerGroup("S1", new List<(string Client, IReadOnlyList<string> Images)>
        {
            ("C1", new[] { "boot2", "boot4" }),
            ("C2", new[] { "boot2", "boot4" })
        }, false));
        routerPanel.Add(CreateServerGroup("S2", new List<(string Client, IReadOnlyList<string> Images)>
        {
            ("C3", new[] { "boot1", "boot3" }),
            ("C4", new[] { "boot1", "boot3" })
        }, false));
        routerPanel.Add(HelpCard("공유기 연결 도움말",
            "① 각 클라이언트 행에서 해당 서버의 부팅 이미지를 선택합니다.\n② 연결할 클라이언트 행 끝의 '연결'을 누릅니다.\n③ 해제할 때는 같은 행의 '연결 해제'를 누릅니다.\n하단의 별도 전체 연결 버튼은 없습니다.\n현재 boot1~boot4는 화면 배치 확인용 예시이며, 실제 서버 검색과 이미지 목록 연동은 별도 구현이 필요합니다."));

        void SelectMode(bool direct)
        {
            directPanel.IsVisible = direct;
            routerPanel.IsVisible = !direct;
            StyleModeTab(directTab, direct);
            StyleModeTab(routerTab, !direct);
        }
        directTab.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => SelectMode(true)) });
        routerTab.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => SelectMode(false)) });
        body.Add(directPanel);
        body.Add(routerPanel);
        SelectMode(true);

        var logButton = new Button
        {
            Text = "오류 로그 GitHub 전송", BackgroundColor = navy, TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold, CornerRadius = 10, HeightRequest = 42, FontSize = 13
        };
        logButton.Clicked += async (_, _) => await SendLogsAsync(logButton);
        body.Add(logButton);

        Content = new ScrollView { Content = body };
    }

    Button CreateRowActionButton(string title, Color color) => new()
    {
        Text = title, FontSize = 10, FontAttributes = FontAttributes.Bold,
        TextColor = Colors.White, BackgroundColor = color,
        Padding = new Thickness(5, 0), WidthRequest = title == "연결 해제" ? 72 : 54,
        HeightRequest = 32, CornerRadius = 7,
        VerticalOptions = LayoutOptions.Center
    };

    Border CreateModeTab(string image, string title)
    {
        var content = new HorizontalStackLayout
        {
            Spacing = 8, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Image { Source = image, WidthRequest = 38, HeightRequest = 30, Aspect = Aspect.AspectFit },
                new Label { Text = title, FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = navy, VerticalOptions = LayoutOptions.Center }
            }
        };
        return new Border
        {
            HeightRequest = 58, Padding = new Thickness(8, 6),
            BackgroundColor = Colors.White, Stroke = Color.FromArgb("#DCE6F2"),
            StrokeThickness = 1, StrokeShape = new RoundRectangle { CornerRadius = 11 },
            Content = content
        };
    }

    void StyleModeTab(Border tab, bool selected)
    {
        tab.BackgroundColor = selected ? pale : Colors.White;
        tab.Stroke = selected ? blue : Color.FromArgb("#DCE6F2");
        tab.StrokeThickness = selected ? 2 : 1;
    }

    View SectionTitle(string text) => new Label
    {
        Text = text, FontSize = 16, FontAttributes = FontAttributes.Bold,
        TextColor = ink, Margin = new Thickness(2, 4, 0, 0)
    };

    async Task ShowAboutAsync()
    {
        var details = $"Easy PXE Boot\n버전 {AppInfo.Current.VersionString}\n개발일: 2026.12.05\nRyoo Jaesang & 최피디";
        await DisplayAlert("앱 정보", details, "닫기");
    }

    View SmallCard(string title, string count, string desc)
    {
        var stack = new VerticalStackLayout { Spacing = 5 };
        stack.Add(new Label { Text = title, FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = navy });
        stack.Add(new Label { Text = count, FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = blue });
        stack.Add(new Label { Text = desc, FontSize = 11, TextColor = muted });
        return new Border
        {
            BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E0E8F1"),
            StrokeShape = new RoundRectangle { CornerRadius = 14 }, Padding = 14, Content = stack
        };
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
                Padding = 24, Spacing = 16,
                Children =
                {
                    new Label
                    {
                        Text = "최초 1회 GitHub Fine-grained 토큰을 입력해 주세요. 저장소 ryoobach/PXE_BOOT_Manager의 Contents 권한을 Read and write로 설정해야 합니다. 토큰은 화면에 가려져 입력되며 기기의 보안 저장소에 보관됩니다.",
                        TextColor = ink, LineBreakMode = LineBreakMode.WordWrap
                    },
                    tokenEntry,
                    new HorizontalStackLayout { Spacing = 12, Children = { saveButton, cancelButton } }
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
                    "계속", "취소");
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
        await DisplayAlert("Easy PXE Boot", message + "\n현재는 화면 동작 확인용이며 네트워크 기능은 다음 단계에서 구현합니다.", "확인");
    }
}