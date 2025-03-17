// <copyright file="AzureMediaPlayer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    /// <summary>
    /// Azure Media Player Class
    /// </summary>
    public static class AzureMediaPlayer
    {
        /// <summary>
        /// Flag for enabling seeking of videos
        /// </summary>
        public static readonly string enableSeekVideo = DeploymentConstants.EnableSeekVideo.ToString().ToLower();

        /// <summary>
        /// The quiz enabled video error
        /// </summary>
        public const string QuizEnabledVideoError = @"
            <html>
                <head>
                    <meta charset=""utf-8"">
                    <meta name=""viewport"" id=""viewport""content=""width=device-width,initial-scale=1.0"" />                    
                </head>
               <body style=""background-color:#000000"">
                <div style = ""text-align:center;color:#FFFFFF;margin-top:50px;"">
                    <p>Quiz enabled Video is not supported</p>
                </div>
               </body>
            </html>";

        /// <summary>
        /// The HTML string for AMP Player
        /// </summary>
        public static readonly string AMPHtmlString = @"
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" id=""viewport"" content=""width=device-width,user-scalable=no"" />
    <link href=""https://amp.azure.net/libs/amp/2.3.6/skins/amp-modern/azuremediaplayer.min.css"" rel=""stylesheet"">
    <script src=""https://amp.azure.net/libs/amp/2.3.6/azuremediaplayer.min.js""></script>
    <script src=""file:///android_asset/amp-appInsights.js"" type=""text/javascript""></script>
    <script src=""file:///android_asset/jquery-2.1.4.min.js"" type=""text/javascript""></script>
    <script src=""file:///android_asset/AMPPlayer.js"" type=""text/javascript""></script> 
    <script src=""ms-appx-web:///Assets/AMPPlayer.js"" type=""text/javascript""></script>
    <script src=""ms-appx-web:///Assets/amp-appInsights.js"" type=""text/javascript""></script>
    <script src=""ms-appx-web:///Assets/jquery-2.1.4.min.js"" type=""text/javascript""></script>
    <!-- Add a wrapper div to get video to occupy full window and not leave a margin -->
    <style type=""text/css"">
        html, body {
            height: 100%;
            width:  100%;
            margin: 0;
        }
        # wrapper {
            min-height: 100%;
            min-width:  100%; 
        }        
        #RetryBtn {            
            height: 35px;  
            font-size: 14px;
            font-weight: 400;
            border-radius: 4px;
            background-color: #FFB900;
            box-shadow: 0 2px 4px 0 0;        
            color: white;
            border:none;
        }  
        #errorblockMessage {            
            vertical-align:middle;
            text-align: center;
        }       
        #errorblock{
            vertical-align:middle;
            text-align: center;
        }
        .amp-modern-skin .vjs-control::after {
            line-height: 40px  !important;
            font-size:24px !important;
        }
        .amp-quality-control.vjs-menu-button.vjs-menu-button-popup.vjs-control { 
             height:60% !important;
        }
       
        .vjs-mute-control.vjs-control{
            display:none !important;
        }
        .vjs-menu.vjs-menu-content
        {
            max-height:10em !important;
        }
              
        .amp-modern-skin .vjs-time-control, amp-modern-skin .vjs-time-divider {
            line-height: 40px !important;
            font-size:16px !important;
        }

        .amp-modern-skin .vjs-fullscreen-control::before, .amp-modern-skin .vjs-play-control::before, 
        .amp-modern-skin .vjs-playing .vjs-play-control::before, .amp-modern-skin .amp-moreoptions-control::before,
        .amp-modern-skin .amp-quality-control.quality-1::before, .amp-modern-skin .amp-quality-control.quality-2::before,
        .amp-modern-skin .amp-quality-control.quality-3::before,.amp-modern-skin .amp-quality-control.quality-4::before
        {
            font-size: 24px !important;
        }

        @keyframes shake {
            10%, 90% {
              transform: translate3d(-1px, 0, 0);
            }
            20%, 80% {
              transform: translate3d(2px, 0, 0);
            }

            30%, 50%, 70% {
              transform: translate3d(-2px, 0, 0);
            }
            40%, 60% {
              transform: translate3d(2px, 0, 0);
            }
        }

        .video-skip-error-wrapper {
            position: absolute;
            bottom: 60px;
            margin: 0 auto;
            z-index: 2147483647 !important;
            width: 260px !important;
            height: 40px !important;
            color: white;
            background-color: black;
            left: 50%;
            padding:5px;
            margin-left: -130px;
            display: flex;
            justify-content: center;
            align-items:center;
            border-radius: 5px;
            opacity: 0.55;
            font-weight: 600;
            animation: shake 1s cubic-bezier(.36,.07,.19,.97) both;
            transform: translate3d(0, 0, 0);
            perspective: 1000px;
        }

        .video-skip-error-spanText {
            z-index: 2147483647 !important;
            font-size: 15px;
            color: white;
            height: 30px !important;
            width: 260px !important;
            text-align: center;
            margin: auto;
            padding:5px;
        }
       
    </style>

