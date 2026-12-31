"""Stage Jekyll pages alongside the existing performance dashboard."""
import re
import shutil
import sys
from pathlib import Path

from generate import read, topics, version

destination = Path(sys.argv[1])
guide = destination / "guide"
guide.mkdir(parents=True, exist_ok=True)
for asset in ("llms.txt", "llms-full.txt"):
    shutil.copyfile(asset, destination / asset)
shutil.copyfile("docs/options.json", guide / "options.json")

navigation = ["[Getting started](index.html)"]
for topic in topics:
    title = read(f"docs/{topic}.md").splitlines()[0][2:]
    navigation.append(f"[{title}]({topic}.html)")
navigation.extend(["[AI index](../llms.txt)", "[Full text](../llms-full.txt)"])
for topic in ["index", *topics]:
    body = read("README.md" if topic == "index" else f"docs/{topic}.md")
    body = body.replace("https://github.com/leonibr/community-extensions-cache-postgres/blob/master/docs/", "")
    body = re.sub(r"\]\(([\w-]+)\.md\)", r"](\1.html)", body)
    content = f"---\nlayout: default\ntitle: PostgreSQL distributed cache {version}\n---\n\n"
    content += " · ".join(navigation) + "\n\n" + body
    (guide / f"{topic}.md").write_text(content, encoding="utf-8", newline="\n")
