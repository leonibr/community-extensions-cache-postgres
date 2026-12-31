"""Compile Markdown examples against a freshly packed local NuGet on all TFMs."""
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path
from xml.sax.saxutils import escape

from generate import read, targets, version, package, verify_pack


def snippets(path):
    return re.findall(r"```csharp\n(.*?)```", read(path), re.S)


def examples():
    basic, identity, vault, shared = snippets("README.md")
    hybrid, session = snippets("docs/integrations.md")
    registration, = snippets("docs/usage.md")
    yield "Basic", basic, ""
    yield "Registration", registration, ""
    yield "Session", session, ""
    azure = '<PackageReference Include="Azure.Identity" Version="1.21.0" />'
    for name, code, extra in [
        ("Identity", identity, ""),
        ("Vault", vault, '<PackageReference Include="Azure.Security.KeyVault.Secrets" Version="4.12.0" />')
    ]:
        code = code.replace("var identity =", "var builder = WebApplication.CreateBuilder(args);\nvar identity =")
        yield name, code + shared + "\nvar app = builder.Build();", azure + extra
    dependency = '<PackageReference Include="Microsoft.Extensions.Caching.Hybrid" Version="10.11.1" />'
    yield "Hybrid", hybrid, dependency
    yield "HybridCheck", read("tools/docs/HybridCheck.cs"), dependency


def test(folder, feed):
    (folder / "NuGet.Config").write_text(f"""<configuration>
      <packageSources>
        <clear />
        <add key="local" value="{escape(feed.as_uri())}" />
        <add key="public" value="https://api.nuget.org/v3/index.json" />
      </packageSources>
      <packageSourceMapping>
        <packageSource key="local"><package pattern="{package}" /></packageSource>
        <packageSource key="public"><package pattern="*" /></packageSource>
      </packageSourceMapping>
    </configuration>""", encoding="utf-8")
    for name, code, dependencies in examples():
        root = folder / name
        root.mkdir()
        (root / "Program.cs").write_text(code, encoding="utf-8")
        if dependencies:
            dependencies += """<PackageReference Include="System.Text.Json" Version="10.0.16"
                Condition="'$(TargetFramework)' == 'net8.0' Or '$(TargetFramework)' == 'net9.0'" />"""
        (root / "Example.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk.Web">
          <PropertyGroup>
            <TargetFrameworks>{';'.join(targets)}</TargetFrameworks>
            <ImplicitUsings>enable</ImplicitUsings>
          </PropertyGroup>
          <ItemGroup>
            <PackageReference Include="{package}" Version="[{version}]" />
            {dependencies}
          </ItemGroup>
        </Project>""", encoding="utf-8")
        print("Checking", name, flush=True)
        subprocess.run(["dotnet", "build", "-c", "Release", "-v", "q"], cwd=root, check=True)
        if name not in ("Basic", "Hybrid", "HybridCheck"):
            continue
        for tfm in targets:
            runtime = os.getenv("DOTNET_" + tfm.split(".")[0].upper(), "dotnet")
            command = [runtime, str(root / "bin" / "Release" / tfm / "Example.dll")]
            if name == "HybridCheck":
                command.append(str(Path("docs/options.json").resolve()))
            result = subprocess.check_output(command, text=True, timeout=60)
            if {"Basic": "hello", "Hybrid": "example", "HybridCheck": "passed."}[name] not in result:
                raise RuntimeError(result)
            print(tfm, result.strip(), flush=True)


if __name__ == "__main__":
    feed = Path(sys.argv[1]).resolve()
    verify_pack(feed / f"{package}.{version}.nupkg")
    if not os.getenv("ConnectionStrings__Cache"):
        sys.exit("Set ConnectionStrings__Cache to a disposable PostgreSQL database")
    with tempfile.TemporaryDirectory() as tmp:
        os.environ["NUGET_PACKAGES"] = str(Path(tmp) / "packages")
        test(Path(tmp), feed)
