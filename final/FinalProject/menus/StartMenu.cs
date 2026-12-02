class StartMenu : Menu
{   
    public override Menu.Type GetMenuType()
    {
        return Menu.Type.START_MENU;
    }

    public override List<Entry> BuildEntries()
    {
        List<Entry> entries = [
            new Entry("Start New Game", () => Menu.Type.LEVEL_SELECTOR),
            new Entry("Quit", () => Menu.Type.QUIT)
        ];
        
        return entries;
    }
}