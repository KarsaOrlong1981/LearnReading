
using CommunityToolkit.Maui.Behaviors;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Diagnostics;

namespace LioLerntLesen.Controls
{
    public class DefaultEffectButton : ContentView
    {
        #region Bindable propertys

        public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(DefaultEffectButton), null);

        public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(DefaultEffectButton), null);

        public static readonly BindableProperty ButtonTextProperty =
           BindableProperty.Create(nameof(ButtonText), typeof(string), typeof(DefaultEffectButton), string.Empty);

        public static readonly BindableProperty ChangeTextColorProperty =
           BindableProperty.Create(nameof(ChangeTextColor), typeof(bool), typeof(DefaultEffectButton), false);

        public static readonly BindableProperty LabelFontSizeProperty =
            BindableProperty.Create(nameof(LabelFontSize), typeof(double), typeof(DefaultEffectButton), 12.0);

        public static readonly BindableProperty BorderHeightRequestProperty =
            BindableProperty.Create(nameof(BorderHeightRequest), typeof(double), typeof(DefaultEffectButton), 56.0);
        
        public double BorderHeightRequest
        {
            get => (double)GetValue(BorderHeightRequestProperty);
            set => SetValue(BorderHeightRequestProperty, value);
        }

        public double LabelFontSize
        {
            get => (double)GetValue(LabelFontSizeProperty);
            set => SetValue(LabelFontSizeProperty, value);
        }

        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        public object CommandParameter
        {
            get { return GetValue(CommandParameterProperty); }
            set { SetValue(CommandParameterProperty, value); }
        }

        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        public bool ChangeTextColor
        {
            get { return (bool)GetValue(ChangeTextColorProperty); }
            set { SetValue(ChangeTextColorProperty, value); }
        }

        #endregion 

        private readonly Border mainBorder;
        private readonly Label label;
        private readonly TouchBehavior touchBehavior;

        public DefaultEffectButton()
        {
            try
            {
                mainBorder = new Border
                {
                    BackgroundColor = Colors.White,
                    StrokeThickness = 5,
                    Stroke = Colors.Black,
                    //StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(4) },
                };

                label = new Label
                {
                    BackgroundColor = Colors.Transparent,
                    FontFamily = "MinecraftStandardBold",
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalTextAlignment = TextAlignment.Center,
                    LineBreakMode = LineBreakMode.WordWrap,
                    TextColor = Colors.Black,
                };

                touchBehavior = new TouchBehavior
                {
                    PressedOpacity = 0.6,
                    PressedScale = 0.97,
                    PressedBackgroundColor = Colors.Gray
                };

                mainBorder.Content = label;
                mainBorder.Behaviors.Add(touchBehavior);
                Content = mainBorder;
            }
            catch (Exception ex)
            {
               Debug.WriteLine("Error in DefaultEffectButton constructor: " + ex.Message);
            }
        }

        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            if (propertyName == null) return;
           
            try
            {
                if (propertyName == nameof(Command))
                {
                    touchBehavior.Command = this.Command;
                }
                if (propertyName == nameof(CommandParameter))
                {
                    touchBehavior.CommandParameter = this.CommandParameter;
                }
                if (propertyName == nameof(ButtonText))
                {
                    label.Text = this.ButtonText;
                }
                if (propertyName == nameof(ChangeTextColor))
                {
                    if (ChangeTextColor)
                        label.TextColor = Colors.Red;
                    else
                        label.TextColor = Colors.Black;
                }
                if (propertyName == nameof(LabelFontSize))
                {
                    label.FontSize = this.LabelFontSize;
                }

                if (propertyName == nameof(BorderHeightRequest))
                {
                    mainBorder.HeightRequest = this.BorderHeightRequest;
                    this.HeightRequest = this.BorderHeightRequest;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in DefaultEffectButton OnPropertyChanged", ex);
            }
        }

        protected override void OnParentSet()
        {
            base.OnParentSet();
            try
            {
                touchBehavior.Command = this.Command;
                touchBehavior.CommandParameter = this.CommandParameter;
                label.Text = this.ButtonText;
                if (ChangeTextColor)
                    label.TextColor = Colors.Red;
                else
                    label.TextColor = Colors.Black;
                label.FontSize = this.LabelFontSize;
                mainBorder.HeightRequest = this.BorderHeightRequest;
                this.HeightRequest = this.BorderHeightRequest;
            }
            catch(Exception ex)
            {
                Debug.WriteLine("Error in DefaultEffectButton OnParentSet", ex);
            }
        }
    }
}
