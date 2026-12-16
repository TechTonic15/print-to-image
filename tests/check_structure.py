"""Cross-platform packaging checks, not Windows compilation or runtime tests."""
from pathlib import Path
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
MS = {'m': 'http://schemas.microsoft.com/developer/msbuild/2003'}
checks = 0

def check(value, message):
    global checks
    if not value:
        raise AssertionError(message)
    checks += 1

for project in ROOT.glob('src/**/*.csproj'):
    tree = ET.parse(project)
    for tag in ('Compile', 'Content', 'PRIResource', 'ApplicationDefinition', 'Page', 'AppxManifest', 'ProjectReference'):
        for node in tree.findall('.//m:' + tag, MS):
            path = node.attrib['Include'].replace('\\', '/')
            check(bool(list(project.parent.glob(path))) if '*' in path else (project.parent / path).is_file(), f'Missing {path} from {project}')
    check(tree.find('.//m:TargetPlatformMinVersion', MS).text == '10.0.26100.0', 'OS minimum mismatch')

for path in list(ROOT.glob('src/**/*.xaml')) + list(ROOT.glob('src/**/*.xml')) + list(ROOT.glob('src/**/*.appxmanifest')):
    ET.parse(path)
    checks += 1

manifest = ET.parse(ROOT / 'src/PrintToImage/Package.appxmanifest')
ns = {'f': 'http://schemas.microsoft.com/appx/manifest/foundation/windows10',
      'p': 'http://schemas.microsoft.com/appx/manifest/printsupport/windows10/2'}
printers = manifest.findall('.//p:PrintSupportVirtualPrinter', ns)
check(len(printers) == 1, 'Exactly one virtual printer required')
check(printers[0].get('DisplayName') == 'ms-resource:PrinterDisplayName', 'Printer names must resolve through PRI, not literal text')
resource = ET.parse(ROOT / 'src/PrintToImage/Strings/en-US/Resources.resw')
check(resource.find("data[@name='PrinterDisplayName']/value").text == 'Print 2 Image', 'Printer display resource missing')
project = ET.parse(ROOT / 'src/PrintToImage/PrintToImage.csproj')
check(any(n.get('Include') == 'Strings\\en-US\\Resources.resw' for n in project.findall('.//m:PRIResource', MS)), 'Resource must be compiled into PRI')
extensions = manifest.findall('.//{http://schemas.microsoft.com/appx/manifest/printsupport/windows10}Extension')
check(any(n.get('Category') == 'windows.printSupportExtension' and n.get('EntryPoint') == 'PrintToImage.Tasks.PrintSupportTask' for n in extensions), 'Printer support task must be registered')
check(printers[0].get('PreferredInputFormat') == 'application/oxps', 'Windows supports OXPS or PS preferred input')
check(printers[0].get('OutputFileTypes') is None, 'App owns folder selection')
check((ROOT / 'src/PrintToImage' / printers[0].get('PdcFile').replace('\\', '/')).exists(), 'PDC must be packaged')
check(manifest.find('.//f:TargetDeviceFamily', ns).get('MinVersion') == '10.0.26100.0', 'Manifest OS minimum')
check(manifest.find('f:Capabilities', ns) is None, 'No network or broad filesystem capabilities')
check(not list(ROOT.rglob('*.pfx')), 'Never package a private signing key')
pdc = ET.parse(ROOT / 'src/PrintToImage/Config/PrinterPdc.xml')
framework = 'http://schemas.microsoft.com/windows/2013/12/printing/printschemaframework2'
for feature in pdc.getroot():
    check(sum(n.get('{'+framework+'}default') == 'true' for n in feature) == 1, 'Each PDC feature needs one default')
check(manifest.find('f:Identity', ns).get('Name') == 'Techtonic.Print2Image', 'Store identity name')
check(manifest.find('f:Identity', ns).get('Publisher') == 'CN=4A6F6BE0-FD05-4CB2-B843-88F016D8C12F', 'Store publisher')
print(f'{checks} structural checks passed; Windows build and print tests are separate.')
