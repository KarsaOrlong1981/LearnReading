
namespace LioLerntLesen.Controls
{
    public class StarRatingView : ContentView
    {
        public static readonly BindableProperty TextProperty =
            BindableProperty.Create(
                nameof(Text),
                typeof(string),
                typeof(StarRatingView),
                string.Empty,
                propertyChanged: OnTextChanged);

        public static readonly BindableProperty StarCountProperty =
            BindableProperty.Create(
                nameof(StarCount),
                typeof(int),
                typeof(StarRatingView),
                0,
                propertyChanged: OnStarCountChanged);

        public static readonly BindableProperty StarImageSizeProperty =
            BindableProperty.Create(
                nameof(StarImageSize),
                typeof(double),
                typeof(StarRatingView),
                28.0,
                propertyChanged: OnStarImageSizeChanged);

        public static readonly BindableProperty RootHeightRequestProperty =
            BindableProperty.Create(
                nameof(RootHeightRequest),
                typeof(double),
                typeof(StarRatingView),
                80.0,
                propertyChanged: OnRootHeightRequestChanged);

        public static readonly BindableProperty RootWidthRequestProperty =
            BindableProperty.Create(
                nameof(RootWidthRequest),
                typeof(double),
                typeof(StarRatingView),
                300.0,
                propertyChanged: OnRootWidthRequestChanged);

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        public int StarCount
        {
            get => (int)GetValue(StarCountProperty);
            set => SetValue(StarCountProperty, value);
        }

        public double StarImageSize
        {
            get => (double)GetValue(StarImageSizeProperty);
            set => SetValue(StarImageSizeProperty, value);
        }

        public double RootHeightRequest
        {
            get => (double)GetValue(RootHeightRequestProperty);
            set => SetValue(RootHeightRequestProperty, value);
        }

        public double RootWidthRequest
        {
            get => (double)GetValue(RootWidthRequestProperty);
            set => SetValue(RootWidthRequestProperty, value);
        }

        public StarRatingView()
        {
            Build();
        }

        private Border rootBorder;
        private Label label;
        private HorizontalStackLayout starsLayout;

        private void Build()
        {
            var grid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                Padding = 8
            };

            label = new Label
            {
                FontSize = 24,
                TextColor = Colors.Black,
                FontFamily = "MinecraftStandardBold",
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            };

            grid.Add(label, 0, 0);

            starsLayout = new HorizontalStackLayout
            {
                Spacing = 4,
                VerticalOptions = LayoutOptions.Center
            };

            for (int i = 1; i <= 5; i++)
            {
                starsLayout.Add(CreateStar(i <= StarCount));
            }

            grid.Add(starsLayout, 1, 0);

            rootBorder = new Border
            {
                StrokeThickness = 5,
                HeightRequest = RootHeightRequest,
                WidthRequest = RootWidthRequest,
                Stroke = Colors.Black,
                BackgroundColor = Colors.White,
                Margin = new Thickness(8),
                Content = grid
            };

            Content = rootBorder;
        }

        private View CreateStar(bool isFilled)
        {
            return new Image
            {
                WidthRequest = StarImageSize,
                HeightRequest = StarImageSize,
                Source = isFilled ? "star_filled.png" : "star_empty.png",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
        }

        private static void OnTextChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is StarRatingView view)
            {
                view.label.Text = (string)newValue;
            }
        }

        private static void OnStarCountChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is StarRatingView view && view.starsLayout != null)
            {
                view.starsLayout.Children.Clear();
                for (int i = 1; i <= 5; i++)
                {
                    view.starsLayout.Add(view.CreateStar(i <= (int)newValue));
                }
            }
        }

        private static void OnStarImageSizeChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is StarRatingView view && view.starsLayout != null)
            {
                foreach (var child in view.starsLayout.Children)
                {
                    if (child is Image img)
                    {
                        img.WidthRequest = (double)newValue;
                        img.HeightRequest = (double)newValue;
                    }
                }
            }
        }

        private static void OnRootHeightRequestChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is StarRatingView view && view.rootBorder != null)
            {
                view.rootBorder.HeightRequest = (double)newValue;
            }
        }

        private static void OnRootWidthRequestChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is StarRatingView view && view.rootBorder != null)
            {
                view.rootBorder.WidthRequest = (double)newValue;
            }
        }
    }
}
