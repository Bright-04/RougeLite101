# Releasing

A release is made by GitHub Actions (`.github/workflows/release.yml`) from a version tag. It runs the EditMode tests, builds for Windows x64 and publishes the zip with the text from `CHANGELOG.md`.

## Make a release

1. Set the new version in Project Settings > Player > Version, for example `0.33.0`.
2. Add a section `## 0.33.0` at the top of `CHANGELOG.md`.
3. Merge both into `main`.
4. Tag that commit and push the tag: `git tag v0.33.0`, then `git push origin v0.33.0`.
5. Approve the run on the Actions page.

The run stops if tag, project version and changelog do not match. To test and build without publishing, start the workflow by hand on the Actions page.

## Numbers

- Before 1.0.0: the middle number goes up for new content, the last one for fixes.
- 1.0.0 is the first complete game.

## Set up once

The build needs a Unity login. In the repository settings on GitHub:

1. Under Environments, create `release` and add yourself as a required reviewer. Without this, everyone with write access can use the login.
2. In that environment, add the secrets `UNITY_EMAIL` and `UNITY_PASSWORD`. A free Unity Personal account is enough.

The password must not start with `@`: the build action then fails and shows the rest of it in the log. An account of its own, only for builds, is the safest choice.
