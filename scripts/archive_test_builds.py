"""Preserve exact successful CI artifacts as tagged GitHub test prereleases."""
import hashlib, json, os, pathlib, subprocess, tempfile
repo = os.environ["GH_REPO"]
def gh(*args, **kwargs):
    return subprocess.run(["gh", *args], check=True, **kwargs)
for version in json.loads(pathlib.Path("docs/test-builds.json").read_text()):
    tag = version["tag"]
    # A published archive is immutable here: never overwrite existing assets or tags.
    releases = json.loads(subprocess.check_output(["gh", "api", f"repos/{repo}/releases?per_page=100"]))
    existing = next((r for r in releases if r["tag_name"] == tag), None)
    if existing and not existing["draft"]:
        wanted = {a["name"] for a in version["assets"]} | {"SHA256SUMS.txt"}
        present = {a["name"] for a in existing["assets"]}
        if not wanted <= present:
            raise RuntimeError(f"{tag} exists with incomplete assets; inspect manually.")
        print(f"Already preserved: {tag}", flush=True)
        continue
    if existing:
        raise RuntimeError(f"A draft already exists for {tag}; inspect before retrying.")
    with tempfile.TemporaryDirectory() as directory:
        root = pathlib.Path(directory)
        checksums = []
        for asset in version["assets"]:
            metadata = json.loads(subprocess.check_output(["gh", "api", f"repos/{repo}/actions/artifacts/{asset['id']}"]))
            if metadata["expired"]:
                raise RuntimeError(f"Artifact {asset['id']} has expired.")
            if metadata["workflow_run"]["head_sha"] != version["commit"]:
                raise RuntimeError("Artifact source commit mismatch")
            target = root / asset["name"]
            with target.open("wb") as output:
                gh("api", f"repos/{repo}/actions/artifacts/{asset['id']}/zip", stdout=output)
            checksum = hashlib.sha256(target.read_bytes()).hexdigest()
            checksums.append(f"{checksum}  {asset['name']}")
        (root / "SHA256SUMS.txt").write_text("\n".join(checksums) + "\n")
        notes = root / "notes.md"
        notes.write_text(
            f"Historical test build **{version['version']}**, build **{version['build']}**.\n\n"
            + version["note"] + "\n\n"
            + f"Exact source commit: `{version['commit']}`.\n\n"
            + "Unsigned testing packages, not Microsoft Store upload files. Enable Developer Mode for loose development registration. "
            + "Where included, extract the development ZIP and run its versioned Install script using Windows PowerShell. "
            + "Release-validation archives are compilation outputs, not signed installers.\n\n"
            + "Actual printing requires Windows testing. SHA256SUMS.txt verifies each original ZIP. "
            + "Release assets remain available independently of Actions artifact retention.\n"
        )
        gh("release", "create", tag, "--target", version["commit"], "--title",
           f"Print 2 Image / Print to Image {version['version']} — testing",
           "--notes-file", str(notes), "--prerelease", "--draft")
        gh("release", "upload", tag, *[str(root / a["name"]) for a in version["assets"]], str(root / "SHA256SUMS.txt"))
        gh("release", "edit", tag, "--draft=false", "--prerelease", "--latest=false")
        print(f"Preserved: {tag}", flush=True)
