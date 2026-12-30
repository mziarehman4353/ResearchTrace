"""Package the rendered Unity walkthrough with captions and UMS identity."""

import json
import math
import shutil
from tempfile import TemporaryDirectory
import subprocess
import sys
from pathlib import Path

import imageio_ffmpeg
from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parents[1]
BUILD = ROOT / "unity/ResearchTraceLab/Builds/UMSPhase6"
WIDTH, HEIGHT = 1280, 720
FFMPEG = imageio_ffmpeg.get_ffmpeg_exe()
FONT = Path("C:/Windows/Fonts/segoeui.ttf")
BOLD = Path("C:/Windows/Fonts/segoeuib.ttf")


def timestamp(seconds):
    ms = round(seconds * 1000)
    hours, remainder = divmod(ms, 3_600_000)
    minutes, remainder = divmod(remainder, 60_000)
    seconds, milliseconds = divmod(remainder, 1000)
    return f"{hours:02}:{minutes:02}:{seconds:02}.{milliseconds:03}"


def wrap(draw, value, font, width):
    lines = []
    current = ""
    for word in value.split():
        candidate = f"{current} {word}".strip()
        if draw.textlength(candidate, font=font) > width and current:
            lines.append(current)
            current = word
        else:
            current = candidate
    if current:
        lines.append(current)
    return lines


