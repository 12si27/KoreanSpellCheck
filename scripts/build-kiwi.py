"""Build and package the pinned Kiwi dependency on a native runner."""
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tarfile
import zipfile

rid = sys.argv[1]
source = Path("kiwi-source")
build = source / "build"
assets = Path("kiwi-assets").resolve()
assets.mkdir()
version = "0.25.0"
arch = "arm64" if rid.endswith("-arm64") else "x86_64"
# MSVC aliases distinct NEON vector types, which makes Kiwi's NEON
# overloads collide. Keep the ARM64 binary target and use Kiwi's scalar code.
kiwi_arch = "other" if rid == "win-arm64" else arch
options = [
    "-DCMAKE_BUILD_TYPE=Release", f"-DKIWI_CPU_ARCH={kiwi_arch}",
    "-DKIWI_BUILD_DYNAMIC=ON", "-DKIWI_BUILD_CLI=OFF",
    "-DKIWI_BUILD_EVALUATOR=OFF", "-DKIWI_BUILD_MODEL_BUILDER=OFF",
    "-DKIWI_BUILD_TEST=OFF", "-DKIWI_USE_MIMALLOC=OFF",
]
if rid.startswith("win-"):
    vswhere = Path(os.environ["ProgramFiles(x86)"]) / "Microsoft Visual Studio/Installer/vswhere.exe"
    vs_version = subprocess.check_output(
        [str(vswhere), "-latest", "-property", "installationVersion"], text=True
    ).strip().split(".")[0]
    generator = {"17": "Visual Studio 17 2022", "18": "Visual Studio 18 2026"}[vs_version]
    options += ["-G", generator, "-A", "ARM64" if arch == "arm64" else "x64"]
    if arch == "arm64":
        # Use streamvbyte's scalar path with MSVC ARM64. This revision includes
        # x86 intrinsics for every MSVC target and assumes GNU macros for NEON.
        header = source / "third_party/streamvbyte/src/streamvbyte_isadetection.h"
        content = header.read_text()
        arm = "#if defined(__aarch64__) || defined(_M_ARM64) || defined(_M_ARM64EC)"
        sse = "#include <tmmintrin.h>\n#include <smmintrin.h>"
        if content.count(arm) != 1 or content.count(sse) != 1:
            raise RuntimeError("Review the streamvbyte MSVC ARM64 patch")
        content = content.replace(arm,
                                  "#if (defined(__aarch64__) || defined(_M_ARM64) || defined(_M_ARM64EC)) && !defined(_MSC_VER)")
        header.write_text(content.replace(sse, "#if defined(_M_IX86) || defined(_M_AMD64)\n" + sse + "\n#endif"))

        # CPU dispatch would otherwise still select the incompatible NEON code.
        options.append("-DKIWI_USE_CPUINFO=OFF")
    library = build / "Release" / "kiwi.dll"
elif rid.startswith("osx-"):
    options += [f"-DCMAKE_OSX_ARCHITECTURES={arch}", "-DCMAKE_OSX_DEPLOYMENT_TARGET=14.0"]
    library = build / "libkiwi.dylib"
else:
    library = build / "libkiwi.so"

subprocess.run(["cmake", "-S", str(source), "-B", str(build), *options], check=True)
subprocess.run(["cmake", "--build", str(build), "--config", "Release", "--target", "kiwi", "--parallel", "2"], check=True)

if rid.startswith("osx-"):
    metadata = subprocess.check_output(["xcrun", "vtool", "-show-build", str(library)], text=True)
    minimums = [line.split()[1] for line in metadata.splitlines()
                if line.split()[:1] == ["minos"]]
    if minimums != ["14.0"]:
        raise RuntimeError(f"Expected macOS 14.0 deployment target:\n{metadata}")
    imports = subprocess.check_output(["xcrun", "nm", "-u", str(library)], text=True)
    if "__from_native_exception_pointer" in imports:
        raise RuntimeError("Kiwi imports a libc++ symbol unavailable on macOS 14")

model_archive = Path(f"kiwi_model_v{version}_base.tgz")
url = f"https://github.com/bab2min/Kiwi/releases/download/v{version}/{model_archive}"
subprocess.run(["curl", "-fsSL", "--retry", "3", "-o", str(model_archive), url], check=True)
with model_archive.open("rb") as stream:
    digest = hashlib.file_digest(stream, "sha256").hexdigest()
if digest != "2b32096ce9f48da6aaaf486db01ff46834e7e3dcb92f507879d35e3d2180a2dc":
    raise RuntimeError("Kiwi model archive checksum mismatch")
with tarfile.open(model_archive) as archive:
    members = [entry for entry in archive.getmembers()
               if entry.isfile() and entry.name.startswith("models/cong/base/")]
    archive.extractall(assets, members=members, filter="data")

local_library = assets / library.name
shutil.copyfile(library, local_library)
shutil.copytree("se5/KoreanSpellCheck/kiwi-licenses", assets / "licenses")
env = {**os.environ, "KOREAN_SPELL_CHECK_KIWI_LIBRARY": str(local_library),
       "KOREAN_SPELL_CHECK_KIWI_MODEL": str(assets / "models/cong/base")}
subprocess.run(["dotnet", "test", "se5/KoreanSpellCheck.Tests/KoreanSpellCheck.Tests.csproj",
                "-c", "Release", "--filter", "FullyQualifiedName~KiwiIntegrationTests"], env=env, check=True)

if os.environ.get("GITHUB_SHA"):
    (assets / "BUILD-SOURCE.txt").write_text(
        f"{os.environ['GITHUB_SERVER_URL']}/{os.environ['GITHUB_REPOSITORY']}"
        f"/tree/{os.environ['GITHUB_SHA']}\n",
        encoding="utf-8",
    )

with zipfile.ZipFile(f"kiwi-{version}-{rid}.zip", "w", zipfile.ZIP_DEFLATED) as archive:
    for item in sorted(assets.rglob("*")):
        if item.is_file():
            archive.write(item, item.relative_to(assets))
