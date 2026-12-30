"""Package the locally built ResearchTrace academic demonstration."""

from argparse import ArgumentParser
from hashlib import file_digest
from pathlib import Path
from shutil import copyfile
from subprocess import check_output
from zipfile import ZIP_DEFLATED, ZIP_STORED, ZipFile
from zlib import crc32


ROOT = Path(__file__).resolve().parents[1]
UNITY = Path("unity/ResearchTraceLab")
BUILDS = ROOT / UNITY / "Builds"
RELEASE = BUILDS / "IntegrationPhase7"
GUIDE = Path("docs/Integration Phase 7.md")
FILM = BUILDS / "IntegrationPhase5"


def archive(name, files, compression=ZIP_DEFLATED):
    target = RELEASE / name
    temporary = target.with_suffix(".zip.tmp")
    try:
        with ZipFile(temporary, "w", compression) as package:
            for path, member in files:
                package.write(path, member)
        with ZipFile(temporary) as package:
            invalid = package.testzip()
            if invalid:
                raise RuntimeError(f"{name} contains a corrupt member: {invalid}")
        temporary.replace(target)
    finally:
        temporary.unlink(missing_ok=True)
    return target


def sources():
    output = check_output(
        ["git", "ls-files", "-z", "--cached", "--others", "--exclude-standard", "--",
         "apps/laravel", "apps/researchtrace", UNITY.as_posix(), "docs", "phase-01", "phase-02", "scripts", "README.md"],
        cwd=ROOT,
    )
    for name in sorted(set(output.decode("utf-8").split("\0"))):
        if not name:
            continue
        path = Path(name)
        if (path.name.startswith(".env") and path.name != ".env.example") or any(
            extension in {".sqlite", ".sqlite3", ".pem", ".key", ".pfx", ".p12"}
            for extension in path.suffixes
        ):
            raise RuntimeError(f"Sensitive file is listed for packaging: {path}")
        if (ROOT / path).is_file():
            yield ROOT / path, path.as_posix()


def main(campus=False):
    player = RELEASE / "Windows"
    for member in ("ResearchTrace.exe", "UnityPlayer.dll", "ResearchTrace_Data/level0", "ResearchTrace_Data/level1"):
        if not (player / member).is_file():
            raise FileNotFoundError(f"Build the final Windows player first. Missing {member}.")

    guide = RELEASE / "Start Here.md"
    movie = RELEASE / "ResearchTrace.mp4"
    blender = RELEASE / "ResearchTrace-Blender-Assets.zip"
    copyfile(ROOT / GUIDE, guide)
    if campus:
        copyfile(RELEASE / "Capture/ResearchTrace.mp4", movie)
        art = ROOT / UNITY / "ArtSource"
        imports = ROOT / UNITY / "Assets/ResearchTrace/Shared/Resources/ResearchAssets"
        archive(blender.name, ((path, f"{folder}/{path.name}") for folder, paths in (
            ("ArtSource", sorted(art.glob("*.blend")) + [art / "build_research_assets.py"]),
            ("UnityImports", sorted(imports.glob("*.fbx")) + [imports / "StaffBadge.png"]),
        ) for path in paths))
    else:
        copyfile(FILM / "ResearchTrace-Animated-Assets.mp4", movie)
        copyfile(FILM / blender.name, blender)
    with ZipFile(blender) as package:
        if package.testzip() or sum(name.endswith(".blend") for name in package.namelist()) != (7 if campus else 3):
            raise RuntimeError("The Blender archive failed verification.")

    windows = archive(
        "ResearchTrace-Windows-x64.zip",
        ((path, path.relative_to(player).as_posix()) for path in sorted(player.rglob("*"))
         if path.is_file() and not any(part.endswith("DoNotShip") for part in path.parts)),
    )
    source = archive("ResearchTrace-Source.zip", sources())
    stills = (RELEASE / "Evidence") if campus else FILM
    still_names = ("Campus-Arrival.png", "Experimental-Lab.png") if campus else ("Assistant-in-Unity.png", "Datacenter-in-Unity.png")
    evidence = archive("ResearchTrace-Stills.zip", ((stills / name, name) for name in still_names))

    artifacts = (guide, windows, source, blender, movie, evidence)
    checksums = []
    for path in artifacts:
        with path.open("rb") as stream:
            checksums.append(f"{file_digest(stream, 'sha256').hexdigest()}  {path.name}")
    manifest = RELEASE / "SHA256SUMS.txt"
    manifest.write_text("\n".join(checksums) + "\n", encoding="utf-8")
    archive("ResearchTrace-Academic-Demo.zip",
            ((path, path.name) for path in (*artifacts, manifest)), ZIP_STORED)


