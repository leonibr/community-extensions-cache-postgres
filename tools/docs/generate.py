"""Run from the repository root. Generate the package guides, or verify with --check."""
import argparse
import json
import re
from pathlib import Path
from xml.etree import ElementTree as ET
from zipfile import ZipFile

project = Path("Extensions.Caching.PostgreSql")
xml = ET.parse(next(project.glob("*.csproj")))
version = xml.findtext(".//Version")
package = xml.findtext(".//AssemblyName")
targets = xml.findtext(".//TargetFrameworks").split(";")
raw = "https://raw.githubusercontent.com/leonibr/community-extensions-cache-postgres/master/"
skill = Path("skills/postgresql-distributed-cache/SKILL.md")
topics = ["usage", "configuration", "integrations", "operations", "support"]


def read(path):
    return Path(path).read_text(encoding="utf-8-sig")


def options():
    source = read(project / "PostGreSqlCacheOptions.cs")
    pattern = r"/// <summary>(.+)</summary>\s+public (\S+) (\w+) { get; set; }(?: = (.+);)?"
    defaults = {"": None, "true": True, "false": False,
                "new SystemClock()": "SystemClock", "TimeSpan.FromMinutes(20)": "00:20:00"}
    rows = {}
    for description, kind, name, value in re.findall(pattern, source):
        rows[name] = dict(type=kind, default=defaults[value], description=description)
    if len(rows) != source.count("get; set;"):
        raise ValueError("Update the options parser to include every public setting")
    cleanup = read(project / "DatabaseExpiredItemsRemoverLoop.cs")
    for field, key in [("Minimum", "minimumMinutes"), ("Default", "effectiveMinutes")]:
        match = re.search(field + r"ExpiredItemsDeletionInterval = TimeSpan.FromMinutes\((\d+)\)", cleanup)
        rows["ExpiredItemsDeletionInterval"][key] = int(match[1])
    return dict(package=package, version=version, required=["SchemaName", "TableName"],
                requireAtLeastOne=["ConnectionString", "DataSourceFactory"], options=rows)


def generate(emit):
    data = options()
    emit("docs/options.json", json.dumps(data, indent=2))
    table = ["# PostgreSqlCacheOptions", "", f"{package} {version}. Generated from the provider source.",
             "Use [options.json](options.json) for machine-readable defaults. Durations use hh:mm:ss.",
             "", "| Option | Type | Default | Behavior |", "| --- | --- | --- | --- |"]
    for name, option in data["options"].items():
        value = option["default"]
        default = value if isinstance(value, str) else json.dumps(value)
        table.append(f"| `{name}` | `{option['type']}` | `{default}` | {option['description']} |")
    emit("docs/configuration.md", "\n".join(table))
    readme = read("README.md")
    if f"dotnet add package {package} --version {version}\n" not in readme:
        raise ValueError("Update the README installation command")
    header = f"# {package} {version}\n\n> PostgreSQL IDistributedCache for " + ", ".join(targets)
    index = [header, "", "## Guides", "", f"- [Installation and credentials]({raw}README.md)"]
    full = [header, readme[readme.index("> [!NOTE]"):].strip()]
    for topic in topics:
        path = f"docs/{topic}.md"
        content = read(path).strip()
        index.append(f"- [{content.splitlines()[0][2:]}]({raw}{path})")
        full.append(re.sub(r"\]\(([\w.-]+)\)", rf"]({raw}docs/\1)", content))
    index.extend(["", "## Reference", "", f"- [Machine-readable options]({raw}docs/options.json)",
                  f"- [Optional agent skill]({raw}{skill.as_posix()})",
                  f"- [Complete guide]({raw}llms-full.txt)"])
    emit("llms.txt", "\n".join(index))
    emit("llms-full.txt", "\n\n---\n\n".join(full))


def assets():
    return [Path(p) for p in ("README.md", "llms.txt", "llms-full.txt", "SECURITY.md", "CONTRIBUTING.md")] + [
        p for folder in ("docs", "skills") for p in Path(folder).rglob("*") if p.is_file()]


def validate():
    for path in [*assets(), Path("AGENTS.md"), Path("CHANGELOG.md"), Path("WebSample/ClientApp/README.md")]:
        for link in re.findall(r"\]\(([^)]+)\)", read(path)):
            link, _, fragment = link.partition("#")
            for prefix in [raw, "https://github.com/leonibr/community-extensions-cache-postgres/blob/master/"]:
                if link.startswith(prefix):
                    target = Path(link[len(prefix):])
                    break
            else:
                if link.startswith("https://"):
                    continue
                target = path.parent / link
            if not target.is_file():
                raise ValueError(f"Broken link in {path}: {target}")
            if fragment:
                headings = re.findall(r"^#+ (.+)$", read(target), re.M)
                anchors = [re.sub(r"[^\w -]", "", title.lower()).replace(" ", "-") for title in headings]
                if fragment not in anchors:
                    raise ValueError(f"Missing heading in {target}: {fragment}")
    metadata = re.match(r"^---\nname: ([a-z0-9-]{1,64})\ndescription: ([^<>\n]{1,1024})\n---\n", read(skill))
    if not metadata or metadata[1] != skill.parent.name:
        raise ValueError("Invalid skill metadata")
    if json.loads(read("context7.json"))["projectTitle"] != package:
        raise ValueError("Wrong Context7 package name")


def verify_pack(path):
    with ZipFile(path) as archive:
        nuspec = ET.fromstring(archive.read(f"{package}.nuspec"))
        if nuspec.findtext(".//{*}version") != version:
            raise ValueError("Package version and documentation differ")
        for item in assets():
            if archive.read(item.as_posix()) != item.read_bytes():
                raise ValueError(f"Package differs from {item}")
        for tfm in targets:
            root = ET.fromstring(archive.read(f"lib/{tfm}/{package}.xml"))
            if not root.findall(".//member/summary"):
                raise ValueError(f"Missing IntelliSense for {tfm}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--check", action="store_true")
    parser.add_argument("--package", type=Path)
    args = parser.parse_args()

    def emit(path, body):
        body = body.rstrip() + "\n"
        if args.check or args.package:
            if read(path) != body:
                raise ValueError(f"Stale {path}. Run python tools/docs/generate.py")
        else:
            Path(path).write_text(body, encoding="utf-8", newline="\n")

    generate(emit)
    validate()
    if args.package:
        verify_pack(args.package)
