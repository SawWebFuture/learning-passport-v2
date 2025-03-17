// ***********************************************************************
// <copyright file="Camera2ApiNewVersionSupport.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using System;
    using System.Collections.Generic;
    using Android;
    using Android.Content;
    using Android.Content.PM;
    using Android.Graphics;
    using Android.Hardware.Camera2;
    using Android.Hardware.Camera2.Params;
    using Android.Media;
    using Android.OS;
    using Android.Runtime;
    using Android.Support.V4.Content;
    using Android.Util;
    using Android.Views;
    using Java.IO;
    using Java.Lang;
    using Java.Nio;
    using Java.Util;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using Exception = System.Exception;

    /// <summary>
    /// Defines the <see cref="Camera2ApiNewVersionSupport" />
    /// </summary>
    internal class Camera2ApiNewVersionSupport
    {
        /// <summary>
        /// The permission receiver
        /// </summary>
        private PermissionBoardReceiver permissionReceiver;

        /// <summary>
        /// The permission status
        /// </summary>
        public Permission PermissionStatus = Permission.Denied;

        /// <summary>
        /// The context
        /// </summary>
        private readonly Context context;

        /// <summary>
        /// The camera identifier
        /// </summary>
        private string CameraId;

        /// <summary>
        /// The image reader
        /// </summary>
        private ImageReader imageReader;

        /// <summary>
        /// The still capture builder
        /// </summary>
        private CaptureRequest.Builder stillCaptureBuilder;

        /// <summary>
        /// The camera device
        /// </summary>
        public static Android.Hardware.Camera2.CameraDevice cameraDevice;

        /// <summary>
        /// The orientations
        /// </summary>
        private static readonly SparseIntArray ORIENTATIONS = new SparseIntArray();

        /// <summary>
        /// The capture session
        /// </summary>
        public CameraCaptureSession captureSession;

        /// <summary>
        /// The camera closed
        /// </summary>
        private bool cameraClosed;

        /// <summary>
        /// The manager
        /// </summary>
        private CameraManager manager;

        /// <summary>
        /// The characteristics
        /// </summary>
        private CameraCharacteristics characteristics;

        /// <summary>
        /// Defines the localBroadcastManager
        /// </summary>
        private LocalBroadcastManager localBroadcastManager;

        /// <summary>
        /// Defines the callBack
        /// </summary>
        private readonly ClientConstants.IsUserImageTakenForExamQuiz callBack;

        /// <summary>
        /// Defines the TAG
        /// </summary>
        private readonly string TAG = "Camera2ApiNewVersionSupport";

        /// <summary>
        /// Defines the status
        /// </summary>
        private EnumHelper.Status status = EnumHelper.Status.Success;

        /// <summary>
        /// Initializes a new instance of the <see cref="Camera2ApiNewVersionSupport"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="callBack">The callBack<see cref="ClientConstants.IsUserImageTakenForExamQuiz"/></param>
        public Camera2ApiNewVersionSupport(Context context, ClientConstants.IsUserImageTakenForExamQuiz callBack)
        {
            this.context = context;
            this.callBack = callBack;
        }

        /// <summary>
        /// Takes the picture.
        /// </summary>
        public void TakePicture()
        {
            this.Init();
            if (this.HasFrontFacingCamera())
            {
                this.OpenCamera();
            }
        }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        private void Init()
        {
            ORIENTATIONS.Append((int)SurfaceOrientation.Rotation0, 90);
            ORIENTATIONS.Append((int)SurfaceOrientation.Rotation90, 0);
            ORIENTATIONS.Append((int)SurfaceOrientation.Rotation180, 270);
            ORIENTATIONS.Append((int)SurfaceOrientation.Rotation270, 180);
            this.manager = (CameraManager)this.context.GetSystemService(Context.CameraService);
        }

        /// <summary>
        /// Determines whether [has front facing camera].
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        private bool HasFrontFacingCamera()
        {
            try
            {
                for (int i = 0; i < this.manager.GetCameraIdList().Length; i++)
                {
                    string cameraId = this.manager.GetCameraIdList()[i];
                    this.characteristics = this.manager.GetCameraCharacteristics(cameraId);

                    Integer facing = (Java.Lang.Integer)this.characteristics.Get(CameraCharacteristics.LensFacing);
                    if (facing != null && facing == (Java.Lang.Integer.ValueOf((int)LensFacing.Front)))
                    {
                        this.CameraId = cameraId;
                        return true;
                    }
                    else
                    {
                        continue;
                    }
                }
                return false;
            }
            catch (System.Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
                Log.Debug(this.TAG, "Exception occurred while finding camera id and front facing camera availibility" + ex?.Message);
            }
            return false;
        }

        /// <summary>
        /// Opens the camera.
        /// </summary>
        public void OpenCamera()
        {
            string permission = Android.Manifest.Permission.Camera;
            if ((int)Build.VERSION.SdkInt >= (int)Android.OS.BuildVersionCodes.M)
            {
                if (ContextCompat.CheckSelfPermission(this.context, Manifest.Permission.Camera) == Permission.Granted)
                {
                    try
                    {
                        this.manager.OpenCamera(this.CameraId, new CameraStateListener(this), null);
                    }
                    catch (CameraAccessException e)
                    {
                        this.status = EnumHelper.Status.Failure;
                        e.PrintStackTrace();
                        AppCenterSDK_Android.Instance.TrackCustomException(e);
                    }
                    catch (InterruptedException e)
                    {
                        this.status = EnumHelper.Status.Failure;
                        e.PrintStackTrace();
                        AppCenterSDK_Android.Instance.TrackCustomException(e);
                    }
                    catch (System.Exception ex)
                    {
                        this.status = EnumHelper.Status.Failure;
                        Log.Debug(this.TAG, "exception occurred while opening camera" + ex?.Message);
                        AppCenterSDK_Android.Instance.TrackCustomException(ex);
                    }
                    finally
                    {
                        if (this.status == EnumHelper.Status.Failure)
                        {
                            this.SendUserImageStatus(EnumHelper.Status.Failure);
                        }
                    }
                }
                else
                {
                    this.permissionReceiver = new PermissionBoardReceiver(this);
                    IntentFilter filter = new IntentFilter();
                    filter.AddAction(Helpers.DroidConstants.BoardReceiver_PermissionStatus);
                    this.localBroadcastManager = LocalBroadcastManager.GetInstance(this.context);
                    this.localBroadcastManager.RegisterReceiver(this.permissionReceiver, filter);

                    this.PermissionStatus = Android.Content.PM.Permission.Denied;

                    MainActivity.Instance.RequestPermissions(
                        new string[] { permission },
                        Helpers.DroidConstants.ReqCode_PermissionStatus);

                }
            }
            else
            {
                try
                {
                    this.manager.OpenCamera(this.CameraId, new CameraStateListener(this), null);
                }
                catch (CameraAccessException e)
                {
                    this.status = EnumHelper.Status.Failure;
                    e.PrintStackTrace();
                    AppCenterSDK_Android.Instance.TrackCustomException(e);
                }
                catch (InterruptedException e)
                {
                    this.status = EnumHelper.Status.Failure;
                    e.PrintStackTrace();
                    AppCenterSDK_Android.Instance.TrackCustomException(e);
                }
                catch (System.Exception ex)
                {
                    this.status = EnumHelper.Status.Failure;
                    Log.Debug(this.TAG, "exception occurred while opening camera" + ex?.Message);
                    AppCenterSDK_Android.Instance.TrackCustomException(ex);
                }
                finally
                {
                    if (this.status == EnumHelper.Status.Failure)
                    {
                        this.SendUserImageStatus(EnumHelper.Status.Failure);
                    }
                }
            }
        }

        /// <summary>
        /// The SendUserImageStatus
        /// </summary>
        /// <param name="status">The status<see cref="EnumHelper.Status"/></param>
        private void SendUserImageStatus(EnumHelper.Status status)
        {
            if (this.callBack != null)
            {
                ViewEventArgs<string> viewerEventArgs = new ViewEventArgs<string>
                {
                    Status = status
                };

                this.callBack?.Invoke(this, viewerEventArgs);
            }
        }

        /// <summary>
        /// Closes the camera.
        /// </summary>
        private void CloseCamera()
        {
            try
            {
                if (this.captureSession != null)
                {
                    this.captureSession.Close();
                    this.captureSession = null;
                }
                if (cameraDevice != null && !this.cameraClosed)
                {
                    cameraDevice.Close();
                    cameraDevice = null;
                }
                if (this.imageReader != null)
                {
                    this.imageReader.Close();
                    this.imageReader = null;
                }
            }
            catch (InterruptedException e)
            {
                e.PrintStackTrace();
                AppCenterSDK_Android.Instance.TrackCustomException(e);
            }
            catch (System.Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
                Log.Debug(this.TAG, "exception occurred while closing camera" + ex?.Message);
            }
        }

        /// <summary>
        /// class for camera state callbacks
        /// </summary>
        private class CameraStateListener : CameraDevice.StateCallback
        {
            /// <summary>
            /// Defines the camera2ApiNewVersionSupport
            /// </summary>
            private readonly Camera2ApiNewVersionSupport camera2ApiNewVersionSupport;

            /// <summary>
            /// Initializes a new instance of the <see cref="CameraStateListener"/> class.
            /// </summary>
            /// <param name="camera2ApiNewVersionSupport">The camera2ApiNewVersionSupport<see cref="Camera2ApiNewVersionSupport"/></param>
            public CameraStateListener(Camera2ApiNewVersionSupport camera2ApiNewVersionSupport)
            {
                this.camera2ApiNewVersionSupport = camera2ApiNewVersionSupport;
            }

            /// <summary>
            /// The OnDisconnected
            /// </summary>
            /// <param name="camera">The camera<see cref="CameraDevice"/></param>
            public override void OnDisconnected(CameraDevice camera)
            {
                if (cameraDevice != null && !this.camera2ApiNewVersionSupport.cameraClosed)
                {
                    this.camera2ApiNewVersionSupport.cameraClosed = true;
                    cameraDevice.Close();
                    cameraDevice = null;
                }
                this.camera2ApiNewVersionSupport.SendUserImageStatus(EnumHelper.Status.Failure);
            }

            /// <summary>
            /// The OnError
            /// </summary>
            /// <param name="camera">The camera<see cref="CameraDevice"/></param>
            /// <param name="error">The error<see cref="Android.Hardware.Camera2.CameraError"/></param>
            public override void OnError(CameraDevice camera, [GeneratedEnum] Android.Hardware.Camera2.CameraError error)
            {
                if (cameraDevice != null && !this.camera2ApiNewVersionSupport.cameraClosed)
                {
                    this.camera2ApiNewVersionSupport.cameraClosed = true;
                    cameraDevice.Close();
                    cameraDevice = null;
                }
                this.camera2ApiNewVersionSupport.SendUserImageStatus(EnumHelper.Status.Failure);
            }

            /// <summary>
            /// The OnOpened
            /// </summary>
            /// <param name="camera">The camera<see cref="CameraDevice"/></param>
            public override void OnOpened(CameraDevice camera)
            {
                this.camera2ApiNewVersionSupport.cameraClosed = false;
                cameraDevice = camera;
                this.camera2ApiNewVersionSupport.CreateCaptureSession();
            }
        }

        /// <summary>
        /// Creates the capture session.
        /// </summary>
        private void CreateCaptureSession()
        {
            StreamConfigurationMap map = (StreamConfigurationMap)this.characteristics.Get(CameraCharacteristics.ScalerStreamConfigurationMap);

            try
            {
                //// For still image captures, we use the largest available size.
                Android.Util.Size largest = (Android.Util.Size)Collections.Max(Arrays.AsList(map.GetOutputSizes((int)ImageFormatType.Jpeg)),
                new CompareSizesByArea());


                this.imageReader = ImageReader.NewInstance(largest.Width, largest.Height, ImageFormatType.Jpeg, 1);
                List<Surface> surfaces = new List<Surface>
                {
                    this.imageReader.Surface
                };
                this.imageReader.SetOnImageAvailableListener(new ImageAvailableListener(this), null);

                this.stillCaptureBuilder = cameraDevice.CreateCaptureRequest(CameraTemplate.StillCapture);

                this.stillCaptureBuilder.AddTarget(this.imageReader.Surface);

                this.stillCaptureBuilder.Set(CaptureRequest.ControlAfMode, (int)ControlAFMode.ContinuousPicture);
                IWindowManager windowManager = Android.App.Application.Context.GetSystemService(Context.WindowService).JavaCast<IWindowManager>();

                int rotation = (int)windowManager.DefaultDisplay.Rotation;
                this.stillCaptureBuilder.Set(CaptureRequest.JpegOrientation, this.GetOrientation(rotation));

                cameraDevice.CreateCaptureSession(surfaces, new CameraCaptureSessionCallback(this), null);
            }
            catch (CameraAccessException e)
            {
                e.PrintStackTrace();
                AppCenterSDK_Android.Instance.TrackCustomException(e);
            }
            catch (System.Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
                Log.Debug(this.TAG, "exception occurred while creating capture session" + ex?.Message);
            }
        }

        /// <summary>
        /// The GetOrientation
        /// </summary>
        /// <param name="rotation">The rotation.</param>
        /// <returns></returns>
        private int GetOrientation(int rotation)
        {
            int sensorOrientation = (int)this.characteristics.Get(CameraCharacteristics.SensorOrientation);

            return (ORIENTATIONS.Get(rotation) + sensorOrientation + 270) % 360;
        }

        /// <summary>
        /// class for image available callbacks
        /// </summary>
        private class ImageAvailableListener : Java.Lang.Object, ImageReader.IOnImageAvailableListener
        {
            /// <summary>
            /// Defines the camera2ApiNewVersionSupport
            /// </summary>
            private readonly Camera2ApiNewVersionSupport camera2ApiNewVersionSupport;

            /// <summary>
            /// Initializes a new instance of the <see cref="ImageAvailableListener"/> class.
            /// </summary>
            /// <param name="camera2ApiNewVersionSupport">The camera2ApiNewVersionSupport<see cref="Camera2ApiNewVersionSupport"/></param>
            public ImageAvailableListener(Camera2ApiNewVersionSupport camera2ApiNewVersionSupport)
            {
                this.camera2ApiNewVersionSupport = camera2ApiNewVersionSupport;
            }

            /// <summary>
            /// The OnImageAvailable
            /// </summary>
            /// <param name="reader">The reader<see cref="ImageReader"/></param>
            public void OnImageAvailable(ImageReader reader)
            {
                this.camera2ApiNewVersionSupport.status = EnumHelper.Status.Success;
                Android.Media.Image image = reader.AcquireLatestImage();
                ByteBuffer buffer = image.GetPlanes()[0].Buffer;
                byte[] bytes = new byte[buffer.Remaining()];
                buffer.Get(bytes);

                string fileName = DateTime.Now.Ticks + "pic.jpg";
                string path = new OpenUrl_Android().GetPrivateStorageFolderPathForCamera(fileName);
                File mFile = new File(path);
                this.CompressAndSavePicture(bytes, mFile);
            }

            /// <summary>
            /// The CompressAndSavePicture
            /// </summary>
            /// <param name="bytes">The bytes<see cref="byte[]"/></param>
            /// <param name="f">The f<see cref="File"/></param>
            public void CompressAndSavePicture(byte[] bytes, File f)
            {
                //// First decode to just get dimensions
                BitmapFactory.Options options = new BitmapFactory.Options
                {
                    InJustDecodeBounds = true
                };

                BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length, options);

                int finalWidth = (int)(options.OutWidth * DroidConstants.PhotoSizePercent);
                int finalHeight = (int)(options.OutHeight * DroidConstants.PhotoSizePercent);

                //// calculate sample size
                options.InSampleSize = this.CalculateInSampleSize(options, finalWidth, finalHeight);

                //// turn off decode
                options.InJustDecodeBounds = false;

                Bitmap originalImage = BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length, options);
                using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
                {
                    originalImage.Compress(Bitmap.CompressFormat.Jpeg, DroidConstants.CompressionQuality, ms); //// compress the image with compression quality 25
                    using (FileOutputStream output = new FileOutputStream(f))
                    {
                        try
                        {
                            output.Write(ms.ToArray());
                        }
                        catch (IOException e)
                        {
                            this.camera2ApiNewVersionSupport.status = EnumHelper.Status.Failure;
                            e.PrintStackTrace();
                            AppCenterSDK_Android.Instance.TrackCustomException(e);
                        }
                        finally
                        {
                            this.camera2ApiNewVersionSupport.CloseCamera();
                            this.camera2ApiNewVersionSupport.SendUserImageStatus(this.camera2ApiNewVersionSupport.status);
                        }
                    }
                }
            }

            /// <summary>
            /// The CalculateInSampleSize
            /// </summary>
            /// <param name="options">The options<see cref="BitmapFactory.Options"/></param>
            /// <param name="reqWidth">The reqWidth<see cref="int"/></param>
            /// <param name="reqHeight">The reqHeight<see cref="int"/></param>
            /// <returns>The <see cref="int"/></returns>
            private int CalculateInSampleSize(BitmapFactory.Options options, int reqWidth, int reqHeight)
            {
                //// Raw height and width of image
                int height = options.OutHeight;
                int width = options.OutWidth;
                int inSampleSize = 1;

                if (height > reqHeight || width > reqWidth)
                {
                    int halfHeight = height / 2;
                    int halfWidth = width / 2;

                    //// Calculate the largest inSampleSize value that is a power of 2 and keeps both
                    //// height and width larger than the requested height and width.
                    while ((halfHeight / inSampleSize) >= reqHeight
                            && (halfWidth / inSampleSize) >= reqWidth)
                    {
                        inSampleSize *= 2;
                    }
                }

                return inSampleSize;
            }
        }

        /// <summary>
        /// Create and return the temporary folder path
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>returns the android public storage data folder path</returns>
        public string GetPublicStorageFolderPath(string name)
        {
            string fileType = name.Substring(name.LastIndexOf(".") + 1);

            string tempPath = System.IO.Path.Combine(Android.OS.Environment.GetExternalStoragePublicDirectory(string.Empty).Path, "SkilZenCameraPics"); //// Adding hard-coded file path for now for verifying whether actual images are getting clicked or not.
            if (!System.IO.Directory.Exists(tempPath))
            {
                System.IO.Directory.CreateDirectory(tempPath);
            }

            return System.IO.Path.Combine(tempPath, name);
        }

        /// <summary>
        /// class for camera capture session state callbacks
        /// </summary>
        private class CameraCaptureSessionCallback : CameraCaptureSession.StateCallback
        {
            /// <summary>
            /// Defines the TAG
            /// </summary>
            private const string TAG = "CameraCaptureSessionCallback";

            /// <summary>
            /// Defines the camera2ApiNewVersionSupport
            /// </summary>
            private readonly Camera2ApiNewVersionSupport camera2ApiNewVersionSupport;

            /// <summary>
            /// Initializes a new instance of the <see cref="CameraCaptureSessionCallback"/> class.
            /// </summary>
            /// <param name="camera2ApiNewVersionSupport">The camera2ApiNewVersionSupport<see cref="Camera2ApiNewVersionSupport"/></param>
            public CameraCaptureSessionCallback(Camera2ApiNewVersionSupport camera2ApiNewVersionSupport)
            {
                this.camera2ApiNewVersionSupport = camera2ApiNewVersionSupport;
            }

            /// <summary>
            /// The OnConfigured
            /// </summary>
            /// <param name="session">The session<see cref="CameraCaptureSession"/></param>
            public override void OnConfigured(CameraCaptureSession session)
            {
                this.camera2ApiNewVersionSupport.captureSession = session;
                try
                {
                    this.camera2ApiNewVersionSupport.captureSession.Capture(this.camera2ApiNewVersionSupport.stillCaptureBuilder.Build(), new CameraCaptureStillPictureSessionCallback(this.camera2ApiNewVersionSupport), null);
                }
                catch (CameraAccessException e)
                {
                    this.camera2ApiNewVersionSupport.status = EnumHelper.Status.Failure;
                    e.PrintStackTrace();
                    AppCenterSDK_Android.Instance.TrackCustomException(e);
                }

                catch (IllegalStateException e)
                {
                    this.camera2ApiNewVersionSupport.status = EnumHelper.Status.Failure;
                    e.PrintStackTrace();
                    AppCenterSDK_Android.Instance.TrackCustomException(e);
                }
                catch (System.Exception ex)
                {
                    this.camera2ApiNewVersionSupport.status = EnumHelper.Status.Failure;
                    Log.Debug(TAG, "exception occurred while capturing image" + ex?.Message);
                    AppCenterSDK_Android.Instance.TrackCustomException(ex);
                }
                finally
                {
                    if (this.camera2ApiNewVersionSupport.status == EnumHelper.Status.Failure)
                    {
                        this.camera2ApiNewVersionSupport.SendUserImageStatus(this.camera2ApiNewVersionSupport.status);
                    }
                }
            }

            /// <summary>
            /// The OnConfigureFailed
            /// </summary>
            /// <param name="session">The session<see cref="CameraCaptureSession"/></param>
            public override void OnConfigureFailed(CameraCaptureSession session)
            {
            }
        }

        /// <summary>
        /// class for camera capture session callbacks
        /// </summary>
        private class CameraCaptureStillPictureSessionCallback : CameraCaptureSession.CaptureCallback
        {
            /// <summary>
            /// Defines the camera2ApiNewVersionSupport
            /// </summary>
            private readonly Camera2ApiNewVersionSupport camera2ApiNewVersionSupport;

            /// <summary>
            /// Initializes a new instance of the <see cref="CameraCaptureStillPictureSessionCallback"/> class.
            /// </summary>
            /// <param name="camera2ApiNewVersionSupport">The camera2ApiNewVersionSupport<see cref="Camera2ApiNewVersionSupport"/></param>
            public CameraCaptureStillPictureSessionCallback(Camera2ApiNewVersionSupport camera2ApiNewVersionSupport)
            {
                this.camera2ApiNewVersionSupport = camera2ApiNewVersionSupport;
            }

            /// <summary>
            /// The OnCaptureCompleted
            /// </summary>
            /// <param name="session">The session<see cref="CameraCaptureSession"/></param>
            /// <param name="request">The request<see cref="CaptureRequest"/></param>
            /// <param name="result">The result<see cref="TotalCaptureResult"/></param>
            public override void OnCaptureCompleted(CameraCaptureSession session, CaptureRequest request, TotalCaptureResult result)
            {
            }
        }

        /// <summary>
        /// Defines the <see cref="CompareSizesByArea" />
        /// </summary>
        internal class CompareSizesByArea : Java.Lang.Object, IComparator
        {
            /// <summary>
            /// The Compare
            /// </summary>
            /// <param name="lhs">The lhs<see cref="Java.Lang.Object"/></param>
            /// <param name="rhs">The rhs<see cref="Java.Lang.Object"/></param>
            /// <returns>The <see cref="int"/></returns>
            public int Compare(Java.Lang.Object lhs, Java.Lang.Object rhs)
            {
                Size lhsSize = (Android.Util.Size)lhs;
                Size rhsSize = (Android.Util.Size)rhs;
                //// We cast here to ensure the multiplications won't overflow
                return Long.Signum((long)lhsSize.Width * lhsSize.Height - (long)rhsSize.Width * rhsSize.Height);
            }
        }

        /// <summary>
        /// PermissionBoardReceiver is class to manage the BroadcastReceiver permissions
        /// </summary>
        [BroadcastReceiver(Enabled = true, Exported = false)]
        internal class PermissionBoardReceiver : BroadcastReceiver
        {
            /// <summary>
            /// Defines the TAG
            /// </summary>
            private const string TAG = "PermissionBoardReceiver";

            /// <summary>
            /// Camera2ApiNewVersionSupport instance
            /// </summary>
            private readonly Camera2ApiNewVersionSupport camera2ApiNewVersionSupport;

            /// <summary>
            /// Initializes a new instance of the <see cref="PermissionBoardReceiver"/> class.
            /// </summary>
            public PermissionBoardReceiver()
            {
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="PermissionBoardReceiver"/> class.
            /// </summary>
            /// <param name="camera2ApiNewVersionSupport">The camera2ApiNewVersionSupport<see cref="Camera2ApiNewVersionSupport"/></param>
            public PermissionBoardReceiver(Camera2ApiNewVersionSupport camera2ApiNewVersionSupport)
            {
                this.camera2ApiNewVersionSupport = camera2ApiNewVersionSupport;
            }

            /// <summary>
            /// This method is called when the BroadcastReceiver is receiving an Intent
            /// broadcast.
            /// </summary>
            /// <param name="context">The Context in which the receiver is running.</param>
            /// <param name="intent">The Intent being received.</param>
            public override void OnReceive(Context context, Intent intent)
            {
                if (intent == null)
                {
                    return;
                }

                IList<string> permissions = intent.GetStringArrayListExtra(Helpers.DroidConstants.Key_PermissionStatus);

                if (permissions != null)
                {
                    foreach (string permissionStr in permissions)
                    {
                        if (permissionStr.Equals(Android.Manifest.Permission.Camera))
                        {
                            this.camera2ApiNewVersionSupport.PermissionStatus = Permission.Granted;
                            break;
                        }
                    }
                }

                if (this.camera2ApiNewVersionSupport.PermissionStatus == Permission.Granted)
                {
                    try
                    {
                        if (this.camera2ApiNewVersionSupport != null)
                        {
                            this.camera2ApiNewVersionSupport.manager.OpenCamera(this.camera2ApiNewVersionSupport.CameraId, new CameraStateListener(this.camera2ApiNewVersionSupport), null);
                        }
                    }
                    catch (CameraAccessException e)
                    {
                        e.PrintStackTrace();
                        AppCenterSDK_Android.Instance.TrackCustomException(e);
                    }
                    catch (InterruptedException e)
                    {
                        e.PrintStackTrace();
                        AppCenterSDK_Android.Instance.TrackCustomException(e);
                    }
                    catch (Exception ex)
                    {
                        AppCenterSDK_Android.Instance.TrackCustomException(ex);
                        Log.Debug(TAG, "Exception occurred while opening camera" + ex?.Message);
                    }
                }
                if (this.camera2ApiNewVersionSupport != null && this.camera2ApiNewVersionSupport.localBroadcastManager != null)
                {
                    this.camera2ApiNewVersionSupport.localBroadcastManager.UnregisterReceiver(this.camera2ApiNewVersionSupport.permissionReceiver);
                }
            }
        }
    }
}
