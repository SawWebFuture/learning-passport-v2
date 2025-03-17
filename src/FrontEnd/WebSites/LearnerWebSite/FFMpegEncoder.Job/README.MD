# FFMpeg Encoder

## Overview
FFMpeg Encoder is a basic video encoding dotnet project designed to replace the core functionality of Azure Media Services in the Learner Website by using FFMpeg.

The solution supports encoding a set of video formats (.mp4, .3gp, .3g2, .3gp2, .avi, .mpeg, .mpg, .wmv, .vob, .mkv, .flv, .dv, .ts, .asf, .m4v, .mov.) and audio formats (.mp3, .ogg), and generates DASH (Dynamic Adaptive Streaming over HTTP) and HLS (HTTP Live Streaming) outputs, which will be used by the web application.

The primary goal of this solution is to provide a straightforward and cost-effective alternative to Azure Media Services for the Learner Website, focusing solely on the essential encoding and packaging features needed for video streaming in the web application. It is important to note that this implementation is intentionally minimal and does not aim to replicate the full suite of features, scalability, or robustness offered by Azure Media Services.

## Architecture Overview
![FFMpeg Logo](./docs/images/high-level-architecture.jpg)

This solution is designed to process and encode videos using a combination of Azure services and FFmpeg. Below is an overview of the key components and their interactions:

1. **User Interaction**: An administrator uses the Learner Website to upload a video file. The upload flow is the same flow the Learner Website had with Azure Media Services.

2. **Storage**: The uploaded video file is stored in an Azure Storage Account, which serves as the repository for input assets.

3. **Service Bus**: Once the video is uploaded, the Learner Website backend sends a message to an Azure Service Bus queue and creates an ActiveMediaJobs entity in the SQL Server Database. This message contains the necessary information to initiate the encoding process, e.g.: video file name, input container where the video is located, and ouput container where the encoding output should be uploaded.

4. **Event-Driven Container App Job**: 
   - This component is an Azure Container App configured to monitor the Service Bus queue for new messages.
   - When a message is detected, the Container App triggers a job execution by creating a new instance based on a Docker image that includes the FFmpeg encoder.
   - The Container App instance reads the message from the queue and performs the required steps to encode the video using FFmpeg, generating DASH/HLS output.

5. **Post-Encoding**:
   - After encoding, the generated outputs (DASH/HLS) are uploaded back to the Azure Storage Account as static assets.
   - The Container App then updates the encoding job status in the platform's SQL Server database (CT Platform DB).

6. **Content Delivery**: The encoded video assets are served to users through Azure Front Door, ensuring fast and reliable content delivery.

7. **Supporting Services**:
   - **Application Insights** is used for monitoring and logging.

### Key Points
- **Event-Driven Scaling**: The container app jobs are designed to scale automatically based on the number of messages in the Service Bus queue. This allows for efficient use of resources, ensuring that encoding jobs are handled promptly without unnecessary resource allocation.

- **Containerized FFmpeg**: The encoding process is handled by instances of Azure Container Apps that run Docker containers with the FFmpeg encoder. This approach allows for consistent, isolated, and reproducible encoding environments.

## How the encoder works

The encoder follows a structured process to ensure that each video file is successfully encoded and prepared for streaming. At high level, the encoder job will read the message, and if it is valid message, it will use a resiliency pipeline with a retry strategy (up to 5 retries) to process the message and perform the ecoding. 

Below is an overview of the typical steps involved:

1. **Message Handling**:
   - The encoder starts by reading a message from queue in "receive and delete" mode, ensuring that messages are processed only once.
   - It parses the message payload and performs validation checks to ensure that all necessary information is present and correct.

2. **Preparation**:
   - The encoder creates the required directories within the container’s file system or attached file share to organize the input and output files.
   - It retrieves the active media job associated with the video from the database.
   - The encoder then updates the encoding status of the job to `RUNNING` to indicate that the process has started.

3. **Asset Management**:
   - The video file is downloaded from the storage account to the container's volume or file share, where the encoding will take place.
   - If the asset is a video file, a thumbnail is generated as part of the preparation step.

4. **FFmpeg Argument Processor**:
   - The encoder utilizes an FFmpeg argument processor tailored to the specific type of asset. This processor constructs the necessary FFmpeg command to perform the encoding.
   - The encoding process is initiated, during which FFmpeg generates both the download video output and the DASH/HLS streaming output in a single command.

