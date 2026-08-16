using agenda2.Helpers;

namespace agenda2
{
    public partial class App : Application
    {
        private static SQLiteDatabaseHelper? _database;

        public static SQLiteDatabaseHelper Database
        {
            get
            {
                if (_database == null)
                {
                    string caminhoBanco = Path.Combine(
                        FileSystem.AppDataDirectory,
                        "agenda2.db3"
                    );

                    _database = new SQLiteDatabaseHelper(caminhoBanco);
                }

                return _database;
            }
        }

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}