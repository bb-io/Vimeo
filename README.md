# Blackbird.io Vimeo [Beta]

Blackbird is the new automation backbone for the language technology industry. Blackbird provides enterprise-scale automation and orchestration with a simple no-code/low-code platform. Blackbird enables ambitious organizations to identify, vet and automate as many processes as possible. Not just localization workflows, but any business and IT process. This repository represents an application that is deployable on Blackbird and usable inside the workflow editor.

## Introduction

<!-- begin docs -->

Vimeo is a video hosting and sharing platform. Use this app to upload and organize videos and to review multilingual subtitles and captions.

## Before setting up

Make sure you have a Vimeo account that owns, or can manage, the videos you want to work with. The app supports two connection types:

- **OAuth** - sign in to Vimeo and authorize Blackbird. No developer app is needed.
- **Personal access token** - use a token generated in your own Vimeo developer app.

To create a personal access token:

1. Create or open an app in [Vimeo My Apps](https://developer.vimeo.com/apps).
2. Generate a personal access token under **Authenticated (you)**. To work with subtitles and captions, generate it as the account that owns the videos.
3. Select the scopes your workflows need:

| Workflow | Vimeo scopes |
| --- | --- |
| Search and read videos, folders or text tracks, or monitor new videos | `public` and `private` |
| Upload or import videos | `upload` and `edit`, in addition to read scopes |
| Update videos or text track settings | `edit`, in addition to read scopes |
| Upload WebVTT subtitles or captions | `upload` and `edit`, in addition to read scopes |
| Create folders | `create`, in addition to read scopes |
| Add videos to folders | `interact`, in addition to read scopes |

Vimeo may require [upload approval](https://help.vimeo.com/hc/en-us/articles/12427803706001-How-to-request-API-upload-access) for your own developer app. Available privacy options and limits depend on your Vimeo plan.

## Connecting

1. Navigate to **Apps** and search for **Vimeo**.
2. Click **Add Connection**.
3. Name your connection for future reference, e.g. 'My Vimeo connection'.
4. Select the connection type:
   - **OAuth**: click **Authorize connection**, sign in to Vimeo and authorize access.
   - **Personal access token**: paste the token.
5. Click **Connect** and confirm that the connection appears and the status is **Connected**.

If you connected with OAuth before version 1.1 and want to use **Add video to folder**, reconnect to grant the additional `interact` scope.

## Actions

### Videos

- **Upload video** sends the file's download URL to Vimeo, which fetches the video. If **Name** is omitted, the title defaults to the file name. If **PrivacyView** is omitted, Vimeo's default visibility applies. This action has no outputs.

### Video library

- **Search videos** finds videos in the connected account, optionally by search term or folder. Returns up to 50 results by default and 500 at most. In a folder, the search term matches titles and descriptions.
- **Get video** returns video metadata, privacy, upload status and transcoding status. Use **Ready to play** to route the next workflow steps.
- **Update video** changes the title, description, visibility or download setting. Omitted fields keep their current values.

### Uploads

- **Upload video file** sends a file directly to Vimeo and returns the video ID. The file must have a known size. If the title is omitted, the file name is used. The video is private unless you choose another visibility.
- **Import video from URL** asks Vimeo to fetch a video from a direct HTTPS URL. The link must work without cookies or authorization headers, and a presigned link should stay valid for at least six hours. The video is private unless you choose another visibility.

### Folders

- **Search folders** returns the folders of the connected account.
- **Create folder** creates a folder with the given name.
- **Add video to folder** adds an existing video to a folder.

### Text tracks

- **Search text tracks** lists the subtitles and captions of a video with their IDs, languages, types and active status.
- **Download text track** downloads a subtitle or caption track as a WebVTT file.
- **Upload text track** adds a UTF-8 WebVTT file of up to 10 MB. The track is a subtitle by default. Enable **Make active** to show it in the player after upload.
- **Update text track** renames, activates or deactivates a track.

Video inputs accept a selected video, a numeric ID or a standard Vimeo video URL. To choose a text track from the list, select the video first.

## Events

- **On new video added** starts one Flight per new video in the connected account. The first poll only sets the starting point and does not start any Flights. A video may still be uploading or transcoding when the Flight starts.

## Example

Review a subtitle translation before publishing it:

1. Start with **On new video added**.
2. Find the source subtitle with **Search text tracks** and pass its ID to **Download text track**.
3. Translate the WebVTT file, keeping the cue timings. Pass the result to **Upload text track**, set the target language and leave **Make active** off.
4. Add a Checkpoint. On approval, pass the text track ID to **Update text track** and enable **Active**.

## Limitations

- Transcoding runs asynchronously. Use **Get video** to check **Ready to play** before steps that need a playable video.
- If an upload fails and the error reports a video or text track ID, check that item in Vimeo before retrying to avoid duplicates.

## Feedback

Do you want to use this app or do you have feedback on our implementation? Reach out to us using the [established channels](https://www.blackbird.io/) or create an issue.

<!-- end docs -->
