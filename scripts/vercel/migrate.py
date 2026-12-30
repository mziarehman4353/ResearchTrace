import os
import subprocess
import sys
import secrets
import base64
from pathlib import Path

root = Path(__file__).resolve().parents[2]
url = os.getenv("DATABASE_URL_UNPOOLED") or os.getenv("DATABASE_URL")
if not url or not url.startswith(("postgres://", "postgresql://")):
    sys.exit("Missing Neon URL. Use vercel env run -e production.")
env = dict(os.environ, DB_CONNECTION="pgsql", DB_URL=url, DB_SSLMODE="require",
           APP_ENV="production", APP_DEBUG="false", LOG_CHANNEL="stderr",
           APP_KEY="base64:"+base64.b64encode(secrets.token_bytes(32)).decode())
php = root / ".tools/php-8.4.28/php.exe"
result = subprocess.run([php, "-d", "extension=pdo_pgsql", "artisan", "migrate", "--force", "--no-interaction"],
                        cwd=root / "apps/laravel", env=env, capture_output=True)
print("Migration exit", result.returncode, "completed", result.stdout.count(b"DONE"))
if result.returncode:
    import re
    output = (result.stdout+result.stderr).decode(errors="ignore")
    print(re.findall(r"SQLSTATE\[\w+\]|could not find driver|could not translate|SSL|timed out|does not exist|authentication failed|connection refused|cannot be null|could not connect|unsupported|channel_binding|[a-zA-Z]+Exception", output)[:8])
sys.exit(result.returncode)