5. **Output Management**:
   - Upon completion of the encoding, the generated output assets (including video files and streaming manifests) are uploaded to the designated output container in Azure Storage.
   - The encoding status is then updated to `FINISHED` in the database, signaling the successful completion of the job.

### Key Points
- **Encoding progress**: The progress tracking of the whole encoding process takes into account three key steps: downloading the asset, performing the encoding, and uploading the output. Each of these steps contributes to the overall progress based on a predefined weight, reflecting the relative time each step typically takes (10% of the total progress for the download, 80% of the total progress for the encoding and 10% of the total progress for the upload). These weights are assigned based on general observations of how long each step usually takes in the process. As the encoder progresses through each step, it calculates the combined progress using the assigned weights, and notifies the update every time that there is an update or during a time/progress interval (by default, we are just notifying during intervals to avoid accessing the database context multiple times per second).
- **FFmpeg Argument Processor**: The encoder relies on FFMpegCore, a .NET library that provides a powerful and flexible interface for working with the FFmpeg multimedia framework within .NET applications. The FFMpegArgumentProcessor is an abstraction designed to handle the construction, management and execution of FFMpeg command-line arguments. We created some extension methods for this encoding use case so given an asset (video or audio), set of encoding presets and scenarios we found, return the corresponding processor (FFMpeg command-line arguments) to perform the encoding.


## Deployment

In the current state of the project, the deployment scripts are in **src\FrontEnd\WebSites\LearnerWebSite\MlxAzureResourceGroup** path. They were developed and tested taking into account that the preview evironment already exists. For new environment deployments, feel free to make the necessary changes.

### Scripts
#### ./1-create-acr.ps1

It creates/updates an Azure Container Registry, builds the docker image and pushes the image to the ACR. Because the solution depends on existing projects, the build context is the **src** directory, and the **.dockerignore** file is placed there.

Params:
- resourceGroupName: name of the resource group where the ACR will be created (or it is located)
- imageTag: tag for the docker image. Default: latest
- containerRegistryName: name of the ACR. Default: acrffmpegencodingjob

#### ./2-deploy-ffmpeg-resources.ps1

It deploys the required resources for the FFMpeg Encoder.

Params:
- resourceGroupName: name of the resource group where the resources will be created (same rg as the existing preview environment)
- storageAccountName: name of the existing storage account where the input assets are uploaded and output assets will be uploaded.
- fileShareName: name of the existing fileshare that the managed environment will use for storage.
- sqlServerName: name of the existing SQL Server instance (including full FQDN)
- sqlDatabaseName: name of the esting SQL Database used by the Learner Website.
- stackName: prefix that will be used for naming the stack and the resources. 
- appServiceName: name of the app service where the Learner Website is deployed. It will be used to get the system assigned identity and assign to it the required roles.
- appInsightsName: name of the existing appliation insights where the new log anaylticis worspace will be assigned.
- containerRegistryName: name of the container registry the image of the encoder is located.
- imageTag: tag of the image we want to use for the encoder.

Azure Resources:
- Storage Account: existing storage accountthat the solution will use to get  assets and to upload the outputs to them.
- File Share Service: existing file share service that the solution will use as storage for the managed environment of the container apps.
- SQL Server/Database: existing SQL Server that Learner Website uses. The solution will use to get access to the corresponding entities and update the active media job status.
- App Service: existing app service where the Learner Website is deployed. The deployment scripts needs access to that resource to obtain its system managed identity to assign the service bus sender role to the identity, so the upload process can send the message to the service bus queue.
- App Insights: existing app insights instance that the solution will uses to assign the log analytics workspace that creates for the container app jobs.
- Service Bus: new resource. It is used for sending and receiving messages.
- User Assigned Identity: new resource. It uses for granting access to the container app job to required resources.
- Managed Environment: new resource. Managed environment requierd for the container apps.
- Container App Job: new resource. Container app resource that will handle the scaling of the jobs. It manages the details of Kubernetes and container orchestration for us.

### Container settings

Fixed settings like encoder settings (presets) are defined in the appsettings.json of the solution (it is being copy during the build of the image).

