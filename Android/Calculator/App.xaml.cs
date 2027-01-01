namespace Calculator
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new MainPage())
            {
                Width = 360,
                Height = 540,
                MinimumWidth = 300,
                MinimumHeight = 450
            };
            return window;
        }
    }
}