# Releasing

The extension is distributed through the Microsoft Store.

1. Push a version tag, such as `1.2.3` or `v1.2.3`. The `Create release from tag` workflow builds a bundle with MSIX
   packages for x64 and ARM64, and attaches it to a GitHub release.
2. Download the `.msixbundle` file from the release.
3. Create a new submission in [Partner Center](https://partner.microsoft.com/dashboard/home), upload the bundle under
   `Packages` and submit it for certification.

The version in `Package.appxmanifest` is set from the tag, so it doesn't have to be updated by hand. Tags have to be
numeric since MSIX doesn't support versions like `1.2.3-beta1`, and each submission needs a higher version than the
previous one.

The bundle is not signed, so it can't be installed directly from the GitHub release. The Microsoft Store signs it with
a trusted certificate after the certification.

## Package identity

`Name`, `Publisher` and `PublisherDisplayName` in `Package.appxmanifest` come from `Product identity` in Partner
Center, and `DisplayName` has to be a name that is reserved there. Uploads are rejected if any of them differ.