| Property Name                                                | Type                       | Description                                                      |
|--------------------------------------------------------------|----------------------------|------------------------------------------------------------------|
| ConnectionStrings__MlxContainer                              | `string`                   | Connection string for MlxContainer. Default: empty (is obtained from the environment variables).                              |
| MlxStorageConnectionString                                   | `string`                   | Storage connection string for Mlx. Default: empty (is obtained from the environment variables).                               |
| KeyVaultIntegrated                                           | `bool`                     | Indicates if Key Vault is integrated.  Default: false (is obtained from the environment variables).                            |
| Settings__ServiceBusSettings__Namespace                      | `string`                   | Service Bus namespace.  Default: empty (is obtained from the environment variables).                                          |
| Settings__ServiceBusSettings__Queue                          | `string`                   | Service Bus queue name used by the encoding job. At the moment is defined as a constant.               |
| Settings__WorkingDirectory                                   | `string`                   | Encoding job working directory.  Default: /mnt/share (is obtained from the environment variables).                                 |
| Settings__EncoderSettings__Presets                           | `List<Rendition>`          | List of encoding presets.                                        |
| Settings__EncoderSettings__AudioBitrate                      | `int`                      | Audio bitrate. Default: 128000 . At the moment is defined as constant.                                                    |
| Settings__EncoderSettings__ThumbnailHeight                   | `int`                      | Height of the thumbnail. Default: 480.                                      |
| Settings__EncoderSettings__DownloadVideoPreset               | `Rendition?`               | Preset for encoding the download video.                          |
| Settings__EncoderSettings__LogFFMpegOutputToStdOut           | `bool`                     | Indicates if the encoding job should log the FFMpeg output to stdout. Default: false (is obtained from environment variable). |
| Settings__EncoderSettings__ProgressNotificationPercentageInterval | `int`                      | Percentage interval to trigger progress notification. Default: 10 . At the moment is defined as constant.            |
| Settings__EncoderSettings__ProgressNotificationSecondsInterval    | `int`                      | Seconds interval to trigger progress notification.Default: 10 . At the moment is defined as constant.               |
| Settings__MaxRetryAttemps                                    | `int`                      | Max retry count for the encoding job. Default: 5 . At the moment is defined as constant.                             |
| Settings__RetryDelay                                         | `int`                      | Delay between retries (in seconds). Default: 5 . At the moment is defined as constant.                                             |
   |  

<br>
<br>
Environment settings are defined in the deployment bicep.

| Name                                                   | Value                                        | Secret Reference                         |
|--------------------------------------------------------|----------------------------------------------|------------------------------------------|
| AZURE_CLIENT_ID                                        | `The id of the managed identity.`                   |                                          |
| MlxStorageConnectionString                             | `The connection string of the storage account.`                                             | `YES` |
| ConnectionStrings__MlxContainer                        | `The connection string of the SQL Server Database.`                                              | `YES`          |
| Settings__ServiceBusSettings__Namespace                | `Service Bus namesapce.`                       |                                          |
| Settings__WorkingDirectory                             | `container app job working directory. Default: /mnt/share.`                           |                                          |
| Settings__AzureStorageSettings__FileShareName          | `Name of the fileshare.`                              |                                          |
| Settings__EncoderSettings__LogFFMpegOutputToStdOut     | `Flag that indicates if the container should log FFMpeg output to stdout. Default: false`                    |                                          |
| KeyVaultIntegrated                                     | `Flag that indicates if the solution uses key vault to get secrets.Required by the SecretsHeper clas in MLXLearningWebSite solution.  Default value: false.`                      |                                          |
| APPLICATIONINSIGHTS_CONNECTION_STRING                 | `The connection string of the application insights instance.` |                                          |

## Encoding presets

