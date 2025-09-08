# Before Building #
- Asset bundles must go in the relevant StreamingAssets subfolder
- Ensure a `StreamingAssets` folder exists under the `Assets` directory.
- If it does not, create one.
- Create folders `StreamingAssets/iOS` and `StreamingAssets/Android` if they don't exist.
- Add the iOS asset bundles to the `StreamingAssets/iOS` folder
- Add the Android asset bundles to the `StreamingAssets/Android` folder

# Export for iOS #
- Remove `StreamingAssets/Android` folder and store it in a safe location **outside** the Unity project.
- Export the Unity project via the Flutter->Export iOS (Release) menu option.
- Once the export is successful, add the `Android` folder back under `StreamingAssets`

# Export for Android #
- Remove `StreamingAssets/iOS` folder and store it in a safe location **outside** the Unity project.
- Export the Unity project via the Flutter->Export Android (Release) menu option.
- Once the export is successful, add the `iOS` folder back under `StreamingAssets`