def overlay(chapter, logo, destination, web=False):
    image = Image.new("RGBA", (WIDTH, HEIGHT), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    draw.rectangle((0, 0, WIDTH, 81), fill=(15, 39, 31, 239))
    draw.rectangle((0, 78, WIDTH, 81), fill=(223, 194, 83, 255))
    draw.text((30, 13), "RESEARCHTRACE  /  INSTITUTION WALKTHROUGH", font=ImageFont.truetype(BOLD, 16), fill=(222, 205, 125, 255))
    draw.text((30, 35), chapter["title"], font=ImageFont.truetype(BOLD, 29), fill=(246, 249, 243, 255))
    draw.rounded_rectangle((1034, 96, 1255, 187), radius=7, fill=(255, 255, 255, 255))
    image.alpha_composite(logo, (1034 + (221 - logo.width) // 2, 103))
    draw.rectangle((1034, 162, 1255, 187), fill=(15, 39, 31, 255))
    draw.text((1144, 173), "FKI Research Portal" if web else "FKI · Student project", anchor="mm", font=ImageFont.truetype(FONT, 15), fill=(246, 249, 243, 255))
    draw.rectangle((0, 619, WIDTH, HEIGHT), fill=(15, 39, 31, 237))
    font = ImageFont.truetype(FONT, 23)
    lines = wrap(draw, chapter["caption"], font, 1120)
    for line_number, line in enumerate(lines):
        draw.text((WIDTH / 2, 648 + line_number * 27), line, anchor="mm", font=font, fill=(246, 249, 243, 255))
    image.save(destination)


def narrate_web_tour(chapters, work):
    """Edit the original voice recordings at sentence breaks, preserving camera timings."""
    import wave
    voices = ROOT / "unity/ResearchTraceLab/Assets/ResearchTrace/Film/Resources/Film/Walkthrough"
    script = (voices / "Narration.txt").read_text(encoding="utf-8-sig").splitlines()
    if [chapter["caption"] for chapter in chapters] != script:
        raise ValueError("Check voice edit points against the updated tour script.")

    cuts = {
        1: [(0, 1.64), (5.83, None)],
        3: [(0, 6.66)],
        8: [(0, 3.75)],
        9: [(5.87, None)],
    }
    chapters[0]["caption"] = "Welcome to ResearchTrace. " + script[0].split(". ", 1)[1]
    for index in (2, 7):
        chapters[index]["caption"] = script[index].split(". ", 1)[0] + "."
    chapters[8]["caption"] = script[8].split(". ", 1)[1]
    (work / "chapters.json").write_text(json.dumps({"chapters": chapters}, indent=2), encoding="utf-8")
    with wave.open(str(work / "tour.wav"), "wb") as output:
        for index, chapter in enumerate(chapters, start=1):
            with wave.open(str(voices / f"Voice{index}.wav"), "rb") as clip:
                if index == 1:
                    output.setparams(clip.getparams())
                rate = clip.getframerate()
                for start, end in cuts.get(index, [(0, None)]):
                    clip.setpos(round(start * rate))
                    limit = round(end * rate) if end else clip.getnframes()
                    output.writeframes(clip.readframes(limit - clip.tell()))
                remaining = round(chapter["end"] * rate) - output.tell()
                if remaining < 0:
                    raise ValueError(f"Speech exceeds chapter {index}")
                output.writeframes(bytes(remaining * clip.getsampwidth() * clip.getnchannels()))


def main(work):
    web = "--web" in sys.argv
    if web:
        sys.argv.remove("--web")
    destination = ROOT / "apps/laravel/storage/app/presentation" if web else BUILD
    destination.mkdir(parents=True, exist_ok=True)
    capture = Path(sys.argv[1]).resolve() if len(sys.argv) > 1 else max(BUILD.glob("Capture/*/WalkthroughRaw.mp4"), key=lambda p: p.stat().st_mtime).parent
    raw = capture / "WalkthroughRaw.mp4"
    chapters = json.loads((capture / "chapters.json").read_text(encoding="utf-8"))["chapters"]
    if len(chapters) != 9 or not raw.is_file() or raw.stat().st_size <= 0:
        raise RuntimeError("A completed nine-chapter Unity walkthrough is required.")
    logo = Image.open(ROOT / "apps/laravel/public/ui/ums/ums-logo.png").convert("RGBA")
    logo.thumbnail((195, 57), Image.Resampling.LANCZOS)
    args = [FFMPEG, "-y", "-hide_banner", "-loglevel", "warning", "-i", str(raw)]
    filters = []
    audio = "0:a:0"
    if web:
        narrate_web_tour(chapters, work)
        args.extend(["-i", str(work / "tour.wav")])
        audio = "1:a:0"
    for index, chapter in enumerate(chapters, start=1):
        path = work / f"overlay-{index:02}.png"
        overlay(chapter, logo, path, web)
        args.extend(["-i", str(path)])
        source = "0:v" if index == 1 else f"v{index - 1}"
        filters.append(f"[{source}][{index + int(web)}:v]overlay=0:0:enable='gte(t,{chapter['start']})*lt(t,{chapter['end']})'[v{index}]")
    final = destination / "ResearchTrace-Walkthrough.mp4"
    pending = destination / "ResearchTrace-Walkthrough-in-progress.mp4"
    args.extend(["-filter_complex_threads", "2", "-filter_complex", ";".join(filters), "-map", f"[v{len(chapters)}]", "-map", audio, "-c:v", "libx264", "-preset", "veryfast", "-crf", "19", "-pix_fmt", "yuv420p", "-threads", "2", "-c:a", "aac" if web else "copy", "-movflags", "+faststart", str(pending)])
    subprocess.run(args, check=True)
    subprocess.run([FFMPEG, "-hide_banner", "-loglevel", "error", "-i", str(pending), "-f", "null", "-"], check=True)
    pending.replace(final)
    poster_at = max(0, chapters[0]["end"] - 1.1)
    subprocess.run([FFMPEG, "-y", "-hide_banner", "-loglevel", "error", "-ss", str(poster_at), "-i", str(final), "-frames:v", "1", "-q:v", "2", str(destination / "ResearchTrace-Walkthrough.jpg")], check=True)
    captions = ["WEBVTT", ""]
    for chapter in chapters:
        captions.extend([f"{timestamp(chapter['start'])} --> {timestamp(chapter['end'])}", chapter["caption"], ""])
    (destination / "ResearchTrace-Walkthrough.vtt").write_text("\n".join(captions), encoding="utf-8")
    shutil.copyfile((work if web else capture) / "chapters.json", destination / "ResearchTrace-Walkthrough.json")
    if web:
        return
    stills = ROOT / "apps/laravel/public/ui/campus"
    stills.mkdir(parents=True, exist_ok=True)
    for index, name in enumerate(("campus", "reception", "workspace", "dataset", "evidence", "experiment", "showcase", "datacenter")):
        chapter = chapters[index]
        at = chapter["end"] - 1.2 if index == 0 else chapter["start"] + (chapter["end"] - chapter["start"]) * .48
        subprocess.run([FFMPEG, "-y", "-hide_banner", "-loglevel", "error", "-ss", str(at), "-i", str(raw), "-frames:v", "1", "-vf", "scale=960:540", "-q:v", "3", str(stills / (name + ".jpg"))], check=True)
    print(f"Walkthrough packaged: {final.stat().st_size:,} bytes, {math.ceil(chapters[-1]['end'])} seconds, {len(chapters)} chapters.")


if __name__ == "__main__":
    with TemporaryDirectory() as temporary:
        main(Path(temporary))