</head>
<body style=""background-color:#000000"">
<div style=""display:block"">
    <div id=""posterblock"" style=""visibility:visible;padding:0px;"">  
       <img id=""posterblock""  src=""file:///android_asset/Fallback_Image.png""  style=""width: 100%;"">
    </div> 
    <div id=""playerblock"" style=""visibility:hidden;"">  
       <video id=""azuremediaplayer"" class=""azuremediaplayer amp-modern-skin amp-big-play-centered"" controlspreload=""auto"" width=""100%"" height=""100%"" style=""background-color:black;margin:0px;padding:0px""></video>
    </div>
    <div id=""rinplyblock"" style = ""text-align:center;color:#FFFFFF;margin-top:50px;visibility:hidden;"">
       <p id=""rinplytxt"">""{0}""</p>
    </div>
    <div id=""errorblock"" style=""visibility:hidden;color:#FFFFFF;background-color:#A9A9A9; width:100%;height:100%;"">      
      <div id=""errorblockMessage"" style =""text-align:center;"">
		<div style=""display:inline-block;height:100%;width:100%;background-color:#A9A9A9;"">
                <p style=""float:left;margin-left:20px;margin-top:40px;font-size:70px;font-weight:500;"">:(</p>
				<p id=""errmsgline1"" style =""text-align:center;margin-top:10px;margin-left:45px;padding-left:30px;""><span style=""font-weight:400;"">{1}</span></p>
				<p id=""errmsgline2"" style =""text-align:center;margin-left:45px;padding-left:30px;"">{2}</p>
				<p id=""errmsgline3"" style =""text-align:center;margin-left:45px;padding-left:30px;"">{3}</p><br>
				<button id=""RetryBtn"" style=""white-space:nowrap"" onclick=""replay()"">{4}</button>    
        </div>
      </div>
    </div>
    <script> 
         var autoPlayVideo = ""false"";
         var verticalVideo = ""false"";
         var beforeSeekTimerT1 = 0;
         var afterSeekTimerT2 = 0;
         var maxVideoTimeCompleted = 0;
         var timerInterval = 500;
         var setIntervalId = 0;
         var skipId = 1;
         var isLessonCompleted = ""false"";
         var touchmoved;
         var skipErrorText = '';
         var enableSeekVideo = """ + enableSeekVideo + @""";
         window.onload =function(){
         videoHeight = window.innerHeight +""px"";
         document.getElementById(""azuremediaplayer"").style.height = window.innerHeight + ""px"";

         window.addEventListener('resize',function(event){         
           document.getElementById(""azuremediaplayer"").style.height = window.innerHeight + ""px"";
        });
        }

        function onTimerInterval() {
            var myPlayer = globalAMPPlayer.getInstance("""","""",autoPlayVideo); 
            beforeSeekTimerT1 = afterSeekTimerT2;
            afterSeekTimerT2 = myPlayer.currentTime();
        }

        function ampSetPlayerSrc(playURL,typeOfVideo,height,poster,protectionType,token,videoProgress, autoPlay, isVerticalVideo, videoTextTracks, lessonCompleteStatus) {                     
            beforeSeekTimerT1 = 0;
            afterSeekTimerT2 = 0;
            maxVideoTimeCompleted = 0;
            isLessonCompleted = lessonCompleteStatus.toLowerCase();
            clearInterval(setIntervalId);
            autoPlayVideo = autoPlay.toLowerCase();
            verticalVideo = isVerticalVideo.toLowerCase();            
            var elem00 = document.getElementById(""posterblock"");
            elem00.style.visibility = ""hidden"";
            elem00.style.display = ""none""; 
            var elem01 = document.getElementById(""playerblock"");
            elem01.style.visibility = ""visible"";
            elem01.style.display = ""inline""; 
            var elem02 = document.getElementById(""rinplyblock"");
            elem02.style.visibility = ""hidden""; 
            elem02.style.display = ""none"";   
            var elem03 = document.getElementById(""errorblock"");
            elem03.style.visibility = ""hidden"";
            elem03.style.display = ""none"";
        try {

            var myPlayer = globalAMPPlayer.getInstance(height,poster,autoPlay.toLowerCase());   
            if(typeof globalAppInsights != 'undefined')
            {
                globalAppInsights.init(videoProgress);
            }

            document.getElementById(""azuremediaplayer"").style.height = window.innerHeight + ""px"";
            let textTracks = null;
            if (videoTextTracks)
            {
              textTracks = (JSON.parse(videoTextTracks));
            }
            if (myPlayer) {
                if (token) {   
                    if (textTracks) {
                        myPlayer.src([{ src: playURL, 
                            type: typeOfVideo,                               
                            protectionInfo: [{
                                type: protectionType,
		                        authenticationToken: token
		                    }]
                        }], textTracks);
                    }
                    else {
                        myPlayer.src([{ src: playURL, 
                            type: typeOfVideo,                               
                            protectionInfo: [{
                                type: protectionType,
		                        authenticationToken: token
		                    }]
                        }]);
                    }
                } else {
                    if (textTracks) {
                        myPlayer.src([{ src: playURL, type: typeOfVideo }], textTracks); 
                    }
                    else {
                        myPlayer.src([{ src: playURL, type: typeOfVideo }]);  
                    }              
                }             
                myPlayer.addEventListener(amp.eventName.play, startTime);

                function startTime(){
                myPlayer.currentTime(parseInt(videoProgress));
                myPlayer.removeEventListener(amp.eventName.play, startTime);
                }

               removeEventListeners(myPlayer);
               addEventListeners(myPlayer);               
            }
            }
            catch(error){
                showErrorBlock();
            }
        }

        function removeEventListeners(player)
        {
          player.removeEventListener(amp.eventName.pause, _ampEventHandler);
          player.removeEventListener(amp.eventName.ended, _ampEventHandler);
          player.removeEventListener(amp.eventName.error, _ampEventHandler);
          player.removeEventListener(amp.eventName.fullscreen, _ampEventHandler);
          player.removeEventListener(amp.eventName.exitfullscreen, _ampEventHandler);
          player.removeEventListener(amp.eventName.play, _ampEventHandler);
          player.removeEventListener(""touchend"", playPauseVideo);
          player.removeEventListener(""touchmove"", _ampTouchmove);
          player.removeEventListener(""touchstart"", _ampTouchstart);
          player.removeEventListener(amp.eventName.playing, _ampPlayingVideo);
          player.removeEventListener(amp.eventName.seeking, _ampSeekVideo);
        }

        function addEventListeners(player)
        {
          player.addEventListener(amp.eventName.pause, _ampEventHandler);
          player.addEventListener(amp.eventName.ended, _ampEventHandler);
          player.addEventListener(amp.eventName.error, _ampEventHandler);
          player.addEventListener(amp.eventName.fullscreen, _ampEventHandler);
          player.addEventListener(amp.eventName.exitfullscreen, _ampEventHandler);
          player.addEventListener(amp.eventName.play, _ampEventHandler);        
          player.addEventListener(""touchend"", playPauseVideo);
          player.addEventListener(""touchmove"", _ampTouchmove);
          player.addEventListener(""touchstart"", _ampTouchstart);
          player.addEventListener(amp.eventName.playing, _ampPlayingVideo);
          player.addEventListener(amp.eventName.seeking, _ampSeekVideo);

        }        

        function playPauseVideo(event) {

            // we exclude this for play pause controls on controls panel.            
            if(!event.target.classList.contains('vjs-tech'))
            {
                return;
            }

            var myPlayer = globalAMPPlayer.getInstance("""","""",autoPlayVideo);
            if(touchmoved != true){ 
                if(myPlayer.paused())
                {
                    myPlayer.play();
                }
                else
                {
                    myPlayer.pause()
                }
            }
        }

        function _ampPlayingVideo () {
            clearInterval(setIntervalId);
            setIntervalId = undefined;
            setIntervalId = setInterval(onTimerInterval, timerInterval);
        }

    
        function _ampSeekVideo (event) {
            var myPlayer = globalAMPPlayer.getInstance("""","""",autoPlayVideo);
            // Don't allow seek only if the lesson is not completed already and seeking videos is disbaled
            if(isLessonCompleted != ""true"" && enableSeekVideo == ""false""){
                clearInterval(setIntervalId);
                if(maxVideoTimeCompleted<beforeSeekTimerT1) {
                    maxVideoTimeCompleted = beforeSeekTimerT1;
                }
                // Conditions : 
                //1) When seeked -> Only foward seek should be prohibited
                //2) Prevent the showing of error message on a automatic seek when the video starts to play (it happens with 0.1 sec -> have put a threshold of 0.2 sec)
                //3) Should not be allowed to seek to a time (ahead) that has not already been seen by the user
                //4) To avoid false alarm when automatic seek is called when going into full screen mode
                if(myPlayer.currentTime() > beforeSeekTimerT1 && myPlayer.currentTime() > 0.2 && myPlayer.currentTime() > maxVideoTimeCompleted && Math.abs(beforeSeekTimerT1 - myPlayer.currentTime()) !== 0.5){
                  myPlayer.currentTime(beforeSeekTimerT1);
                  clearTimeout(skipId);
                  displaySkipError();
                }
            } 
        }
        
        function displaySkipError(){
            RemoveSkipError();
            const ampElement = document.getElementsByClassName('azuremediaplayer')[0];
            const errMessageElement = document.createElement('div');
            errMessageElement.id = 'fullscreen-error-message';
            errMessageElement.className = 'video-skip-error-wrapper';
            const errSpanElement = document.createElement('span');
            errSpanElement.className = 'video-skip-error-spanText';
            errSpanElement.innerText = skipErrorText;
            errMessageElement.appendChild(errSpanElement);
            ampElement.appendChild(errMessageElement);
            skipId = setTimeout(RemoveSkipError, 1500);
        }

        function RemoveSkipError()
        {
            if (document.getElementById('fullscreen-error-message'))
            {
                document.getElementById('fullscreen-error-message').remove();
            }
        }

        function _ampTouchmove () {   
            touchmoved = true;
        }

        function _ampTouchstart () {       
            touchmoved = false;
        }

        function replayAMPVideo(playURL,typeOfVideo,height,poster,protectionType,token,videoProgress,autoPlay,isVerticalVideo,videoTextTracks,lessonCompleteStatus) {
            verticalVideo = isVerticalVideo.toLowerCase();
            var myPlayer = globalAMPPlayer.getInstance("""","""",autoPlay);                
            myPlayer.dispose();   
            document.getElementById(""playerblock"").style.visibility = ""hidden"";
            document.getElementById(""playerblock"").style.display = ""none""; 
            document.getElementById(""playerblock"").innerHTML = """";
            document.getElementById(""playerblock"").innerHTML += gettextchild.getvideochild();
            ampSetPlayerSrc(playURL,typeOfVideo,height,poster,protectionType,token,videoProgress,autoPlay,verticalVideo,videoTextTracks,lessonCompleteStatus);        
        }        

        function _ampEventHandler(evt) { 
            var myPlayer = globalAMPPlayer.getInstance("""","""",autoPlayVideo);        
            var videoProgressDuration = Math.round(myPlayer.currentTime());

             if (amp.eventName.error == evt.type) {
                   showErrorBlock();
             }

             if (amp.eventName.ended == evt.type) {
                   clearInterval(setIntervalId);
             }

             // Don't trigger force landscape in case of vertical videos
             if(verticalVideo == ""true"" && (evt.type == amp.eventName.fullscreen || evt.type == amp.eventName.exitfullscreen))
             {              
                  return;               
             }

             invokeCSharpAction(evt.type, videoProgressDuration);
        }

        function pausePlayer() {
            var myPlayer = globalAMPPlayer.getInstance("""","""",autoPlayVideo);
            myPlayer.pause();
        }
        function replay() {
            invokeCSharpAction(""replay"");
        }
        function Dispose() {     
            var myPlayer = globalAMPPlayer.getInstance("""","""",autoPlayVideo);                
            myPlayer.dispose();
            document.getElementById(""playerblock"").style.visibility = ""hidden"";
            document.getElementById(""playerblock"").style.display = ""none"";    
            document.getElementById(""playerblock"").innerHTML += """";
            document.getElementById(""playerblock"").innerHTML += gettextchild.getvideochild();
        }
        function showRinBlock() {
            var elem00 = document.getElementById(""posterblock"");
            elem00.style.visibility = ""hidden"";
            elem00.style.display = ""none""; 
            document.getElementById(""playerblock"").innerHTML += """";
            var elem01 = document.getElementById(""playerblock"");
            elem01.style.visibility = ""hidden"";
            elem01.style.display = ""none"";  
            var elem02 = document.getElementById(""rinplyblock"");
            elem02.style.visibility = ""visible"";
            elem02.style.display = ""inline"";    
            var elem03 = document.getElementById(""errorblock"");
            elem03.style.visibility = ""hidden"";
            elem03.style.display = ""none"";           
        }
        function showErrorBlock() {
            var elem00 = document.getElementById(""posterblock"");
            elem00.style.visibility = ""hidden"";
            elem00.style.display = ""none""; 
            document.getElementById(""playerblock"").innerHTML = """";            
            var elem01 = document.getElementById(""playerblock"");
            elem01.style.visibility = ""hidden"";
            elem01.style.display = ""none"";  
            var elem02 = document.getElementById(""rinplyblock"");
            elem02.style.visibility = ""hidden"";
            elem02.style.display = ""none"";
            var elem03 = document.getElementById(""errorblock"");
            elem03.style.visibility = ""visible"";
            elem03.style.display = ""inline-block""; 
        }        
        function updateErrorText(videoQuizError,errmsg1,errmsg2,errmsg3, retrytxt, localizedSkipErrorText){
		   document.getElementById(""rinplytxt"").innerHTML = videoQuizError;
		   document.getElementById(""errmsgline1"").innerHTML = errmsg1;
		   document.getElementById(""errmsgline2"").innerHTML = errmsg2;
		   document.getElementById(""errmsgline3"").innerHTML = errmsg3;
		   document.getElementById(""RetryBtn"").innerHTML = retrytxt;
           skipErrorText = localizedSkipErrorText;
	    }
    </script>

</body>
</html>";
    }
}
