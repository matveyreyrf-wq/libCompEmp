using CEConsole;

var (context, repo, factory) = AppContextInitializer.Initialize();
using (context)
using (factory)
{
    var menu = new Menu(context, repo, factory);
    menu.Run();
}