The encoding presets listed below were defined by approximation taking into account the transform resource **transforms@2022-07-01** defined in the [deployment bicep](https://dev.azure.com/oneCELA/TSI-MicrosoftCommunityTraining/_git/CT-RPaaS?path=/ArmTemplates/DataPlane/modules/mediaservice.bicep) in CT-RPaaS repository, and from an output.json file that AMS generates when process an asset (we selected one arbitrarily).

From the bicep file, we considered the resolution and the bitrate. 
From the AMS output.json file, we analyzed the values and tried to identify the parameters and approximate the settings/values.

Example of video track in AMS output.json
```json
 {
   "Id": 1,
   "FourCC": "avc1",
   "Profile": "High",
   "Level": "4.0",
   "Width": "1920",
   "Height": "1080",
   "DisplayAspectRatioNumerator": 16.0,
   "DisplayAspectRatioDenominator": 9.0,
   "Framerate": 25.0,
   "Bitrate": 4178808,
   "TargetBitrate": 4070000,
   "MesCodec": "avc1",
   "MesEncodingComplexity": "Balanced"
}
```
### Preset definition
| Property         | FFmpeg Argument Example                        | Description                                                                                                                                               |
|------------------|-----------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Resolution`     | `[v0]scale=w=-1:h={resolution}[v0out];` | Resolution of the video preset. It represents the height of the video. When configured, the process retains the aspect ratio and discards width and height. Used in `-filter` and `-filter_complex`|
| `Width`          | `[v0]scale=w={width}:h={height}[v0out];`| Width of the video. Configured when the width of the rendition is required; discarded if resolution is configured. Used in `-filter` and `-filter_complex`.                                        |
| `Height`         | `[v0]scale=w={width}:h={height}[v0out];`| Height of the video. Configured when the height of the rendition is required; discarded if resolution is configured. Used in `-filter` and `-filter_complex`.                                      |
| `Name`           | `DOES NOT APPLY`                                     | Name of the rendition. Used as an alias for a video stream in the FFmpeg command.                                                                          |
| `FrameRate`      | `-r {frameRate}`                        | Frame rate of the video.                                                                                                                                  |
| `BitRateExpected`| `-b:v {bitRateExpected}`                | Expected bitrate for the video.                                                                                                                           |
| `BitRateMax`     | `-maxrate {bitRateMax}`                 | Maximum bitrate for constant bitrate. If min and max rate are set to the same value, the bitrate will remain constant.                                    |
| `BitRateMin`     | `-minrate {bitRateMin}`                 | Minimum bitrate for constant bitrate.                                                                                                                     |
| `BufferSize`     | `-bufsize {bufferSize}`                 | Buffer size, dependent on the profile level of the video being encoded.                                                                                   |
| `Preset`         | `-preset {preset}`                      | Encoder preset (e.g., ultrafast, superfast, veryfast, fast, medium, slow, veryslow). We set `medium` as the default encoder preset for all presets/renditions.                                               |
| `KeyIntMin`      | `-keyint_min {keyIntMin}`               | Minimum keyint interval (GOP length), the minimum distance between I-frames. Recommended default: 25.                                                     |
| `KeyInt`         | `-g {keyInt}`                           | Keyframe interval (GOP length), the maximum distance between I-frames. Recommended default: 250.                                                          |
| `ScTreshold`     | `-sc_threshold {scTreshold}`            | Sensitivity of x264's scene cut detection. Recommended default: 40.                                                                                       |
| `Profile`        | `-profile {profile}`                    | Encoding profile for H264 codec (e.g.: baseline, main, high). We set `high` as the default value for all presets/renditions.                                                                                              |
| `Level`          | `-level {level}`                        | Level of the H264 codec, defining capabilities such as resolution, bit rate, and frame rate.                                                              |
| `BFrames`        | `-bf {bFrames}`                         | Maximum number of concurrent B-frames that x264 can use. Default: 3.                                                                                      |
| `AdaptiveBFrame` | `-b_strategy {adaptiveBFrame}`          | Strategy used by x264 to decide when to use B-frames.                                                                                                      |
| `Slices`         | `-slices {slices}`                      | Number of slices used by x264, forces rectangular slices.                                                                                                  |
| `ReferenceFrames`| `-refs {referenceFrames}`               | Number of reference frames each P-frame can use. Range: 0-16. Default: 3.                                                                                 |
| `EntropyEncoder` | `-coder {entropyEncoder}`               | Sets the entropy encoder.                                                                                                                                 |
| `Alias`          | `v{alias}`    | An alias we added to identify the video streams in the command. 


> **Note:** We are not using all settings in current presets/renditions. Just the ones we can see in the presets listed below. We can only configure the parameters listed in the table (please validate to which ffmpeg option corresponds each one). In order to add new settings, review what are the necessary changes you have to apply in `FFMpegArgumentProcessorHelper.cs` (helper that gets the FFMpeg Command)  and `FFMpegParameters.cs` (class where we defefine the video encoder parameters as a dictionary preset-value:ffmpeg-argument).

#### 1080p
- **Resolution:** 1080
- **Frame Rate:** 25.0 fps
- **Bit Rate (Expected/Min/Max):** 4070k
- **Preset:** medium
- **Profile:** high
- **Level:** 4.0
- **B-Frames:** 3
- **Reference Frames:** 3
- **Slices:** 0
- **Adaptive B-Frame:** 1
- **Entropy Encoder:** ac

#### 720p
- **Resolution:** 720
- **Frame Rate:** 25.0 fps
- **Bit Rate (Expected/Min/Max):** 2110k
- **Preset:** medium
- **Profile:** high
- **Level:** 3.1
- **B-Frames:** 3
- **Reference Frames:** 3
- **Slices:** 0
- **Adaptive B-Frame:** 1
- **Entropy Encoder:** ac

#### 540p
- **Resolution:** 540
- **Frame Rate:** 25.0 fps
- **Bit Rate (Expected/Min/Max):** 1330k
- **Preset:** medium
- **Profile:** high
- **Level:** 3.1
- **B-Frames:** 3
- **Reference Frames:** 3
- **Slices:** 0
- **Adaptive B-Frame:** 1
- **Entropy Encoder:** ac

#### 360p
- **Resolution:** 360
- **Frame Rate:** 25.0 fps
- **Bit Rate (Expected/Min/Max):** 690k
- **Preset:** medium
- **Profile:** high
- **Level:** 3.0
- **B-Frames:** 3
- **Reference Frames:** 3
- **Slices:** 0
- **Adaptive B-Frame:** 1
- **Entropy Encoder:** ac

#### 272p
- **Resolution:** 272
- **Frame Rate:** 25.0 fps
- **Bit Rate (Expected/Min/Max):** 430k
- **Preset:** medium
- **Profile:** high
- **Level:** 2.1
- **B-Frames:** 3
- **Reference Frames:** 3
- **Slices:** 0
- **Adaptive B-Frame:** 1
- **Entropy Encoder:** ac

#### 180p
- **Resolution:** 180
- **Frame Rate:** 25.0 fps
- **Bit Rate (Expected/Min/Max):** 230k
- **Preset:** medium
- **Profile:** high
- **Level:** 1.2
- **B-Frames:** 3
- **Reference Frames:** 3
- **Slices:** 0
- **Adaptive B-Frame:** 1
- **Entropy Encoder:** ac

#### 136p
- **Resolution:** 136
- **Frame Rate:** 25.0 fps
- **Bit Rate (Expected/Min/Max):** 100k
- **Preset:** medium
- **Profile:** high
- **Level:** 1.2
- **B-Frames:** 3
- **Reference Frames:** 3
- **Slices:** 0
- **Adaptive B-Frame:** 1
- **Entropy Encoder:** ac

#### Example of FFMpeg command
```bash
ffmpeg \
    -i "/mnt/share/input-5e3871f5-2fe1-4dda-a38c-962cbe0dd5fe/bOPtsgA8n_ou8i17y3.mkv" \
    -filter:v "scale=w=-2:h=360" \
    -c libx264 \
    -x264-params "nal-hrd=cbr:force-cfr=1" \
    -r 25 \
    -b 690k \
    -maxrate 690k \
    -minrate 690k \
    -preset medium \
    -profile high \
    -level 3.0 \
    -bf 3 \
    -b_strategy 1 \
    -slices 0 \
    -refs 3 \
    -coder ac \
    -c:a aac \
    -b:a 128000 \
    -f mp4 "/mnt/share/output-5e3871f5-2fe1-4dda-a38c-962cbe0dd5fe/video/download.mp4" \
    -y \
    -filter_complex "[0:v]split=7[v1080in0][v720in1][v540in2][v360in3][v272in4][v180in5][v136in6]; \
        [v1080in0]scale=w=-2:h=1080,pad=iw:ih:(ow-iw)/2:(oh-ih)/2[v1080out0]; \
        [v720in1]scale=w=-2:h=720,pad=iw:ih:(ow-iw)/2:(oh-ih)/2[v720out1]; \
        [v540in2]scale=w=-2:h=540,pad=iw:ih:(ow-iw)/2:(oh-ih)/2[v540out2]; \
        [v360in3]scale=w=-2:h=360,pad=iw:ih:(ow-iw)/2:(oh-ih)/2[v360out3]; \
        [v272in4]scale=w=-2:h=272,pad=iw:ih:(ow-iw)/2:(oh-ih)/2[v272out4]; \
        [v180in5]scale=w=-2:h=180,pad=iw:ih:(ow-iw)/2:(oh-ih)/2[v180out5]; \
        [v136in6]scale=w=-2:h=136,pad=iw:ih:(ow-iw)/2:(oh-ih)/2[v136out6]" \
    -map "[v1080out0]" -c:v:0 libx264 -x264-params "nal-hrd=cbr:force-cfr=1" \
    -r:v:0 25 -b:v:0 4070k -maxrate:v:0 4070k -minrate:v:0 4070k \
    -preset:v:0 medium -profile:v:0 high -level:v:0 4.0 \
    -bf:v:0 3 -b_strategy:v:0 1 -slices:v:0 0 -refs:v:0 3 -coder:v:0 ac \
    -map "[v720out1]" -c:v:1 libx264 -x264-params "nal-hrd=cbr:force-cfr=1" \
    -r:v:1 25 -b:v:1 2110k -maxrate:v:1 2110k -minrate:v:1 2110k \
    -preset:v:1 medium -profile:v:1 high -level:v:1 3.1 \
    -bf:v:1 3 -b_strategy:v:1 1 -slices:v:1 0 -refs:v:1 3 -coder:v:1 ac \
    -map "[v540out2]" -c:v:2 libx264 -x264-params "nal-hrd=cbr:force-cfr=1" \
    -r:v:2 25 -b:v:2 1330k -maxrate:v:2 1330k -minrate:v:2 1330k \
    -preset:v:2 medium -profile:v:2 high -level:v:2 3.1 \
    -bf:v:2 3 -b_strategy:v:2 1 -slices:v:2 0 -refs:v:2 3 -coder:v:2 ac \
    -map "[v360out3]" -c:v:3 libx264 -x264-params "nal-hrd=cbr:force-cfr=1" \
    -r:v:3 25 -b:v:3 690k -maxrate:v:3 690k -minrate:v:3 690k \
    -preset:v:3 medium -profile:v:3 high -level:v:3 3.0 \
    -bf:v:3 3 -b_strategy:v:3 1 -slices:v:3 0 -refs:v:3 3 -coder:v:3 ac \
    -map "[v272out4]" -c:v:4 libx264 -x264-params "nal-hrd=cbr:force-cfr=1" \
    -r:v:4 25 -b:v:4 430k -maxrate:v:4 430k -minrate:v:4 430k \
    -preset:v:4 medium -profile:v:4 high -level:v:4 2.1 \
    -bf:v:4 3 -b_strategy:v:4 1 -slices:v:4 0 -refs:v:4 3 -coder:v:4 ac \
    -map "[v180out5]" -c:v:5 libx264 -x264-params "nal-hrd=cbr:force-cfr=1" \
    -r:v:5 25 -b:v:5 230k -maxrate:v:5 230k -minrate:v:5 230k \
    -preset:v:5 medium -profile:v:5 high -level:v:5 1.2 \
    -bf:v:5 3 -b_strategy:v:5 1 -slices:v:5 0 -refs:v:5 3 -coder:v:5 ac \
    -map "[v136out6]" -c:v:6 libx264 -x264-params "nal-hrd=cbr:force-cfr=1" \
    -r:v:6 25 -b:v:6 100k -maxrate:v:6 100k -minrate:v:6 100k \
    -preset:v:6 medium -profile:v:6 high -level:v:6 1.2 \
    -bf:v:6 3 -b_strategy:v:6 1 -slices:v:6 0 -refs:v:6 3 -coder:v:6 ac \
    -map 0:a? -c:a aac -b:a 128000 \
    -f dash -use_timeline 1 -use_template 1 \
    -seg_duration 2 -streaming 1 -hls_playlist 1 \
    -hls_master_name manifest.m3u8 \
    -init_seg_name "data/init-stream$RepresentationID$.$ext$" \
    -media_seg_name "data/chunk-stream$RepresentationID$-$Number%05d$.$ext$" \
    -shortest "/mnt/share/output-5e3871f5-2fe1-4dda-a38c-962cbe0dd5fe/manifest.mpd" -y
```