def checked_copy(source, target):
    if not source.is_file() or source.stat().st_size == 0:
        raise FileNotFoundError(f"Required release artifact is missing: {source}")
    if target.is_file() and target.stat().st_size == source.stat().st_size and digest(target) == digest(source):
        return target
    temporary = target.with_suffix(target.suffix + ".tmp")
    copyfile(source, temporary)
    temporary.replace(target)
    return target


def digest(path):
    with path.open("rb") as stream:
        return file_digest(stream, "sha256").hexdigest()


def validate_zip(path):
    with ZipFile(path) as package:
        invalid = package.testzip()
        if invalid:
            raise RuntimeError(f"{path.name} contains a corrupt member: {invalid}")


def ums_portable(source_files, media):
    shared = {
        (UNITY / "Assets/Resources/presentation.json").as_posix(),
        (UNITY / "Assets/Resources/trace-example.json").as_posix(),
        (UNITY / "Assets/ResearchTrace/Shared/Resources/JakartaStudy.json").as_posix(),
        (UNITY / "Assets/ResearchTrace/Shared/Resources/FkiStudies.json").as_posix(),
        "phase-01/trace-example.json",
    }
    files = [(path, member) for path, member in source_files
             if member.startswith(("apps/laravel/", "apps/researchtrace/")) or member in shared]
    files.extend([
        (ROOT / "scripts/portable-php.ini", "runtime/php/php.ini"),
        (ROOT / "scripts/Start ResearchTrace.cmd", "Start ResearchTrace.cmd"),
        (ROOT / "docs/UMS Phase 8.md", "Start Here.md"),
    ])
    files.extend((path, "apps/laravel/storage/app/presentation/" + path.name) for path in media)
    existing = RELEASE / "ResearchTrace-Portable-Web.zip"
    if existing.is_file():
        replacements = {}
        with ZipFile(existing) as package:
            members = set(package.namelist())
            for path, member in files:
                if member not in members or package.getinfo(member).CRC != crc32(path.read_bytes()):
                    replacements[member] = path
            if not ("runtime/php/php.exe" in members and "apps/laravel/vendor/autoload.php" in members):
                raise RuntimeError("The previously built portable archive is missing its runtime or dependencies.")
        if replacements:
            temporary = existing.with_suffix(".zip.tmp")
            try:
                with ZipFile(existing) as source, ZipFile(temporary, "w", ZIP_DEFLATED) as target:
                    for item in source.infolist():
                        if item.filename not in replacements:
                            target.writestr(item, source.read(item))
                    for member, path in replacements.items():
                        target.write(path, member)
                validate_zip(temporary)
                temporary.replace(existing)
            finally:
                temporary.unlink(missing_ok=True)
        else:
            validate_zip(existing)
        return existing

    vendor = ROOT / "apps/laravel/vendor"
    if not (vendor / "autoload.php").is_file():
        raise FileNotFoundError("Install Laravel dependencies before packaging the portable web app.")
    for path in sorted(vendor.rglob("*")):
        if path.is_file() and ".git" not in path.parts:
            if path.name == "auth.json" or path.name.startswith(".env"):
                raise RuntimeError(f"Sensitive vendor file cannot be packaged: {path.name}")
            files.append((path, path.relative_to(ROOT).as_posix()))
    php = ROOT / ".tools/php-8.4.28"
    runtime_files = [php / name for name in ("php.exe", "license.txt", "readme-redist-bins.txt", "README.md")]
    runtime_files.extend(sorted(php.glob("*.dll")))
    runtime_files.extend(php / "ext" / f"php_{name}.dll" for name in
                         ("opcache", "pdo_sqlite", "sqlite3", "mbstring", "openssl", "fileinfo", "curl", "zip"))
    for path in runtime_files:
        if not path.is_file():
            raise FileNotFoundError(f"Portable PHP runtime file missing: {path.name}")
        files.append((path, "runtime/php/" + path.relative_to(php).as_posix()))
    return archive("ResearchTrace-Portable-Web.zip", files)


