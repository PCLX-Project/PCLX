#!/usr/bin/env python3
"""将一次 PCLX 发布写入 website 仓库的 src/data/releases.json 并推送。

仅在设置 WEBSITE_REPO_TOKEN 时由 GitHub Actions 调用。
"""
from __future__ import annotations

import argparse
import json
import os
from pathlib import Path
import subprocess
import tempfile
from datetime import datetime, timezone


def run(cmd: list[str], cwd: Path | None = None, check: bool = True) -> str:
    res = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    if check and res.returncode != 0:
        raise RuntimeError(f"命令失败: {' '.join(cmd[:6])}...\n{res.stderr}\n{res.stdout}")
    return res.stdout.strip()


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--token", default=os.environ.get("WEBSITE_REPO_TOKEN", ""))
    parser.add_argument("--tag", required=True)
    parser.add_argument("--upstream-tag", required=True)
    parser.add_argument("--asset-name", default="PCLX-Windows-x64.exe")
    parser.add_argument("--size", type=int, required=True)
    parser.add_argument("--sha256", required=True)
    parser.add_argument("--notes", default="")
    args = parser.parse_args()

    if not args.token:
        print("未配置 WEBSITE_REPO_TOKEN，跳过回写 website 仓库（GitHub Release 已正常发布）。")
        return

    now_iso = datetime.now(timezone.utc).strftime("%Y-%m-%dT%H:%M:%S.000Z")
    repo_url = f"https://x-access-token:{args.token}@github.com/PCLX-Project/website.git"

    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp) / "website"
        # 目标仓库可能尚未有首个提交，使用 init 兼容空仓库与非空仓库两种情况
        run(["git", "init", str(work)])
        run(["git", "checkout", "-B", "main"], cwd=work)
        run(["git", "remote", "add", "origin", repo_url], cwd=work)
        fetch = subprocess.run(
            ["git", "fetch", "origin", "main"], cwd=work, capture_output=True, text=True
        )
        if fetch.returncode == 0:
            run(["git", "reset", "--hard", "origin/main"], cwd=work)

        data_path = work / "src" / "data" / "releases.json"
        data_path.parent.mkdir(parents=True, exist_ok=True)
        if data_path.exists():
            data = json.loads(data_path.read_text(encoding="utf-8-sig"))
        else:
            data = {"updatedAt": now_iso, "latest": args.tag, "status": "live", "items": []}

        notes = [line.strip() for line in args.notes.splitlines() if line.strip()]
        if not notes:
            notes = ["同步 PCL 上游代码并发布 PCLX 自动构建版本。"]

        release_url = f"https://github.com/PCLX-Project/PCLX/releases/tag/{args.tag}"
        fixed_download_url = f"https://github.com/PCLX-Project/PCLX/releases/download/{args.tag}/{args.asset_name}"

        item = {
            "tag": args.tag,
            "version": args.upstream_tag,
            "upstreamTag": args.upstream_tag,
            "title": f"PCLX {args.upstream_tag}" if args.tag.endswith("-pclx.1") else f"PCLX {args.tag}",
            "publishedAt": now_iso,
            "upstreamUrl": f"https://github.com/Meloong-Git/PCL/releases/tag/{args.upstream_tag}",
            "releaseUrl": release_url,
            "notes": notes,
            "assets": [
                {
                    "name": args.asset_name,
                    "label": "Windows x64 单文件绿色版",
                    "size": args.size,
                    "sha256": args.sha256.upper(),
                    "url": fixed_download_url,
                    "mirrors": [
                        {"label": "GitHub 最新直链", "url": f"https://github.com/PCLX-Project/PCLX/releases/latest/download/{args.asset_name}"},
                        {"label": "GitHub Releases 页面", "url": release_url},
                    ],
                }
            ],
        }

        items = [i for i in data.get("items", []) if i.get("tag") != args.tag]
        items.insert(0, item)
        data["items"] = items
        data["latest"] = args.tag
        data["status"] = "live"
        data["updatedAt"] = now_iso

        data_path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        run(["git", "config", "user.name", "github-actions[bot]"], cwd=work)
        run(["git", "config", "user.email", "github-actions[bot]@users.noreply.github.com"], cwd=work)
        run(["git", "add", "src/data/releases.json"], cwd=work)
        status = run(["git", "status", "--porcelain"], cwd=work)
        if status:
            run(["git", "commit", "-m", f"chore: update releases.json for {args.tag}"], cwd=work)
            run(["git", "push", "origin", "HEAD:main"], cwd=work)
            print("已成功推送 releases.json 到 PCLX-Project/website")
        else:
            print("releases.json 无变化，无需提交")


if __name__ == "__main__":
    main()
