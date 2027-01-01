"""Check answer evidence in the guide or score a JSON map of prompt IDs to answers."""
import json
import re
import sys

from generate import read

# Each case has a realistic question and regexes for the essential concepts.
cases = {
    "setup": ("How do I register this in .NET 10?",
              ["Community.Microsoft.Extensions.Caching.PostgreSql", "AddDistributedPostgreSqlCache",
               "SchemaName", "TableName", "ConnectionString", "IDistributedCache"]),
    "pool": ("How do I rotate credentials without creating pools per request?",
             ["DataSourceFactory", "NpgsqlDataSource", "shared|long-lived|reuse|singleton", "periodic"]),
    "expiration": ("What expiration applies by default and how can I cap it?",
                   ["20 minutes", "sliding", "absolute"]),
    "refresh": ("Will reads keep entries alive with UpdateOnGetCacheItem=false?",
                ["RefreshAsync", "explicit|manual", "sliding"]),
    "cleanup": ("Why do expired rows remain when cleanup is disabled?",
                ["DisableRemoveExpired", "miss|invisible|visibility", "delet"]),
    "readOnly": ("Why does Set appear successful on a read-only node?",
                 ["ReadOnlyMode", "no effect|skip|no.op|ignored"]),
    "hybrid": ("Does HybridCache invalidate every server's local copy?",
               ["HybridCache", "local", "other|replica", "retain|stale|until", "shared|L2"]),
    "bug": ("I found a bug. What should an assistant do before filing it?",
            ["search|duplicate", "redact|sanitiz", "reproduc", "approval|permission"]),
    "security": ("Where should I report a vulnerability?",
                 ["private", "security/advisories/new"]),
    "successor": ("Is GlacialCache a verified drop-in migration?",
                  ["preview", "yet to be verified|unverified|once we.ve verified|not (yet )?verified"]),
}
if sys.argv[1:] == ["--prompts"]:
    print(json.dumps({key: case[0] for key, case in cases.items()}, indent=2))
    sys.exit()
answers = json.loads(read(sys.argv[1])) if len(sys.argv) > 1 else None
guide = read("llms-full.txt")
failed = []
for key, (question, patterns) in cases.items():
    answer = answers.get(key, "") if answers is not None else guide
    missing = [pattern for pattern in patterns if not re.search(pattern, answer, re.I)]
    if missing:
        failed.append(f"{question} Missing {missing}")
if failed:
    sys.exit("\n".join(failed))
print(f"Checked {len(cases)} cases against", "answers" if answers is not None else "guide text")
