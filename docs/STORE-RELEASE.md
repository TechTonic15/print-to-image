# Store release preparation — v0.1.2.0

The selected Print + Picture logo is included in the packaged assets, with 400% square icon variants. branding/PrintToImage-v0.1.2.0-StoreLogo-300.png is the Store listing icon.

## Build for your listing

1. In Partner Center, open Product management > Product identity.
2. Copy Package/Identity/Name, Package/Identity/Publisher and Package/Properties/PublisherDisplayName exactly. These differ from the friendly app name.
3. In GitHub Actions, open Store upload package > Run workflow and provide these values.
4. Download the versioned Store artifact from the successful run and extract it.
5. Upload the contained PrintToImage-v0.1.2.0-x64-Store.appxupload (or .msixupload) to Partner Center, not the outer GitHub ZIP.

The Store build uses Release/.NET Native and generates an upload package without requiring a private signing certificate. Microsoft handles Store signing. The development identity is restored after the build so it is not silently replaced in source.

The ordinary workflow's Release-validation artifact confirms compilation only. It is not Store-associated. Printer creation and actual PNG/JPG output still require a Windows desktop test before submission. No Store certification or publication is claimed by a passing build.

## Maintenance

checkout@v6, setup-dotnet@v5 and upload-artifact@v6 declare the Node.js 24 runtime. Build results are available in Actions.
