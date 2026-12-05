"""Gemini image generation (Nano Banana) CLI. Stdlib only.

Key: GEMINI_API_KEY from the process env, falling back to the Windows user env
(HKCU\\Environment), so it works without restarting the shell after setx.

Examples:
  py Tools/ImageGen/imagegen.py "cinnamon stick icon, flat card art" -n 3
  py Tools/ImageGen/imagegen.py "same style, star anise" --ref out/cinnamon_1.png --aspect 1:1
  py Tools/ImageGen/imagegen.py "card back" --model pro --size 2K --out Tools/ImageGen/out/card_back.png
"""
import argparse
import base64
import json
import mimetypes
import os
import re
import sys
import time
import urllib.error
import urllib.request
from pathlib import Path

API = "https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent"
MODELS = {
    "flash": "gemini-3.1-flash-image",       # Nano Banana 2 (default)
    "lite": "gemini-3.1-flash-lite-image",   # Nano Banana 2 Lite
    "pro": "gemini-3-pro-image",             # Nano Banana Pro
    "v1": "gemini-2.5-flash-image",          # original Nano Banana
}
DEFAULT_OUT = Path(__file__).resolve().parent / "out"


def api_key() -> str:
    key = os.environ.get("GEMINI_API_KEY")
    if not key and sys.platform == "win32":
        import winreg
        with winreg.OpenKey(winreg.HKEY_CURRENT_USER, "Environment") as k:
            key, _ = winreg.QueryValueEx(k, "GEMINI_API_KEY")
    if not key:
        sys.exit("GEMINI_API_KEY is not set")
    return key


def slug(text: str) -> str:
    s = re.sub(r"[^a-zA-Z0-9]+", "_", text.lower()).strip("_")
    return s[:40] or "image"


def ref_part(path: str) -> dict:
    mime = mimetypes.guess_type(path)[0] or "image/png"
    data = base64.b64encode(Path(path).read_bytes()).decode()
    return {"inline_data": {"mime_type": mime, "data": data}}


def generate(key: str, model: str, prompt: str, refs: list, aspect: str, size: str) -> tuple:
    parts = [ref_part(r) for r in refs] + [{"text": prompt}]
    image_config = {}
    if aspect:
        image_config["aspectRatio"] = aspect
    if size:
        image_config["imageSize"] = size
    gen_config = {"responseModalities": ["TEXT", "IMAGE"]}
    if image_config:
        gen_config["imageConfig"] = image_config
    body = json.dumps({"contents": [{"parts": parts}], "generationConfig": gen_config}).encode()

    req = urllib.request.Request(
        API.format(model=model), data=body, method="POST",
        headers={"Content-Type": "application/json", "x-goog-api-key": key},
    )
    try:
        with urllib.request.urlopen(req, timeout=300) as resp:
            data = json.load(resp)
    except urllib.error.HTTPError as e:
        sys.exit(f"HTTP {e.code}: {e.read().decode(errors='replace')}")

    images, texts = [], []
    for cand in data.get("candidates", []):
        for part in cand.get("content", {}).get("parts", []):
            inline = part.get("inlineData") or part.get("inline_data")
            if inline and not part.get("thought"):
                images.append((inline.get("mimeType") or inline.get("mime_type"), base64.b64decode(inline["data"])))
            elif "text" in part and not part.get("thought"):
                texts.append(part["text"])
    if not images:
        sys.exit("No image in response: " + json.dumps(data, ensure_ascii=False)[:2000])
    return images, texts


def main() -> None:
    p = argparse.ArgumentParser(description="Generate images with Gemini (Nano Banana).")
    p.add_argument("prompt", help="text prompt, or @file.txt to read it from a file")
    p.add_argument("-n", type=int, default=1, help="number of images (one request each)")
    p.add_argument("--model", default="flash", help=f"alias {list(MODELS)} or full model id")
    p.add_argument("--ref", action="append", default=[], help="reference image (repeatable)")
    p.add_argument("--aspect", default="", help="aspect ratio, e.g. 1:1, 3:4, 16:9")
    p.add_argument("--size", default="", help="1K / 2K / 4K (Gemini 3 models)")
    p.add_argument("--out", default="", help="output file (n=1) or directory; default Tools/ImageGen/out")
    a = p.parse_args()

    if a.prompt.startswith("@"):
        prompt_file = Path(a.prompt[1:])
        prompt, name = prompt_file.read_text(encoding="utf-8"), prompt_file.stem
    else:
        prompt, name = a.prompt, slug(a.prompt)
    model = MODELS.get(a.model, a.model)
    key = api_key()

    out = Path(a.out) if a.out else DEFAULT_OUT
    single_file = out.suffix != "" and a.n == 1
    (out.parent if single_file else out).mkdir(parents=True, exist_ok=True)
    stamp = time.strftime("%Y%m%d_%H%M%S")

    for i in range(1, a.n + 1):
        t0 = time.time()
        images, texts = generate(key, model, prompt, a.ref, a.aspect, a.size)
        for j, (mime, raw) in enumerate(images, 1):
            ext = mimetypes.guess_extension(mime or "image/png") or ".png"
            if single_file and j == 1:
                path = out
            else:
                suffix = f"_{i}" + (f"_{j}" if len(images) > 1 else "")
                path = out / f"{name}_{stamp}{suffix}{ext}"
            path.write_bytes(raw)
            print(f"saved {path} ({len(raw) // 1024} KB, {time.time() - t0:.1f}s, {model})")
        for t in texts:
            print("model:", t.strip())


if __name__ == "__main__":
    main()
