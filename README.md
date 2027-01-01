# Release to Select

Makes the right-click menu in SPT quicker to use.

**Hold the mouse button, drag to an entry and let go to choose it**

![Before: the menu closes and nothing is chosen. After: Inspect opens.](images/drag.gif)

**Drag off the menu by mistake and it stays open** (you can turn this off in the F12 menu)

![Before: the menu closes. After: the menu stays open.](images/stay-open.gif)

**Right-click another item to open its menu straight away**

![Before: the menu just closes. After: the other item's menu opens.](images/switch-item.gif)

**Install:** extract the zip into your SPT folder. Built for SPT 5.0.1. Very compatible with [Tyfon's UI Fixes](https://sp-mod.com/mod/1342/ui-fixes).

**Build:** `dotnet build -c Release -p:SPTPath=C:\SPT` (needs the .NET 10 SDK and an SPT install that you have started once)