def main_ums(portable_only=False):
    RELEASE.mkdir(parents=True, exist_ok=True)
    source_files = list(sources())
    media = [checked_copy(BUILDS / "UMSPhase7/ResearchTrace-Windows-x64.zip", RELEASE / "ResearchTrace-Windows-x64.zip"),
             checked_copy(BUILDS / "UMSPhase1/ResearchTrace.mp4", RELEASE / "ResearchTrace.mp4")]
    tour = ROOT / "apps/laravel/storage/app/presentation"
    if not (tour / "ResearchTrace-Walkthrough.mp4").is_file():
        tour = BUILDS / "UMSPhase6"
    for extension in ("mp4", "jpg", "vtt", "json"):
        name = "ResearchTrace-Walkthrough." + extension
        media.append(checked_copy(tour / name, RELEASE / name))
    validate_zip(media[0])
    portable = ums_portable(source_files, media)
    print(f"Portable web archive verified: {portable.stat().st_size:,} bytes.", flush=True)
    if portable_only:
        return

    guide = checked_copy(ROOT / "docs/UMS Phase 8.md", RELEASE / "Start Here.md")
    verification = checked_copy(ROOT / "docs/UMS Phase 8 Verification.md", RELEASE / "Verification.md")
    source = archive("ResearchTrace-Source.zip", source_files)
    project = ROOT / UNITY
    art = project / "ArtSource"
    imports = project / "Assets/ResearchTrace/Shared/Resources/ResearchAssets"
    logos = project / "Assets/ResearchTrace/Shared/Resources/UMS"
    models = sorted(art.glob("*.blend"))
    fbx = sorted(imports.glob("*.fbx"))
    if len(models) != 7 or len(fbx) != 7:
        raise RuntimeError("The final submission requires seven editable Blender models and seven Unity imports.")
    blender = archive("ResearchTrace-Blender-Assets.zip", ((path, path.relative_to(project).as_posix())
        for path in models + [art / "build_research_assets.py"] + fbx + [imports / "StaffBadge.png"] + sorted(logos.glob("*.png"))))
    stills = sorted((ROOT / "apps/laravel/public/ui/campus").glob("*.jpg"))
    if len(stills) != 8:
        raise RuntimeError("The eight Unity campus and room stills are required.")
    evidence = archive("ResearchTrace-Stills.zip", ((path, path.name) for path in stills))
    artifacts = (guide, verification, portable, source, blender, evidence, *media)
    manifest = RELEASE / "SHA256SUMS.txt"
    manifest.write_text("\n".join(f"{digest(path)}  {path.name}" for path in artifacts) + "\n", encoding="utf-8")
    submission = archive("ResearchTrace-UMS-Academic-Submission.zip", ((path, path.name) for path in (*artifacts, manifest)), ZIP_STORED)
    print(f"Academic submission verified: {submission.stat().st_size:,} bytes.", flush=True)


if __name__ == "__main__":
    parser = ArgumentParser(description=__doc__)
    target = parser.add_mutually_exclusive_group()
    target.add_argument("--presentation", action="store_true", help="package the release with subject panels")
    target.add_argument("--campus", action="store_true", help="package the completed campus release")
    target.add_argument("--ums", action="store_true", help="package the final UMS/FKI academic submission")
    target.add_argument("--ums-portable", action="store_true", help="package the UMS portable web app for rehearsal")
    options = parser.parse_args()
    if options.ums or options.ums_portable:
        RELEASE = BUILDS / "UMSPhase8"
        main_ums(options.ums_portable)
        raise SystemExit(0)
    if options.presentation:
        RELEASE = BUILDS / "Presentation"
    if options.campus:
        RELEASE = BUILDS / "CampusPhase6"
        GUIDE = Path("docs/Campus Phase 6.md")
    main(options.campus)
