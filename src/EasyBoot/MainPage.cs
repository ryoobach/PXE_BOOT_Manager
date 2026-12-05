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
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 12
        };
        var mark = new Border
        {
            WidthRequest = 50, HeightRequest = 50, BackgroundColor = Colors.White,
            Stroke = Color.FromArgb("#DCE6F2"), StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Padding = 4, Content = new Image { Source = "app_icon_image.png", Aspect = Aspect.AspectFit }
        };
        var heading = new Label
        {
            Text = "Easy PXE Boot", FontSize = 23, FontAttributes = FontAttributes.Bold,
            TextColor = navy, VerticalOptions = LayoutOptions.Center
        };
        var helpButton = new Button
        {
            Text = "?", FontSize = 22, FontAttributes = FontAttributes.Bold,
            WidthRequest = 42, HeightRequest = 42, Padding = 0,
            CornerRadius = 21, BackgroundColor = Colors.White, TextColor = navy,
            BorderColor = Color.FromArgb("#DCE6F2"), BorderWidth = 1,
            VerticalOptions = LayoutOptions.Center
        };
        helpButton.Clicked += async (_, _) => await ShowAboutAsync();
        header.Add(mark);
        header.Add(heading, 1);
        header.Add(helpButton, 2);
        body.Add(header);

        var modeTabs = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) },
            ColumnSpacing = 10
        };
        var directTab = CreateModeTab("direct_connect.png", "다이렉트 연결");
        var routerTab = CreateModeTab("router_ports.png", "공유기 연결");
        modeTabs.Add(directTab);
        modeTabs.Add(routerTab, 1);

        var directPanel = new VerticalStackLayout { Spacing = 10, IsVisible = true };
        var routerPanel = new VerticalStackLayout { Spacing = 12, IsVisible = false };

        void SelectMode(bool direct)
        {
            directMode = direct;
            StyleModeTab(directTab, direct);
            StyleModeTab(routerTab, !direct);
            directPanel.IsVisible = direct;
            routerPanel.IsVisible = !direct;
            if (connectButton != null)
                connectButton.Text = "연결 시작";
            if (directHelpCard != null)
                directHelpCard.IsVisible = direct;
        }

        directTab.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => SelectMode(true)) });
        routerTab.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => SelectMode(false)) });
        body.Add(modeTabs);
        body.Add(directPanel);
        body.Add(routerPanel);
        SelectMode(true);

        // 다이렉트 연결은 서버 1대와 클라이언트 1대만 표시한다.
        var directSummary = new Border
        {
            BackgroundColor = Colors.White,
            Stroke = Color.FromArgb("#E0E8F1"),
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Padding = new Thickness(18, 22),
            Content = new VerticalStackLayout
            {
                Spacing = 12,
                Children =
                {
                    new Label
                    {
                        Text = "서버 1대  ↔  클라이언트 1대",
                        FontSize = 19, FontAttributes = FontAttributes.Bold,
                        TextColor = navy, HorizontalTextAlignment = TextAlignment.Center
                    },
                    new Label
                    {
                        Text = "랜 케이블로 두 장치를 직접 연결합니다.",
                        FontSize = 13, TextColor = muted,
                        HorizontalTextAlignment = TextAlignment.Center
                    }
                }
            }
        };
        directPanel.Add(directSummary);

        // 부팅 이미지 선택: 파일 브라우저로 ISO/WIM을 지정한다.
        var imagePathLabel = new Label
        {
            Text = "선택된 부팅 이미지가 없습니다.",
            FontSize = 12, TextColor = muted,
            LineBreakMode = LineBreakMode.MiddleTruncation,
            VerticalOptions = LayoutOptions.Center
        };
        selectedBootImageLabel = imagePathLabel;
        var browseButton = new Button
        {
            Text = "파일 찾기", FontSize = 13, FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White, BackgroundColor = blue,
            CornerRadius = 9, HeightRequest = 42, WidthRequest = 104
        };
        browseButton.Clicked += async (_, _) =>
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
                imagePathLabel.Text = file.FileName;
                imagePathLabel.TextColor = ink;
                AppLogger.Info($"Direct boot image selected: {file.FileName}");
            }
            catch (Exception ex)
            {
                AppLogger.Error("Boot image selection failed.", ex);
                await DisplayAlert("파일 선택 실패", ex.Message, "확인");
            }
        };
        var imagePickerRow = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 10,
            VerticalOptions = LayoutOptions.Center
        };
        imagePickerRow.Add(new Border
        {
            BackgroundColor = Colors.White, Stroke = Color.FromArgb("#DCE6F2"),
            StrokeShape = new RoundRectangle { CornerRadius = 9 },
            Padding = new Thickness(12, 8), HeightRequest = 42,
            Content = imagePathLabel
        });
        imagePickerRow.Add(browseButton, 1);
        directPanel.Add(new Label
        {
            Text = "부팅 이미지", FontSize = 15, FontAttributes = FontAttributes.Bold,
            TextColor = ink
        });
        directPanel.Add(imagePickerRow);

        directHelp = new Label
        {
            Text = "자동 설정 안내\\n① 서버 네트워크 어댑터를 확인합니다.\\n② 서버 IP를 192.168.10.1로 설정합니다.\\n③ DHCP가 클라이언트에 192.168.10.10부터 주소를 할당하도록 준비합니다.\\n④ 선택한 ISO/WIM 부팅 이미지를 등록하고 클라이언트의 부팅 요청을 기다립니다.\\n\\n연결을 중지하면 프로그램이 변경한 네트워크 설정을 원래 상태로 복원하도록 설계합니다.",
            FontSize = 12, TextColor = muted, LineHeight = 1.25,
            LineBreakMode = LineBreakMode.WordWrap
        };

        // 공유기 환경에서는 여러 서버와 클라이언트를 개별 관리한다.
        routerPanel.Add(SectionTitle("서버"));
        var serverList = new VerticalStackLayout { Spacing = 8 };
        foreach (var serverName in new[] { "S1", "S2" })
        {
            var serverCheck = new CheckBox { IsChecked = true, Color = blue, VerticalOptions = LayoutOptions.Center };
            var serverLabel = new Label
            {
                Text = serverName, FontSize = 14, FontAttributes = FontAttributes.Bold,
                TextColor = ink, WidthRequest = 34, VerticalOptions = LayoutOptions.Center
            };
            var serverState = new Label
            {
                Text = "대기", FontSize = 11, TextColor = muted,
                HorizontalTextAlignment = TextAlignment.Center, VerticalOptions = LayoutOptions.Center
            };
            var serverConnect = CreateRowActionButton("연결", blue);
            var serverDisconnect = CreateRowActionButton("연결 해제", Color.FromArgb("#64748B"));
            serverConnect.Clicked += async (_, _) => await SetStatus($"{serverName} 서버 연결 버튼을 선택했습니다.");
            serverDisconnect.Clicked += async (_, _) => await SetStatus($"{serverName} 서버 연결 해제 버튼을 선택했습니다.");
            var row = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Auto)
                },
                ColumnSpacing = 6
            };
            row.Add(serverCheck);
            row.Add(serverLabel, 1);
            row.Add(serverState, 2);
            row.Add(serverConnect, 3);
            row.Add(serverDisconnect, 4);
            serverList.Add(new Border
            {
                BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E0E8F1"),
                StrokeShape = new RoundRectangle { CornerRadius = 10 }, Padding = new Thickness(8, 4),
                Content = row
            });
        }
        routerPanel.Add(serverList);

        routerPanel.Add(SectionTitle("클라이언트"));
        var clientList = new VerticalStackLayout { Spacing = 8 };
        foreach (var clientName in new[] { "C1", "C2", "C3", "C4" })
        {
            var clientCheck = new CheckBox { IsChecked = true, Color = blue, VerticalOptions = LayoutOptions.Center };
            var clientLabel = new Label
            {
                Text = clientName, FontSize = 13, FontAttributes = FontAttributes.Bold,
                TextColor = ink, WidthRequest = 30, VerticalOptions = LayoutOptions.Center
            };
            var serverPicker = new Picker
            {
                Title = "서버",
                ItemsSource = new List<string> { "S1", "S2" },
                SelectedItem = clientName is "C1" or "C2" ? "S1" : "S2",
                FontSize = 12, WidthRequest = 112, VerticalOptions = LayoutOptions.Center
            };
            var clientState = new Label
            {
                Text = "대기", FontSize = 11, TextColor = muted,
                HorizontalTextAlignment = TextAlignment.Center, VerticalOptions = LayoutOptions.Center
            };
            var clientConnect = CreateRowActionButton("연결", blue);
            var clientDisconnect = CreateRowActionButton("연결 해제", Color.FromArgb("#64748B"));
            clientConnect.Clicked += async (_, _) => await SetStatus($"{clientName} 클라이언트 연결 버튼을 선택했습니다. 지정 서버: {serverPicker.SelectedItem}");
            clientDisconnect.Clicked += async (_, _) => await SetStatus($"{clientName} 클라이언트 연결 해제 버튼을 선택했습니다.");
            var row = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Auto)
                },
                ColumnSpacing = 5
            };
            row.Add(clientCheck);
            row.Add(clientLabel, 1);
            row.Add(serverPicker, 2);
            row.Add(clientState, 3);
            row.Add(clientConnect, 4);
            row.Add(clientDisconnect, 5);
            clientList.Add(new Border
            {
                BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E0E8F1"),
                StrokeShape = new RoundRectangle { CornerRadius = 10 }, Padding = new Thickness(6, 2),
                Content = row
            });
        }
        routerPanel.Add(clientList);

        var logButton = new Button
        {
            Text = "오류 로그 GitHub 전송", BackgroundColor = navy, TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold, CornerRadius = 10, HeightRequest = 44, FontSize = 14
        };
        logButton.Clicked += async (_, _) => await SendLogsAsync(logButton);
        body.Add(logButton);

        connectButton = new Button
        {
            Text = "연결 시작", BackgroundColor = blue, TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold, CornerRadius = 11, HeightRequest = 52, FontSize = 16
        };
        connectButton.Clicked += async (_, _) =>
        {
            var mode = directMode ? "다이렉트 연결" : "공유기 연결";
            await SetStatus($"{mode} 환경을 선택했습니다.");
        };
        body.Add(connectButton);
        if (directHelp != null)
        {
            directHelpCard = new Border
            {
                BackgroundColor = Color.FromArgb("#EEF4FB"),
                Stroke = Color.FromArgb("#D8E5F4"),
                StrokeShape = new RoundRectangle { CornerRadius = 11 },
                Padding = new Thickness(14, 12),
                Content = new VerticalStackLayout
                {
                    Spacing = 6,
                    Children =
                    {
                        new Label { Text = "다이렉트 연결 자동 설정 도움말", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = navy },
                        directHelp
                    }
                }
            };
            body.Add(directHelpCard);
        }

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